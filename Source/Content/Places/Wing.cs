namespace Markwardt.LingeringSky;

/// <summary>Something built onto a house, seen with the front of the house toward positive Z and the floor behind its door at zero.</summary>
/// <param name="Kind">What it is.</param>
/// <param name="Middle">Its middle, as X and Z.</param>
/// <param name="Half">Half its extent along its own X, which its ridge follows, and along its own Z.</param>
internal sealed record Wing(WingKind Kind, Vector2 Middle, Vector2 Half)
{
    /// <summary>How many quarters it is turned to the left: its front looks along that of the house for zero and to the right for one.</summary>
    public int Quarter { get; init; }

    /// <summary>The height it begins at, or zero for the ground.</summary>
    public float Bottom { get; init; }

    /// <summary>How tall its walls or posts are.</summary>
    public float Tall { get; init; } = 2.2f;

    /// <summary>The shape of its roof.</summary>
    public RoofShape Roof { get; init; }

    /// <summary>How far its ridge is above its eaves.</summary>
    public float Pitch { get; init; } = 1.2f;

    /// <summary>What its roof is covered with, or null for the same as the house.</summary>
    public RoofCover? Cover { get; init; }

    /// <summary>What its walls are made of, or null for the same as those of the house.</summary>
    public WallKind? Walls { get; init; }

    /// <summary>The color of its walls, or null for that of the house.</summary>
    public Color? Tint { get; init; }

    /// <summary>How far its roof reaches beyond its walls.</summary>
    public float Overhang { get; init; } = 0.22f;

    /// <summary>Whether its walls have windows where nothing is in the way.</summary>
    public bool HasWindows { get; init; } = true;
}
