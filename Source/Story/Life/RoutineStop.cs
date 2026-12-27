namespace Markwardt.LingeringSky;

/// <summary>A place where somebody spends a while on the round they make.</summary>
/// <param name="Place">Where.</param>
/// <param name="Seconds">For how long.</param>
internal sealed record RoutineStop(Vector3 Place, float Seconds)
{
    /// <summary>What they do there.</summary>
    public FolkGesture Habit { get; init; }

    /// <summary>What they do with their hands on the way there.</summary>
    public FolkGesture Gait { get; init; }

    /// <summary>Which way they look there, or null for the way they came.</summary>
    public float? Yaw { get; init; }

    /// <summary>The door behind the place, through which they are out of sight for that while, or null when they stay outside.</summary>
    public Vector3? Door { get; init; }

    /// <summary>Whom they talk with there, once both have come, or null for nobody.</summary>
    public Townsfolk? With { get; init; }

    /// <summary>Whether they have to be exactly there, as on a seat, instead of beside whatever may stand in the way.</summary>
    public bool IsExact { get; init; }
}
