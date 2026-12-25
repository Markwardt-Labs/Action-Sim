namespace Markwardt.ActionSim;

/// <summary>The kinds of thing the network carries. The numbers are sent.</summary>
internal enum EntityType
{
    /// <summary>Nothing.</summary>
    None,

    /// <summary>The state of the match.</summary>
    Match,

    /// <summary>A player.</summary>
    Player,

    /// <summary>An enemy.</summary>
    Enemy,

    /// <summary>A projectile.</summary>
    Projectile,

    /// <summary>A zone.</summary>
    Zone,

    /// <summary>An orb.</summary>
    Orb
}
