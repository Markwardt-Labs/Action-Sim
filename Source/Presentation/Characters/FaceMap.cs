namespace Markwardt.LingeringSky;

/// <summary>
/// Where the features of a face are on the head, and how the picture of the face is laid onto it: straight from the front, the way a
/// face is drawn. Heights are in meters above the point of the chin.
/// </summary>
internal sealed record FaceMap
{
    /// <summary>How high the point of the chin is above the ground.</summary>
    public required float Chin { get; init; }

    /// <summary>How far each eye is from the middle of the face, and how high.</summary>
    public required Vector2 Eye { get; init; }

    /// <summary>How high the tip of the nose is.</summary>
    public required float Nose { get; init; }

    /// <summary>How high the nose begins between the eyes.</summary>
    public required float Bridge { get; init; }

    /// <summary>How far the tip of the nose stands out.</summary>
    public required float NoseReach { get; init; }

    /// <summary>How far the nose reaches to each side at its wings.</summary>
    public required float NoseWide { get; init; }

    /// <summary>How high the line between the lips is.</summary>
    public required float Mouth { get; init; }

    /// <summary>How wide and how tall the part of the head is that the picture covers.</summary>
    public float Span => 0.21f;

    /// <summary>How high the upper edge of the picture is.</summary>
    public float Top => 0.2f;

    /// <summary>Gets where a place on the head is on the picture.</summary>
    /// <param name="at">The place, where the body stands at rest.</param>
    /// <param name="isFront">Whether the place is on the front half of the head. The back half is sent below the picture, which shows nothing there.</param>
    /// <returns>The coordinates on the picture.</returns>
    public Vector2 Coord(Vector3 at, bool isFront)
        => new(0.5f + (at.X / Span), ((Chin + Top - at.Y) / Span) + (isFront ? 0 : 2));
}
