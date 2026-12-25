namespace Markwardt.ActionSim;

/// <summary>The training post of the lobby: a wooden post with a straw head that rocks when struck.</summary>
internal sealed partial class DummyView : EnemyView
{
    /// <summary>Builds the post.</summary>
    /// <param name="definition">What kind of monster it is.</param>
    /// <param name="kit">The shapes and materials.</param>
    public DummyView(EnemyDefinition definition, IModelKit kit)
        : base(definition)
    {
        figure = new Figure(kit);
        AddChild(figure);
        Material wood = kit.Toon(new Color(0.62f, 0.42f, 0.3f));
        Material straw = kit.Toon(new Color(0.98f, 0.84f, 0.46f));
        Material rope = kit.Toon(new Color(0.9f, 0.3f, 0.36f));
        Material paint = kit.Toon(new Color(0.96f, 0.96f, 1));
        figure.Add(null, kit.Lathe(new Vector2(0.42f, 0), new Vector2(0.44f, 0.08f), new Vector2(0.2f, 0.16f)), wood, Transform3D.Identity);
        post = figure.Joint(null, new Vector3(0, 0.1f, 0));
        figure.Add(post, kit.Limb(1.15f, 0.11f, 0.1f), wood, Transform3D.Identity);
        figure.Add(post, kit.Limb(1, 0.07f, 0.07f), wood, new Transform3D(new Basis(Vector3.Back, MathF.PI * 0.5f), new Vector3(0.5f, 0.95f, 0)));
        figure.Ball(post, new Vector3(0, 0.72f, 0), new Vector3(0.3f, 0.36f, 0.26f), straw);
        figure.Add(post, kit.Lathe(new Vector2(0, 0), new Vector2(0.2f, 0), new Vector2(0.2f, 0.03f), new Vector2(0, 0.03f)), paint, new Transform3D(new Basis(Vector3.Right, MathF.PI * 0.5f), new Vector3(0, 0.74f, 0.24f)));
        figure.Add(post, kit.Lathe(new Vector2(0, 0), new Vector2(0.1f, 0), new Vector2(0.1f, 0.03f), new Vector2(0, 0.03f)), rope, new Transform3D(new Basis(Vector3.Right, MathF.PI * 0.5f), new Vector3(0, 0.74f, 0.262f)));
        figure.Ball(post, new Vector3(0, 1.38f, 0), new Vector3(0.24f, 0.24f, 0.24f), straw);
        figure.Add(post, kit.Lathe(new Vector2(0.42f, 0), new Vector2(0.2f, 0.1f), new Vector2(0.06f, 0.26f), new Vector2(0, 0.3f)), straw, new Transform3D(Basis.Identity, new Vector3(0, 1.5f, 0)));
        figure.Add(post, kit.Lathe(new Vector2(0.135f, -0.03f), new Vector2(0.15f, 0), new Vector2(0.135f, 0.03f)), rope, new Transform3D(Basis.Identity, new Vector3(0, 1.16f, 0)));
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
