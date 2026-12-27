namespace Markwardt.LingeringSky;

/// <summary>Every spell.</summary>
internal sealed class SpellBook
{
    /// <summary>All spells, in the order of the menu.</summary>
    public IReadOnlyList<SpellDefinition> All { get; } =
    [
        new() { Id = SpellId.Flare, Name = "Flare", Cost = 12, Release = 8, Duration = 30, Cancel = 18, Zone = ZoneKind.FlareRing },
        new() { Id = SpellId.Frost, Name = "Frost", Cost = 14, Release = 9, Duration = 30, Cancel = 18, Projectile = ProjectileKind.FrostShard },
        new() { Id = SpellId.Volt, Name = "Volt", Cost = 18, Release = 10, Duration = 34, Cancel = 22, Zone = ZoneKind.VoltStorm, AtTarget = true, Ahead = 5 },
        new() { Id = SpellId.Mend, Name = "Mend", Cost = -1, Release = 16, Duration = 44, Cancel = 34, Zone = ZoneKind.MendBloom },
        new() { Id = SpellId.Pull, Name = "Pull", Cost = 28, Release = 12, Duration = 36, Cancel = 24, Zone = ZoneKind.PullVortex, Ahead = 3.5f },
        new() { Id = SpellId.Mirror, Name = "Mirror", Cost = 10, Release = 2, Duration = 34, Cancel = 26, Zone = ZoneKind.MirrorDome }
    ];

    /// <summary>Gets a spell.</summary>
    /// <param name="id">Which spell.</param>
    /// <returns>The spell.</returns>
    /// <exception cref="KeyNotFoundException">There is no such spell.</exception>
    public SpellDefinition this[SpellId id] => Find(id) ?? throw new KeyNotFoundException($"There is no spell '{id}'.");

    /// <summary>Looks for a spell.</summary>
    /// <param name="id">Which spell, which may be a number off the network.</param>
    /// <returns>The spell, or null when there is none.</returns>
    public SpellDefinition? Find(SpellId id)
        => (int)id >= 1 && (int)id <= All.Count ? All[(int)id - 1] : null;
}
