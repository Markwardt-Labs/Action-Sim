namespace Markwardt.LingeringSky;

/// <summary>A cork float that hangs on a post. Knocked down, which is stage one, it falls, bounces and rolls to rest.</summary>
internal sealed partial class FloatView : PropView
{
    /// <summary>Hangs the float up.</summary>
    /// <param name="fitter">Puts models on nodes.</param>
    /// <param name="model">The post and the float.</param>
    /// <param name="hook">Where the hook is.</param>
    public FloatView(Fitter fitter, PaintedModel model, Vector3 hook)
    {
        this.hook = hook;
        fitter.Fit(this, model);
        AddChild(ball);
        glimmer = new Glimmer(ball, fitter, new Vector3(0, -0.3f, 0), new Vector3(0.2f, 0.24f, 0.2f), fitter.Fit(ball, model, 1));
    }

    private readonly Node3D ball = new();
    private readonly Glimmer glimmer;
    private readonly Vector3 hook;
    private readonly float radius = 0.19f;
    private readonly float hang = 0.3f;

    /// <inheritdoc />
    public override void Show(PropState state, StoryState story, float tick, float step)
    {
        Visible = state.Shown;
        float time = (tick * SimTime.Delta) + state.Position.X;

        if (state.Stage == 0)
        {
            ball.Transform = new Transform3D(new Basis(Vector3.Right, 0.06f * MathF.Sin(time * 1.6f)) * new Basis(Vector3.Back, 0.09f * MathF.Sin((time * 1.3f) + 1)), hook);
        }
        else
        {
            // The middle of the ball falls from below the hook to the ground, hops twice and rolls away from the post.
            float age = MathF.Max((tick - state.Since) * SimTime.Delta, 0);
            float drop = hook.Y - hang - radius;
            float first = MathF.Sqrt(2 * drop / 9.8f);
            float hop = age - first;
            float height = age < first ? drop - (4.9f * age * age) : hop < 0.46f ? 4.9f * hop * (0.46f - hop) : hop < 0.68f ? 4.9f * (hop - 0.46f) * (0.68f - hop) : 0;
            float away = 0.55f * (1 - MathF.Exp(-age * 1.9f));
            Vector3 middle = new(0.35f * away, radius + height, hook.Z + away);
            Basis roll = new(new Vector3(1, 0, -0.35f).Normalized(), Math.Clamp(age / first, 0, 1) * (0.5f + (away * 2.6f)));
            ball.Transform = new Transform3D(roll, middle + (roll * new Vector3(0, hang, 0)));
        }

        glimmer.Show(state.Verb != Verb.None && state.Stage == 0, state.Position, tick);
    }
}
