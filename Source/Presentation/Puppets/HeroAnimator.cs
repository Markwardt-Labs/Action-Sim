namespace Markwardt.LingeringSky;

/// <summary>
/// Works out how a hero holds itself from what the simulation says it does. Nothing is remembered but the last pose, which every
/// change of action is blended from, so the same state always ends in the same picture. The animations were made on the ground and
/// without a blade in the hand, so in the air the legs and the lean of the body come from the flight of the action, and an arm whose
/// clip would swing a blade past the face or into the body is held in a pose of its own. A tool for both hands leads the arms itself.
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
    private readonly Armful armful = new();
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
    private readonly ArmPose warding = new(new Vector3(-0.42f, -0.82f, 0.32f), new Vector3(0.1f, 0.16f, 0.95f), new Vector3(0.3f, 0.9f, -0.1f), 0.8f);
    private readonly ArmPose swept = new(new Vector3(-0.86f, -0.4f, -0.3f), new Vector3(-0.78f, -0.3f, 0.45f), new Vector3(-0.4f, 0.5f, 0.75f), 0.8f);
    private readonly ArmPose casting = new(new Vector3(-0.46f, -0.2f, 0.86f), new Vector3(-0.26f, 0.06f, 0.96f), new Vector3(-0.3f, 0.34f, 0.89f), 0);
    private readonly ArmPose raised = new(new Vector3(-0.78f, 0.36f, 0.4f), new Vector3(-0.42f, 0.88f, 0.22f), new Vector3(-0.3f, 0.94f, 0.12f));
    private readonly ArmPose lowered = new(new Vector3(-0.32f, -0.94f, -0.08f), new Vector3(-0.28f, -0.94f, 0.18f), new Vector3(-0.42f, -0.5f, 0.76f));
    private readonly ClipStep guard = new(0, "UAL2/Sword_Block", [(0, 0), (4, 0.16f), (16, 0.26f)]);
    private readonly ClipStep broken = new(0, "UAL2/Idle_Shield_Break", [(0, 0.04f), (8, 0.22f), (26, 0.62f), (48, 1.02f)]);
    private readonly ClipStep mirror = new(0, "UAL2/Sword_Block", [(0, 0), (3, 0.16f), (26, 0.5f), (34, 0.85f)]);
    private readonly ClipStep dodge = new(0, "UAL1/Roll", [(0, 0.08f), (24, 0.92f)]);
    private readonly ClipStep item = new(0, "UAL2/Consume", [(0, 0.05f), (14, 0.45f), (24, 0.9f), (34, 1.25f)]);
    private readonly ClipStep tumble = new(0, "UAL2/Hit_Knockback", [(0, 0.07f), (8, 0.2f), (600, 0.2f)]);
    private readonly ClipStep down = new(0, "UAL2/LayToIdle", [(0, 0), (10, 0.25f), (40, 1.45f)]);
    private readonly ClipStep fallen = new(0, "UAL1/Death01", [(0, 0.55f), (30, 1.5f), (60, 2.3f), (6000, 2.3f)]);
    private readonly Flight recoil = new(new FlightBeat(0, new LegPose(24, 50, 35, 6), new LegPose(-10, 36, 45, 6)), new FlightBeat(7, new LegPose(66, 62, 35, 8), new LegPose(26, 42, 45, 8), -18), new FlightBeat(22, new LegPose(58, 74, 35, 8), new LegPose(-4, 26, 45, 8), -6));
    private readonly SideStep steps = new();
    private readonly Wield punt = new(
        new(0, new(new(-0.2f, -0.16f, 0.32f), new(0.2f, 1, -0.14f), new(0.1f, 0, 1), 0.3f, 1, 0.05f, 0.3f)),
        new(34, new(new(-0.2f, -0.27f, 0.29f), new(0.2f, 1, 0.12f), new(0.1f, 0, 1), 0.3f, 1, 0.05f, 0.3f)),
        new(60, new(new(-0.19f, -0.38f, 0.22f), new(0.18f, 0.95f, 0.36f), new(0.1f, 0.1f, 1), 0.3f, 1, 0.05f, 0.3f)),
        new(80, new(new(-0.2f, -0.2f, 0.31f), new(0.2f, 1, 0.14f), new(0.1f, 0, 1), 0.3f, 1, 0.35f, 0.3f)),
        new(100, new(new(-0.2f, -0.16f, 0.32f), new(0.2f, 1, -0.14f), new(0.1f, 0, 1), 0.3f, 1, 0.05f, 0.3f)));
    private readonly float shortBlend = 4;
    private readonly float longBlend = 8;
    private readonly float strollPace = 1.9f;
    private readonly float jogPace = 3.6f;
    private readonly float farthestTurn = 1.15f;
    private readonly int landingTicks = 10;
    private readonly float outOfSight = 2.2f;
    private readonly float sprintPace = 6.8f;
    private readonly float strokeSeconds = 2.3f;
    private Footwork? step;
    private (float Aim, int Ticks) stepping;
    private ToolArt? tool;
    private Grasp? hold;
    private Grasp? grasped;
    private Grasp? fromGrasped;
    private WeaponId held;
    private float right;
    private float left;
    private float fromBoth;
    private float apart;
    private float fromApart;
    private float fromSlide;
    private float stroke;
    private (PlayerAction Action, int Param, int Start) key;
    private float blendTime = 0.1f;
    private float blendLeft;
    private float stride;
    private float clock;
    private float calm;
    private float landing;
    private float since;
    private float gesturing;
    private float attention;
    private FolkGesture gesture;
    private Vector2 gaze;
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

    /// <summary>Whether a tool has just fallen onto the ground, which shakes for a moment.</summary>
    public bool HasLanded { get; private set; }

    /// <summary>How far a tool is pushed through the hands.</summary>
    public float Slide { get; private set; }

    /// <summary>How much the left hand holds on to what the right one holds.</summary>
    public float Both { get; private set; }

    /// <summary>How far a swing that is held back has built up, from zero to one.</summary>
    public float Charge { get; private set; }

    /// <summary>How hard a blow shakes the guard at this moment, from one right after it to zero.</summary>
    public float Jolt { get; set; }

    /// <summary>How far a hero who sprints leans into its turn, in radians, to the left when greater than zero.</summary>
    public float Bank { get; set; }

    /// <summary>What the hero does while somebody speaks. The place it looks at is given in the space the body stands in.</summary>
    public HeroPart Part { get; set; }

    /// <summary>Whether the hero stands at ease from the start, where nothing can happen to them.</summary>
    public bool IsAtEase { get; set; }

    private Mime Gestures => field ??= new Mime(clips, bender);

    /// <summary>Tells what a hero has in its hands, which is not its weapon while they are busy with something else.</summary>
    /// <param name="state">What the hero does.</param>
    /// <returns>The weapon.</returns>
    public WeaponId Held(PlayerState state)
        => state.Riding != 0 ? WeaponId.Pole : state.Carry != PropKind.None || Part.IsUnarmed ? WeaponId.Bare : state.Wielded;

    /// <summary>Tells whether a hero eats, which is what one does with an item who does not hold the blade.</summary>
    /// <param name="state">What the hero does.</param>
    /// <returns>Whether there is bread in the left hand.</returns>
    public bool IsEating(PlayerState state)
        => state is { Action: PlayerAction.Item, Param: (int)CommandCode.Bread or (int)CommandCode.Jam };

    /// <summary>Takes over how long the arms of the body are that is to be posed.</summary>
    /// <param name="puppet">The body.</param>
    public void Measure(Puppet puppet)
        => bender.Measure(puppet);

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
        calm = IsAtEase ? 10 : state.Action == PlayerAction.Idle ? calm + delta : 0;
        aloft = Mathf.MoveToward(aloft, state.Grounded ? 0 : 1, isStarted ? delta * 8 : 1);
        yaw = pitch = roll = lift = 0;
        lean = Quaternion.Identity;
        IsSlashing = IsOffSlashing = HasLanded = false;
        held = Held(state);
        tool = arts.Tool(held);
        hold = null;
        right = held == WeaponId.Bare || (held == WeaponId.Blade && state.Form == FormId.Tide) ? 0 : 1;
        left = held == WeaponId.Blade && state.Form == FormId.Ember ? 1 : 0;
        Charge = 0;

        if (now != key)
        {
            from.Copy(Pose);
            fromTurn = Turn;
            fromLift = Lift;
            fromBoth = Both;
            fromApart = apart;
            fromGrasped = grasped;
            fromSlide = Slide;
            blendTime = BlendFor(state, key.Action);
            blendLeft = isStarted ? blendTime : 0;
            key = now;
        }

        switch (state.Action)
        {
            case PlayerAction.Move:
                Perform(state, time, pace, rise, delta);
                break;

            case PlayerAction.Guard when state.IsGuarding:
                Brace(time);
                break;

            case PlayerAction.Dodge when state.Wielded != WeaponId.Blade && state.Param != 1:
                Sidestep(state, time);
                break;

            case PlayerAction.Dodge:
                Play(dodge, time, target);
                Hold(rolling, 1, target);
                hold = tool?.Roll;
                break;

            case PlayerAction.Charge:
                Gather(state, time, pace);
                break;

            case PlayerAction.Talk:
                Listen(state, tick, pace, rise, delta);
                break;

            case PlayerAction.Slide:
                clips.Clip("UAL2/NinjaJump_Idle").Sample(0.3f, target);
                pitch = MathF.Tau * Ease(time / Tuning.SlideTicks);
                hold = tool?.Roll;
                break;

            case PlayerAction.Cast:
                Cast(state, time);
                Fly(arts.Hover, time);
                hold = tool?.Ease;
                break;

            case PlayerAction.Item when IsEating(state):
                Eat(state, tick, time, pace, rise, delta);
                break;

            case PlayerAction.Item:
                Play(item, time, target);
                Guide(raised, Ease(time / 12) * (1 - Ease((time - 20) / 12)), target);
                Poise();
                Fly(arts.Hover, time);
                break;

            case PlayerAction.Transform:
                Transform(time);
                Fly(arts.Hover, time);
                hold = tool?.Air;
                break;

            case PlayerAction.Flinch:
                Flinch(state, time);
                Fly(recoil, time);
                hold = tool is null ? null : tool.Struck.Toward(tool.Stand, Ease((time - 8) / 14)) with { Both = MathF.Max(fromBoth, Ease((time - 2) / 12)) };
                break;

            case PlayerAction.Tumble:
                Play(tumble, time, target);
                break;

            case PlayerAction.Down:
                Play(down, time, target);
                Lay(Ease((time - 2) / 12), 1 - Ease((time - 26) / 14));
                break;

            case PlayerAction.Fallen:
                Fall(state, time);
                break;

            case PlayerAction.Idle when state.Riding != 0:
                Punt(pace, delta);
                break;

            default:
                Stand(state, tick, pace, rise, delta, target);
                Bear(state);
                break;
        }

        // From one hold to another the tool goes its own way as well, and the arms with it. Poses that are mixed joint by joint would swing it about.
        float floor = state.Grounded && state.Riding == 0 ? tool?.Girth ?? 0 : -9;
        bool isLeading = tool is not null && hold is not null && fromGrasped is not null;

        if (!isLeading && tool is not null && hold is { } grasp)
        {
            bender.Wield(target, grasp, tool.Length, floor, 1);
        }

        wasGrounded = state.Grounded;
        isStarted = true;
        blendLeft = MathF.Max(0, blendLeft - delta);
        float share = blendTime <= 0 ? 1 : Ease(1 - (blendLeft / blendTime));
        Pose.Copy(from);
        Pose.Blend(target, share);
        Turn = fromTurn.Slerp(lean * new Quaternion(Vector3.Up, yaw) * new Quaternion(Vector3.Right, pitch) * new Quaternion(Vector3.Back, roll), share).Normalized();
        Lift = Mathf.Lerp(fromLift, lift, share);
        Both = tool is null ? 0 : Mathf.Lerp(fromBoth, hold?.Both ?? 0, share);
        apart = Mathf.Lerp(fromApart, hold?.Apart ?? apart, share);
        Slide = tool is null ? 0 : Mathf.Lerp(fromSlide, hold?.Slide ?? 0, share);
        grasped = isLeading ? fromGrasped!.Value.Toward(hold!.Value, share) : tool is null ? null : hold;

        if (isLeading)
        {
            bender.Wield(Pose, grasped!.Value, tool!.Length, floor, 1);
        }
        else
        {
            bender.Join(Pose, apart, Both);
        }
    }

    // Whoever is spoken to stands at ease, walks without haste where the story leads them, looks at whoever speaks and answers without words.
    private void Listen(PlayerState state, double tick, float pace, float rise, float delta)
    {
        calm = 10;
        Stand(state, tick, 0, rise, delta, target);
        float going = Ease((pace - 0.12f) / 0.5f);

        if (going > 0)
        {
            float hurry = Math.Clamp((pace - strollPace) / (jogPace - strollPace), 0, 1);
            stride = Mathf.PosMod(stride + (pace * delta / Mathf.Lerp(1.6f, 3.35f, hurry)), 1);
            BodyClip walk = clips.Clip("UAL1/Walk");
            walk.Sample(stride * walk.Length, scratch, true);

            if (hurry > 0)
            {
                BodyClip jog = clips.Clip("UAL1/Jog_Fwd");
                jog.Sample(stride * jog.Length, other, true);
                scratch.Blend(other, hurry);
            }

            target.Blend(scratch, going);
        }

        since += delta;

        // One gesture is put aside before the next is made.
        if (gesture != Part.Gesture)
        {
            gesturing = Mathf.MoveToward(gesturing, 0, delta * 6);

            if (gesturing <= 0)
            {
                (gesture, since) = (Part.Gesture, 0);
            }
        }
        else
        {
            gesturing = Mathf.MoveToward(gesturing, gesture == FolkGesture.Stand ? 0 : 1, delta * 3.6f);
        }

        if (tool is null && state.Carry == PropKind.None)
        {
            Gestures.Copy(target, gesture, since, clock, Ease(gesturing) * (1 - going));
        }

        Bear(state);
        Heed(delta);
    }

    // The head turns to what is looked at, as far as a neck does, and the chest goes a little of the way.
    private void Heed(float delta)
    {
        Vector3 eyes = bender.At(target, BodyBone.Head).Origin + new Vector3(0, 0.09f, 0);
        Vector3 way = (Part.Look ?? eyes) - eyes;
        float around = MathF.Atan2(way.X, way.Z);
        bool isSeen = Part.Look is not null && Heading.Flat(way).Length() > 0.05f && MathF.Abs(around) < outOfSight && gesture != FolkGesture.LookUp;

        if (isSeen)
        {
            Vector2 wanted = new(Math.Clamp(around, -farthestTurn, farthestTurn), Math.Clamp(-MathF.Atan2(way.Y, Heading.Flat(way).Length()), -0.55f, 0.55f));
            gaze = attention <= 0.01f ? wanted : gaze.Lerp(wanted, Math.Clamp(delta * 7, 0, 1));
        }

        attention = Mathf.MoveToward(attention, isSeen ? 1 : 0, delta * 2.6f);
        Quaternion by = Quaternion.Identity.Slerp(new Quaternion(Vector3.Up, gaze.X) * new Quaternion(Vector3.Right, gaze.Y), Ease(attention));
        Quaternion trunk = Quaternion.Identity.Slerp(by, 0.22f);
        Quaternion neck = Quaternion.Identity.Slerp(by * trunk.Inverse(), 0.4f);
        bender.Twist(target, BodyBone.UpperChest, trunk);
        bender.Twist(target, BodyBone.Neck, neck);
        bender.Twist(target, BodyBone.Head, by * trunk.Inverse() * neck.Inverse());
    }

    private float BlendFor(PlayerState state, PlayerAction before)
        => state.Action switch
        {
            PlayerAction.Move => Lead(content.Moves.Find((MoveId)state.Param), 0) * SimTime.Delta,
            PlayerAction.Guard => state.IsGuarding ? 0.08f : 0.1f,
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
            Tread(Math.Clamp(pace / 1.3f, 0, 1), run, pace, pose);
        }

        if (tool is not null)
        {
            // It bobs with every step, and the arm that holds it gives way a little.
            float moving = Math.Clamp(pace / 1.3f, 0, 1);
            Vector3 bob = new(0, 0.018f * MathF.Cos(MathF.Tau * 2 * stride), 0.045f * MathF.Cos(MathF.Tau * stride));
            Grasp carried = tool.Stand.Toward(tool.Ease, Ease((calm - 2.5f) / 0.8f)).Toward(tool.Run with { Grip = tool.Run.Grip + bob }, Ease(moving));
            hold = carried.Toward(tool.Air, Ease(aloft));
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

        Hold(dropping.Toward(lifted, Math.Clamp((rise + 4) / 8, 0, 1)).Toward(trailing, glide), 1, pose);

        // The stretched feet would reach through the ground upon landing.
        pose.Hips += Vector3.Up * 0.08f;
    }

    private void Tread(float moving, float run, float pace, BodyPose pose)
    {
        Ready(pose);
        clips.Clip("UAL1/Idle").Sample(clock, scratch, true);
        Hold(lowered, 1, scratch);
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

        // A sprint throws the chest ahead, while the head still looks where it goes.
        float haste = Ease((run >= 1 ? pace - Tuning.RunSpeed : 0) / (Tuning.RunSpeed * (Tuning.SprintPace - 1)));

        if (haste > 0)
        {
            bender.Twist(pose, BodyBone.Spine, new Quaternion(Vector3.Right, 0.26f * haste));
            bender.Twist(pose, BodyBone.Head, new Quaternion(Vector3.Right, -0.21f * haste));
            lean = new Quaternion(Vector3.Back, Bank * haste);
        }

        // The arms of a runner swing up to the face, which is no place for a blade. They swing lower with one in the hand, in time with the legs, and keep it pointed ahead.
        float swing = 0.5f + (0.5f * MathF.Cos(MathF.Tau * stride));
        bender.Arm(pose, -1, behind.Toward(ahead, swing), tool is null ? right * moving : 0);
        bender.Arm(pose, 1, ahead.Toward(behind, swing), left * moving);
    }

    // The guard stands for as long as it is held: the chest breathes behind it, and a blow it takes drives it back for a moment.
    private void Brace(float time)
    {
        Strike(guard, time, target);
        float breath = MathF.Sin(clock * 2.6f) * Ease((time - 8) / 20);
        float jolt = Jolt * Jolt;
        target.Hips += new Vector3(0, (0.008f * breath) - (0.05f * jolt), -0.07f * jolt);
        bender.Twist(target, BodyBone.Spine, new Quaternion(Vector3.Right, (0.02f * breath) - (0.22f * jolt)));
        hold = tool is null ? null : tool.Guard with { Grip = tool.Guard.Grip + new Vector3(0, (0.006f * breath) + (0.03f * jolt), -0.09f * jolt) };
    }

    // A quick step to any side. The arms are thrown out against it, and what the hero holds stays between it and whoever it faces.
    private void Sidestep(PlayerState state, float time)
    {
        int ticks = content.Weapons[state.Wielded].StepTicks;

        if (step is null || stepping != (state.StepAim, ticks))
        {
            stepping = (state.StepAim, ticks);
            step = steps.Toward(state.StepAim, ticks);
        }

        Ready(target);
        bender.Stand(target, step.At(time));
        float share = time / ticks;
        float sway = Ease(share / 0.2f) * (1 - Ease((share - 0.45f) / 0.4f));
        hold = tool?.Step.Toward(tool.Stand, Ease((share - 0.6f) / 0.4f));

        if (tool is null)
        {
            bender.Arm(target, -1, poised.Toward(swept, sway * 0.7f), 1);
            bender.Arm(target, 1, warding.Toward(swept, sway), 1);
        }

        Fly(arts.Hover, time);
    }

    // The swing is held back over the shoulder, and it trembles more the longer it waits.
    private void Gather(PlayerState state, float time, float pace)
    {
        Ready(target);
        Charge = Math.Clamp(time / Math.Max(content.Weapons[state.Wielded].ChargeTicks, 1), 0, 1);
        float strength = Charge * Charge;
        Vector3 tremble = new Vector3(MathF.Sin(clock * 71), MathF.Sin((clock * 83) + 1), MathF.Sin((clock * 67) + 2)) * 0.007f * strength;
        Vector3 sway = new Vector3(MathF.Sin(clock * 59), 0, MathF.Sin((clock * 77) + 1)) * 0.02f * strength;

        if (tool?.Coil is { } coil)
        {
            // Whoever walks with it shuffles, one foot after the other.
            float walk = Math.Clamp(pace / 0.8f, 0, 1);
            float beat = clock * 9;
            Vector3 Shuffle(float phase) => new Vector3(0, MathF.Max(MathF.Sin(beat + phase), 0) * 0.06f, MathF.Cos(beat + phase) * 0.08f) * walk;
            bender.Stand(target, coil with { Place = coil.Place + (tremble * 0.6f) + new Vector3(0, -0.05f * strength, -0.03f * strength), Chest = coil.Chest + new Vector3(-8 * strength, 0, 0), Left = coil.Left + Shuffle(0), Right = coil.Right + Shuffle(MathF.PI) });
        }

        hold = tool is null ? null : tool.Charge with { Grip = tool.Charge.Grip + tremble + new Vector3(0, -0.03f * strength, -0.02f * strength), Way = tool.Charge.Way + sway };
        Fly(arts.Hover, time);
    }

    // The clip lifts the hand as if to drink. It is led to the mouth instead, where the bread is bitten into twice, and the head meets it halfway.
    private void Eat(PlayerState state, double tick, float time, float pace, float rise, float delta)
    {
        calm = 10;
        Stand(state, tick, pace, rise, delta, target);
        Play(item, time, other);
        target.Overlay(other, BodyPose.Upper, 0.35f * Ease(time / 10) * (1 - Ease((time - 24) / 10)));
        float share = Ease(time / 11) * (1 - Ease((time - 23) / 11));
        float bite = MathF.Pow(MathF.Sin(MathF.PI * Math.Clamp((time - 9) / 14, 0, 1) * 2), 2);
        bender.Twist(target, BodyBone.Head, new Quaternion(Vector3.Right, share * (0.1f + (0.1f * bite))));
        Transform3D mouth = bender.Along(target, BodyBone.Head, new Transform3D(Basis.Identity, new Vector3(0.008f, 0.032f, 0.118f)));
        Vector3 way = mouth.Basis * new Vector3(-0.3f, 0.3f, -0.9f).Normalized();
        bender.Reach(target, 1, mouth.Origin - (way * (0.09f + (0.045f * (1 - bite)))), way, mouth.Basis * Vector3.Right, false, share);
        hold = tool?.Ease;
    }

    // Whoever stands in a punt plants the pole beside it and walks the hands down it, again and again while the boat glides on.
    private void Punt(float pace, float delta)
    {
        clips.Clip("UAL1/Sword_Idle").Sample(clock, target, true);
        float push = Math.Clamp((pace - 0.15f) / 0.6f, 0, 1);
        stroke = push > 0 || stroke is > 0.02f and < 0.98f ? Mathf.PosMod(stroke + (delta / strokeSeconds), 1) : 0;
        float bow = Ease(stroke / 0.5f) * (1 - Ease((stroke - 0.6f) / 0.3f));
        lean = new Quaternion(Vector3.Right, 0.13f * bow) * new Quaternion(Vector3.Back, -0.05f * bow);
        hold = punt.At(stroke * 100);
    }

    // What is carried lies on both forearms, whatever the legs do.
    private void Bear(PlayerState state)
    {
        if (state.Carry == PropKind.None)
        {
            return;
        }

        BodyClip carry = clips.Clip("UAL2/Walk_Carry");
        carry.Sample(Mathf.PosMod(stride, 1) * carry.Length, scratch, true);
        target.Overlay(scratch, BodyPose.Upper, 1);
        bender.Embrace(target, armful.Half(state.Carry), 1);
    }

    private void Ready(BodyPose pose)
    {
        clips.Clip(held == WeaponId.Bare ? "UAL1/Idle" : "UAL1/Sword_Idle").Sample(clock, pose, true);
        Guide(poised, 0, pose);
    }

    // The animations know of no blade in the left hand, which casts and lifts what is used and would swing one past the face. In Ember it is led by hand from its stance to where it is wanted.
    private void Guide(ArmPose arm, float reach, BodyPose pose)
        => bender.Arm(pose, 1, poised.Toward(arm, reach), left);

    // The clips in which the left hand is the one to do something lead the right one past the face, which is no way for a blade. It stays in its stance instead.
    private void Poise()
        => bender.Arm(target, -1, poised, right);

    private void Hold(ArmPose arm, float weight, BodyPose pose)
    {
        bender.Arm(pose, -1, arm, right * weight);
        bender.Arm(pose, 1, arm, left * weight);
    }

    private void Lay(float rise, float weight)
    {
        bender.Lay(target, -1, rise, right * weight);
        bender.Lay(target, 1, rise, left * weight);
    }

    private void Perform(PlayerState state, float time, float pace, float rise, float delta)
    {
        MoveId id = (MoveId)state.Param;
        MoveDefinition? move = content.Moves.Find(id);
        MoveArt art = arts.Find(id, held);

        if (art.Body is { } body)
        {
            Ready(target);
            bender.Stand(target, body.At(time));
            Fly(art.Flight ?? arts.Hover, time);
        }
        else
        {
            Act(state, art, move, time, pace, rise, delta);
        }

        if (art.Right is { } strong)
        {
            bender.Arm(target, -1, strong.At(time), 1);
        }

        if (art.Left is { } free)
        {
            bender.Arm(target, 1, free.At(time), 1);
        }

        hold = art.Wield?.At(time) ?? tool?.Stand;
        HasLanded = state.Grounded && art.Lands is { } fall && time >= fall && time < fall + landingTicks;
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
                bool isOff = art.Steps.Length > 0 && art.Steps[art.StepAt(hit.Start)].IsMirrored;
                IsSlashing |= isSpinning || !isOff;
                IsOffSlashing |= isSpinning || isOff;
            }
        }
    }

    // Plays the animations of a move.
    private void Act(PlayerState state, MoveArt art, MoveDefinition? move, float time, float pace, float rise, float delta)
    {
        int index = art.StepAt(time);
        ClipStep now = art.Steps[index];
        BodyPose pose = now.IsUpper ? other : target;
        float lead = Lead(move, now.Tick);

        // Running mixes its clips in the same spare poses as the step does, so it has to be done with them first.
        if (now.IsUpper)
        {
            Stand(state, state.ActionStart + time, pace, rise, delta, target);
        }

        Strike(now, time, pose);

        if (index > 0 && time - now.Tick < lead)
        {
            Strike(art.Steps[index - 1], time, scratch);
            scratch.Blend(pose, Ease((time - now.Tick) / lead));
            pose.Copy(scratch);
        }

        if (now.IsUpper)
        {
            // A runner leans forward from the hips. The chest makes up for it and bears itself as it does on a hero who stands, or the shot would be aimed at the ground.
            Ready(scratch);
            Quaternion bearing = target.Rotations[(int)BodyBone.Hips].Inverse() * scratch.Rotations[(int)BodyBone.Hips];
            target.Overlay(other, BodyPose.Upper, 1);
            target.Rotations[(int)BodyBone.Spine] = (Quaternion.Identity.Slerp(bearing.Normalized(), 0.85f) * target.Rotations[(int)BodyBone.Spine]).Normalized();
        }
        else
        {
            Fly(art.Flight ?? arts.Hover, time);
        }
    }

    // The hand that does not strike or guard in Ember has to be told to keep its blade out of the way as well.
    private void Strike(ClipStep step, float time, BodyPose pose)
    {
        Play(step, time, pose);
        bender.Arm(pose, step.IsMirrored ? -1 : 1, aside, left);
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
        // A guard that breaks is torn aside and takes its bearer along, who needs longer to find back.
        if (state.Param == 1)
        {
            Play(broken, time, target);
            Hold(floating.Toward(aside, Ease((time - 6) / 24)), 1, target);
            Ready(scratch);
            target.Blend(scratch, Ease((time - 26) / 22));
            return;
        }

        clips.Clip((state.ActionStart & 1) == 0 ? "UAL1/Hit_Chest" : "UAL1/Hit_Head").Sample(time * SimTime.Delta, target);
        Hold(floating.Toward(aside, Ease(time / 12)), 1, target);
        Ready(scratch);
        target.Blend(scratch, Ease((time - 8) / 14));
    }

    // Whoever is felled throws the arms wide and drops with them limp, and one who is in the air tumbles until it meets the ground.
    private void Fall(PlayerState state, float time)
    {
        Play(fallen, time, target);
        float limp = Ease(time / 8);
        bender.Arm(target, -1, floating.Toward(bender.Lying(target, -1, 0), limp), right);
        bender.Arm(target, 1, floating.Toward(bender.Lying(target, 1, 0), limp), left);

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
            Strike(mirror, time, target);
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

        Guide(casting, Ease((time - release + 8) / 8) * (1 - Ease((time - release - 10) / MathF.Max(duration - release - 10, 1))), target);
        Poise();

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
