namespace Markwardt.ActionSim;

/// <summary>
/// Everything about a player that the network carries. Times are absolute ticks rather than countdowns, so that a field only
/// changes, and only costs bandwidth, when something happens.
/// </summary>
internal sealed class PlayerState : IEntityState
{
    /// <summary>The position of the feet.</summary>
    public Vector3 Position { get; set; }

    /// <summary>Where the body faces.</summary>
    public float Yaw { get; set; }

    /// <summary>What the player is doing.</summary>
    public PlayerAction Action { get; set; }

    /// <summary>What the action is about: a move, a spell, an item or a form.</summary>
    public int Param { get; set; }

    /// <summary>When the action began.</summary>
    public int ActionStart { get; set; }

    /// <summary>Whether the feet are on the ground.</summary>
    public bool Grounded { get; set; } = true;

    /// <summary>Whether the player is gliding.</summary>
    public bool Gliding { get; set; }

    /// <summary>Whether the second jump was used since leaving the ground.</summary>
    public bool DoubleJumped { get; set; }

    /// <summary>The remaining health.</summary>
    public int Health { get; set; } = Tuning.MaxHealth;

    /// <summary>The remaining magic.</summary>
    public int Magic { get; set; } = Tuning.MaxMagic;

    /// <summary>When the empty magic gauge is full again, or zero while it is not recharging.</summary>
    public int MagicChargeEnd { get; set; }

    /// <summary>The surge gathered.</summary>
    public int Surge { get; set; } = Tuning.StartSurge;

    /// <summary>The form taken.</summary>
    public FormId Form { get; set; }

    /// <summary>When the form ends.</summary>
    public int FormEnd { get; set; }

    /// <summary>When the last jump began.</summary>
    public int JumpTick { get; set; }

    /// <summary>When a fallen player comes back, or zero.</summary>
    public int RespawnAt { get; set; }

    /// <summary>The score in the match.</summary>
    public int Score { get; set; }

    /// <summary>Monsters defeated.</summary>
    public int Defeats { get; set; }

    /// <summary>Other players felled.</summary>
    public int Knockouts { get; set; }

    /// <summary>Times fallen.</summary>
    public int Falls { get; set; }

    /// <summary>The damage dealt.</summary>
    public int Damage { get; set; }

    /// <summary>The round trip of the player in milliseconds.</summary>
    public int Ping { get; set; }

    /// <summary>The velocity.</summary>
    public Vector3 Velocity { get; set; }

    /// <summary>When a reeling ends, or a move at the latest.</summary>
    public int ActionEnd { get; set; }

    /// <summary>How many moves of the combo were started.</summary>
    public int ComboStep { get; set; }

    /// <summary>The combo goes on if the next attack starts before this tick.</summary>
    public int ComboUntil { get; set; }

    /// <summary>The buttons held in the last tick.</summary>
    public InputButtons Held { get; set; }

    /// <summary>The press that waits for its chance.</summary>
    public BufferedKind Buffered { get; set; }

    /// <summary>The command that waits, when a command does.</summary>
    public CommandCode BufferedCommand { get; set; }

    /// <summary>When the waiting press was made.</summary>
    public int BufferedTick { get; set; }

    /// <summary>The entity the current action is aimed at, or zero.</summary>
    public int Target { get; set; }

    /// <summary>Nothing touches the player before this tick.</summary>
    public int SafeUntil { get; set; }

    /// <summary>The reaction command on offer.</summary>
    public ReactionKind Reaction { get; set; }

    /// <summary>What the reaction command on offer is about.</summary>
    public int ReactionTarget { get; set; }

    /// <summary>The jumps made since leaving the ground.</summary>
    public int AirJumps { get; set; }

    /// <summary>The slides made since leaving the ground.</summary>
    public int AirSlides { get; set; }

    /// <summary>When a blow was last guarded, or zero.</summary>
    public int GuardedTick { get; set; }

    /// <summary>The tonics left.</summary>
    public int Tonics { get; set; } = Tuning.Tonics;

    /// <summary>The ethers left.</summary>
    public int Ethers { get; set; } = Tuning.Ethers;

    /// <summary>Who dealt the last blow, to strike back at.</summary>
    public int HurtBy { get; set; }

    /// <summary>The direction a dodge or a vault travels in.</summary>
    public float MoveYaw { get; set; }

    /// <summary>Whether the player is still standing.</summary>
    public bool IsAlive => Action != PlayerAction.Fallen;

    /// <summary>Whether an enemy has taken control from the player.</summary>
    public bool IsReeling => Action is PlayerAction.Flinch or PlayerAction.Tumble or PlayerAction.Down or PlayerAction.Fallen;

    /// <summary>Whether the magic gauge is recharging.</summary>
    public bool IsCharging => MagicChargeEnd != 0;

    /// <summary>The middle of the body.</summary>
    public Vector3 Center => Position + new Vector3(0, Tuning.PlayerHeight * 0.5f, 0);

    /// <inheritdoc />
    public void Pass(FieldStream stream)
    {
        Position = stream.Vector(Position, 128);
        Yaw = stream.Angle(Yaw);
        Action = (PlayerAction)stream.Whole((int)Action);
        Param = stream.Whole(Param);
        ActionStart = stream.Whole(ActionStart);
        Grounded = stream.Truth(Grounded);
        Gliding = stream.Truth(Gliding);
        DoubleJumped = stream.Truth(DoubleJumped);
        Health = stream.Whole(Health);
        Magic = stream.Whole(Magic);
        MagicChargeEnd = stream.Whole(MagicChargeEnd);
        Surge = stream.Whole(Surge);
        Form = (FormId)stream.Whole((int)Form);
        FormEnd = stream.Whole(FormEnd);
        JumpTick = stream.Whole(JumpTick);
        RespawnAt = stream.Whole(RespawnAt);
        Score = stream.Whole(Score);
        Defeats = stream.Whole(Defeats);
        Knockouts = stream.Whole(Knockouts);
        Falls = stream.Whole(Falls);
        Damage = stream.Whole(Damage);
        Ping = stream.Whole(Ping);
        stream.MarkPrivate();
        Velocity = stream.Vector(Velocity, 64);
        ActionEnd = stream.Whole(ActionEnd);
        ComboStep = stream.Whole(ComboStep);
        ComboUntil = stream.Whole(ComboUntil);
        Held = (InputButtons)stream.Whole((int)Held);
        Buffered = (BufferedKind)stream.Whole((int)Buffered);
        BufferedCommand = (CommandCode)stream.Whole((int)BufferedCommand);
        BufferedTick = stream.Whole(BufferedTick);
        Target = stream.Whole(Target);
        SafeUntil = stream.Whole(SafeUntil);
        Reaction = (ReactionKind)stream.Whole((int)Reaction);
        ReactionTarget = stream.Whole(ReactionTarget);
        AirJumps = stream.Whole(AirJumps);
        AirSlides = stream.Whole(AirSlides);
        GuardedTick = stream.Whole(GuardedTick);
        Tonics = stream.Whole(Tonics);
        Ethers = stream.Whole(Ethers);
        HurtBy = stream.Whole(HurtBy);
        MoveYaw = stream.Angle(MoveYaw);
    }

    /// <summary>Copies the player.</summary>
    /// <returns>A copy that shares nothing with this one.</returns>
    public PlayerState Clone()
        => (PlayerState)MemberwiseClone();
}
