namespace Markwardt.LingeringSky;

/// <summary>A form: which moves the attack button gives and how the player's abilities change.</summary>
internal sealed record FormDefinition
{
    /// <summary>Which form this is.</summary>
    public required FormId Id { get; init; }

    /// <summary>The name shown to players.</summary>
    public required string Name { get; init; }

    /// <summary>The surge it costs to enter.</summary>
    public int Cost { get; init; }

    /// <summary>How many ticks it lasts.</summary>
    public int Duration { get; init; }

    /// <summary>The moves of a ground combo before the finisher.</summary>
    public required IReadOnlyList<MoveId> GroundChain { get; init; }

    /// <summary>The moves of an air combo before the finisher.</summary>
    public required IReadOnlyList<MoveId> AirChain { get; init; }

    /// <summary>The ground finisher.</summary>
    public required MoveId GroundFinisher { get; init; }

    /// <summary>The ground finisher when surrounded.</summary>
    public required MoveId CrowdFinisher { get; init; }

    /// <summary>The air finisher.</summary>
    public required MoveId AirFinisher { get; init; }

    /// <summary>The opener against a far enemy on the ground, or none.</summary>
    public MoveId FarOpener { get; init; }

    /// <summary>The opener against a far enemy in the air, or none.</summary>
    public MoveId AirFarOpener { get; init; }

    /// <summary>The opener from the ground against an enemy in the air, or none.</summary>
    public MoveId RisingOpener { get; init; }

    /// <summary>What the guard button gives during a ground combo, or none.</summary>
    public MoveId GroundBranch { get; init; }

    /// <summary>What the guard button gives during an air combo, or none.</summary>
    public MoveId AirBranch { get; init; }

    /// <summary>Whether the air chain is used on the ground as well.</summary>
    public bool SameChainEverywhere { get; init; }

    /// <summary>The factor on running speed.</summary>
    public float SpeedScale { get; init; } = 1;

    /// <summary>The factor on jump speed.</summary>
    public float JumpScale { get; init; } = 1;

    /// <summary>The factor on the damage of blows.</summary>
    public float PowerScale { get; init; } = 1;

    /// <summary>The factor on the damage of magic.</summary>
    public float MagicScale { get; init; } = 1;

    /// <summary>The factor on the cost of magic.</summary>
    public float CostScale { get; init; } = 1;

    /// <summary>The factor on damage taken.</summary>
    public float HarmScale { get; init; } = 1;

    /// <summary>Whether magic can be cast.</summary>
    public bool CanCast { get; init; } = true;
}
