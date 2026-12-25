namespace Markwardt.ActionSim;

/// <summary>A bulwark: a great round golem behind a brass face plate, with fists that hang to the ground.</summary>
internal sealed partial class BulwarkView : EnemyView
{
    /// <summary>Builds the bulwark.</summary>
    /// <param name="definition">What kind of monster it is.</param>
    /// <param name="kit">The shapes and materials.</param>
    public BulwarkView(EnemyDefinition definition, IModelKit kit)
        : base(definition)
    {
        figure = new Figure(kit);
        AddChild(figure);
        Material hide = kit.Toon(new Color(0.42f, 0.36f, 0.56f));
        Material dark = kit.Toon(new Color(0.24f, 0.2f, 0.4f));
        Material brass = kit.Toon(new Color(0.98f, 0.74f, 0.3f), 0.9f);
        Material glow = kit.Toon(new Color(1, 0.3f, 0.6f), 0, 2.2f, false);
        body = figure.Joint(null, new Vector3(0, middle, 0));
        figure.Add(body, kit.Lathe(new Vector2(0, -0.85f), new Vector2(0.7f, -0.8f), new Vector2(0.98f, -0.4f), new Vector2(1.02f, 0.2f), new Vector2(0.85f, 0.75f), new Vector2(0.5f, 1), new Vector2(0, 1.05f)), hide, Transform3D.Identity);
        figure.Ball(body, new Vector3(0, 0.05f, 0.62f), new Vector3(0.8f, 0.86f, 0.5f), brass);
        figure.Add(body, new TorusMesh { InnerRadius = 0.3f, OuterRadius = 0.38f, Rings = 20, RingSegments = 8 }, glow, new Transform3D(new Basis(Vector3.Right, MathF.PI * 0.5f), new Vector3(0, -0.12f, 1.1f)));
        figure.Add(body, kit.Box(new Vector3(0.62f, 0.09f, 0.06f)), glow, new Transform3D(Basis.Identity, new Vector3(0, 0.52f, 1.02f)));
        figure.Ball(body, new Vector3(0, 0.95f, 0.1f), new Vector3(0.42f, 0.3f, 0.42f), dark);

        for (int spike = 0; spike < 3; spike++)
        {
            figure.Add(body, kit.Lathe(new Vector2(0.16f, 0), new Vector2(0.1f, 0.2f), new Vector2(0, 0.5f)), brass, new Transform3D(new Basis(Vector3.Right, -0.9f - (spike * 0.45f)), new Vector3(0, 0.75f - (spike * 0.5f), -0.6f - (spike * 0.18f))));
        }

        arms = new Node3D[2];
        legs = new Node3D[2];

        for (int side = 0; side < 2; side++)
        {
            float sign = side == 0 ? 1 : -1;
            arms[side] = figure.Joint(body, new Vector3(sign * 1.02f, 0.42f, 0));
            figure.Ball(arms[side], Vector3.Zero, Vector3.One * 0.34f, brass);
            figure.Add(arms[side], kit.Limb(0.8f, 0.24f, 0.3f), hide, new Transform3D(new Basis(Vector3.Right, MathF.PI), Vector3.Zero));
            figure.Ball(arms[side], new Vector3(0, -0.98f, 0), Vector3.One * 0.4f, dark);
            legs[side] = figure.Joint(body, new Vector3(sign * 0.48f, -0.78f, 0));
            figure.Add(legs[side], kit.Limb(0.24f, 0.3f, 0.3f), dark, new Transform3D(new Basis(Vector3.Right, MathF.PI), Vector3.Zero));
            figure.Ball(legs[side], new Vector3(0, -0.3f, 0.1f), new Vector3(0.34f, 0.14f, 0.44f), brass);
        }
    }

    private readonly Figure figure;
    private readonly Node3D body;
    private readonly Node3D[] arms;
    private readonly Node3D[] legs;
    private readonly float middle = 1.15f;
    private float stride;
    private float tumble;

    /// <inheritdoc />
    protected override void Pose(EnemyState state, float time, float span, float delta)
    {
        float pace = Heading.Flat(Velocity).Length();
        float moving = Math.Clamp(pace / 1.5f, 0, 1);
        float share = Math.Clamp(time / span, 0, 1);
        stride += pace * delta * 2.2f;
        float lean = 0;
        float roll = MathF.Sin(stride) * 0.07f * moving;
        float raise = MathF.Sin(stride) * 0.3f * moving;
        float curl = 0;
        float size = 1;
        float height = middle + (MathF.Abs(MathF.Sin(stride)) * 0.05f * moving);
        bool isRolling = AttackOf(state)?.Style == EnemyAttackStyle.Charge;
        bool isMirrored = true;

        switch (state.Action)
        {
            case EnemyAction.Windup when isRolling:
                curl = Ease(share * 1.5f);
                lean = 0.3f * curl;
                break;

            case EnemyAction.Windup:
                raise = -2.7f * Ease(share * 1.3f);
                lean = -0.28f * Ease(share);
                isMirrored = false;
                break;

            case EnemyAction.Strike when isRolling:
                curl = 1;
                tumble += pace * delta / 1.05f;
                break;

            case EnemyAction.Strike:
                raise = Mathf.Lerp(-2.7f, -0.85f, Ease(time / 4));
                lean = 0.5f * Ease(time / 4);
                height -= 0.12f * Ease(time / 4);
                isMirrored = false;
                break;

            case EnemyAction.Recover when isRolling:
                curl = 1 - Ease(share * 2);
                roll = MathF.Sin(Clock * 7) * 0.12f * (1 - share);
                break;

            case EnemyAction.Recover:
                raise = Mathf.Lerp(-0.85f, 0, Ease((share - 0.65f) * 3));
                lean = 0.5f * (1 - Ease((share - 0.65f) * 3));
                height -= 0.12f * (1 - Ease((share - 0.65f) * 3));
                isMirrored = false;
                break;

            case EnemyAction.Stagger:
                lean = -0.22f * (1 - share);
                roll = MathF.Sin(Clock * 40) * 0.05f * (1 - share);
                break;

            case EnemyAction.Launched:
                lean = -MathF.Min(time * 0.12f, 1.5f);
                raise = -1.2f;
                break;

            case EnemyAction.Down:
                lean = -1.5f * (1 - Ease((share - 0.85f) * 7));
                raise = -1.2f + (MathF.Sin(Clock * 9) * 0.35f);
                height = Mathf.Lerp(0.95f, middle, Ease((share - 0.85f) * 7));
                isMirrored = false;
                break;

            case EnemyAction.Dying:
                size = 1 - (share * 0.5f);
                lean = -0.4f * share;
                height -= share * 0.5f;
                break;

            case EnemyAction.Spawn:
                size = Ease(share);
                break;
        }

        if (state.Action != EnemyAction.Strike || !isRolling)
        {
            tumble = Mathf.MoveToward(Mathf.PosMod(tumble + MathF.PI, MathF.Tau) - MathF.PI, 0, delta * 8);
        }

        body.Position = new Vector3(0, Mathf.Lerp(height, 1.02f, curl), 0);
        body.Basis = new Basis(Vector3.Right, lean + tumble) * new Basis(Vector3.Back, roll) * Basis.FromScale(Vector3.One * MathF.Max(size, 0.01f));

        for (int side = 0; side < 2; side++)
        {
            float sign = side == 0 ? 1 : -1;
            float swing = isMirrored ? raise * sign : raise;
            arms[side].Basis = new Basis(Vector3.Right, swing) * Basis.FromScale(Vector3.One * Mathf.Lerp(1, 0.35f, curl));
            arms[side].Position = new Vector3(sign * Mathf.Lerp(1.02f, 0.7f, curl), 0.42f, 0);
            legs[side].Position = new Vector3(sign * 0.48f, Mathf.Lerp(-0.78f + (MathF.Max(0, MathF.Sin(stride + (side * MathF.PI))) * 0.2f * moving), -0.45f, curl), state.Action == EnemyAction.Down ? MathF.Sin((Clock * 8) + side) * 0.15f : 0);
            legs[side].Scale = Vector3.One * Mathf.Lerp(1, 0.4f, curl);
        }
    }

    /// <inheritdoc />
    protected override void Tint(Color flash, float fade)
    {
        figure.Flash(flash);
        figure.Fade(fade);
    }
}
