namespace Markwardt.LingeringSky;

/// <summary>A place on the ground that somebody can stand on, as <see cref="Footways"/> has found it.</summary>
/// <param name="place">The place.</param>
/// <param name="isPaved">Whether it is on a lane, a square or a walk, where people rather go than over the grass.</param>
internal sealed class FootwayCell(Vector3 place, bool isPaved)
{
    /// <summary>The place.</summary>
    public Vector3 Place => place;

    /// <summary>Whether it is on a lane, a square or a walk, where people rather go than over the grass.</summary>
    public bool IsPaved => isPaved;

    /// <summary>The places one gets to from here with a single step, or null while nobody has looked yet.</summary>
    public IReadOnlyList<FootwayCell>? Ways { get; set; }
}
