#if DEBUG
namespace Markwardt.LingeringSky;

/// <summary>What is kept of a story between two evenings: it comes back as it was, whatever cannot be is made good, and a guest keeps what they earn.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class JourneyTests(Node testScene) : TestClass(testScene)
{
    private readonly HeroRecord seasoned = new()
    {
        Kit = Kit.Knife | Kit.Pole | Kit.BakersButton | Kit.GlassChip | Kit.Oilskin,
        FirstCharm = CharmId.GlassChip,
        SecondCharm = CharmId.BakersButton,
        Weapon = WeaponId.Pole,
        Bread = 4,
        Jam = 2,
        Energy = 340,
        Skill = SkillId.Riposte,
        Dress = Dress.Oilskin
    };

    /// <summary>A journey is the same after it was written down and read again.</summary>
    [Test]
    public void AJourneyComesBackAsItWas()
    {
        JourneyRecord journey = new() { Beat = StoryBeat.LongRise, Errands = Errands.Planks | Errands.Mere, TrainColor = 3, TrainName = 5, Hero = seasoned };
        JourneyRecord.Parse(journey.Code).ShouldBe(journey);
        HeroRecord.Read(seasoned.Bytes.Span).ShouldBe(seasoned);
        journey.IsBegun.ShouldBeTrue();
        new JourneyRecord().IsBegun.ShouldBeFalse();
        (new JourneyRecord() with { Hero = seasoned }).IsBegun.ShouldBeTrue();

        // A journey with a hero that has been designed is under way, and one from before there were any looks in it has none.
        journey.Look.ShouldBeNull();
        journey.Code.Count(letter => letter == '/').ShouldBe(4);
        JourneyRecord dressed = new() { Look = new Wardrobe().Shuffle(new Random(6)) };
        dressed.IsBegun.ShouldBeTrue();
        JourneyRecord.Parse(dressed.Code).ShouldBe(dressed);
        JourneyRecord.Parse((journey with { Look = dressed.Look }).Code).ShouldBe(journey with { Look = dressed.Look });
    }

    /// <summary>Text that is none becomes a new journey, and numbers that cannot be are made good.</summary>
    [Test]
    public void WhatCannotBeIsMadeGood()
    {
        foreach (string code in new[] { "", "nonsense", "1/2/3", "1/2/3/4/zz", "-1/0/0/0/00", "1/2/3/4/5/6", "1/2/3/4/00/zz", "1/2/3/4/00/00/00", "99999999999/0/0/0/00", "1/1/1/1/123" })
        {
            JourneyRecord.Parse(code).ShouldBe(new JourneyRecord(), code);
        }

        JourneyRecord far = JourneyRecord.Parse($"77/255/90/90/{Convert.ToHexString(seasoned.Bytes.Span)}");
        far.Beat.ShouldBe(StoryBeat.BreadRound);
        far.Errands.ShouldBe(Errands.All);
        far.TrainColor.ShouldBe(6);
        far.TrainName.ShouldBe(6);
        far.Hero.ShouldBe(seasoned);
    }

    /// <summary>A stranger's hero holds, wears and knows only what they have, whatever the bytes say.</summary>
    [Test]
    public void AStrangersHeroIsMadeGood()
    {
        HeroRecord liar = seasoned with { Kit = Kit.Knife, Bread = 200, Jam = 99, Energy = -50, Skill = (SkillId)9, Dress = Dress.TravelingCoat, Weapon = WeaponId.Mallet };
        HeroRecord hero = HeroRecord.Read(liar.Bytes.Span);
        hero.FirstCharm.ShouldBe(CharmId.None);
        hero.SecondCharm.ShouldBe(CharmId.None);
        hero.Weapon.ShouldBe(WeaponId.Bare);
        hero.Bread.ShouldBeLessThanOrEqualTo(9);
        hero.Jam.ShouldBeLessThanOrEqualTo(5);
        hero.Energy.ShouldBe(0);
        hero.Skill.ShouldBe(SkillId.None);
        hero.Dress.ShouldBe(Dress.Own);
        HeroRecord.Read([1, 2, 3]).ShouldBe(new HeroRecord());
        Random random = new(3);
        byte[] noise = new byte[seasoned.Bytes.Length];

        for (int round = 0; round < 500; round++)
        {
            random.NextBytes(noise);
            HeroRecord read = HeroRecord.Read(noise);
            read.ShouldBe(read.Sanitize());
            read.Kit.Holds(read.Weapon).ShouldBeTrue();
        }

        // The same charm is not worn twice.
        (seasoned with { SecondCharm = CharmId.GlassChip }).Sanitize().SecondCharm.ShouldBe(CharmId.None);
    }

    /// <summary>Whoever tells the story has every step of it written down, once each.</summary>
    [Test]
    public void TheTellerKeepsEveryStep()
    {
        FakeJourneys store = new();
        JourneyKeeper keeper = new(store, 1, true);
        PlayerState self = new() { Kit = Kit.BakersButton, Bread = 2 };
        StoryState story = new() { Beat = StoryBeat.Parcels };
        keeper.Follow(story, self).ShouldBeTrue();
        store.Writes.ShouldBe(1);
        keeper.Follow(story, self).ShouldBeFalse();
        store.Writes.ShouldBe(1);
        self.Bread = 1;
        keeper.Follow(story, self).ShouldBeFalse();
        store.Read(1).Hero.Bread.ShouldBe(1);
        story.Beat = StoryBeat.Halt;
        story.Signs = Signs.GlassBack;
        story.TrainColor = 4;
        keeper.Follow(story, self).ShouldBeTrue();
        store.Read(1).ShouldBe(new JourneyRecord { Beat = StoryBeat.Halt, Errands = Errands.Mere, TrainColor = 4, Hero = HeroRecord.Of(self) });
        store.Read(0).ShouldBe(new JourneyRecord());

        // A hero who is not there yet has nothing, and that is not worth remembering.
        int writes = store.Writes;
        keeper.Follow(story, new PlayerState());
        store.Writes.ShouldBe(writes);
        store.Read(1).Hero.Kit.ShouldBe(Kit.BakersButton);
    }

    /// <summary>The look of a hero is written down once it is made, and stays while the story goes on.</summary>
    [Test]
    public void TheLookIsKeptWithTheJourney()
    {
        FakeJourneys store = new();
        JourneyKeeper keeper = new(store, 2, true);
        Appearance look = new Wardrobe().Shuffle(new Random(8));
        keeper.Dress(look);
        keeper.Dress(look);
        store.Writes.ShouldBe(1);
        store.Read(2).Look.ShouldBe(look);
        keeper.Follow(new StoryState { Beat = StoryBeat.Reeds }, new PlayerState { Kit = Kit.BakersButton });
        store.Read(2).Beat.ShouldBe(StoryBeat.Reeds);
        store.Read(2).Look.ShouldBe(look);
    }

    /// <summary>A guest always keeps what the hero earned, and the place in the story only when they were just as far.</summary>
    [Test]
    public void AGuestKeepsWhatTheyEarn()
    {
        FakeJourneys store = new();
        store.Write(0, new JourneyRecord { Beat = StoryBeat.Reeds, Hero = new HeroRecord { Kit = Kit.BakersButton } });
        JourneyKeeper keeper = new(store, 0, false);
        PlayerState self = new() { Kit = Kit.BakersButton | Kit.Oilskin };
        keeper.Follow(new StoryState { Beat = StoryBeat.Tipping }, self);
        store.Read(0).Beat.ShouldBe(StoryBeat.Reeds);
        store.Read(0).Hero.Kit.ShouldBe(Kit.BakersButton | Kit.Oilskin);
        store.Write(2, new JourneyRecord { Beat = StoryBeat.Reeds });
        JourneyKeeper level = new(store, 2, false);
        level.Follow(new StoryState { Beat = StoryBeat.Reeds }, self);
        level.Follow(new StoryState { Beat = StoryBeat.FirstDusk }, self);
        store.Read(2).Beat.ShouldBe(StoryBeat.FirstDusk);
        store.Write(1, new JourneyRecord { Beat = StoryBeat.DryMere, Errands = Errands.Planks });
        JourneyKeeper errand = new(store, 1, false);
        errand.Follow(new StoryState { Beat = StoryBeat.LongRise, Signs = Signs.KeyBack }, self);
        store.Read(1).Errands.ShouldBe(Errands.Planks | Errands.Rise);

        // Nobody holds a tool of their own in an earlier part, and the one of the guest is not forgotten over it.
        Kit tools = Kit.Knife | Kit.Pole | Kit.Mallet;
        store.Write(0, new JourneyRecord { Beat = StoryBeat.Magpie, Hero = new HeroRecord { Kit = tools, Weapon = WeaponId.Mallet } });
        JourneyKeeper guest = new(store, 0, false);

        foreach (WeaponId held in new[] { WeaponId.Bare, WeaponId.Pole })
        {
            guest.Follow(new StoryState { Beat = StoryBeat.Parcels }, new PlayerState { Kit = tools, Weapon = held });
            store.Read(0).Hero.Weapon.ShouldBe(WeaponId.Mallet);
        }

        guest.Follow(new StoryState { Beat = StoryBeat.Halt, Signs = Signs.Gauges }, new PlayerState { Kit = tools, Weapon = WeaponId.Pole });
        store.Read(0).Hero.Weapon.ShouldBe(WeaponId.Pole);
    }
}
#endif
