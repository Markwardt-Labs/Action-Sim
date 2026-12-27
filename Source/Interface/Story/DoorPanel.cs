namespace Markwardt.LingeringSky;

/// <summary>What the hero sees at the door of a house, as a thought over their head, once they stop before it and look.</summary>
/// <param name="hud">What the panels share.</param>
internal sealed partial class DoorPanel(HudContext hud) : HudPanel(hud)
{
    private readonly DoorWords words = new();
    private readonly float reach = 1.5f;
    private readonly float patience = 0.45f;
    private readonly float width = 440;
    private readonly float rowHeight = 29;
    private readonly int size = 23;
    private readonly Vector2 margin = new(32, 24);
    private readonly BubblePainter painter = new(hud.Ui);
    private readonly BubbleSight sight = new(hud);
    private readonly BubbleSeat seat = new();
    private readonly int missing = 21;
    private int number;
    private float stood;
    private float shown;
    private IReadOnlyList<string> lines = [];
    private Rect2 box;
    private Vector2? tip;

    /// <summary>Gets what is seen at the door the hero looks at, or nothing.</summary>
    public string Text => shown > 0 ? string.Join(' ', lines) : "";

    /// <inheritdoc />
    public override void _Draw()
    {
        if (shown < 0.01f)
        {
            return;
        }

        IUiKit ui = Hud.Ui;
        painter.Paint(this, BubbleShape.Thought, box, tip, ui.Dim, shown, Clock);

        for (int index = 0; index < lines.Count; index++)
        {
            ui.Write(this, ui.Text, box.Position + new Vector2(0, margin.Y + 21 + (index * rowHeight)), lines[index], size, painter.Letters(BubbleShape.Thought) with { A = shown }, HorizontalAlignment.Center, box.Size.X, 0);
        }
    }

    /// <inheritdoc />
    protected override void Advance(float delta)
    {
        int before = Before();
        stood = before != 0 && before == number ? stood + delta : 0;

        if (before != 0 && before != number)
        {
            (number, shown) = (before, 0);
            lines = new TextFlow(Hud.Ui.Text, size, width).Break(words[number]);
            seat.Clear();
        }

        shown = Math.Clamp(shown + (delta * (before != 0 && stood > patience ? 4 : -6)), 0, 1);

        if (shown > 0)
        {
            float wide = lines.Max(line => Hud.Ui.Text.GetStringSize(line, HorizontalAlignment.Left, -1, size).X) + (margin.X * 2);
            BubbleAnchor hero = sight.OfSelf(Size) ?? new BubbleAnchor(Size * 0.5f, 0, false);
            box = seat.Find(new Vector2(wide, (lines.Count * rowHeight) + (margin.Y * 2) - 6), hero, [.. sight.Faces(Size)], new Rect2(40, 60, Size.X - 80, Size.Y - 200), delta);
            tip = hero.IsSeen ? hero.Head + ((box.GetCenter() - hero.Head).Normalized() * hero.Radius * 1.4f) : null;
        }
    }

    // The number of the house whose door the hero stands before, or zero. Nobody reads doors while the town falls apart, or while somebody waits for an answer.
    private int Before()
    {
        if (Hud.World is not { Self: { Focus: 0, Action: PlayerAction.Idle, Grounded: true } self, Story: { Scene: SceneId.Town, Shot: ShotId.None, Mood: TownMood.Ordinary or TownMood.Fair } story }
            || Heading.Flat(self.Velocity).Length() > 0.4f || Hud.Content.Places.Plan(SceneId.Town) is not { } plan)
        {
            return 0;
        }

        foreach (Building building in plan.Buildings.Where(building => building.Number != 0 && words.All.ContainsKey(building.Number)))
        {
            Vector3 step = building.Doorstep(0.7f);

            if (MathF.Abs(step.Y - self.Position.Y) < 1.2f && Heading.FlatDistance(step, self.Position) < reach && Heading.Flat(building.Doorstep(-0.8f) - self.Position).Normalized().Dot(Heading.Forward(self.Yaw)) > 0.45f
                && !(building.Number == missing && story.Signs.HasFlag(Signs.NoDoor)))
            {
                return building.Number;
            }
        }

        return 0;
    }
}
