namespace Markwardt.LingeringSky;

/// <summary>How long a zone lasts, when it strikes and what else it does.</summary>
internal sealed record ZoneDefinition
{
    /// <summary>Which zone this is.</summary>
    public required ZoneKind Kind { get; init; }

    /// <summary>How many ticks it lasts.</summary>
    public required int Duration { get; init; }

    /// <summary>Whether it moves along with its owner.</summary>
    public bool FollowsOwner { get; init; }

    /// <summary>The tick of its first blow, counted from its start, or -1 when it deals none.</summary>
    public int FirstHit { get; init; } = -1;

    /// <summary>The ticks between its blows.</summary>
    public int Interval { get; init; } = 1;

    /// <summary>How many blows it deals.</summary>
    public int Count { get; init; } = 1;

    /// <summary>The blow. Its ball is centered on the zone.</summary>
    public HitDefinition? Hit { get; init; }

    /// <summary>Whether its blows reach everything above and below it, however high.</summary>
    public bool IsColumn { get; init; }

    /// <summary>The speed at which a wave runs outward, in meters per second.</summary>
    public float WaveSpeed { get; init; }

    /// <summary>How hard it draws enemies toward its middle, in meters per second.</summary>
    public float PullSpeed { get; init; }

    /// <summary>The range of its pull or its healing.</summary>
    public float Range { get; init; }

    /// <summary>The share of full health it restores to players in range.</summary>
    public float Heal { get; init; }
}
