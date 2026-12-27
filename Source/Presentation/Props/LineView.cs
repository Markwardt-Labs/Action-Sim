namespace Markwardt.LingeringSky;

/// <summary>A line let down from the airship, with a hook at its end. Its place is where it reaches the ground. At stage zero it runs down and hangs, at stage one it is drawn up again.</summary>
internal sealed partial class LineView : PropView
{
    /// <summary>Coils the line up.</summary>
    /// <param name="fitter">Puts models on nodes.</param>
    /// <param name="model">A meter of rope.</param>
    /// <param name="hooks">The hook at its end.</param>
    public LineView(Fitter fitter, PaintedModel model, PaintedModel hooks)
    {
        rope = new MultiMeshInstance3D
        {
            Multimesh = new MultiMesh { TransformFormat = MultiMesh.TransformFormatEnum.Transform3D, Mesh = model.Part(), InstanceCount = length },
            MaterialOverride = fitter.Glaze(model),
            CustomAabb = new Aabb(new Vector3(-4, 0, -4), new Vector3(8, length * 2, 8))
        };
        AddChild(rope);
        hook = fitter.Fit(this, hooks);
        glimmer = new Glimmer(this, fitter, new Vector3(0, 1.4f, 0), new Vector3(0.12f, 0.8f, 0.12f), hook);
    }

    private readonly MultiMeshInstance3D rope;
    private readonly MeshInstance3D hook;
    private readonly Glimmer glimmer;
    private readonly int length = 26;
    private readonly float clearance = 0.62f;

    /// <inheritdoc />
    public override void Show(PropState state, StoryState story, float tick, float step)
    {
        float time = tick * SimTime.Delta;
        float age = MathF.Max((tick - state.Since) * SimTime.Delta, 0);
        float down = state.Stage == 0 ? Math.Clamp(age / 0.9f, 0, 1) : 1 - Math.Clamp((age - 0.2f) / 1.6f, 0, 1);
        Visible = state.Shown && down > 0;
        float lift = (1 - (down * down)) * length;

        // It swings from above, so that its lower end goes the farthest.
        Vector3 At(float height)
        {
            float loose = MathF.Pow(Math.Clamp(1 - (height / length), 0, 1), 1.5f);
            return new Vector3(0.24f * loose * MathF.Sin((time * 0.9f) + (height * 0.12f)), height + clearance + lift, 0.18f * loose * MathF.Sin((time * 0.7f) + 1 + (height * 0.1f)));
        }

        for (int piece = 0; piece < length; piece++)
        {
            Vector3 low = At(piece);
            Vector3 high = At(piece + 1);
            Vector3 up = (high - low).Normalized();
            Vector3 side = up.Cross(Vector3.Back).Normalized();
            rope.Multimesh.SetInstanceTransform(piece, new Transform3D(new Basis(side, up, side.Cross(up)), high));
        }

        hook.Position = At(0);
        glimmer.Show(state.Verb != Verb.None && state.Stage == 0, state.Position, tick);
    }
}
