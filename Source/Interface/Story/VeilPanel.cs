namespace Markwardt.LingeringSky;

/// <summary>What lies over the picture: the dark between two scenes, the bars while the camera goes its own way, and the mist when the ground folds.</summary>
/// <param name="hud">What the panels share.</param>
internal sealed partial class VeilPanel(HudContext hud) : HudPanel(hud)
{
    private readonly float fadeTicks = 34;
    private float bars;
    private float mist;
    private float dark = 1;
    private float watched;
    private float waited;

    /// <summary>Whether everything that belongs to the scene is there. Until then the picture stays dark.</summary>
    public bool IsReady { get; set; }

    /// <summary>Gets how dark the picture is, from nothing at zero to black at one.</summary>
    public float Darkness => dark;

    /// <summary>Draws mist over the picture for a moment.</summary>
    public void Mist()
        => mist = 1;

    /// <inheritdoc />
    public override void _Draw()
    {
        if (mist > 0.01f)
        {
            DrawRect(new Rect2(Vector2.Zero, Size), new Color(0.86f, 0.85f, 0.94f, MathF.Min(1, mist * 1.4f)));
        }

        if (dark > 0.002f)
        {
            DrawRect(new Rect2(Vector2.Zero, Size), new Color(0.03f, 0.02f, 0.06f, dark));
        }

        // Whoever waits in the dark for long is shown that something goes on.
        if (waited > 0.8f)
        {
            float glow = (0.35f + (0.3f * MathF.Sin(waited * 2.6f))) * Math.Clamp((waited - 0.8f) * 1.5f, 0, 1);
            Vector2 mark = Size - new Vector2(64, 58);
            DrawColoredPolygon([mark + new Vector2(-9, 0), mark + new Vector2(0, -9), mark + new Vector2(9, 0), mark + new Vector2(0, 9)], Hud.Ui.Gold with { A = glow });
        }

        if (bars > 0.01f)
        {
            float ease = bars * bars * (3 - (2 * bars));
            float tall = Size.Y * 0.09f * ease;
            DrawRect(new Rect2(0, 0, Size.X, tall), new Color(0.03f, 0.02f, 0.06f));
            DrawRect(new Rect2(0, Size.Y - tall, Size.X, tall), new Color(0.03f, 0.02f, 0.06f));
            float told = Math.Clamp((watched - 1.2f) * 1.5f, 0, 1) * ease;

            // A shot in which somebody speaks goes on with the talk, and nothing is skipped while an answer is waited for.
            if (told > 0 && !Hud.Controls.IsAsked && (Hud.World.Drama is not null || Hud.World.Self is not { Action: PlayerAction.Talk, Param: not 0 }))
            {
                Hud.Ui.Write(this, Hud.Ui.Text, new Vector2(0, Size.Y - (tall * 0.38f)), $"Hold {Hud.Keys.Name("attack")} to skip", 20, Hud.Ui.Dim with { A = 0.8f * told }, HorizontalAlignment.Right, Size.X - 48, 0);
            }
        }
    }

    /// <inheritdoc />
    protected override void Advance(float delta)
    {
        StoryState? story = Hud.World.Story;
        float told = story?.Darkness((float)Hud.World.Tick, fadeTicks) ?? 0;
        dark = !IsReady ? MathF.Max(told, MathF.Min(1, dark + (delta * 6))) : MathF.Max(told, dark - (delta * 2.4f));
        waited = IsReady ? 0 : waited + delta;
        mist = MathF.Max(0, mist - (delta * 1.7f));
        watched = Hud.World.IsStaged ? watched + delta : 0;
        bars = Math.Clamp(bars + (delta * (Hud.World.IsStaged ? 3 : -3)), 0, 1);
    }
}
