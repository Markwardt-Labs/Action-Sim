namespace Markwardt.LingeringSky;

/// <summary>What a hero looks like, as the choices of its player: how they are written and sent, and what the wardrobe makes of them.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class LookTests(Node testScene) : TestClass(testScene)
{
    private readonly Wardrobe wardrobe = new();
    private readonly LookPart[] headParts = [LookPart.HeadFirst, LookPart.HeadSecond, LookPart.HeadThird];
    private readonly LookPart[] outfitParts = [LookPart.OutfitFirst, LookPart.OutfitSecond, LookPart.OutfitThird, LookPart.OutfitFourth, LookPart.OutfitFifth];
    private readonly LookPart[] lists = [LookPart.Body, LookPart.Face, LookPart.Hair, LookPart.Outfit];

    /// <summary>An appearance is a number for each choice, which is one byte when it is sent and two digits when it is written, and two with the same choices are the same.</summary>
    [Test]
    public void AnAppearanceIsItsChoices()
    {
        LookPart[] parts = Enum.GetValues<LookPart>();
        Appearance.Size.ShouldBe(parts.Length);
        Appearance.Plain.Code.ShouldBe(new string('0', parts.Length * 2));
        Appearance.Plain.Bytes.Length.ShouldBe(parts.Length);
        parts.ShouldAllBe(part => Appearance.Plain[part] == 0);
        Appearance look = Appearance.Plain;

        foreach (LookPart part in parts)
        {
            look = look.With(part, 200 - (int)part);
        }

        foreach (LookPart part in parts)
        {
            look[part].ShouldBe(200 - (int)part, part.ToString());
            look.Bytes.Span[(int)part].ShouldBe((byte)(200 - (int)part), part.ToString());
        }

        look.Code.Length.ShouldBe(parts.Length * 2);
        look.With(LookPart.Face, 3)[LookPart.Face].ShouldBe(3);
        look.With(LookPart.Face, 3)[LookPart.Body].ShouldBe(look[LookPart.Body]);
        look.With(LookPart.Face, 3)[LookPart.Eyes].ShouldBe(look[LookPart.Eyes]);
        look[LookPart.Face].ShouldBe(199);
        look.With(LookPart.Skin, 259)[LookPart.Skin].ShouldBe(3);
        look.With(LookPart.Skin, -1)[LookPart.Skin].ShouldBe(255);
        look.With(LookPart.OutfitFifth, 9)[LookPart.OutfitFifth].ShouldBe(9);

        Appearance.Read(look.Bytes.Span).ShouldBe(look);
        Appearance.Parse(look.Code).ShouldBe(look);
        Appearance.Plain.With(LookPart.Hair, 4).ShouldBe(Appearance.Plain.With(LookPart.Hair, 4));
        Appearance.Plain.With(LookPart.Hair, 4).GetHashCode().ShouldBe(Appearance.Plain.With(LookPart.Hair, 4).GetHashCode());
        Appearance.Plain.With(LookPart.Hair, 4).ShouldNotBe(Appearance.Plain.With(LookPart.Hair, 5));
        Appearance.Plain.With(LookPart.Hair, 4).With(LookPart.Hair, 0).ShouldBe(Appearance.Plain);
    }

    /// <summary>Whatever is sent or written reads as an appearance: too much is cut off, too little is filled up, and what is no digit is passed over.</summary>
    [Test]
    public void WhateverArrivesReadsAsAnAppearance()
    {
        Appearance.Read([]).ShouldBe(Appearance.Plain);
        Appearance.Read([1, 2]).ShouldBe(Appearance.Plain.With(LookPart.Body, 1).With(LookPart.Face, 2));
        byte[] many = [.. Enumerable.Range(1, 200).Select(number => (byte)number)];
        Appearance cut = Appearance.Read(many);
        cut.Bytes.ToArray().ShouldBe(many[..Appearance.Size]);
        cut[LookPart.OutfitFifth].ShouldBe(Appearance.Size);

        Appearance.Parse(null).ShouldBe(Appearance.Plain);
        Appearance.Parse("").ShouldBe(Appearance.Plain);
        Appearance.Parse("not a look").ShouldBe(Appearance.Plain);
        Appearance.Parse("zz").ShouldBe(Appearance.Plain);
        Appearance.Parse("0102").ShouldBe(Appearance.Plain.With(LookPart.Body, 1).With(LookPart.Face, 2));
        Appearance.Parse("01020").ShouldBe(Appearance.Parse("0102"));
        Appearance.Parse("ff0a").ShouldBe(Appearance.Parse("FF0A"));
        Appearance.Parse("ff0a")[LookPart.Body].ShouldBe(255);
        Appearance.Parse("ff0a")[LookPart.Face].ShouldBe(10);
        Appearance.Parse(" 01-02 ").ShouldBe(Appearance.Parse("0102"));
        Appearance.Parse(new string('7', 400)).Code.ShouldBe(new string('7', Appearance.Size * 2));
    }

    /// <summary>
    /// The wardrobe holds together: every list has choices with names of their own, there is a dye for each of its names, every
    /// outfit has parts to give colors to and one that lights up, and hats and helmets are among the ways to wear the hair.
    /// </summary>
    [Test]
    public void TheWardrobeHoldsTogether()
    {
        foreach ((string name, IReadOnlyList<Swatch> colors) in new[] { ("skins", wardrobe.Skins), ("eyes", wardrobe.EyeColors), ("hair colors", wardrobe.HairColors), ("dyes", wardrobe.Dyes) })
        {
            colors.Count.ShouldBeGreaterThanOrEqualTo(8, name);
            colors.Count.ShouldBeLessThanOrEqualTo(256, name);
            colors.Select(color => color.Name).Distinct().Count().ShouldBe(colors.Count, name);
            colors.Select(color => color.Color).Distinct().Count().ShouldBe(colors.Count, name);
            colors.ShouldAllBe(color => color.Name.Length > 0 && color.Color.A == 1, name);
        }

        wardrobe.Dyes.Select(dye => dye.Name).ShouldBe(Enum.GetNames<Dye>());
        wardrobe.Faces.Count.ShouldBeGreaterThanOrEqualTo(6);
        wardrobe.Faces.Select(face => face.Name).Distinct().Count().ShouldBe(wardrobe.Faces.Count);
        wardrobe.Faces.Distinct().Count().ShouldBe(wardrobe.Faces.Count);
        wardrobe.Hairs.Count.ShouldBeGreaterThanOrEqualTo(16);
        wardrobe.Hairs.Select(hair => hair.Name).Distinct().Count().ShouldBe(wardrobe.Hairs.Count);
        wardrobe.Outfits.Count.ShouldBeGreaterThanOrEqualTo(6);
        wardrobe.Outfits.Select(outfit => outfit.Name).Distinct().Count().ShouldBe(wardrobe.Outfits.Count);

        foreach (OutfitStyle outfit in wardrobe.Outfits)
        {
            outfit.Parts.Count.ShouldBeInRange(2, outfitParts.Length, outfit.Name);
            outfit.Accent.ShouldBeInRange(0, outfit.Parts.Count - 1, outfit.Name);
            outfit.Parts.Select(part => part.Name).Distinct().Count().ShouldBe(outfit.Parts.Count, outfit.Name);
            outfit.Parts.ShouldAllBe(part => part.Name.Length > 0 && Enum.IsDefined(part.Dye), outfit.Name);
        }

        foreach (HairStyle hair in wardrobe.Hairs)
        {
            hair.Parts.Count.ShouldBeInRange(0, headParts.Length, hair.Name);
            hair.Parts.Select(part => part.Name).Distinct().Count().ShouldBe(hair.Parts.Count, hair.Name);
            hair.Parts.ShouldAllBe(part => part.Name.Length > 0 && Enum.IsDefined(part.Dye), hair.Name);
        }

        // Hair alone has no parts to dye; hats and helmets have, and most have several.
        wardrobe.Hairs.Count(hair => hair.Parts.Count == 0).ShouldBeGreaterThanOrEqualTo(6);
        wardrobe.Hairs.Count(hair => hair.Parts.Count > 0).ShouldBeGreaterThanOrEqualTo(8);
        wardrobe.Hairs.Count(hair => hair.Parts.Count > 1).ShouldBeGreaterThanOrEqualTo(6);
        wardrobe.Hairs.Count(hair => hair.Name.Contains("helm", StringComparison.Ordinal)).ShouldBeGreaterThanOrEqualTo(2);
        wardrobe.Hairs.Count(hair => hair.Name.Contains("hat", StringComparison.Ordinal) || hair.Name.Contains("cap", StringComparison.Ordinal)).ShouldBeGreaterThanOrEqualTo(2);

        wardrobe.Count(LookPart.Body).ShouldBe(2);
        wardrobe.Count(LookPart.Face).ShouldBe(wardrobe.Faces.Count);
        wardrobe.Count(LookPart.Eyes).ShouldBe(wardrobe.EyeColors.Count);
        wardrobe.Count(LookPart.Skin).ShouldBe(wardrobe.Skins.Count);
        wardrobe.Count(LookPart.Hair).ShouldBe(wardrobe.Hairs.Count);
        wardrobe.Count(LookPart.HairColor).ShouldBe(wardrobe.HairColors.Count);
        wardrobe.Count(LookPart.Outfit).ShouldBe(wardrobe.Outfits.Count);
        wardrobe.Colors(LookPart.Eyes).ShouldBeSameAs(wardrobe.EyeColors);
        wardrobe.Colors(LookPart.Skin).ShouldBeSameAs(wardrobe.Skins);
        wardrobe.Colors(LookPart.HairColor).ShouldBeSameAs(wardrobe.HairColors);

        foreach (LookPart part in headParts.Concat(outfitParts))
        {
            wardrobe.Colors(part).ShouldBeSameAs(wardrobe.Dyes, part.ToString());
            wardrobe.Count(part).ShouldBe(wardrobe.Dyes.Count, part.ToString());
        }

        foreach (LookPart part in lists)
        {
            wardrobe.Colors(part).ShouldBeEmpty(part.ToString());
            wardrobe.Color(wardrobe.Starter, part).ShouldBe(Colors.White, part.ToString());
        }
    }

    /// <summary>Every number means something, since each list goes around: nothing a stranger sends can ask for what is not there.</summary>
    [Test]
    public void EveryNumberMeansSomething()
    {
        Appearance hostile = Appearance.Read([.. Enumerable.Repeat((byte)255, Appearance.Size)]);
        wardrobe.Face(hostile).ShouldBeSameAs(wardrobe.Faces[255 % wardrobe.Faces.Count]);
        wardrobe.Hair(hostile).ShouldBeSameAs(wardrobe.Hairs[255 % wardrobe.Hairs.Count]);
        wardrobe.Outfit(hostile).ShouldBeSameAs(wardrobe.Outfits[255 % wardrobe.Outfits.Count]);
        wardrobe.Color(hostile, LookPart.Skin).ShouldBe(wardrobe.Skins[255 % wardrobe.Skins.Count].Color);
        wardrobe.Color(hostile, LookPart.Eyes).ShouldBe(wardrobe.EyeColors[255 % wardrobe.EyeColors.Count].Color);
        wardrobe.Color(hostile, LookPart.HairColor).ShouldBe(wardrobe.HairColors[255 % wardrobe.HairColors.Count].Color);
        wardrobe.Color(hostile, LookPart.HeadThird).ShouldBe(wardrobe.Dyes[255 % wardrobe.Dyes.Count].Color);
        wardrobe.Tint(hostile).ShouldBe(wardrobe.Dyes[255 % wardrobe.Dyes.Count].Color);

        for (int number = 0; number < 256; number++)
        {
            Appearance look = Appearance.Plain.With(LookPart.Face, number).With(LookPart.Hair, number).With(LookPart.Outfit, number).With(LookPart.OutfitFirst, number);
            wardrobe.Face(look).ShouldBeSameAs(wardrobe.Faces[number % wardrobe.Faces.Count]);
            wardrobe.Hair(look).ShouldBeSameAs(wardrobe.Hairs[number % wardrobe.Hairs.Count]);
            wardrobe.Outfit(look).ShouldBeSameAs(wardrobe.Outfits[number % wardrobe.Outfits.Count]);
            wardrobe.Tint(look).ShouldBe(wardrobe.Dyes[number % wardrobe.Dyes.Count].Color);
        }
    }

    /// <summary>
    /// A choice goes around the ends of its list and leaves the other choices alone, except that another outfit, or another way to
    /// wear the hair, comes in the colors it has by itself. The look a hero starts with is the first of each in those colors.
    /// </summary>
    [Test]
    public void AChoiceIsMade()
    {
        Appearance starter = wardrobe.Starter;
        wardrobe.Hair(starter).ShouldBeSameAs(wardrobe.Hairs[0]);
        wardrobe.Outfit(starter).ShouldBeSameAs(wardrobe.Outfits[0]);
        starter[LookPart.Body].ShouldBe(0);
        starter[LookPart.Face].ShouldBe(0);
        wardrobe.Tint(starter).ShouldBe(wardrobe.Dyes[(int)wardrobe.Outfits[0].Parts[0].Dye].Color);
        wardrobe.Tint(starter).ShouldBe(wardrobe.Color(starter, LookPart.OutfitFirst));

        foreach (LookPart part in Enum.GetValues<LookPart>())
        {
            int count = wardrobe.Count(part);
            count.ShouldBeGreaterThan(1, part.ToString());
            wardrobe.Pick(starter, part, count + 1)[part].ShouldBe(1, part.ToString());
            wardrobe.Pick(starter, part, -1)[part].ShouldBe(count - 1, part.ToString());
            wardrobe.Pick(starter, part, count)[part].ShouldBe(0, part.ToString());
            Appearance picked = wardrobe.Pick(starter, part, 1);

            foreach (LookPart other in Enum.GetValues<LookPart>())
            {
                bool follows = (part == LookPart.Hair && headParts.Contains(other)) || (part == LookPart.Outfit && outfitParts.Contains(other));

                if (other != part && !follows)
                {
                    picked[other].ShouldBe(starter[other], $"{other} after {part}");
                }
            }
        }

        for (int outfit = 0; outfit < wardrobe.Outfits.Count; outfit++)
        {
            Appearance dyed = wardrobe.Pick(starter.With(LookPart.OutfitFifth, 7).With(LookPart.OutfitFirst, 7), LookPart.Outfit, outfit);
            Dressed(dyed, outfitParts, wardrobe.Outfits[outfit].Parts, wardrobe.Outfits[outfit].Name);
        }

        for (int hair = 0; hair < wardrobe.Hairs.Count; hair++)
        {
            Appearance dyed = wardrobe.Pick(starter.With(LookPart.HeadFirst, 7).With(LookPart.HeadThird, 7), LookPart.Hair, hair);
            Dressed(dyed, headParts, wardrobe.Hairs[hair].Parts, wardrobe.Hairs[hair].Name);
            dyed[LookPart.OutfitFirst].ShouldBe(starter[LookPart.OutfitFirst]);
            dyed[LookPart.HairColor].ShouldBe(starter[LookPart.HairColor]);
        }

        // A color picked for a part stays until another outfit is put on.
        Appearance repainted = wardrobe.Pick(starter, LookPart.OutfitSecond, (int)Dye.Lime);
        wardrobe.Color(repainted, LookPart.OutfitSecond).ShouldBe(wardrobe.Dyes[(int)Dye.Lime].Color);
        wardrobe.Pick(repainted, LookPart.Face, 2)[LookPart.OutfitSecond].ShouldBe((int)Dye.Lime);
        wardrobe.Pick(repainted, LookPart.Hair, 3)[LookPart.OutfitSecond].ShouldBe((int)Dye.Lime);
        wardrobe.Pick(repainted, LookPart.Outfit, 1)[LookPart.OutfitSecond].ShouldBe((int)wardrobe.Outfits[1].Parts[1].Dye);
    }

    /// <summary>Chance makes a whole look out of what the wardrobe holds, the same one from the same chance, and in time every body, outfit and way to wear the hair.</summary>
    [Test]
    public void ChanceMakesAWholeLook()
    {
        wardrobe.Shuffle(new Random(11)).ShouldBe(wardrobe.Shuffle(new Random(11)));
        HashSet<string> looks = [];
        HashSet<int> bodies = [];
        HashSet<int> hairs = [];
        HashSet<int> outfits = [];
        HashSet<int> faces = [];
        int repainted = 0;

        for (int seed = 0; seed < 600; seed++)
        {
            Appearance look = wardrobe.Shuffle(new Random(seed));

            foreach (LookPart part in Enum.GetValues<LookPart>())
            {
                look[part].ShouldBeLessThan(wardrobe.Count(part), $"{part} of {seed}");
            }

            looks.Add(look.Code);
            bodies.Add(look[LookPart.Body]);
            hairs.Add(look[LookPart.Hair]);
            outfits.Add(look[LookPart.Outfit]);
            faces.Add(look[LookPart.Face]);
            OutfitStyle outfit = wardrobe.Outfit(look);
            repainted += Enumerable.Range(0, outfit.Parts.Count).Count(index => look[outfitParts[index]] != (int)outfit.Parts[index].Dye);
        }

        looks.Count.ShouldBeGreaterThan(590);
        bodies.Count.ShouldBe(2);
        hairs.Order().ShouldBe(wardrobe.Offered(LookPart.Hair));
        outfits.Order().ShouldBe(wardrobe.Offered(LookPart.Outfit));
        faces.Count.ShouldBe(wardrobe.Faces.Count);

        // About every other part keeps the color its outfit has by itself.
        repainted.ShouldBeInRange(600, 2400);
    }

    /// <summary>What only the people of the story wear is not offered to players, while a look that asks for it is still made.</summary>
    [Test]
    public void SomeThingsAreNotOffered()
    {
        wardrobe.Outfits.Where(outfit => !outfit.IsOffered).Select(outfit => outfit.Name).ShouldBe(["Outsider", "Commander"]);
        wardrobe.Hairs.Where(hair => !hair.IsOffered).Select(hair => hair.Name).ShouldBe(["Mask"]);

        foreach (LookPart part in Enum.GetValues<LookPart>())
        {
            int[] missing = [.. Enumerable.Range(0, wardrobe.Count(part)).Except(wardrobe.Offered(part))];
            missing.Length.ShouldBe(part switch { LookPart.Hair => 1, LookPart.Outfit => 2, _ => 0 }, part.ToString());
        }

        int mask = Enumerable.Range(0, wardrobe.Hairs.Count).Single(hair => !wardrobe.Hairs[hair].IsOffered);

        foreach (int coat in Enumerable.Range(0, wardrobe.Outfits.Count).Where(outfit => !wardrobe.Outfits[outfit].IsOffered))
        {
            Appearance stranger = wardrobe.Pick(wardrobe.Pick(wardrobe.Starter, LookPart.Hair, mask), LookPart.Outfit, coat);
            wardrobe.Hair(stranger).Name.ShouldBe("Mask");
            wardrobe.Outfit(stranger).ShouldBeSameAs(wardrobe.Outfits[coat]);
        }
    }

    private void Dressed(Appearance look, LookPart[] slots, IReadOnlyList<GarmentPart> parts, string name)
    {
        for (int index = 0; index < slots.Length; index++)
        {
            look[slots[index]].ShouldBe(index < parts.Count ? (int)parts[index].Dye : 0, $"{slots[index]} of {name}");
        }
    }
}
