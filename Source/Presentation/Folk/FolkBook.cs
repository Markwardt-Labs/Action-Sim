namespace Markwardt.LingeringSky;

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
            },
            new()
            {
                Who = Townsfolk.Bess,
                Name = "Bess",
                Look = Look(1, "Cheery", "Peach", "Hazel", "Bandana", "Honey", [Dye.Rust, Dye.Rust], "Apron", [Dye.Cream, Dye.Moss, Dye.Oat, Dye.Brown, Dye.Charcoal]),
                Scale = 0.99f,
                Breadth = 1.2f,
                Voice = SoundKind.VoiceMiddle,
                Pitch = 1.06f
            },
            new()
            {
                Who = Townsfolk.Odo,
                Name = "Odo",
                Look = Look(0, "Venerable", "Fair", "Sky", "Flat cap", "Snow", [Dye.Slate, Dye.Charcoal], "Drifter", [Dye.Slate, Dye.Oat, Dye.Brown, Dye.Moss, Dye.Black]),
                Scale = 1.12f,
                Breadth = 0.92f,
                Stoop = 0.2f,
                Voice = SoundKind.VoiceLow,
                Pitch = 0.8f
            },
            new()
            {
                Who = Townsfolk.Tilda,
                Name = "Tilda",
                Look = Look(1, "Keen", "Umber", "Amber", "Headscarf", "Raven", [Dye.Ochre, Dye.Rust], "Neighbor", [Dye.Rust, Dye.Oat, Dye.Slate, Dye.Ochre, Dye.Brown]),
                Scale = 0.94f,
                Breadth = 0.95f,
                Voice = SoundKind.VoiceHigh,
                Pitch = 0.96f
            },
            new()
            {
                Who = Townsfolk.Gil,
                Name = "Gil",
                Look = Look(0, "Bright", "Honey", "Leaf", "Tousled", "Chestnut", [], "Neighbor", [Dye.Slate, Dye.Cream, Dye.Moss, Dye.Coral, Dye.Brown]),
                Scale = 1.02f,
                Breadth = 0.95f,
                Voice = SoundKind.VoiceMiddle,
                Pitch = 1.15f
            },
            new()
            {
                Who = Townsfolk.Hob,
                Name = "Hob",
                Look = Look(0, "Grizzled", "Sand", "Chestnut", "Crop", "Auburn", [], "Apron", [Dye.Brown, Dye.Moss, Dye.Cream, Dye.Charcoal, Dye.Black]),
                Breadth = 1.2f,
                Voice = SoundKind.VoiceLow,
                Pitch = 0.9f
            },
            new()
            {
                Who = Townsfolk.Winnie,
                Name = "Winnie",
                Look = Look(1, "Venerable", "Ebony", "Chestnut", "Buns", "Ash", [Dye.Coral], "Arcanist", [Dye.Moss, Dye.Cream, Dye.Rust, Dye.Ochre, Dye.Brown]),
                Scale = 0.91f,
                Breadth = 1.04f,
                Stoop = 0.22f,
                Voice = SoundKind.VoiceHigh,
                Pitch = 0.8f
            },
            new()
            {
                Who = Townsfolk.Avice,
                Name = "Avice",
                Look = Look(1, "Calm", "Bronze", "Leaf", "Braid", "Raven", [Dye.Cream], "Apron", [Dye.Cream, Dye.Navy, Dye.Mist, Dye.Plum, Dye.Black]),
                Scale = 1.1f,
                Breadth = 0.93f,
                Voice = SoundKind.VoiceMiddle,
                Load = FolkThing.Tray
            },
            new()
            {
                Who = Townsfolk.Rafe,
                Name = "Rafe",
                Look = Look(0, "Sly", "Umber", "Sea", "Bandana", "Raven", [Dye.Navy, Dye.Navy], "Oilskin", [Dye.Mist, Dye.Navy, Dye.Charcoal, Dye.Slate, Dye.Brown]),
                Scale = 1.05f,
                Breadth = 1.02f,
                Voice = SoundKind.VoiceMiddle,
                Pitch = 0.9f,
                Smudge = new Color(0.16f, 0.13f, 0.11f)
            },
            new()
            {
                Who = Townsfolk.Linnet,
                Name = "Linnet",
                Look = Look(1, "Freckled", "Peach", "Sky", "Pigtails", "Flame", [Dye.Moss], "Neighbor", [Dye.Teal, Dye.Cream, Dye.Plum, Dye.Ochre, Dye.Brown]),
                Scale = 0.74f,
                Voice = SoundKind.VoiceHigh,
                Pitch = 1.3f
            },
            new()
            {
                Who = Townsfolk.Pim,
                Name = "Pim",
                Look = Look(0, "Bright", "Ebony", "Hazel", "Straw hat", "Raven", [Dye.Oat, Dye.Rust], "Neighbor", [Dye.Ochre, Dye.White, Dye.Navy, Dye.Teal, Dye.Brown]),
                Scale = 0.7f,
                Breadth = 1.02f,
                Voice = SoundKind.VoiceHigh,
                Pitch = 1.2f
            },
            new()
            {
                Who = Townsfolk.Sorrel,
                Name = "Sorrel",
                Look = Look(1, "Gentle", "Sand", "Leaf", "Sun hat", "Copper", [Dye.Tan, Dye.Moss], "Ranger", [Dye.Moss, Dye.Oat, Dye.Brown, Dye.Rust, Dye.Brown]),
                Scale = 0.98f,
                Voice = SoundKind.VoiceMiddle,
                Pitch = 1.2f,
                Smudge = new Color(0.3f, 0.22f, 0.15f)
            },
            new()
            {
                Who = Townsfolk.Cuthbert,
                Name = "Cuthbert",
                Look = Look(0, "Weathered", "Porcelain", "Slate", "Oilskin hat", "Snow", [Dye.Charcoal, Dye.Brown], "Oilskin", [Dye.Brown, Dye.Oat, Dye.Navy, Dye.Charcoal, Dye.Black]),
                Scale = 1.02f,
                Stoop = 0.12f,
                Voice = SoundKind.VoiceLow,
                Pitch = 0.88f
            },
            new()
            {
                Who = Townsfolk.Greta,
                Name = "Greta",
                Look = Look(1, "Sly", "Fair", "Slate", "Bob", "Auburn", [], "Apron", [Dye.Violet, Dye.Teal, Dye.Oat, Dye.Charcoal, Dye.Plum]),
                Scale = 1.04f,
                Breadth = 1.02f,
                Voice = SoundKind.VoiceMiddle,
                Pitch = 0.95f,
                Smudge = new Color(0.24f, 0.32f, 0.56f)
            },
            new()
            {
                Who = Townsfolk.Barnaby,
                Name = "Barnaby",
                Look = Look(0, "Grizzled", "Bronze", "Amber", "Gale", "Umber", [], "Neighbor", [Dye.Brown, Dye.Rust, Dye.Charcoal, Dye.Oat, Dye.Black]),
                Scale = 1.1f,
                Breadth = 1.2f,
                Voice = SoundKind.VoiceLow
            },
            new()
            {
                Who = Townsfolk.Perrin,
                Name = "Perrin",
                Look = Look(0, "Kindly", "Fair", "Hazel", "Curls", "Ash", [], "Apron", [Dye.White, Dye.Ochre, Dye.Cream, Dye.Oat, Dye.Brown]),
                Scale = 0.97f,
                Breadth = 1.06f,
                Voice = SoundKind.VoiceMiddle,
                Pitch = 1.24f,
                Smudge = new Color(0.98f, 0.95f, 0.88f)
            },
            new()
            {
                Who = Townsfolk.Alwin,
                Name = "Alwin",
                Look = Look(0, "Weathered", "Sand", "Slate", "Bandana", "Chestnut", [Dye.Oat, Dye.Oat], "Apron", [Dye.Tan, Dye.Slate, Dye.Cream, Dye.Moss, Dye.Brown]),
                Breadth = 1.14f,
                Voice = SoundKind.VoiceLow,
                Pitch = 1.06f
            },
            new()
            {
                Who = Townsfolk.Marnie,
                Name = "Marnie",
                Look = Look(1, "Keen", "Porcelain", "Hazel", "Buns", "Raven", [Dye.Gold], "Stationmaster", [Dye.Plum, Dye.Cream, Dye.Slate, Dye.Gold, Dye.Black]),
                Scale = 1.01f,
                Breadth = 0.94f,
                Voice = SoundKind.VoiceMiddle,
                Pitch = 1.1f,
                HasSpectacles = true,
                Smudge = new Color(0.12f, 0.13f, 0.26f)
            },
            new()
            {
                Who = Townsfolk.Fenner,
                Name = "Fenner",
                Look = Look(0, "Grizzled", "Honey", "Slate", "Crop", "Ash", [], "Apron", [Dye.Mist, Dye.Slate, Dye.Oat, Dye.Charcoal, Dye.Black]),
                Scale = 1.1f,
                Breadth = 1.2f,
                Voice = SoundKind.VoiceLow,
                Pitch = 0.84f,
                HasTools = true,
                Smudge = new Color(0.8f, 0.78f, 0.72f)
            },
            new()
            {
                Who = Townsfolk.Tobit,
                Name = "Tobit",
                Look = Look(0, "Venerable", "Peach", "Hazel", "Parted", "Snow", [], "Stationmaster", [Dye.Brown, Dye.Ochre, Dye.Charcoal, Dye.Gold, Dye.Brown]),
                Scale = 0.96f,
                Stoop = 0.15f,
                Voice = SoundKind.VoiceMiddle,
                Pitch = 0.86f,
                HasSpectacles = true
            },
            new()
            {
                Who = Townsfolk.Corwin,
                Name = "Corwin",
                Look = Look(0, "Venerable", "Bronze", "Sea", "Peaked cap", "Snow", [Dye.White, Dye.Navy, Dye.Gold], "Traveling Coat", [Dye.Navy, Dye.Cream, Dye.Slate, Dye.Silver, Dye.Black]),
                Scale = 1.08f,
                Stoop = 0.08f,
                Voice = SoundKind.VoiceLow,
                Pitch = 0.96f
            },
            new()
            {
                Who = Townsfolk.Hester,
                Name = "Hester",
                Look = Look(1, "Weathered", "Fair", "Sky", "Headscarf", "Honey", [Dye.Lemon, Dye.White], "Neighbor", [Dye.Ochre, Dye.White, Dye.Moss, Dye.Lemon, Dye.Brown]),
                Scale = 1.02f,
                Breadth = 1.14f,
                Voice = SoundKind.VoiceMiddle
            },
            new()
            {
                Who = Townsfolk.Osgood,
                Name = "Osgood",
                Look = Look(0, "Gentle", "Fair", "Leaf", "Straw hat", "Honey", [Dye.Tan, Dye.Crimson], "Neighbor", [Dye.Mist, Dye.Oat, Dye.Tan, Dye.Crimson, Dye.Brown]),
                Scale = 0.97f,
                Breadth = 1.12f,
                Voice = SoundKind.VoiceMiddle,
                Pitch = 0.92f
            },
            new()
            {
                Who = Townsfolk.Isolde,
                Name = "Isolde",
                Look = Look(1, "Stern", "Ebony", "Amber", "Ponytail", "Raven", [Dye.Orange], "Oilskin", [Dye.Charcoal, Dye.Rust, Dye.Black, Dye.Orange, Dye.Black]),
                Scale = 1.07f,
                Breadth = 0.96f,
                Voice = SoundKind.VoiceLow,
                Pitch = 1.24f,
                Smudge = new Color(0.1f, 0.09f, 0.09f)
            },
            new()
            {
                Who = Townsfolk.Basil,
                Name = "Basil",
                Look = Look(1, "Dreamy", "Sand", "Slate", "Long", "Ash", [], "Ranger", [Dye.Tan, Dye.Moss, Dye.Oat, Dye.Moss, Dye.Brown]),
                Scale = 1.08f,
                Breadth = 0.9f,
                Stoop = 0.08f,
                Voice = SoundKind.VoiceMiddle,
                Pitch = 0.92f,
                HasSpectacles = true
            },
            new()
            {
                Who = Townsfolk.Edda,
                Name = "Edda",
                Look = Look(1, "Sly", "Honey", "Violet", "Bow", "Umber", [Dye.Crimson], "Arcanist", [Dye.Crimson, Dye.Cream, Dye.Charcoal, Dye.Rose, Dye.Black]),
                Voice = SoundKind.VoiceHigh,
                Pitch = 0.92f
            },
            new()
            {
                Who = Townsfolk.Bettany,
                Name = "Bettany",
                Look = Look(1, "Cheery", "Bronze", "Chestnut", "Sun hat", "Umber", [Dye.Cream, Dye.Lemon], "Apron", [Dye.Lemon, Dye.White, Dye.Cream, Dye.Moss, Dye.Tan]),
                Scale = 0.96f,
                Breadth = 1.16f,
                Voice = SoundKind.VoiceHigh,
                Pitch = 1.02f,
                Load = FolkThing.Tray
            },
            new()
            {
                Who = Townsfolk.Aldous,
                Name = "Aldous",
                Look = Look(0, "Cheery", "Umber", "Amber", "Crop", "Raven", [], "Brawler", [Dye.Rust, Dye.Oat, Dye.Brown, Dye.Orange, Dye.Brown]),
                Scale = 1.05f,
                Breadth = 1.18f,
                Voice = SoundKind.VoiceLow,
                Pitch = 1.16f,
                HasTools = true,
                Smudge = new Color(0.6f, 0.36f, 0.22f)
            },
            new()
            {
                Who = Townsfolk.Yara,
                Name = "Yara",
                Look = Look(1, "Gentle", "Umber", "Leaf", "Curls", "Raven", [], "Apron", [Dye.Rust, Dye.Oat, Dye.Cream, Dye.Brown, Dye.Brown]),
                Scale = 0.99f,
                Voice = SoundKind.VoiceMiddle,
                Pitch = 1.14f,
                Smudge = new Color(0.64f, 0.42f, 0.32f)
            },
            new()
            {
                Who = Townsfolk.Ferris,
                Name = "Ferris",
                Look = Look(0, "Bright", "Fair", "Sky", "Tousled", "Copper", [], "Wayfarer", [Dye.Cyan, Dye.White, Dye.Slate, Dye.Coral, Dye.Brown]),
                Breadth = 0.91f,
                Voice = SoundKind.VoiceHigh,
                Pitch = 0.78f
            },
            new()
            {
                Who = Townsfolk.Orla,
                Name = "Orla",
                Look = Look(1, "Kindly", "Peach", "Amber", "Braid", "Flax", [Dye.Gold], "Ranger", [Dye.Gold, Dye.Brown, Dye.Charcoal, Dye.Black, Dye.Brown]),
                Scale = 0.98f,
                Breadth = 1.08f,
                Voice = SoundKind.VoiceMiddle,
                Pitch = 1.22f
            },
            new()
            {
                Who = Townsfolk.Silas,
                Name = "Silas",
                Look = Look(0, "Weathered", "Bronze", "Leaf", "Flat cap", "Umber", [Dye.Forest, Dye.Brown], "Ranger", [Dye.Forest, Dye.Brown, Dye.Tan, Dye.Oat, Dye.Brown]),
                Scale = 1.04f,
                Breadth = 0.95f,
                Voice = SoundKind.VoiceLow,
                Pitch = 1.1f
            },
            new()
            {
                Who = Townsfolk.Ronan,
                Name = "Ronan",
                Look = Look(0, "Gentle", "Honey", "Chestnut", "Ponytail", "Chestnut", [Dye.Azure], "Neighbor", [Dye.Azure, Dye.White, Dye.Brown, Dye.Oat, Dye.Brown]),
                Scale = 1.03f,
                Breadth = 1.05f,
                Voice = SoundKind.VoiceMiddle,
                Pitch = 0.96f,
                HasTools = true,
                Smudge = new Color(0.74f, 0.6f, 0.42f)
            },
            new()
            {
                Who = Townsfolk.Elsbeth,
                Name = "Elsbeth",
                Look = Look(1, "Bright", "Porcelain", "Leaf", "Bob", "Flame", [], "Wayfarer", [Dye.Green, Dye.Cream, Dye.Tan, Dye.Lemon, Dye.Brown]),
                Scale = 0.97f,
                Voice = SoundKind.VoiceHigh,
                Pitch = 0.88f,
                Smudge = new Color(0.2f, 0.46f, 0.34f)
            },
            new()
            {
                Who = Townsfolk.Ingram,
                Name = "Ingram",
                Look = Look(0, "Dreamy", "Ebony", "Slate", "Long", "Ash", [], "Arcanist", [Dye.Teal, Dye.Oat, Dye.Rust, Dye.Ochre, Dye.Brown]),
                Scale = 1.1f,
                Breadth = 0.93f,
                Stoop = 0.12f,
                Voice = SoundKind.VoiceLow,
                Pitch = 1.02f
            },
            new()
            {
                Who = Townsfolk.Merle,
                Name = "Merle",
                Look = Look(1, "Calm", "Sand", "Leaf", "Pointed hat", "Raven", [Dye.Forest, Dye.Lime, Dye.Tan], "Arcanist", [Dye.Forest, Dye.Cream, Dye.Lime, Dye.Moss, Dye.Brown]),
                Voice = SoundKind.VoiceMiddle,
                Pitch = 1.08f
            },
            new()
            {
                Who = Townsfolk.Sunniva,
                Name = "Sunniva",
                Look = Look(1, "Keen", "Fair", "Sky", "Ponytail", "Flax", [Dye.Coral], "Stationmaster", [Dye.Azure, Dye.Cream, Dye.Navy, Dye.White, Dye.Brown]),
                Scale = 1.04f,
                Breadth = 0.96f,
                Voice = SoundKind.VoiceMiddle,
                Pitch = 1.18f,
                HasSpectacles = true
            },
            new()
            {
                Who = Townsfolk.Thane,
                Name = "Thane",
                Look = Look(0, "Weathered", "Porcelain", "Slate", "Flat cap", "Snow", [Dye.Slate, Dye.Charcoal], "Ranger", [Dye.Mist, Dye.Slate, Dye.Charcoal, Dye.Oat, Dye.Black]),
                Scale = 1.14f,
                Breadth = 1.1f,
                Voice = SoundKind.VoiceLow,
                Pitch = 0.78f
            },
            new()
            {
                Who = Townsfolk.Mabel,
                Name = "Mabel",
                Look = Look(1, "Freckled", "Honey", "Hazel", "Ponytail", "Auburn", [Dye.Teal], "Brawler", [Dye.Teal, Dye.Oat, Dye.Brown, Dye.Tan, Dye.Cream]),
                Breadth = 1.1f,
                Voice = SoundKind.VoiceMiddle,
                Pitch = 1.02f,
                HasTools = true
            },
            new()
            {
                Who = Townsfolk.Leopold,
                Name = "Leopold",
                Look = Look(0, "Keen", "Peach", "Chestnut", "Parted", "Raven", [], "Traveling Coat", [Dye.Ochre, Dye.Cream, Dye.Brown, Dye.Rust, Dye.Brown]),
                Scale = 1.02f,
                Breadth = 0.9f,
                Voice = SoundKind.VoiceMiddle,
                Pitch = 1.04f,
                HasSpectacles = true,
                Smudge = new Color(0.12f, 0.13f, 0.26f)
            },
            new()
            {
                Who = Townsfolk.Philippa,
                Name = "Philippa",
                Look = Look(1, "Kindly", "Bronze", "Chestnut", "Buns", "Umber", [Dye.Rose], "Cadet", [Dye.Crimson, Dye.Charcoal, Dye.Gold, Dye.White, Dye.Black]),
                Scale = 0.97f,
                Breadth = 1.1f,
                Voice = SoundKind.VoiceMiddle,
                Pitch = 1.12f
            },
            new()
            {
                Who = Townsfolk.Coralie,
                Name = "Coralie",
                Look = Look(1, "Dreamy", "Umber", "Sea", "Long", "Raven", [], "Neighbor", [Dye.Coral, Dye.White, Dye.Teal, Dye.Cyan, Dye.Tan]),
                Scale = 1.02f,
                Breadth = 0.95f,
                Voice = SoundKind.VoiceHigh,
                Pitch = 0.9f
            },
            new()
            {
                Who = Townsfolk.Agnes,
                Name = "Agnes",
                Look = Look(1, "Venerable", "Ebony", "Hazel", "Bob", "Snow", [], "Neighbor", [Dye.Violet, Dye.Cream, Dye.Plum, Dye.Rose, Dye.Brown]),
                Scale = 0.92f,
                Breadth = 1.14f,
                Stoop = 0.2f,
                Voice = SoundKind.VoiceMiddle,
                Pitch = 0.88f,
                HasSpectacles = true
            },
            new()
            {
                Who = Townsfolk.Barrow,
                Name = "Barrow",
                Look = Look(0, "Stern", "Fair", "Sky", "Oilskin hat", "Raven", [Dye.Slate, Dye.Black], "Oilskin", [Dye.Navy, Dye.Cream, Dye.Black, Dye.Slate, Dye.Black]),
                Scale = 1.13f,
                Breadth = 1.12f,
                Voice = SoundKind.VoiceLow,
                Pitch = 0.8f
            },
            new()
            {
                Who = Townsfolk.Tuck,
                Name = "Tuck",
                Look = Look(0, "Calm", "Fair", "Sky", "Tousled", "Raven", [], "Oilskin", [Dye.Forest, Dye.Cream, Dye.Charcoal, Dye.Black, Dye.Black]),
                Scale = 0.93f,
                Breadth = 1.2f,
                Voice = SoundKind.VoiceMiddle,
                Pitch = 0.84f
            },
            new()
            {
                Who = Townsfolk.Lucan,
                Name = "Lucan",
                Look = Look(0, "Sly", "Porcelain", "Violet", "Braid", "Umber", [Dye.Violet], "Drifter", [Dye.Violet, Dye.Cream, Dye.Black, Dye.Silver, Dye.Black]),
                Scale = 1.06f,
                Breadth = 0.92f,
                Voice = SoundKind.VoiceMiddle
            },
            new()
            {
                Who = Townsfolk.Pell,
                Name = "Mr. Pell",
                Look = Look(0, "Cheery", "Peach", "Slate", "Parted", "Auburn", [], "Apron", [Dye.White, Dye.Crimson, Dye.White, Dye.Charcoal, Dye.Black]),
                Scale = 0.98f,
                Breadth = 1.08f,
                Voice = SoundKind.VoiceMiddle,
                Pitch = 1.1f
            },
            new()
            {
                Who = Townsfolk.Isaura,
                Name = "Isaura",
                Look = Look(1, "Gentle", "Bronze", "Sea", "Beret", "Umber", [Dye.Azure, Dye.Cream], "Apron", [Dye.Cream, Dye.Azure, Dye.White, Dye.Slate, Dye.Brown]),
                Breadth = 0.97f,
                Voice = SoundKind.VoiceMiddle,
                Pitch = 1.16f,
                Smudge = new Color(0.24f, 0.45f, 0.7f)
            },
            new()
            {
                Who = Townsfolk.Dunstan,
                Name = "Dunstan",
                Look = Look(0, "Grizzled", "Umber", "Chestnut", "Curls", "Snow", [], "Oilskin", [Dye.Scarlet, Dye.White, Dye.Navy, Dye.White, Dye.Black]),
                Scale = 1.03f,
                Breadth = 1.2f,
                Voice = SoundKind.VoiceLow,
                Pitch = 0.92f,
                Smudge = new Color(0.8f, 0.24f, 0.17f)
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
