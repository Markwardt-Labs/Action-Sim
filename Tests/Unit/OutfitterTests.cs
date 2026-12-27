#if DEBUG
namespace Markwardt.ActionSim;

/// <summary>What a hero can be given at the start of a journey: three outfits for each body and the hair made for it, or all of it on either body once the player wants that.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class OutfitterTests(Node testScene) : TestClass(testScene)
{
    private readonly Wardrobe wardrobe = new();

    /// <summary>There are six basic outfits, three for each body, and enough ways to wear the hair for both.</summary>
    [Test]
    public void ThereAreThreeBasicOutfitsForEachBody()
    {
        foreach (Fashion fashion in Enum.GetValues<Fashion>())
        {
            wardrobe.Outfits.Count(outfit => outfit.IsBasic && outfit.IsOffered && outfit.Fashion == fashion).ShouldBe(3, fashion.ToString());
            wardrobe.Hairs.Count(hair => hair.IsOffered && hair.Fashion == fashion).ShouldBeGreaterThan(9, fashion.ToString());
        }

        wardrobe.Outfits.Count(outfit => outfit.IsBasic).ShouldBe(6);
    }

    /// <summary>A new hero is offered only what is made for its body, and with another body changes into what is made for that one, and back into what it had.</summary>
    [Test]
    public void ABodyIsOfferedWhatIsMadeForIt()
    {
        Outfitter outfitter = new(wardrobe, wardrobe.Starter, true);
        outfitter.Look.ShouldBe(wardrobe.Starter);
        outfitter.IsMixed.ShouldBeFalse();
        Offers(outfitter, Fashion.Masculine);
        outfitter.Pick(LookPart.Outfit, outfitter.Choices(LookPart.Outfit)[2]);
        outfitter.Pick(LookPart.OutfitSecond, (int)Dye.Lime);
        outfitter.Pick(LookPart.Hair, outfitter.Choices(LookPart.Hair)[5]);
        outfitter.Pick(LookPart.Eyes, 7);
        Appearance man = outfitter.Look;

        outfitter.Pick(LookPart.Body, 1);
        Offers(outfitter, Fashion.Feminine);
        Suited(outfitter.Look);
        outfitter.Look[LookPart.Eyes].ShouldBe(7);
        outfitter.Pick(LookPart.Outfit, outfitter.Choices(LookPart.Outfit)[1]);
        outfitter.Pick(LookPart.OutfitFirst, (int)Dye.Teal);
        Appearance woman = outfitter.Look;

        outfitter.Pick(LookPart.Body, 0);
        outfitter.Look.ShouldBe(man);
        outfitter.Pick(LookPart.Body, 1);
        outfitter.Look.ShouldBe(woman);
    }

    /// <summary>Once they may be mixed, both bodies are offered all six outfits and all hair, and a hero dressed in what is not made for it changes when that is taken back.</summary>
    [Test]
    public void EverythingGoesOnceItMayBeMixed()
    {
        Outfitter outfitter = new(wardrobe, wardrobe.Starter, true);
        outfitter.Mix(true);
        outfitter.IsMixed.ShouldBeTrue();
        outfitter.Choices(LookPart.Outfit).Count.ShouldBe(6);
        outfitter.Choices(LookPart.Hair).ShouldBe(wardrobe.Offered(LookPart.Hair));
        outfitter.Look.ShouldBe(wardrobe.Starter);
        outfitter.Pick(LookPart.Body, 1);
        outfitter.Look.ShouldBe(wardrobe.Starter.With(LookPart.Body, 1));
        int bow = Enumerable.Range(0, wardrobe.Hairs.Count).Single(hair => wardrobe.Hairs[hair].Name == "Bow");
        outfitter.Pick(LookPart.Hair, bow);
        outfitter.Mix(false);
        Suited(outfitter.Look);
        wardrobe.Hair(outfitter.Look).Name.ShouldBe("Bow", "what suits the body stays");
        Offers(outfitter, Fashion.Feminine);
    }

    /// <summary>Chance and a new start keep to what may be picked.</summary>
    [Test]
    public void ChanceKeepsToWhatMayBePicked()
    {
        Outfitter outfitter = new(wardrobe, wardrobe.Starter, true);
        Random random = new(5);
        HashSet<int> outfits = [];
        int crossed = 0;

        for (int round = 0; round < 300; round++)
        {
            outfitter.Roll(random);
            Suited(outfitter.Look);
            wardrobe.Outfit(outfitter.Look).IsBasic.ShouldBeTrue();
            outfits.Add(outfitter.Look[LookPart.Outfit]);
            Enum.GetValues<LookPart>().ShouldAllBe(part => outfitter.Look[part] < wardrobe.Count(part));
        }

        outfits.Count.ShouldBe(6);
        outfitter.Pick(LookPart.Body, 1);
        outfitter.Restart();
        outfitter.Look[LookPart.Body].ShouldBe(1);
        Suited(outfitter.Look);
        outfitter.Look[LookPart.HairColor].ShouldBe(wardrobe.Starter[LookPart.HairColor]);
        outfitter.Pick(LookPart.Body, 0);
        outfitter.Restart();
        outfitter.Look.ShouldBe(wardrobe.Starter);
        outfitter.Mix(true);

        for (int round = 0; round < 100; round++)
        {
            outfitter.Roll(random);
            crossed += wardrobe.Outfit(outfitter.Look).Fashion != wardrobe.BodyOf(outfitter.Look) ? 1 : 0;
        }

        crossed.ShouldBeInRange(20, 80);
    }

    /// <summary>A new hero does not begin in anything grander than the basic outfits, but one who has been on a journey keeps what it wears.</summary>
    [Test]
    public void AHeroFromAJourneyKeepsWhatItWears()
    {
        Appearance grand = wardrobe.Pick(wardrobe.Pick(wardrobe.Starter, LookPart.Outfit, Named("Arcanist")), LookPart.Skin, 6);
        Outfitter fresh = new(wardrobe, grand, true);
        wardrobe.Outfit(fresh.Look).Name.ShouldBe("Wayfarer");
        fresh.Look[LookPart.Skin].ShouldBe(6);
        fresh.Choices(LookPart.Outfit).ShouldNotContain(Named("Arcanist"));

        Outfitter seasoned = new(wardrobe, grand, false);
        seasoned.Look.ShouldBe(grand);
        seasoned.IsMixed.ShouldBeTrue("a robe is not made for that body");
        seasoned.Choices(LookPart.Outfit).ShouldContain(Named("Arcanist"));
        seasoned.Choices(LookPart.Outfit).Count.ShouldBe(7);
        seasoned.Mix(false);
        wardrobe.Outfit(seasoned.Look).Name.ShouldBe("Wayfarer");

        Outfitter matched = new(wardrobe, wardrobe.Pick(wardrobe.Starter, LookPart.Outfit, Named("Vanguard")), false);
        matched.IsMixed.ShouldBeFalse();
        matched.Choices(LookPart.Outfit).Count.ShouldBe(4);
    }

    private int Named(string name)
        => Enumerable.Range(0, wardrobe.Outfits.Count).Single(outfit => wardrobe.Outfits[outfit].Name == name);

    private void Offers(Outfitter outfitter, Fashion fashion)
    {
        outfitter.Choices(LookPart.Outfit).Select(outfit => wardrobe.Outfits[outfit]).ShouldBe(wardrobe.Outfits.Where(outfit => outfit.IsBasic && outfit.Fashion == fashion));
        outfitter.Choices(LookPart.Hair).Select(hair => wardrobe.Hairs[hair]).ShouldBe(wardrobe.Hairs.Where(hair => hair.IsOffered && hair.Fashion == fashion));
        outfitter.Choices(LookPart.Face).Count.ShouldBe(wardrobe.Faces.Count);
    }

    private void Suited(Appearance look)
    {
        wardrobe.Hair(look).Fashion.ShouldBe(wardrobe.BodyOf(look));
        wardrobe.Outfit(look).Fashion.ShouldBe(wardrobe.BodyOf(look));
    }
}
#endif
