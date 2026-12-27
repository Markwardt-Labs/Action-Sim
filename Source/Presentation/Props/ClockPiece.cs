namespace Markwardt.LingeringSky;

/// <summary>The clock of the platform. It tells the time of the story, more or less: its long hand hesitates, runs ahead and now and then goes back for something it forgot.</summary>
internal sealed partial class ClockPiece : Node3D, IStagePiece
{
    /// <summary>Puts the clock up.</summary>
    /// <param name="fitter">Puts models on nodes.</param>
    /// <param name="model">The clock and its hands.</param>
    /// <param name="builder">Knows where its dials are.</param>
    public ClockPiece(Fitter fitter, PaintedModel model, Clockmaker builder)
    {
        body = fitter.Fit(this, model);

        foreach (int side in new[] { 1, -1 })
        {
            Node3D dial = new() { Position = builder.Dial + new Vector3(0, 0, side * (builder.DialDepth + 0.018f)), Rotation = new Vector3(0, side > 0 ? 0 : MathF.PI, 0) };
            AddChild(dial);
            hands.Add((fitter.Fit(dial, model, 1), fitter.Fit(dial, model, 2, new Vector3(0, 0, 0.014f))));
        }

        light = fitter.Lamp(this, new Color(1, 0.88f, 0.62f), 0.7f, 3.4f, builder.Dial + new Vector3(0, -0.3f, 0.7f));
    }

    private readonly MeshInstance3D body;
    private readonly List<(MeshInstance3D Hours, MeshInstance3D Minutes)> hands = [];
    private readonly OmniLight3D light;

    /// <inheritdoc />
    public void Show(StoryState state, float tick)
    {
        float time = tick * SimTime.Delta;
        float dusk = state.Hour is < 8 or > 17 || state.Mood is TownMood.Broken or TownMood.Hollow ? 1 : 0.25f;
        body.SetInstanceShaderParameter("lamps", dusk);
        light.LightEnergy = 0.7f * dusk;

        foreach ((MeshInstance3D hours, MeshInstance3D minutes) in hands)
        {
            hours.Rotation = new Vector3(0, 0, -Hours(state, time));
            minutes.Rotation = new Vector3(0, 0, -Minutes(state, time));
        }
    }

    /// <summary>Gets where the short hand points.</summary>
    /// <param name="state">How far the story is.</param>
    /// <param name="time">The time in seconds.</param>
    /// <returns>How far it has turned from the top, in radians.</returns>
    public float Hours(StoryState state, float time)
        => (state.Hour / 12 * MathF.Tau) + (0.02f * MathF.Sin(time * 0.4f));

    /// <summary>Gets where the long hand points.</summary>
    /// <param name="state">How far the story is.</param>
    /// <param name="time">The time in seconds.</param>
    /// <returns>How far it has turned from the top, in radians.</returns>
    public float Minutes(StoryState state, float time)
    {
        // It is right on average. In a round of eleven seconds it stands, jumps ahead, thinks, and slips back.
        float within = time % 11;
        float stray = within switch
        {
            < 4 => 0,
            < 4.4f => (within - 4) / 0.4f * 0.9f,
            < 7 => 0.9f,
            < 9 => 0.9f - ((within - 7) / 2 * 1.5f),
            < 9.6f => -0.6f,
            < 10 => -0.6f + ((within - 9.6f) / 0.4f * 0.6f),
            _ => 0
        };

        // Each second it trembles with the works behind it.
        float beat = time % 1;
        float tremble = 0.05f * MathF.Exp(-beat * 9) * MathF.Cos(beat * 60);
        return (state.Hour % 1 * MathF.Tau) + (stray * 0.55f) + tremble;
    }
}
