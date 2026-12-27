namespace Markwardt.LingeringSky;

/// <summary>A weapon: the moves it gives and how its holder blocks and steps aside.</summary>
internal sealed record WeaponDefinition
{
    /// <summary>Which weapon this is.</summary>
    public required WeaponId Id { get; init; }

    /// <summary>The name shown to players.</summary>
    public required string Name { get; init; }

    /// <summary>Its class.</summary>
    public WeaponClass Class { get; init; }

    /// <summary>What it is like to fight with, in a sentence.</summary>
    public string Text { get; init; } = "";

    /// <summary>The factor on the damage of its blows in battle mode, which makes every weapon worth as much there.</summary>
    public float BattleScale { get; init; } = 1;

    /// <summary>The moves the attack button gives, or null when they come from the form taken.</summary>
    public FormDefinition? Style { get; init; }

    /// <summary>How much a block with it takes before it breaks.</summary>
    public int GuardStrength { get; init; } = Tuning.GuardStrength;

    /// <summary>How long a side step takes.</summary>
    public int StepTicks { get; init; } = Tuning.DodgeTicks;

    /// <summary>The speed a side step begins with.</summary>
    public float StepSpeed { get; init; } = Tuning.DodgeSpeed;

    /// <summary>How many ticks of a side step nothing touches its holder.</summary>
    public int StepSafeTicks { get; init; } = Tuning.DodgeSafeTicks;

    /// <summary>The move whose button can be held to build up a blow, or none.</summary>
    public MoveId ChargeFrom { get; init; }

    /// <summary>The tick of that move at which the building up begins if the button is still held.</summary>
    public int ChargeStart { get; init; }

    /// <summary>How many ticks it takes to build up in full.</summary>
    public int ChargeTicks { get; init; }

    /// <summary>The blow let go before it is built up in full.</summary>
    public MoveId ChargeHalf { get; init; }

    /// <summary>The blow let go once it is built up in full.</summary>
    public MoveId ChargeFull { get; init; }

    /// <summary>Gets how much the block of somebody who holds it takes before it breaks.</summary>
    /// <param name="holder">Who holds it, with their charms.</param>
    /// <returns>The strength.</returns>
    public int GuardOf(PlayerState holder)
        => GuardStrength + (holder.Wears(CharmId.TwineKnot) ? Tuning.KnotStrength : 0);
}
