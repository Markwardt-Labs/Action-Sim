namespace Markwardt.LingeringSky;

/// <summary>Something a hero can have in the bag, and all there is to show of it.</summary>
internal sealed record Thing
{
    /// <summary>What kind of thing it is.</summary>
    public required ThingKind Kind { get; init; }

    /// <summary>Its icon.</summary>
    public required IconId Icon { get; init; }

    /// <summary>What it is called.</summary>
    public required string Name { get; init; }

    /// <summary>A word about it.</summary>
    public required string Text { get; init; }

    /// <summary>What it does, or nothing.</summary>
    public string Use { get; init; } = "";

    /// <summary>What stands for it in a kit, or nothing for food and for one's own clothes.</summary>
    public Kit Bit { get; init; }

    /// <summary>Its number among the things of its kind, as the host is asked for it.</summary>
    public int Number { get; init; }

    /// <summary>What is asked of the host to use it, or null when there is nothing to be done with it.</summary>
    public RequestKind? Request => Kind switch
    {
        ThingKind.Tool => RequestKind.Hold,
        ThingKind.Charm => RequestKind.Wear,
        ThingKind.Clothes => RequestKind.Dress,
        _ => null
    };

    /// <summary>Tells whether a hero has it.</summary>
    /// <param name="hero">The hero.</param>
    /// <returns>Whether they do. Food always has its place, even when there is none left.</returns>
    public bool IsOwned(PlayerState hero)
        => Bit == Kit.None || hero.Kit.HasFlag(Bit);

    /// <summary>Tells whether a hero holds or wears it.</summary>
    /// <param name="hero">The hero.</param>
    /// <returns>Whether they do.</returns>
    public bool IsUsed(PlayerState hero)
        => Kind switch
        {
            ThingKind.Tool => hero.Weapon == (WeaponId)Number,
            ThingKind.Charm => hero.Wears((CharmId)Number),
            ThingKind.Clothes => hero.Dress == (Dress)Number,
            _ => false
        };

    /// <summary>Gets how many of it a hero has.</summary>
    /// <param name="hero">The hero.</param>
    /// <returns>The number, or null for something there is only one of.</returns>
    public int? CountOf(PlayerState hero)
        => Kind != ThingKind.Food ? null : (CommandCode)Number == CommandCode.Bread ? hero.Bread : hero.Jam;
}
