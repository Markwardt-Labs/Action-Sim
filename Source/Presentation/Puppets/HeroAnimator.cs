namespace Markwardt.ActionSim;

/// <summary>
/// Works out how a hero holds itself from what the simulation says it does. Nothing is remembered but the last pose, which every
/// change of action is blended from, so the same state always ends in the same picture. The animations were made on the ground and
/// without a blade in the hand, so in the air the legs and the lean of the body come from the flight of the action, and an arm whose
/// clip would swing a blade past the face or into the body is held in a pose of its own.
/// </summary>
/// <param name="clips">The animations.</param>
/// <param name="arts">How moves are shown.</param>
/// <param name="content">The game content.</param>
internal sealed class HeroAnimator(IClipLibrary clips, IMoveArtBook arts, IGameContent content)
{
    private readonly BodyPose target = new();
    private readonly BodyPose from = new();
    private readonly BodyPose scratch = new();
    private readonly BodyPose other = new();
    private readonly BodyPose air = new();
    private readonly PoseBender bender = new(clips.Rig);
    private readonly Vector3 hips = new(0, clips.Rig.Joint(BodyBone.Hips).Y, 0);
    private readonly ArmPose trailing = new(new Vector3(-0.32f, -0.86f, -0.4f), new Vector3(-0.24f, -0.84f, -0.48f), new Vector3(-0.45f, -0.14f, -0.88f));
    private readonly ArmPose ahead = new(new Vector3(-0.46f, -0.86f, 0.2f), new Vector3(-0.42f, -0.36f, 0.84f), new Vector3(-0.5f, 0.32f, 0.8f), 0.3f);
    private readonly ArmPose behind = new(new Vector3(-0.42f, -0.74f, -0.52f), new Vector3(-0.38f, -0.56f, 0.74f), new Vector3(-0.44f, 0.3f, 0.86f), 0.3f);
    private readonly ArmPose lifted = new(new Vector3(-0.74f, -0.66f, -0.1f), new Vector3(-0.7f, -0.42f, 0.58f), new Vector3(-0.66f, 0.16f, 0.74f));
    private readonly ArmPose dropping = new(new Vector3(-0.88f, -0.34f, -0.06f), new Vector3(-0.8f, 0.12f, 0.58f), new Vector3(-0.66f, 0.54f, 0.52f));
    private readonly ArmPose floating = new(new Vector3(-0.86f, 0.02f, -0.5f), new Vector3(-0.76f, 0.46f, -0.46f), new Vector3(-0.42f, 0.66f, -0.62f));
    private readonly ArmPose rolling = new(new Vector3(-0.72f, -0.52f, 0.46f), new Vector3(-0.3f, -0.26f, 0.92f), new Vector3(-0.96f, 0.12f, -0.26f), 1);
    private readonly ArmPose aside = new(new Vector3(-0.8f, -0.56f, -0.2f), new Vector3(-0.72f, -0.66f, 0.2f), new Vector3(-0.5f, 0.1f, -0.86f), 1);
    private readonly ArmPose poised = new(new Vector3(-0.5f, -0.8f, 0.2f), new Vector3(-0.46f, -0.62f, 0.6f), new Vector3(-0.56f, 0.56f, 0.62f));
    private readonly ArmPose casting = new(new Vector3(-0.46f, -0.2f, 0.86f), new Vector3(-0.26f, 0.06f, 0.96f), new Vector3(-0.3f, 0.34f, 0.89f), 0);
    private readonly ArmPose raised = new(new Vector3(-0.78f, 0.36f, 0.4f), new Vector3(-0.42f, 0.88f, 0.22f), new Vector3(-0.3f, 0.94f, 0.12f));
    private readonly ArmPose lowered = new(new Vector3(-0.32f, -0.94f, -0.08f), new Vector3(-0.28f, -0.94f, 0.18f), new Vector3(-0.42f, -0.5f, 0.76f));
    private readonly ClipStep guard = new(0, "UAL2/Sword_Block", [(0, 0), (4, 0.16f), (22, 0.5f), (30, 0.85f)]);
    private readonly ClipStep mirror = new(0, "UAL2/Sword_Block", [(0, 0), (3, 0.16f), (26, 0.5f), (34, 0.85f)]);
    private readonly ClipStep dodge = new(0, "UAL1/Roll", [(0, 0.08f), (24, 0.92f)]);
    private readonly ClipStep item = new(0, "UAL2/Consume", [(0, 0.05f), (14, 0.45f), (24, 0.9f), (34, 1.25f)]);
    private readonly ClipStep tumble = new(0, "UAL2/Hit_Knockback", [(0, 0.07f), (8, 0.2f), (600, 0.2f)]);
    private readonly ClipStep down = new(0, "UAL2/LayToIdle", [(0, 0), (10, 0.25f), (40, 1.45f)]);
    private readonly ClipStep fallen = new(0, "UAL1/Death01", [(0, 0.55f), (30, 1.5f), (60, 2.3f), (6000, 2.3f)]);
    private readonly Flight recoil = new(new FlightBeat(0, new LegPose(24, 50, 35, 6), new LegPose(-10, 36, 45, 6)), new FlightBeat(7, new LegPose(66, 62, 35, 8), new LegPose(26, 42, 45, 8), -18), new FlightBeat(22, new LegPose(58, 74, 35, 8), new LegPose(-4, 26, 45, 8), -6));
    private readonly float shortBlend = 4;
    private readonly float longBlend = 8;
    private readonly float jogPace = 3.6f;
    private readonly float sprintPace = 6.8f;
    private (PlayerAction Action, int Param, int Start) key;
    private float blendTime = 0.1f;
    private float blendLeft;
    private float stride;
    private float clock;
    private float calm;
    private float landing;
    private float glide;
    private float aloft;
    private float yaw;
    private float pitch;
    private float roll;
    private float lift;
    private float fromLift;
    private Quaternion lean = Quaternion.Identity;
    private Quaternion fromTurn = Quaternion.Identity;
    private bool wasGrounded = true;
    private bool isStarted;

    /// <summary>The pose worked out last.</summary>
    public BodyPose Pose { get; } = new();

    /// <summary>How the whole body is turned about its middle, for leans, spins and flips.</summary>
    public Quaternion Turn { get; private set; } = Quaternion.Identity;

    /// <summary>How far the whole body is raised.</summary>
    public float Lift { get; private set; }

    /// <summary>Whether the blade in the right hand is cutting, which is when it leaves a streak.</summary>
    public bool IsSlashing { get; private set; }

    /// <summary>Whether the blade in the left hand is cutting.</summary>
    public bool IsOffSlashing { get; private set; }

    /// <summary>Works out the pose of this moment.</summary>
    /// <param name="state">What the hero does.</param>
    /// <param name="tick">The tick shown, which may lie between two whole ticks.</param>
    /// <param name="pace">How fast the hero moves over the ground, in meters per second.</param>
    /// <param name="rise">How fast the hero rises.</param>
    /// <param name="delta">The seconds since the last call.</param>
    public void Update(PlayerState state, double tick, float pace, float rise, float delta)
    {
        float time = MathF.Max(0, (float)(tick - state.ActionStart));
        (PlayerAction Action, int Param, int Start) now = (state.Action, state.Param, state.ActionStart);
        clock += delta;
        calm = state.Action == PlayerAction.Idle ? calm + delta : 0;
        aloft = Mathf.MoveToward(aloft, state.Grounded ? 0 : 1, isStarted ? delta * 8 : 1);
        yaw = pitch = roll = lift = 0;
        lean = Quaternion.Identity;
        IsSlashing = IsOffSlashing = false;

        if (now != key)
        {
            from.Copy(Pose);
            fromTurn = Turn;
            fromLift = Lift;
            blendTime = BlendFor(state, key.Action);
            blendLeft = isStarted ? blendTime : 0;
            key = now;
        }

        switch (state.Action)
        {
            case PlayerAction.Move:
                Perform(state, time, pace, rise, delta);
                break;

            case PlayerAction.Guard:
                Strike(state.Form, guard, time, target);
                break;

            case PlayerAction.Dodge:
                Play(dodge, time, target);
                Hold(state.Form, rolling, 1, target);
                break;

            case PlayerAction.Slide:
                clips.Clip("UAL2/NinjaJump_Idle").Sample(0.3f, target);
                pitch = MathF.Tau * Ease(time / Tuning.SlideTicks);
                break;

            case PlayerAction.Cast:
                Cast(state, time);
                Fly(arts.Hover, time);
                break;

            case PlayerAction.Item:
                Play(item, time, target);
                Guide(state.Form, raised, Ease(time / 12) * (1 - Ease((time - 20) / 12)), target);
                Poise(state.Form);
                Fly(arts.Hover, time);
                break;

            case PlayerAction.Transform:
                Transform(time);
                Fly(arts.Hover, time);
                break;

            case PlayerAction.Flinch:
                Flinch(state, time);
                Fly(recoil, time);
                break;

            case PlayerAction.Tumble:
                Play(tumble, time, target);
                break;

            case PlayerAction.Down:
                Play(down, time, target);
                Lay(state.Form, Ease((time - 2) / 12), 1 - Ease((time - 26) / 14));
                break;

            case PlayerAction.Fallen:
                Fall(state, time);
                break;

            default:
                Stand(state, tick, pace, rise, delta, target);
                break;
        }

        wasGrounded = state.Grounded;
        isStarted = true;
        blendLeft = MathF.Max(0, blendLeft - delta);
        float share = blendTime <= 0 ? 1 : Ease(1 - (blendLeft / blendTime));
        Pose.Copy(from);
        Pose.Blend(target, share);
        Turn = fromTurn.Slerp(lean * new Quaternion(Vector3.Up, yaw) * new Quaternion(Vector3.Right, pitch) * new Quaternion(Vector3.Back, roll), share).Normalized();
        Lift = Mathf.Lerp(fromLift, lift, share);
    }

    private float BlendFor(PlayerState state, PlayerAction before)
        => state.Action switch
        {
            PlayerAction.Move => Lead(content.Moves.Find((MoveId)state.Param), 0) * SimTime.Delta,
            PlayerAction.Guard => 0.08f,
            PlayerAction.Dodge or PlayerAction.Slide => 0.06f,
            PlayerAction.Flinch => 0.04f,
            PlayerAction.Idle => before is PlayerAction.Dodge or PlayerAction.Slide ? 0.1f : 0.17f,
            _ => 0.1f
        };

    // How many ticks a body takes to come into a step of a move: all there are until the blade cuts or the shot leaves, since a limb that has to be there sooner jumps.
    private float Lead(MoveDefinition? move, int tick)
    {
        float next = float.MaxValue;

        foreach (HitDefinition hit in move?.Hits ?? [])
        {
            next = hit.Start > tick ? MathF.Min(next, hit.Start) : next;
        }

        foreach (ShotDefinition shot in move?.Shots ?? [])
        {
            next = shot.Tick > tick ? MathF.Min(next, shot.Tick) : next;
        }

        return Math.Clamp(next - tick - 1, shortBlend, longBlend);
    }

    // Standing, running and everything in the air that is not an action, with a few ticks between the ground and the air in which it is some of both.
    private void Stand(PlayerState state, double tick, float pace, float rise, float delta, BodyPose pose)
    {
        float run = Math.Clamp((pace - jogPace) / (sprintPace - jogPace), 0, 1);
        stride = Mathf.PosMod(stride + (pace * delta / Mathf.Lerp(3.35f, 5, run)), 1);
        glide = Mathf.MoveToward(glide, state.Gliding ? 1 : 0, delta * 7);
        landing = state.Grounded && !wasGrounded ? 1 : MathF.Max(0, landing - (delta * 4.5f));
        pitch = glide * 1.05f;

        if (aloft < 1)
        {
            Tread(state.Form, Math.Clamp(pace / 1.3f, 0, 1), run, pose);
        }

        if (aloft > 0)
        {
            Leap(state, (float)(tick - state.JumpTick), rise, air);
            pose.Blend(air, Ease(aloft));
        }
    }

    private void Leap(PlayerState state, float sinceJump, float rise, BodyPose pose)
    {
        clips.Clip("UAL1/Jump").Sample(clock, pose, true);
        clips.Clip("UAL1/Jump_Start").Sample(0.36f, scratch);
        pose.Blend(scratch, Math.Clamp((rise + 1) / 6, 0, 1));

        if (state.DoubleJumped && sinceJump is >= 0 and < 20)
        {
            clips.Clip("UAL2/NinjaJump_Idle").Sample(0.3f, scratch);
            pose.Blend(scratch, MathF.Min(1, MathF.Sin(MathF.PI * sinceJump / 20) * 1.7f));
            pitch += MathF.Tau * Ease(sinceJump / 18);
        }

        Hold(state.Form, dropping.Toward(lifted, Math.Clamp((rise + 4) / 8, 0, 1)).Toward(trailing, glide), 1, pose);

        // The stretched feet would reach through the ground upon landing.
        pose.Hips += Vector3.Up * 0.08f;
    }

    private void Tread(FormId form, float moving, float run, BodyPose pose)
    {
        Ready(form, pose);
        clips.Clip("UAL1/Idle").Sample(clock, scratch, true);
        Hold(form, lowered, 1, scratch);
        pose.Blend(scratch, Math.Clamp((calm - 2.5f) / 0.8f, 0, 1));

        if (moving > 0)
        {
            BodyClip jog = clips.Clip("UAL1/Jog_Fwd");
            jog.Sample(stride * jog.Length, scratch, true);

            if (run > 0)
            {
                BodyClip sprint = clips.Clip("UAL1/Sprint");
                sprint.Sample(stride * sprint.Length, other, true);
                scratch.Blend(other, run);
            }

            pose.Blend(scratch, moving);
        }

        if (landing > 0)
        {
            clips.Clip("UAL1/Jump_Land").Sample(0.14f, scratch);
            pose.Blend(scratch, MathF.Min(landing * 1.2f, 1) * (1 - (moving * 0.6f)));
        }

        // The arms of a runner swing up to the face, which is no place for a blade. They swing lower with one in the hand, in time with the legs, and keep it pointed ahead.
        float swing = 0.5f + (0.5f * MathF.Cos(MathF.Tau * stride));
        bender.Arm(pose, -1, behind.Toward(ahead, swing), form == FormId.Tide ? 0 : moving);
        bender.Arm(pose, 1, ahead.Toward(behind, swing), form == FormId.Ember ? moving : 0);
    }

    private void Ready(FormId form, BodyPose pose)
    {
        clips.Clip("UAL1/Sword_Idle").Sample(clock, pose, true);
        Guide(form, poised, 0, pose);
    }

    // The animations know of no blade in the left hand, which casts and lifts what is used and would swing one past the face. In Ember it is led by hand from its stance to where it is wanted.
    private void Guide(FormId form, ArmPose arm, float reach, BodyPose pose)
        => bender.Arm(pose, 1, poised.Toward(arm, reach), form == FormId.Ember ? 1 : 0);

    // The clips in which the left hand is the one to do something lead the right one past the face, which is no way for a blade. It stays in its stance instead.
    private void Poise(FormId form)
        => bender.Arm(target, -1, poised, form == FormId.Tide ? 0 : 1);

    private void Hold(FormId form, ArmPose arm, float weight, BodyPose pose)
    {
        bender.Arm(pose, -1, arm, form == FormId.Tide ? 0 : weight);
        bender.Arm(pose, 1, arm, form == FormId.Ember ? weight : 0);
    }

    private void Lay(FormId form, float rise, float weight)
    {
        bender.Lay(target, -1, rise, form == FormId.Tide ? 0 : weight);
        bender.Lay(target, 1, rise, form == FormId.Ember ? weight : 0);
    }

    private void Perform(PlayerState state, float time, float pace, float rise, float delta)
    {
        MoveId id = (MoveId)state.Param;
        MoveDefinition? move = content.Moves.Find(id);
        MoveArt art = arts.Find(id);
        int index = art.StepAt(time);
        ClipStep step = art.Steps[index];
        BodyPose pose = step.IsUpper ? other : target;
        float lead = Lead(move, step.Tick);

        // Running mixes its clips in the same spare poses as the step does, so it has to be done with them first.
        if (step.IsUpper)
        {
            Stand(state, state.ActionStart + time, pace, rise, delta, target);
        }

        Strike(state.Form, step, time, pose);

        if (index > 0 && time - step.Tick < lead)
        {
            Strike(state.Form, art.Steps[index - 1], time, scratch);
            scratch.Blend(pose, Ease((time - step.Tick) / lead));
            pose.Copy(scratch);
        }

        if (step.IsUpper)
        {
            // A runner leans forward from the hips. The chest makes up for it and bears itself as it does on a hero who stands, or the shot would be aimed at the ground.
            Ready(state.Form, scratch);
            Quaternion bearing = target.Rotations[(int)BodyBone.Hips].Inverse() * scratch.Rotations[(int)BodyBone.Hips];
            target.Overlay(other, BodyPose.Upper, 1);
            target.Rotations[(int)BodyBone.Spine] = (Quaternion.Identity.Slerp(bearing.Normalized(), 0.85f) * target.Rotations[(int)BodyBone.Spine]).Normalized();
        }
        else
        {
            Fly(art.Flight ?? arts.Hover, time);
        }

        bool isSpinning = false;

        foreach (Twirl twirl in art.Twirls)
        {
            float share = twirl.Share(time);
            isSpinning |= twirl.Yaw != 0 && share is > 0 and < 1;
            yaw += MathF.Tau * twirl.Yaw * share;
            pitch += MathF.Tau * twirl.Pitch * share;
            roll += MathF.Tau * twirl.Roll * share;
        }

        foreach (HitDefinition hit in move?.Hits ?? [])
        {
            if (time >= hit.Start - 1 && time < hit.End + 1)
            {
                // The body may already be on its way to the next step while the blade of this one finishes its cut.
                bool isOff = art.Steps[art.StepAt(hit.Start)].IsMirrored;
                IsSlashing |= isSpinning || !isOff;
                IsOffSlashing |= isSpinning || isOff;
            }
        }
    }

    // The hand that does not strike or guard in Ember has to be told to keep its blade out of the way as well.
    private void Strike(FormId form, ClipStep step, float time, BodyPose pose)
    {
        Play(step, time, pose);
        bender.Arm(pose, step.IsMirrored ? -1 : 1, aside, form == FormId.Ember ? 1 : 0);
    }

    // Lifts the feet off the ground an animation planted them on, as far as the hero is in the air.
    private void Fly(Flight flight, float time)
    {
        if (aloft <= 0)
        {
            return;
        }

        FlightBeat beat = flight.At(time);
        target.Hips = target.Hips.Lerp(hips, aloft);
        bender.Leg(target, 1, beat.Left, aloft);
        bender.Leg(target, -1, beat.Right, aloft);
        lean = new Quaternion(Vector3.Up, Mathf.DegToRad(beat.Yaw) * aloft) * new Quaternion(Vector3.Right, Mathf.DegToRad(beat.Pitch) * aloft) * new Quaternion(Vector3.Back, Mathf.DegToRad(beat.Roll) * aloft);
    }

    // A blow throws the arms wide, blades and all, or they would come up right before the face. Then the hero finds back into its stance.
    private void Flinch(PlayerState state, float time)
    {
        clips.Clip((state.ActionStart & 1) == 0 ? "UAL1/Hit_Chest" : "UAL1/Hit_Head").Sample(time * SimTime.Delta, target);
        Hold(state.Form, floating.Toward(aside, Ease(time / 12)), 1, target);
        Ready(state.Form, scratch);
        target.Blend(scratch, Ease((time - 8) / 14));
    }

    // Whoever is felled throws the arms wide and drops with them limp, and one who is in the air tumbles until it meets the ground.
    private void Fall(PlayerState state, float time)
    {
        Play(fallen, time, target);
        float limp = Ease(time / 8);
        bender.Arm(target, -1, floating.Toward(bender.Lying(target, -1, 0), limp), state.Form == FormId.Tide ? 0 : 1);
        bender.Arm(target, 1, floating.Toward(bender.Lying(target, 1, 0), limp), state.Form == FormId.Ember ? 1 : 0);

        if (aloft > 0)
        {
            Play(tumble, time, scratch);
            target.Blend(scratch, Ease(aloft));
        }
    }

    private void Cast(PlayerState state, float time)
    {
        SpellId id = (SpellId)state.Param;
        SpellDefinition? spell = content.Spells.Find(id);
        float release = spell?.Release ?? 10;
        float duration = spell?.Duration ?? 30;

        if (id == SpellId.Mirror)
        {
            Strike(state.Form, mirror, time, target);
            return;
        }

        if (time < release)
        {
            clips.Clip("UAL1/Spell_Simple_Enter").Sample(Mathf.Lerp(0.05f, 0.53f, time / release), target);
        }
        else if (time < release + 10)
        {
            clips.Clip("UAL1/Spell_Simple_Shoot").Sample((time - release) / 10 * 0.5f, target);
        }
        else
        {
            clips.Clip("UAL1/Spell_Simple_Exit").Sample((time - release - 10) / MathF.Max(duration - release - 10, 1) * 0.43f, target);
        }

        Guide(state.Form, casting, Ease((time - release + 8) / 8) * (1 - Ease((time - release - 10) / MathF.Max(duration - release - 10, 1))), target);
        Poise(state.Form);

        if (id == SpellId.Flare)
        {
            yaw = MathF.Tau * Ease((time - release + 4) / 16);
        }
        else if (id == SpellId.Pull)
        {
            yaw = -MathF.Tau * Ease((time - 2) / release);
        }
        else if (id == SpellId.Mend)
        {
            lift = 0.12f * MathF.Sin(MathF.PI * Math.Clamp(time / duration, 0, 1));
        }
    }

    // A crouch that gathers, then a leap with arms flung wide while the body spins.
    private void Transform(float time)
    {
        clips.Clip("UAL1/Jump_Start").Sample(Mathf.Lerp(0, 0.08f, Math.Clamp(time / 14, 0, 1)), target);
        clips.Clip("UAL2/NinjaJump_Start").Sample(Mathf.Lerp(0.1f, 0.4f, Math.Clamp((time - 14) / 10, 0, 1)), scratch);
        target.Blend(scratch, Ease((time - 13) / 5));
        lift = 0.45f * MathF.Sin(MathF.PI * Math.Clamp((time - 13) / (Tuning.TransformTicks - 13), 0, 1));
        yaw = MathF.Tau * 2 * Ease((time - 13) / 27);
    }

    private void Play(ClipStep step, float time, BodyPose pose)
        => clips.Clip(step.Clip, step.IsMirrored).Sample(step.TimeAt(time), pose);

    private float Ease(float share)
    {
        float clamped = Math.Clamp(share, 0, 1);
        return clamped * clamped * (3 - (2 * clamped));
    }
}
