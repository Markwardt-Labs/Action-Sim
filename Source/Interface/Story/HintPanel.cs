namespace Markwardt.LingeringSky;

/// <summary>Teaches the player one thing at a time, naming the buttons of whatever is in use.</summary>
/// <param name="hud">What the panels share.</param>
internal sealed partial class HintPanel(HudContext hud) : HudPanel(hud)
{
    private readonly StoryWords book = new();
    private readonly float width = 400;
    private readonly int size = 22;
    private readonly float patience = 14;
    private HintId hint;
    private bool isPad;
    private string bound = "";
    private string head = "";
    private KeyedText? text;
    private float shown;
    private float age;

    /// <summary>Gets the hint that is shown, with the names of the buttons in it.</summary>
    public string Text => shown > 0 ? text?.Whole ?? "" : "";

    /// <inheritdoc />
    public override void _Draw()
    {
        if (shown < 0.01f || text is null)
        {
            return;
        }

        IUiKit ui = Hud.Ui;
        float ease = 1 - ((1 - shown) * (1 - shown));
        float height = 62 + text.Height;
        Rect2 box = new(Size.X - width - 40 + ((1 - ease) * 90), 132, width, height);
        ui.Slab(this, new Rect2(box.Position + new Vector2(4, 6), box.Size), ui.Ink with { A = 0.35f * ease }, 0.06f);
        ui.Slab(this, box, new Color(0.1f, 0.08f, 0.2f, 0.84f * ease), 0.06f);
        ui.Edge(this, box, ui.Dim with { A = 0.6f * ease }, 1.5f, 0.06f);
        ui.Write(this, ui.Title, box.Position + new Vector2(26, 34), head, 22, ui.Gold with { A = ease }, HorizontalAlignment.Left, -1, 4);
        text.Draw(this, box.Position + new Vector2(26, 64), ui.Paper with { A = ease });
    }

    /// <inheritdoc />
    protected override void Advance(float delta)
    {
        StoryState? story = Hud.World.Story;
        HintId now = Hud.Settings.HasHints && story is { Shot: ShotId.None } && Hud.World.Self is { Action: not PlayerAction.Talk } ? story.Hint : HintId.None;

        if (now != HintId.None && (now != hint || isPad != Hud.Keys.IsPad || bound != Hud.Keys.Overrides))
        {
            shown = now != hint ? 0 : shown;
            age = now != hint ? 0 : age;
            hint = now;
            isPad = Hud.Keys.IsPad;
            bound = Hud.Keys.Overrides;
            (head, string words) = book.Hint(now);
            text = new KeyedText(Hud.Ui, Hud.Keys, words, size, width - 62);
        }

        // The same hint may stand for as long as a whole chore, and whoever has read it wants to see the town again.
        age += delta;
        shown = Math.Clamp(shown + (delta * (now != HintId.None && age < patience ? 4 : -6)), 0, 1);

        if (story is { Hint: HintId.None })
        {
            hint = HintId.None;
        }
    }
}
