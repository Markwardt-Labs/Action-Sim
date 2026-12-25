namespace Markwardt.ActionSim;

/// <summary>A player's move as a record of ticks: when it strikes, how it carries the player, and when something else may follow.</summary>
internal sealed record MoveDefinition
{
    /// <summary>Which move this is.</summary>
    public required MoveId Id { get; init; }

    /// <summary>The name shown to players.</summary>
    public required string Name { get; init; }

    /// <summary>How many ticks it takes.</summary>
    public required int Duration { get; init; }

    /// <summary>The first tick at which another action may take over.</summary>
    public required int Cancel { get; init; }

    /// <summary>When and how it strikes.</summary>
    public IReadOnlyList<HitDefinition> Hits { get; init; } = [];

    /// <summary>What it lets fly.</summary>
    public IReadOnlyList<ShotDefinition> Shots { get; init; } = [];

    /// <summary>Whether it is done in the air, where the player hangs for its length.</summary>
    public bool IsAerial { get; init; }

    /// <summary>Whether the player keeps walking and falling as usual while it runs.</summary>
    public bool IsMobile { get; init; }

    /// <summary>Whether it ends a combo.</summary>
    public bool IsFinisher { get; init; }

    /// <summary>Whether it passes through bodies.</summary>
    public bool PassesBodies { get; init; }

    /// <summary>How many ticks from its start nothing touches the player.</summary>
    public int SafeTicks { get; init; }

    /// <summary>The first tick of the approach to the target.</summary>
    public int LungeStart { get; init; }

    /// <summary>The tick the approach ends at.</summary>
    public int LungeEnd { get; init; }

    /// <summary>The fastest approach in meters per second.</summary>
    public float LungeSpeed { get; init; }

    /// <summary>The distance from the target's surface the approach aims for.</summary>
    public float Reach { get; init; } = 1.15f;

    /// <summary>How far beyond the target the approach aims, for moves that end behind it.</summary>
    public float Behind { get; init; }

    /// <summary>The forward speed of the approach when there is no target.</summary>
    public float Advance { get; init; }

    /// <summary>Whether the approach also seeks the height of the target.</summary>
    public bool TracksHeight { get; init; }

    /// <summary>The tick at which the player is thrown upward, or -1.</summary>
    public int RiseTick { get; init; } = -1;

    /// <summary>The upward speed given at <see cref="RiseTick"/>.</summary>
    public float RiseSpeed { get; init; }

    /// <summary>The tick from which the player no longer turns toward the target.</summary>
    public int TurnEnd { get; init; } = 8;
}
