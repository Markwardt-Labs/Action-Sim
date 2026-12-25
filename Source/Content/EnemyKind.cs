namespace Markwardt.ActionSim;

/// <summary>The kinds of enemy. The numbers are sent.</summary>
internal enum EnemyKind
{
    /// <summary>A training post that cannot be defeated.</summary>
    Dummy,

    /// <summary>A small, quick creature that swipes.</summary>
    Mote,

    /// <summary>An armored creature that thrusts and charges.</summary>
    Lancer,

    /// <summary>A floating creature that shoots from afar.</summary>
    Wisp,

    /// <summary>A huge creature whose front turns blows aside.</summary>
    Bulwark,

    /// <summary>The boss.</summary>
    Regent
}
