namespace Markwardt.LingeringSky;

/// <summary>A toller: it leans on its long arms while it goes, swings its bell to hurl the sound of it, and brings the whole bell down on whoever comes close.</summary>
internal sealed partial class TollerView : BeastView
{
    /// <summary>Builds the toller.</summary>
    /// <param name="definition">What kind of monster it is.</param>
    /// <param name="model">Its surface, built from its body.</param>
    /// <param name="body">How it is built.</param>
    /// <param name="kit">The shapes and materials.</param>
    /// <param name="effects">Where its sparks go, or null for none.</param>
    public TollerView(EnemyDefinition definition, PaintedModel model, TollerBody body, IModelKit kit, EffectLayer? effects)
        : base(definition, model, body, 5, effects)
    {
        this.body = body;
        tongue = new Lamp(kit) { Position = new Vector3(0, -0.85f, 0) };
        Figure[body.Clapper].AddChild(tongue);

        foreach (int side in new[] { 0, 1 })
        {
            Hang(new Lash(Figure, body.Rags[side], new Vector3(side == 0 ? 0.04f : -0.04f, -0.36f, -0.1f), 0.5f, 0.12f, 0.6f));
        }
    }

    private readonly TollerBody body;
    private readonly Lamp tongue;
    private readonly Color rose = new(1, 0.4f, 0.62f);
    private readonly Color dust = new(0.75f, 0.68f, 0.75f, 0.5f);
    private readonly float reach = 1.05f;
    private float stride;
    private float glow;

    /// <inheritdoc />
    protected override float BlendTicks => 9;

    /// <inheritdoc />
    protected override void Act(EnemyState state, float time, float span, float delta)
    {
        float share = Math.Clamp(time / span, 0, 1);
        float length = 0.7f;
        stride += delta * Pace / (2 * length);
        float walk = Math.Clamp(Pace / 1.1f, 0, 1);
        float gait = stride * MathF.Tau;
        float breath = MathF.Sin(Clock * 1.2f);

        // How the body stands, how far it is bowed, how the bell hangs off the plumb line and how the clapper hangs off that of the bell.
        Vector3 shift = new(0.05f * walk * MathF.Sin(gait), (0.02f * breath) + (0.05f * walk * MathF.Cos(gait * 2)), 0);
        float bow = 0.02f * breath;
        float neck = 0.03f * MathF.Sin((Clock * 1.2f) + 1);
        Vector2 sway = new(0.05f * MathF.Sin(Clock * 1.6f), 0.04f * MathF.Sin(Clock * 1.1f));
        sway += walk * new Vector2(0.16f * MathF.Sin(gait * 2), 0.2f * MathF.Sin(gait + 0.7f));
        float knock = 0.5f * sway.X;
        float roll = 0.05f * walk * MathF.Sin(gait);
        float twist = 0;
        Vector3[] hands = [Rest(body.Hands[0]), Rest(body.Hands[1])];
        float free = 0;
        float sink = 0;
        float light = 0.35f + (0.1f * breath);

        for (int side = 0; side < 2; side++)
        {
            (float ahead, float up) = Step(stride + (side * 0.5f), length * walk, 0.3f * walk);
            hands[side] += new Vector3(0, up, ahead);
        }

        switch (AttackOf(state)?.Name)
        {
            case "Toll" or "Peal":
                {
                    float swing = Swing(state, time, span);
                    float draw = state.Action == EnemyAction.Windup ? Between(time, 0, span * 0.7f) : 0;
                    bow = -0.12f * swing;
                    neck = -0.2f * swing;
                    shift = new Vector3(0, 0.05f * draw, -0.16f * swing);
                    sway = new Vector2(swing, 0.03f * MathF.Sin(Clock * 21) * draw);
                    knock = -0.55f * MathF.Sin(swing * 1.4f);
                    light = state.Action switch
                    {
                        EnemyAction.Windup => 0.4f + (2 * draw),
                        EnemyAction.Strike => 0.8f + (1.8f * Math.Clamp(-swing, 0, 1)),
                        _ => 0.35f
                    };
                    break;
                }

            case "Drop":
                (shift, bow, neck, sway, free, sink, light) = Drop(state, time, span, delta);
                knock = 0.3f * MathF.Sin(Clock * 9) * free;
                break;
        }

        switch (state.Action)
        {
            case EnemyAction.Stagger:
                {
                    float jolt = 1 - Between(time, span * 0.3f, span);
                    bow = -0.2f * jolt;
                    neck = -0.25f * jolt;
                    twist = 0.25f * jolt * MathF.Sin(time * 0.2f);
                    roll = 0.16f * jolt * MathF.Sin(time * 0.17f);
                    shift = new Vector3(0.1f * roll, -0.05f * jolt, -0.22f * jolt);
                    sway = new Vector2(0.75f * jolt * MathF.Cos(time * 0.26f), 0.6f * jolt * MathF.Sin(time * 0.31f));
                    knock = -sway.X;
                    free = 0.45f * jolt;
                    light = 0.2f + (0.6f * jolt * MathF.Abs(MathF.Sin(time * 0.4f)));
                    break;
                }

            case EnemyAction.Launched:
                bow = -0.35f;
                roll = 0.3f * MathF.Sin(time * 0.15f);
                sway = new Vector2(0.9f * MathF.Sin(time * 0.3f), 0.5f * MathF.Cos(time * 0.24f));
                free = 1;
                break;

            case EnemyAction.Down:
                {
                    // It sits back on the ground with its head hanging until it has gathered itself.
                    float up = Between(time, span * 0.68f, span * 0.97f);
                    float low = 1 - up;
                    shift = new Vector3(0, -0.55f * low, -0.35f * low);
                    bow = 0.16f * low;
                    neck = 0.3f * low;
                    sway = new Vector2(0.25f * low * MathF.Sin(time * 0.14f), 0.12f * low * MathF.Sin(time * 0.1f));
                    hands[0] += new Vector3(0.2f, 0, 0.1f) * low;
                    hands[1] += new Vector3(-0.2f, 0, 0.1f) * low;
                    light = 0.15f;
                    break;
                }

            case EnemyAction.Dying:
                {
                    // One last stroke of the bell, and then the body gives way under it.
                    float last = Swell(share, 0, 0.14f, 0.2f, 0.42f);
                    float fall = Between(share, 0.28f, 0.62f);
                    bow = (-0.25f * last) + (0.27f * fall);
                    neck = (-0.25f * last) + (0.22f * fall);
                    shift = new Vector3(0, (0.12f * last) - (0.37f * fall), -0.1f * last);
                    roll = 0.35f * fall;
                    sway = new Vector2((-0.9f * last) + (0.1f * fall), 0.4f * fall);
                    free = last;
                    hands[0] += new Vector3(0.35f, 0, 0.2f) * fall;
                    hands[1] += new Vector3(-0.35f, 0, 0.2f) * fall;
                    light = 0.4f + (2.2f * last);
                    Rise(delta, 60 * (1 - (0.5f * share)));
                    break;
                }

            case EnemyAction.Spawn:
                {
                    float grow = Ease(share);
                    shift = new Vector3(0, -0.8f * (1 - grow), 0);
                    bow = 0.3f * (1 - grow);
                    sway = new Vector2(0.6f * (1 - share) * MathF.Sin(time * 0.2f), 0);
                    light = 2 * MathF.Sin(MathF.PI * share);
                    break;
                }
        }

        Figure.Shift(body.Hips, shift);
        Figure.Turn(body.Hips, 0, twist * 0.4f, roll);
        Figure.Turn(body.Spine[0], bow * 1.1f, twist * 0.3f);
        Figure.Turn(body.Spine[1], bow * 0.9f, twist * 0.3f, roll * -0.3f);
        Figure.Turn(body.Spine[2], bow * 0.7f, 0, roll * -0.3f);
        Figure.Turn(body.Spine[3], neck);
        Figure.Turn(body.Spine[4], neck * 0.6f);

        // The bell hangs straight down whatever the neck does, but for its own swing.
        Quaternion carried = Quaternion.Identity;

        foreach (int bone in new[] { body.Hips, body.Spine[0], body.Spine[1], body.Spine[2], body.Spine[3], body.Spine[4] })
        {
            carried *= Figure[bone].Basis.GetRotationQuaternion();
        }

        Figure[body.Bell].Basis = new Basis(carried.Normalized().Inverse()) * Basis.FromEuler(new Vector3(sway.X, 0, sway.Y));
        Figure.Turn(body.Clapper, Math.Clamp(knock, -0.42f, 0.42f));

        for (int side = 0; side < 2; side++)
        {
            float sign = side == 0 ? 1 : -1;
            Vector3 raised = new(sign * 1.15f, 2.15f + (0.05f * MathF.Sin((Clock * 3) + side)), 0.35f);
            Vector3 goal = hands[side].Lerp(raised, free) + (shift with { Y = 0 } * (sink > 0 ? 0 : 0.35f));
            Stand(body.Arms[side], body.Elbows[side], Figure.Rest(body.Hands[side]), goal, body.Hands[side]);

            if (free > 0)
            {
                Figure[body.Hands[side]].Basis *= new Basis(Vector3.Right, -1.1f * free);
            }

            (float ahead, float up) = Step(stride + (side * 0.5f) + 0.25f, length * 0.8f * walk, 0.12f * walk);
            Stand(body.Legs[side], body.Knees[side], Figure.Rest(body.Feet[side]), Rest(body.Feet[side]) + new Vector3(0, up, ahead), body.Feet[side]);
        }

        glow = Mathf.Lerp(glow, light, 1 - MathF.Exp(-delta * 14));
    }

    /// <inheritdoc />
    protected override void Tint(Color flash, float fade)
    {
        base.Tint(flash, fade);
        tongue.Shine(rose, 0.26f + (0.14f * glow), MathF.Min(glow, 2) * 0.5f * fade);
    }

    // How far the bell is off the plumb line while it tolls: drawn back against the chest, flung ahead as each ring leaves it, and dying away after the last.
    private float Swing(EnemyState state, float time, float span)
    {
        bool isPeal = AttackOf(state)?.Name == "Peal";

        switch (state.Action)
        {
            case EnemyAction.Windup:
                {
                    float first = -0.4f * Swell(time, 0, span * 0.22f, span * 0.22f, span * 0.42f);
                    return first + (0.55f * Between(time, span * 0.28f, span * 0.8f));
                }

            case EnemyAction.Strike when isPeal && time > 6:
                return -0.28f - (0.82f * MathF.Cos((time - 6) / 40 * MathF.Tau));

            case EnemyAction.Strike:
                return time < 6 ? Mathf.Lerp(0.55f, -1.1f, Between(time, 0, 6)) : -1.1f * MathF.Cos((time - 6) * 0.11f) * MathF.Exp((time - 6) * -0.02f);

            default:
                return 0.55f * MathF.Exp(time * -0.05f) * MathF.Cos((time * 0.13f) + (isPeal ? 0.6f : 1.2f));
        }
    }

    // It rises as high as it can with its arms thrown wide, falls onto the bell, and has to pull it out of the ground again.
    private (Vector3 Shift, float Bow, float Neck, Vector2 Sway, float Free, float Sink, float Light) Drop(EnemyState state, float time, float span, float delta)
    {
        Vector3 struck = new(0, -0.02f, 0.18f);
        float low = 0.47f;

        switch (state.Action)
        {
            case EnemyAction.Windup:
                {
                    float rise = Between(time, 0, span * 0.62f);
                    float hang = Between(time, span * 0.62f, span);
                    return (new Vector3(0, 0.12f * rise, (-0.12f * rise) - (0.08f * hang)), (-0.26f * rise) - (0.05f * hang), (-0.62f * rise) - (0.06f * hang), new Vector2((-0.5f * rise) + (0.05f * hang * MathF.Sin(Clock * 38)), 0), rise, 0, 0.4f + rise + (1.2f * hang));
                }

            case EnemyAction.Strike:
                {
                    float fall = MathF.Pow(Math.Clamp(time / 5.5f, 0, 1), 1.7f);
                    float jar = MathF.Exp(MathF.Max(time - 6, 0) * -0.16f) * MathF.Sin(time * 1.9f) * (time > 6 ? 0.03f : 0);

                    if (time is > 5 and < 9)
                    {
                        Dust(delta);
                    }

                    return (new Vector3(0, 0.12f, -0.2f).Lerp(struck, fall) + new Vector3(0, jar, 0), Mathf.Lerp(-0.31f, low, fall), Mathf.Lerp(-0.68f, 0.08f, fall), new Vector2(Mathf.Lerp(-0.5f, 0, fall), jar), 1 - Between(time, 1, 6), 1, 2.4f * (1 - Between(time, 6, 20)));
                }

            default:
                {
                    float pull = MathF.Pow(MathF.Max(MathF.Sin(time * 0.21f), 0), 2) * (time < span * 0.6f ? 1 : 0);
                    float up = Between(time, span * 0.62f, span * 0.96f);
                    float loose = up > 0 ? 0.5f * MathF.Sin((time - (span * 0.62f)) * 0.22f) * (1 - (up * 0.7f)) : 0;
                    return (struck.Lerp(Vector3.Zero, up) + new Vector3(0, 0, -0.07f * pull), Mathf.Lerp(low, 0, up) - (0.03f * pull), Mathf.Lerp(0.08f, 0, up) - (0.05f * pull), new Vector2(loose, 0.05f * pull * MathF.Sin(time * 0.6f)), 0, 1 - up, 0.2f);
                }
        }
    }

    private Vector3 Rest(int bone)
        => body.Bones[bone].Place;

    private void Dust(float delta)
    {
        for (int puff = Due(260, delta); puff > 0 && Effects is { } effects; puff--)
        {
            float angle = effects.Between(0, MathF.Tau);
            Vector3 outward = new(MathF.Sin(angle), 0, MathF.Cos(angle));
            effects.Emit(GlobalPosition + (GlobalBasis * new Vector3(0, 0.12f, reach + 0.4f)) + (outward * 0.55f), (outward * 5) + (Vector3.Up * effects.Between(0.8f, 2.4f)), dust, effects.Between(0.35f, 0.75f), effects.Between(0.16f, 0.34f), SparkShape.Glow, 2, 2.5f);
        }
    }

    private void Rise(float delta, float rate)
    {
        for (int spark = Due(rate, delta); spark > 0 && Effects is { } effects; spark--)
        {
            Vector3 aside = new(effects.Between(-0.45f, 0.45f), effects.Between(-0.8f, 0.4f), effects.Between(-0.45f, 0.45f));
            effects.Emit(Figure[body.Spine[2]].GlobalPosition + aside, (aside * 0.4f) + (Vector3.Up * effects.Between(0.8f, 2.2f)), rose, effects.Between(0.5f, 1), effects.Between(0.05f, 0.12f), SparkShape.Star, -1);
        }
    }
}
