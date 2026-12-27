namespace Markwardt.LingeringSky;

/// <summary>A spell: what it costs and the ticks of its casting.</summary>
internal sealed record SpellDefinition
{
    /// <summary>Which spell this is.</summary>
    public required SpellId Id { get; init; }

    /// <summary>The name shown to players.</summary>
    public required string Name { get; init; }

    /// <summary>The magic it costs, or -1 for all that is left.</summary>
    public required int Cost { get; init; }

    /// <summary>The tick at which it takes effect, counted from the start of the casting.</summary>
    public required int Release { get; init; }

    /// <summary>How many ticks the casting takes.</summary>
    public required int Duration { get; init; }

    /// <summary>The first tick at which another action may take over.</summary>
    public required int Cancel { get; init; }

    /// <summary>The zone it leaves, if any.</summary>
    public ZoneKind? Zone { get; init; }

    /// <summary>The projectile it lets fly, if any.</summary>
    public ProjectileKind? Projectile { get; init; }

    /// <summary>Whether the zone appears at the target rather than at the caster.</summary>
    public bool AtTarget { get; init; }

    /// <summary>How far ahead of the caster it takes effect when there is no target.</summary>
    public float Ahead { get; init; }
}
