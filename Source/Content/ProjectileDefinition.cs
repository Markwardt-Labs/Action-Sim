namespace Markwardt.LingeringSky;

/// <summary>How a projectile flies and what it does on contact.</summary>
internal sealed record ProjectileDefinition
{
    /// <summary>Which projectile this is.</summary>
    public required ProjectileKind Kind { get; init; }

    /// <summary>Its speed in meters per second.</summary>
    public required float Speed { get; init; }

    /// <summary>How fast it turns toward its target, in radians per second.</summary>
    public float TurnRate { get; init; }

    /// <summary>How many ticks it lives.</summary>
    public required int Lifetime { get; init; }

    /// <summary>How many victims it passes through before it ends.</summary>
    public int Pierce { get; init; }

    /// <summary>Whether a guard sends it back.</summary>
    public bool IsReflectable { get; init; }

    /// <summary>The blow it deals. Its ball is centered on the projectile.</summary>
    public required HitDefinition Hit { get; init; }
}
