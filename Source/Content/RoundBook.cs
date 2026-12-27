namespace Markwardt.LingeringSky;

/// <summary>The rounds of monsters, in order.</summary>
internal sealed class RoundBook
{
    /// <summary>All rounds.</summary>
    public IReadOnlyList<RoundDefinition> All { get; } =
    [
        new("First Light", 4, [EnemyKind.Mote]),
        new("Lances at Dawn", 6, [EnemyKind.Mote, EnemyKind.Lancer]),
        new("Will-o'-Wisps", 8, [EnemyKind.Mote, EnemyKind.Lancer, EnemyKind.Wisp]),
        new("The Wall", 10, [EnemyKind.Mote, EnemyKind.Lancer, EnemyKind.Wisp, EnemyKind.Bulwark]),
        new("Onslaught", 12, [EnemyKind.Mote, EnemyKind.Lancer, EnemyKind.Wisp, EnemyKind.Bulwark], 3),
        new("The Hollow Regent", 4, [EnemyKind.Wisp, EnemyKind.Mote], 1, EnemyKind.Regent)
    ];
}
