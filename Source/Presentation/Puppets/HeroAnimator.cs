namespace Markwardt.ActionSim;

/// <summary>
/// Works out how a hero holds itself from what the simulation says it does. Nothing is remembered but the last pose, which every
/// change of action is blended from, so the same state always ends in the same picture.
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
    private readonly ClipStep guard = new(0, "UAL2/Sword_Block", [(0, 0), (4, 0.16f), (22, 0.5f), (30, 0.85f)]);
    private readonly ClipStep mirror = new(0, "UAL2/Sword_Block", [(0, 0), (3, 0.16f), (26, 0.5f), (34, 0.85f)]);
    private readonly ClipStep dodge = new(0, "UAL1/Roll", [(0, 0.08f), (24, 0.92f)]);
    private readonly ClipStep item = new(0, "UAL2/Consume", [(0, 0.05f), (14, 0.45f), (24, 0.9f), (34, 1.25f)]);
    private readonly ClipStep tumble = new(0, "UAL2/Hit_Knockback", [(0, 0.04f), (8, 0.2f), (600, 0.2f)]);
    private readonly ClipStep down = new(0, "UAL2/LayToIdle", [(0, 0), (10, 0.25f), (40, 1.45f)]);
    private readonly ClipStep fallen = new(0, "UAL1/Death01", [(0, 0.55f), (30, 1.5f), (60, 2.3f), (6000, 2.3f)]);
    private readonly float stepBlend = 3;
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
    private bool wasGrounded = true;
    private bool isStarted;

    /// <summary>The pose worked out last.</summary>
    public BodyPose Pose { get; } = new();

    /// <summary>The turn of the whole body about the upright axis, in radians.</summary>
    public float Yaw { get; private set; }

    /// <summary>The forward tumble of the whole body, in radians.</summary>
    public float Pitch { get; private set; }

    /// <summary>The turn of the whole body about the forward axis, in radians.</summary>
    public float Roll { get; private set; }

    /// <summary>How far the whole body is raised.</summary>
    public float Lift { get; private set; }

    /// <summary>Whether a blade is cutting, which is when it leaves a streak.</summary>
    public bool IsSlashing { get; private set; }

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
        Yaw = Pitch = Roll = Lift = 0;
        IsSlashing = false;

        if (now != key)
        {
            from.Copy(Pose);
            blendTime = BlendFor(state.Action, key.Action);
            blendLeft = isStarted ? blendTime : 0;
            key = now;
            isStarted = true;
        }

        switch (state.Action)
        {
            case PlayerAction.Move:
                Perform(state, time, pace, rise, delta);
                break;

            case PlayerAction.Guard:
                Play(guard, time, target);
                break;

            case PlayerAction.Dodge:
                Play(dodge, time, target);
                break;

            case PlayerAction.Slide:
                clips.Clip("UAL2/NinjaJump_Idle").Sample(0.3f, target);
                Pitch = MathF.Tau * Ease(time / Tuning.SlideTicks);
                break;

            case PlayerAction.Cast:
                Cast(state, time);
                break;

            case PlayerAction.Item:
                Play(item, time, target);
                break;

            case PlayerAction.Transform:
                Transform(time);
                break;

            case PlayerAction.Flinch:
                clips.Clip((state.ActionStart & 1) == 0 ? "UAL1/Hit_Chest" : "UAL1/Hit_Head").Sample(time * SimTime.Delta, target);
                break;

            case PlayerAction.Tumble:
                Play(tumble, time, target);
                break;

            case PlayerAction.Down:
                Play(down, time, target);
                break;

            case PlayerAction.Fallen:
                Play(fallen, time, target);
                break;

            default:
                Stand(state, tick, pace, rise, delta, target);
                break;
        }

        wasGrounded = state.Grounded;
        blendLeft = MathF.Max(0, blendLeft - delta);
        Pose.Copy(from);
        Pose.Blend(target, blendTime <= 0 ? 1 : Ease(1 - (blendLeft / blendTime)));
    }

    private float BlendFor(PlayerAction action, PlayerAction before)
        => action switch
        {
            PlayerAction.Move => before == PlayerAction.Move ? 0.09f : 0.06f,
            PlayerAction.Guard => 0.05f,
            PlayerAction.Dodge or PlayerAction.Slide => 0.06f,
            PlayerAction.Flinch => 0.04f,
            PlayerAction.Idle => before is PlayerAction.Dodge or PlayerAction.Slide ? 0.1f : 0.17f,
            _ => 0.1f
        };

    // Standing, running and everything in the air that is not an action.
    private void Stand(PlayerState state, double tick, float pace, float rise, float delta, BodyPose pose)
    {
        float run = Math.Clamp((pace - jogPace) / (sprintPace - jogPace), 0, 1);
        float moving = Math.Clamp(pace / 1.3f, 0, 1);
        stride = Mathf.PosMod(stride + (pace * delta / Mathf.Lerp(3.35f, 5, run)), 1);
        glide = Mathf.MoveToward(glide, state.Gliding ? 1 : 0, delta * 7);
        landing = MathF.Max(0, landing - (delta * 5.5f));

        if (state.Grounded && !wasGrounded)
        {
            landing = 1;
        }

        if (!state.Grounded)
        {
            float sinceJump = (float)(tick - state.JumpTick);
            clips.Clip("UAL1/Jump").Sample(clock, pose, true);
            clips.Clip("UAL1/Jump_Start").Sample(0.36f, scratch);
            pose.Blend(scratch, Math.Clamp((rise + 1) / 6, 0, 1));

            if (state.DoubleJumped && sinceJump is >= 0 and < 20)
            {
                clips.Clip("UAL2/NinjaJump_Idle").Sample(0.3f, scratch);
                pose.Blend(scratch, MathF.Min(1, MathF.Sin(MathF.PI * sinceJump / 20) * 1.7f));
                Pitch = MathF.Tau * Ease(sinceJump / 18);
            }

            Pitch += glide * 1.05f;
            return;
        }

        BodyClip ready = clips.Clip("UAL1/Sword_Idle");
        ready.Sample(clock, pose, true);
        clips.Clip("UAL1/Idle").Sample(clock, scratch, true);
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
            pose.Blend(scratch, landing * 0.75f * (1 - (moving * 0.6f)));
        }
    }

    private void Perform(PlayerState state, float time, float pace, float rise, float delta)
    {
        MoveId id = (MoveId)state.Param;
        MoveArt art = arts.Find(id);
        int index = 0;

        while (index + 1 < art.Steps.Length && art.Steps[index + 1].Tick <= time)
        {
            index++;
        }

        ClipStep step = art.Steps[index];
        BodyPose pose = step.IsUpper ? other : target;
        Play(step, time, pose);

        if (index > 0 && time - step.Tick < stepBlend)
        {
            Play(art.Steps[index - 1], time, scratch);
            scratch.Blend(pose, Ease((time - step.Tick) / stepBlend));
            pose.Copy(scratch);
        }

        if (step.IsUpper)
        {
            Stand(state, state.ActionStart + time, pace, rise, delta, target);
            target.Overlay(other, BodyPose.Upper, 1);
        }

        foreach (Twirl twirl in art.Twirls)
        {
            float share = twirl.Share(time);
            Yaw += MathF.Tau * twirl.Yaw * share;
            Pitch += MathF.Tau * twirl.Pitch * share;
            Roll += MathF.Tau * twirl.Roll * share;
        }

        if (content.Moves.Find(id) is { } move)
        {
            foreach (HitDefinition hit in move.Hits)
            {
                IsSlashing |= time >= hit.Start - 3 && time < hit.End + 1;
            }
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
            Play(mirror, time, target);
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

        if (id == SpellId.Flare)
        {
            Yaw = MathF.Tau * Ease((time - release + 4) / 16);
        }
        else if (id == SpellId.Pull)
        {
            Yaw = -MathF.Tau * Ease((time - 2) / release);
        }
        else if (id == SpellId.Mend)
        {
            Lift = 0.12f * MathF.Sin(MathF.PI * Math.Clamp(time / duration, 0, 1));
        }
    }

    // A crouch that gathers, then a leap with arms flung wide while the body spins.
    private void Transform(float time)
    {
        clips.Clip("UAL1/Jump_Start").Sample(Mathf.Lerp(0, 0.08f, Math.Clamp(time / 14, 0, 1)), target);
        clips.Clip("UAL2/NinjaJump_Start").Sample(Mathf.Lerp(0.1f, 0.4f, Math.Clamp((time - 14) / 10, 0, 1)), scratch);
        target.Blend(scratch, Ease((time - 13) / 5));
        Lift = 0.45f * MathF.Sin(MathF.PI * Math.Clamp((time - 13) / (Tuning.TransformTicks - 13), 0, 1));
        Yaw = MathF.Tau * 2 * Ease((time - 13) / 27);
    }

    private void Play(ClipStep step, float time, BodyPose pose)
        => clips.Clip(step.Clip, step.IsMirrored).Sample(step.TimeAt(time), pose);

    private float Ease(float share)
    {
        float clamped = Math.Clamp(share, 0, 1);
        return clamped * clamped * (3 - (2 * clamped));
    }
}
