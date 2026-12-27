namespace Markwardt.LingeringSky;

/// <summary>A stretch of a place that a fight is held in. While it stands, nobody gets out of it.</summary>
/// <param name="Name">What the stretch is called, for tests and logs.</param>
/// <param name="Middle">Its middle, as X and Z.</param>
/// <param name="Half">Half its extent along its own X and Z.</param>
/// <param name="Yaw">Which way it is turned.</param>
internal sealed record Fence(string Name, Vector2 Middle, Vector2 Half, float Yaw)
{
    private readonly Vector2 across = new(MathF.Cos(Yaw), -MathF.Sin(Yaw));
    private readonly Vector2 along = new(MathF.Sin(Yaw), MathF.Cos(Yaw));

    /// <summary>Keeps a place inside.</summary>
    /// <param name="place">The place.</param>
    /// <param name="margin">How far from the edge it has to stay.</param>
    /// <returns>The nearest place inside.</returns>
    public Vector3 Keep(Vector3 place, float margin)
    {
        Vector2 from = new Vector2(place.X, place.Z) - Middle;
        Vector2 local = new(from.Dot(across), from.Dot(along));
        Vector2 kept = new(Math.Clamp(local.X, margin - Half.X, Half.X - margin), Math.Clamp(local.Y, margin - Half.Y, Half.Y - margin));

        if (kept == local)
        {
            return place;
        }

        Vector2 back = Middle + (across * kept.X) + (along * kept.Y);
        return new Vector3(back.X, place.Y, back.Y);
    }

    /// <summary>Tells whether a place lies inside.</summary>
    /// <param name="place">The place.</param>
    /// <returns>Whether it does.</returns>
    public bool Holds(Vector3 place)
    {
        Vector2 from = new Vector2(place.X, place.Z) - Middle;
        return MathF.Abs(from.Dot(across)) <= Half.X && MathF.Abs(from.Dot(along)) <= Half.Y;
    }

    /// <summary>Gets a place inside from shares of its extent.</summary>
    /// <param name="x">Along its own X, from minus one to one.</param>
    /// <param name="z">Along its own Z, from minus one to one.</param>
    /// <returns>The place, as X and Z.</returns>
    public Vector2 At(float x, float z)
        => Middle + (across * Half.X * x) + (along * Half.Y * z);
}
