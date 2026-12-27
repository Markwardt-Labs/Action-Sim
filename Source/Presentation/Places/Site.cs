namespace Markwardt.LingeringSky;

/// <summary>Where something is built: what shapes it is carved apart from the small things on it that nobody misses from far away.</summary>
/// <param name="Main">Carves what is always seen.</param>
/// <param name="Fine">Carves what is only seen from nearby.</param>
/// <param name="Soil">Gathers bare ground, seen from the scene.</param>
internal sealed record Site(Carver Main, Carver Fine, Facets Soil)
{
    /// <summary>Gets a site that adds to the same faces from a frame within this one.</summary>
    /// <param name="local">The frame, seen from this one.</param>
    /// <returns>The site.</returns>
    public Site In(Transform3D local)
        => new(Main.In(local), Fine.In(local), Soil);

    /// <summary>Gets a site that adds to the same faces from another place within this one.</summary>
    /// <param name="place">The place.</param>
    /// <param name="yaw">Which way it is turned.</param>
    /// <returns>The site.</returns>
    public Site In(Vector3 place, float yaw = 0)
        => new(Main.In(place, yaw), Fine.In(place, yaw), Soil);
}
