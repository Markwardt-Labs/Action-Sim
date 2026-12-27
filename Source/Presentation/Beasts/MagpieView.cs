namespace Markwardt.LingeringSky;

/// <summary>
/// The Magpie: it struts and cocks its head, strikes with its beak, its wings and the treasure on its tail, dives out of the sky, and
/// forgets the fight for a moment whenever it is reminded of what it has collected. When it is beaten it sheds its light and flies away.
/// </summary>
internal sealed partial class MagpieView : BeastView
{
    /// <summary>Builds the Magpie.</summary>
    /// <param name="definition">What kind of monster it is.</param>
    /// <param name="model">Its surface, built from its body.</param>
    /// <param name="body">How it is built.</param>
    /// <param name="kit">The shapes and materials.</param>
    /// <param name="effects">Where its sparks go, or null for none.</param>
    public MagpieView(EnemyDefinition definition, PaintedModel model, MagpieBody body, IModelKit kit, EffectLayer? effects)
        : base(definition, model, body, 24, effects)
    {
        this.body = body;
        breast = new Lamp(kit) { Position = new Vector3(0, 0.05f, 0.12f) };
        Figure[body.Chest].AddChild(breast);

        for (int side = 0; side < 2; side++)
        {
            eyes[side] = new Lamp(kit) { Position = body.Eye with { X = body.Eye.X * (side == 0 ? 1.1f : -1.1f) } };
            Figure[body.Head].AddChild(eyes[side]);
        }

        strings = [.. body.Strings.Select(links => new Lash(Figure, links[..4], body.Bones[links[4]].Place - body.Bones[links[3]].Place, 0.9f, 0.12f, 0.6f, 0.1f))];

        foreach (Lash line in strings)
        {
            Hang(line);
        }

        for (int ring = 0; ring < rings.Length; ring++)
        {
            rings[ring] = new GroundRing(kit);
            AddChild(rings[ring]);
        }
    }

    private readonly MagpieBody body;
    private readonly Lamp breast;
    private readonly Lamp[] eyes = new Lamp[2];
    private readonly Lash[] strings;
    private readonly GroundRing[] rings = new GroundRing[2];
    private readonly Color white = new(0.85f, 0.93f, 1);
    private readonly Color gold = new(1, 0.8f, 0.4f);
    private readonly Color rose = new(1, 0.35f, 0.6f);
    private readonly Color dusk = new(0.35f, 0.32f, 0.62f, 0.9f);
    private readonly WingPose folded = new(0);
    private Vector3 shift;
    private Vector3 turn;
    private Vector3 look;
    private Vector2 glance;
    private WingPose left;
    private WingPose right;
    private float neck;
    private float bite;
    private float crest;
    private float cock;
    private float fan;
    private float tuck;
    private float light;
    private float warning;
    private float height;
    private float stride;
    private float glow;

    /// <inheritdoc />
    protected override float BlendTicks => 8;

    /// <inheritdoc />
    protected override void Act(EnemyState state, float time, float span, float delta)
    {
        Stroll(delta);
        warning = 0;
        height = 0;

        switch (AttackOf(state)?.Name)
        {
            case "Peck":
                Peck(state.Action, time, span);
                break;

            case "Wing Sweep":
                Sweep(state.Action, time, span, delta);
                break;

            case "Snatch":
                Snatch(state.Action, time, span, delta);
                break;

            case "Glitter" or "Glitter Storm":
                Glitter(state, time, span, delta);
                break;

            case "Gust":
                Gust(state.Action, time, span, delta);
                break;

            case "Shine Dive":
                Dive(state, time, span, delta);
                break;

            default:
                Suffer(state.Action, time, span, delta);
                break;
        }

        Apply(state);
        glow = Mathf.Lerp(glow, light, 1 - MathF.Exp(-delta * 12));
    }

    /// <inheritdoc />
    protected override float Fading(EnemyAction action, float share)
        => action == EnemyAction.Dying ? 1 - Ease((share - 0.86f) / 0.14f) : base.Fading(action, share);

    /// <inheritdoc />
    protected override void Tint(Color flash, float fade)
    {
        base.Tint(flash, fade);
        breast.Shine(white, 0.46f + (0.12f * glow), MathF.Min(glow, 2.4f) * 0.24f * fade);

        foreach (Lamp eye in eyes)
        {
            eye.Shine(gold, 0.13f + (0.04f * glow), (0.1f + (0.2f * MathF.Min(glow, 2))) * fade);
        }
    }

    // At ease it walks like a bird: a step with each leg, the head held still in between, and a glance aside every now and then.
    private void Stroll(float delta)
    {
        float length = 0.8f;
        stride += delta * Pace / (2 * length);
        float walk = Math.Clamp(Pace / 2.4f, 0, 1);
        float gait = stride * MathF.Tau * 2;
        int thought = (int)(Clock / 1.1f);
        Vector2 aim = walk > 0.4f ? Vector2.Zero : new Vector2(0.55f * MathF.Sin(thought * 12.9f), 0.32f * MathF.Sin(thought * 7.7f));
        glance = glance.Lerp(aim, 1 - MathF.Exp(-delta * 20));
        float breath = MathF.Sin(Clock * 2.2f);
        shift = new Vector3(0.035f * walk * MathF.Sin(gait * 0.5f), (0.014f * breath) + (0.05f * walk * MathF.Cos(gait)), 0);
        turn = new Vector3(0.05f * walk, 0.06f * walk * MathF.Sin(gait * 0.5f), 0.06f * walk * MathF.Sin(gait * 0.5f));
        neck = (0.03f * breath) + (0.24f * walk * MathF.Sin(gait + 0.6f));
        look = new Vector3((0.05f * MathF.Sin(Clock * 1.3f)) - (0.1f * walk * MathF.Sin(gait + 0.6f)), glance.X, glance.Y);
        bite = 0.03f;
        crest = 0.12f * MathF.Sin(Clock * 1.9f);
        cock = (0.08f * MathF.Sin(Clock * 1.6f)) + (0.07f * walk * MathF.Sin(gait));
        fan = 0.1f;
        tuck = 0;
        light = 0.4f + (0.15f * MathF.Sin(Clock * 2.6f));
        float ruffle = MathF.Pow(MathF.Max(MathF.Sin(Clock * 0.7f), 0), 18);
        left = new WingPose(0.03f + (0.1f * ruffle), 0, 0, 0, 0.1f * ruffle);
        right = left;
    }

    private void Peck(EnemyAction action, float time, float span)
    {
        switch (action)
        {
            case EnemyAction.Windup:
                {
                    float draw = Between(time, 0, span * 0.65f);
                    float tense = Between(time, span * 0.6f, span);
                    neck = -0.85f * draw;
                    look = new Vector3(0.12f * draw, 0, 0.03f * tense * MathF.Sin(Clock * 40));
                    turn = new Vector3(-0.2f * draw, 0, 0);
                    shift = new Vector3(0, -0.05f * draw, -0.16f * draw);
                    crest = 0.75f * draw;
                    cock = 0.3f * draw;
                    left = right = new WingPose(0.16f * draw, -0.5f * draw);
                    light = 0.4f + (1.3f * draw);
                    break;
                }

            case EnemyAction.Strike:
                {
                    float first = Swell(time, 0, 6, 8, 18);
                    float second = Swell(time, 17, 26, 29, 40);
                    float thrust = MathF.Max(first, second);
                    float away = 1 - thrust;
                    neck = (1.05f * thrust) - (0.6f * away * (time < 20 ? 1 : 1 - Between(time, 32, 40)));
                    look = new Vector3((-0.3f * thrust) + (0.1f * away), second > first ? -0.12f : 0.12f, 0);
                    turn = new Vector3((0.42f * thrust) - (0.12f * away), second > first ? -0.12f : 0.12f, 0);
                    shift = new Vector3(0, -0.13f * thrust, 0.36f * thrust);
                    bite = 0.42f * Hill((time - 4) / 2.5f);
                    bite = MathF.Max(bite, 0.42f * Hill((time - 23) / 2.5f));
                    crest = 0.75f - (0.9f * thrust);
                    cock = 0.45f * thrust;
                    left = right = new WingPose(0.2f, -0.45f);
                    light = 1.4f;
                    break;
                }

            default:
                Admire(time, span, 0.12f, 0.82f);
                break;
        }
    }

    private void Sweep(EnemyAction action, float time, float span, float delta)
    {
        WingPose drawn = new(1, 0.62f, -0.75f, -0.35f, 0.2f);
        WingPose through = new(1, -0.2f, 1.15f, 0.3f, -0.28f);

        switch (action)
        {
            case EnemyAction.Windup:
                {
                    // The left wing goes far back while the body turns away from it, so that everybody sees from where the blow comes.
                    float draw = Between(time, 0, span * 0.6f);
                    float tense = Between(time, span * 0.6f, span);
                    turn = new Vector3(0.06f * draw, (0.75f * draw) + (0.1f * tense), -0.12f * draw);
                    shift = new Vector3(0, -0.12f * draw, -0.12f * draw);
                    neck = -0.2f * draw;
                    look = new Vector3(0, -0.7f * draw, 0.1f * draw);
                    crest = 0.5f * draw;
                    cock = 0.15f * draw;
                    left = folded.Toward(drawn with { Bend = 0.2f + (0.05f * MathF.Sin(Clock * 30) * tense) }, draw);
                    right = new WingPose(0.22f * draw, -0.7f);
                    light = 0.4f + (1.4f * draw);
                    break;
                }

            case EnemyAction.Strike:
                {
                    float round = Between(time, 1, 14);
                    turn = new Vector3(0.14f * round, Mathf.Lerp(0.85f, -0.75f, round), Mathf.Lerp(-0.12f, 0.14f, round));
                    shift = new Vector3(0, -0.12f, Mathf.Lerp(-0.12f, 0.22f, round));
                    look = new Vector3(0, Mathf.Lerp(-0.7f, 0.5f, round), 0);
                    left = drawn.Toward(through, round);
                    right = new WingPose(0.22f + (0.1f * round), -0.7f + (0.4f * round), -0.2f * round);
                    crest = -0.3f;
                    bite = 0.3f * MathF.Sin(MathF.PI * round);
                    light = 1.8f - round;
                    Shed(delta, time < 15 ? 120 : 0);
                    break;
                }

            default:
                {
                    float back = Between(time, span * 0.1f, span * 0.6f);
                    Admire(time, span, 0.35f, 0.9f);
                    turn += new Vector3(0, -0.75f * (1 - back), 0);
                    left = through.Toward(left, back);
                    break;
                }
        }
    }

    private void Snatch(EnemyAction action, float time, float span, float delta)
    {
        switch (action)
        {
            case EnemyAction.Windup:
                {
                    // It crouches with its tail up and its wings half open, and shifts its weight from one foot to the other like a cat.
                    float low = Between(time, 0, span * 0.5f);
                    float tense = Between(time, span * 0.45f, span);
                    turn = new Vector3(0.5f * low, 0.08f * tense * MathF.Sin(Clock * 14), 0.07f * tense * MathF.Sin(Clock * 14));
                    shift = new Vector3(0.05f * tense * MathF.Sin(Clock * 14), (-0.36f * low) - (0.05f * tense), -0.3f * low);
                    neck = 0.25f * low;
                    look = new Vector3(-0.35f * low, 0, 0);
                    crest = 0.7f * low;
                    cock = 0.95f * low;
                    fan = 0.1f + (0.5f * low);
                    left = right = folded.Toward(new WingPose(0.62f, 0.75f + (0.06f * MathF.Sin(Clock * 26)), -0.35f, 0, 0.35f), low);
                    light = 0.4f + (1.2f * low) + tense;
                    break;
                }

            case EnemyAction.Strike:
                {
                    float leap = Between(time, 0, 6);
                    float land = Between(time, 28, 36);
                    float aloft = leap * (1 - land);
                    float beat = MathF.Cos(time * 0.42f);
                    turn = new Vector3(Mathf.Lerp(0.5f, 0.92f, leap) * (1 - land), 0, 0.12f * MathF.Sin(time * 0.3f) * aloft);
                    shift = new Vector3(0, Mathf.Lerp(-0.4f, 0.12f, leap) * (1 - land), Mathf.Lerp(-0.3f, 0, leap));
                    neck = 0.5f * aloft;
                    look = new Vector3(-0.75f * aloft, 0, 0);
                    bite = 0.5f * aloft;
                    crest = -0.4f;
                    cock = (-0.25f * aloft) + (0.5f * land);
                    fan = 0.6f * land;
                    tuck = aloft;
                    left = right = new WingPose(0.62f + (0.38f * land), 0.2f + (0.5f * beat * aloft) + (0.35f * land), -0.5f * aloft, 0.2f * beat, 0.25f * MathF.Sin(time * 0.42f));
                    light = 2 - land;
                    Shed(delta, 90 * aloft);
                    break;
                }

            default:
                {
                    float up = Between(time, 0, span * 0.3f);
                    Admire(time, span, 0.22f, 0.88f);
                    left = right = new WingPose(1, 0.5f, 0, 0, 0.2f).Toward(folded, up);
                    break;
                }
        }
    }

    private void Glitter(EnemyState state, float time, float span, float delta)
    {
        bool isStorm = AttackOf(state)?.Name == "Glitter Storm";

        switch (state.Action)
        {
            case EnemyAction.Windup:
                {
                    // The tail goes up over its back with everything on it, and rattles.
                    float rise = Between(time, 0, span * 0.65f);
                    float tense = Between(time, span * 0.5f, span);
                    turn = new Vector3(0.5f * rise, 0.05f * tense * MathF.Sin(Clock * 34), 0);
                    shift = new Vector3(0, -0.12f * rise, -0.14f * rise);
                    neck = -0.25f * rise;
                    look = new Vector3(-0.35f * rise, 0, 0);
                    crest = 0.8f * rise;
                    cock = (1.75f * rise) + (0.07f * tense * MathF.Sin(Clock * 47));
                    fan = 0.1f + (1.1f * rise);
                    left = right = folded.Toward(isStorm ? new WingPose(0.9f, 0.85f, -0.2f, 0, 0.2f) : new WingPose(0.3f, 0.2f), rise);
                    light = 0.4f + (1.6f * rise);
                    Twinkle(delta, 40 * tense);
                    break;
                }

            case EnemyAction.Strike:
                {
                    // Each throw is a whip of the tail over the head, and in between it is drawn back.
                    int[] throws = [.. (AttackOf(state)?.Shots ?? []).Select(shot => shot.Tick)];
                    float whip = 0;

                    foreach (int tick in throws)
                    {
                        whip = MathF.Max(whip, Swell(time, tick - 5, tick + 1, tick + 4, tick + 14));
                    }

                    int thrown = throws.Count(tick => time >= tick);
                    float aside = isStorm ? 0.35f * (thrown % 2 == 0 ? 1 : -1) * whip : 0;
                    turn = new Vector3(0.5f + (0.35f * whip), aside, -0.5f * aside);
                    shift = new Vector3(0, -0.12f + (0.06f * whip), -0.14f + (0.2f * whip));
                    neck = -0.25f + (0.1f * whip);
                    look = new Vector3(-0.35f - (0.2f * whip), 0, 0);
                    crest = 0.8f;
                    cock = 1.75f + (0.75f * whip);
                    fan = 1.2f - (0.3f * whip);
                    bite = 0.35f * whip;
                    left = right = isStorm ? new WingPose(0.95f, 0.85f - (0.9f * whip), 0.25f * whip, 0.2f * whip, 0.3f * whip) : new WingPose(0.3f + (0.3f * whip), 0.2f + (0.3f * whip));
                    light = 1.4f + (1.2f * whip);
                    Twinkle(delta, 160 * whip);
                    break;
                }

            default:
                Admire(time, span, 0.1f, 0.86f);
                break;
        }
    }

    private void Gust(EnemyAction action, float time, float span, float delta)
    {
        WingPose raised = new(1, 1.12f, -0.45f, -0.5f, 0.15f);
        WingPose beaten = new(1, -0.42f, 0.95f, 0.75f, -0.38f);

        switch (action)
        {
            case EnemyAction.Windup:
                {
                    // It draws itself up with its wings high over its head and takes a breath.
                    float rise = Between(time, 0, span * 0.7f);
                    float tense = Between(time, span * 0.6f, span);
                    turn = new Vector3(-0.38f * rise, 0, 0);
                    shift = new Vector3(0, 0.05f * rise, -0.1f * rise);
                    neck = -0.3f * rise;
                    look = new Vector3(0.35f * rise, 0, 0);
                    crest = 0.6f * rise;
                    cock = -0.3f * rise;
                    fan = 0.1f + (0.8f * rise);
                    left = right = folded.Toward(raised with { Bend = 0.15f + (0.05f * tense * MathF.Sin(Clock * 30)) }, rise);
                    light = 0.4f + (1.1f * rise);
                    break;
                }

            case EnemyAction.Strike:
                {
                    float beat = MathF.Max(Swell(time, 1, 9, 12, 23), Swell(time, 23, 31, 34, 44));
                    turn = new Vector3(Mathf.Lerp(-0.38f, 0.28f, beat), 0, 0);
                    shift = new Vector3(0, 0.05f + (0.08f * beat), 0.05f * beat);
                    neck = Mathf.Lerp(-0.3f, 0.25f, beat);
                    look = new Vector3(Mathf.Lerp(0.35f, -0.4f, beat), 0, 0);
                    bite = 0.4f * beat;
                    crest = 0.3f;
                    cock = Mathf.Lerp(-0.3f, 0.5f, beat);
                    fan = 0.9f;
                    left = right = raised.Toward(beaten, beat);
                    light = 1.2f;
                    Blow(delta, beat);
                    break;
                }

            default:
                {
                    float fold = Between(time, 0, span * 0.4f);
                    Admire(time, span, 0.3f, 0.9f);
                    left = right = raised.Toward(folded, fold);
                    break;
                }
        }
    }

    private void Dive(EnemyState state, float time, float span, float delta)
    {
        EnemyAttackDefinition attack = AttackOf(state) ?? Definition.Attacks[0];
        int rise = attack.MoveTicks - attack.HangTicks - attack.FallTicks;
        int fall = attack.MoveTicks - attack.FallTicks;
        WingPose spread = new(1, -0.12f, 0.35f, 0.25f, 0.12f);

        switch (state.Action)
        {
            case EnemyAction.Windup:
                {
                    float low = Between(time, 0, span * 0.55f);
                    float beat = 0.12f * MathF.Sin(Clock * 22) * low;
                    turn = new Vector3(0.16f * low, 0, 0);
                    shift = new Vector3(0, -0.4f * low, 0);
                    neck = -0.3f * low;
                    look = new Vector3(-0.55f * low, 0, 0);
                    crest = 0.8f * low;
                    cock = 0.2f * low;
                    fan = 0.1f + (0.7f * low);
                    left = right = folded.Toward(new WingPose(1, 0.95f + beat, -0.2f, 0, 0.2f), low);
                    light = 0.4f + (2 * low);
                    break;
                }

            case EnemyAction.Strike when time < fall:
                {
                    // Hanging in the air it beats its wings and shines, and a ring on the ground closes in on where it will come down.
                    float up = Between(time, 0, 8);
                    float hang = Between(time, rise, rise + 10);
                    float beat = MathF.Sin(time * (time < rise ? 0.55f : 0.36f));
                    height = attack.Flight((int)time).Height;
                    warning = Between(time, rise * 0.7f, rise + 6);
                    turn = new Vector3(Mathf.Lerp(-0.45f, 0.18f, hang), 0, 0);
                    shift = new Vector3(0, 0.1f * MathF.Sin((time * 0.36f) + 1.6f) * hang, 0);
                    neck = 0.35f * hang;
                    look = new Vector3(Mathf.Lerp(0.2f, 0.45f, hang), 0, 0);
                    crest = 0.9f;
                    cock = -0.35f;
                    fan = 0.8f;
                    tuck = 0.75f * up;
                    left = right = new WingPose(1, 0.3f + (0.75f * beat), 0.12f * beat, 0.25f * beat, -0.32f * MathF.Cos(time * (time < rise ? 0.55f : 0.36f)));
                    light = 1.8f + (2.4f * hang);
                    Shed(delta, 26);
                    break;
                }

            case EnemyAction.Strike:
                {
                    float stoop = Between(time, fall - 2, fall + 5);
                    float crash = Between(time, attack.MoveTicks - 1, attack.MoveTicks + 3);
                    height = attack.Flight((int)time).Height;
                    warning = 1 - crash;
                    turn = new Vector3(Mathf.Lerp(Mathf.Lerp(0.18f, 1.5f, stoop), 0.42f, crash), 0, 0);
                    shift = new Vector3(0, Mathf.Lerp(0.2f * stoop, -0.72f, crash), 0);
                    neck = Mathf.Lerp(0.2f, 0.5f, crash);
                    look = new Vector3(Mathf.Lerp(-0.25f, 0.3f, crash), 0, 0);
                    bite = 0.3f;
                    crest = -0.5f;
                    cock = Mathf.Lerp(0, 0.7f, crash);
                    fan = crash;
                    tuck = 1 - crash;
                    left = right = new WingPose(0.45f, 0.5f, -0.9f, 0, 0.1f).Toward(spread, crash);
                    light = 4 * (1 - crash);
                    Shed(delta, 140);
                    break;
                }

            default:
                {
                    // It lies there with its wings spread out, dizzy, until it remembers where it is.
                    float up = Between(time, span * 0.78f, span * 0.98f);
                    float low = 1 - up;
                    float reel = low * MathF.Sin(time * 0.13f);
                    turn = new Vector3(0.42f * low, 0, 0.05f * reel);
                    shift = new Vector3(0, (-0.72f * low) + (0.015f * low * MathF.Sin(time * 0.2f)), 0);
                    neck = (0.3f + (0.12f * MathF.Cos(time * 0.13f))) * low;
                    look = new Vector3(0.25f * low, 0.5f * reel, 0.4f * low * MathF.Cos(time * 0.13f));
                    bite = 0.22f * low;
                    crest = -0.5f * low;
                    cock = 0.5f * low;
                    fan = 0.1f + (0.9f * low);
                    left = folded.Toward(spread with { Lift = -0.12f + (0.05f * reel) }, low);
                    right = folded.Toward(spread with { Lift = -0.12f - (0.05f * reel) }, low);
                    light = 0.15f;
                    Daze(delta, 14 * low);
                    break;
                }
        }
    }

    // What is done to it rather than by it, and how it comes and goes.
    private void Suffer(EnemyAction action, float time, float span, float delta)
    {
        float share = Math.Clamp(time / span, 0, 1);

        switch (action)
        {
            case EnemyAction.Stagger:
                {
                    float jolt = 1 - Between(time, span * 0.35f, span);
                    turn = new Vector3(-0.42f * jolt, 0.2f * jolt * MathF.Sin(time * 0.2f), 0.14f * jolt * MathF.Sin(time * 0.27f));
                    shift = new Vector3(0, -0.12f * jolt, -0.2f * jolt);
                    neck = -0.5f * jolt;
                    look = new Vector3(-0.35f * jolt, 0.4f * jolt * MathF.Sin(time * 0.31f), 0);
                    bite = 0.55f * jolt;
                    crest = 0.9f * jolt;
                    cock = -0.4f * jolt;
                    fan = 0.1f + (0.7f * jolt);
                    left = folded.Toward(new WingPose(0.95f, 0.35f + (0.45f * MathF.Sin(time * 0.45f)), -0.3f, 0, 0.3f * MathF.Cos(time * 0.45f)), jolt);
                    right = folded.Toward(new WingPose(0.85f, 0.2f + (0.45f * MathF.Sin((time * 0.45f) + 1)), -0.3f, 0, 0.3f * MathF.Cos((time * 0.45f) + 1)), jolt);
                    light = 0.2f + jolt;
                    Shed(delta, 24 * jolt);
                    break;
                }

            case EnemyAction.Launched:
                turn = new Vector3(-0.7f, 0, 0.3f * MathF.Sin(time * 0.2f));
                tuck = 0.6f;
                bite = 0.6f;
                left = right = new WingPose(0.9f, 0.6f, 0.3f, 0, 0.4f);
                break;

            case EnemyAction.Down:
                {
                    float up = Between(time, span * 0.7f, span * 0.96f);
                    float low = 1 - up;
                    turn = new Vector3(0.3f * low, 0, 0.12f * low);
                    shift = new Vector3(0, -0.68f * low, 0);
                    neck = 0.7f * low;
                    look = new Vector3(0.1f, 0.2f * MathF.Sin(time * 0.1f), 0.2f) * low;
                    left = folded.Toward(new WingPose(0.8f, -0.25f, 0, 0, 0.1f), low);
                    right = folded.Toward(new WingPose(0.6f, -0.3f, 0, 0, 0.1f), low);
                    light = 0.15f;
                    break;
                }

            case EnemyAction.Dying:
                Flee(time * 200 / span, delta);
                break;

            case EnemyAction.Spawn:
                {
                    // It comes down out of the sky with slow beats and shakes itself once it stands.
                    float land = Between(share, 0.45f, 0.72f);
                    float aloft = 1 - land;
                    float beat = MathF.Sin(time * 0.33f);
                    float call = Swell(share, 0.74f, 0.82f, 0.9f, 1);
                    shift = new Vector3(0, (9 * MathF.Pow(1 - Math.Clamp(share / 0.62f, 0, 1), 1.6f)) - (0.25f * Hill((share - 0.66f) / 0.07f)), -4 * MathF.Pow(1 - Math.Clamp(share / 0.62f, 0, 1), 1.6f));
                    turn = new Vector3((-0.35f * aloft) - (0.3f * call), 0, 0);
                    neck = (0.2f * aloft) - (0.45f * call);
                    look = new Vector3((0.3f * aloft) - (0.35f * call), 0, 0);
                    bite = 0.7f * call;
                    crest = 0.9f * call;
                    cock = -0.3f * aloft;
                    fan = 0.1f + (0.8f * aloft);
                    tuck = 0.5f * aloft;
                    left = right = folded.Toward(new WingPose(1, 0.25f + (0.6f * beat), 0, 0.2f * beat, -0.3f * MathF.Cos(time * 0.33f)), aloft).Toward(new WingPose(1, 0.8f, -0.1f, 0, 0.15f), call);
                    light = 1.5f;
                    Shed(delta, 30 * aloft);
                    break;
                }
        }
    }

    // It staggers while the light runs out of it, looks around as if it had to choose what to save, and then beats its wings, rises and is gone.
    private void Flee(float time, float delta)
    {
        float hurt = 1 - Between(time, 34, 62);
        float crouch = Swell(time, 48, 66, 72, 84);
        float leave = Between(time, 72, 84);
        float gone = MathF.Max(time - 74, 0) / 126;
        float beat = MathF.Sin((time - 74) * 0.36f);
        float reel = hurt * MathF.Sin(time * 0.17f);
        shift = new Vector3(0.22f * reel, (-0.2f * hurt) - (0.4f * crouch) + (17 * MathF.Pow(gone, 1.45f)) + (0.22f * leave * -beat), (-0.25f * hurt) - (11 * gone * gone));
        turn = new Vector3((-0.2f * hurt) + (0.3f * crouch) - (0.5f * leave), leave * 2.4f * Ease(gone * 2.2f), 0.26f * reel);
        neck = (-0.35f * hurt) + (0.1f * crouch) + (0.15f * leave);
        look = new Vector3(0.1f * leave, (0.8f * reel) + (1.1f * Swell(time, 36, 44, 52, 62)), 0.3f * reel);
        bite = 0.5f * hurt;
        crest = (0.8f * hurt) - (0.5f * leave);
        cock = (0.35f * reel) + (0.5f * crouch) - (0.35f * leave);
        fan = 0.2f + (0.7f * leave);
        tuck = leave;
        WingPose reeling = new(0.85f, 0.1f + (0.4f * MathF.Sin(time * 0.3f)), -0.25f, 0, 0.3f * MathF.Cos(time * 0.3f));
        WingPose flying = new(1, 0.25f + (0.8f * beat), 0.15f * beat, 0.25f * beat, -0.35f * MathF.Cos((time - 74) * 0.36f));
        left = folded.Toward(reeling, hurt).Toward(new WingPose(1, 1, -0.2f, 0, 0.2f), crouch).Toward(flying, leave);
        right = left with { Lift = left.Lift - (0.35f * hurt) };
        light = 1.4f + (2.2f * hurt) + leave;
        Stream(delta, time);
    }

    // The fight is forgotten: the head goes around to the tail, where everything is still there.
    private void Admire(float time, float span, float from, float to)
    {
        float gaze = Swell(time, span * from, span * (from + 0.18f), span * (to - 0.16f), span * to);
        neck = -0.12f * gaze;
        look = new Vector3(0.38f * gaze, 2.3f * gaze, (0.22f * gaze * MathF.Sin(time * 0.24f)) + (0.1f * gaze));
        crest = 0.5f * gaze;
        cock = (0.62f * gaze) + (0.06f * gaze * MathF.Sin(time * 0.6f));
        fan = 0.1f + (0.7f * gaze);
        turn = new Vector3(0.12f * gaze, 0.2f * gaze, 0);
        shift = new Vector3(0, 0.03f * gaze * MathF.Abs(MathF.Sin(time * 0.24f)), 0);
        left = right = new WingPose(0.12f * gaze, -0.6f);
        light = 0.4f;
    }

    private void Apply(EnemyState state)
    {
        Figure.Shift(body.Trunk, shift);
        Figure.Turn(body.Trunk, turn.X, turn.Y, turn.Z);
        Figure.Turn(body.Chest, 0.1f * neck);

        // A look far back is shared by all of the neck.
        Figure.Turn(body.Neck[0], 0.62f * neck, 0.3f * look.Y);
        Figure.Turn(body.Neck[1], 0.45f * neck, 0.32f * look.Y);
        Figure[body.Head].Basis = Basis.FromEuler(new Vector3((-0.8f * neck) - (0.6f * turn.X) + look.X, 0.38f * look.Y, look.Z));
        Figure.Turn(body.Jaw, bite);
        Figure.Turn(body.Crest, 0.7f * crest);
        Figure.Turn(body.Rump, cock * 0.45f);

        for (int feather = 0; feather < body.Tail.Length; feather++)
        {
            float off = feather - 2;
            Figure[body.Tail[feather]].Basis = Basis.FromEuler(new Vector3(cock * 0.55f, off * -0.2f * fan, 0));
        }

        for (int side = 0; side < 2; side++)
        {
            Wing(side, side == 0 ? left : right);
            float sign = side == 0 ? 1 : -1;
            float walk = Math.Clamp(Pace / 2.4f, 0, 1) * (state.Action == EnemyAction.Roam ? 1 : 0);
            (float ahead, float up) = Step(stride + (side * 0.5f), 0.8f * walk, 0.26f * walk);
            Vector3 stood = body.Bones[body.Feet[side]].Place + new Vector3(0, up, ahead);
            Vector3 tucked = Trunk() * new Vector3(sign * 0.2f, -0.62f, -0.42f + (0.05f * MathF.Sin((Clock * 7) + side)));
            Stand(body.Legs[side], body.Ankles[side], Figure.Rest(body.Feet[side]), stood.Lerp(tucked, tuck), body.Feet[side]);

            if (tuck > 0)
            {
                Figure[body.Feet[side]].Basis *= new Basis(Vector3.Right, 1.1f * tuck);
            }
        }

        for (int line = 0; line < strings.Length; line++)
        {
            strings[line].Floor = 0.1f - MathF.Max(height, 0);
        }

        // One ring stays where it will come down, and another closes in on it again and again.
        rings[0].Position = new Vector3(0, 0.07f - height, 0);
        rings[0].Shine(rose, 1.7f, 0.55f, warning * (0.9f + (0.4f * MathF.Sin(Clock * 18))));
        rings[1].Position = new Vector3(0, 0.08f - height, 0);
        rings[1].Shine(white, Mathf.Lerp(4.2f, 1.7f, Mathf.PosMod(Clock * 1.6f, 1)), 0.9f, warning * 0.8f);

        Transform3D Trunk()
            => new(Figure[body.Trunk].Basis, Figure[body.Trunk].Position);
    }

    // Everything within a wing turns about the axis its plane faces along: the three bones against each other like a folding rule, and each feather so far that it points back when the wing is closed.
    private void Wing(int side, WingPose pose)
    {
        float sign = side == 0 ? 1 : -1;
        float open = Math.Clamp(pose.Open, 0, 1);
        float shut = 1 - open;
        float arm = shut * Mathf.DegToRad(60);
        float fore = shut * Mathf.DegToRad(-62);
        float hand = shut * Mathf.DegToRad(78);
        float roll = Mathf.Lerp(-1.42f, pose.Lift, open);
        Basis plane = new Basis(Vector3.Right, -0.5f * shut) * new Basis(Vector3.Up, sign * ((0.1f * shut) - (pose.Sweep * open))) * new Basis(Vector3.Back, sign * roll) * new Basis(Vector3.Right, pose.Tilt * open);
        Figure.Shift(body.Arms[side], new Vector3(sign * 0.13f * shut, -0.02f * shut, 0));
        Figure[body.Arms[side]].Basis = plane * new Basis(Vector3.Up, sign * arm);
        Figure[body.Elbows[side]].Basis = new Basis(Vector3.Back, sign * pose.Bend * 0.6f * open) * new Basis(Vector3.Up, sign * (fore - arm));
        Figure[body.Wrists[side]].Basis = new Basis(Vector3.Back, sign * pose.Bend * open) * new Basis(Vector3.Up, sign * (hand - fore));

        for (int feather = 0; feather < body.FeatherCount; feather++)
        {
            float carried = feather < 3 ? arm : feather < 9 ? fore : hand;
            float back = Mathf.DegToRad(100 - (1.1f * feather)) - body.Spread(feather);
            Figure[body.Feathers[side][feather]].Basis = new Basis(Vector3.Up, sign * ((back * shut) - carried));
        }
    }

    private float Hill(float distance)
        => MathF.Exp(-distance * distance);

    // Dark down and slivers of light that come off its wings.
    private void Shed(float delta, float rate)
    {
        for (int flake = Due(rate, delta); flake > 0 && Effects is { } effects; flake--)
        {
            int side = effects.Between(0, 1) < 0.5f ? 0 : 1;
            int feather = (int)effects.Between(3, 15.9f);
            Vector3 place = Figure[body.Feathers[side][feather]].GlobalPosition;
            Vector3 drift = new(effects.Between(-0.8f, 0.8f), effects.Between(-0.4f, 0.6f), effects.Between(-0.8f, 0.8f));
            bool isLight = effects.Between(0, 1) < 0.6f;
            effects.Emit(place, drift, isLight ? white : dusk, effects.Between(0.4f, 0.9f), effects.Between(0.05f, 0.12f), isLight ? SparkShape.Star : SparkShape.Soft, 1.2f, 1);
        }
    }

    private void Twinkle(float delta, float rate)
    {
        for (int glint = Due(rate, delta); glint > 0 && Effects is { } effects; glint--)
        {
            int line = (int)effects.Between(0, 3.99f);
            int link = (int)effects.Between(1, 4.99f);
            effects.Emit(Figure[body.Strings[line][link]].GlobalPosition, new Vector3(effects.Between(-1, 1), effects.Between(-0.5f, 1), effects.Between(-1, 1)), effects.Between(0, 1) < 0.5f ? gold : white, effects.Between(0.2f, 0.5f), effects.Between(0.06f, 0.15f), SparkShape.Star);
        }
    }

    private void Blow(float delta, float beat)
    {
        for (int puff = Due(170 * beat, delta); puff > 0 && Effects is { } effects; puff--)
        {
            Vector3 from = GlobalPosition + (GlobalBasis * new Vector3(effects.Between(-1.8f, 1.8f), effects.Between(0.2f, 2.2f), effects.Between(0.8f, 1.6f)));
            Vector3 way = GlobalBasis * new Vector3(effects.Between(-1.5f, 1.5f), effects.Between(-0.4f, 0.4f), effects.Between(8, 13));
            effects.Emit(from, way, white with { A = 0.35f }, effects.Between(0.25f, 0.5f), effects.Between(0.05f, 0.1f), SparkShape.Soft, 0, 1, 0, 6);
        }
    }

    private void Daze(float delta, float rate)
    {
        for (int star = Due(rate, delta); star > 0 && Effects is { } effects; star--)
        {
            float angle = Clock * 5;
            Vector3 around = new(MathF.Sin(angle) * 0.4f, 0.42f, MathF.Cos(angle) * 0.4f);
            effects.Emit(Figure[body.Head].GlobalPosition + around, Vector3.Up * 0.2f, gold, 0.7f, 0.12f, SparkShape.Star);
        }
    }

    // Its light runs out of the breast in beads and falls behind it as it climbs, along with a few of its treasures.
    private void Stream(float delta, float time)
    {
        for (int bead = Due(time < 74 ? 90 : 130, delta); bead > 0 && Effects is { } effects; bead--)
        {
            Vector3 from = Figure[body.Chest].GlobalPosition + new Vector3(effects.Between(-0.35f, 0.35f), effects.Between(-0.4f, 0.4f), effects.Between(-0.35f, 0.35f));
            Vector3 way = new(effects.Between(-1.6f, 1.6f), time < 74 ? effects.Between(0.4f, 3) : effects.Between(-2.5f, 0.2f), effects.Between(-1.6f, 1.6f));
            effects.Emit(from, way, effects.Between(0, 1) < 0.8f ? white : gold, effects.Between(0.7f, 1.6f), effects.Between(0.07f, 0.2f), effects.Between(0, 1) < 0.6f ? SparkShape.Star : SparkShape.Glow, time < 74 ? -0.6f : 1, 1);
        }
    }
}
