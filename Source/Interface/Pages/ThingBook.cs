namespace Markwardt.LingeringSky;

/// <summary>Everything a hero can have in the bag.</summary>
internal sealed class ThingBook
{
    /// <summary>Lists the things.</summary>
    /// <param name="content">The game content.</param>
    public ThingBook(IGameContent content)
    {
        GearWords words = new();
        All =
        [
            new() { Kind = ThingKind.Food, Icon = IconId.Bread, Name = words.Bread.Name, Text = words.Bread.Text, Use = $"Gives back {Tuning.BreadShare}% of your health", Number = (int)CommandCode.Bread },
            new() { Kind = ThingKind.Food, Icon = IconId.Jam, Name = words.Jam.Name, Text = words.Jam.Text, Use = $"Gives back {Tuning.JamShare}% of your health", Number = (int)CommandCode.Jam },
            Tool(WeaponId.Knife, Kit.Knife, IconId.Knife),
            Tool(WeaponId.Pole, Kit.Pole, IconId.Pole),
            Tool(WeaponId.Mallet, Kit.Mallet, IconId.Mallet),
            Charm(CharmId.BakersButton, Kit.BakersButton, IconId.Button, $"Health +{Tuning.ButtonHealth}"),
            Charm(CharmId.TwineKnot, Kit.TwineKnot, IconId.Knot, $"Block +{Tuning.KnotStrength}"),
            Charm(CharmId.CorkFloat, Kit.CorkFloat, IconId.Cork, $"Food heals {Tuning.FloatShare - 100}% more"),
            Charm(CharmId.BentNail, Kit.BentNail, IconId.Nail, $"Damage +{Percent(Tuning.NailPower - 1)}%"),
            Charm(CharmId.HeronFeather, Kit.HeronFeather, IconId.Feather, $"Side step +{Percent(Tuning.FeatherPace - 1)}%"),
            Charm(CharmId.GlassChip, Kit.GlassChip, IconId.Glass, $"Damage taken -{Percent(1 - Tuning.ChipHarm)}%"),
            Clothes(Dress.Own, Kit.None, IconId.Shirt),
            Clothes(Dress.Apron, Kit.Apron, IconId.Apron),
            Clothes(Dress.Oilskin, Kit.Oilskin, IconId.Oilskin),
            Clothes(Dress.TravelingCoat, Kit.TravelingCoat, IconId.Coat),
            Keepsake(Kit.Top, IconId.Top),
            Keepsake(Kit.OarBlade, IconId.Oar),
            Keepsake(Kit.Doll, IconId.Doll)
        ];

        Thing Tool(WeaponId id, Kit bit, IconId icon)
            => new() { Kind = ThingKind.Tool, Icon = icon, Name = content.Weapons[id].Name, Text = content.Weapons[id].Text, Bit = bit, Number = (int)id };

        Thing Charm(CharmId id, Kit bit, IconId icon, string use)
            => new() { Kind = ThingKind.Charm, Icon = icon, Name = words.Charm(id).Name, Text = words.Charm(id).Text, Use = use, Bit = bit, Number = (int)id };

        Thing Clothes(Dress id, Kit bit, IconId icon)
            => new() { Kind = ThingKind.Clothes, Icon = icon, Name = words.Clothes(id).Name, Text = words.Clothes(id).Text, Bit = bit, Number = (int)id };

        Thing Keepsake(Kit bit, IconId icon)
            => new() { Kind = ThingKind.Keepsake, Icon = icon, Name = words.Find(bit), Text = words.Keepsake(bit), Bit = bit };

        int Percent(float share)
            => (int)MathF.Round(share * 100);
    }

    /// <summary>All of them, sorted by kind.</summary>
    public IReadOnlyList<Thing> All { get; }

    /// <summary>Gets the tool a hero has in hand.</summary>
    /// <param name="id">Its number.</param>
    /// <returns>The tool, or null for bare hands.</returns>
    public Thing? Find(WeaponId id)
        => Find(ThingKind.Tool, (int)id);

    /// <summary>Gets a charm.</summary>
    /// <param name="id">Its number.</param>
    /// <returns>The charm, or null for none.</returns>
    public Thing? Find(CharmId id)
        => Find(ThingKind.Charm, (int)id);

    /// <summary>Gets a set of clothes.</summary>
    /// <param name="id">Its number.</param>
    /// <returns>The clothes, or null when there are none of that number.</returns>
    public Thing? Find(Dress id)
        => Find(ThingKind.Clothes, (int)id);

    /// <summary>Gets what stands for something in a kit.</summary>
    /// <param name="bit">What stands for it.</param>
    /// <returns>The thing, or null when there is none.</returns>
    public Thing? Find(Kit bit)
        => bit == Kit.None ? null : All.FirstOrDefault(thing => thing.Bit == bit);

    private Thing? Find(ThingKind kind, int number)
        => All.FirstOrDefault(thing => thing.Kind == kind && thing.Number == number);
}
