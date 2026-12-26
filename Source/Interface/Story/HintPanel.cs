namespace Markwardt.ActionSim;

/// <summary>Teaches the player one thing at a time, naming the buttons of whatever is in use.</summary>
/// <param name="hud">What the panels share.</param>
internal sealed partial class HintPanel(HudContext hud) : HudPanel(hud)
{
    private readonly StoryWords words = new();
    private readonly float width = 400;
    private readonly int size = 22;
    private readonly float patience = 14;
    private HintId hint;
    private bool isPad;
    private string head = "";
    private IReadOnlyList<IReadOnlyList<(string Word, bool IsKey)>> lines = [];
    private float shown;
    private float age;

    /// <summary>Gets the hint that is shown, with the names of the buttons in it.</summary>
    public string Text => shown > 0 ? string.Join(' ', lines.SelectMany(line => line).Select(part => part.Word)) : "";

    /// <inheritdoc />
    public override void _Draw()
    {
        if (shown < 0.01f || lines.Count == 0)
        {
            return;
        }

        IUiKit ui = Hud.Ui;
        float ease = 1 - ((1 - shown) * (1 - shown));
        float height = 62 + (lines.Count * 28);
        Rect2 box = new(Size.X - width - 40 + ((1 - ease) * 90), 132, width, height);
        ui.Slab(this, new Rect2(box.Position + new Vector2(4, 6), box.Size), ui.Ink with { A = 0.35f * ease }, 0.06f);
        ui.Slab(this, box, new Color(0.1f, 0.08f, 0.2f, 0.84f * ease), 0.06f);
        ui.Edge(this, box, ui.Dim with { A = 0.6f * ease }, 1.5f, 0.06f);
        ui.Write(this, ui.Title, box.Position + new Vector2(26, 34), head, 22, ui.Gold with { A = ease }, HorizontalAlignment.Left, -1, 4);
        float space = ui.Text.GetStringSize(" ", HorizontalAlignment.Left, -1, size).X;
        float top = box.Position.Y + 64;

        foreach (IReadOnlyList<(string Word, bool IsKey)> line in lines)
        {
            float left = box.Position.X + 26;

            foreach ((string word, bool isKey) in line)
            {
                Font font = isKey ? ui.Bold : ui.Text;
                ui.Write(this, font, new Vector2(left, top), word, size, (isKey ? ui.Gold : ui.Paper) with { A = ease }, HorizontalAlignment.Left, -1, 0);
                left += font.GetStringSize(word, HorizontalAlignment.Left, -1, size).X + space;
            }

            top += 28;
        }
    }

    /// <inheritdoc />
    protected override void Advance(float delta)
    {
        StoryState? story = Hud.World.Story;
        HintId now = story is { Shot: ShotId.None } && Hud.World.Self is { Action: not PlayerAction.Talk } ? story.Hint : HintId.None;

        if (now != HintId.None && (now != hint || isPad != Hud.Keys.IsPad))
        {
            shown = now != hint ? 0 : shown;
            age = now != hint ? 0 : age;
            hint = now;
            isPad = Hud.Keys.IsPad;
            (head, string text) = words.Hint(now);
            lines = Lay(text);
        }

        // The same hint may stand for as long as a whole chore, and whoever has read it wants to see the town again.
        age += delta;
        shown = Math.Clamp(shown + (delta * (now != HintId.None && age < patience ? 4 : -6)), 0, 1);

        if (story is { Hint: HintId.None })
        {
            hint = HintId.None;
        }
    }

    // The words in lines, with the buttons in place of the words in braces.
    private IReadOnlyList<IReadOnlyList<(string Word, bool IsKey)>> Lay(string text)
    {
        IUiKit ui = Hud.Ui;
        List<IReadOnlyList<(string Word, bool IsKey)>> laid = [];
        List<(string Word, bool IsKey)> line = [];
        float space = ui.Text.GetStringSize(" ", HorizontalAlignment.Left, -1, size).X;
        float used = 0;

        foreach (string raw in text.Split(' '))
        {
            int close = raw.IndexOf('}', StringComparison.Ordinal);
            bool isKey = raw.StartsWith('{') && close > 0;
            string word = isKey ? Hud.Keys.Name(raw[1..close]) + raw[(close + 1)..] : raw;

            // A button at the beginning of a sentence is written as one.
            bool isFirst = laid.Count == 0 && line.Count == 0;
            bool isAfterStop = line.Count > 0 ? line[^1].Word.EndsWith('.') : laid.Count > 0 && laid[^1][^1].Word.EndsWith('.');
            word = isKey && (isFirst || isAfterStop) ? char.ToUpperInvariant(word[0]) + word[1..] : word;
            float wide = (isKey ? ui.Bold : ui.Text).GetStringSize(word, HorizontalAlignment.Left, -1, size).X;

            if (line.Count > 0 && used + wide > width - 62)
            {
                laid.Add(line);
                line = [];
                used = 0;
            }

            line.Add((word, isKey));
            used += wide + space;
        }

        laid.Add(line);
        return laid;
    }
}
