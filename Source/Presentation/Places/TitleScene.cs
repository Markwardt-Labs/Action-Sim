namespace Markwardt.LingeringSky;

/// <summary>What the title screen lies over: the harbor of the town on the evening of the fair, seen from a boat that drifts before the quay, with nobody about.</summary>
internal sealed partial class TitleScene : Node3D
{
    /// <summary>Has the town built beside the game.</summary>
    /// <param name="kit">The shapes and materials.</param>
    /// <param name="views">Makes the places.</param>
    /// <param name="places">The plans of the places.</param>
    public TitleScene(IModelKit kit, IWorldViews views, PlaceBook places)
    {
        backdrop = new Backdrop(kit, views, places);
        AddChild(backdrop);
        lens = new Camera3D { Fov = 54, Far = 1400, Current = true };
        AddChild(lens);

        // Drawing the plan takes a second when the game has just begun, which the screen does not wait for.
        plan = new Order<ScenePlan?>(() => places.Plan(SceneId.Town));
        plan.Start();
    }

    private readonly Backdrop backdrop;
    private readonly Camera3D lens;
    private readonly Order<ScenePlan?> plan;
    private readonly StoryState evening = new() { Scene = SceneId.Town, Mood = TownMood.Fair };
    private readonly (Vector3 Near, Vector3 Far) berth = (new Vector3(27, 2.5f, 23.4f), new Vector3(35, 3.4f, 26.6f));
    private readonly Vector3 goal = new(-28, 15.8f, -16);
    private readonly float drift = 110;
    private readonly float dusk = 260;
    private readonly float clearing = 1.6f;
    private float clock;
    private float shown;

    /// <summary>How much of the scene is seen, from nothing at zero while it is built to all of it at one.</summary>
    public float Clearness => shown * shown * (3 - (2 * shown));

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        float step = (float)delta;

        // Until there is something to see it is the same evening.
        clock += shown > 0 ? step : 0;
        float along = 0.5f - (0.5f * MathF.Cos(clock * MathF.Tau / drift));
        Vector3 swell = new(0, (0.05f * MathF.Sin(clock * 0.9f)) + (0.03f * MathF.Sin((clock * 0.53f) + 1)), 0);
        Vector3 eye = berth.Near.Lerp(berth.Far, along) + swell;
        lens.LookAtFromPosition(eye, goal, new Vector3(0.006f * MathF.Sin(clock * 0.7f), 1, 0));

        if (!plan.IsReady)
        {
            return;
        }

        evening.Hour = 19.4f - (0.5f * MathF.Cos((clock * MathF.Tau / dusk) + 1.2f));
        backdrop.Show(evening, clock * SimTime.TicksPerSecond, step, eye, Vector4.Zero);
        shown = backdrop.IsReady ? MathF.Min(1, shown + (step / clearing)) : shown;
    }
}
