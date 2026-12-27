#if DEBUG
namespace Markwardt.LingeringSky;

/// <summary>
/// The pages of the hero by themselves, over a hero the test makes up: they are walked through with the keys and the gamepad, ask for
/// what is chosen, and show no more than the hero knows at that point of the story.
/// </summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class PageTests(Node testScene) : TestClass(testScene)
{
    private readonly Backstage backstage = new();
    private readonly ErrorWatch watch = new();
    private readonly SceneDriver driver = new(testScene);
    private readonly GearWords gear = new();
    private readonly StoryWords words = new();
    private readonly List<(RequestKind Kind, int Value)> asked = [];
    private readonly List<CommandCode> eaten = [];
    private HeroMenu? shown;
    private int closed;
    private int denied;

    private HeroMenu Menu => shown ?? throw new InvalidOperationException("The pages were not opened.");

    private List<string> Written => backstage.Ui.Written;

    private string Focused => (TestScene.GetViewport().GuiGetFocusOwner() as Button)?.Text ?? "";

    /// <summary>Begins to listen for errors.</summary>
    [SetupAll]
    public void Listen()
        => OS.AddLogger(watch);

    /// <summary>Stops listening for errors.</summary>
    [CleanupAll]
    public void Leave()
        => OS.RemoveLogger(watch);

    /// <summary>Lets go of every key and takes the pages down.</summary>
    /// <returns>A task that ends once the scene is empty again.</returns>
    [Cleanup]
    public async Task Strike()
    {
        await driver.LetGo();
        driver.EachFrame = null;
        shown?.QueueFree();
        shown = null;
        await driver.Frames(2);
    }

    /// <summary>The pages turn with the keys, the bumpers and the mouse, all the way around, and close with the key that opens them and with the one that goes back.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task ThePagesTurn()
    {
        await Open(Late());
        Menu.Tab.ShouldBe(HeroTab.Hero);
        await driver.Tap(Key.E);
        Menu.Tab.ShouldBe(HeroTab.Bag);
        await driver.Tap(Key.Q);
        await driver.Tap(Key.Q);
        Menu.Tab.ShouldBe(HeroTab.Guide);
        await driver.Tap(JoyButton.RightShoulder);
        Menu.Tab.ShouldBe(HeroTab.Hero);
        await driver.Tap(JoyButton.RightShoulder);
        await driver.Tap(JoyButton.LeftShoulder);
        Menu.Tab.ShouldBe(HeroTab.Hero);

        foreach (HeroTab tab in Enum.GetValues<HeroTab>())
        {
            driver.Press(Menu, tab.ToString());
            await driver.Frames(20);
            Menu.Tab.ShouldBe(tab);
            Menu.Page.Visible.ShouldBeTrue();
            driver.Below(Menu).OfType<HeroPage>().Count(page => page.Visible).ShouldBe(1);
        }

        closed.ShouldBe(0);
        await driver.Tap(Key.Tab);
        closed.ShouldBe(1);
        await driver.Tap(Key.Escape);
        closed.ShouldBe(2);
        await driver.Tap(JoyButton.B);
        closed.ShouldBe(3);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>A place for gear is chosen, then what goes into it, all with the keys, and a step back leads out of the list before it leads out of the pages.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task GearIsChanged()
    {
        await Open(Late());
        Focused.ShouldBe("Tool");
        await driver.Tap(Key.Enter);
        Focused.ShouldBe(Tool(WeaponId.Knife));
        await driver.Tap(Key.S);
        Focused.ShouldBe(Tool(WeaponId.Pole));
        asked.ShouldBeEmpty();
        await driver.Tap(Key.Enter);
        asked.ShouldBe([(RequestKind.Hold, (int)WeaponId.Pole)]);
        await driver.Tap(Key.Escape);
        Focused.ShouldBe("Tool");
        closed.ShouldBe(0);
        await driver.Tap(JoyButton.A);
        Focused.ShouldBe(Tool(WeaponId.Knife));
        await driver.Tap(JoyButton.DpadDown);
        await driver.Tap(JoyButton.A);
        asked.Count.ShouldBe(2);
        asked[1].ShouldBe(asked[0]);
        await driver.Tap(JoyButton.B);
        Focused.ShouldBe("Tool");
        closed.ShouldBe(0);

        // What is in the chosen place comes off before the new charm goes on, and the other one stays.
        asked.Clear();
        await driver.Tap(Key.S);
        await driver.Tap(Key.S);
        Focused.ShouldBe("Second charm");
        await driver.Tap(Key.Enter);
        Row(gear.Charm(CharmId.CorkFloat).Name).GrabFocus();
        await driver.Tap(Key.Enter);
        asked.ShouldBe([(RequestKind.Wear, (int)CharmId.BentNail), (RequestKind.Wear, (int)CharmId.CorkFloat)]);
        await driver.Tap(Key.Escape);

        asked.Clear();
        await driver.Tap(Key.S);
        Focused.ShouldBe("Clothes");
        await driver.Tap(Key.Enter);
        Row(gear.Clothes(Dress.Oilskin).Name).GrabFocus();
        await driver.Tap(Key.Enter);
        asked.ShouldBe([(RequestKind.Dress, (int)Dress.Oilskin)]);
        denied.ShouldBe(0);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>While something is after the hero, tools and charms stay where they are, and the pages say why. Clothes can still be changed.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task NothingIsSwappedInAFight()
    {
        await Open(Late() with { IsHunted = true });
        (await driver.Until(() => Written.Contains("Something is after you"))).ShouldBeTrue();
        await driver.Tap(Key.Enter);
        await driver.Tap(Key.S);
        await driver.Tap(Key.Enter);
        asked.ShouldBeEmpty();
        denied.ShouldBe(1);
        Menu.Turn(HeroTab.Bag);
        driver.Press(Menu.Page, gear.Charm(CharmId.CorkFloat).Name);
        asked.ShouldBeEmpty();
        denied.ShouldBe(2);
        driver.Press(Menu.Page, gear.Clothes(Dress.Apron).Name);
        asked.ShouldBe([(RequestKind.Dress, (int)Dress.Apron)]);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Bread is eaten from the bag when the hero is hurt, and left there when they are not.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task FoodIsEatenFromTheBag()
    {
        HeroStanding standing = Late();
        await Open(standing);
        Menu.Turn(HeroTab.Bag);
        driver.Press(Menu.Page, gear.Bread.Name);
        eaten.ShouldBeEmpty();
        denied.ShouldBe(1);
        standing.Self.Health = 20;
        driver.Press(Menu.Page, gear.Bread.Name);
        eaten.ShouldBe([CommandCode.Bread]);
        standing.Self.Jam = 0;
        driver.Press(Menu.Page, gear.Jam.Name);
        eaten.Count.ShouldBe(1);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Before the breach nobody has numbers, tools to swap or a word for echo energy, and what is not found or told yet is not given away.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task NothingIsGivenAwayEarly()
    {
        await Open(Early());

        foreach (HeroTab tab in Enum.GetValues<HeroTab>())
        {
            Menu.Turn(tab);
            await driver.Frames(8);
        }

        foreach (string late in new[] { "Health", "Strongest blow", "Echo energy", "ECHO ENERGY", words.Beat(StoryBeat.Breach), words.Days[^1].Name })
        {
            Written.ShouldNotContain(late);
        }

        Written.ShouldContain("In good health, like everybody here.");
        Written.ShouldContain(words.Days[0].Name);
        Menu.Turn(HeroTab.Bag);
        driver.Below(Menu.Page).OfType<Button>().ShouldNotContain(cell => cell.Text == gear.Find(Kit.Doll));
        Menu.Turn(HeroTab.Skills);
        driver.Below(Menu.Page).OfType<MedalTile>().ShouldBeEmpty();
        Menu.Turn(HeroTab.Guide);
        Row(words.Hint(HintId.Move).Head).Visible.ShouldBeTrue();
        Row(words.Hint(HintId.Raise).Head).Visible.ShouldBeFalse();
        Row(words.Hint(HintId.Roll).Head).Visible.ShouldBeFalse();
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Later everything is there: the measures, the skills with the trained one marked, every day of the chapter and the lesson of the skill.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task EverythingIsThereInTheEnd()
    {
        await Open(Late());
        (await driver.Until(() => Written.Contains("Strongest blow") && Written.Contains("Echo energy"))).ShouldBeTrue();
        Menu.Turn(HeroTab.Skills);
        await driver.Frames(4);
        driver.Below(Menu.Page).OfType<MedalTile>().Count().ShouldBe(3);
        driver.Below(Menu.Page).OfType<MedalTile>().Single(medal => medal.IsChosen).Text.ShouldBe(gear.Skill(SkillId.Riposte).Name);
        Menu.Turn(HeroTab.Journey);
        (await driver.Until(() => words.Days.All(day => Written.Contains(day.Name)))).ShouldBeTrue();
        Written.Clear();
        await driver.Tap(Key.A);
        (await driver.Until(() => Written.Contains(words.Beat(StoryBeat.Memories)))).ShouldBeTrue();
        Menu.Turn(HeroTab.Party);
        (await driver.Until(() => Written.Contains("Bob") && Written.Contains("A free place"))).ShouldBeTrue();
        Menu.Stage.Heroes.Count.ShouldBe(2);
        Menu.Turn(HeroTab.Guide);
        Row(words.Hint(HintId.Riposte).Head).Visible.ShouldBeTrue();
        Row(words.Hint(HintId.Roll).Head).Visible.ShouldBeFalse();
        Row("All controls").GrabFocus();
        await driver.Frames(3);
        driver.Below(Menu.Page).OfType<ControlsList>().Single().Visible.ShouldBeTrue();
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>What the hero comes by is marked as new until the player has looked at it, and what they began with never is.</summary>
    [Test]
    public void OnlyWhatIsFoundIsNew()
    {
        HeroNews news = new();
        news.Follow(Kit.None);
        news.Follow(Kit.Knife | Kit.Apron);
        news.IsAny.ShouldBeFalse();
        news.Follow(Kit.Knife | Kit.Apron | Kit.Pole);
        news.Has(Kit.Pole).ShouldBeTrue();
        news.Has(Kit.Knife).ShouldBeFalse();
        news.See(Kit.Pole);
        news.IsAny.ShouldBeFalse();
        news.Follow(Kit.Knife | Kit.Pole | Kit.Top);
        news.Follow(Kit.Knife);
        news.IsAny.ShouldBeFalse();
    }

    /// <summary>Each charm moves the measure it is made for in the right direction, and nothing else.</summary>
    [Test]
    public void CharmsShowInTheMeasures()
    {
        foreach ((CharmId charm, string name) in new[]
        {
            (CharmId.BakersButton, "Health"), (CharmId.TwineKnot, "Block"), (CharmId.CorkFloat, "Food heals"),
            (CharmId.BentNail, "Strongest blow"), (CharmId.HeronFeather, "Side step"), (CharmId.GlassChip, "Blows felt")
        })
        {
            HeroMeasures bare = HeroMeasures.Of(backstage.Content, WeaponId.Pole, CharmId.None, CharmId.None);
            HeroMeasures worn = HeroMeasures.Of(backstage.Content, WeaponId.Pole, CharmId.None, charm);

            foreach (((string line, _, float before, bool isLessBetter), (_, _, float after, _)) in bare.Lines.Zip(worn.Lines))
            {
                if (line == name)
                {
                    (after > before).ShouldBe(!isLessBetter, name);
                    after.ShouldNotBe(before, name);
                }
                else
                {
                    after.ShouldBe(before, $"{charm} {line}");
                }
            }
        }

        foreach (WeaponId tool in new[] { WeaponId.Bare, WeaponId.Knife, WeaponId.Pole, WeaponId.Mallet })
        {
            HeroMeasures.Of(backstage.Content, tool, CharmId.BakersButton, CharmId.BentNail).Lines.ShouldAllBe(line => line.Share >= 0 && line.Share <= 1.001f);
        }
    }

    /// <summary>Whatever can be found is in the bag, with an icon of its own and words that fit.</summary>
    [Test]
    public void EverythingFoundIsInTheBag()
    {
        ThingBook book = new(backstage.Content);

        foreach (Kit bit in Enum.GetValues<Kit>().Where(bit => bit is not (Kit.None or Kit.All)))
        {
            book.All.Count(thing => thing.Bit == bit).ShouldBeLessThanOrEqualTo(1, bit.ToString());
        }

        Kit all = book.All.Aggregate(Kit.None, (kit, thing) => kit | thing.Bit);
        all.ShouldBe(Kit.Knife | Kit.Pole | Kit.Mallet | Kit.BakersButton | Kit.TwineKnot | Kit.CorkFloat | Kit.BentNail | Kit.HeronFeather | Kit.GlassChip | Kit.Apron | Kit.Oilskin | Kit.TravelingCoat | Kit.Top | Kit.OarBlade | Kit.Doll);
        book.All.Select(thing => thing.Icon).Distinct().Count().ShouldBe(book.All.Count);

        foreach (Thing thing in book.All)
        {
            thing.Icon.ShouldNotBe(IconId.None, thing.Name);
            thing.Name.ShouldNotBeNullOrWhiteSpace();
            thing.Text.ShouldNotBeNullOrWhiteSpace(thing.Name);
        }
    }

    /// <summary>Every icon is painted, stays clear of the edge of its picture and looks like no other.</summary>
    [Test]
    public void EveryIconIsPainted()
    {
        IconBook book = new();
        HashSet<string> seen = [];

        foreach (IconId id in Enum.GetValues<IconId>().Where(id => id != IconId.None))
        {
            Image picture = book.Paint(id).Texture.GetImage();
            int size = picture.GetWidth();
            byte[] pixels = picture.GetData();
            int filled = Enumerable.Range(0, size * size).Count(pixel => pixels[(pixel * 4) + 3] > 128);
            filled.ShouldBeInRange(size * size / 25, size * size * 4 / 5, id.ToString());
            Enumerable.Range(0, size).ShouldAllBe(at => pixels[(at * 4) + 3] < 160 && pixels[(((size - 1) * size) + at) * 4 + 3] < 160, id.ToString());
            seen.Add(Convert.ToHexString(SHA256.HashData(pixels.AsSpan(0, size * size * 4)))).ShouldBeTrue(id.ToString());
        }
    }

    private async Task Open(HeroStanding standing)
    {
        asked.Clear();
        eaten.Clear();
        closed = 0;
        denied = 0;
        HeroMenu menu = new(backstage.Ui, backstage.Keys, backstage.Content, backstage.Kit, backstage.Views, backstage.Wardrobe);
        menu.Asked += (kind, value) => asked.Add((kind, value));
        menu.Eaten += eaten.Add;
        menu.Closed += () => closed++;
        menu.Denied += () => denied++;
        shown = menu;
        TestScene.AddChild(menu);
        Written.Clear();
        menu.Open(standing);
        driver.EachFrame = () => menu.Follow(standing, 1 / 60f);
        await driver.Frames(4);
    }

    private Button Row(string name)
        => driver.Below(Menu.Page).OfType<Button>().Single(button => button.Text == name);

    private string Tool(WeaponId id)
        => backstage.Content.Weapons[id].Name;

    private HeroStanding Early()
        => Standing(new PlayerState { Dress = Dress.Own, Health = Tuning.StoryHealth, MaxHealth = Tuning.StoryHealth, Bread = 1 }, new StoryState { Beat = StoryBeat.BreadRound });

    private HeroStanding Late()
        => Standing(
            new PlayerState { Weapon = WeaponId.Knife, Charms = (int)CharmId.BakersButton | ((int)CharmId.BentNail << 8), Kit = Kit.All, Skill = SkillId.Riposte, Energy = 100, Health = 75, MaxHealth = 75, Bread = 2, Jam = 1 },
            new StoryState { Beat = StoryBeat.End, Signs = Signs.Gauges, TrainName = 3, TrainColor = 2 });

    private HeroStanding Standing(PlayerState self, StoryState story)
        => new() { Self = self, Story = story, Own = 1, Party = [new ScoreLine(1, "Ann", Appearance.Plain, self), new ScoreLine(2, "Bob", Appearance.Plain, new PlayerState { Health = 60, MaxHealth = 60 })] };
}
#endif
