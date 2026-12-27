namespace Markwardt.LingeringSky;

/// <summary>A brood: it totters on its four legs, swells and tips over to spill its motes, spins with its lobes flying and falls forward with all it weighs.</summary>
internal sealed partial class BroodView : BeastView
{
    /// <summary>Builds the brood.</summary>
    /// <param name="definition">What kind of monster it is.</param>
    /// <param name="model">Its surface, built from its body.</param>
    /// <param name="body">How it is built.</param>
    /// <param name="kit">The shapes and materials.</param>
    /// <param name="effects">Where its sparks go, or null for none.</param>
    public BroodView(EnemyDefinition definition, PaintedModel model, BroodBody body, IModelKit kit, EffectLayer? effects)
        : base(definition, model, body, 4, effects)
    {
        this.body = body;
        heart = new Lamp(kit) { Position = new Vector3(0, -0.45f, 0) };
        Figure[body.Husk].AddChild(heart);
        Hang(new Lash(Figure, body.Stem, new Vector3(0.05f, -0.03f, 0.16f), 1.6f, 0.16f, 0.1f));
    }

    private readonly BroodBody body;
    private readonly Lamp heart;
    private readonly Color ember = new(1, 0.55f, 0.35f);
    private readonly Color paper = new(1, 0.75f, 0.7f, 0.7f);
    private float stride;
    private float glow;

    /// <inheritdoc />
    protected override void Act(EnemyState state, float time, float span, float delta)
    {
        float share = Math.Clamp(time / span, 0, 1);
        float length = 0.62f;
        stride += delta * MathF.Max(Pace, 0) / (2 * length);
        float walk = Math.Clamp(Pace / 1.4f, 0, 1);
        float breath = MathF.Sin(Clock * 1.7f);
        Vector3 shift = new(0.05f * walk * MathF.Sin(stride * MathF.Tau), (0.03f * breath) + (0.045f * walk * MathF.Cos(stride * MathF.Tau * 2)), 0);
        Vector3 turn = new(0.07f * walk, 0, 0.07f * walk * MathF.Sin((stride * MathF.Tau) + 0.5f));
        float swell = 1 + (0.018f * breath);
        float tall = 1 + (0.012f * MathF.Sin((Clock * 1.7f) + 1));
        float open = 0.08f + (0.05f * MathF.Sin(Clock * 1.3f));
        float mouth = 0;
        float spread = 1;
        float raise = 0;
        float lost = 0;
        float light = 0.45f + (0.15f * MathF.Sin(Clock * 2.3f));
        float rattle = 0;

        switch (state.Action)
        {
            case EnemyAction.Windup when AttackOf(state)?.Name == "Spill":
                {
                    // It fills up and stretches on its legs, and what is inside of it begins to knock.
                    float fill = Between(time, 0, span * 0.75f);
                    float brim = Between(time, span * 0.45f, span);
                    shift = new Vector3(0, 0.24f * fill, -0.1f * brim);
                    turn = new Vector3(-0.16f * brim, 0, 0);
                    swell = 1 + (0.14f * fill) + (0.035f * brim * MathF.Sin(Clock * 31));
                    tall = 1 + (0.05f * fill);
                    open = Mathf.Lerp(0.1f, -0.22f, fill);
                    spread = 0.9f;
                    rattle = 0.05f * brim;
                    light = 0.5f + (1.2f * fill) + (0.9f * brim * (0.6f + (0.4f * MathF.Sin(Clock * 20))));
                    break;
                }

            case EnemyAction.Strike when AttackOf(state)?.Name == "Spill":
                {
                    float tip = Between(time, 0, 8);
                    float squeeze = Swell(time, 5, 11, 15, 26);
                    shift = new Vector3(0, Mathf.Lerp(0.24f, 0.05f, tip), 0.2f * tip);
                    turn = new Vector3(Mathf.Lerp(-0.16f, 0.62f, tip), 0, 0);
                    swell = Mathf.Lerp(1.14f, 0.96f, tip) - (0.09f * squeeze);
                    tall = 1 - (0.06f * squeeze);
                    open = 0.35f * tip;
                    mouth = 0.85f * tip;
                    light = 2.4f - (1.6f * Between(time, 12, span));
                    Scraps(delta, time is > 6 and < 18 ? 130 : 0);
                    break;
                }

            case EnemyAction.Recover when AttackOf(state)?.Name == "Spill":
                {
                    float up = Between(time, span * 0.35f, span * 0.9f);
                    shift = new Vector3(0, Mathf.Lerp(-0.06f, 0, up), 0.2f * (1 - up));
                    turn = new Vector3(Mathf.Lerp(0.62f, 0, up) + (0.05f * MathF.Sin(time * 0.3f) * (1 - up)), 0, 0);
                    swell = Mathf.Lerp(0.93f, 1, up);
                    open = Mathf.Lerp(0.35f, 0.08f, up);
                    mouth = 0.7f * (1 - up);
                    light = 0.2f;
                    break;
                }

            case EnemyAction.Windup when AttackOf(state)?.Name == "Shake Off":
                {
                    float coil = Between(time, 0, span * 0.6f);
                    shift = new Vector3(0, -0.22f * coil, 0);
                    turn = new Vector3(0, -0.95f * coil, 0);
                    swell = 1 - (0.05f * coil);
                    open = Mathf.Lerp(0.08f, -0.25f, coil);
                    rattle = 0.03f * coil;
                    light = 0.45f + (1.5f * coil);
                    break;
                }

            case EnemyAction.Strike when AttackOf(state)?.Name == "Shake Off":
                {
                    // Two turns, each fastest while it strikes.
                    float round = (0.5f * Between(time, 1, 17)) + (0.5f * Between(time, 18, 36));
                    float fling = MathF.Max(Swell(time, 1, 7, 13, 21), Swell(time, 18, 24, 31, 38));
                    shift = new Vector3(0, Mathf.Lerp(-0.22f, 0.12f, Between(time, 0, 7)) - (0.1f * Between(time, 28, 38)), 0);
                    turn = new Vector3(0.1f * MathF.Sin(round * MathF.Tau * 2), -0.95f + (((2 * MathF.Tau) + 0.95f) * round), 0.12f * MathF.Cos(round * MathF.Tau * 2) * fling);
                    swell = 1 + (0.06f * fling);
                    open = 0.2f + (1.05f * fling);
                    light = 0.8f + fling;
                    Whirl(delta, 70 * fling);
                    break;
                }

            case EnemyAction.Recover when AttackOf(state)?.Name == "Shake Off":
                {
                    float dizzy = 1 - Between(time, 0, span * 0.95f);
                    turn = new Vector3(0.18f * dizzy * MathF.Sin(time * 0.21f), 0, 0.2f * dizzy * MathF.Cos(time * 0.21f));
                    shift = new Vector3(0.1f * dizzy * MathF.Cos(time * 0.21f), -0.02f * dizzy, 0.08f * dizzy * MathF.Sin(time * 0.21f));
                    open = 0.1f + (0.25f * dizzy);
                    light = 0.3f;
                    break;
                }

            case EnemyAction.Windup:
                {
                    // It leans far back onto its hind legs and lifts the two in front.
                    float lean = Between(time, 0, span * 0.6f);
                    float hang = Between(time, span * 0.6f, span);
                    shift = new Vector3(0, (0.2f * lean) + (0.03f * hang), (-0.42f * lean) - (0.06f * hang));
                    turn = new Vector3((-0.46f * lean) - (0.08f * hang), 0, 0.03f * MathF.Sin(Clock * 24) * hang);
                    open = 0.08f + (0.2f * lean);
                    raise = lean;
                    light = 0.45f + (1.4f * lean);
                    break;
                }

            case EnemyAction.Strike:
                {
                    float fall = MathF.Pow(Math.Clamp(time / 9, 0, 1), 2);
                    float land = Swell(time, 8, 11, 12, 22);
                    shift = new Vector3(0, Mathf.Lerp(0.23f, -0.3f, fall), Mathf.Lerp(-0.48f, 0.42f, fall));
                    turn = new Vector3(Mathf.Lerp(-0.54f, 0.72f, fall), 0, 0);
                    swell = 1 + (0.15f * land);
                    tall = 1 - (0.16f * land);
                    open = 0.28f + (0.5f * land);
                    raise = 1 - Between(time, 5, 9);
                    spread = 1 + (0.12f * fall);
                    light = 1.6f - fall;

                    if (time is > 8 and < 13)
                    {
                        Thud(delta);
                    }

                    break;
                }

            case EnemyAction.Recover:
                {
                    float up = Between(time, span * 0.4f, span * 0.95f);
                    float heave = MathF.Sin(time * 0.16f) * (1 - up);
                    shift = new Vector3(0, Mathf.Lerp(-0.3f, 0, up) + (0.025f * heave), 0.42f * (1 - up));
                    turn = new Vector3(Mathf.Lerp(0.72f, 0, up), 0, 0.03f * heave);
                    swell = 1 + (0.02f * heave);
                    open = 0.08f + (0.25f * (1 - up));
                    spread = 1 + (0.12f * (1 - up));
                    light = 0.25f;
                    break;
                }

            case EnemyAction.Stagger:
                {
                    float jolt = 1 - Between(time, span * 0.3f, span);
                    float hit = Swell(time, 0, 3, 5, 18);
                    turn = new Vector3((-0.3f * jolt) - (0.15f * hit), 0.15f * jolt * MathF.Sin(time * 0.3f), 0.18f * jolt * MathF.Sin(time * 0.24f));
                    shift = new Vector3(0.12f * jolt * MathF.Sin(time * 0.24f), -0.08f * jolt, -0.2f * jolt);
                    swell = 1 + (0.09f * hit);
                    tall = 1 - (0.13f * hit);
                    open = 0.1f + (0.6f * jolt);
                    raise = 0.4f * hit;
                    light = 0.25f + hit;
                    break;
                }

            case EnemyAction.Launched:
                turn = new Vector3(-0.5f, time * 0.1f, 0.3f * MathF.Sin(time * 0.2f));
                open = 0.9f;
                lost = 1;
                light = 0.3f;
                break;

            case EnemyAction.Down:
                {
                    float up = Between(time, span * 0.68f, span * 0.96f);
                    float flat = 1 - up;
                    shift = new Vector3(0, -0.52f * flat, -0.2f * flat);
                    turn = new Vector3(-0.55f * flat, 0, 0.35f * flat);
                    tall = 1 - (0.14f * flat);
                    open = 0.08f + (0.45f * flat);
                    spread = 1 + (0.22f * flat);
                    light = 0.18f;
                    break;
                }

            case EnemyAction.Dying:
                {
                    // It flares up like paper that has caught fire, sinks and crumples to nothing.
                    float flare = Swell(share, 0, 0.16f, 0.24f, 0.7f);
                    float sink = Between(share, 0.2f, 1);
                    shift = new Vector3(0, (0.1f * flare) - (0.75f * sink), 0);
                    turn = new Vector3(0.1f * MathF.Sin(share * 14), 0.8f * sink, 0.3f * sink);
                    swell = 1 + (0.12f * flare) - (0.42f * sink);
                    tall = 1 + (0.06f * flare) - (0.5f * sink);
                    open = 0.1f + (0.7f * flare);
                    spread = 1 + (0.2f * sink);
                    light = 0.4f + (2.4f * flare);
                    Embers(delta, 70 * (1 - (share * 0.6f)));
                    break;
                }

            case EnemyAction.Spawn:
                {
                    float grow = Ease(share);
                    shift = new Vector3(0, -0.6f * (1 - grow), 0);
                    swell = Mathf.Lerp(0.35f, 1, grow) + (0.12f * MathF.Sin(MathF.PI * share));
                    tall = Mathf.Lerp(0.5f, 1, grow);
                    open = 0.5f * MathF.Sin(MathF.PI * share);
                    light = 2 * MathF.Sin(MathF.PI * share);
                    break;
                }
        }

        Vector3 shake = new(rattle * MathF.Sin(Clock * 53), rattle * 0.6f * MathF.Sin(Clock * 67), 0);
        Figure.Shift(body.Trunk, shift);
        Figure.Turn(body.Trunk, turn.X * 0.35f, turn.Y, turn.Z * 0.35f);
        Figure.Shift(body.Husk, shake);
        Figure.Turn(body.Husk, turn.X * 0.65f, 0, turn.Z * 0.65f);
        Figure.Swell(body.Husk, new Vector3(swell, tall, swell));

        for (int lobe = 0; lobe < body.Lobes.Length; lobe++)
        {
            float flutter = 0.045f * MathF.Sin((Clock * 2.9f) + (lobe * 1.9f));
            float wide = open + flutter + (lobe is 0 or 4 ? mouth : 0);
            Vector3 hinge = Vector3.Up.Cross(body.Facing(lobe));

            // A lobe hangs down from its hinge, so turning it against its hinge lifts its tip outward.
            Figure[body.Lobes[lobe]].Basis = new Basis(hinge, -wide) * new Basis(body.Facing(lobe), lobe == 0 ? mouth * 0.35f : lobe == 4 ? mouth * -0.35f : 0);
        }

        for (int leg = 0; leg < body.Hips.Length; leg++)
        {
            Vector3 rest = body.Feet[leg];
            (float ahead, float lift) = Step(stride + (leg is 0 or 3 ? 0 : 0.5f), length * walk, 0.26f * walk);
            Vector3 goal = new(rest.X * spread, rest.Y + lift, (rest.Z * spread) + ahead);

            if (raise > 0 && leg < 2)
            {
                goal = goal.Lerp(new Vector3(rest.X * 0.85f, 0.95f, rest.Z + 0.35f), raise);
            }

            if (lost > 0)
            {
                goal += shift + new Vector3(0, 0.3f + (0.2f * MathF.Sin((time * 0.4f) + leg)), 0);
            }

            // While it spins its legs spin along under it, and stand again when it is done.
            Stand(body.Hips[leg], body.Knees[leg], rest - Rest(body.Knees[leg]), AttackOf(state)?.Name == "Shake Off" && state.Action != EnemyAction.Recover ? new Basis(Vector3.Up, turn.Y) * goal : goal);
        }

        glow = Mathf.Lerp(glow, light, 1 - MathF.Exp(-delta * 14));
    }

    /// <inheritdoc />
    protected override void Tint(Color flash, float fade)
    {
        base.Tint(flash, fade);
        heart.Shine(ember, 0.55f + (0.1f * glow), MathF.Min(glow, 2) * 0.4f * fade);
    }

    private Vector3 Rest(int bone)
        => body.Bones[bone].Place;

    // Torn paper and sparks out of its mouth, thrown ahead.
    private void Scraps(float delta, float rate)
    {
        for (int scrap = Due(rate, delta); scrap > 0 && Effects is { } effects; scrap--)
        {
            Vector3 way = GlobalBasis * new Vector3(effects.Between(-1.8f, 1.8f), effects.Between(-0.5f, 1.6f), effects.Between(1.5f, 4.5f));
            effects.Emit(Figure[body.Husk].GlobalTransform * new Vector3(0, -0.55f, 0.3f), way, effects.Between(0, 1) < 0.5f ? ember : paper, effects.Between(0.35f, 0.7f), effects.Between(0.06f, 0.14f), effects.Between(0, 1) < 0.5f ? SparkShape.Star : SparkShape.Soft, 6);
        }
    }

    private void Whirl(float delta, float rate)
    {
        for (int scrap = Due(rate, delta); scrap > 0 && Effects is { } effects; scrap--)
        {
            float angle = effects.Between(0, MathF.Tau);
            Vector3 outward = new(MathF.Sin(angle), 0, MathF.Cos(angle));
            effects.Emit(GlobalPosition + (outward * 1.2f) + new Vector3(0, effects.Between(0.6f, 1.2f), 0), (outward * 3) + (Vector3.Up.Cross(outward) * 5), paper, effects.Between(0.2f, 0.4f), effects.Between(0.07f, 0.15f), SparkShape.Soft);
        }
    }

    private void Thud(float delta)
    {
        for (int puff = Due(200, delta); puff > 0 && Effects is { } effects; puff--)
        {
            float angle = effects.Between(0, MathF.Tau);
            Vector3 outward = new(MathF.Sin(angle), 0, MathF.Cos(angle));
            effects.Emit(GlobalPosition + (GlobalBasis * new Vector3(0, 0.1f, 1)) + (outward * 0.7f), (outward * 4) + (Vector3.Up * 1.4f), paper with { A = 0.45f }, effects.Between(0.35f, 0.7f), effects.Between(0.16f, 0.32f), SparkShape.Glow, 2, 2.5f);
        }
    }

    private void Embers(float delta, float rate)
    {
        for (int spark = Due(rate, delta); spark > 0 && Effects is { } effects; spark--)
        {
            Vector3 aside = new(effects.Between(-0.7f, 0.7f), effects.Between(-0.5f, 0.7f), effects.Between(-0.7f, 0.7f));
            effects.Emit(Figure[body.Husk].GlobalPosition + aside, (aside * 0.6f) + (Vector3.Up * effects.Between(1, 2.8f)), effects.Between(0, 1) < 0.6f ? ember : paper, effects.Between(0.5f, 1.1f), effects.Between(0.05f, 0.12f), SparkShape.Star, -1);
        }
    }
}
