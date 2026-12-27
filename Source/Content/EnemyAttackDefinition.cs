namespace Markwardt.LingeringSky;

/// <summary>An enemy's attack: a windup that warns, a strike, and a recovery that leaves it open.</summary>
internal sealed record EnemyAttackDefinition
{
    /// <summary>The name, for logs and tests.</summary>
    public required string Name { get; init; }

    /// <summary>How it moves the enemy.</summary>
    public EnemyAttackStyle Style { get; init; }

    /// <summary>The ticks of warning.</summary>
    public required int Windup { get; init; }

    /// <summary>The ticks of striking.</summary>
    public required int Strike { get; init; }

    /// <summary>The ticks of recovery.</summary>
    public required int Recover { get; init; }

    /// <summary>The nearest the target may be for it to be chosen.</summary>
    public float MinRange { get; init; }

    /// <summary>The farthest the target may be for it to be chosen.</summary>
    public required float MaxRange { get; init; }

    /// <summary>The ticks before the enemy may use it again.</summary>
    public int Cooldown { get; init; } = 120;

    /// <summary>How likely it is chosen against the others that fit.</summary>
    public float Weight { get; init; } = 1;

    /// <summary>Its blows, with ticks counted from the start of the strike.</summary>
    public IReadOnlyList<HitDefinition> Hits { get; init; } = [];

    /// <summary>What it lets fly, with ticks counted from the start of the strike.</summary>
    public IReadOnlyList<ShotDefinition> Shots { get; init; } = [];

    /// <summary>The zone it leaves at <see cref="ZoneTick"/>, if any.</summary>
    public ZoneKind? Zone { get; init; }

    /// <summary>The tick of the strike at which the zone appears.</summary>
    public int ZoneTick { get; init; }

    /// <summary>The speed of its movement during the strike.</summary>
    public float MoveSpeed { get; init; }

    /// <summary>The ticks of the strike during which it moves.</summary>
    public int MoveTicks { get; init; }

    /// <summary>How high a leap rises.</summary>
    public float Arc { get; init; }

    /// <summary>Whether blows do not make it reel during windup and strike.</summary>
    public bool IsArmored { get; init; }

    /// <summary>The reaction command it offers, if any.</summary>
    public ReactionKind Reaction { get; init; }

    /// <summary>The first tick of the whole attack at which the reaction is offered.</summary>
    public int ReactionStart { get; init; }

    /// <summary>The tick of the whole attack at which the reaction is no longer offered.</summary>
    public int ReactionEnd { get; init; }

    /// <summary>Whether it is only used once the enemy has lost half its health.</summary>
    public bool IsDesperate { get; init; }

    /// <summary>The kind of enemy that spills out at <see cref="SpawnTick"/>, if any.</summary>
    public EnemyKind? Spawns { get; init; }

    /// <summary>How many spill out at once.</summary>
    public int SpawnCount { get; init; } = 1;

    /// <summary>How many of the kind may live at once. The attack is not chosen while there are as many, and never adds to them beyond it.</summary>
    public int SpawnCap { get; init; } = 4;

    /// <summary>The tick of the strike at which they spill out.</summary>
    public int SpawnTick { get; init; }

    /// <summary>The name of the attack that follows at once in place of a recovery, if any. One that is only meant to follow has a weight of zero.</summary>
    public string? FollowedBy { get; init; }

    /// <summary>How many of the ticks of a leap are spent hanging at its highest over the place it comes down on, or zero for a leap in one arc.</summary>
    public int HangTicks { get; init; }

    /// <summary>How many ticks a leap that hangs takes to come down.</summary>
    public int FallTicks { get; init; } = 12;

    /// <summary>The length of the whole attack in ticks.</summary>
    public int Duration => Windup + Strike + Recover;

    /// <summary>Gets where a leap is at one of its ticks.</summary>
    /// <param name="time">The tick, counted from the start of the strike.</param>
    /// <returns>How much of the way over the ground lies behind it, from zero to one, and how high it is.</returns>
    public (float Along, float Height) Flight(int time)
    {
        float share = Math.Clamp((float)time / Math.Max(MoveTicks, 1), 0, 1);

        if (HangTicks <= 0)
        {
            return (share, Arc * 4 * share * (1 - share));
        }

        int rise = MoveTicks - HangTicks - FallTicks;
        float up = Math.Clamp((float)time / Math.Max(rise, 1), 0, 1);
        float eased = up * up * (3 - (2 * up));
        float down = Math.Clamp((float)(time - rise - HangTicks) / Math.Max(FallTicks, 1), 0, 1);
        return (eased, Arc * eased * (1 - (down * down)));
    }
}
