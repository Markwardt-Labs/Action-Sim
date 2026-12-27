namespace Markwardt.LingeringSky;

/// <summary>
/// A heavy sack on its rope: a pendulum with a will of its own. It is drawn back a long way before it comes, swings on by its own weight
/// afterwards, and gives way to every blow.
/// </summary>
internal sealed partial class SackView : BeastView
{
    /// <summary>Hangs up the sack.</summary>
    /// <param name="definition">What kind of monster it is.</param>
    /// <param name="model">Its surface, built from its body.</param>
    /// <param name="body">How it is built.</param>
    /// <param name="effects">Where the sand goes that it loses, or null for none.</param>
    public SackView(EnemyDefinition definition, PaintedModel model, SackBody body, EffectLayer? effects)
        : base(definition, model, body, 5, effects)
    {
        this.body = body;

        foreach (int[] end in body.Ends)
        {
            Vector3 way = body.Bones[end[2]].Place - body.Bones[end[1]].Place;
            Hang(new Lash(Figure, end, way * 0.8f, 0.8f, 0.1f, 0.8f));
        }
    }

    private readonly SackBody body;
    private readonly Color sand = new(0.96f, 0.82f, 0.55f, 0.95f);
    private readonly Color dust = new(0.85f, 0.78f, 0.72f, 0.4f);
    private Vector2 lean;
    private Vector2 rate;
    private Vector2 bend;
    private Vector2 bendRate;
    private float wobble;
    private float twist;
    private int blows;
    private int struck = int.MinValue;

    /// <summary>Nothing needs to be blended, since the rope always goes on from where it is.</summary>
    protected override float BlendTicks => 0;

    /// <inheritdoc />
    public override void Hurt()
    {
        base.Hurt();
        blows++;
        Push(new Vector2(0.45f * MathF.Sin(blows * 2.4f), -1.5f));
    }

    /// <inheritdoc />
    protected override void Act(EnemyState state, float time, float span, float delta)
    {
        Vector2 before = rate;

        if (state.Action is EnemyAction.Stagger or EnemyAction.Launched && state.ActionStart != struck)
        {
            struck = state.ActionStart;
            Push(new Vector2(0.7f * MathF.Sin(blows * 1.7f), -1.7f));
        }

        if (HasJumped)
        {
            lean = Vector2.Zero;
            rate = Vector2.Zero;
        }

        float back = 0.84f;
        float ahead = 0.64f;

        switch (state.Action)
        {
            case EnemyAction.Windup:
                {
                    // Something draws it back, slowly and further than a sack has any reason to go, and there it hangs and trembles.
                    float draw = Between(time, 0, span * 0.72f);
                    float tense = Between(time, span * 0.6f, span);
                    Vector2 goal = new(0.014f * tense * MathF.Sin(Clock * 45), (-back * draw) + (0.012f * tense * MathF.Sin(Clock * 38)));
                    Vector2 last = lean;
                    lean = lean.Lerp(goal, 1 - MathF.Exp(-delta * 14));
                    rate = delta > 0 ? (lean - last) / delta : rate;
                    Crumble(delta, 12 * tense);
                    break;
                }

            case EnemyAction.Strike when time < 15:
                {
                    float share = time / 15;
                    float swung = 0.5f - (0.5f * MathF.Cos(MathF.PI * share));
                    lean = new Vector2(Mathf.Lerp(lean.X, 0, share), Mathf.Lerp(-back, ahead, swung));
                    rate = new Vector2(0, (back + ahead) * MathF.PI * 2 * MathF.Sin(MathF.PI * share));
                    Leak(delta, 70);
                    break;
                }

            default:
                Dangle(delta, state.Action == EnemyAction.Recover ? 1.1f : 0.65f);
                break;
        }

        // The sack comes after its rope: whatever speeds the rope up bends it back at the knot for a moment.
        Vector2 jerk = (rate - before).LimitLength(1.2f);
        bendRate += (jerk * -0.55f) - (((bend * 90) + (bendRate * 7)) * MathF.Min(delta, 0.05f));
        bend = (bend + (bendRate * MathF.Min(delta, 0.05f))).LimitLength(0.32f);
        wobble *= MathF.Exp(-delta * 5);
        twist = (0.12f * MathF.Sin(Clock * 0.7f)) + (0.3f * wobble * MathF.Sin(Clock * 9));
        float squash = 0.085f * wobble * MathF.Sin(Clock * 27);
        float away = state.Action == EnemyAction.Spawn ? 1 - Ease(time / span) : 0;
        Figure.Shift(body.Hook, new Vector3(0, away * 1.4f, 0));
        Figure.Turn(body.Rope, -lean.Y, twist * 0.5f, lean.X);
        Figure.Turn(body.Neck, -bend.Y, twist, bend.X);
        Figure.Turn(body.Belly, -0.35f * bend.Y, 0, 0.35f * bend.X);
        Figure.Swell(body.Belly, new Vector3(1 + squash, 1 - squash, 1 + (squash * 0.6f)));
    }

    // Left alone it swings as heavy things do, and never quite comes to rest.
    private void Dangle(float delta, float drag)
    {
        Vector2 draft = new(0.055f * MathF.Sin(Clock * 0.9f), 0.07f * MathF.Sin(Clock * 1.23f));

        // Short steps keep the swing even when a frame takes long.
        for (float left = MathF.Min(delta, 0.1f); left > 0; left -= 0.008f)
        {
            float step = MathF.Min(left, 0.008f);
            rate += (((lean - draft) * -9.5f) - (rate * drag)) * step;
            lean = (lean + (rate * step)).LimitLength(1.1f);
        }
    }

    // The further away it already is, the less a blow drives it, so that one who keeps striking keeps it in front of them.
    private void Push(Vector2 push)
    {
        push *= Math.Clamp(1 + (lean.Y / 0.32f), 0, 1);
        rate = new Vector2(rate.X + push.X, MathF.Max(rate.Y + push.Y, -1.8f));
        bendRate -= push * 0.9f;
        wobble = 1;
        Leak(1, 9);
    }

    // A little sand out of the seam at the bottom.
    private void Leak(float delta, float rateOfGrains)
    {
        for (int grain = Due(rateOfGrains, delta); grain > 0 && Effects is { } effects; grain--)
        {
            Vector3 from = Figure[body.Belly].GlobalTransform * new Vector3(effects.Between(-0.12f, 0.12f), -0.66f, effects.Between(-0.12f, 0.12f));
            effects.Emit(from, new Vector3(effects.Between(-0.5f, 0.5f), effects.Between(-0.4f, 0.6f), effects.Between(-0.5f, 0.5f)), sand, effects.Between(0.4f, 0.8f), effects.Between(0.025f, 0.06f), SparkShape.Soft, 6);
        }
    }

    // Dust from the ceiling, where the hook works in its hole.
    private void Crumble(float delta, float rateOfDust)
    {
        for (int flake = Due(rateOfDust, delta); flake > 0 && Effects is { } effects; flake--)
        {
            Vector3 from = Figure[body.Hook].GlobalPosition + new Vector3(effects.Between(-0.12f, 0.12f), 0, effects.Between(-0.12f, 0.12f));
            effects.Emit(from, new Vector3(0, -0.4f, 0), dust, effects.Between(0.6f, 1.2f), effects.Between(0.04f, 0.1f), SparkShape.Soft, 1.5f);
        }
    }
}
