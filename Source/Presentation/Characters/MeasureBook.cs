namespace Markwardt.LingeringSky;

/// <summary>
/// The measures of the two bodies a hero can have, and of the monsters that go on two legs. Heroes are slender and long in the leg,
/// seven heads tall, with large heads, hands and feet and thick soles: a man's body runs straight down from square shoulders, a woman's
/// is drawn in at the waist. The thighs and the shins of all are as long as those of the skeleton, so that the feet of the animations
/// stay on the ground.
/// </summary>
internal sealed class MeasureBook
{
    /// <summary>Takes the measures of the monsters from those of a man.</summary>
    public MeasureBook()
    {
        Lancer = Man with
        {
            Joints = new Dictionary<BodyBone, Vector3>(Man.Joints)
            {
                [BodyBone.LeftUpperArm] = new(0.19f, 1.427f, -0.018f),
                [BodyBone.LeftLowerArm] = new(0.45f, 1.427f, -0.018f),
                [BodyBone.LeftHand] = new(0.715f, 1.429f, -0.012f)
            },
            TrunkWide = new Profile((0.88f, 0.135f), (0.96f, 0.138f), (1, 0.13f), (1.05f, 0.115f), (1.1f, 0.1f), (1.145f, 0.093f), (1.19f, 0.1f), (1.25f, 0.122f), (1.31f, 0.15f), (1.36f, 0.172f), (1.395f, 0.182f), (1.42f, 0.178f), (1.44f, 0.158f), (1.455f, 0.128f), (1.468f, 0.096f), (1.482f, 0.07f), (1.498f, 0.052f), (1.515f, 0.044f), (1.535f, 0.04f)),
            Arm = new Profile((-0.22f, 0.045f), (0, 0.044f), (0.08f, 0.045f), (0.2f, 0.041f), (0.33f, 0.037f), (0.47f, 0.032f), (0.53f, 0.033f), (0.63f, 0.038f), (0.8f, 0.032f), (0.95f, 0.026f), (1.1f, 0.026f)),
            Leg = new Profile((-0.1f, 0.078f), (0.1f, 0.078f), (0.25f, 0.066f), (0.4f, 0.05f), (0.48f, 0.046f), (0.56f, 0.048f), (0.66f, 0.05f), (0.8f, 0.04f), (0.92f, 0.034f), (1.1f, 0.034f)),
            Hands = 1.12f
        };
        Regent = Man with
        {
            Joints = new Dictionary<BodyBone, Vector3>(Man.Joints)
            {
                [BodyBone.LeftShoulder] = new(0.04f, 1.43f, -0.018f),
                [BodyBone.LeftUpperArm] = new(0.205f, 1.427f, -0.018f),
                [BodyBone.LeftLowerArm] = new(0.465f, 1.427f, -0.018f),
                [BodyBone.LeftHand] = new(0.73f, 1.429f, -0.012f)
            },
            TrunkWide = new Profile((0.88f, 0.15f), (0.96f, 0.152f), (1, 0.146f), (1.05f, 0.13f), (1.1f, 0.114f), (1.145f, 0.108f), (1.19f, 0.118f), (1.25f, 0.146f), (1.31f, 0.178f), (1.36f, 0.2f), (1.395f, 0.207f), (1.42f, 0.2f), (1.44f, 0.178f), (1.455f, 0.145f), (1.468f, 0.106f), (1.482f, 0.078f), (1.498f, 0.06f), (1.515f, 0.052f), (1.535f, 0.048f)),
            TrunkFront = new Profile((0.88f, 0.062f), (0.98f, 0.07f), (1.03f, 0.07f), (1.09f, 0.066f), (1.145f, 0.066f), (1.2f, 0.08f), (1.26f, 0.098f), (1.32f, 0.11f), (1.37f, 0.105f), (1.41f, 0.084f), (1.44f, 0.056f), (1.468f, 0.023f), (1.487f, 0.004f), (1.51f, -0.006f), (1.535f, -0.011f)),
            Arm = new Profile((-0.22f, 0.058f), (0, 0.057f), (0.08f, 0.06f), (0.2f, 0.057f), (0.33f, 0.052f), (0.47f, 0.044f), (0.53f, 0.045f), (0.63f, 0.051f), (0.8f, 0.042f), (0.95f, 0.033f), (1.1f, 0.033f)),
            Hands = 1.25f,
            Feet = new Vector2(1.08f, 1.1f)
        };
    }

    /// <summary>The body of a man.</summary>
    public BodyMeasures Man { get; } = new()
    {
        Joints = new Dictionary<BodyBone, Vector3>
        {
            [BodyBone.Hips] = new(0, 0.9617f, -0.0501f),
            [BodyBone.Spine] = new(0, 1.084f, -0.0156f),
            [BodyBone.Chest] = new(0, 1.197f, -0.0004f),
            [BodyBone.UpperChest] = new(0, 1.326f, -0.0049f),
            [BodyBone.Neck] = new(0, 1.475f, -0.056f),
            [BodyBone.Head] = new(0, 1.56f, -0.066f),
            [BodyBone.LeftShoulder] = new(0.03f, 1.43f, -0.018f),
            [BodyBone.LeftUpperArm] = new(0.175f, 1.427f, -0.018f),
            [BodyBone.LeftLowerArm] = new(0.425f, 1.427f, -0.018f),
            [BodyBone.LeftHand] = new(0.67f, 1.429f, -0.012f),
            [BodyBone.LeftUpperLeg] = new(0.08f, 0.9771f, 0.0014f),
            [BodyBone.LeftLowerLeg] = new(0.084f, 0.5768f, -0.0014f),
            [BodyBone.LeftFoot] = new(0.089f, 0.1487f, -0.0358f),
            [BodyBone.LeftToes] = new(0.089f, 0.05f, 0.115f)
        },
        Crotch = 0.895f,
        Belt = 1.045f,
        Waist = 1.155f,
        Bust = 1.33f,
        Collar = 1.468f,
        Top = 1.535f,
        TrunkWide = new Profile((0.88f, 0.148f), (0.96f, 0.15f), (1, 0.146f), (1.05f, 0.134f), (1.1f, 0.119f), (1.145f, 0.112f), (1.19f, 0.116f), (1.25f, 0.131f), (1.31f, 0.15f), (1.36f, 0.164f), (1.395f, 0.171f), (1.42f, 0.168f), (1.44f, 0.152f), (1.455f, 0.126f), (1.468f, 0.096f), (1.482f, 0.073f), (1.498f, 0.057f), (1.515f, 0.049f), (1.535f, 0.044f)),
        TrunkFront = new Profile((0.88f, 0.062f), (0.93f, 0.067f), (0.98f, 0.07f), (1.03f, 0.07f), (1.09f, 0.066f), (1.145f, 0.064f), (1.2f, 0.07f), (1.26f, 0.08f), (1.32f, 0.088f), (1.37f, 0.085f), (1.41f, 0.07f), (1.44f, 0.05f), (1.468f, 0.021f), (1.487f, 0.003f), (1.51f, -0.008f), (1.535f, -0.013f)),
        TrunkBack = new Profile((0.88f, -0.095f), (0.93f, -0.113f), (0.98f, -0.122f), (1.03f, -0.115f), (1.09f, -0.098f), (1.145f, -0.09f), (1.2f, -0.093f), (1.26f, -0.104f), (1.32f, -0.114f), (1.37f, -0.118f), (1.41f, -0.116f), (1.44f, -0.111f), (1.47f, -0.107f), (1.5f, -0.103f), (1.535f, -0.092f)),
        TrunkMiddle = new Profile((0.88f, -0.02f), (1, -0.022f), (1.145f, -0.012f), (1.3f, -0.012f), (1.42f, -0.02f), (1.47f, -0.04f), (1.5f, -0.05f), (1.535f, -0.053f)),
        Breast = (0.01f, 0.07f, 0.062f, 0.06f, 0.05f),
        Arm = new Profile((-0.22f, 0.05f), (0, 0.049f), (0.08f, 0.053f), (0.2f, 0.05f), (0.33f, 0.046f), (0.47f, 0.038f), (0.53f, 0.038f), (0.63f, 0.042f), (0.8f, 0.034f), (0.95f, 0.027f), (1.1f, 0.027f)),
        Leg = new Profile((-0.1f, 0.08f), (0.1f, 0.085f), (0.25f, 0.076f), (0.4f, 0.06f), (0.48f, 0.054f), (0.56f, 0.055f), (0.66f, 0.056f), (0.8f, 0.044f), (0.92f, 0.036f), (1.1f, 0.036f)),
        Neck = new Vector2(0.048f, 0.05f),
        Hands = 1,
        Feet = Vector2.One,
        SkullWide = new Profile((0, 0.002f), (0.004f, 0.0095f), (0.011f, 0.0165f), (0.024f, 0.0235f), (0.043f, 0.0313f), (0.068f, 0.04f), (0.102f, 0.0507f), (0.14f, 0.0605f), (0.2f, 0.0722f), (0.298f, 0.0829f), (0.37f, 0.088f), (0.468f, 0.0906f), (0.574f, 0.0922f), (0.681f, 0.089f), (0.787f, 0.0792f), (0.872f, 0.0629f), (0.936f, 0.0445f), (0.979f, 0.0252f), (0.99f, 0.0175f), (0.997f, 0.0096f), (1, 0)),
        SkullFront = new Profile((0, 0.044f), (0.004f, 0.0482f), (0.011f, 0.0518f), (0.024f, 0.0555f), (0.064f, 0.0597f), (0.111f, 0.0616f), (0.149f, 0.0655f), (0.191f, 0.0692f), (0.255f, 0.0733f), (0.34f, 0.0757f), (0.426f, 0.0762f), (0.511f, 0.0775f), (0.562f, 0.0814f), (0.66f, 0.0825f), (0.745f, 0.0781f), (0.83f, 0.064f), (0.906f, 0.0401f), (0.962f, 0.0148f), (0.99f, -0.0034f), (0.997f, -0.0125f), (1, -0.0239f)),
        SkullMiddle = new Profile((0, 0.0434f), (0.043f, 0.0336f), (0.086f, 0.026f), (0.142f, 0.0152f), (0.216f, 0.0022f), (0.302f, -0.0098f), (0.388f, -0.0184f), (0.517f, -0.026f), (0.647f, -0.0282f), (0.776f, -0.0271f), (0.905f, -0.025f), (1, -0.0239f)),
        SkullBack = new Profile((0, 0.0425f), (0.004f, 0.0345f), (0.011f, 0.0245f), (0.024f, 0.0125f), (0.043f, 0.0022f), (0.086f, -0.0174f), (0.129f, -0.0347f), (0.181f, -0.0543f), (0.259f, -0.0792f), (0.345f, -0.0998f), (0.453f, -0.115f), (0.582f, -0.1226f), (0.711f, -0.1194f), (0.819f, -0.1031f), (0.905f, -0.077f), (0.966f, -0.0535f), (0.99f, -0.0405f), (0.997f, -0.0332f), (1, -0.0239f)),
        SkullAxis = -0.025f,
        HeadHeight = 0.255f,
        Face = new FaceMap { Chin = 1.532f, Eye = new Vector2(0.0423f, 0.119f), Nose = 0.078f, Bridge = 0.128f, NoseReach = 0.0195f, NoseWide = 0.0145f, Mouth = 0.0477f }
    };

    /// <summary>The body of a woman.</summary>
    public BodyMeasures Woman { get; } = new()
    {
        Joints = new Dictionary<BodyBone, Vector3>
        {
            [BodyBone.Hips] = new(0, 0.9567f, -0.0501f),
            [BodyBone.Spine] = new(0, 1.0755f, -0.0156f),
            [BodyBone.Chest] = new(0, 1.185f, -0.0004f),
            [BodyBone.UpperChest] = new(0, 1.31f, -0.0049f),
            [BodyBone.Neck] = new(0, 1.452f, -0.056f),
            [BodyBone.Head] = new(0, 1.532f, -0.066f),
            [BodyBone.LeftShoulder] = new(0.025f, 1.408f, -0.02f),
            [BodyBone.LeftUpperArm] = new(0.135f, 1.403f, -0.02f),
            [BodyBone.LeftLowerArm] = new(0.37f, 1.403f, -0.02f),
            [BodyBone.LeftHand] = new(0.6f, 1.405f, -0.014f),
            [BodyBone.LeftUpperLeg] = new(0.073f, 0.9721f, 0.0014f),
            [BodyBone.LeftLowerLeg] = new(0.075f, 0.5718f, -0.0014f),
            [BodyBone.LeftFoot] = new(0.078f, 0.1437f, -0.0358f),
            [BodyBone.LeftToes] = new(0.078f, 0.045f, 0.095f)
        },
        Crotch = 0.89f,
        Belt = 1.05f,
        Waist = 1.145f,
        Bust = 1.285f,
        Collar = 1.446f,
        Top = 1.505f,
        TrunkWide = new Profile((0.87f, 0.148f), (0.95f, 0.15f), (0.985f, 0.148f), (1.02f, 0.138f), (1.065f, 0.116f), (1.11f, 0.097f), (1.145f, 0.09f), (1.18f, 0.093f), (1.23f, 0.104f), (1.28f, 0.114f), (1.33f, 0.121f), (1.37f, 0.124f), (1.395f, 0.12f), (1.415f, 0.106f), (1.432f, 0.086f), (1.446f, 0.066f), (1.462f, 0.05f), (1.48f, 0.039f), (1.505f, 0.033f)),
        TrunkFront = new Profile((0.87f, 0.052f), (0.93f, 0.061f), (0.98f, 0.068f), (1.03f, 0.062f), (1.09f, 0.052f), (1.145f, 0.048f), (1.2f, 0.054f), (1.26f, 0.063f), (1.31f, 0.066f), (1.36f, 0.055f), (1.4f, 0.036f), (1.43f, 0.014f), (1.455f, -0.003f), (1.48f, -0.014f), (1.505f, -0.021f)),
        TrunkBack = new Profile((0.87f, -0.1f), (0.93f, -0.123f), (0.975f, -0.132f), (1.03f, -0.115f), (1.09f, -0.09f), (1.145f, -0.08f), (1.2f, -0.083f), (1.27f, -0.094f), (1.33f, -0.1f), (1.38f, -0.103f), (1.42f, -0.1f), (1.462f, -0.096f), (1.505f, -0.084f)),
        TrunkMiddle = new Profile((0.87f, -0.025f), (0.97f, -0.03f), (1.145f, -0.014f), (1.3f, -0.014f), (1.4f, -0.025f), (1.45f, -0.045f), (1.48f, -0.053f), (1.505f, -0.053f)),
        Breast = (0.046f, 0.05f, 0.048f, 0.066f, 0.048f),
        Arm = new Profile((-0.22f, 0.036f), (0, 0.035f), (0.1f, 0.0375f), (0.3f, 0.034f), (0.47f, 0.029f), (0.53f, 0.029f), (0.63f, 0.031f), (0.85f, 0.024f), (1, 0.021f), (1.1f, 0.021f)),
        Leg = new Profile((-0.1f, 0.08f), (0.1f, 0.083f), (0.25f, 0.071f), (0.4f, 0.055f), (0.48f, 0.048f), (0.56f, 0.048f), (0.66f, 0.049f), (0.8f, 0.038f), (0.92f, 0.031f), (1.1f, 0.031f)),
        Neck = new Vector2(0.037f, 0.041f),
        Hands = 0.85f,
        Feet = new Vector2(0.86f, 0.8f),
        SkullWide = new Profile((0, 0.002f), (0.004f, 0.008f), (0.011f, 0.0138f), (0.024f, 0.0197f), (0.043f, 0.028f), (0.069f, 0.0374f), (0.103f, 0.0489f), (0.142f, 0.0588f), (0.216f, 0.0713f), (0.28f, 0.0778f), (0.366f, 0.0832f), (0.474f, 0.0866f), (0.56f, 0.0884f), (0.668f, 0.0862f), (0.776f, 0.0773f), (0.862f, 0.0623f), (0.927f, 0.0456f), (0.974f, 0.0272f), (0.99f, 0.0172f), (0.997f, 0.0094f), (1, 0)),
        SkullFront = new Profile((0, 0.0485f), (0.004f, 0.0528f), (0.011f, 0.0562f), (0.024f, 0.0602f), (0.052f, 0.0639f), (0.103f, 0.0651f), (0.151f, 0.0689f), (0.194f, 0.0723f), (0.25f, 0.0762f), (0.323f, 0.0778f), (0.388f, 0.0784f), (0.453f, 0.0795f), (0.539f, 0.084f), (0.647f, 0.0801f), (0.75f, 0.0712f), (0.841f, 0.0545f), (0.905f, 0.0345f), (0.961f, 0.0132f), (0.99f, -0.0045f), (0.997f, -0.0133f), (1, -0.0245f)),
        SkullMiddle = new Profile((0, 0.0445f), (0.043f, 0.0345f), (0.086f, 0.0267f), (0.142f, 0.0156f), (0.216f, 0.0022f), (0.302f, -0.01f), (0.388f, -0.0189f), (0.517f, -0.0267f), (0.647f, -0.0289f), (0.776f, -0.0278f), (0.905f, -0.0256f), (1, -0.0245f)),
        SkullBack = new Profile((0, 0.047f), (0.004f, 0.0375f), (0.011f, 0.026f), (0.024f, 0.013f), (0.043f, 0.0022f), (0.086f, -0.0178f), (0.129f, -0.0356f), (0.181f, -0.0556f), (0.259f, -0.0812f), (0.345f, -0.1023f), (0.453f, -0.1179f), (0.582f, -0.1257f), (0.711f, -0.1223f), (0.819f, -0.1056f), (0.905f, -0.079f), (0.966f, -0.0545f), (0.99f, -0.0411f), (0.997f, -0.0338f), (1, -0.0245f)),
        SkullAxis = -0.025f,
        HeadHeight = 0.258f,
        Face = new FaceMap { Chin = 1.5f, Eye = new Vector2(0.0417f, 0.1134f), Nose = 0.0767f, Bridge = 0.1145f, NoseReach = 0.018f, NoseWide = 0.0115f, Mouth = 0.0478f }
    };

    /// <summary>The body of the lancer: lanky, with a narrow waist and long arms under broad shoulders.</summary>
    public BodyMeasures Lancer { get; }

    /// <summary>The body of the regent: a deep chest, heavy arms and large hands above a narrow waist.</summary>
    public BodyMeasures Regent { get; }
}
