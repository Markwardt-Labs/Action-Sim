namespace Markwardt.ActionSim;

/// <summary>
/// Bends single limbs of a pose by hand, for what the animations do not hold: legs by the angles of their joints and arms by where
/// they point.
/// </summary>
/// <param name="rig">The skeleton the poses are for.</param>
internal sealed class PoseBender(BodyRig rig)
{
    private readonly float follow = 0.5f;
    private readonly float upperTwist = 0.25f;
    private readonly float lowerTwist = 0.65f;
    private readonly float handHeight = 0.07f;
    private readonly ArmPose spread = new(new Vector3(-0.95f, 0, -0.3f), new Vector3(-0.95f, 0, -0.3f), new Vector3(-0.3f, 0, -0.95f), 0);
    private readonly ArmPose propped = new(new Vector3(-0.9f, 0, 0.1f), new Vector3(-0.9f, 0, 0.1f), new Vector3(-0.6f, 0.05f, 0.8f), 0);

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

        (BodyBone shoulder, BodyBone upperArm, BodyBone lowerArm, BodyBone hand) = side > 0
            ? (BodyBone.LeftShoulder, BodyBone.LeftUpperArm, BodyBone.LeftLowerArm, BodyBone.LeftHand)
            : (BodyBone.RightShoulder, BodyBone.RightUpperArm, BodyBone.RightLowerArm, BodyBone.RightHand);
        Vector3 along = new(side, 0, 0);
        Quaternion chest = Facing(pose, BodyBone.UpperChest) * Rest(BodyBone.UpperChest).Inverse();
        Quaternion frame = Quaternion.Identity.Slerp(chest, arm.Follow);
        Vector3 Aim(Vector3 way) => (frame * new Vector3(-side * way.X, way.Y, way.Z)).Normalized();
        Vector3 forearm = Aim(arm.Lower);
        Vector3 blade = Aim(arm.Blade);
        Vector3 palm = (forearm - (blade * forearm.Dot(blade))).Normalized();
        Quaternion upper = new Quaternion((chest * along).Normalized(), Aim(arm.Upper)) * chest;
        Quaternion lower = new Quaternion((upper * along).Normalized(), forearm) * upper;
        Quaternion grip = new Basis(palm * side, blade.Cross(palm * side), blade).GetRotationQuaternion();
        Quaternion wrist = lower.Inverse() * grip;
        float twist = Heading.Wrap(2 * MathF.Atan2(new Vector3(wrist.X, wrist.Y, wrist.Z).Dot(along), wrist.W));
        upper = (upper * new Quaternion(along, twist * upperTwist)).Normalized() * Rest(upperArm);
        lower = (lower * new Quaternion(along, twist * lowerTwist)).Normalized() * Rest(lowerArm);
        Turn(pose, upperArm, Facing(pose, shoulder).Inverse() * upper, weight);
        Turn(pose, lowerArm, upper.Inverse() * lower, weight);
        Turn(pose, hand, lower.Inverse() * grip * Rest(hand), weight);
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
