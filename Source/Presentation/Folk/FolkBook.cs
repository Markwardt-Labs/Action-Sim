namespace Markwardt.ActionSim;

/// <summary>The people of the story who can be met.</summary>
internal interface IFolkBook
{
    /// <summary>Everybody, in the order of their numbers.</summary>
    IReadOnlyList<FolkDefinition> All { get; }

    /// <summary>Gets one of them.</summary>
    /// <param name="who">Who, which may be a number off the network.</param>
    /// <returns>That person, or the first one when there is nobody like that.</returns>
    FolkDefinition this[Townsfolk who] { get; }
}

/// <inheritdoc cref="IFolkBook" />
internal sealed class FolkBook : IFolkBook
{
    /// <summary>Dresses everybody.</summary>
    /// <param name="wardrobe">What their clothes are picked from.</param>
    public FolkBook(IWardrobe wardrobe)
    {
        this.wardrobe = wardrobe;
        All =
        [
            new()
            {
                Who = Townsfolk.Posy,
                Name = "Posy",
                Look = Look(1, "Freckled", "Fair", "Leaf", "Goggles", "Copper", [Dye.Brown, Dye.Teal, Dye.Charcoal], "Neighbor", [Dye.Ochre, Dye.Mist, Dye.Slate, Dye.Rust, Dye.Brown]),
                Voice = SoundKind.VoiceHigh,
                HasTools = true
            },
            new()
            {
                Who = Townsfolk.Orrin,
                Name = "Orrin",
                Look = Look(0, "Venerable", "Peach", "Slate", "Stationmaster's cap", "Snow", [Dye.Navy, Dye.Charcoal, Dye.Tan], "Stationmaster", [Dye.Navy, Dye.Mist, Dye.Charcoal, Dye.Tan, Dye.Black]),
                Scale = 1.07f,
                Breadth = 0.97f,
                Stoop = 0.11f,
                Walk = "UAL1/Walk_Formal",
                Voice = SoundKind.VoiceLow,
                Pitch = 0.92f
            },
            new()
            {
                Who = Townsfolk.Maud,
                Name = "Maud",
                Look = Look(1, "Weathered", "Bronze", "Chestnut", "Oilskin hat", "Ash", [Dye.Ochre, Dye.Brown], "Oilskin", [Dye.Ochre, Dye.Slate, Dye.Brown, Dye.Charcoal, Dye.Black]),
                Smudge = new Color(0.12f, 0.1f, 0.1f),
                Scale = 1.03f,
                Breadth = 1.14f,
                Voice = SoundKind.VoiceLow,
                Pitch = 1.18f
            },
            new()
            {
                Who = Townsfolk.Dot,
                Name = "Dot",
                Look = Look(1, "Kindly", "Porcelain", "Hazel", "Headscarf", "Auburn", [Dye.Cream, Dye.Coral], "Apron", [Dye.White, Dye.Coral, Dye.Cream, Dye.Mist, Dye.Brown]),
                Smudge = new Color(0.98f, 0.95f, 0.88f),
                Scale = 0.95f,
                Breadth = 1.2f,
                Voice = SoundKind.VoiceMiddle,
                Pitch = 1.16f,
                Load = FolkThing.Tray
            },
            new()
            {
                Who = Townsfolk.Chandler,
                Name = "The Chandler",
                Look = Look(0, "Stern", "Porcelain", "Slate", "Gale", "Ash", [], "Apron", [Dye.Charcoal, Dye.Plum, Dye.Oat, Dye.Slate, Dye.Black]),
                Scale = 1.03f,
                Breadth = 0.9f,
                Stoop = 0.06f,
                Voice = SoundKind.VoiceMiddle,
                Pitch = 0.88f,
                HasSpectacles = true
            },
            new()
            {
                Who = Townsfolk.Nell,
                Name = "Nell",
                Look = Look(1, "Keen", "Honey", "Amber", "Peaked cap", "Raven", [Dye.Slate, Dye.Brown, Dye.Gold], "Cadet", [Dye.Slate, Dye.Oat, Dye.Rust, Dye.Tan, Dye.Brown]),
                Scale = 0.98f,
                Voice = SoundKind.VoiceHigh,
                Pitch = 0.9f
            },
            new()
            {
                Who = Townsfolk.Wystan,
                Name = "Wystan",
                Look = Look(0, "Grizzled", "Peach", "Sky", "Flat cap", "Ash", [Dye.Brown, Dye.Tan], "Neighbor", [Dye.Brown, Dye.Oat, Dye.Charcoal, Dye.Moss, Dye.Black]),
                Scale = 0.98f,
                Breadth = 1.06f,
                Stoop = 0.16f,
                Voice = SoundKind.VoiceLow,
                Pitch = 0.84f
            },
            new()
            {
                Who = Townsfolk.Ida,
                Name = "Ida",
                Look = Look(1, "Venerable", "Sand", "Violet", "Buns", "Snow", [Dye.Plum], "Arcanist", [Dye.Plum, Dye.Oat, Dye.Slate, Dye.Mist, Dye.Brown]),
                Scale = 0.95f,
                Breadth = 1.05f,
                Stoop = 0.14f,
                Voice = SoundKind.VoiceMiddle,
                Pitch = 1.04f
            },
            new()
            {
                Who = Townsfolk.Jory,
                Name = "Jory",
                Look = Look(0, "Gentle", "Umber", "Chestnut", "Straw hat", "Raven", [Dye.Oat, Dye.Moss], "Apron", [Dye.Moss, Dye.Tan, Dye.Rust, Dye.Brown, Dye.Charcoal]),
                Breadth = 1.04f,
                Voice = SoundKind.VoiceMiddle
            },
            new()
            {
                Who = Townsfolk.Merrin,
                Name = "Merrin",
                Look = Look(1, "Cheery", "Ebony", "Chestnut", "Bandana", "Raven", [Dye.Mist, Dye.Mist], "Apron", [Dye.Mist, Dye.Plum, Dye.Cream, Dye.Navy, Dye.Charcoal]),
                Breadth = 1.08f,
                Voice = SoundKind.VoiceHigh,
                Pitch = 0.84f
            },
            new()
            {
                Who = Townsfolk.Osk,
                Name = "Osk",
                Look = Look(0, "Grizzled", "Bronze", "Sea", "Crop", "Umber", [], "Oilskin", [Dye.Slate, Dye.Rust, Dye.Brown, Dye.Charcoal, Dye.Tan]),
                Scale = 1.08f,
                Breadth = 1.12f,
                Voice = SoundKind.VoiceLow
            },
            new()
            {
                Who = Townsfolk.Tace,
                Name = "Tace",
                Look = Look(0, "Dreamy", "Fair", "Hazel", "Beret", "Flax", [Dye.Plum, Dye.Tan], "Neighbor", [Dye.Plum, Dye.Cream, Dye.Charcoal, Dye.Ochre, Dye.Brown]),
                Breadth = 0.95f,
                Voice = SoundKind.VoiceMiddle,
                Pitch = 1.1f,
                Load = FolkThing.Letter
            },
            new()
            {
                Who = Townsfolk.Hale,
                Name = "Hale",
                Look = Look(0, "Calm", "Honey", "Amber", "Curls", "Umber", [], "Ranger", [Dye.Charcoal, Dye.Rust, Dye.Brown, Dye.Ochre, Dye.Charcoal]),
                Scale = 1.05f,
                Breadth = 0.93f,
                Voice = SoundKind.VoiceMiddle,
                Pitch = 0.94f,
                Load = FolkThing.Lantern
            },
            new()
            {
                Who = Townsfolk.Cas,
                Name = "Masked Figure",
                Look = Look(1, "Calm", "Fair", "Slate", "Mask", "Raven", [Dye.White, Dye.Slate, Dye.Cyan], "Outsider", [Dye.Slate, Dye.Mist, Dye.Cyan, Dye.Charcoal, Dye.Charcoal]),
                Walk = "UAL1/Walk_Formal",
                Voice = SoundKind.VoiceMask,
                Pitch = 1.14f
            },
            new()
            {
                Who = Townsfolk.Vell,
                Name = "Masked Figure",
                Look = Look(0, "Calm", "Fair", "Slate", "Mask", "Raven", [Dye.Silver, Dye.Black, Dye.Azure], "Commander", [Dye.Black, Dye.Charcoal, Dye.Azure, Dye.Black, Dye.Black]),
                Scale = 1.11f,
                Walk = "UAL1/Walk_Formal",
                Voice = SoundKind.VoiceMask,
                Pitch = 0.82f
            },
            new()
            {
                Who = Townsfolk.Outsider,
                Name = "Masked Figure",
                Look = Look(0, "Calm", "Fair", "Slate", "Mask", "Raven", [Dye.Cream, Dye.Charcoal, Dye.Teal], "Outsider", [Dye.Charcoal, Dye.Slate, Dye.Teal, Dye.Black, Dye.Black]),
                Scale = 1.03f,
                Walk = "UAL1/Walk_Formal",
                Voice = SoundKind.VoiceMask
            }
        ];
    }

    private readonly IWardrobe wardrobe;

    /// <inheritdoc />
    public IReadOnlyList<FolkDefinition> All { get; }

    /// <inheritdoc />
    public FolkDefinition this[Townsfolk who] => (int)who >= 0 && (int)who < All.Count ? All[(int)who] : All[0];

    private Appearance Look(int body, string face, string skin, string eyes, string hair, string hairColor, IReadOnlyList<Dye> head, string outfit, IReadOnlyList<Dye> clothes)
    {
        Appearance look = Appearance.Plain
            .With(LookPart.Body, body)
            .With(LookPart.Face, Place(wardrobe.Faces, style => style.Name, face))
            .With(LookPart.Skin, Place(wardrobe.Skins, swatch => swatch.Name, skin))
            .With(LookPart.Eyes, Place(wardrobe.EyeColors, swatch => swatch.Name, eyes))
            .With(LookPart.HairColor, Place(wardrobe.HairColors, swatch => swatch.Name, hairColor));
        look = wardrobe.Pick(look, LookPart.Hair, Place(wardrobe.Hairs, style => style.Name, hair));
        look = wardrobe.Pick(look, LookPart.Outfit, Place(wardrobe.Outfits, style => style.Name, outfit));
        look = head.Select((dye, part) => (dye, part)).Aggregate(look, (worn, next) => worn.With(LookPart.HeadFirst + next.part, (int)next.dye));
        return clothes.Select((dye, part) => (dye, part)).Aggregate(look, (worn, next) => worn.With(LookPart.OutfitFirst + next.part, (int)next.dye));
    }

    private int Place<T>(IReadOnlyList<T> list, Func<T, string> name, string wanted)
        => list.Select((entry, place) => (entry, place)).First(entry => name(entry.entry) == wanted).place;
}
