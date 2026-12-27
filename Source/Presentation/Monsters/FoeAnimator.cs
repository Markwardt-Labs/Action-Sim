namespace Markwardt.LingeringSky;

/// <summary>
/// Works out how a humanoid monster holds itself from what the simulation says it does. Like the hero's animator it remembers
/// nothing but the last pose, which every change of action is blended from.
/// </summary>
/// <param name="clips">The animations.</param>
/// <param name="art">How the kind of monster is shown.</param>
/// <param name="definition">The kind of monster.</param>
internal sealed class FoeAnimator(IClipLibrary clips, FoeArt art, EnemyDefinition definition)
{
    private readonly BodyPose target = new();
    private readonly BodyPose from = new();
    private readonly BodyPose scratch = new();
    private readonly BodyPose other = new();
    private readonly PoseBender bender = new(clips.Rig);
    private readonly ArmPose flung = new(new Vector3(-0.86f, 0, -0.5f), new Vector3(-0.84f, 0.3f, -0.4f), new Vector3(-0.62f, 0.52f, 0.58f));
    private readonly ArmPose drooping = new(new Vector3(-0.4f, -0.91f, 0), new Vector3(-0.3f, -0.93f, 0.2f), new Vector3(-0.46f, -0.29f, 0.84f));
    private readonly ArmPose aside = new(new Vector3(-0.8f, -0.56f, -0.2f), new Vector3(-0.72f, -0.66f, 0.2f), new Vector3(-0.5f, 0.1f, -0.86f), 1);
    private readonly ClipStep block = new(0, "UAL2/Sword_Block", [(0, 0.1f), (6, 0.26f), (24, 0.5f)]);
    private readonly float blendTime = 0.1f;
    private readonly float wardSeconds = 0.42f;
    private readonly float stepBlend = 6;
    private readonly float riseTicks = 26;
    private readonly float steadyTicks = 12;
    private readonly Quaternion couched = new(Vector3.Back, MathF.PI * 0.5f);
    private (EnemyAction Action, int Attack, int Start) key;
    private float blendLeft;
    private float stride;
    private float clock;
    private float ward;
    private float fromBoth;
    private float apart;
    private float fromSlide;
    private Grasp? hold;
    private Grasp? grasped;
    private Grasp? fromGrasped;
    private bool isStarted;

    /// <summary>The pose worked out last.</summary>
    public BodyPose Pose { get; } = new();

    /// <summary>The turn of the whole body about the upright axis, in radians.</summary>
    public float Yaw { get; private set; }

    /// <summary>How far the whole body is raised.</summary>
    public float Lift { get; private set; }

    /// <summary>Whether the weapon is cutting, which is when it leaves a streak.</summary>
    public bool IsSlashing { get; private set; }

    /// <summary>Whether the blade in the left hand is cutting.</summary>
    public bool IsOffSlashing { get; private set; }

    /// <summary>How far a weapon that takes both hands is pushed through them.</summary>
    public float Slide { get; private set; }

    /// <summary>How much the left hand holds on to what the right one holds.</summary>
    public float Both { get; private set; }

    /// <summary>Takes over how long the arms of the body are that is to be posed.</summary>
    /// <param name="puppet">The body.</param>
    public void Measure(Puppet puppet)
        => bender.Measure(puppet);

    /// <summary>Has the monster turn a blow aside, which is seen unless it is busy with something else.</summary>
    public void Ward()
        => ward = wardSeconds;

    /// <summary>Works out the pose of this moment.</summary>
    /// <param name="state">What the monster does.</param>
    /// <param name="time">The ticks since the action began.</param>
    /// <param name="span">How many ticks the action lasts.</param>
    /// <param name="pace">How fast the monster moves over the ground, in meters per second.</param>
    /// <param name="delta">The seconds since the last call.</param>
    public void Update(EnemyState state, float time, float span, float pace, float delta)
    {
        (EnemyAction Action, int Attack, int Start) now = (state.Action, state.Attack, state.ActionStart);
        float share = Math.Clamp(time / span, 0, 1);
        float size = MathF.Max(art.Scale, 0.1f);
        float run = Math.Clamp(((pace / size) - 1.6f) / 1.4f, 0, 1);
        bool isAttacking = state.Action is EnemyAction.Windup or EnemyAction.Strike or EnemyAction.Recover;
        AttackArt? attack = isAttacking && state.Attack >= 0 && state.Attack < art.Attacks.Length ? art.Attacks[state.Attack] : null;
        clock += delta;
        stride = Mathf.PosMod(stride + (pace * delta / (size * Mathf.Lerp(1.9f, 3.35f, run))), 1);
        Yaw = Lift = 0;
        IsSlashing = IsOffSlashing = false;
        hold = null;
        ward = MathF.Max(0, ward - delta);

        if (now != key)
        {
            from.Copy(Pose);
            fromBoth = Both;
            fromSlide = Slide;
            fromGrasped = grasped;
            blendLeft = isStarted ? blendTime : 0;
            key = now;
            isStarted = true;
        }

        switch (state.Action)
        {
            case EnemyAction.Spawn:
                clips.Clip("UAL2/NinjaJump_Idle").Sample(0.3f, target);
                bender.Arm(target, -1, art.Carry, 1);
                Off(target);
                Stand(pace, run, scratch);
                target.Blend(scratch, Ease((share - 0.55f) * 2.6f));
                Lift = art.Descent * (1 - Ease(share * 1.25f));
                break;

            case EnemyAction.Windup when attack is not null:
                Play(attack.Windup, time, target);
                hold = attack.Wield?.At(time);
                bender.Arm(target, -1, attack.Gather ?? art.Carry, attack.Gather is null ? 0 : 1);
                Lift = attack.Rise * Ease(share);
                break;

            case EnemyAction.Strike when attack is not null:
                Strike(state, attack, time);
                break;

            case EnemyAction.Recover when attack is not null:
                Play(attack.Recover, time, target);
                hold = attack.Wield?.At(time + definition.Attacks[state.Attack].Windup + definition.Attacks[state.Attack].Strike);
                Lift = attack.Rise * (1 - Ease(share * 2.5f));
                break;

            case EnemyAction.Stagger:
                Stagger(state, time, span);
                break;

            case EnemyAction.Launched:
                clips.Clip("UAL2/Hit_Knockback").Sample(MathF.Min(0.04f + (time * 0.02f), 0.2f), target);
                bender.Arm(target, 1, flung, art.OffHand is null ? 0 : 1);
                bender.Arm(target, -1, flung, art.OffHand is null ? 0 : 1);
                break;

            case EnemyAction.Down:
                float risen = MathF.Max(0, (time - (span - riseTicks)) / riseTicks);
                clips.Clip("UAL2/LayToIdle").Sample(Mathf.Lerp(0.2f, 1.45f, risen), target);
                bender.Lay(target, -1, Ease(risen * 3), 1 - Ease((risen - 0.6f) * 2.5f));
                bender.Lay(target, 1, Ease(risen * 3), art.OffHand is null ? 0 : 1 - Ease((risen - 0.6f) * 2.5f));
                break;

            case EnemyAction.Dying:
                clips.Clip("UAL1/Death01").Sample(Mathf.Lerp(0.55f, 1.7f, share), target);
                bender.Lay(target, -1, 0, Ease(share * 2));
                bender.Arm(target, 1, flung.Toward(bender.Lying(target, 1, 0), Ease(share * 2)), art.OffHand is null ? 0 : 1);
                break;

            default:
                Stand(pace, run, target);
                Parry();
                break;
        }

        // From one hold to another the weapon goes its own way as well, and the arms with it. Poses that are mixed joint by joint would swing it about.
        bool isLeading = hold is not null && fromGrasped is not null;

        if (!isLeading && hold is { } grasp)
        {
            bender.Wield(target, grasp, art.Hold!.Length, art.Hold.Girth, 1);
        }

        blendLeft = MathF.Max(0, blendLeft - delta);
        float blend = Ease(1 - (blendLeft / blendTime));
        Pose.Copy(from);
        Pose.Blend(target, blend);
        apart = hold?.Apart ?? apart;
        Both = Mathf.Lerp(fromBoth, hold?.Both ?? 0, blend);
        Slide = Mathf.Lerp(fromSlide, hold?.Slide ?? 0, blend);
        grasped = isLeading ? fromGrasped!.Value.Toward(hold!.Value, blend) : hold;

        if (isLeading)
        {
            bender.Wield(Pose, grasped!.Value, art.Hold!.Length, art.Hold.Girth, 1);
        }
        else
        {
            bender.Join(Pose, apart, Both);
        }
    }

    // A blow throws the arm with the weapon wide, or it would come up right before the face. The weapon then hangs to the ground until the monster has collected itself.
    private void Stagger(EnemyState state, float time, float span)
    {
        clips.Clip((state.ActionStart & 1) == 0 ? "UAL1/Hit_Chest" : "UAL1/Hit_Head").Sample(time * SimTime.Delta, target);
        bender.Arm(target, -1, flung.Toward(drooping, Ease((time - 4) / 14)), 1);
        bender.Arm(target, 1, flung.Toward(drooping, Ease((time - 4) / 14)), art.OffHand is null ? 0 : 1);
        Stand(0, 0, scratch);
        hold = art.Hold?.Struck.Toward(art.Hold.Stand, Ease((time - span + steadyTicks) / steadyTicks));
        target.Blend(scratch, Ease((time - span + steadyTicks) / steadyTicks));
    }

    // What a monster turns aside it hardly looks at: the weapon comes up for a moment while the feet stay where they are.
    private void Parry()
    {
        float raise = Ease((wardSeconds - ward) / 0.07f) * Ease(ward / 0.2f);

        if (raise <= 0)
        {
            return;
        }

        if (art.Hold is { } kept)
        {
            hold = hold?.Toward(kept.Ward, raise);
            return;
        }

        clips.Clip(block.Clip).Sample(block.TimeAt((wardSeconds - ward) / SimTime.Delta), other);
        target.Overlay(other, BodyPose.Upper, raise);
        Off(target);
    }

    // The animations know of no blade in the left hand.
    private void Off(BodyPose pose)
        => bender.Arm(pose, 1, art.OffHand ?? default, art.OffHand is null ? 0 : 1);

    private void Strike(EnemyState state, AttackArt attack, float time)
    {
        Play(attack.Strike, time, target);
        hold = attack.Wield?.At(time + (state.Attack < definition.Attacks.Count ? definition.Attacks[state.Attack].Windup : 0));
        bool isSpinning = false;

        if (attack.Charge is { } arm)
        {
            BodyClip sprint = clips.Clip("UAL1/Sprint");
            sprint.Sample(stride * sprint.Length, other, true);
            other.Overlay(target, BodyPose.Upper, 1);
            target.Copy(other);
            bender.Arm(target, -1, arm, 1);
        }

        foreach (Twirl twirl in attack.Twirls)
        {
            float share = twirl.Share(time);
            isSpinning |= share is > 0 and < 1;
            Yaw += MathF.Tau * twirl.Yaw * share;
        }

        Lift = attack.Rise;

        if (state.Attack < definition.Attacks.Count)
        {
            foreach (HitDefinition hit in definition.Attacks[state.Attack].Hits)
            {
                bool isCutting = time >= hit.Start - 3 && time < hit.End + 1;
                bool isOff = attack.Strike.Last(step => step.Tick <= hit.Start).IsMirrored;
                IsSlashing |= isCutting && (isSpinning || !isOff);
                IsOffSlashing |= isCutting && art.OffHand is not null && (isSpinning || isOff);
            }
        }
    }

    private void Stand(float pace, float run, BodyPose pose)
    {
        float moving = Math.Clamp(pace / 0.5f, 0, 1);
        clips.Clip(art.Stance).Sample(clock, pose, true);
        bender.Arm(pose, -1, art.Rest ?? art.Carry, art.Rest is null ? 0 : 1);
        hold = art.Hold?.Stand.Toward(art.Hold.Walk, moving);

        if (moving > 0)
        {
            BodyClip walk = clips.Clip(art.Walk);
            walk.Sample(stride * walk.Length, scratch, true);

            if (run > 0)
            {
                BodyClip jog = clips.Clip("UAL1/Jog_Fwd");
                jog.Sample(stride * jog.Length, other, true);
                scratch.Blend(other, run);
            }

            pose.Blend(scratch, moving);
            bender.Arm(pose, -1, art.Carry, moving);
        }

        Off(pose);
    }

    private void Play(ClipStep[] steps, float time, BodyPose pose)
    {
        int index = 0;

        while (index + 1 < steps.Length && steps[index + 1].Tick <= time)
        {
            index++;
        }

        ClipStep step = steps[index];
        Sample(step, time, pose);

        if (index > 0 && time - step.Tick < stepBlend)
        {
            Sample(steps[index - 1], time, scratch);
            scratch.Blend(pose, Ease((time - step.Tick) / stepBlend));
            pose.Copy(scratch);
        }
    }

    // The weapon runs along the X axis of the hand and the forearm along its Y axis, so a quarter turn lays one along the other.
    private void Sample(ClipStep step, float time, BodyPose pose)
    {
        clips.Clip(step.Clip, step.IsMirrored).Sample(step.TimeAt(time), pose);
        bender.Arm(pose, step.IsMirrored ? -1 : 1, aside, art.OffHand is null ? 0 : 1);

        if (step.Couch > 0)
        {
            int hand = (int)BodyBone.RightHand;
            pose.Rotations[hand] = pose.Rotations[hand].Slerp(couched, Math.Min(step.Couch, 1));
        }
    }

    private float Ease(float share)
    {
        float clamped = Math.Clamp(share, 0, 1);
        return clamped * clamped * (3 - (2 * clamped));
    }
}
