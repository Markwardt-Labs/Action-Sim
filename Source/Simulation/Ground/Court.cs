namespace Markwardt.LingeringSky;

/// <summary>A round part of an arena that a bout is held on. Whoever fights on it cannot leave it.</summary>
/// <param name="Middle">Its middle, as X and Z.</param>
/// <param name="Radius">How far it reaches.</param>
internal sealed record Court(Vector2 Middle, float Radius)
{
    /// <summary>Its middle as a place on the floor.</summary>
    public Vector3 Center => new(Middle.X, 0, Middle.Y);

    /// <summary>Keeps a place inside.</summary>
    /// <param name="place">The place.</param>
    /// <param name="margin">How far from the edge it has to stay.</param>
    /// <returns>The nearest place inside.</returns>
    public Vector3 Keep(Vector3 place, float margin)
    {
        Vector3 flat = Heading.Flat(place) - Center;
        float least = Radius - margin;

        if (flat.LengthSquared() <= least * least)
        {
            return place;
        }

        flat = Center + (flat.Normalized() * least);
        return new Vector3(flat.X, place.Y, flat.Z);
    }
}
