namespace Markwardt.LingeringSky;

/// <summary>A darter: it swims a hand above the ground, coils back like a spring, darts, and lies on its side for a while when it missed.</summary>
internal sealed partial class DarterView : BeastView
{
    /// <summary>Builds the darter.</summary>
    /// <param name="definition">What kind of monster it is.</param>
    /// <param name="model">Its surface, built from its body.</param>
    /// <param name="body">How it is built.</param>
    /// <param name="kit">The shapes and materials.</param>
    /// <param name="effects">Where its sparks go, or null for none.</param>
    public DarterView(EnemyDefinition definition, PaintedModel model, DarterBody body, IModelKit kit, EffectLayer? effects)
        : base(definition, model, body, 2, effects)
    {
        this.body = body;

        for (int side = 0; side < 2; side++)
        {
            eyes[side] = new Lamp(kit) { Position = body.Eye with { X = body.Eye.X * (side == 0 ? 1.2f : -1.2f) } };
            Figure[body.Head].AddChild(eyes[side]);
        }
    }

    private readonly DarterBody body;
    private readonly Lamp[] eyes = new Lamp[2];
    private readonly Color ember = new(1, 0.7f, 0.25f);
    private readonly Color dust = new(0.62f, 0.52f, 0.72f, 0.5f);
    private float stroke;
    private float glow;

    /// <inheritdoc />
    protected override void Act(EnemyState state, float time, float span, float delta)
    {
        float share = Math.Clamp(time / span, 0, 1);
        float swim = Math.Clamp(Pace / 2.4f, 0, 1.6f);
        stroke += delta * (2.6f + (swim * 7));
        float wave = 0.11f + (0.13f * MathF.Min(swim, 1));
        float height = 0.035f * MathF.Sin(Clock * 2.1f);
        float ahead = 0;
        float bite = 0.07f + (0.04f * MathF.Sin(Clock * 1.7f));
        float curl = 0;
        float pitch = 0;
        float roll = 0.05f * MathF.Sin(Clock * 1.3f);
        float yaw = 0;
        float spread = 0.1f * MathF.Sin(Clock * 2.6f);
        float long1 = 1;
        float light = 0.35f + (0.12f * MathF.Sin(Clock * 3));

        switch (state.Action)
        {
            case EnemyAction.Windup:
                {
                    // It draws itself back into the shape of an S, holds there and shines, and then trembles before it lets go.
                    float coil = Between(time, 0, span * 0.55f);
                    float tense = Between(time, span * 0.6f, span);
                    curl = coil * (1.05f + (0.1f * tense));
                    ahead = (-0.34f * coil) - (0.1f * tense);
                    height = Mathf.Lerp(height, -0.14f, coil);
                    pitch = -0.1f * coil;
                    wave *= 1 - (0.8f * coil);
                    yaw = 0.03f * tense * MathF.Sin(Clock * 70);
                    spread = 0.75f * coil;
                    bite = 0.08f + (0.24f * tense);
                    light = 0.5f + (1.1f * coil) + (1.6f * tense);
                    break;
                }

            case EnemyAction.Strike:
                {
                    float shoot = Between(time, 0, 3);
                    float brake = Between(time, 18, 25);
                    ahead = Mathf.Lerp(-0.44f, 0.18f, shoot) * (1 - brake);
                    height = Mathf.Lerp(-0.14f, -0.02f, shoot) - (0.09f * brake);
                    long1 = 1 + (0.17f * Swell(time, 0, 4, 15, 21));
                    curl = 0.95f * (1 - shoot);
                    wave = Mathf.Lerp(0.04f, 0.5f, brake);
                    stroke += delta * 16;
                    bite = Mathf.Lerp(0.34f, 0.7f, shoot) * (1 - Between(time, 17, 20));
                    spread = Mathf.Lerp(-0.7f, 0.9f, brake);
                    pitch = 0.16f * brake;
                    roll = 0.9f * brake;
                    light = 2.4f - (1.9f * brake);
                    Trail(delta, time < 19 ? 90 : 60, time < 19);
                    break;
                }

            case EnemyAction.Recover:
                {
                    // It lies on its side, slaps the ground with its tail and gasps, and rolls back onto its belly at last.
                    float up = Between(time, span * 0.76f, span * 0.96f);
                    float slap = MathF.Pow(MathF.Max(MathF.Sin((time * 0.19f) + 0.6f), 0), 3) * (1 - up);
                    roll = Mathf.Lerp(1.42f, 0, up) + (0.12f * slap);
                    height = Mathf.Lerp(-0.2f + (0.05f * slap), 0, up);
                    wave = 0.1f;
                    curl = -0.42f * slap;
                    pitch = Mathf.Lerp(0.06f, 0, up);
                    bite = Mathf.Lerp(0.16f + (0.2f * MathF.Max(MathF.Sin(time * 0.24f), 0)), 0.08f, up);
                    spread = 0.25f + (0.3f * MathF.Sin(time * 0.24f));
                    light = Mathf.Lerp(0.12f, 0.4f, up);
                    break;
                }

            case EnemyAction.Stagger:
                {
                    float jolt = 1 - Between(time, 0, span);
                    pitch = -0.55f * jolt;
                    curl = -0.8f * jolt * MathF.Cos(time * 0.35f);
                    roll = 0.5f * jolt;
                    height = 0.1f * jolt;
                    bite = 0.12f + (0.6f * jolt);
                    spread = 0.8f * jolt;
                    light = 0.2f;
                    break;
                }

            case EnemyAction.Launched:
                roll = time * 0.24f;
                pitch = -0.5f;
                curl = 0.8f * MathF.Sin(time * 0.3f);
                bite = 0.6f;
                spread = 0.8f;
                light = 0.15f;
                break;

            case EnemyAction.Down:
                {
                    float up = Between(time, span * 0.7f, span * 0.96f);
                    roll = Mathf.Lerp(1.5f, 0, up);
                    height = Mathf.Lerp(-0.21f, 0, up);
                    curl = 0.25f * MathF.Sin(time * 0.3f) * (1 - up);
                    wave = 0.05f;
                    bite = 0.2f;
                    light = 0.12f;
                    break;
                }

            case EnemyAction.Dying:
                roll = MathF.PI * Between(share, 0, 0.55f);
                height = Mathf.Lerp(-0.1f, 0.55f, Ease(share));
                pitch = -0.3f * share;
                curl = 0.5f * MathF.Sin(time * 0.2f);
                bite = 0.5f;
                spread = 0.6f;
                wave = 0.03f;
                light = 0.6f * (1 - share);
                Dissolve(delta, share);
                break;

            case EnemyAction.Spawn:
                height = Mathf.Lerp(-0.25f, 0, Ease(share));
                curl = 1.2f * (1 - Ease(share));
                light = 2 * MathF.Sin(MathF.PI * share);
                break;
        }

        Figure.Shift(body.Trunk, new Vector3(0, height, ahead));
        Figure.Turn(body.Trunk, pitch, yaw + (0.1f * curl), roll);
        Figure.Turn(body.Chest, 0, (0.75f * curl) - (0.5f * wave * MathF.Sin(stroke + 0.6f)));
        Figure.Turn(body.Head, -0.08f * MathF.Max(curl, 0), (-0.75f * curl) - (0.5f * wave * MathF.Sin(stroke + 1)));
        Figure.Turn(body.Jaw, bite);

        for (int link = 0; link < body.Tail.Length; link++)
        {
            float bend = link switch { 0 => 0.75f, 1 => 0.85f, 2 => -0.65f, _ => -0.9f };
            Figure.Turn(body.Tail[link], 0, (bend * curl) + (wave * (0.7f + (link * 0.5f)) * MathF.Sin(stroke - (link * 0.85f))));
        }

        for (int side = 0; side < 2; side++)
        {
            float sign = side == 0 ? 1 : -1;
            float beat = 0.22f * MathF.Sin((stroke * 0.5f) + (side * 0.6f));
            Figure.Turn(body.Fins[side], 0, sign * -0.45f * MathF.Max(-spread, 0), sign * ((spread * 0.7f) + beat));
        }

        if (long1 > 1)
        {
            Figure.Swell(body.Trunk, new Vector3(1 / MathF.Sqrt(long1), 1 / MathF.Sqrt(long1), long1));
        }

        glow = Mathf.Lerp(glow, light, 1 - MathF.Exp(-delta * 16));
    }

    /// <inheritdoc />
    protected override void Tint(Color flash, float fade)
    {
        base.Tint(flash, fade);

        foreach (Lamp eye in eyes)
        {
            eye.Shine(ember, 0.08f + (0.045f * glow), MathF.Min(glow, 1.5f) * 0.42f * fade);
        }
    }

    // Embers from its fins while it flies, and dust from under it while it skids.
    private void Trail(float delta, float rate, bool isFlying)
    {
        for (int spark = Due(rate, delta); spark > 0 && Effects is { } effects; spark--)
        {
            Vector3 aside = new(effects.Between(-0.2f, 0.2f), effects.Between(0, 0.4f), effects.Between(-0.2f, 0.2f));

            if (isFlying)
            {
                effects.Emit(Figure[body.Tail[1]].GlobalPosition + aside, Vector3.Up * 0.4f, ember, effects.Between(0.2f, 0.45f), effects.Between(0.04f, 0.1f), SparkShape.Star);
            }
            else
            {
                effects.Emit(GlobalPosition + aside, (aside * 3) + (Vector3.Up * 0.8f), dust, effects.Between(0.3f, 0.6f), effects.Between(0.12f, 0.26f), SparkShape.Glow, 0, 2, 0.3f);
            }
        }
    }

    private void Dissolve(float delta, float share)
    {
        for (int spark = Due(50 * (1 - share), delta); spark > 0 && Effects is { } effects; spark--)
        {
            Vector3 aside = new(effects.Between(-0.15f, 0.15f), effects.Between(-0.15f, 0.15f), effects.Between(-0.15f, 0.15f));
            effects.Emit(Figure[body.Tail[Math.Min((int)effects.Between(0, 4), 3)]].GlobalPosition + aside, Vector3.Up * effects.Between(0.6f, 1.6f), ember, effects.Between(0.4f, 0.8f), effects.Between(0.04f, 0.09f), SparkShape.Star);
        }
    }
}
