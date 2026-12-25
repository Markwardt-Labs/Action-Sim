namespace Markwardt.ActionSim;

/// <summary>A mote: a small hopping seed of dusk with ember eyes and hands that float beside it.</summary>
internal sealed partial class MoteView : EnemyView
{
    /// <summary>Builds the mote.</summary>
    /// <param name="definition">What kind of monster it is.</param>
    /// <param name="kit">The shapes and materials.</param>
    public MoteView(EnemyDefinition definition, IModelKit kit)
        : base(definition)
    {
        figure = new Figure(kit);
        AddChild(figure);
        Material skin = kit.Toon(new Color(0.24f, 0.2f, 0.56f));
        Material pale = kit.Toon(new Color(0.42f, 0.36f, 0.78f));
        Material eye = kit.Toon(new Color(1, 0.72f, 0.2f), 0, 2.2f, false);
        Material tuft = kit.Toon(new Color(1, 0.36f, 0.62f), 0, 0.5f);
        body = figure.Joint(null, new Vector3(0, 0.42f, 0));
        figure.Add(body, kit.Lathe(new Vector2(0, -0.36f), new Vector2(0.22f, -0.3f), new Vector2(0.34f, -0.12f), new Vector2(0.36f, 0.05f), new Vector2(0.28f, 0.25f), new Vector2(0.14f, 0.4f), new Vector2(0.05f, 0.5f), new Vector2(0, 0.56f)), skin, Transform3D.Identity);

        foreach (int side in new[] { 1, -1 })
        {
            figure.Add(body, kit.Ball, eye, new Transform3D(new Basis(Vector3.Back, side * 0.5f) * Basis.FromScale(new Vector3(0.085f, 0.045f, 0.03f)), new Vector3(side * 0.13f, 0.08f, 0.3f)));
            figure.Add(body, kit.Lathe(new Vector2(0.05f, 0), new Vector2(0.035f, 0.12f), new Vector2(0, 0.26f)), tuft, new Transform3D(new Basis(Vector3.Back, side * -0.7f), new Vector3(side * 0.04f, 0.46f, 0)));
        }

        figure.Add(body, kit.Lathe(new Vector2(0.05f, 0), new Vector2(0.035f, 0.14f), new Vector2(0, 0.3f)), tuft, new Transform3D(new Basis(Vector3.Right, -0.3f), new Vector3(0, 0.5f, 0)));
        hands = [figure.Joint(null, new Vector3(0.44f, 0.42f, 0.08f)), figure.Joint(null, new Vector3(-0.44f, 0.42f, 0.08f))];
        feet = [figure.Joint(null, new Vector3(0.17f, 0.07f, 0.04f)), figure.Joint(null, new Vector3(-0.17f, 0.07f, 0.04f))];

        for (int side = 0; side < 2; side++)
        {
            figure.Ball(hands[side], Vector3.Zero, new Vector3(0.11f, 0.1f, 0.12f), pale);
            figure.Ball(feet[side], Vector3.Zero, new Vector3(0.11f, 0.07f, 0.16f), pale);
        }
    }

    private readonly Figure figure;
    private readonly Node3D body;
    private readonly Node3D[] hands;
    private readonly Node3D[] feet;
    private float stride;

    /// <inheritdoc />
    protected override void Pose(EnemyState state, float time, float span, float delta)
    {
        float pace = Heading.Flat(Velocity).Length();
        stride += pace * delta * 2.6f;
        float hop = MathF.Abs(MathF.Sin(stride)) * Math.Clamp(pace / 2, 0, 1);
        float bob = MathF.Sin(Clock * 3.1f) * 0.03f;
        float height = 0.42f + (hop * 0.2f) + bob;
        Vector3 squash = Vector3.One;
        Vector3 tilt = Vector3.Zero;
        float reach = 0;
        float spread = 0;
        float share = Math.Clamp(time / span, 0, 1);

        switch (state.Action)
        {
            case EnemyAction.Windup:
                squash = new Vector3(1.12f, 0.78f, 1.12f);
                tilt = new Vector3(-0.3f * Ease(share * 2), 0, MathF.Sin(Clock * 40) * 0.05f);
                height = 0.34f;
                reach = -0.25f * Ease(share * 2);
                spread = 0.12f;
                break;

            case EnemyAction.Strike when AttackOf(state)?.Style == EnemyAttackStyle.Leap:
                squash = new Vector3(0.86f, 1.22f, 0.86f);
                tilt = new Vector3(MathF.Tau * Ease(share), 0, 0);
                reach = 0.25f;
                break;

            case EnemyAction.Strike:
                tilt = new Vector3(0.55f * MathF.Sin(MathF.PI * Math.Clamp(time / 12, 0, 1)), 0, 0);
                reach = 0.55f * MathF.Sin(MathF.PI * Math.Clamp(time / 12, 0, 1));
                spread = -0.2f;
                break;

            case EnemyAction.Stagger:
                tilt = new Vector3(-0.5f * (1 - share), 0, MathF.Sin(Clock * 45) * 0.12f * (1 - share));
                squash = new Vector3(1.1f, 0.9f, 1.1f);
                break;

            case EnemyAction.Launched:
                tilt = new Vector3(-time * 0.3f, 0, 0);
                spread = 0.2f;
                break;

            case EnemyAction.Down:
                squash = Vector3.One.Lerp(new Vector3(1.3f, 0.5f, 1.3f), 1 - Ease((share - 0.6f) * 2.5f));
                height = 0.26f;
                spread = 0.25f;
                break;

            case EnemyAction.Dying:
                squash = Vector3.One * (1 - (share * 0.6f));
                tilt = new Vector3(0, share * 9, 0);
                height += share * 0.5f;
                break;

            case EnemyAction.Spawn:
                squash = Vector3.One * Ease(share);
                break;
        }

        body.Position = new Vector3(0, height, 0);
        body.Basis = Basis.FromEuler(tilt) * Basis.FromScale(squash);

        for (int side = 0; side < 2; side++)
        {
            float sign = side == 0 ? 1 : -1;
            float swing = MathF.Sin(stride + (side * MathF.PI)) * Math.Clamp(pace / 2, 0, 1);
            hands[side].Position = new Vector3(sign * (0.44f + spread), height + (MathF.Sin((Clock * 2.6f) + side) * 0.04f) + (reach > 0 ? reach * 0.2f : 0), 0.08f + (swing * 0.2f) + reach);
            feet[side].Position = new Vector3(sign * 0.17f, 0.07f + (MathF.Max(0, swing) * 0.16f) + (state.Action is EnemyAction.Launched or EnemyAction.Dying ? height - 0.4f : hop * 0.12f), 0.04f + (swing * 0.14f));
        }
    }

    /// <inheritdoc />
    protected override void Tint(Color flash, float fade)
    {
        figure.Flash(flash);
        figure.Fade(fade);
    }
}
