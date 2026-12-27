namespace Markwardt.LingeringSky;

/// <summary>
/// A part of the train under way. Whoever shows it may put it anywhere: it takes its place in the world by itself, from the course of
/// the rails and from when it began to move, as long as what it hangs on stands at the origin. Past the end of the rails its wheels
/// run on nothing for a moment and then throw sparks.
/// </summary>
/// <param name="fitter">Puts models on nodes.</param>
/// <param name="run">The way the train takes.</param>
/// <param name="wright">Knows where the wheels are.</param>
/// <param name="build">Builds a part of the train.</param>
internal sealed partial class TrainView(Fitter fitter, TrainRun run, Trainwright wright, Func<TrainPart, TrainBody> build) : PropView
{
    private TrainBody? body;
    private WheelSparks? sparks;

    /// <summary>Where this part of the train is now, which is what a camera that follows it looks at.</summary>
    public Vector3 Place { get; private set; }

    /// <inheritdoc />
    public override void Show(PropState state, StoryState story, float tick, float step)
    {
        float seconds = (tick - state.Since) * SimTime.Delta;
        float behind = state.Kind == PropKind.Engine ? 0 : state.Variant == 0 ? 10 : 20;
        TrainBody shown = body ?? Build(state);
        Visible = state.Shown;
        Transform3D back = Transform.AffineInverse();
        Transform3D at = run.At(seconds, behind);
        Place = at.Origin;

        // Rails have joints, over which each part rocks in its turn. In the air it sways like a boat.
        float gone = run.Gone(seconds);
        float aloft = Math.Clamp((seconds - run.RailTime - (behind / 14)) / 1.5f, 0, 1);
        float haste = Math.Clamp(gone / 20, 0, 1);
        float rock = haste * (1 - aloft) * 0.006f * MathF.Sin((gone - behind) * 1.1f);
        float roll = aloft * 0.035f * MathF.Sin((seconds * 1.1f) - (behind * 0.12f));
        at.Basis *= new Basis(Vector3.Back, rock + roll) * new Basis(Vector3.Right, aloft * 0.02f * MathF.Sin((seconds * 1.4f) - (behind * 0.15f)));
        shown.Transform = back * at;
        shown.Dress(story.TrainColor, story.TrainName);
        shown.Shine(1, tick);
        shown.Roll(gone);
        sparks!.Show(shown.Transform, back, seconds);
    }

    private TrainBody Build(PropState state)
    {
        body = build(state.Kind == PropKind.Engine ? TrainPart.Engine : state.Variant == 0 ? TrainPart.Coach : TrainPart.Van);
        AddChild(body);
        IEnumerable<Vector2> wheels = state.Kind == PropKind.Engine
            ? wright.EngineWheels.Select(along => new Vector2(wright.WheelsOut, along)).Concat(wright.Drivers.Select(along => new Vector2(wright.DriversOut, along)))
            : wright.CarWheels.Select(along => new Vector2(wright.WheelsOut, along));
        sparks = new WheelSparks(fitter.Kit, run, [.. wheels.OrderByDescending(wheel => wheel.Y)], state.Kind == PropKind.Engine ? 0 : state.Variant == 0 ? 10 : 20);
        AddChild(sparks);
        return body;
    }
}
