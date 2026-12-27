namespace Markwardt.LingeringSky;

/// <summary>
/// Everything about a player that the network carries. Times are absolute ticks rather than countdowns, so that a field only
/// changes, and only costs bandwidth, when something happens.
/// </summary>
internal sealed class PlayerState : IEntityState
{
    private readonly int firstStep = 2;
    private readonly int stepWays = 64;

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

    /// <summary>The place the player is in, which says what ground there is to stand on.</summary>
    public SceneId Scene { get; set; }

    /// <summary>What the player fights with.</summary>
    public WeaponId Weapon { get; set; }

    /// <summary>The full health.</summary>
    public int MaxHealth { get; set; } = Tuning.MaxHealth;

    /// <summary>What the player carries in both arms, or nothing. Whoever carries something neither fights nor climbs.</summary>
    public PropKind Carry { get; set; }

    /// <summary>The punt the player stands in and poles along, or zero.</summary>
    public int Riding { get; set; }

    /// <summary>What the hero wears over what the player chose.</summary>
    public Dress Dress { get; set; }

    /// <summary>Whom the player stands with, as the number of a <see cref="Side"/>.</summary>
    public int Side { get; set; }

    /// <summary>How much of the guard was worn down when it last changed. It mends from <see cref="GuardFrom"/> on, and one as great as the guard is strong means that it broke.</summary>
    public int GuardWear { get; set; }

    /// <summary>When the guard began, or begins, to mend.</summary>
    public int GuardFrom { get; set; }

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

    /// <summary>The direction a dodge or a vault travels in, or where the hero faced before it began to turn at <see cref="TurnedTick"/>.</summary>
    public float MoveYaw { get; set; }

    /// <summary>What the hero can do beyond what everyone can.</summary>
    public Talents Talents { get; set; } = Talents.Battle;

    /// <summary>The bread left.</summary>
    public int Bread { get; set; }

    /// <summary>The jam left.</summary>
    public int Jam { get; set; }

    /// <summary>The two charms carried, the second one eight bits up.</summary>
    public int Charms { get; set; }

    /// <summary>Everything the hero owns, as the bits of <see cref="Kit"/>.</summary>
    public Kit Kit { get; set; }

    /// <summary>What the player can use, talk to or pick up right now, or zero.</summary>
    public int Focus { get; set; }

    /// <summary>The line of the talk the player is in.</summary>
    public int TalkLine { get; set; }

    /// <summary>The echo energy the hero can hold.</summary>
    public int Energy { get; set; }

    /// <summary>The skill the hero has trained.</summary>
    public SkillId Skill { get; set; }

    /// <summary>The stretch or the court of the place the player cannot leave, counted from one, or zero.</summary>
    public int Fence { get; set; }

    /// <summary>When a guard was last let go, or zero.</summary>
    public int LoweredTick { get; set; }

    /// <summary>The tick from which the hero can step aside again.</summary>
    public int StepFrom { get; set; }

    /// <summary>When the hero last began to turn far around to walk elsewhere, or zero once it has done something else.</summary>
    public int TurnedTick { get; set; }

    /// <summary>When a blow was last given or taken, or zero.</summary>
    public int FoughtTick { get; set; }

    /// <summary>The first charm carried.</summary>
    public CharmId FirstCharm => (CharmId)(Charms & 0xFF);

    /// <summary>The second charm carried.</summary>
    public CharmId SecondCharm => (CharmId)((Charms >> 8) & 0xFF);

    /// <summary>What the player truly has in hand: a form brings blades of its own.</summary>
    public WeaponId Wielded => Form == FormId.Base ? Weapon : WeaponId.Blade;

    /// <summary>Which way a side step goes, as an angle to the left of where the body faces. A roll always goes ahead.</summary>
    public float StepAim => Param < firstStep ? 0 : Heading.Wrap((Param - firstStep) * MathF.Tau / stepWays);

    /// <summary>Whether the player is in the fight and still standing.</summary>
    public bool IsAlive => Action is not (PlayerAction.Fallen or PlayerAction.Watch);

    /// <summary>Whether the player only looks on.</summary>
    public bool IsWatching => Action == PlayerAction.Watch;

    /// <summary>Whether an enemy has taken control from the player.</summary>
    public bool IsReeling => Action is PlayerAction.Flinch or PlayerAction.Tumble or PlayerAction.Down or PlayerAction.Fallen;

    /// <summary>Whether a guard is raised, which it no longer is while it is being lowered.</summary>
    public bool IsGuarding => Action == PlayerAction.Guard && Param != (int)GuardStance.Lowered;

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
        int leap = stream.Whole((Grounded ? 1 : 0) | (Gliding ? 2 : 0) | (DoubleJumped ? 4 : 0));
        Grounded = (leap & 1) != 0;
        Gliding = (leap & 2) != 0;
        DoubleJumped = (leap & 4) != 0;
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
        Scene = (SceneId)stream.Whole((int)Scene);
        Weapon = (WeaponId)stream.Whole((int)Weapon);
        MaxHealth = stream.Whole(MaxHealth);
        Carry = (PropKind)stream.Whole((int)Carry);
        Riding = stream.Whole(Riding);
        Dress = (Dress)stream.Whole((int)Dress);
        Side = stream.Whole(Side);
        GuardWear = stream.Whole(GuardWear);
        GuardFrom = stream.Whole(GuardFrom);
        stream.MarkPrivate();
        Velocity = stream.Vector(Velocity, 64);
        ActionEnd = stream.Whole(ActionEnd);
        ComboStep = stream.Whole(ComboStep);
        ComboUntil = stream.Whole(ComboUntil);
        Held = (InputButtons)stream.Whole((int)Held);
        int buffered = stream.Whole((int)Buffered | ((int)BufferedCommand << 8));
        Buffered = (BufferedKind)(buffered & 0xFF);
        BufferedCommand = (CommandCode)(buffered >> 8);
        BufferedTick = stream.Whole(BufferedTick);
        Target = stream.Whole(Target);
        SafeUntil = stream.Whole(SafeUntil);
        Reaction = (ReactionKind)stream.Whole((int)Reaction);
        ReactionTarget = stream.Whole(ReactionTarget);
        // A state has no more than 64 fields, so the flag rides along here.
        int spent = stream.Whole(AirJumps | (AirSlides << 8) | (IsTrial ? 1 << 16 : 0));
        AirJumps = spent & 0xFF;
        AirSlides = (spent >> 8) & 0xFF;
        IsTrial = (spent >> 16) != 0;
        GuardedTick = stream.Whole(GuardedTick);
        Tonics = stream.Whole(Tonics);
        Ethers = stream.Whole(Ethers);
        HurtBy = stream.Whole(HurtBy);
        MoveYaw = stream.Angle(MoveYaw);
        Talents = (Talents)stream.Whole((int)Talents);
        Bread = stream.Whole(Bread);
        Jam = stream.Whole(Jam);
        Charms = stream.Whole(Charms);
        Kit = (Kit)stream.Whole((int)Kit);
        Focus = stream.Whole(Focus);
        TalkLine = stream.Whole(TalkLine);
        Energy = stream.Whole(Energy);
        Skill = (SkillId)stream.Whole((int)Skill);
        Fence = stream.Whole(Fence);
        LoweredTick = stream.Whole(LoweredTick);
        FoughtTick = stream.Whole(FoughtTick);
        StepFrom = stream.Whole(StepFrom);
        TurnedTick = stream.Whole(TurnedTick);
    }

    /// <summary>
    /// Whether the story was skipped about in with dev mode, so that nothing the hero has come by since is kept. It is part of
    /// the hero's state so that no client sees what a skip handed out before it learns of this.
    /// </summary>
    public bool IsTrial { get; set; }

    /// <summary>Tells whether the hero carries a charm.</summary>
    /// <param name="charm">The charm.</param>
    /// <returns>Whether it is one of the two.</returns>
    public bool Wears(CharmId charm)
        => charm != CharmId.None && (FirstCharm == charm || SecondCharm == charm);

    /// <summary>Reckons how much of the guard is worn down, since it mends by itself.</summary>
    /// <param name="tick">The tick to reckon for.</param>
    /// <returns>What is missing of its strength.</returns>
    public int WearAt(int tick)
        => Math.Max(GuardWear - (Math.Max(tick - GuardFrom, 0) / (Action == PlayerAction.Guard ? Tuning.GuardHeldMendTicks : Tuning.GuardMendTicks)), 0);

    /// <summary>Tells whether the guard broke and has not mended far enough to be raised.</summary>
    /// <param name="strength">How much the guard takes when it is whole.</param>
    /// <param name="tick">The tick to reckon for.</param>
    /// <returns>Whether it is broken.</returns>
    public bool IsGuardBroken(int strength, int tick)
        => GuardWear >= strength && WearAt(tick) * 100 > strength * (100 - Tuning.GuardReadyShare);

    /// <summary>Notes how far the guard is worn, which has to be done whenever it goes on mending at another pace.</summary>
    /// <param name="wear">How much is missing of its strength.</param>
    /// <param name="tick">From when on it mends.</param>
    public void WearGuard(int wear, int tick)
    {
        GuardWear = wear;
        GuardFrom = wear > 0 ? Math.Max(GuardFrom, tick) : GuardFrom;
    }

    /// <summary>Gets the parameter of a side step, which tells everyone who sees it which way it goes.</summary>
    /// <param name="aim">The way as an angle to the left of where the body faces.</param>
    /// <returns>The parameter, never that of a roll.</returns>
    public int StepParam(float aim)
        => firstStep + Mathf.PosMod((int)MathF.Round(aim * stepWays / MathF.Tau), stepWays);

    /// <summary>Copies the player.</summary>
    /// <returns>A copy that shares nothing with this one.</returns>
    public PlayerState Clone()
        => (PlayerState)MemberwiseClone();
}
