namespace Markwardt.ActionSim;

/// <summary>Tells what the hero sees at the door of a house, once they stop before it and look.</summary>
/// <param name="hud">What the panels share.</param>
internal sealed partial class DoorPanel(HudContext hud) : HudPanel(hud)
{
    private readonly DoorWords words = new();
    private readonly float reach = 1.5f;
    private readonly float patience = 0.45f;
    private readonly float width = 620;
    private readonly int size = 23;
    private readonly int missing = 21;
    private int number;
    private float stood;
    private float shown;
    private IReadOnlyList<string> lines = [];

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
        float height = 30 + (lines.Count * 30);
        Rect2 box = new((Size.X - width) * 0.5f, Size.Y - 196 - height + (12 * (1 - shown)), width, height);
        ui.Slab(this, new Rect2(box.Position + new Vector2(4, 6), box.Size), ui.Ink with { A = 0.35f * shown }, 0.04f);
        ui.Slab(this, box, new Color(0.1f, 0.08f, 0.2f, 0.8f * shown), 0.04f);
        ui.Edge(this, box, ui.Dim with { A = 0.6f * shown }, 1.5f, 0.04f);

        for (int index = 0; index < lines.Count; index++)
        {
            ui.Write(this, ui.Text, box.Position + new Vector2(0, 38 + (index * 30)), lines[index], size, ui.Paper with { A = shown }, HorizontalAlignment.Center, width, 3);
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
            lines = new TextFlow(Hud.Ui.Text, size, width - 60).Break(words[number]);
        }

        shown = Math.Clamp(shown + (delta * (before != 0 && stood > patience ? 4 : -6)), 0, 1);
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
