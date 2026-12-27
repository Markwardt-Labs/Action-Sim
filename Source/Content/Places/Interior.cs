namespace Markwardt.LingeringSky;

/// <summary>The room behind a door that stands open: what it is lined with, where its windows are, and everything that hangs and stands in it.</summary>
internal sealed record Interior
{
    /// <summary>What its walls are covered with.</summary>
    public Lining Lining { get; init; }

    /// <summary>The color of its walls.</summary>
    public required Color Wall { get; init; }

    /// <summary>The color of the panels along the lower part of its walls, or null where there are none.</summary>
    public Color? Panel { get; init; }

    /// <summary>The color of its rails, frames and moldings.</summary>
    public required Color Trim { get; init; }

    /// <summary>The color of its floor.</summary>
    public required Color Floor { get; init; }

    /// <summary>Whether its floor is of flagstones instead of boards.</summary>
    public bool IsFlagged { get; init; }

    /// <summary>The color of the boards of its ceiling.</summary>
    public required Color Ceiling { get; init; }

    /// <summary>The color of the curtains at its windows, or null for none.</summary>
    public Color? Curtain { get; init; }

    /// <summary>Whether its lamps have shades of enamel instead of being plain lanterns.</summary>
    public bool HasShades { get; init; }

    /// <summary>Where its lamps hang, as X to the right and Z toward whoever comes in.</summary>
    public required IReadOnlyList<Vector2> Lamps { get; init; }

    /// <summary>Its windows.</summary>
    public IReadOnlyList<Opening> Windows { get; init; } = [];

    /// <summary>What hangs on its walls, seen from inside.</summary>
    public IReadOnlyList<Trinket> Hangings { get; init; } = [];

    /// <summary>What stands in it or hangs from its ceiling.</summary>
    public IReadOnlyList<Furnishing> Things { get; init; } = [];
}
