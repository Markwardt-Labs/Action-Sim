namespace Markwardt.LingeringSky;

/// <summary>
/// Works out how one of the townsfolk holds itself from what the simulation says it is busy with. The animations move the body, and
/// the arms are led to what the hands hold. Whoever walks puts most work aside until they stand again.
/// </summary>
/// <param name="clips">The animations.</param>
/// <param name="person">Who it is.</param>
internal sealed class FolkAnimator(IClipLibrary clips, FolkDefinition person)
{
    private readonly BodyPose target = new();
    private readonly BodyPose from = new();
    private readonly BodyPose scratch = new();
    private readonly PoseBender bender = new(clips.Rig);
    private readonly Armful armful = new();
    private readonly Tinker things = new();
    private readonly ToolArt pole = new ToolArtBook().Tool(WeaponId.Pole) ?? throw new InvalidOperationException("Nobody knows how to hold a pole.");
    private readonly ArmPose waving = new(new Vector3(-0.8f, 0.34f, 0.24f), new Vector3(-0.2f, 0.96f, 0.16f), new Vector3(1, 0.1f, 0), 0.4f);
    private readonly ArmPose pointing = new(new Vector3(-0.3f, 0, 0.95f), new Vector3(-0.12f, 0.12f, 0.98f), new Vector3(0.6f, 0.8f, 0), 0.3f);
    private readonly Grasp shouldered = new(new(-0.24f, -0.07f, 0.25f), new(-0.24f, 0.56f, -0.8f), new(0, 0.85f, 0.5f), -0.3f, 0, 0, 0.6f);
    private readonly bool[] lanternArm = [.. Enum.GetValues<BodyBone>().Select(bone => bone is >= BodyBone.RightShoulder and <= BodyBone.RightHand)];
    private readonly float seat = 0.45f;
    private readonly float seatThickness = 0.092f;
    private readonly float heroSize = 0.89f;
    private readonly float blendTime = 0.35f;
    private readonly float strollPace = 1.6f;
    private readonly float jogPace = 3;
    private readonly float farthestTurn = 1.25f;
    private readonly float farthestNod = 0.55f;
    private readonly float outOfSight = 2.3f;
    private Vector3[] joints = [.. clips.Rig.GlobalRests.Select(rest => rest.Origin)];
    private float clock = (int)person.Who * 1.73f;
    private float stride;
    private float moving;
    private float talk;
    private float since;
    private float attention;
    private Vector2 gaze;
    private float apart;
    private float fromBoth;
    private float fromSlide;
    private float blendLeft;
    private (FolkGesture Gesture, PropKind Holds)? key;

    /// <summary>The pose worked out last.</summary>
    public BodyPose Pose { get; } = new();

    /// <summary>What the hands hold for what the person is busy with.</summary>
    public FolkThing Thing { get; private set; }

    /// <summary>How far a broom or a pole is pushed through the hands.</summary>
    public float Slide { get; private set; }

    /// <summary>How much the left hand holds on to what the right one holds.</summary>
    public float Both { get; private set; }

    /// <summary>Where a fiddle is held, in the space the body stands in.</summary>
    public Transform3D Fiddle { get; private set; } = Transform3D.Identity;

    private Mime Gestures => field ??= new Mime(clips, bender);

    /// <summary>Tells what somebody has in the hands for what they are busy with. Whoever carries something that the story knows has them full.</summary>
    /// <param name="state">What they are busy with.</param>
    /// <returns>The thing.</returns>
    public FolkThing ThingOf(FolkState state)
        => state.Holds != PropKind.None ? FolkThing.None : state.Gesture switch
        {
            FolkGesture.Sweep => FolkThing.Broom,
            FolkGesture.Oil => FolkThing.OilCan,
            FolkGesture.Tar => FolkThing.TarBrush,
            FolkGesture.Carry => person.Load is FolkThing.Tray ? FolkThing.Tray : FolkThing.Basket,
            FolkGesture.Mend => FolkThing.Spanner,
            FolkGesture.Garden => FolkThing.Trowel,
            FolkGesture.Lantern => FolkThing.Lantern,
            FolkGesture.Fiddle => FolkThing.Fiddle,
            FolkGesture.Pole => FolkThing.Pole,
            FolkGesture.Hold => FolkThing.Letter,
            FolkGesture.Whistle => FolkThing.Whistle,
            _ => FolkThing.None
        };

    /// <summary>Takes over where the joints of the body are that is to be posed.</summary>
    /// <param name="puppet">The body.</param>
    public void Measure(Puppet puppet)
    {
        bender.Measure(puppet);
        joints = [.. Enumerable.Range(0, BodyRig.Count).Select(bone => puppet.Joint((BodyBone)bone))];
    }

    /// <summary>Works out the pose of this moment.</summary>
    /// <param name="state">What the person is busy with.</param>
    /// <param name="pace">How fast they move over the ground, in meters per second.</param>
    /// <param name="look">What they look at, in the space the body stands in, or null for nothing.</param>
    /// <param name="isTalking">Whether they are saying something at this moment.</param>
    /// <param name="delta">The seconds since the last call.</param>
    public void Update(FolkState state, float pace, Vector3? look, bool isTalking, float delta)
    {
        clock += delta;
        float size = MathF.Max(person.Scale, 0.1f) * heroSize;
        float quick = pace / size;
        bool isBound = state.Gesture is FolkGesture.Lie or FolkGesture.Climb;
        moving = isBound ? 0 : Mathf.MoveToward(moving, Math.Clamp((quick - 0.12f) / 0.4f, 0, 1), key is null ? 1 : delta * 5);
        talk = Mathf.MoveToward(talk, isTalking ? 1 : 0, delta * 4);
        since += delta;

        if (key != (state.Gesture, state.Holds))
        {
            from.Copy(Pose);
            fromBoth = Both;
            fromSlide = Slide;
            blendLeft = key is null ? 0 : blendTime;
            since = 0;
            key = (state.Gesture, state.Holds);
        }

        Thing = ThingOf(state);
        float still = Ease(1 - moving);
        Busy(state);
        Go(quick, delta);
        Bow(state, still);
        Turn(state, look, still, delta);
        Grasp? hold = Lead(state, still);
        float length = Thing == FolkThing.Broom ? things.BroomLength : pole.Length;

        if (hold is { } grasp)
        {
            bender.Wield(target, grasp, length, 0.03f, 1);
        }

        blendLeft = MathF.Max(0, blendLeft - delta);
        float share = Ease(1 - (blendLeft / blendTime));
        Pose.Copy(from);
        Pose.Blend(target, share);
        apart = hold?.Apart ?? apart;
        Both = hold is null ? 0 : Mathf.Lerp(fromBoth, hold.Value.Both, share);
        Slide = hold is null ? 0 : Mathf.Lerp(fromSlide, hold.Value.Slide, share);
        bender.Join(Pose, apart, Both);
        Fiddle = bender.Along(Pose, BodyBone.UpperChest, Chin());
    }

    // What the animations do for a gesture, from the feet up.
    private void Busy(FolkState state)
    {
        switch (state.Gesture)
        {
            case FolkGesture.Talk:
                Loop("UAL1/Idle", target);
                Loop("UAL1/Idle_Talking", scratch);
                target.Blend(scratch, 0.35f + (0.65f * Ease(talk)));
                break;

            case FolkGesture.Fold:
                Loop("UAL2/Idle_FoldArms", target);
                break;

            case FolkGesture.Sit:
                Sit("UAL1/Sitting_Idle", 0);
                break;

            case FolkGesture.SitTalk:
                Sit("UAL1/Sitting_Talking", 0.45f + (0.55f * Ease(talk)));
                break;

            case FolkGesture.Mend:
                Loop("UAL1/Fixing_Kneeling", target);
                break;

            case FolkGesture.Garden:
                // The clip gets up in between. Only the part in which it kneels and digs is played, back and forth.
                clips.Clip("UAL2/Farm_PlantSeed").Sample(1.32f + (0.5f * MathF.Sin(clock * 1.5f)), target);
                break;

            case FolkGesture.Lantern:
                Loop("UAL2/Idle_Lantern", target);
                break;

            case FolkGesture.Lean:
                Loop("UAL2/Idle_Rail", target);
                break;

            case FolkGesture.Lie:
                clips.Clip("UAL2/LayToIdle").Sample(0.02f + (0.02f * MathF.Sin(clock * 1.6f)), target);
                break;

            case FolkGesture.Climb:
                Climb();
                break;

            default:
                Loop("UAL1/Idle", target);

                if (talk > 0)
                {
                    Loop("UAL1/Idle_Talking", scratch);
                    target.Blend(scratch, 0.6f * Ease(talk));
                }

                break;
        }
    }

    private void Go(float quick, float delta)
    {
        float run = Math.Clamp((quick - strollPace) / (jogPace - strollPace), 0, 1);
        stride = Mathf.PosMod(stride + (quick * delta / Mathf.Lerp(1.75f, 3.35f, run)), 1);

        if (moving <= 0)
        {
            return;
        }

        BodyClip walk = clips.Clip(person.Walk);
        walk.Sample(stride * walk.Length, scratch, true);

        if (run > 0)
        {
            BodyPose jogging = new();
            BodyClip jog = clips.Clip("UAL1/Jog_Fwd");
            jog.Sample(stride * jog.Length, jogging, true);
            scratch.Blend(jogging, run);
        }

        target.Blend(scratch, Ease(moving));
    }

    // Everybody stoops as much as their years make them, and bends to what they work at.
    private void Bow(FolkState state, float still)
    {
        float swing = MathF.Sin(clock * Rate(state.Gesture));
        (float lean, float turn) = state.Gesture switch
        {
            FolkGesture.Sweep => (0.2f, 0.16f * swing),
            FolkGesture.Oil => (0.06f, 0),
            FolkGesture.Tar => (0.24f + (0.05f * swing), 0.06f * swing),
            FolkGesture.Work => (0.17f + (0.05f * swing), 0.04f * swing),
            FolkGesture.Fiddle => (-0.03f, 0.06f * MathF.Sin(clock * 1.1f)),
            FolkGesture.LookUp => (-0.1f, 0),
            _ => (0, 0)
        };
        float stoop = person.Stoop * (state.Gesture is FolkGesture.Lie or FolkGesture.Climb or FolkGesture.Mend or FolkGesture.Garden ? 0 : 1);
        float bow = stoop + (lean * still);

        foreach ((BodyBone bone, float part) in new[] { (BodyBone.Spine, 0.4f), (BodyBone.Chest, 0.35f), (BodyBone.UpperChest, 0.25f) })
        {
            bender.Twist(target, bone, new Quaternion(Vector3.Up, turn * part * still) * new Quaternion(Vector3.Right, bow * part));
        }

        // The head stays up when the back bends, or an old one would only see the ground.
        bender.Twist(target, BodyBone.Neck, new Quaternion(Vector3.Right, stoop * -0.35f));
        bender.Twist(target, BodyBone.Head, new Quaternion(Vector3.Right, stoop * -0.45f));
    }

    // The chest turns a little toward what is looked at, the head does the rest, and one who has to look over the shoulder does not bother.
    private void Turn(FolkState state, Vector3? look, float still, float delta)
    {
        (float yaw, float nod, float tilt) = state.Gesture switch
        {
            FolkGesture.LookUp => (0.12f * MathF.Sin(clock * 0.5f), -0.62f, 0),
            FolkGesture.Hold => (0, 0.36f, 0),
            FolkGesture.Work => (0, 0.3f, 0),
            FolkGesture.Sweep => (0, 0.2f, 0),
            FolkGesture.Fiddle => (0.42f, 0.16f, -0.16f),
            _ => (0f, 0f, 0f)
        };
        Twist(new Quaternion(Vector3.Up, yaw * still) * new Quaternion(Vector3.Right, nod * still) * new Quaternion(Vector3.Back, tilt * still), 0);
        Transform3D eyes = bender.Along(target, BodyBone.Head, new Transform3D(Basis.Identity, new Vector3(0, 0.09f, 0.09f)));
        Vector3 way = (look ?? eyes.Origin) - eyes.Origin;
        float around = MathF.Atan2(way.X, way.Z);
        bool isSeen = look is not null && Heading.Flat(way).Length() > 0.05f && MathF.Abs(around) < outOfSight && state.Gesture is not (FolkGesture.Lie or FolkGesture.Climb or FolkGesture.Fiddle or FolkGesture.LookUp);

        if (isSeen)
        {
            Vector2 wanted = new(Math.Clamp(around, -farthestTurn, farthestTurn), Math.Clamp(-MathF.Atan2(way.Y, Heading.Flat(way).Length()), -farthestNod, farthestNod));
            gaze = attention <= 0.01f ? wanted : gaze.Lerp(wanted, Math.Clamp(delta * 7, 0, 1));
        }

        attention = Mathf.MoveToward(attention, isSeen ? 1 : 0, delta * 2.6f);

        if (attention > 0)
        {
            Vector3 facing = eyes.Basis.Z;
            float heed = Ease(attention);
            float turn = (gaze.X - MathF.Atan2(facing.X, facing.Z)) * heed;
            float dip = (gaze.Y + MathF.Asin(Math.Clamp(facing.Y, -1, 1))) * heed;
            Vector3 across = new Vector3(facing.Z, 0, -facing.X).Normalized();
            Twist(new Quaternion(Vector3.Up, turn) * new Quaternion(across, dip), state.Gesture is FolkGesture.Mend or FolkGesture.Garden or FolkGesture.Lean ? 0 : 0.28f);
        }

        // Whoever speaks moves the head with the words.
        float word = Ease(talk);
        float beat = (0.06f * MathF.Sin(clock * 7.3f) * (0.6f + (0.4f * MathF.Sin(clock * 2.1f)))) + (0.03f * MathF.Sin(clock * 11.9f));
        bender.Twist(target, BodyBone.Head, new Quaternion(Vector3.Up, word * 0.05f * MathF.Sin(clock * 1.7f)) * new Quaternion(Vector3.Right, word * beat) * new Quaternion(Vector3.Back, word * 0.045f * MathF.Sin(clock * 2.9f)));

        // Spreads a turn over the chest, the neck and the head.
        void Twist(Quaternion by, float chest)
        {
            Quaternion trunk = Quaternion.Identity.Slerp(by, chest);
            Quaternion rest = by * trunk.Inverse();
            bender.Twist(target, BodyBone.UpperChest, trunk);
            bender.Twist(target, BodyBone.Neck, Quaternion.Identity.Slerp(rest, 0.4f));
            bender.Twist(target, BodyBone.Head, rest * Quaternion.Identity.Slerp(rest, 0.4f).Inverse());
        }
    }

    // Leads the arms to what the hands do. What both hands are on for good leads them itself and is returned.
    private Grasp? Lead(FolkState state, float still)
    {
        bool isBurdened = state.Holds != PropKind.None && state.Gesture is not (FolkGesture.Hold or FolkGesture.Lie or FolkGesture.Climb);
        float beat = clock * Rate(state.Gesture);

        if (state.Gesture == FolkGesture.Hold)
        {
            float half = state.Holds != PropKind.None ? armful.Half(state.Holds) * 0.8f : 0.068f;

            foreach (int side in new[] { 1, -1 })
            {
                Reach(side, new Vector3(side * half, -0.12f + (0.008f * MathF.Sin(clock * 1.3f)), 0.27f), new Vector3(side * 0.72f, 0.62f, 0.3f), new Vector3(side * -0.4f, 0.3f, 0.86f), false, 1);
            }

            return null;
        }

        if (isBurdened || state.Gesture == FolkGesture.Carry)
        {
            BodyClip carry = clips.Clip("UAL2/Walk_Carry");
            carry.Sample(moving > 0 ? stride * carry.Length : 0.3f + (0.06f * MathF.Sin(clock * 1.5f)), scratch, true);
            scratch.Rotations[(int)BodyBone.Neck] = target.Rotations[(int)BodyBone.Neck];
            scratch.Rotations[(int)BodyBone.Head] = target.Rotations[(int)BodyBone.Head];
            target.Overlay(scratch, BodyPose.Upper, 1);
            bender.Embrace(target, state.Holds != PropKind.None ? armful.Half(state.Holds) : Thing == FolkThing.Tray ? 0.215f : 0.2f, 1);
            return null;
        }

        switch (state.Gesture)
        {
            case FolkGesture.Sweep:
                return shouldered.Toward(Sweeping(beat), still);

            case FolkGesture.Pole:
                return pole.Ease;

            case FolkGesture.Oil:
                // The can is tipped until it pours, held so for a moment and set upright again.
                float pour = Ease(MathF.Sin(beat) * 1.6f);
                Reach(-1, new Vector3(-0.2f, -0.06f + (0.03f * pour), 0.38f), new Vector3(0.05f, 1, 0.12f + (0.6f * pour)), new Vector3(0, -0.12f - (0.6f * pour), 1), true, still);
                bender.Arm(target, 1, new ArmPose(new Vector3(-0.3f, -0.92f, 0.2f), new Vector3(0.42f, 0.1f, 0.9f), new Vector3(0.3f, 0.9f, 0)), still * 0.9f);
                return null;

            case FolkGesture.Tar:
                float stroke = MathF.Sin(beat);
                Reach(-1, new Vector3(-0.17f + (0.05f * MathF.Sin(beat * 0.31f)), -0.24f + (0.2f * stroke), 0.4f), new Vector3(0.1f, -0.35f - (0.45f * MathF.Cos(beat)), 0.9f), new Vector3(0, -0.9f, -0.35f), true, still);
                bender.Arm(target, 1, new ArmPose(new Vector3(-0.36f, -0.88f, 0.3f), new Vector3(-0.02f, -0.36f, 0.93f), new Vector3(0.7f, 0.7f, 0)), still);
                return null;

            case FolkGesture.Work:
                foreach (int side in new[] { 1, -1 })
                {
                    float push = MathF.Sin(beat + (side * 0.5f));
                    Reach(side, new Vector3(side * 0.1f, -0.33f - (0.02f * push), 0.35f + (0.07f * push)), new Vector3(side * -0.9f, 0.2f, 0.35f), new Vector3(side * 0.2f, -0.3f, 1), false, still);
                }

                return null;

            case FolkGesture.Lantern:
                // On the way as well: the light is needed there most.
                Loop("UAL2/Idle_Lantern", scratch);
                target.Overlay(scratch, lanternArm, Ease(moving));
                return null;

            case FolkGesture.Wave:
                bender.Arm(target, -1, waving with { Lower = waving.Lower + new Vector3(0.42f * MathF.Sin(clock * 8.5f), 0, 0) }, still);
                return null;

            case FolkGesture.Point:
                bender.Arm(target, -1, pointing, still);
                return null;

            case FolkGesture.Fiddle:
                Play();
                return null;

            case FolkGesture.Whistle:
                Transform3D mouth = bender.Along(target, BodyBone.Head, new Transform3D(Basis.Identity, new Vector3(0, 0.022f, 0.112f)));
                Vector3 blow = mouth.Basis * new Vector3(0.3f, 0.02f, -0.95f).Normalized();
                bender.Reach(target, -1, mouth.Origin - (blow * 0.076f), blow, mouth.Basis * new Vector3(0.6f, 0.6f, 0), false, still);
                return null;

            default:
                Gestures.Act(target, state.Gesture, since, clock, still);
                return null;
        }

        void Reach(int side, Vector3 place, Vector3 way, Vector3 face, bool isFirm, float weight)
        {
            Transform3D chest = bender.Along(target, BodyBone.UpperChest, Transform3D.Identity);
            Quaternion upright = Quaternion.Identity.Slerp(chest.Basis.GetRotationQuaternion(), 0.5f);
            bender.Reach(target, side, chest.Origin + (upright * place), upright * way, upright * face, isFirm, weight);
        }
    }

    // Long strokes from right to left with the bristles on the ground, and back again above it.
    private Grasp Sweeping(float beat)
    {
        float around = Mathf.PosMod(beat / MathF.Tau, 1);
        float across = around < 0.6f ? Ease(around / 0.6f) : 1 - Ease((around - 0.6f) / 0.4f);
        float raised = around < 0.6f ? 0 : MathF.Sin((around - 0.6f) / 0.4f * MathF.PI);
        return new(new(-0.13f + (0.16f * across), -0.36f + (0.05f * raised), 0.36f), new(-0.62f + (0.72f * across), -1 + (0.1f * raised), 0.24f), new(0.95f, 0, 0.3f), -0.36f, 1, 0, 0.35f);
    }

    // The fiddle lies on the left collarbone under the chin, and the bow goes across its strings.
    private void Play()
    {
        Transform3D fiddle = bender.Along(target, BodyBone.UpperChest, Chin());
        Vector3 neck = fiddle * new Vector3(0, things.FiddleNeck, -0.012f);
        bender.Reach(target, 1, neck, fiddle.Basis.Y, fiddle.Basis.Z - (fiddle.Basis.X * 0.4f), false, 1);
        float beat = clock * 5.2f;
        float drawn = 0.27f + (0.12f * MathF.Sin(beat + (0.8f * MathF.Sin(beat * 0.27f)))) + (0.03f * MathF.Sin(beat * 0.5f));
        float tip = 0.12f * MathF.Sin(clock * 1.9f);
        Vector3 away = (fiddle.Basis.X + (fiddle.Basis.Z * tip)).Normalized();
        Vector3 above = away.Cross(fiddle.Basis.Y).Normalized();
        bender.Reach(target, -1, fiddle * new Vector3(0, things.FiddleBridge - 0.005f, 0.0525f) + (away * drawn) + (above * 0.02f), -away, -above, true, 1);
    }

    // Where a fiddle is, seen from the joint of the chest: its neck ahead and to the left, its strings up.
    private Transform3D Chin()
    {
        Vector3 along = new Vector3(0.6f, -0.02f, 0.8f).Normalized();
        Vector3 up = new Vector3(-0.3f, 0.94f, 0.1f);
        Vector3 across = along.Cross(up).Normalized();
        return new Transform3D(new Basis(across, along, across.Cross(along)), new Vector3(0.062f, 0.166f, 0.06f));
    }

    // The clips sit on a chair of their own height. The hips are put on the bench instead, with its edge behind the knees and the feet flat on the ground.
    private void Sit(string clip, float share)
    {
        Loop("UAL1/Sitting_Idle", target);

        if (share > 0)
        {
            Loop(clip, scratch);
            target.Blend(scratch, share);
        }

        float size = person.Scale * heroSize;
        float thigh = joints[(int)BodyBone.LeftUpperLeg].Y - joints[(int)BodyBone.LeftLowerLeg].Y;
        float knee = joints[(int)BodyBone.LeftLowerLeg].Y;
        float raised = joints[0].Y - clips.Rig.GlobalRests[0].Origin.Y;
        float socket = (seat / size) + seatThickness;
        float fall = Math.Clamp((socket - knee) / thigh, -0.5f, 0.8f);
        float lift = 90 - Mathf.RadToDeg(MathF.Asin(fall));
        target.Hips = new Vector3(target.Hips.X, socket - (joints[(int)BodyBone.LeftUpperLeg].Y - joints[0].Y) - raised, 0.055f - (thigh * MathF.Cos(MathF.Asin(fall))) + (joints[0].Z - joints[(int)BodyBone.LeftUpperLeg].Z));

        foreach (int side in new[] { 1, -1 })
        {
            float bend = lift - 5 - (side * 4);
            bender.Leg(target, side, new LegPose(lift, bend, lift - bend, 5 + (side * 1.5f)), 1);
        }
    }

    // One hand goes up the rope while the other one holds on, and the knees follow.
    private void Climb()
    {
        Loop("UAL1/Idle", target);
        target.Hips = new Vector3(0, joints[0].Y, -0.12f);
        float beat = clock * 4.4f;

        foreach (int side in new[] { 1, -1 })
        {
            float up = 0.5f + (0.5f * MathF.Sin(beat + (side * MathF.PI * 0.5f)));
            bender.Leg(target, side, new LegPose(42 + (44 * up), 78 + (34 * up), 26, -3), 1);
            Vector3 place = bender.At(target, BodyBone.UpperChest).Origin + new Vector3(side * 0.012f, 0.1f + (0.36f * up), 0.29f - (0.02f * up));
            bender.Reach(target, side, place, Vector3.Up, new Vector3(side * -0.5f, 0, 1), false, 1);
        }

        bender.Twist(target, BodyBone.Head, new Quaternion(Vector3.Right, -0.42f));
    }

    private float Rate(FolkGesture gesture)
        => gesture switch
        {
            FolkGesture.Sweep => 3.4f,
            FolkGesture.Oil => 1.3f,
            FolkGesture.Tar => 3.1f,
            FolkGesture.Work => 4,
            _ => 1
        };

    private void Loop(string clip, BodyPose pose)
        => clips.Clip(clip).Sample(clock, pose, true);

    private float Ease(float share)
    {
        float clamped = Math.Clamp(share, 0, 1);
        return clamped * clamped * (3 - (2 * clamped));
    }
}
