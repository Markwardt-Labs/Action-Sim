namespace Markwardt.ActionSim;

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

    /// <summary>The length of the whole attack in ticks.</summary>
    public int Duration => Windup + Strike + Recover;
}
