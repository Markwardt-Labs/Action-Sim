namespace Markwardt.LingeringSky;

/// <summary>Something that stands or hangs in a room. It is measured from a wall, so that it cannot come away from it when a room is larger or smaller.</summary>
/// <param name="Kind">What it is.</param>
/// <param name="Side">Which wall it has at its back: zero for the front, one for the right, two for the back, three for the left.</param>
/// <param name="X">How far its middle is to the right of the middle of the wall, seen by whoever looks at that wall.</param>
/// <param name="Off">How far its middle is from the wall.</param>
/// <param name="Size">A factor on its size, or its length where the kind says so.</param>
/// <param name="Variant">A number that tells one of its kind from another.</param>
internal sealed record Furnishing(FixtureKind Kind, int Side, float X, float Off, float Size = 1, int Variant = 0)
{
    /// <summary>How far above the floor it is.</summary>
    public float Up { get; init; }

    /// <summary>How far it is turned out of looking straight away from the wall.</summary>
    public float Turn { get; init; }

    /// <summary>Whether it hangs from the ceiling.</summary>
    public bool IsHung { get; init; }
}
