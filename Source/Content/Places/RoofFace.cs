namespace Markwardt.LingeringSky;

/// <summary>One flat side of a roof.</summary>
/// <param name="Corners">Its corners in order, as X and Z of the roof.</param>
/// <param name="Slope">How much it rises along X, its height over the middle of the roof, and how much it rises along Z.</param>
internal sealed record RoofFace(IReadOnlyList<Vector2> Corners, Vector3 Slope)
{
    /// <summary>Which way is out of it.</summary>
    public Vector3 Away => new Vector3(-Slope.X, 1, -Slope.Z).Normalized();

    /// <summary>Gets its height over a place.</summary>
    /// <param name="place">The place as X and Z of the roof.</param>
    /// <returns>The height above the foot of the roof.</returns>
    public float At(Vector2 place)
        => (Slope.X * place.X) + Slope.Y + (Slope.Z * place.Y);
}
