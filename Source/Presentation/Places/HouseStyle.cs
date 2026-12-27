namespace Markwardt.LingeringSky;

/// <summary>What sets one house apart from the next, drawn from its seed.</summary>
internal sealed record HouseStyle
{
    /// <summary>What its walls are covered with.</summary>
    public required Brush Wall { get; init; }

    /// <summary>What the lowest part of its walls is covered with.</summary>
    public required Brush Plinth { get; init; }

    /// <summary>What its beams are made of.</summary>
    public required Brush Beam { get; init; }

    /// <summary>What its roof is laid with.</summary>
    public required Brush Roof { get; init; }

    /// <summary>The color of its shutters.</summary>
    public required Color Shutter { get; init; }

    /// <summary>The color of its door.</summary>
    public required Color Door { get; init; }

    /// <summary>What its roof is covered with.</summary>
    public RoofCover Cover { get; init; }

    /// <summary>How much smaller than usual the picture on its walls is, across and along.</summary>
    public Vector2 Grain { get; init; } = Vector2.One;

    /// <summary>Whether its door is round at the top.</summary>
    public bool HasRoundDoor { get; init; }

    /// <summary>Whether its shutters are closed.</summary>
    public bool IsShut { get; init; }

    /// <summary>The color of its curtains, or null where none can be seen.</summary>
    public Color? Curtain { get; init; }

    /// <summary>Whether beams show on its walls.</summary>
    public bool IsFramed { get; init; }

    /// <summary>Whether boards lap over each other on its walls.</summary>
    public bool IsLapped { get; init; }

    /// <summary>Whether dressed stones hold its corners.</summary>
    public bool HasQuoins { get; init; }
}
