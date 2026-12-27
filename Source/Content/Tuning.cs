namespace Markwardt.LingeringSky;

/// <summary>The numbers of the player's body and of the arena, shared by the simulation and by what shows it.</summary>
internal static class Tuning
{
    /// <summary>The radius of the smallest arena.</summary>
    public static readonly float ArenaRadius = 19;

    /// <summary>The radius of a player's body.</summary>
    public static readonly float PlayerRadius = 0.42f;

    /// <summary>The height of a player's body.</summary>
    public static readonly float PlayerHeight = 1.55f;

    /// <summary>A player's full health.</summary>
    public static readonly int MaxHealth = 120;

    /// <summary>A player's full magic.</summary>
    public static readonly int MaxMagic = 100;

    /// <summary>A full surge gauge.</summary>
    public static readonly int MaxSurge = 400;

    /// <summary>The surge in one bar of the gauge.</summary>
    public static readonly int SurgeBar = 100;

    /// <summary>The surge a player starts with.</summary>
    public static readonly int StartSurge = 150;

    /// <summary>The ticks an empty magic gauge takes to refill.</summary>
    public static readonly int MagicChargeTicks = 600;

    /// <summary>The ticks a fallen player waits before coming back.</summary>
    public static readonly int RespawnTicks = 300;

    /// <summary>The ticks a player who came back cannot be struck.</summary>
    public static readonly int RespawnSafeTicks = 150;

    /// <summary>The share of a blow's damage that one player deals to another.</summary>
    public static readonly float RivalHarm = 0.4f;

    /// <summary>The longest a blow from another player leaves a player unable to act, in ticks.</summary>
    public static readonly int RivalStun = 30;

    /// <summary>The score for felling another player.</summary>
    public static readonly int KnockoutScore = 100;

    /// <summary>The orbs of each kind a fallen player leaves behind.</summary>
    public static readonly int KnockoutOrbs = 3;

    /// <summary>Running speed in meters per second.</summary>
    public static readonly float RunSpeed = 7.2f;

    /// <summary>How fast running speed is reached on the ground, in meters per second squared.</summary>
    public static readonly float GroundAcceleration = 70;

    /// <summary>How fast running speed is reached in the air.</summary>
    public static readonly float AirAcceleration = 38;

    /// <summary>Downward acceleration.</summary>
    public static readonly float Gravity = 30;

    /// <summary>The fastest fall.</summary>
    public static readonly float FallSpeed = 30;

    /// <summary>The upward speed of a jump.</summary>
    public static readonly float JumpSpeed = 11;

    /// <summary>The upward speed left when the jump button is let go early.</summary>
    public static readonly float JumpCutSpeed = 4.5f;

    /// <summary>The upward speed of the second jump.</summary>
    public static readonly float AirJumpSpeed = 10;

    /// <summary>The fall speed of a glide.</summary>
    public static readonly float GlideFallSpeed = 1.5f;

    /// <summary>The forward speed of a glide.</summary>
    public static readonly float GlideSpeed = 9.5f;

    /// <summary>How fast the body turns, in radians per second.</summary>
    public static readonly float TurnRate = 16;

    /// <summary>The ticks of a dodge roll.</summary>
    public static readonly int DodgeTicks = 24;

    /// <summary>The ticks of a dodge roll during which nothing touches the player.</summary>
    public static readonly int DodgeSafeTicks = 16;

    /// <summary>The starting speed of a dodge roll.</summary>
    public static readonly float DodgeSpeed = 13;

    /// <summary>The ticks after a step aside or a roll before there can be another, so that nobody steps through a whole fight.</summary>
    public static readonly int DodgeRestTicks = 30;

    /// <summary>The ticks of an air slide.</summary>
    public static readonly int SlideTicks = 12;

    /// <summary>The speed of an air slide.</summary>
    public static readonly float SlideSpeed = 15;

    /// <summary>The ticks at the beginning of a guard in which a blow it stops costs nothing and throws the attacker back. A guard stands at least that long, however short the press.</summary>
    public static readonly int GuardFreshTicks = 9;

    /// <summary>The ticks it takes to lower a guard, during which it stops nothing.</summary>
    public static readonly int GuardLowerTicks = 6;

    /// <summary>The ticks without a guard after which the next one is fresh again, so that hammering the button is no way to stand.</summary>
    public static readonly int GuardRestTicks = 18;

    /// <summary>How much a guard takes before it breaks, unless a weapon says otherwise.</summary>
    public static readonly int GuardStrength = 100;

    /// <summary>What every guarded blow takes from the guard, however light it is.</summary>
    public static readonly int GuardToll = 6;

    /// <summary>What a guarded blow takes from the guard besides, if it would have taken all of a hero's health.</summary>
    public static readonly int GuardTollPerHealth = 170;

    /// <summary>The least a guarded blow takes from the guard.</summary>
    public static readonly int GuardLeastToll = 12;

    /// <summary>The ticks after a guarded blow in which a guard does not mend.</summary>
    public static readonly int GuardPauseTicks = 60;

    /// <summary>The ticks in which a lowered guard mends by one.</summary>
    public static readonly int GuardMendTicks = 3;

    /// <summary>The ticks in which a raised guard mends by one.</summary>
    public static readonly int GuardHeldMendTicks = 9;

    /// <summary>The hundredths of its strength a broken guard has to mend before it can be raised again.</summary>
    public static readonly int GuardReadyShare = 40;

    /// <summary>The ticks a player staggers whose guard was broken, unless the blow does worse.</summary>
    public static readonly int GuardBreakStun = 48;

    /// <summary>How fast a player who guards turns toward whoever is locked on to, in radians per second.</summary>
    public static readonly float GuardAimRate = 9;

    /// <summary>How fast a player who guards turns to where they push, in radians per second.</summary>
    public static readonly float GuardTurnRate = 3.5f;

    /// <summary>The factor on running speed of a sprint.</summary>
    public static readonly float SprintPace = 1.5f;

    /// <summary>How fast a sprint is picked up from a run and given up again, in meters per second squared.</summary>
    public static readonly float SprintAcceleration = 15;

    /// <summary>How fast a sprint can be led around, in radians per second.</summary>
    public static readonly float SprintTurnRate = 5.5f;

    /// <summary>The distance within which somebody to fight makes it a fight, in which nobody sprints.</summary>
    public static readonly float FightRange = 10;

    /// <summary>The ticks after a blow given or taken during which it is still a fight.</summary>
    public static readonly int FightTicks = 240;

    /// <summary>The ticks after a guarded blow in which a counter is on offer.</summary>
    public static readonly int CounterTicks = 30;

    /// <summary>The ticks a button pressed too early is remembered.</summary>
    public static readonly int BufferTicks = 20;

    /// <summary>The ticks after a move in which the next attack goes on with the combo.</summary>
    public static readonly int ComboTicks = 16;

    /// <summary>The ticks of lying after a fall.</summary>
    public static readonly int DownTicks = 40;

    /// <summary>The ticks into a tumble after which a player can recover in the air.</summary>
    public static readonly int RecoverTicks = 12;

    /// <summary>The ticks of using an item.</summary>
    public static readonly int ItemTicks = 34;

    /// <summary>The tick at which an item takes effect.</summary>
    public static readonly int ItemTick = 14;

    /// <summary>The ticks of a change of form.</summary>
    public static readonly int TransformTicks = 46;

    /// <summary>The tick at which the new form is taken.</summary>
    public static readonly int TransformTick = 20;

    /// <summary>The health a tonic restores.</summary>
    public static readonly int TonicHealth = 50;

    /// <summary>The tonics a player starts a match with.</summary>
    public static readonly int Tonics = 3;

    /// <summary>The ethers a player starts a match with.</summary>
    public static readonly int Ethers = 2;

    /// <summary>The distance beyond which the first attack on the ground becomes a dash.</summary>
    public static readonly float FarRange = 3.6f;

    /// <summary>The distance within which attacks seek a target.</summary>
    public static readonly float SeekRange = 10;

    /// <summary>The distance within which enemies count for the finisher of the surrounded.</summary>
    public static readonly float CrowdRange = 4.6f;

    /// <summary>How many enemies make a crowd.</summary>
    public static readonly int CrowdSize = 3;

    /// <summary>The surge a landed blow gives.</summary>
    public static readonly int SurgePerHit = 9;

    /// <summary>The surge a surge orb gives.</summary>
    public static readonly int SurgePerOrb = 12;

    /// <summary>The health a health orb gives.</summary>
    public static readonly int HealthPerOrb = 6;

    /// <summary>The magic a magic orb gives.</summary>
    public static readonly int MagicPerOrb = 8;

    /// <summary>The ticks a form is extended by for each surge orb.</summary>
    public static readonly int FormTicksPerOrb = 60;

    /// <summary>The most players in a battle.</summary>
    public static readonly int MaxPlayers = 32;

    /// <summary>The health a hero of the story starts with.</summary>
    public static readonly int StoryHealth = 60;

    /// <summary>The most players in a party of the story.</summary>
    public static readonly int PartySize = 3;

    /// <summary>The factor on running and jumping while carrying something in both arms.</summary>
    public static readonly float CarryPace = 0.74f;

    /// <summary>The factor on running while a blow is held back.</summary>
    public static readonly float ChargePace = 0.35f;

    /// <summary>The ticks a blow can be held back beyond the point where it is built up in full.</summary>
    public static readonly int ChargeHeldTicks = 150;

    /// <summary>The hundredths of full health that bread gives back.</summary>
    public static readonly int BreadShare = 40;

    /// <summary>The hundredths of full health that jam gives back.</summary>
    public static readonly int JamShare = 70;

    /// <summary>The ticks of a roll in which nothing touches a hero.</summary>
    public static readonly int RollSafeTicks = 20;

    /// <summary>The factor on the speed of a roll against that of a side step.</summary>
    public static readonly float RollPace = 1.35f;

    /// <summary>The health a baker's button adds.</summary>
    public static readonly int ButtonHealth = 15;

    /// <summary>The echo energy a hero takes in when the Magpie sheds it.</summary>
    public static readonly int MythGift = 100;

    /// <summary>How much more a guard takes with a knot of net twine.</summary>
    public static readonly int KnotStrength = 30;

    /// <summary>The hundredths of the usual health that food gives with a cork float.</summary>
    public static readonly int FloatShare = 150;

    /// <summary>The factor on damage a bent nail gives.</summary>
    public static readonly float NailPower = 1.15f;

    /// <summary>The factor on the speed of a side step a heron's feather gives.</summary>
    public static readonly float FeatherPace = 1.25f;

    /// <summary>The factor on damage taken a chip of lamp glass gives.</summary>
    public static readonly float ChipHarm = 0.85f;

    /// <summary>How close somebody has to stay to raise a fallen friend.</summary>
    public static readonly float RaiseReach = 2.2f;

    /// <summary>The ticks it takes to raise a fallen friend.</summary>
    public static readonly int RaiseTicks = 150;
}
