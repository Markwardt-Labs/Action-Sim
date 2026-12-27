namespace Markwardt.LingeringSky;

/// <summary>Everything a player can pick from to make their hero their own, and what an appearance means in it.</summary>
internal interface IWardrobe
{
    /// <summary>The colors of skin.</summary>
    IReadOnlyList<Swatch> Skins { get; }

    /// <summary>The colors of eyes.</summary>
    IReadOnlyList<Swatch> EyeColors { get; }

    /// <summary>The colors of hair.</summary>
    IReadOnlyList<Swatch> HairColors { get; }

    /// <summary>The dyes of the parts of outfits, hats and helmets.</summary>
    IReadOnlyList<Swatch> Dyes { get; }

    /// <summary>The faces.</summary>
    IReadOnlyList<FaceStyle> Faces { get; }

    /// <summary>The ways to wear the hair, hats and helmets among them.</summary>
    IReadOnlyList<HairStyle> Hairs { get; }

    /// <summary>The outfits.</summary>
    IReadOnlyList<OutfitStyle> Outfits { get; }

    /// <summary>What a hero looks like before its player changed anything.</summary>
    Appearance Starter { get; }

    /// <summary>Gets the face of an appearance.</summary>
    /// <param name="look">The appearance.</param>
    /// <returns>The face.</returns>
    FaceStyle Face(Appearance look);

    /// <summary>Gets how the hair of an appearance is worn.</summary>
    /// <param name="look">The appearance.</param>
    /// <returns>The way the hair is worn.</returns>
    HairStyle Hair(Appearance look);

    /// <summary>Gets the outfit of an appearance.</summary>
    /// <param name="look">The appearance.</param>
    /// <returns>The outfit.</returns>
    OutfitStyle Outfit(Appearance look);

    /// <summary>Gets the colors a part can be given.</summary>
    /// <param name="part">A part that is a color.</param>
    /// <returns>The colors, or none for a part that is no color.</returns>
    IReadOnlyList<Swatch> Colors(LookPart part);

    /// <summary>Gets the color an appearance gives a part.</summary>
    /// <param name="look">The appearance.</param>
    /// <param name="part">A part that is a color.</param>
    /// <returns>The color.</returns>
    Color Color(Appearance look, LookPart part);

    /// <summary>Gets the color a player is known by, which is that of the first part of their outfit.</summary>
    /// <param name="look">The appearance.</param>
    /// <returns>The color.</returns>
    Color Tint(Appearance look);

    /// <summary>Tells how many choices there are for a part.</summary>
    /// <param name="part">The part.</param>
    /// <returns>The number of choices.</returns>
    int Count(LookPart part);

    /// <summary>Tells which choices a player is offered for a part. What is left out is worn by the people of the story only, though a look that asks for it still gets it.</summary>
    /// <param name="part">The part.</param>
    /// <returns>The numbers of the choices, in order.</returns>
    IReadOnlyList<int> Offered(LookPart part);

    /// <summary>Tells which body an appearance has, and with it which hair and outfits are made for it.</summary>
    /// <param name="look">The appearance.</param>
    /// <returns>What is made for it.</returns>
    Fashion BodyOf(Appearance look);

    /// <summary>Tells which body a choice is made for.</summary>
    /// <param name="part">The part.</param>
    /// <param name="choice">The number of the choice.</param>
    /// <returns>The body, or null when it goes with either, as everything but hair and outfits does.</returns>
    Fashion? MadeFor(LookPart part, int choice);

    /// <summary>Makes a choice. Another outfit, or another way to wear the hair, comes in the colors it has by itself.</summary>
    /// <param name="look">The appearance so far.</param>
    /// <param name="part">The part chosen for.</param>
    /// <param name="choice">The number chosen, which wraps around.</param>
    /// <returns>The appearance with the choice made.</returns>
    Appearance Pick(Appearance look, LookPart part, int choice);

    /// <summary>Puts clothes from the story on a hero, over what the player chose.</summary>
    /// <param name="look">What the player chose.</param>
    /// <param name="dress">What the hero wears.</param>
    /// <returns>The appearance in those clothes.</returns>
    Appearance Wear(Appearance look, Dress dress);

    /// <summary>Makes every choice by chance, with hair and an outfit made for the body.</summary>
    /// <param name="random">Where the chance comes from.</param>
    /// <returns>The appearance.</returns>
    Appearance Shuffle(Random random);
}

/// <inheritdoc cref="IWardrobe" />
internal sealed class Wardrobe : IWardrobe
{
    /// <summary>Lays out the wardrobe.</summary>
    public Wardrobe()
    {
        Faces = new FaceBook().All;
        Hairs = new HairBook().All;
        Outfits = new OutfitBook().All;
        Starter = Pick(Pick(Appearance.Plain.With(LookPart.Skin, 2).With(LookPart.HairColor, 3).With(LookPart.Eyes, 2), LookPart.Hair, 0), LookPart.Outfit, 0);
    }

    private readonly LookPart[] headParts = [LookPart.HeadFirst, LookPart.HeadSecond, LookPart.HeadThird];
    private readonly LookPart[] outfitParts = [LookPart.OutfitFirst, LookPart.OutfitSecond, LookPart.OutfitThird, LookPart.OutfitFourth, LookPart.OutfitFifth];

    /// <inheritdoc />
    public IReadOnlyList<Swatch> Skins { get; } =
    [
        new("Porcelain", new Color(0.98f, 0.8f, 0.69f)),
        new("Fair", new Color(0.975f, 0.735f, 0.585f)),
        new("Peach", new Color(0.93f, 0.665f, 0.505f)),
        new("Sand", new Color(0.86f, 0.6f, 0.44f)),
        new("Honey", new Color(0.76f, 0.51f, 0.355f)),
        new("Bronze", new Color(0.63f, 0.41f, 0.285f)),
        new("Umber", new Color(0.475f, 0.3f, 0.215f)),
        new("Ebony", new Color(0.34f, 0.215f, 0.165f))
    ];

    /// <inheritdoc />
    public IReadOnlyList<Swatch> EyeColors { get; } =
    [
        new("Sky", new Color(0.22f, 0.58f, 0.96f)),
        new("Sea", new Color(0.12f, 0.72f, 0.74f)),
        new("Leaf", new Color(0.28f, 0.7f, 0.34f)),
        new("Hazel", new Color(0.62f, 0.5f, 0.24f)),
        new("Amber", new Color(0.95f, 0.64f, 0.14f)),
        new("Chestnut", new Color(0.52f, 0.3f, 0.17f)),
        new("Rose", new Color(0.9f, 0.34f, 0.5f)),
        new("Violet", new Color(0.6f, 0.4f, 0.92f)),
        new("Ruby", new Color(0.86f, 0.18f, 0.24f)),
        new("Slate", new Color(0.44f, 0.5f, 0.6f))
    ];

    /// <inheritdoc />
    public IReadOnlyList<Swatch> HairColors { get; } =
    [
        new("Raven", new Color(0.17f, 0.17f, 0.19f)),
        new("Umber", new Color(0.31f, 0.21f, 0.15f)),
        new("Chestnut", new Color(0.5f, 0.33f, 0.18f)),
        new("Auburn", new Color(0.46f, 0.19f, 0.16f)),
        new("Copper", new Color(0.74f, 0.4f, 0.17f)),
        new("Flame", new Color(0.78f, 0.21f, 0.15f)),
        new("Honey", new Color(0.74f, 0.52f, 0.23f)),
        new("Flax", new Color(0.86f, 0.77f, 0.5f)),
        new("Ash", new Color(0.66f, 0.62f, 0.6f)),
        new("Snow", new Color(0.88f, 0.88f, 0.92f)),
        new("Rose", new Color(0.87f, 0.5f, 0.6f)),
        new("Lilac", new Color(0.66f, 0.61f, 0.76f)),
        new("Ocean", new Color(0.27f, 0.43f, 0.74f)),
        new("Mint", new Color(0.5f, 0.76f, 0.66f)),
        new("Midnight", new Color(0.2f, 0.22f, 0.38f)),
        new("Moss", new Color(0.3f, 0.42f, 0.26f))
    ];

    /// <inheritdoc />
    public IReadOnlyList<Swatch> Dyes { get; } =
    [
        new(nameof(Dye.White), new Color(0.94f, 0.94f, 0.92f)),
        new(nameof(Dye.Cream), new Color(0.91f, 0.89f, 0.79f)),
        new(nameof(Dye.Silver), new Color(0.75f, 0.77f, 0.8f)),
        new(nameof(Dye.Slate), new Color(0.43f, 0.46f, 0.53f)),
        new(nameof(Dye.Charcoal), new Color(0.24f, 0.24f, 0.28f)),
        new(nameof(Dye.Black), new Color(0.14f, 0.14f, 0.16f)),
        new(nameof(Dye.Crimson), new Color(0.72f, 0.13f, 0.16f)),
        new(nameof(Dye.Scarlet), new Color(0.86f, 0.25f, 0.17f)),
        new(nameof(Dye.Coral), new Color(0.93f, 0.5f, 0.42f)),
        new(nameof(Dye.Rose), new Color(0.9f, 0.48f, 0.56f)),
        new(nameof(Dye.Orange), new Color(0.93f, 0.53f, 0.17f)),
        new(nameof(Dye.Gold), new Color(0.95f, 0.74f, 0.24f)),
        new(nameof(Dye.Lemon), new Color(0.94f, 0.87f, 0.46f)),
        new(nameof(Dye.Lime), new Color(0.63f, 0.77f, 0.33f)),
        new(nameof(Dye.Green), new Color(0.26f, 0.57f, 0.37f)),
        new(nameof(Dye.Forest), new Color(0.2f, 0.37f, 0.27f)),
        new(nameof(Dye.Teal), new Color(0.17f, 0.51f, 0.53f)),
        new(nameof(Dye.Cyan), new Color(0.41f, 0.75f, 0.84f)),
        new(nameof(Dye.Azure), new Color(0.24f, 0.45f, 0.79f)),
        new(nameof(Dye.Navy), new Color(0.21f, 0.24f, 0.42f)),
        new(nameof(Dye.Violet), new Color(0.47f, 0.35f, 0.7f)),
        new(nameof(Dye.Plum), new Color(0.38f, 0.22f, 0.42f)),
        new(nameof(Dye.Brown), new Color(0.42f, 0.29f, 0.2f)),
        new(nameof(Dye.Tan), new Color(0.74f, 0.6f, 0.43f)),
        new(nameof(Dye.Moss), new Color(0.41f, 0.43f, 0.29f)),
        new(nameof(Dye.Rust), new Color(0.61f, 0.33f, 0.21f)),
        new(nameof(Dye.Mist), new Color(0.47f, 0.55f, 0.6f)),
        new(nameof(Dye.Oat), new Color(0.8f, 0.72f, 0.58f)),
        new(nameof(Dye.Ochre), new Color(0.75f, 0.56f, 0.25f))
    ];

    /// <inheritdoc />
    public IReadOnlyList<FaceStyle> Faces { get; }

    /// <inheritdoc />
    public IReadOnlyList<HairStyle> Hairs { get; }

    /// <inheritdoc />
    public IReadOnlyList<OutfitStyle> Outfits { get; }

    /// <inheritdoc />
    public Appearance Starter { get; }

    /// <inheritdoc />
    public FaceStyle Face(Appearance look)
        => Faces[look[LookPart.Face] % Faces.Count];

    /// <inheritdoc />
    public HairStyle Hair(Appearance look)
        => Hairs[look[LookPart.Hair] % Hairs.Count];

    /// <inheritdoc />
    public OutfitStyle Outfit(Appearance look)
        => Outfits[look[LookPart.Outfit] % Outfits.Count];

    /// <inheritdoc />
    public IReadOnlyList<Swatch> Colors(LookPart part)
        => part switch
        {
            LookPart.Eyes => EyeColors,
            LookPart.Skin => Skins,
            LookPart.HairColor => HairColors,
            LookPart.Body or LookPart.Face or LookPart.Hair or LookPart.Outfit => [],
            _ => Dyes
        };

    /// <inheritdoc />
    public Color Color(Appearance look, LookPart part)
        => Colors(part) is { Count: > 0 } colors ? colors[look[part] % colors.Count].Color : Godot.Colors.White;

    /// <inheritdoc />
    public Color Tint(Appearance look)
        => Color(look, LookPart.OutfitFirst);

    /// <inheritdoc />
    public int Count(LookPart part)
        => part switch
        {
            LookPart.Body => 2,
            LookPart.Face => Faces.Count,
            LookPart.Hair => Hairs.Count,
            LookPart.Outfit => Outfits.Count,
            _ => Colors(part).Count
        };

    /// <inheritdoc />
    public Fashion BodyOf(Appearance look)
        => (Fashion)(look[LookPart.Body] % Count(LookPart.Body));

    /// <inheritdoc />
    public Fashion? MadeFor(LookPart part, int choice)
        => part switch
        {
            LookPart.Hair => Hairs[choice].Fashion,
            LookPart.Outfit => Outfits[choice].Fashion,
            _ => null
        };

    /// <inheritdoc />
    public Appearance Pick(Appearance look, LookPart part, int choice)
    {
        Appearance picked = look.With(part, Mathf.PosMod(choice, Count(part)));

        if (part == LookPart.Hair)
        {
            picked = Dyed(picked, headParts, Hair(picked).Parts);
        }
        else if (part == LookPart.Outfit)
        {
            picked = Dyed(picked, outfitParts, Outfit(picked).Parts);
        }

        return picked;
    }

    /// <inheritdoc />
    public Appearance Wear(Appearance look, Dress dress)
        => dress switch
        {
            Dress.Apron => Pick(look, LookPart.Outfit, Place(Outfits, "Apron")),
            Dress.Oilskin => Pick(Pick(look, LookPart.Outfit, Place(Outfits, "Oilskin")), LookPart.Hair, Place(Hairs, "Oilskin hat")),
            Dress.TravelingCoat => Pick(look, LookPart.Outfit, Place(Outfits, "Traveling Coat")),
            _ => look
        };

    /// <inheritdoc />
    public IReadOnlyList<int> Offered(LookPart part)
        => [.. Enumerable.Range(0, Count(part)).Where(choice => part switch
        {
            LookPart.Hair => Hairs[choice].IsOffered,
            LookPart.Outfit => Outfits[choice].IsOffered,
            _ => true
        })];

    /// <inheritdoc />
    public Appearance Shuffle(Random random)
    {
        Appearance look = Appearance.Plain;

        foreach (LookPart part in new[] { LookPart.Body, LookPart.Face, LookPart.Eyes, LookPart.Skin, LookPart.HairColor, LookPart.Hair, LookPart.Outfit })
        {
            int[] offered = [.. Offered(part).Where(choice => MadeFor(part, choice) is not { } fashion || fashion == BodyOf(look))];
            look = Pick(look, part, offered[random.Next(offered.Length)]);
        }

        foreach (LookPart part in headParts.Concat(outfitParts))
        {
            if (random.Next(2) == 0)
            {
                look = Pick(look, part, random.Next(Count(part)));
            }
        }

        return look;
    }

    private int Place(IReadOnlyList<OutfitStyle> styles, string name)
        => styles.TakeWhile(style => style.Name != name).Count();

    private int Place(IReadOnlyList<HairStyle> styles, string name)
        => styles.TakeWhile(style => style.Name != name).Count();

    private Appearance Dyed(Appearance look, LookPart[] slots, IReadOnlyList<GarmentPart> parts)
    {
        for (int index = 0; index < slots.Length; index++)
        {
            look = look.With(slots[index], index < parts.Count ? (int)parts[index].Dye : 0);
        }

        return look;
    }
}
