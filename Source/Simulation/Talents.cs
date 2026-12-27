namespace Markwardt.LingeringSky;

/// <summary>What a hero can do beyond what everyone can: run, jump, swing, block, step aside and eat.</summary>
[Flags]
internal enum Talents
{
    /// <summary>Nothing beyond that, which is how everyone in Lullmere starts.</summary>
    None = 0,

    /// <summary>A second jump in the air.</summary>
    AirJump = 1,

    /// <summary>Gliding down with the jump button held.</summary>
    Glide = 2,

    /// <summary>A slide through the air.</summary>
    AirSlide = 4,

    /// <summary>A counter after a block.</summary>
    Counter = 8,

    /// <summary>Reaction commands.</summary>
    Reactions = 16,

    /// <summary>Spells.</summary>
    Magic = 32,

    /// <summary>Forms.</summary>
    Forms = 64,

    /// <summary>Catching oneself when thrown through the air.</summary>
    Recover = 128,

    /// <summary>Striking back when thrown through the air.</summary>
    Retaliate = 256,

    /// <summary>A roll in place of the side step, which carries further and is safe throughout.</summary>
    Roll = 512,

    /// <summary>A cut that answers a block.</summary>
    Riposte = 1024,

    /// <summary>Springing up from a fall with a blow.</summary>
    SpringUp = 2048,

    /// <summary>Everything a hero of battle mode can do.</summary>
    Battle = AirJump | Glide | AirSlide | Counter | Reactions | Magic | Forms | Recover | Retaliate
}
