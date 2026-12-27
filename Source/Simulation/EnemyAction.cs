namespace Markwardt.LingeringSky;

/// <summary>What an enemy is doing. The numbers are sent.</summary>
internal enum EnemyAction
{
    /// <summary>Entering, and not yet to be touched.</summary>
    Spawn,

    /// <summary>Moving about its target.</summary>
    Roam,

    /// <summary>Warning of an attack.</summary>
    Windup,

    /// <summary>Striking.</summary>
    Strike,

    /// <summary>Recovering from an attack.</summary>
    Recover,

    /// <summary>Reeling from a blow.</summary>
    Stagger,

    /// <summary>Thrown through the air.</summary>
    Launched,

    /// <summary>Lying on the ground.</summary>
    Down,

    /// <summary>Defeated and fading.</summary>
    Dying
}
