namespace Markwardt.ActionSim;

/// <summary>The name and the health of what the player aims at, in the upper right corner.</summary>
/// <param name="hud">What the display reads from.</param>
internal sealed partial class TargetPanel(HudContext hud) : HudPanel(hud)
{
    private readonly float width = 400;
    private readonly Color[] layers = [new(0.36f, 0.92f, 0.42f), new(1, 0.82f, 0.3f), new(1, 0.5f, 0.25f), new(1, 0.3f, 0.5f), new(0.7f, 0.4f, 1)];
    private float trail = 1;
    private int shown;

    /// <summary>The target shown, or null.</summary>
    public TargetInfo? Target { get; private set; }

    /// <inheritdoc />
    public override void _Draw()
    {
        // In a bout the health of both sides stands at the top already.
        if (Target is not { } target || Hud.World.Bout is not null || Hud.World.Story is { } story && (!story.Signs.HasFlag(Signs.Gauges) || story.Shot != ShotId.None))
        {
            return;
        }

        IUiKit ui = Hud.Ui;
        bool isLocked = Hud.Controls.Target == target.Id;
        float right = Size.X - 44;
        int bars = Math.Max(target.Bars, 1);
        float perBar = MathF.Max(target.MaxHealth / (float)bars, 1);
        int full = Math.Clamp((int)MathF.Ceiling(target.Health / perBar) - 1, 0, bars - 1);
        float share = Math.Clamp((target.Health - (full * perBar)) / perBar, 0, 1);
        Rect2 box = new(right - width, 66, width, 18);
        ui.Write(this, ui.Title, new Vector2(right - width, 52), target.Name, 27, isLocked ? ui.Gold : ui.Paper, HorizontalAlignment.Right, width);
        ui.Slab(this, new Rect2(box.Position + new Vector2(3, 4), box.Size), ui.Ink with { A = 0.5f });
        ui.Slab(this, box, full > 0 ? layers[(full - 1) % layers.Length].Darkened(0.35f) : ui.Ink with { A = 0.86f });

        if (trail > share)
        {
            ui.Slab(this, new Rect2(box.Position, new Vector2(width * Math.Clamp(trail, 0, 1), box.Size.Y)), Colors.White with { A = 0.85f });
        }

        if (share > 0.002f)
        {
            ui.Slab(this, new Rect2(box.Position, new Vector2(width * share, box.Size.Y)), layers[full % layers.Length]);
        }

        ui.Edge(this, box, ui.Paper, 2);

        for (int pip = 0; pip < full; pip++)
        {
            Vector2 middle = new(right - 8 - (pip * 20), 100);
            DrawColoredPolygon([middle + new Vector2(-7, 0), middle + new Vector2(0, -7), middle + new Vector2(7, 0), middle + new Vector2(0, 7)], layers[pip % layers.Length]);
        }

        if (isLocked)
        {
            ui.Write(this, ui.Text, new Vector2(right - width, 118), "locked on", 18, ui.Gold, HorizontalAlignment.Left, -1, 4);
        }
    }

    /// <inheritdoc />
    protected override void Advance(float delta)
    {
        int wanted = Hud.Controls.Target != 0 ? Hud.Controls.Target : Hud.World.Self?.Target ?? 0;

        // A great foe of the story is shown whether anybody strikes at it or not.
        wanted = wanted == 0 || Hud.World.Targets.All(target => target.Id != wanted) ? Hud.World.Story?.Boss ?? wanted : wanted;
        Target = null;

        foreach (TargetInfo candidate in Hud.World.Targets)
        {
            if (candidate.Id == wanted || (wanted == 0 && candidate.Id == shown))
            {
                Target = candidate;
            }
        }

        if (Target is not { } target)
        {
            shown = 0;
            return;
        }

        float perBar = MathF.Max(target.MaxHealth / (float)Math.Max(target.Bars, 1), 1);
        float share = (target.Health % perBar == 0 && target.Health > 0 ? perBar : target.Health % perBar) / perBar;
        trail = shown != target.Id || share > trail ? share : MathF.Max(share, trail - (delta * 0.5f));
        shown = target.Id;
    }
}
