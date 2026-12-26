namespace Markwardt.ActionSim;

/// <summary>Gathers the places where one and the same shape stands many times over.</summary>
internal sealed class Crowd
{
    private readonly List<float> numbers = [];

    /// <summary>How many there are.</summary>
    public int Count => numbers.Count / 20;

    /// <summary>The places, colors and own numbers of all of them, the way the engine takes them.</summary>
    /// <returns>The numbers.</returns>
    public float[] Numbers()
        => [.. numbers];

    /// <summary>Adds one.</summary>
    /// <param name="place">Where it stands, how it is turned and how large it is.</param>
    /// <param name="tint">Its color.</param>
    /// <param name="own">Its own numbers, whose meaning depends on the paint.</param>
    public void Add(Transform3D place, Color tint, Vector4 own = default)
    {
        Basis basis = place.Basis;
        Vector3 origin = place.Origin;
        numbers.AddRange([basis.X.X, basis.Y.X, basis.Z.X, origin.X, basis.X.Y, basis.Y.Y, basis.Z.Y, origin.Y, basis.X.Z, basis.Y.Z, basis.Z.Z, origin.Z, tint.R, tint.G, tint.B, tint.A, own.X, own.Y, own.Z, own.W]);
    }
}
