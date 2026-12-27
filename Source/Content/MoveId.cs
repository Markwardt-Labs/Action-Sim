namespace Markwardt.LingeringSky;

/// <summary>The moves a player can perform. The numbers are sent, so new ones go at the end.</summary>
internal enum MoveId
{
    /// <summary>No move.</summary>
    None,

    /// <summary>First ground slash.</summary>
    Slash1,

    /// <summary>Second ground slash.</summary>
    Slash2,

    /// <summary>Third ground slash.</summary>
    Slash3,

    /// <summary>Ground finisher against one enemy.</summary>
    BreakFinish,

    /// <summary>Ground finisher when surrounded.</summary>
    NovaFinish,

    /// <summary>Dash to a far enemy.</summary>
    Rush,

    /// <summary>Leap at an enemy in the air.</summary>
    Rising,

    /// <summary>Uppercut that launches.</summary>
    Launch,

    /// <summary>First air slash.</summary>
    Air1,

    /// <summary>Second air slash.</summary>
    Air2,

    /// <summary>Third air slash.</summary>
    Air3,

    /// <summary>Air finisher that slams down.</summary>
    AirFinish,

    /// <summary>Spinning dash to a far enemy in the air.</summary>
    AirDash,

    /// <summary>Wide sweep in the air.</summary>
    AirSweep,

    /// <summary>Counter after a guard.</summary>
    Counter,

    /// <summary>Strike back while thrown through the air.</summary>
    Retaliate,

    /// <summary>First Ember strike.</summary>
    Twin1,

    /// <summary>Second Ember strike.</summary>
    Twin2,

    /// <summary>Third Ember strike.</summary>
    Twin3,

    /// <summary>Fourth Ember strike.</summary>
    Twin4,

    /// <summary>Fifth Ember strike.</summary>
    Twin5,

    /// <summary>Ember ground finisher.</summary>
    BlazeFinish,

    /// <summary>First Ember air strike.</summary>
    TwinAir1,

    /// <summary>Second Ember air strike.</summary>
    TwinAir2,

    /// <summary>Third Ember air strike.</summary>
    TwinAir3,

    /// <summary>Fourth Ember air strike.</summary>
    TwinAir4,

    /// <summary>Ember air finisher.</summary>
    MeteorFinish,

    /// <summary>First Tide shot.</summary>
    Shot1,

    /// <summary>Second Tide shot.</summary>
    Shot2,

    /// <summary>Third Tide shot.</summary>
    Shot3,

    /// <summary>Tide finisher.</summary>
    TideFinish,

    /// <summary>Reaction: leap over a charging lancer and strike its back.</summary>
    Vault,

    /// <summary>Reaction: throw a bulwark into the air.</summary>
    Topple,

    /// <summary>Reaction: send projectiles back.</summary>
    Rebound,

    /// <summary>Reaction: meet the regent's dash blade to blade.</summary>
    Clash,

    /// <summary>First cut of the reed knife.</summary>
    Knife1,

    /// <summary>Second cut of the reed knife.</summary>
    Knife2,

    /// <summary>Last cut of the reed knife.</summary>
    Knife3,

    /// <summary>The one cut of the reed knife in the air.</summary>
    KnifeAir,

    /// <summary>Thrust of the punt pole.</summary>
    Pole1,

    /// <summary>Sweep of the punt pole.</summary>
    Pole2,

    /// <summary>The long lunge of the punt pole.</summary>
    PoleLunge,

    /// <summary>The one thrust of the punt pole in the air.</summary>
    PoleAir,

    /// <summary>Swing of the boat mallet.</summary>
    Mallet1,

    /// <summary>Backswing of the boat mallet, which ends its short combo.</summary>
    Mallet2,

    /// <summary>A blow of the boat mallet let go before it was built up in full.</summary>
    MalletHalf,

    /// <summary>A blow of the boat mallet built up in full, which shakes the ground.</summary>
    MalletSmash,

    /// <summary>The one swing of the boat mallet in the air.</summary>
    MalletAir,

    /// <summary>Skill: a cut that answers a block.</summary>
    Riposte,

    /// <summary>Skill: springing up from a fall with a blow.</summary>
    SpringUp,

    /// <summary>Third cut of the reed knife, a stab.</summary>
    KnifeStab,

    /// <summary>Fourth cut of the reed knife, there and back in one.</summary>
    KnifeCross,

    /// <summary>The wide sweep of the punt pole that ends its combo.</summary>
    PoleFan
}
