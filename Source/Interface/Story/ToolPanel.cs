namespace Markwardt.LingeringSky;

/// <summary>Holds a card over each of the tools that the heroes choose from, with what sets it apart from the others.</summary>
internal sealed partial class ToolPanel : HudPanel
{
    /// <summary>Takes the measures of the tools.</summary>
    /// <param name="hud">What the panels share.</param>
    public ToolPanel(HudContext hud)
        : base(hud)
    {
        (WeaponDefinition Tool, HeroMeasures Measures)[] tools = [.. icons.Keys.Select(tool => (hud.Content.Weapons[tool], HeroMeasures.Of(hud.Content, tool, CharmId.None, CharmId.None)))];

        foreach ((WeaponDefinition tool, HeroMeasures own) in tools)
        {
            cards.Add(tool.Id, new Card(
                tool.Name,
                words.Tool(tool.Id),
                new TextFlow(hud.Ui.Text, 18, wide - 36).Break(tool.Text),
                [
                    ("Damage", own.Blow / (float)tools.Max(other => other.Measures.Blow)),
                    ("Speed", own.Pace / tools.Max(other => other.Measures.Pace)),
                    ("Reach", own.Reach / tools.Max(other => other.Measures.Reach)),
                    ("Block", own.Block / (float)tools.Max(other => other.Measures.Block))
                ]));
        }
    }

    private readonly StoryWords words = new();
    private readonly Dictionary<WeaponId, IconId> icons = new() { [WeaponId.Knife] = IconId.Knife, [WeaponId.Pole] = IconId.Pole, [WeaponId.Mallet] = IconId.Mallet };
    private readonly Dictionary<WeaponId, Card> cards = [];
    private readonly Dictionary<WeaponId, Vector3> places = [];
    private readonly Dictionary<WeaponId, float> unfolded = [];
    private readonly List<(WeaponId Tool, Rect2 Box)> laid = [];
    private readonly Color plate = new(0.1f, 0.08f, 0.2f, 0.9f);
    private readonly float wide = 272;
    private readonly float tall = 212;
    private readonly float row = 21;
    private readonly float gap = 18;
    private readonly float highest = 126;
    private readonly float top = 1.95f;
    private float shown;
    private WeaponId near;
    private string head = "";
    private string line = "";

    /// <summary>The cards in the picture, from left to right.</summary>
    public IReadOnlyList<(WeaponId Tool, Rect2 Box)> Cards => shown > 0 ? laid : [];

    /// <summary>What is written over them, or nothing.</summary>
    public string Head => shown > 0 ? head : "";

    /// <summary>The tool within the hero's reach, or bare hands for none.</summary>
    public WeaponId Near => shown > 0 ? near : WeaponId.Bare;

    /// <inheritdoc />
    public override void _Draw()
    {
        if (shown < 0.01f)
        {
            laid.Clear();
            return;
        }

        Heading();
        Lay();

        foreach ((WeaponId tool, Rect2 box) in laid)
        {
            Tie(tool, box);
        }

        // The one in reach lies over the others.
        foreach ((WeaponId tool, Rect2 box) in laid.OrderBy(card => card.Tool == near))
        {
            Paint(cards[tool], tool, box);
        }
    }

    /// <inheritdoc />
    protected override void Advance(float delta)
    {
        PlayerState? self = Hud.World.Self;
        bool isShown = Hud.World.Story is { Objective: ObjectiveId.TakeTool, Shot: ShotId.None } && self is { Action: not PlayerAction.Talk };

        if (isShown)
        {
            places.Clear();
            near = WeaponId.Bare;

            foreach ((int id, PropState prop) in Hud.World.Props.Where(prop => Hud.Content.Props.IsOffered(prop.Value)))
            {
                WeaponId tool = Hud.Content.Props[prop.Kind].Tool;
                places[tool] = prop.Position;
                near = id == self!.Focus ? tool : near;
            }

            (head, line) = words.Choice(Hud.World.Scores.Count > 1 ? cards.GetValueOrDefault(self!.Weapon)?.Name : null);
        }

        // The card of the tool in reach unfolds and says more.
        foreach (WeaponId tool in icons.Keys)
        {
            unfolded[tool] = Mathf.MoveToward(unfolded.GetValueOrDefault(tool), tool == near ? 1 : 0, delta * 7);
        }

        isShown &= places.Count > 0;
        shown = Math.Clamp(shown + (delta * (isShown ? 5 : -7)), 0, 1);
    }

    private void Heading()
    {
        IUiKit ui = Hud.Ui;
        float room = MathF.Max(ui.Title.GetStringSize(head, HorizontalAlignment.Left, -1, 32).X, ui.Text.GetStringSize(line, HorizontalAlignment.Left, -1, 20).X) + 90;
        Rect2 box = new((Size.X - room) * 0.5f, 34 - ((1 - shown) * 40), room, line.Length > 0 ? 78 : 54);
        ui.Slab(this, new Rect2(box.Position + new Vector2(4, 5), box.Size), ui.Ink with { A = 0.35f * shown });
        ui.Slab(this, box, plate with { A = plate.A * shown });
        ui.Edge(this, box, ui.Gold with { A = 0.8f * shown }, 2);
        ui.Write(this, ui.Title, box.Position + new Vector2(10, 39), head, 32, ui.Gold with { A = shown }, HorizontalAlignment.Center, room, 4);
        ui.Write(this, ui.Text, box.Position + new Vector2(10, 65), line, 20, ui.Paper with { A = shown }, HorizontalAlignment.Center, room, 0);
    }

    // Every card hangs over its tool, all of them at one height, and they make room for each other.
    private void Lay()
    {
        laid.Clear();
        Camera3D lens = Hud.Camera.Lens;
        Rect2 field = new Rect2(Vector2.Zero, Size).GrowIndividual(80, 400, 80, 200);
        (WeaponId Tool, Vector2 At)[] seen = [.. places.Select(place => (Tool: place.Key, Place: place.Value + new Vector3(0, top, 0))).Where(place => !lens.IsPositionBehind(place.Place)).Select(place => (place.Tool, At: lens.UnprojectPosition(place.Place))).Where(place => field.HasPoint(place.At)).OrderBy(place => place.At.X)];

        if (seen.Length == 0)
        {
            return;
        }

        float pace = wide + gap;
        float[] middles = [.. seen.Select(place => place.At.X)];

        for (int round = 0; round < 24; round++)
        {
            for (int index = 1; index < middles.Length; index++)
            {
                float push = (pace - (middles[index] - middles[index - 1])) * 0.5f;

                if (push > 0)
                {
                    middles[index - 1] -= push;
                    middles[index] += push;
                }
            }
        }

        // The whole row stays in the picture.
        float margin = (wide * 0.5f) + 24;
        float shift = MathF.Max(margin - middles[0], 0) + MathF.Min(Size.X - margin - middles[^1], 0);
        float foot = Math.Clamp(seen.Min(place => place.At.Y) - 24, highest + tall, Size.Y - 220);

        for (int index = 0; index < seen.Length; index++)
        {
            laid.Add((seen[index].Tool, new Rect2(middles[index] + shift - (wide * 0.5f), foot - tall + ((1 - shown) * 24), wide, tall + (((cards[seen[index].Tool].Text.Count * row) + 9) * unfolded.GetValueOrDefault(seen[index].Tool)))));
        }
    }

    // A line down to the tool says which one a card belongs to, also when it had to move aside.
    private void Tie(WeaponId tool, Rect2 box)
    {
        Vector2 end = Hud.Camera.Lens.UnprojectPosition(places[tool] + new Vector3(0, 1.45f, 0));
        Vector2 start = new(Math.Clamp(end.X, box.Position.X + 40, box.End.X - 40), box.End.Y);

        if (end.Y <= start.Y + 6)
        {
            return;
        }

        Color color = (tool == near ? Hud.Ui.Gold : Hud.Ui.Paper) with { A = 0.85f * shown };
        DrawLine(start + new Vector2(1, 2), end + new Vector2(1, 2), Hud.Ui.Ink with { A = 0.5f * shown }, 5, true);
        DrawLine(start, end, color, 2.5f, true);
        DrawCircle(end, 6, Hud.Ui.Ink with { A = 0.6f * shown });
        DrawCircle(end, 4, color);
    }

    private void Paint(Card card, WeaponId tool, Rect2 box)
    {
        IUiKit ui = Hud.Ui;
        bool isNear = tool == near;
        bool isOwn = Hud.World.Self?.Weapon == tool;
        ui.Slab(this, new Rect2(box.Position + new Vector2(5, 7), box.Size), ui.Ink with { A = 0.4f * shown }, 0);
        ui.Slab(this, box, (isNear ? new Color(0.2f, 0.15f, 0.36f, 0.96f) : plate) with { A = (isNear ? 0.96f : plate.A) * shown }, 0);
        ui.Edge(this, box, (isNear || isOwn ? ui.Gold : ui.Dim) with { A = shown }, isNear ? 4 : 2, 0);
        ui.Icon(this, icons[tool], box.Position + new Vector2(42, 42), 58, Colors.White with { A = shown });
        ui.Write(this, ui.Bold, box.Position + new Vector2(78, 38), card.Name, 27, ui.Paper with { A = shown }, outline: 4);
        ui.Write(this, ui.Bold, box.Position + new Vector2(78, 62), card.Trait, 19, ui.Gold with { A = shown }, outline: 0);
        float open = box.Size.Y - tall;
        float y = box.Position.Y + 96;

        foreach (string text in card.Text)
        {
            ui.Write(this, ui.Text, new Vector2(box.Position.X + 18, y), text, 18, ui.Paper with { A = 0.85f * shown * MathF.Max(0, (unfolded.GetValueOrDefault(tool) * 3) - 2) }, outline: 0);
            y += row;
        }

        for (int index = 0; index < card.Bars.Count; index++)
        {
            (string name, float share) = card.Bars[index];
            float height = box.Position.Y + 98 + open + (index * row);
            bool isBest = share > 0.999f;
            Rect2 bar = new(box.Position.X + 92, height - 10, wide - 112, 10);
            ui.Write(this, ui.Text, new Vector2(box.Position.X + 18, height), name, 18, (isBest ? ui.Gold : ui.Paper) with { A = shown }, outline: 0);
            ui.Slab(this, bar, ui.Ink with { A = 0.9f * shown });
            ui.Slab(this, bar with { Size = new Vector2(bar.Size.X * share, bar.Size.Y) }, (isBest ? ui.Gold : new Color(0.52f, 0.66f, 0.92f)) with { A = shown });
        }

        Offer(new Rect2(box.Position.X + 12, box.End.Y - 40, wide - 24, 34), isNear, isOwn);
    }

    private void Offer(Rect2 box, bool isNear, bool isOwn)
    {
        IUiKit ui = Hud.Ui;

        if (!isNear)
        {
            if (isOwn)
            {
                ui.Write(this, ui.Text, box.Position + new Vector2(0, 23), "In your hand", 19, ui.Gold with { A = shown }, HorizontalAlignment.Center, box.Size.X, 0);
            }

            return;
        }

        string key = Hud.Keys.Name("reaction");
        string text = Hud.World.Self?.Weapon == WeaponId.Bare ? "Take this one" : "Take this one instead";
        float cap = MathF.Max(ui.Bold.GetStringSize(key, HorizontalAlignment.Left, -1, 21).X + 16, 32);
        float room = cap + 12 + ui.Bold.GetStringSize(text, HorizontalAlignment.Left, -1, 21).X;
        float left = box.Position.X + ((box.Size.X - room) * 0.5f);
        float pulse = 0.5f + (0.5f * MathF.Sin(Clock * 5));
        ui.Slab(this, box, ui.Gold with { A = (0.16f + (0.16f * pulse)) * shown }, 0);
        ui.Slab(this, new Rect2(left, box.Position.Y + 3, cap, 28), ui.Gold with { A = shown }, 0);
        ui.Write(this, ui.Bold, new Vector2(left, box.Position.Y + 24), key, 21, ui.Ink with { A = shown }, HorizontalAlignment.Center, cap, 0);
        ui.Write(this, ui.Bold, new Vector2(left + cap + 12, box.Position.Y + 24), text, 21, ui.Paper with { A = shown }, outline: 4);
    }

    private sealed record Card(string Name, string Trait, IReadOnlyList<string> Text, IReadOnlyList<(string Name, float Share)> Bars);
}
