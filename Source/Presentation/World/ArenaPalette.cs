namespace Markwardt.LingeringSky;

/// <summary>What the stones, the metal and the lights of an arena are colored like, so that each is known at a glance.</summary>
/// <param name="Stone">The wall, the posts and the towers.</param>
/// <param name="Crystal">The crystals and the light they give.</param>
/// <param name="First">The most common stone of the floor.</param>
/// <param name="Second">Another stone of the floor.</param>
/// <param name="Third">The rarest stone of the floor.</param>
/// <param name="Slab">The slab in the middle.</param>
/// <param name="Bloom">The crowns of the trees.</param>
internal sealed record ArenaPalette(Color Stone, Color Crystal, Color First, Color Second, Color Third, Color Slab, Color Bloom)
{
    /// <summary>Gets the colors of an arena.</summary>
    /// <param name="scene">The arena.</param>
    /// <returns>Its colors.</returns>
    public static ArenaPalette Of(SceneId scene)
        => scene switch
        {
            SceneId.Forecourt => new(new Color(0.62f, 0.66f, 0.74f), new Color(1, 0.5f, 0.62f), new Color(0.62f, 0.68f, 0.74f), new Color(0.5f, 0.6f, 0.68f), new Color(0.72f, 0.62f, 0.66f), new Color(0.38f, 0.34f, 0.54f), new Color(0.98f, 0.72f, 0.5f)),
            SceneId.GreatCourt => new(new Color(0.84f, 0.76f, 0.62f), new Color(0.66f, 0.56f, 1), new Color(0.82f, 0.72f, 0.54f), new Color(0.72f, 0.6f, 0.5f), new Color(0.62f, 0.62f, 0.66f), new Color(0.32f, 0.36f, 0.58f), new Color(0.72f, 0.6f, 0.95f)),
            _ => new(new Color(0.72f, 0.64f, 0.6f), new Color(0.34f, 0.9f, 0.88f), new Color(0.74f, 0.63f, 0.52f), new Color(0.64f, 0.56f, 0.6f), new Color(0.5f, 0.53f, 0.66f), new Color(0.42f, 0.44f, 0.6f), new Color(0.9f, 0.55f, 0.62f))
        };
}
