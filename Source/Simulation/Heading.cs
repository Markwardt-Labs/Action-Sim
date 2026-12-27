namespace Markwardt.LingeringSky;

/// <summary>Conversions between yaw angles and horizontal directions, with yaw zero looking along positive Z, the way the models face.</summary>
internal static class Heading
{
    /// <summary>Gets the horizontal direction a yaw looks along.</summary>
    /// <param name="yaw">The yaw in radians.</param>
    /// <returns>A unit vector.</returns>
    public static Vector3 Forward(float yaw)
        => new(MathF.Sin(yaw), 0, MathF.Cos(yaw));

    /// <summary>Gets the horizontal direction to the right of a yaw.</summary>
    /// <param name="yaw">The yaw in radians.</param>
    /// <returns>A unit vector.</returns>
    public static Vector3 Right(float yaw)
        => new(-MathF.Cos(yaw), 0, MathF.Sin(yaw));

    /// <summary>Gets the yaw that looks along a direction.</summary>
    /// <param name="direction">The direction, whose vertical part is ignored.</param>
    /// <returns>The yaw in radians.</returns>
    public static float Of(Vector3 direction)
        => MathF.Atan2(direction.X, direction.Z);

    /// <summary>Wraps an angle to between minus and plus pi.</summary>
    /// <param name="angle">The angle in radians.</param>
    /// <returns>The equivalent angle.</returns>
    public static float Wrap(float angle)
        => angle - (MathF.Tau * MathF.Round(angle / MathF.Tau));

    /// <summary>Turns an angle toward another the short way round.</summary>
    /// <param name="from">The starting angle.</param>
    /// <param name="to">The wanted angle.</param>
    /// <param name="step">The largest change in radians.</param>
    /// <returns>The new angle.</returns>
    public static float Turn(float from, float to, float step)
        => Wrap(from + Math.Clamp(Wrap(to - from), -step, step));

    /// <summary>Drops the vertical part of a vector.</summary>
    /// <param name="vector">The vector.</param>
    /// <returns>The horizontal part.</returns>
    public static Vector3 Flat(Vector3 vector)
        => new(vector.X, 0, vector.Z);

    /// <summary>Gets the horizontal distance between two points.</summary>
    /// <param name="from">The first point.</param>
    /// <param name="to">The second point.</param>
    /// <returns>The distance in meters.</returns>
    public static float FlatDistance(Vector3 from, Vector3 to)
        => Flat(to - from).Length();

    /// <summary>Gets the horizontal unit direction from one point to another.</summary>
    /// <param name="from">The first point.</param>
    /// <param name="to">The second point.</param>
    /// <param name="fallback">The direction to use when the points lie above each other.</param>
    /// <returns>A unit vector.</returns>
    public static Vector3 Toward(Vector3 from, Vector3 to, Vector3 fallback)
    {
        Vector3 flat = Flat(to - from);
        return flat.LengthSquared() > 0.000001f ? flat.Normalized() : fallback;
    }
}
