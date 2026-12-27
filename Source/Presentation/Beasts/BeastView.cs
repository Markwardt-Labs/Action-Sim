namespace Markwardt.LingeringSky;

/// <summary>
/// A creature that is no human, moved joint by joint. What all of them share is here: the pose goes over softly from one action to the
/// next, whatever interrupts it, and tails and trinkets swing after the body.
/// </summary>
internal abstract partial class BeastView : EnemyView
{
    /// <summary>Builds the creature.</summary>
    /// <param name="definition">What kind of monster it is.</param>
    /// <param name="model">Its surface.</param>
    /// <param name="body">How it is built.</param>
    /// <param name="reach">How far from its feet it can get in any pose, in meters.</param>
    /// <param name="effects">Where its sparks go, or null for none.</param>
    protected BeastView(EnemyDefinition definition, PaintedModel model, BeastBody body, float reach, EffectLayer? effects)
        : base(definition)
    {
        Figure = new BentFigure(model, body.Bones, reach);
        Effects = effects;
        AddChild(Figure);
    }

    private readonly List<Lash> lashes = [];
    private (EnemyAction Action, int Attack, int Start) doing;
    private float since;
    private float owed;
    private bool isPosed;

    /// <summary>The body.</summary>
    protected BentFigure Figure { get; }

    /// <summary>Where its sparks go, or null for none.</summary>
    protected EffectLayer? Effects { get; }

    /// <summary>How far it walks or flies, in meters per second, without its rise and fall.</summary>
    protected float Pace { get; private set; }

    /// <summary>How many ticks it takes a pose to go over into the next.</summary>
    protected virtual float BlendTicks => 7;

    /// <summary>Adds something that swings after the body.</summary>
    /// <param name="lash">What swings.</param>
    protected void Hang(Lash lash)
        => lashes.Add(lash);

    /// <summary>Puts the joints where they belong at a moment. They are at rest when it is called.</summary>
    /// <param name="state">What the creature does.</param>
    /// <param name="time">The ticks since the action began.</param>
    /// <param name="span">How many ticks the action lasts.</param>
    /// <param name="delta">The seconds since the last call.</param>
    protected abstract void Act(EnemyState state, float time, float span, float delta);

    /// <summary>Gets how far something has come between two ticks, eased.</summary>
    /// <param name="time">The tick now.</param>
    /// <param name="from">The tick it begins at.</param>
    /// <param name="to">The tick it is done at.</param>
    /// <returns>Zero before it begins and one once it is done.</returns>
    protected float Between(float time, float from, float to)
        => Ease((time - from) / MathF.Max(to - from, 0.001f));

    /// <summary>Gets a push that rises, holds and fades again.</summary>
    /// <param name="time">The tick now.</param>
    /// <param name="from">The tick it begins at.</param>
    /// <param name="full">The tick it is full at.</param>
    /// <param name="hold">The tick it begins to fade at.</param>
    /// <param name="to">The tick it is gone at.</param>
    /// <returns>Zero outside and one while it is full.</returns>
    protected float Swell(float time, float from, float full, float hold, float to)
        => Between(time, from, full) * (1 - Between(time, hold, to));

    /// <summary>Gets where the foot of a leg is while the body goes ahead: it stays behind on the ground for half of a step and is lifted ahead of the body in the other half.</summary>
    /// <param name="phase">How many steps the leg has made.</param>
    /// <param name="length">How long a step is, in meters.</param>
    /// <param name="height">How high the foot is lifted.</param>
    /// <returns>How far ahead of its place it is, and how high.</returns>
    protected (float Ahead, float Up) Step(float phase, float length, float height)
    {
        float share = Mathf.PosMod(phase, 1);
        return share < 0.5f ? (length * (0.5f - (share * 2)), 0) : (length * (Ease((share * 2) - 1) - 0.5f), height * MathF.Sin(MathF.PI * ((share * 2) - 1)));
    }

    /// <summary>Bends a leg of two joints so that its foot stands in a place, wherever the body has gone. The knee is bent the way it is at rest.</summary>
    /// <param name="hip">The number of the upper joint.</param>
    /// <param name="knee">The number of the lower joint, which hangs on the upper one.</param>
    /// <param name="foot">Where the foot is at rest, seen from the knee.</param>
    /// <param name="goal">Where the foot goes, seen from the figure.</param>
    /// <param name="sole">The number of the joint of the foot, which is kept level, or null for a leg that ends in a point.</param>
    protected void Stand(int hip, int knee, Vector3 foot, Vector3 goal, int? sole = null)
    {
        Transform3D carrier = Transform3D.Identity;

        for (Node? node = Figure.Parent(hip); node is Node3D joint && node != Figure; node = node.GetParent())
        {
            carrier = joint.Transform * carrier;
        }

        Vector3 root = carrier * Figure[hip].Position;
        Quaternion turned = carrier.Basis.GetRotationQuaternion();
        Vector3 thigh = Figure.Rest(knee);
        float upper = thigh.Length();
        float lower = foot.Length();
        Vector3 way = goal - root;
        float far = Math.Clamp(way.Length(), MathF.Abs(upper - lower) + 0.02f, (upper + lower) * 0.998f);
        Vector3 ahead = way.Normalized();
        Vector3 rested = (thigh + foot).Normalized();
        Vector3 bent = new Quaternion(rested, ahead) * (thigh - (rested * thigh.Dot(rested))).Normalized();
        float along = ((upper * upper) + (far * far) - (lower * lower)) / (2 * far);
        Vector3 joined = (ahead * along) + (bent * MathF.Sqrt(MathF.Max((upper * upper) - (along * along), 0)));
        Quaternion first = new(thigh.Normalized(), joined.Normalized());
        Quaternion second = new(foot.Normalized(), ((ahead * far) - joined).Normalized());
        Figure[hip].Basis = new Basis((turned.Inverse() * first).Normalized());
        Figure[knee].Basis = new Basis((first.Inverse() * second).Normalized());

        if (sole is { } level)
        {
            Figure[level].Basis = new Basis(second.Inverse().Normalized());
        }
    }

    /// <summary>Gets how many sparks are due.</summary>
    /// <param name="rate">How many come every second.</param>
    /// <param name="delta">The seconds since the last call.</param>
    /// <returns>The number.</returns>
    protected int Due(float rate, float delta)
    {
        owed = MathF.Min(owed + (rate * delta), 12);
        int due = (int)owed;
        owed -= due;
        return due;
    }

    /// <inheritdoc />
    protected sealed override void Pose(EnemyState state, float time, float span, float delta)
    {
        (EnemyAction Action, int Attack, int Start) now = (state.Action, state.Attack, state.ActionStart);

        // Walking has no beginning worth blending from but the one after another action.
        if (now != doing && isPosed && (now.Action != doing.Action || now.Action != EnemyAction.Roam))
        {
            Figure.Hold();
            since = 0;
        }
        else if (!isPosed)
        {
            since = BlendTicks;
        }

        doing = now;
        isPosed = true;
        since += delta * 60;
        Pace = Heading.Flat(Velocity).Length();
        Figure.Relax();
        Act(state, time, span, delta);

        if (since < BlendTicks)
        {
            Figure.Blend(Ease(since / BlendTicks));
        }

        foreach (Lash lash in lashes)
        {
            if (HasJumped)
            {
                lash.Settle();
            }

            lash.Sway(delta);
        }

        Figure.Settle();
    }

    /// <inheritdoc />
    protected override void Tint(Color flash, float fade)
    {
        Figure.Flash(flash);
        Figure.Fade(fade);
    }
}
