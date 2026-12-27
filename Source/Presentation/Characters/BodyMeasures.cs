namespace Markwardt.LingeringSky;

/// <summary>
/// The measures of one kind of body on the shared skeleton. Heights are in meters above the ground while the body stands at rest,
/// places along an arm or a leg are shares of its length, and places on the head are shares of the way from the chin to the crown.
/// </summary>
internal sealed record BodyMeasures
{
    /// <summary>Where the joints of the middle and of the left side of the body are.</summary>
    public required IReadOnlyDictionary<BodyBone, Vector3> Joints { get; init; }

    /// <summary>How high it is where the legs meet.</summary>
    public required float Crotch { get; init; }

    /// <summary>How high a belt sits.</summary>
    public required float Belt { get; init; }

    /// <summary>How high the waist is, where the trunk is narrowest.</summary>
    public required float Waist { get; init; }

    /// <summary>How high the chest is at its fullest.</summary>
    public required float Bust { get; init; }

    /// <summary>How high the neck begins.</summary>
    public required float Collar { get; init; }

    /// <summary>How high the trunk has narrowed to the neck.</summary>
    public required float Top { get; init; }

    /// <summary>How far the trunk reaches to each side.</summary>
    public required Profile TrunkWide { get; init; }

    /// <summary>How far in front the trunk reaches.</summary>
    public required Profile TrunkFront { get; init; }

    /// <summary>How far behind the trunk reaches.</summary>
    public required Profile TrunkBack { get; init; }

    /// <summary>How far in front it is where the trunk is widest.</summary>
    public required Profile TrunkMiddle { get; init; }

    /// <summary>How far a breast stands out, how far from the middle it is, how wide it is and how far it reaches up and down.</summary>
    public required (float Out, float Aside, float Wide, float Up, float Down) Breast { get; init; }

    /// <summary>How thick an arm is. Less than zero is the shoulder inside the trunk.</summary>
    public required Profile Arm { get; init; }

    /// <summary>How thick a leg is.</summary>
    public required Profile Leg { get; init; }

    /// <summary>How thick the neck is to each side and from front to back.</summary>
    public required Vector2 Neck { get; init; }

    /// <summary>How large the hands are, where one is as large as those of a man.</summary>
    public required float Hands { get; init; }

    /// <summary>How long and how wide the feet are, where one is as large as those of a man.</summary>
    public required Vector2 Feet { get; init; }

    /// <summary>How far the head reaches to each side.</summary>
    public required Profile SkullWide { get; init; }

    /// <summary>How far in front of its axis the face is.</summary>
    public required Profile SkullFront { get; init; }

    /// <summary>How far in front of its axis it is where the head is widest.</summary>
    public required Profile SkullMiddle { get; init; }

    /// <summary>How far in front of its axis the back of the head is, which is the underside of the jaw near the chin.</summary>
    public required Profile SkullBack { get; init; }

    /// <summary>How far in front the axis of the head is.</summary>
    public required float SkullAxis { get; init; }

    /// <summary>How tall the head is from the chin to the crown.</summary>
    public required float HeadHeight { get; init; }

    /// <summary>Where the features of the face are.</summary>
    public required FaceMap Face { get; init; }
}
