namespace Markwardt.LingeringSky;

/// <summary>The kinds of battle. The numbers are sent, so new ones go at the end.</summary>
internal enum BattleKind
{
    /// <summary>Everyone together against rounds of monsters.</summary>
    Rounds,

    /// <summary>Everyone against everyone.</summary>
    FreeForAll,

    /// <summary>Teams against each other.</summary>
    Teams,

    /// <summary>Bouts, until one is left.</summary>
    Tournament
}
