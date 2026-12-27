namespace Markwardt.LingeringSky;

/// <summary>The training post of the lobby: a wooden post with a straw head that rocks when struck.</summary>
internal sealed partial class DummyView : EnemyView
{
    /// <summary>Builds the post.</summary>
    /// <param name="definition">What kind of monster it is.</param>
    /// <param name="model">Its body, made by <see cref="Toymaker" />.</param>
    public DummyView(EnemyDefinition definition, PaintedModel model)
        : base(definition)
    {
        figure = new Figure(model);
        AddChild(figure);
        post = figure.Joint(null, new Vector3(0, 0.1f, 0));
        figure.Add(null, 0);
        figure.Add(post, 1);
    }

    private readonly Figure figure;
    private readonly Node3D post;

    /// <inheritdoc />
    protected override void Pose(EnemyState state, float time, float span, float delta)
    {
        float share = Math.Clamp(time / span, 0, 1);
        float rock = state.Action switch
        {
            EnemyAction.Stagger => MathF.Sin(time * 0.55f) * 0.4f * (1 - share),
            EnemyAction.Launched => -MathF.Min(time * 0.2f, MathF.Tau),
            EnemyAction.Down => -1.45f * (1 - Ease((share - 0.6f) * 2.5f)),
            _ => MathF.Sin(Clock * 1.3f) * 0.015f
        };
        post.Basis = new Basis(Vector3.Right, -rock) * Basis.FromScale(Vector3.One * (state.Action == EnemyAction.Spawn ? MathF.Max(Ease(share), 0.01f) : 1));
    }

    /// <inheritdoc />
    protected override void Tint(Color flash, float fade)
    {
        figure.Flash(flash);
        figure.Fade(fade);
    }
}
