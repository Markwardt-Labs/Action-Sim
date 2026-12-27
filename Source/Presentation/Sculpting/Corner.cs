namespace Markwardt.LingeringSky;

/// <summary>A corner of the surface of a body, which faces can share.</summary>
/// <param name="At">Where it is while the body stands at rest.</param>
/// <param name="Bind">The bones it follows.</param>
/// <param name="Sheet">The sheet its faces are painted on.</param>
/// <param name="Spot">Where on that sheet it is, from zero to one both across and along.</param>
internal readonly record struct Corner(Vector3 At, Bind Bind, Sheet Sheet, Vector2 Spot)
{
    /// <summary>How much light the shape gives it, or takes from it when less than zero, on top of what is painted.</summary>
    public float Light { get; init; }

    /// <summary>Where it is on the picture of the face laid over the paint, which shows nothing at the origin.</summary>
    public Vector2 Feature { get; init; }

    /// <summary>Which way the surface is lit as facing here, or null for the way its faces lie.</summary>
    public Vector3? Facing { get; init; }

    /// <summary>The number of a corner in the same place on the other side of a seam, with which it is lit as one, or null for none.</summary>
    public int? Twin { get; init; }
}
