namespace Markwardt.LingeringSky;

/// <summary>A chimney, seen with the front of the house toward positive Z.</summary>
/// <param name="Kind">What it is like.</param>
/// <param name="X">Where it is along the front.</param>
/// <param name="Z">Where it is across the house.</param>
/// <param name="Size">How thick it is, where one is 70 centimeters.</param>
/// <param name="Tall">How far it stands above the ridge.</param>
internal sealed record Chimney(ChimneyKind Kind, float X, float Z = 0, float Size = 1, float Tall = 0.9f)
{
    /// <summary>Half its extent along X and Z.</summary>
    public Vector2 Half => Kind switch
    {
        ChimneyKind.Row => new Vector2(0.8f, 0.28f) * Size,
        ChimneyKind.Pipe => new Vector2(0.12f, 0.12f) * Size,
        ChimneyKind.Teapot => new Vector2(0.42f, 0.42f) * Size,
        ChimneyKind.Stack => new Vector2(0.42f, 0.62f) * Size,
        _ => new Vector2(0.35f, 0.35f) * Size
    };
}
