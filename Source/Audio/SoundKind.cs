namespace Markwardt.ActionSim;

/// <summary>The sounds of the game.</summary>
internal enum SoundKind
{
    /// <summary>A blade through the air.</summary>
    Swing,

    /// <summary>A heavy blade through the air.</summary>
    HeavySwing,

    /// <summary>A blow that lands.</summary>
    Hit,

    /// <summary>A finishing blow that lands.</summary>
    HeavyHit,

    /// <summary>A blow that is guarded.</summary>
    Guard,

    /// <summary>A blow that glances off armor.</summary>
    Deflect,

    /// <summary>A dodge or a slide.</summary>
    Whoosh,

    /// <summary>A jump.</summary>
    Jump,

    /// <summary>Fire.</summary>
    Fire,

    /// <summary>Ice.</summary>
    Ice,

    /// <summary>Lightning.</summary>
    Thunder,

    /// <summary>Healing.</summary>
    Heal,

    /// <summary>A whirlpool.</summary>
    Vortex,

    /// <summary>A barrier.</summary>
    Mirror,

    /// <summary>A shot of light.</summary>
    Shot,

    /// <summary>A change of form.</summary>
    Transform,

    /// <summary>An orb taken.</summary>
    Orb,

    /// <summary>A monster defeated.</summary>
    Defeat,

    /// <summary>A player falling.</summary>
    Fall,

    /// <summary>A player getting back up.</summary>
    Revive,

    /// <summary>A monster entering.</summary>
    Spawn,

    /// <summary>A heavy body striking the ground.</summary>
    Quake,

    /// <summary>A boss breaking free.</summary>
    Roar,

    /// <summary>A reaction command.</summary>
    Reaction,

    /// <summary>The cursor of a menu moving.</summary>
    MenuMove,

    /// <summary>A choice confirmed.</summary>
    MenuConfirm,

    /// <summary>A choice that cannot be made.</summary>
    MenuDeny,

    /// <summary>A round beginning.</summary>
    RoundStart,

    /// <summary>A round cleared.</summary>
    RoundClear
}
