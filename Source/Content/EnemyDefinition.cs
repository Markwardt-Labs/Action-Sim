namespace Markwardt.ActionSim;

/// <summary>A kind of enemy: its body, how it takes blows and what it does.</summary>
internal sealed record EnemyDefinition
{
    /// <summary>Which enemy this is.</summary>
    public required EnemyKind Kind { get; init; }

    /// <summary>The name shown to players.</summary>
    public required string Name { get; init; }

    /// <summary>Its health against a single player.</summary>
    public required int Health { get; init; }

    /// <summary>The radius of its body.</summary>
    public required float Radius { get; init; }

    /// <summary>The height of its body.</summary>
    public required float Height { get; init; }

    /// <summary>Its walking speed in meters per second.</summary>
    public float Speed { get; init; }

    /// <summary>How high above the ground it floats.</summary>
    public float Hover { get; init; }

    /// <summary>How it takes a blow.</summary>
    public EnemyWeight Weight { get; init; }

    /// <summary>The share of damage it takes from an ordinary blow to its front, where one means no armor.</summary>
    public float FrontArmor { get; init; } = 1;

    /// <summary>The distance to its target it tries to keep.</summary>
    public float Range { get; init; } = 2;

    /// <summary>How many bars its health is shown in.</summary>
    public int Bars { get; init; } = 1;

    /// <summary>The ticks it takes to enter.</summary>
    public int SpawnTicks { get; init; } = 40;

    /// <summary>What it can do.</summary>
    public IReadOnlyList<EnemyAttackDefinition> Attacks { get; init; } = [];

    /// <summary>How many health orbs it leaves.</summary>
    public int HealthOrbs { get; init; }

    /// <summary>How many magic orbs it leaves.</summary>
    public int MagicOrbs { get; init; }

    /// <summary>How many surge orbs it leaves.</summary>
    public int SurgeOrbs { get; init; }

    /// <summary>What defeating it adds to the score.</summary>
    public int Score { get; init; }

    /// <summary>How much of a wave's threat it takes up. One with none is never drawn at random.</summary>
    public float Threat { get; init; }

    /// <summary>How far it notices a player from, in meters.</summary>
    public float Sight { get; init; } = 13;

    /// <summary>Whether it counts toward clearing a round.</summary>
    public bool IsFoe { get; init; } = true;
}
