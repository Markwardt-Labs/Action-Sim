namespace Markwardt.LingeringSky;

/// <summary>
/// Something a surface can be wrapped around: a part of the body, a lock of hair, a tail of cloth. It tells where its surface is at
/// a place along it and around it, and which bones that place follows.
/// </summary>
/// <param name="surface">Gets the place on the surface along the limb, around it (as a share of a whole turn) and moved outward by a distance.</param>
/// <param name="binding">Gets the bones followed along the limb and around it.</param>
internal sealed class Limb(Func<float, float, float, Vector3> surface, Func<float, float, Bind> binding)
{
    /// <summary>Makes a limb around a path.</summary>
    /// <param name="center">Gets the middle of the path at a share of its length.</param>
    /// <param name="radius">Gets how thick it is there.</param>
    /// <param name="binding">Gets the bones followed there.</param>
    /// <param name="ridge">Roughly where the first place around it faces, across the path.</param>
    /// <param name="flat">How thick it is toward the ridge, compared with across it.</param>
    /// <returns>The limb, which starts its way around at the ridge.</returns>
    public static Limb Path(Func<float, Vector3> center, Func<float, float> radius, Func<float, Bind> binding, Vector3 ridge, float flat = 1)
        => new(
            (along, turn, ease) =>
            {
                Vector3 heading = (center(Math.Min(along + 0.01f, 1.01f)) - center(Math.Max(along - 0.01f, -0.01f))).Normalized();
                Vector3 side = heading.Cross(ridge);
                side = side.LengthSquared() < 0.0001f ? heading.Cross(Vector3.Right).Normalized() : side.Normalized();
                Vector3 outward = side.Cross(heading);
                float angle = turn * MathF.Tau;
                float size = radius(along);
                return center(along) + (outward * MathF.Cos(angle) * ((size * flat) + ease)) + (side * MathF.Sin(angle) * (size + ease));
            },
            (along, _) => binding(along));

    /// <summary>Gets a place on the surface.</summary>
    /// <param name="along">Where along the limb.</param>
    /// <param name="turn">Where around it, as a share of a whole turn.</param>
    /// <param name="ease">How far outward of the surface.</param>
    /// <returns>The place, where the body stands at rest.</returns>
    public Vector3 At(float along, float turn, float ease = 0)
        => surface(along, turn, ease);

    /// <summary>Gets the bones a place on the surface follows.</summary>
    /// <param name="along">Where along the limb.</param>
    /// <param name="turn">Where around it, as a share of a whole turn.</param>
    /// <returns>The binding.</returns>
    public Bind Bind(float along, float turn)
        => binding(along, turn);
}
