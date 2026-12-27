namespace Markwardt.LingeringSky;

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
    Orb,

    /// <summary>The state of the story.</summary>
    Story,

    /// <summary>One of the townsfolk.</summary>
    Folk,

    /// <summary>A thing that can be used, carried, struck or watched.</summary>
    Prop,

    /// <summary>A bout of a tournament.</summary>
    Bout
}
