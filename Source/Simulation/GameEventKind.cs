namespace Markwardt.LingeringSky;

/// <summary>What kind of thing happened.</summary>
internal enum GameEventKind
{
    /// <summary>Nothing.</summary>
    None,

    /// <summary>A blow landed. The value is the damage and the flags are those of the hit.</summary>
    Hit,

    /// <summary>A blow was guarded. The value is one when the guard was fresh.</summary>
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
    Used,

    /// <summary>Somebody fell into the water.</summary>
    Splashed,

    /// <summary>A fallen friend was helped up.</summary>
    Raised,

    /// <summary>A task of the story was done. The value is the objective.</summary>
    Finished,

    /// <summary>A player came by something to keep. The value is what, as a flag of <see cref="Kit"/>, or zero for food.</summary>
    Found,

    /// <summary>Somebody said something in passing. The value is the line, the flags say who.</summary>
    Barked,

    /// <summary>A prop was struck. The value is what is left of it.</summary>
    Struck,

    /// <summary>A sound of the story. The value is the sound.</summary>
    Sounded,

    /// <summary>A bout of tipping was won. The value is the points of the one who won it.</summary>
    Scored,

    /// <summary>A blow broke a guard and landed.</summary>
    GuardBroken
}
