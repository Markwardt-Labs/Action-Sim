namespace Markwardt.LingeringSky;

/// <summary>A longjaw: it walks on two fins and drags the rest behind it, throws itself forward on its belly, whips its tail around and snaps.</summary>
internal sealed partial class LongjawView : BeastView
{
    /// <summary>Builds the longjaw.</summary>
    /// <param name="definition">What kind of monster it is.</param>
    /// <param name="model">Its surface, built from its body.</param>
    /// <param name="body">How it is built.</param>
    /// <param name="kit">The shapes and materials.</param>
    /// <param name="effects">Where its sparks go, or null for none.</param>
    public LongjawView(EnemyDefinition definition, PaintedModel model, LongjawBody body, IModelKit kit, EffectLayer? effects)
        : base(definition, model, body, 3, effects)
    {
        this.body = body;

        for (int side = 0; side < 2; side++)
        {
            eyes[side] = new Lamp(kit) { Position = body.Eye with { X = body.Eye.X * (side == 0 ? 1.15f : -1.15f) } };
            Figure[body.Head].AddChild(eyes[side]);
            Hang(new Lash(Figure, body.Ribbons[side], new Vector3(side == 0 ? 0.04f : -0.04f, -0.06f, -0.3f), 0.8f, 0.2f, 0.3f, 0.06f));
        }
    }

    private readonly LongjawBody body;
    private readonly Lamp[] eyes = new Lamp[2];
    private readonly Color mint = new(0.4f, 1, 0.8f);
    private readonly Color dust = new(0.78f, 0.68f, 0.6f, 0.5f);
    private float stride;
    private float glow;

    /// <inheritdoc />
    protected override void Act(EnemyState state, float time, float span, float delta)
    {
        float share = Math.Clamp(time / span, 0, 1);
        float walk = Math.Clamp(Pace / 2.4f, 0, 1.3f);
        stride += delta * (1.2f + (Pace * 2.1f));
        float step = MathF.Sin(stride);
        float breath = MathF.Sin(Clock * 1.8f);
        Vector3 shift = new(0, (0.03f * walk * MathF.Abs(MathF.Cos(stride))) + (0.012f * breath), 0);
        Vector3 turn = new(0, 0.1f * walk * step, 0.06f * walk * step);
        Vector3 neck = new(-0.05f + (0.03f * breath), -0.16f * walk * step, -0.05f * walk * step);
        float bite = 0.05f + (0.035f * MathF.Max(breath, 0));
        float curl = 0.09f * MathF.Sin(Clock * 0.9f);
        float wave = 0.09f + (0.11f * walk);
        float lift = 0;
        Vector3 reach = new(0.5f * walk, 0.35f * walk, 0);
        float fold = 0;
        float light = 0.35f + (0.1f * breath);

        switch (AttackOf(state)?.Name)
        {
            case "Lunge" or "Double Lunge" or "Second Lunge":
                (shift, turn, neck, bite, curl, wave, lift, fold, light) = Lunge(state, time, span, delta);
                reach = Vector3.Zero;
                break;

            case "Tail Sweep":
                {
                    // The whole body winds up around its shoulders, and then the tail comes around with all of it.
                    float coil = state.Action == EnemyAction.Windup ? Between(time, 0, span * 0.6f) : state.Action == EnemyAction.Strike ? 1 - Between(time, 0, 5) : 0;
                    float spin = state.Action == EnemyAction.Strike ? MathF.Tau * Between(time, 1, 21) : 0;
                    float whip = state.Action == EnemyAction.Strike ? Swell(time, 1, 7, 15, 24) : 0;
                    turn = new Vector3(0.05f * coil, (-0.55f * coil) + spin, -0.16f * coil);
                    neck = new Vector3(-0.25f * coil, (0.55f * coil) - (0.35f * whip), 0);
                    curl = (0.62f * coil) - (0.42f * whip);
                    lift = (0.12f * coil) + (0.05f * whip);
                    shift = new Vector3(0, -0.05f * coil, 0);
                    bite = 0.12f + (0.45f * whip) + (state.Action == EnemyAction.Windup ? 0.1f * MathF.Sin(Clock * 30) * coil : 0);
                    wave = 0.04f;
                    reach = Vector3.Zero;
                    light = 0.4f + (1.2f * coil) + whip;

                    if (state.Action == EnemyAction.Recover)
                    {
                        float sway = 1 - Between(time, 0, span);
                        turn = new Vector3(0, 0.12f * sway * MathF.Sin(time * 0.2f), 0.12f * sway * MathF.Sin(time * 0.24f));
                        neck = new Vector3(0.22f * sway, 0.25f * sway * MathF.Sin(time * 0.2f), 0);
                        bite = 0.2f * sway;
                    }

                    if (whip > 0.3f)
                    {
                        Dust(delta, 90, Figure[body.Tail[3]].GlobalPosition with { Y = GlobalPosition.Y });
                    }

                    break;
                }

            case "Snap":
                {
                    float draw = state.Action == EnemyAction.Windup ? Between(time, 0, span * 0.5f) : state.Action == EnemyAction.Strike ? 1 - Between(time, 0, 4) : 0;
                    float thrust = state.Action == EnemyAction.Strike ? Between(time, 0, 5) : state.Action == EnemyAction.Recover ? 1 - Between(time, 6, span * 0.8f) : 0;
                    float shut = state.Action == EnemyAction.Strike ? Between(time, 4, 6.5f) : 1;
                    shift = new Vector3(0, (0.06f * draw) - (0.05f * thrust), (-0.28f * draw) + (0.3f * thrust));
                    turn = new Vector3((-0.2f * draw) + (0.07f * thrust), 0, 0);
                    neck = new Vector3((-0.42f * draw) + (0.16f * thrust), 0, state.Action == EnemyAction.Windup ? 0.04f * draw * MathF.Sin(Clock * 34) : 0);
                    bite = state.Action == EnemyAction.Windup ? 0.1f + (0.75f * draw) : state.Action == EnemyAction.Strike ? 0.85f * (1 - shut) : 0.02f;
                    curl = 0.2f * draw;
                    reach = new Vector3(-0.25f * draw, 0, 0);
                    light = 0.4f + (1.3f * draw) + (0.8f * thrust);
                    break;
                }
        }

        switch (state.Action)
        {
            case EnemyAction.Stagger:
                {
                    float jolt = 1 - Between(time, span * 0.25f, span);
                    turn = new Vector3(-0.3f * jolt, 0.25f * jolt, 0.2f * jolt * MathF.Sin(time * 0.3f));
                    neck = new Vector3(-0.45f * jolt, 0.4f * jolt * MathF.Sin((time * 0.22f) + 1), 0);
                    shift = new Vector3(0, 0.08f * jolt, -0.1f * jolt);
                    bite = 0.65f * jolt;
                    curl = 0.4f * jolt * MathF.Sin(time * 0.2f);
                    fold = -0.35f * jolt;
                    light = 0.15f;
                    break;
                }

            case EnemyAction.Launched:
                turn = new Vector3(-0.4f, 0, time * 0.14f);
                bite = 0.8f;
                fold = -0.6f;
                curl = 0.3f * MathF.Sin(time * 0.3f);
                light = 0.15f;
                break;

            case EnemyAction.Down:
                {
                    float up = Between(time, span * 0.7f, span * 0.96f);
                    turn = new Vector3(0, 0, MathF.PI * 0.86f * (1 - up));
                    shift = new Vector3(0, -0.12f * (1 - up), 0);
                    neck = new Vector3(0.3f * (1 - up), 0.2f * MathF.Sin(time * 0.15f) * (1 - up), 0);
                    bite = 0.35f * (1 - up);
                    fold = 0.4f * MathF.Sin(time * 0.3f) * (1 - up);
                    curl = 0.25f * MathF.Sin(time * 0.13f);
                    light = 0.12f;
                    break;
                }

            case EnemyAction.Dying:
                {
                    // It rears up once more, comes down flat on its belly and goes out.
                    float rear = Swell(share, 0, 0.18f, 0.3f, 0.5f);
                    float fall = Between(share, 0.3f, 0.6f);
                    turn = new Vector3((-0.55f * rear) + (0.03f * fall), 0.2f * rear, 0.05f * fall);
                    neck = new Vector3((-0.4f * rear) + (0.12f * fall), 0.35f * fall, 0.22f * fall);
                    shift = new Vector3(0, (0.16f * rear) - (0.09f * fall), -0.2f * rear);
                    bite = 0.85f * MathF.Max(rear, 0.3f * fall);
                    curl = (0.5f * rear) - (0.25f * fall);
                    fold = (-0.5f * rear) + (0.7f * fall);
                    wave = 0.02f;
                    light = 1.2f * (1 - fall);
                    break;
                }

            case EnemyAction.Spawn:
                shift = new Vector3(0, -0.7f * (1 - Ease(share)), 0);
                neck = new Vector3(-0.6f * MathF.Sin(MathF.PI * share), 0, 0);
                bite = 0.8f * MathF.Sin(MathF.PI * share);
                light = 1.5f * MathF.Sin(MathF.PI * share);
                break;
        }

        Figure.Shift(body.Trunk, shift);
        Figure.Turn(body.Trunk, turn.X, turn.Y, turn.Z);
        Figure.Turn(body.Chest, neck.X * 0.45f, (neck.Y * 0.4f) - (0.35f * curl), neck.Z);
        Figure.Turn(body.Head, neck.X * 0.55f, (neck.Y * 0.6f) - (0.25f * curl), 0);
        Figure.Turn(body.Jaw, bite);

        for (int link = 0; link < body.Tail.Length; link++)
        {
            float sway = wave * (0.6f + (link * 0.35f)) * MathF.Sin(stride - 0.6f - (link * 0.8f));
            Figure.Turn(body.Tail[link], (link == 0 ? lift * 1.6f : lift * 0.7f) - (turn.X * (link < 2 ? 0.5f : 0)), curl + sway);
        }

        for (int side = 0; side < 2; side++)
        {
            float sign = side == 0 ? 1 : -1;
            float swing = MathF.Sin(stride + (side * MathF.PI));
            float raise = MathF.Max(MathF.Cos(stride + (side * MathF.PI)), 0) * reach.Y;

            // The fins stay on the ground while the body goes up and down above them.
            float level = -turn.X - (neck.X * 0.45f);
            Figure.Turn(body.Arms[side], (level * 0.6f) - (0.2f * raise), sign * ((-swing * reach.X) + (fold * 1.25f)), sign * ((raise * 0.8f) + (shift.Y * -1.2f) + (fold > 0 ? 0.2f * fold : -0.7f * fold)));
            Figure.Turn(body.Hands[side], (level * 0.4f) + (raise * 0.5f), sign * swing * reach.X * 0.5f, sign * ((raise * -0.5f) + (shift.Y * 1.2f)));
        }

        glow = Mathf.Lerp(glow, light, 1 - MathF.Exp(-delta * 14));
    }

    /// <inheritdoc />
    protected override void Tint(Color flash, float fade)
    {
        base.Tint(flash, fade);

        foreach (Lamp eye in eyes)
        {
            eye.Shine(mint, 0.09f + (0.06f * glow), MathF.Min(glow, 1.6f) * 0.45f * fade);
        }
    }

    // It pushes itself back on its fins with the jaw wide open, lies down flat, slides on its belly and stays there out of breath.
    private (Vector3 Shift, Vector3 Turn, Vector3 Neck, float Bite, float Curl, float Wave, float Lift, float Fold, float Light) Lunge(EnemyState state, float time, float span, float delta)
    {
        if (state.Action == EnemyAction.Windup)
        {
            float rear = Swell(time, 0, span * 0.4f, span * 0.55f, span * 0.85f);
            float low = Between(time, span * 0.55f, span * 0.85f);
            float back = Between(time, 0, span * 0.7f);
            float shiver = low * 0.025f * MathF.Sin(Clock * 60);
            return (new Vector3(shiver, (0.14f * rear) - (0.13f * low), -0.5f * back), new Vector3((-0.34f * rear) + (0.03f * low), 0, 0), new Vector3((-0.55f * rear) - (0.05f * low), 0, 0), (0.85f * rear) + (0.3f * low), 0.5f * low * MathF.Sin(1.2f + (Clock * 7)) * 0.6f, 0.05f, (0.1f * rear) + (0.12f * low), -0.55f * back, 0.4f + (0.9f * rear) + (1.6f * low));
        }

        int slide = AttackOf(state)?.MoveTicks ?? 36;

        if (state.Action == EnemyAction.Strike)
        {
            float shoot = Between(time, 0, 5);
            float shut = Between(time, slide - 3, slide + 1);
            Dust(delta, time < slide ? 110 : 30, Figure[body.Trunk].GlobalPosition with { Y = GlobalPosition.Y });
            return (new Vector3(0, -0.15f, Mathf.Lerp(-0.5f, 0.1f, shoot)), new Vector3(0.02f, 0, 0.06f * MathF.Sin(Clock * 22)), new Vector3(-0.1f, 0, 0), (0.62f * shoot * (1 - shut)) + (0.3f * (1 - shoot)), 0, Mathf.Lerp(0.05f, 0.2f, shoot), 0.05f, Mathf.Lerp(-0.55f, 0.95f, shoot), 2 * (1 - shut));
        }

        // Before a second lunge there is no rest, so there the recovery is never seen.
        float up = Between(time, span * 0.62f, span * 0.97f);
        float gasp = MathF.Max(MathF.Sin(time * 0.2f), 0) * (1 - up);
        return (new Vector3(0, Mathf.Lerp(-0.17f, 0, up) + (0.02f * gasp), 0.1f * (1 - up)), new Vector3(0.02f * (1 - up), 0, 0.1f * (1 - up)), new Vector3(Mathf.Lerp(0.16f, -0.05f, up) - (0.05f * gasp), 0.1f * (1 - up), 0), 0.05f + (0.28f * gasp), 0.1f * (1 - up), 0.04f, 0, 0.75f * (1 - up), Mathf.Lerp(0.12f, 0.35f, up));
    }

    private void Dust(float delta, float rate, Vector3 place)
    {
        for (int puff = Due(rate, delta); puff > 0 && Effects is { } effects; puff--)
        {
            Vector3 aside = new(effects.Between(-0.45f, 0.45f), effects.Between(0, 0.15f), effects.Between(-0.7f, 0.7f));
            effects.Emit(place + aside, new Vector3(aside.X * 4, effects.Between(0.6f, 1.8f), aside.Z), dust, effects.Between(0.35f, 0.75f), effects.Between(0.14f, 0.32f), SparkShape.Glow, 0, 2, 0.4f);
        }
    }
}
