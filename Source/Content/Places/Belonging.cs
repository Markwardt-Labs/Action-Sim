namespace Markwardt.LingeringSky;

/// <summary>Something that stands at a house because of who lives there, seen with the front of the house toward positive Z.</summary>
/// <param name="Kind">What it is.</param>
/// <param name="X">Where it stands along the front, to the right.</param>
/// <param name="Z">Where it stands across, toward the lane.</param>
/// <param name="Turn">Which way it is turned: zero looks where the front does.</param>
/// <param name="Size">A factor on its size, or its length where the kind says so.</param>
/// <param name="Variant">A number that tells one of its kind from another.</param>
internal sealed record Belonging(FixtureKind Kind, float X, float Z, float Turn = 0, float Size = 1, int Variant = 0)
{
    /// <summary>How far above the floor of the house it stands, or null for on whatever is below it.</summary>
    public float? Up { get; init; }

    /// <summary>Whether it stands on the roof.</summary>
    public bool IsOnRoof { get; init; }
}
