namespace Markwardt.LingeringSky;

/// <summary>The title of the story: the harbor of the town on the evening of the fair, seen from a boat that drifts before the quay, with nobody about.</summary>
internal sealed partial class HarborTitle : TitleScene
{
    /// <summary>Has the town built beside the game.</summary>
    /// <param name="kit">The shapes and materials.</param>
    /// <param name="views">Makes the places.</param>
    /// <param name="places">The plans of the places.</param>
    public HarborTitle(IModelKit kit, IWorldViews views, PlaceBook places)
    {
        backdrop = new Backdrop(kit, views, places);
        AddChild(backdrop);
        plan = new Order<ScenePlan?>(() => places.Plan(SceneId.Town));

        // Asked for twice, since the player is looking at the place where the town is missing: that comes before whatever is only made ahead of time.
        for (int ask = 0; ask < 2; ask++)
        {
            plan.Start();
            kit.Places.Prepare();
        }
    }

    private readonly Backdrop backdrop;
    private readonly Order<ScenePlan?> plan;
    private readonly StoryState evening = new() { Scene = SceneId.Town, Mood = TownMood.Fair, Hour = 19.2f };
    private readonly (Vector3 Near, Vector3 Far) berth = (new Vector3(27, 2.5f, 23.4f), new Vector3(35, 3.4f, 26.6f));
    private readonly Vector3 goal = new(-28, 15.8f, -16);
    private readonly float drift = 110;
    private readonly float dusk = 260;

    /// <inheritdoc />
    public override bool IsBuilt => backdrop.IsBuilt(SceneId.Town);

    /// <inheritdoc />
    protected override void Begin()
    {
    }

    /// <inheritdoc />
    protected override void End()
        => backdrop.Rest();

    /// <inheritdoc />
    protected override void Prepare()
    {
        if (plan.IsReady)
        {
            backdrop.Prepare(SceneId.Town);
        }
    }

    /// <inheritdoc />
    protected override (Vector3 Eye, Vector3 Goal) Look(float clock)
    {
        float along = 0.5f - (0.5f * MathF.Cos(clock * MathF.Tau / drift));
        Vector3 swell = new(0, (0.05f * MathF.Sin(clock * 0.9f)) + (0.03f * MathF.Sin((clock * 0.53f) + 1)), 0);
        return (berth.Near.Lerp(berth.Far, along) + swell, goal);
    }

    /// <inheritdoc />
    protected override void Follow(float clock, float step, Vector3 eye)
    {
        evening.Hour = 19.4f - (0.5f * MathF.Cos((clock * MathF.Tau / dusk) + 1.2f));

        // Asking for a place whose plan is not drawn yet would hold the picture up until it is.
        if (plan.IsReady)
        {
            backdrop.Show(evening, clock * SimTime.TicksPerSecond, step, eye, Vector4.Zero);
        }
        else
        {
            backdrop.ShowSky(evening, clock * SimTime.TicksPerSecond, step, eye);
        }
    }
}
