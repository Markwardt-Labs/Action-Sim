namespace Markwardt.ActionSim;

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

    /// <summary>Whether beams show on its walls.</summary>
    public bool IsFramed { get; init; }

    /// <summary>Whether boards lap over each other on its walls.</summary>
    public bool IsLapped { get; init; }

    /// <summary>Whether dressed stones hold its corners.</summary>
    public bool HasQuoins { get; init; }
}
