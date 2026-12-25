namespace Markwardt.ActionSim;

/// <summary>What kind of thing happened.</summary>
internal enum GameEventKind
{
    /// <summary>Nothing.</summary>
    None,

    /// <summary>A blow landed. The value is the damage and the flags are those of the hit.</summary>
    Hit,

    /// <summary>A blow was guarded.</summary>
    Guarded,

    /// <summary>A blow glanced off armor.</summary>
    Deflected,

    /// <summary>A blow passed through someone who could not be touched.</summary>
    Evaded,

    /// <summary>An enemy was defeated. The value is its kind.</summary>
    Defeated,

    /// <summary>A player fell.</summary>
    Downed,

    /// <summary>A player got back up.</summary>
    Revived,

    /// <summary>A spell was released. The value is the spell.</summary>
    Cast,

    /// <summary>A reaction command began. The value is the reaction.</summary>
    Reacted,

    /// <summary>A player changed form. The value is the form.</summary>
    Transformed,

    /// <summary>A projectile was sent back.</summary>
    Reflected,

    /// <summary>An enemy entered. The value is its kind.</summary>
    Spawned,

    /// <summary>A player joined. The text is the name.</summary>
    Joined,

    /// <summary>A player left. The text is the name.</summary>
    Left,

    /// <summary>A heavy body struck the ground.</summary>
    Quake,

    /// <summary>Health was restored. The value is the amount.</summary>
    Healed,

    /// <summary>A boss broke free of a combo.</summary>
    Revenge,

    /// <summary>An item was used. The value is the command.</summary>
    Used
}
