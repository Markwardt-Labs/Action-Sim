namespace Markwardt.LingeringSky;

/// <summary>
/// Bends a pose by hand, for what the animations do not hold: legs by the angles of their joints, arms by where they point, and a
/// whole body by where it stands.
/// </summary>
/// <param name="rig">The skeleton the poses are for.</param>
internal sealed class PoseBender(BodyRig rig)
{
    private readonly float follow = 0.5f;
    private readonly float upperTwist = 0.25f;
    private readonly float lowerTwist = 0.65f;
    private readonly float handHeight = 0.07f;
    private readonly float hangingToes = 2.4f;
    private readonly float highestHeel = 1.15f;
    private readonly float heelStep = 0.08f;
    private readonly Vector3 fist = new(0.074f, -0.03f, 0.002f);
    private readonly BodyBone[] soles = [BodyBone.LeftFoot, BodyBone.LeftToes, BodyBone.RightFoot, BodyBone.RightToes];
    private readonly Vector3 elbow = new(0.55f, -0.8f, -0.3f);
    private readonly Vector3[] joints = [.. rig.GlobalRests.Select(rest => rest.Origin)];
    private readonly ArmPose spread = new(new Vector3(-0.95f, 0, -0.3f), new Vector3(-0.95f, 0, -0.3f), new Vector3(-0.3f, 0, -0.95f), 0);
    private readonly ArmPose propped = new(new Vector3(-0.9f, 0, 0.1f), new Vector3(-0.9f, 0, 0.1f), new Vector3(-0.6f, 0.05f, 0.8f), 0);

    private float LeftReach => 0.97f * (Length(BodyBone.LeftLowerArm) + Length(BodyBone.LeftHand) + (fist.X * 0.6f));

    /// <summary>Takes over where the joints of a body are, whose arms may be shorter than those the animations were made for, so that its hands end up where they are sent.</summary>
    /// <param name="puppet">The body.</param>
    public void Measure(Puppet puppet)
    {
        for (int bone = 0; bone < joints.Length; bone++)
        {
            joints[bone] = puppet.Joint((BodyBone)bone);
        }
    }

    /// <summary>Gets where a bone is in the space the body stands in.</summary>
    /// <param name="pose">The pose of the body.</param>
    /// <param name="bone">The bone.</param>
    /// <returns>Its joint and how it is turned.</returns>
    public Transform3D At(BodyPose pose, BodyBone bone)
    {
        Transform3D place = Local(pose, (int)bone);

        for (int parent = rig.Parents[(int)bone]; parent >= 0; parent = rig.Parents[parent])
        {
            place = Local(pose, parent) * place;
        }

        return place;
    }

    /// <summary>Gets how far the lower of both feet is off the ground, or in it when less than zero.</summary>
    /// <param name="pose">The pose of the body.</param>
    /// <returns>The distance in meters.</returns>
    public float Clearance(BodyPose pose)
        => soles.Min(bone => At(pose, bone).Origin.Y - joints[(int)bone].Y) + joints[0].Y - rig.GlobalRests[0].Origin.Y;

    /// <summary>Gets where what a closed hand holds is: its middle at the origin, its point along Y and the knuckles against Z.</summary>
    /// <param name="pose">The pose of the body.</param>
    /// <param name="side">One for the left hand, minus one for the right.</param>
    /// <returns>The place in the space the body stands in.</returns>
    public Transform3D Held(BodyPose pose, int side)
    {
        BodyBone hand = side > 0 ? BodyBone.LeftHand : BodyBone.RightHand;
        Transform3D rest = new(rig.GlobalRests[(int)hand].Basis, joints[(int)hand]);
        return At(pose, hand) * rest.AffineInverse() * new Transform3D(new Basis(Vector3.Up, Vector3.Back, Vector3.Right), rest.Origin + (fist with { X = side * fist.X }));
    }

    /// <summary>Gets where something is that goes along with a bone.</summary>
    /// <param name="pose">The pose of the body.</param>
    /// <param name="bone">The bone.</param>
    /// <param name="place">Where it is while the body stands at rest, seen from the joint of the bone.</param>
    /// <returns>The place in the space the body stands in.</returns>
    public Transform3D Along(BodyPose pose, BodyBone bone, Transform3D place)
    {
        Transform3D now = At(pose, bone);
        return new Transform3D(new Basis((now.Basis.GetRotationQuaternion() * Rest(bone).Inverse()).Normalized()), now.Origin) * place;
    }

    /// <summary>Turns a bone, and all that hangs on it, in the space the body stands in.</summary>
    /// <param name="pose">The pose to change.</param>
    /// <param name="bone">The bone.</param>
    /// <param name="by">The turn.</param>
    public void Twist(BodyPose pose, BodyBone bone, Quaternion by)
    {
        Quaternion parent = rig.Parents[(int)bone] < 0 ? Quaternion.Identity : Facing(pose, (BodyBone)rig.Parents[(int)bone]);
        pose.Rotations[(int)bone] = (parent.Inverse() * by * parent * pose.Rotations[(int)bone]).Normalized();
    }

    /// <summary>Moves both arms, which reach out ahead, closer together or further apart, so that the hands are at the sides of what they carry.</summary>
    /// <param name="pose">The pose to change.</param>
    /// <param name="half">How far each hand is to be from the middle.</param>
    /// <param name="weight">How far to go.</param>
    public void Embrace(BodyPose pose, float half, float weight)
    {
        if (weight <= 0)
        {
            return;
        }

        Transform3D chest = At(pose, BodyBone.UpperChest);
        Vector3 across = (chest.Basis.GetRotationQuaternion() * Rest(BodyBone.UpperChest).Inverse() * Vector3.Right) with { Y = 0 };
        across = across.Normalized();
        Vector3 ahead = across.Cross(Vector3.Up);

        foreach ((int side, BodyBone upperArm, BodyBone hand) in new[] { (1, BodyBone.LeftUpperArm, BodyBone.LeftHand), (-1, BodyBone.RightUpperArm, BodyBone.RightHand) })
        {
            Vector3 shoulder = At(pose, upperArm).Origin;
            Vector3 reach = At(pose, hand).Origin - shoulder;
            float outward = side * reach.Dot(across);
            float far = MathF.Max(new Vector2(outward, reach.Dot(ahead)).Length(), 0.05f);
            float wanted = Math.Clamp(half - (side * (shoulder - chest.Origin).Dot(across)), -far * 0.9f, far * 0.9f);
            float turn = MathF.Asin(wanted / far) - MathF.Atan2(outward, reach.Dot(ahead));
            Twist(pose, upperArm, new Quaternion(Vector3.Up, side * turn * Math.Min(weight, 1)));
        }
    }

    /// <summary>Has the right arm hold a long thing, and the left one as well if it is to.</summary>
    /// <param name="pose">The pose to change.</param>
    /// <param name="hold">How it is held.</param>
    /// <param name="length">How far its point is from the right hand.</param>
    /// <param name="floor">How low its point may be, for one that would reach into the ground otherwise.</param>
    /// <param name="weight">How far to go.</param>
    public void Wield(BodyPose pose, Grasp hold, float length, float floor, float weight)
    {
        Transform3D chest = At(pose, BodyBone.UpperChest);
        Quaternion turned = (chest.Basis.GetRotationQuaternion() * Rest(BodyBone.UpperChest).Inverse()).Normalized();
        Quaternion frame = Following(turned, hold.Follow * hold.Follow, hold.Around);
        Vector3 grip = chest.Origin + (Following(turned, hold.Follow, hold.Around) * hold.Grip);
        Vector3 way = (frame * hold.Way).Normalized();
        float lowest = Math.Clamp((floor - grip.Y) / (length + hold.Slide), -1, 1);

        if (way.Y < lowest)
        {
            Vector3 level = (way with { Y = 0 }).Normalized();
            way = (level * MathF.Sqrt(1 - (lowest * lowest))) + (Vector3.Up * lowest);
        }

        // What the left hand is to hold as well is brought as near as that arm asks for.
        Vector3 shoulder = At(pose, BodyBone.LeftUpperArm).Origin;
        Vector3 nearest = grip + (way * way.Dot(shoulder - grip));
        grip += (shoulder - nearest).Normalized() * MathF.Max(nearest.DistanceTo(shoulder) - (0.94f * LeftReach), 0) * hold.Both;
        Reach(pose, -1, grip, way, frame * hold.Face, true, weight);
        Join(pose, hold.Apart, hold.Both * weight);
    }

    /// <summary>Has the left hand take hold of what the right one holds. It slides along it as far as the arm is too short.</summary>
    /// <param name="pose">The pose to change.</param>
    /// <param name="apart">How far toward its point the left hand holds it, or toward its butt when negative.</param>
    /// <param name="weight">How far to go.</param>
    public void Join(BodyPose pose, float apart, float weight)
    {
        if (weight <= 0)
        {
            return;
        }

        Transform3D held = Held(pose, -1);
        Vector3 way = held.Basis.Y.Normalized();
        Vector3 shoulder = At(pose, BodyBone.LeftUpperArm).Origin;
        float nearest = way.Dot(shoulder - held.Origin);
        float off = shoulder.DistanceTo(held.Origin + (way * nearest));
        float reach = LeftReach;
        float room = MathF.Sqrt(MathF.Max((reach * reach) - (off * off), 0));
        float place = Math.Clamp(apart, nearest - room, nearest + room);
        Reach(pose, 1, held.Origin + (way * place), way, -held.Basis.Z, false, weight);
    }

    /// <summary>Has a closed hand hold a shaft in a place, with the elbow down and out.</summary>
    /// <param name="pose">The pose to change.</param>
    /// <param name="side">One for the left arm, minus one for the right.</param>
    /// <param name="place">Where the middle of the closed hand is to be, in the space the body stands in.</param>
    /// <param name="way">Where the shaft points on the side of the thumb.</param>
    /// <param name="face">Where the knuckles point.</param>
    /// <param name="isFirm">Whether the knuckles point there no matter how far the wrist has to bend, since the hand leads what it holds. Otherwise the hand turns about the shaft with its forearm.</param>
    /// <param name="weight">How far to go.</param>
    public void Reach(BodyPose pose, int side, Vector3 place, Vector3 way, Vector3 face, bool isFirm, float weight)
    {
        if (weight <= 0)
        {
            return;
        }

        (BodyBone upperArm, BodyBone lowerArm, BodyBone hand) = side > 0 ? (BodyBone.LeftUpperArm, BodyBone.LeftLowerArm, BodyBone.LeftHand) : (BodyBone.RightUpperArm, BodyBone.RightLowerArm, BodyBone.RightHand);
        Quaternion chest = (Facing(pose, BodyBone.UpperChest) * Rest(BodyBone.UpperChest).Inverse()).Normalized();
        Vector3 shoulder = At(pose, upperArm).Origin;
        Vector3 bend = chest * (elbow with { X = side * elbow.X });
        Vector3 shaft = way.Normalized();
        Vector3 wanted = (face - (shaft * face.Dot(shaft))).Normalized();
        float upper = Length(lowerArm);
        float lower = Length(hand);
        Vector3 palm = wanted;
        Vector3 bow = Vector3.Down;
        Vector3 forearm = Vector3.Back;

        int rounds = isFirm ? 1 : 4;

        for (int round = 0; round < rounds; round++)
        {
            Vector3 wrist = place - (Closed(side, shaft, palm) * (fist with { X = side * fist.X }));
            float far = Math.Clamp(shoulder.DistanceTo(wrist), MathF.Abs(upper - lower) + 0.02f, (upper + lower) * 0.998f);
            Vector3 straight = (wrist - shoulder).Normalized();
            Vector3 aside = (bend - (straight * bend.Dot(straight))).Normalized();
            float along = ((upper * upper) + (far * far) - (lower * lower)) / (2 * far);
            Vector3 corner = (straight * along) + (aside * MathF.Sqrt(MathF.Max((upper * upper) - (along * along), 0)));
            bow = corner.Normalized();
            forearm = ((straight * far) - corner).Normalized();
            palm = round == rounds - 1 ? palm : (forearm - (shaft * forearm.Dot(shaft)) + (wanted * 0.35f)).Normalized();
        }

        Point(pose, side, chest, bow, forearm, Closed(side, shaft, palm), weight);
    }

    /// <summary>Has the trunk, the head and both legs stand in a way that is written by hand. The arms hang on it as they were.</summary>
    /// <param name="pose">The pose to change.</param>
    /// <param name="stance">How the body stands.</param>
    public void Stand(BodyPose pose, Stance stance)
    {
        Quaternion hips = Turned(stance.Hips);
        Quaternion chest = Turned(stance.Chest);
        Quaternion head = Turned(new Vector3(stance.Chest.X * 0.12f, (stance.Chest.Y * 0.25f) + stance.Nod, stance.Chest.Z * 0.3f));
        pose.Hips = rig.Joint(BodyBone.Hips) + stance.Place;
        Face(pose, BodyBone.Hips, hips);
        Face(pose, BodyBone.Spine, hips.Slerp(chest, 0.36f));
        Face(pose, BodyBone.Chest, hips.Slerp(chest, 0.7f));
        Face(pose, BodyBone.UpperChest, chest);
        Face(pose, BodyBone.Neck, chest.Slerp(head, 0.5f));
        Face(pose, BodyBone.Head, head);
        Face(pose, BodyBone.LeftShoulder, chest);
        Face(pose, BodyBone.RightShoulder, chest);
        Plant(pose, 1, stance.Left, stance.LeftOut);
        Plant(pose, -1, stance.Right, stance.RightOut);
    }

    /// <summary>Moves a leg toward a pose of its own.</summary>
    /// <param name="pose">The pose to change.</param>
    /// <param name="side">One for the left leg, minus one for the right.</param>
    /// <param name="leg">How the leg is to be held. It turns with the hips only by half, so that it lags behind a body that twists.</param>
    /// <param name="weight">How far to go.</param>
    public void Leg(BodyPose pose, int side, LegPose leg, float weight)
    {
        if (weight <= 0)
        {
            return;
        }

        (BodyBone thigh, BodyBone shin, BodyBone foot, BodyBone toes) = side > 0
            ? (BodyBone.LeftUpperLeg, BodyBone.LeftLowerLeg, BodyBone.LeftFoot, BodyBone.LeftToes)
            : (BodyBone.RightUpperLeg, BodyBone.RightLowerLeg, BodyBone.RightFoot, BodyBone.RightToes);
        Quaternion hips = pose.Rotations[(int)BodyBone.Hips];
        Quaternion raised = Quaternion.Identity.Slerp(hips * Rest(BodyBone.Hips).Inverse(), follow) * new Quaternion(Vector3.Right, -Mathf.DegToRad(leg.Lift)) * new Quaternion(Vector3.Back, side * Mathf.DegToRad(leg.Spread));
        Quaternion bent = raised * new Quaternion(Vector3.Right, Mathf.DegToRad(MathF.Max(leg.Knee, 0)));
        Quaternion stretched = bent * new Quaternion(Vector3.Right, Mathf.DegToRad(leg.Toes));
        Quaternion upper = raised * Rest(thigh);
        Quaternion lower = bent * Rest(shin);
        Quaternion end = stretched * Rest(foot);
        Turn(pose, thigh, hips.Inverse() * upper, weight);
        Turn(pose, shin, upper.Inverse() * lower, weight);
        Turn(pose, foot, lower.Inverse() * end, weight);
        Turn(pose, toes, rig.Rests[(int)toes].Basis.GetRotationQuaternion(), weight);
    }

    /// <summary>Moves an arm toward pointing somewhere. The turn of the wrist this takes is spread over the whole arm, as it is in a real one.</summary>
    /// <param name="pose">The pose to change.</param>
    /// <param name="side">One for the left arm, minus one for the right.</param>
    /// <param name="arm">Where the arm is to point.</param>
    /// <param name="weight">How far to go.</param>
    public void Arm(BodyPose pose, int side, ArmPose arm, float weight)
    {
        if (weight <= 0)
        {
            return;
        }

        Quaternion chest = Facing(pose, BodyBone.UpperChest) * Rest(BodyBone.UpperChest).Inverse();
        Quaternion frame = Quaternion.Identity.Slerp(chest, arm.Follow);
        Vector3 Aim(Vector3 way) => (frame * new Vector3(-side * way.X, way.Y, way.Z)).Normalized();
        Vector3 forearm = Aim(arm.Lower);
        Vector3 blade = Aim(arm.Blade);
        Vector3 palm = (forearm - (blade * forearm.Dot(blade))).Normalized();
        Point(pose, side, chest, Aim(arm.Upper), forearm, Closed(side, blade, palm), weight);
    }

    /// <summary>Moves the arm of a body that is on the ground toward lying beside it.</summary>
    /// <param name="pose">The pose to change.</param>
    /// <param name="side">One for the left arm, minus one for the right.</param>
    /// <param name="rise">How far the body has begun to get up: at zero the blade lies beside the head, at one it points forward past the legs.</param>
    /// <param name="weight">How far to go.</param>
    public void Lay(BodyPose pose, int side, float rise, float weight)
        => Arm(pose, side, Lying(pose, side, rise), weight);

    /// <summary>Gets how an arm lies beside a body that is on the ground, with the blade flat, so that the blade cuts neither into the ground nor through the body. An arm too high to reach the ground hangs down.</summary>
    /// <param name="pose">The pose of the body.</param>
    /// <param name="side">One for the left arm, minus one for the right.</param>
    /// <param name="rise">How far the body has begun to get up, as when it is laid down.</param>
    /// <returns>Where the arm points.</returns>
    public ArmPose Lying(BodyPose pose, int side, float rise)
    {
        ArmPose arm = spread.Toward(propped, rise);
        (BodyBone shoulder, BodyBone hand) = side > 0 ? (BodyBone.LeftUpperArm, BodyBone.LeftHand) : (BodyBone.RightUpperArm, BodyBone.RightHand);
        float fall = Math.Clamp((Height(pose, shoulder) - handHeight) / rig.Joint(shoulder).DistanceTo(rig.Joint(hand)), -0.3f, 0.95f);
        Vector3 way = (arm.Upper.Normalized() * MathF.Sqrt(1 - (fall * fall))) + (Vector3.Down * fall);
        return arm with { Upper = way, Lower = way };
    }

    // Sets a foot down in a place and bends the leg to it. A foot too far behind for a leg stands on its ball with the heel up, and one off the ground lets its toes hang.
    private void Plant(BodyPose pose, int side, Vector3 place, float outward)
    {
        (BodyBone thigh, BodyBone shin, BodyBone foot, BodyBone toes) = side > 0
            ? (BodyBone.LeftUpperLeg, BodyBone.LeftLowerLeg, BodyBone.LeftFoot, BodyBone.LeftToes)
            : (BodyBone.RightUpperLeg, BodyBone.RightLowerLeg, BodyBone.RightFoot, BodyBone.RightToes);
        Quaternion way = new(Vector3.Up, side * Mathf.DegToRad(outward));
        Vector3 sole = joints[(int)toes] - joints[(int)foot];
        Vector3 ball = place + new Vector3(0, joints[(int)foot].Y + rig.GlobalRests[0].Origin.Y - joints[0].Y, 0) + (way * sole);
        Vector3 hip = At(pose, thigh).Origin;
        float upper = joints[(int)thigh].DistanceTo(joints[(int)shin]);
        float lower = joints[(int)shin].DistanceTo(joints[(int)foot]);
        float longest = (upper + lower) * 0.995f;
        float heel = MathF.Min(place.Y * hangingToes, 0.6f);
        Vector3 ankle = Ankle(heel);

        while (hip.DistanceTo(ankle) > longest && heel < highestHeel)
        {
            Vector3 raised = Ankle(heel + heelStep);

            // A foot too far ahead would only get further away.
            if (hip.DistanceTo(raised) >= hip.DistanceTo(ankle))
            {
                break;
            }

            heel += heelStep;
            ankle = raised;
        }

        Vector3 straight = (ankle - hip).Normalized();
        float far = Math.Clamp(hip.DistanceTo(ankle), MathF.Abs(upper - lower) + 0.05f, longest);
        Vector3 ahead = (way * new Vector3(side * 0.12f, 0, 1)) + ((Facing(pose, BodyBone.Hips) * Rest(BodyBone.Hips).Inverse()) * Vector3.Back * 0.5f);
        Vector3 bend = (ahead - (straight * ahead.Dot(straight))).Normalized();
        float along = ((upper * upper) + (far * far) - (lower * lower)) / (2 * far);
        Vector3 knee = (straight * along) + (bend * MathF.Sqrt(MathF.Max((upper * upper) - (along * along), 0)));
        Face(pose, thigh, Leaning(joints[(int)shin] - joints[(int)thigh], knee, bend));
        Face(pose, shin, Leaning(joints[(int)foot] - joints[(int)shin], (straight * far) - knee, bend));
        Face(pose, foot, way * new Quaternion(Vector3.Right, heel));
        Face(pose, toes, place.Y > 0.02f ? way * new Quaternion(Vector3.Right, heel) : way);

        Vector3 Ankle(float heel)
            => ball - (way * new Quaternion(Vector3.Right, heel) * sole);
    }

    // How a bone is turned that runs one way at rest, with its front ahead, and another way now with its front elsewhere.
    private Quaternion Leaning(Vector3 rest, Vector3 now, Vector3 front)
        => (Upright(now, front) * Upright(rest, Vector3.Back).Inverse()).GetRotationQuaternion();

    private Basis Upright(Vector3 way, Vector3 front)
    {
        Vector3 up = -way.Normalized();
        Vector3 ahead = (front - (up * front.Dot(up))).Normalized();
        return new Basis(up.Cross(ahead), up, ahead);
    }

    private Quaternion Turned(Vector3 degrees)
        => new Quaternion(Vector3.Up, Mathf.DegToRad(degrees.X)) * new Quaternion(Vector3.Right, Mathf.DegToRad(degrees.Y)) * new Quaternion(Vector3.Back, Mathf.DegToRad(degrees.Z));

    // Turns a bone against how it is at rest, in the space the body stands in.
    private void Face(BodyPose pose, BodyBone bone, Quaternion turned)
        => pose.Rotations[(int)bone] = ((rig.Parents[(int)bone] < 0 ? Quaternion.Identity : Facing(pose, (BodyBone)rig.Parents[(int)bone]).Inverse()) * turned * Rest(bone)).Normalized();

    // A share of how the chest is turned. In a body that spins the further it turns around the more of that counts, up to all of it when it shows its back, since a mere share would leap to the other side there.
    private Quaternion Following(Quaternion turned, float share, float spin)
    {
        float around = Heading.Wrap(2 * MathF.Atan2(turned.Y, turned.W));
        Quaternion bent = (turned * new Quaternion(Vector3.Up, -around)).Normalized();
        float far = spin * Mathf.SmoothStep(0, 1, (MathF.Abs(around) / (MathF.PI / 2)) - 1);
        return Quaternion.Identity.Slerp(bent, share) * new Quaternion(Vector3.Up, around * Mathf.Lerp(share, 1, far));
    }

    // Sets the bones of an arm. The turn of the wrist is spread over the whole of it.
    private void Point(BodyPose pose, int side, Quaternion chest, Vector3 way, Vector3 forearm, Quaternion grip, float weight)
    {
        (BodyBone shoulder, BodyBone upperArm, BodyBone lowerArm, BodyBone hand) = side > 0
            ? (BodyBone.LeftShoulder, BodyBone.LeftUpperArm, BodyBone.LeftLowerArm, BodyBone.LeftHand)
            : (BodyBone.RightShoulder, BodyBone.RightUpperArm, BodyBone.RightLowerArm, BodyBone.RightHand);
        Vector3 along = new(side, 0, 0);
        Quaternion upper = new Quaternion((chest * along).Normalized(), way) * chest;
        Quaternion lower = new Quaternion((upper * along).Normalized(), forearm) * upper;
        Quaternion wrist = lower.Inverse() * grip;
        float twist = Heading.Wrap(2 * MathF.Atan2(new Vector3(wrist.X, wrist.Y, wrist.Z).Dot(along), wrist.W));
        upper = (upper * new Quaternion(along, twist * upperTwist)).Normalized() * Rest(upperArm);
        lower = (lower * new Quaternion(along, twist * lowerTwist)).Normalized() * Rest(lowerArm);
        Turn(pose, upperArm, Facing(pose, shoulder).Inverse() * upper, weight);
        Turn(pose, lowerArm, upper.Inverse() * lower, weight);
        Turn(pose, hand, lower.Inverse() * grip * Rest(hand), weight);
    }

    // How a hand is turned that is closed around a shaft.
    private Quaternion Closed(int side, Vector3 shaft, Vector3 palm)
        => new Basis(palm * side, shaft.Cross(palm * side), shaft).GetRotationQuaternion();

    private float Length(BodyBone bone)
        => joints[(int)bone].DistanceTo(joints[rig.Parents[(int)bone]]);

    private Transform3D Local(BodyPose pose, int bone)
        => new(new Basis(pose.Rotations[bone]), rig.Parents[bone] < 0 ? pose.Hips : new Transform3D(rig.GlobalRests[rig.Parents[bone]].Basis, joints[rig.Parents[bone]]).AffineInverse() * joints[bone]);

    private void Turn(BodyPose pose, BodyBone bone, Quaternion wanted, float weight)
        => pose.Rotations[(int)bone] = pose.Rotations[(int)bone].Slerp(wanted.Normalized(), Math.Min(weight, 1));

    private Quaternion Rest(BodyBone bone)
        => rig.GlobalRests[(int)bone].Basis.GetRotationQuaternion();

    // The way a bone is turned in the space the body stands in, rather than against the bone it hangs on.
    private Quaternion Facing(BodyPose pose, BodyBone bone)
    {
        Quaternion turned = pose.Rotations[(int)bone];

        for (int parent = rig.Parents[(int)bone]; parent >= 0; parent = rig.Parents[parent])
        {
            turned = pose.Rotations[parent] * turned;
        }

        return turned.Normalized();
    }

    private float Height(BodyPose pose, BodyBone bone)
    {
        Vector3 place = rig.Rests[(int)bone].Origin;

        for (int parent = rig.Parents[(int)bone]; parent >= 0; parent = rig.Parents[parent])
        {
            place = (parent == (int)BodyBone.Hips ? pose.Hips : rig.Rests[parent].Origin) + (pose.Rotations[parent] * place);
        }

        return place.Y;
    }
}
