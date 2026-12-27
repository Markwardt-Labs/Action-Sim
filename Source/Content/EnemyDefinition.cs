namespace Markwardt.LingeringSky;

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

    /// <summary>Whether it attacks although nothing is at stake, for one that is no foe.</summary>
    public bool IsPlayful { get; init; }

    /// <summary>Whether it stays where it entered, whatever strikes it.</summary>
    public bool IsRooted { get; init; }

    /// <summary>How many blows in a row one that is heavy or a boss takes while it is helpless before it shakes itself free and stands its ground for a while. Zero leaves a boss its usual number, after which it can be staggered again at once, and a heavy one any number.</summary>
    public int Poise { get; init; }

    /// <summary>The burst a boss breaks free of a combo with.</summary>
    public ZoneKind Revenge { get; init; } = ZoneKind.RevengeBurst;

    /// <summary>The ticks it takes to be gone once it is defeated, or zero for the usual ones.</summary>
    public int FallTicks { get; init; }

    /// <summary>Whether no blow takes the last of its health, however many land.</summary>
    public bool IsUnbeatable { get; init; }

    /// <summary>The share of the blows to its front that it turns aside unhurt while it is not attacking, from none at zero to all at one. Magic and reactions are never turned aside.</summary>
    public float Parry { get; init; }
}
