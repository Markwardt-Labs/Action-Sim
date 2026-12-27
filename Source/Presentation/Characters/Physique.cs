namespace Markwardt.LingeringSky;

/// <summary>
/// The shape of a body on the shared skeleton: the trunk, the neck, the arms, the legs and the head as limbs to wrap skin and clothes
/// around, made from its measures. Arms and legs run on into the trunk, so that a surface wrapped around both bends without a gap.
/// </summary>
internal sealed class Physique
{
    /// <summary>Takes the measures of a body.</summary>
    /// <param name="rig">The skeleton.</param>
    /// <param name="measures">The measures.</param>
    /// <param name="isFemale">Whether it is a woman's body.</param>
    public Physique(BodyRig rig, BodyMeasures measures, bool isFemale = false)
    {
        this.rig = rig;
        IsFemale = isFemale;
        Measures = measures;

        for (int bone = 0; bone < BodyRig.Count; bone++)
        {
            bool isMirrored = !Measures.Joints.ContainsKey((BodyBone)bone);
            Vector3 joint = Measures.Joints[(BodyBone)(isMirrored ? rig.Opposites[bone] : bone)];
            joints[bone] = isMirrored ? joint with { X = -joint.X } : joint;
        }

        Trunk = new Limb(TrunkAt, TrunkBind);
        Neck = new Limb(NeckAt, NeckBind);
        Legs = [.. new[] { 1, -1 }.SelectMany(Shanks)];
        Arms = [.. new[] { 1, -1 }.SelectMany(Sleeves)];
        Back = [Round(BodyBone.Hips, Joint(BodyBone.Hips, 1).Y, Measures.Waist), Round(BodyBone.UpperChest, Measures.Waist, Measures.Collar - 0.07f)];
        Shoulders = new Bulk(BodyBone.UpperChest, Joint(BodyBone.LeftUpperArm, 1), Joint(BodyBone.LeftUpperArm, -1), Measures.Arm[0], Measures.Arm[0]);
    }

    private readonly BodyRig rig;
    private readonly Vector3[] joints = new Vector3[BodyRig.Count];
    private readonly Profile armFlat = new((-0.2f, 1.1f), (0, 1.02f), (0.3f, 0.96f), (0.8f, 0.94f), (1, 0.8f), (1.1f, 0.78f));
    private readonly Profile armRise = new((-0.2f, 0.6f), (0, 0.74f), (0.14f, 1), (1.1f, 1));
    private readonly Profile legDeep = new((-0.1f, 1.12f), (0.3f, 1.06f), (0.5f, 1), (1.1f, 1));
    private readonly Profile legBack = new((-0.1f, -0.022f), (0.05f, -0.018f), (0.2f, -0.008f), (0.45f, 0), (0.62f, -0.011f), (0.85f, -0.003f), (1.1f, 0));
    private readonly Profile skullSquare = new((0, 1), (0.1f, 0.86f), (0.4f, 0.8f), (0.65f, 0.86f), (0.85f, 0.95f), (1, 1));
    private readonly float boxiness = 0.77f;

    /// <summary>Whether it is a woman's body.</summary>
    public bool IsFemale { get; }

    /// <summary>The measures the body is made from.</summary>
    public BodyMeasures Measures { get; }

    /// <summary>Where the features of the face are.</summary>
    public FaceMap Face => Measures.Face;

    /// <summary>Where the joint of each bone is while the body stands at rest.</summary>
    public IReadOnlyList<Vector3> Joints => joints;

    /// <summary>The trunk from the hips over the neck into the head. Places along it are heights above the ground, and the way around it starts in front and goes on to the left.</summary>
    public Limb Trunk { get; }

    /// <summary>The neck. Places along it are heights above the ground.</summary>
    public Limb Neck { get; }

    /// <summary>The legs, for what hangs around them.</summary>
    public IReadOnlyList<Bulk> Legs { get; }

    /// <summary>The arms, for what hangs beside them.</summary>
    public IReadOnlyList<Bulk> Arms { get; }

    /// <summary>The hips and the chest, for what hangs before or behind them. They are as thick as the trunk is wide, which counts only as far as what hangs there leaves room at rest.</summary>
    public IReadOnlyList<Bulk> Back { get; }

    /// <summary>The shoulders, for what falls over them.</summary>
    public Bulk Shoulders { get; }

    /// <summary>How high the point of the chin is above the ground.</summary>
    public float Chin => Measures.Face.Chin;

    /// <summary>How tall the head is from the chin to the crown.</summary>
    public float HeadHeight => Measures.HeadHeight;

    /// <summary>Where along an arm the elbow is.</summary>
    public float Elbow => Share(BodyBone.LeftUpperArm, BodyBone.LeftLowerArm, BodyBone.LeftHand);

    /// <summary>Where along a leg the knee is.</summary>
    public float Knee => Share(BodyBone.LeftUpperLeg, BodyBone.LeftLowerLeg, BodyBone.LeftFoot);

    /// <summary>Gets where along a leg a height above the ground is. Heights above the joint of the hip are less than zero.</summary>
    /// <param name="height">The height.</param>
    /// <returns>The share of the length of the leg.</returns>
    public float LegAt(float height)
        => (joints[(int)BodyBone.LeftUpperLeg].Y - height) / (joints[(int)BodyBone.LeftUpperLeg].Y - joints[(int)BodyBone.LeftFoot].Y);

    /// <summary>Gets an arm, from the shoulder at zero over the elbow to the wrist at one. Before zero it runs on inside the trunk, whose bones it follows there, and the way around it starts on top and goes on to the front.</summary>
    /// <param name="side">One for the left arm, minus one for the right.</param>
    /// <returns>The arm.</returns>
    public Limb Arm(int side)
    {
        Vector3 shoulder = Joint(BodyBone.LeftUpperArm, side);
        Vector3 elbow = Joint(BodyBone.LeftLowerArm, side);
        Vector3 wrist = Joint(BodyBone.LeftHand, side);
        float bend = Elbow;
        Bind chest = Bind.To(BodyBone.UpperChest).Mix(Bind.To(Bone(BodyBone.LeftShoulder, side)), 0.6f);
        Bind upper = Bind.To(Bone(BodyBone.LeftUpperArm, side));
        Bind lower = Bind.To(Bone(BodyBone.LeftLowerArm, side));
        Bind hand = Bind.To(Bone(BodyBone.LeftHand, side));
        return new Limb(
            (along, turn, ease) =>
            {
                float radius = Measures.Arm[along];
                float flat = armFlat[along];

                // Before zero it is a matter of how broad the shoulders are how far in it reaches, or sleeves would meet at the neck of a slender body.
                Vector3 inside = new(shoulder.X * along * 2.83f, MathF.Abs(shoulder.X) * along * 0.45f, 0);
                Vector3 center = along < 0 ? shoulder + inside : along <= bend ? shoulder.Lerp(elbow, along / bend) : elbow.Lerp(wrist, (along - bend) / (1 - bend));
                float around = turn * MathF.Tau;
                float rise = MathF.Cos(around) > 0 ? armRise[along] : 1;
                return center + (Vector3.Up * MathF.Cos(around) * ((radius * flat * rise) + ease)) + (Vector3.Back * MathF.Sin(around) * ((radius * (2 - flat)) + ease));
            },
            (along, _) => chest.Mix(upper, Mathf.SmoothStep(-0.16f, 0.14f, along)).Mix(lower, Mathf.SmoothStep(bend - 0.09f, bend + 0.09f, along)).Mix(hand, Mathf.SmoothStep(0.95f, 1.03f, along)));
    }

    /// <summary>
    /// Gets a leg, from the hip at zero over the knee to the ankle at one. Before zero it runs on as its half of the hips, up to the
    /// belt, so that both legs together make the lower end of the trunk. The way around it starts in front and goes on to the outside.
    /// </summary>
    /// <param name="side">One for the left leg, minus one for the right.</param>
    /// <returns>The leg.</returns>
    public Limb Leg(int side)
    {
        Vector3 hip = Joint(BodyBone.LeftUpperLeg, side);
        Vector3 knee = Joint(BodyBone.LeftLowerLeg, side);
        Vector3 ankle = Joint(BodyBone.LeftFoot, side);
        float bend = Knee;
        float parts = LegAt(Measures.Crotch - 0.035f);
        float joins = LegAt(hip.Y + 0.035f);
        Bind upper = Bind.To(Bone(BodyBone.LeftUpperLeg, side));
        Bind lower = Bind.To(Bone(BodyBone.LeftLowerLeg, side));
        Bind foot = Bind.To(Bone(BodyBone.LeftFoot, side));

        Vector3 Round(float along, float turn, float ease)
        {
            float radius = Measures.Leg[along];
            Vector3 center = along <= bend ? hip.Lerp(knee, along / bend) : knee.Lerp(ankle, (along - bend) / (1 - bend));
            float around = turn * MathF.Tau;
            return center + new Vector3(side * MathF.Sin(around) * (radius + ease), 0, legBack[along] + (MathF.Cos(around) * ((radius * legDeep[along]) + ease)));
        }

        Vector3 Half(float along, float turn, float ease)
        {
            float height = Mathf.Lerp(hip.Y, ankle.Y, along);
            float around = Mathf.PosMod(turn, 1);

            if (around <= 0.5f)
            {
                return TrunkAt(height, side * around, ease);
            }

            Vector3 behind = TrunkAt(height, 0.5f, ease);
            return behind.Lerp(TrunkAt(height, 0, ease), (around - 0.5f) * 2) with { X = -side * 0.004f * MathF.Sin((around - 0.5f) * MathF.Tau) };
        }

        return new Limb(
            (along, turn, ease) =>
            {
                float share = Mathf.SmoothStep(joins, parts, along);
                return share <= 0 ? Half(along, turn, ease) : share >= 1 ? Round(along, turn, ease) : Half(along, turn, ease).Lerp(Round(along, turn, ease), share);
            },
            (along, turn) =>
            {
                float height = Mathf.Lerp(hip.Y, ankle.Y, along);
                float around = Mathf.PosMod(turn, 1);
                float outside = around < 0.5f ? MathF.Sqrt(MathF.Sin(around * MathF.Tau)) : 0;
                float free = Mathf.SmoothStep(LegAt(Measures.Crotch + 0.03f), LegAt(Measures.Crotch - 0.05f), along);
                float follows = Mathf.SmoothStep(LegAt(hip.Y + 0.07f), LegAt(Measures.Crotch - 0.06f), along) * Mathf.Lerp(outside, 1, free);
                return TrunkBind(MathF.Max(height, Measures.Crotch), side * MathF.Min(around, 0.5f)).Mix(upper, follows).Mix(lower, Mathf.SmoothStep(bend - 0.07f, bend + 0.07f, along)).Mix(foot, Mathf.SmoothStep(0.94f, 1.02f, along));
            });
    }

    /// <summary>Gets a place on the skull.</summary>
    /// <param name="turn">Where around the head, as a share of a whole turn that starts in front and goes on to the left.</param>
    /// <param name="height">How high between the chin at zero and the crown at one.</param>
    /// <param name="lift">How far outward of the skull.</param>
    /// <returns>The place, where the body stands at rest.</returns>
    public Vector3 Skull(float turn, float height, float lift = 0)
    {
        Vector3 at = SkullAt(turn, height);
        return lift == 0 ? at : at + (SkullFacing(turn, height) * lift);
    }

    /// <summary>Gets which way the skull faces at a place on it.</summary>
    /// <param name="turn">Where around the head, as a share of a whole turn that starts in front and goes on to the left.</param>
    /// <param name="height">How high between the chin at zero and the crown at one.</param>
    /// <returns>The direction, pointing away from the head.</returns>
    public Vector3 SkullFacing(float turn, float height)
    {
        float step = 0.01f;
        Vector3 around = SkullAt(turn + step, height) - SkullAt(turn - step, height);
        Vector3 upward = SkullAt(turn, MathF.Min(height + step, 1)) - SkullAt(turn, MathF.Max(height - step, 0));
        Vector3 normal = around.Cross(upward);
        return normal.LengthSquared() < 1e-12f ? Vector3.Up : normal.Normalized();
    }

    /// <summary>Gets a bone of one side of the body.</summary>
    /// <param name="left">The bone of the left side.</param>
    /// <param name="side">One for the left side, minus one for the right.</param>
    /// <returns>The number of the bone.</returns>
    public int Bone(BodyBone left, int side)
        => side > 0 ? (int)left : rig.Opposites[(int)left];

    /// <summary>Gets where a joint of one side of the body is at rest.</summary>
    /// <param name="left">The bone of the left side.</param>
    /// <param name="side">One for the left side, minus one for the right.</param>
    /// <returns>The place.</returns>
    public Vector3 Joint(BodyBone left, int side)
        => joints[Bone(left, side)];

    private IEnumerable<Bulk> Shanks(int side)
        => [new Bulk((BodyBone)Bone(BodyBone.LeftUpperLeg, side), Joint(BodyBone.LeftUpperLeg, side), Joint(BodyBone.LeftLowerLeg, side), Measures.Leg[0.1f], Measures.Leg[0.45f] + 0.012f) { Reach = 6 }, new Bulk((BodyBone)Bone(BodyBone.LeftLowerLeg, side), Joint(BodyBone.LeftLowerLeg, side), Joint(BodyBone.LeftFoot, side), Measures.Leg[0.6f], Measures.Leg[0.9f])];

    private IEnumerable<Bulk> Sleeves(int side)
        => [new Bulk((BodyBone)Bone(BodyBone.LeftUpperArm, side), Joint(BodyBone.LeftUpperArm, side), Joint(BodyBone.LeftLowerArm, side), Measures.Arm[0.1f], Measures.Arm[0.45f]), new Bulk((BodyBone)Bone(BodyBone.LeftLowerArm, side), Joint(BodyBone.LeftLowerArm, side), Joint(BodyBone.LeftHand, side), Measures.Arm[0.6f], Measures.Arm[1])];

    private Bulk Round(BodyBone bone, float low, float high)
        => new(bone, new Vector3(0, low, Measures.TrunkMiddle[low]), new Vector3(0, high, Measures.TrunkMiddle[high]), Measures.TrunkWide[low], Measures.TrunkWide[high]);

    private float Share(BodyBone from, BodyBone over, BodyBone to)
    {
        float first = joints[(int)from].DistanceTo(joints[(int)over]);
        return first / (first + joints[(int)over].DistanceTo(joints[(int)to]));
    }

    private Vector3 SkullAt(float turn, float height)
    {
        float share = Math.Clamp(height, 0, 1);
        float angle = turn * MathF.Tau;
        float across = MathF.Sin(angle);
        float ahead = MathF.Cos(angle);
        float middle = Measures.SkullMiddle[share];
        float square = skullSquare[share];
        float depth = ahead >= 0 ? (Measures.SkullFront[share] - middle) * MathF.Pow(ahead, square) : -(middle - Measures.SkullBack[share]) * MathF.Pow(-ahead, 0.92f);
        return new Vector3(Measures.SkullWide[share] * MathF.Sign(across) * MathF.Pow(MathF.Abs(across), square), Chin + (share * HeadHeight), Measures.SkullAxis + middle + depth);
    }

    private Vector3 TrunkAt(float height, float turn, float ease)
    {
        float angle = turn * MathF.Tau;
        float across = MathF.Sin(angle);
        float ahead = MathF.Cos(angle);
        float middle = Measures.TrunkMiddle[height];
        float wide = MathF.Max(Measures.TrunkWide[height] + ease, 0.004f);
        float deep = MathF.Max((ahead >= 0 ? Measures.TrunkFront[height] - middle : middle - Measures.TrunkBack[height]) + ease, 0.004f);
        float round = Mathf.Lerp(boxiness, 1, Mathf.SmoothStep(Measures.Bust, Measures.Collar, height));
        Vector3 at = new(wide * MathF.Sign(across) * MathF.Pow(MathF.Abs(across), round), height, middle + (deep * MathF.Sign(ahead) * MathF.Pow(MathF.Abs(ahead), round)));
        (float standsOut, float aside, float reach, float up, float down) = Measures.Breast;
        float above = (height - Measures.Bust) / (height > Measures.Bust ? up : down);
        float beside = (MathF.Abs(at.X) - aside) / reach;
        at += Vector3.Back * standsOut * MathF.Exp(-above * above) * MathF.Exp(-beside * beside) * Mathf.SmoothStep(0, 0.35f, ahead);

        // The trunk runs on as the neck, so that nothing gapes between the two when the head bends.
        float joins = Joins(height);
        return joins > 0 ? at.Lerp(NeckAt(height, turn, ease), joins) : at;
    }

    private float Joins(float height)
        => Mathf.SmoothStep(Measures.Collar, Measures.Top - 0.015f, height);

    private Bind TrunkBind(float height, float turn)
    {
        float across = TrunkAt(height, turn, 0).X;
        float spine = joints[(int)BodyBone.Spine].Y;
        float chest = joints[(int)BodyBone.Chest].Y;
        float upper = joints[(int)BodyBone.UpperChest].Y;
        Bind bind = Bind.To(BodyBone.Hips)
            .Mix(Bind.To(BodyBone.Spine), Mathf.SmoothStep(spine - 0.07f, spine + 0.03f, height))
            .Mix(Bind.To(BodyBone.Chest), Mathf.SmoothStep(chest - 0.05f, chest + 0.05f, height))
            .Mix(Bind.To(BodyBone.UpperChest), Mathf.SmoothStep(upper - 0.06f, upper + 0.04f, height));
        float reach = Mathf.SmoothStep(0.45f, 1, MathF.Abs(across) / Measures.TrunkWide[height]) * Mathf.SmoothStep(upper + 0.01f, Measures.Collar - 0.05f, height) * 0.7f;
        return bind.Mix(Bind.To(across > 0 ? BodyBone.LeftShoulder : BodyBone.RightShoulder), reach).Mix(NeckBind(height, turn), Joins(height));
    }

    private Vector3 NeckAt(float height, float turn, float ease)
    {
        float angle = turn * MathF.Tau;
        float rise = Mathf.InverseLerp(Measures.Collar - 0.02f, Chin + 0.07f, height);
        float swell = 0.006f * MathF.Exp(-MathF.Pow(MathF.Max(height - Measures.Collar + 0.02f, 0) / 0.03f, 2));
        return new Vector3(MathF.Sin(angle) * (Measures.Neck.X + swell + ease), height, Mathf.Lerp(-0.056f, -0.047f, rise) + (MathF.Cos(angle) * (Measures.Neck.Y + (swell * 0.4f) + ease)));
    }

    private Bind NeckBind(float height, float turn)
        => Bind.To(BodyBone.UpperChest)
            .Mix(Bind.To(BodyBone.Neck), Mathf.SmoothStep(Measures.Collar - 0.03f, Measures.Collar + 0.02f, height))
            .Mix(Bind.To(BodyBone.Head), Mathf.SmoothStep(Chin - 0.02f, Chin + 0.05f, height));
}
