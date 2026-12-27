namespace Markwardt.LingeringSky;

/// <summary>
/// The page a player makes the hero of a journey on, and the lines it is made of: built for real, played with a gamepad
/// and the mouse the way the engine reports them, and read back through what they write and what they tell the host.
/// </summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class DressingTests(Node testScene) : TestClass(testScene)
{
    private readonly Backstage backstage = new();
    private readonly ErrorWatch watch = new();
    private readonly SimulatedMatchmaker matchmaker = new();
    private readonly SceneDriver driver = new(testScene);
    private readonly List<Node> shown = [];
    private readonly string[] usualLines = ["Body", "Face", "Eyes", "Skin", "Hair and headwear", "Hair color", "Outfit"];
    private Screens? screens;

    private Screens Made => screens ?? throw new InvalidOperationException("The screens were not built.");

    private RecordingUi Ui => backstage.Ui;

    private FakeSettings Settings => backstage.Settings;

    private Wardrobe Wardrobe => backstage.Wardrobe;

    /// <summary>Builds what makes the screens, as the game does when it starts.</summary>
    [SetupAll]
    public void Build()
    {
        screens = backstage.Screens(matchmaker);
        TestScene.AddChild(screens.Sounds);
        OS.AddLogger(watch);
    }

    /// <summary>Takes down what plays the sounds, a moment after they have stopped, as the game does when it ends.</summary>
    /// <returns>A task that ends once everything is taken down.</returns>
    [CleanupAll]
    public async Task Clear()
    {
        OS.RemoveLogger(watch);
        Made.Sounds.Hush();
        await driver.Wait(0.2);
        Made.Sounds.QueueFree();
    }

    /// <summary>Takes down whatever a test that failed has left standing, which would go on drawing and listening.</summary>
    /// <returns>A task that ends once the scene is empty again.</returns>
    [Cleanup]
    public async Task Strike()
    {
        await driver.LetGo();

        foreach (Node node in shown.Where(GodotObject.IsInstanceValid))
        {
            node.GetParent()?.RemoveChild(node);
            node.QueueFree();
        }

        shown.Clear();
        Ui.Filling = null;
        await driver.Frames(2);
    }

    /// <summary>A line of names writes what is chosen and how many there are to choose from, and goes around the ends of its list by steps, by the gamepad and by clicks beside the name.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task ALineOfNamesGoesAround()
    {
        watch.Found.Clear();
        LookPicker line = Show(new LookPicker(Ui, "Face", ["Bright", "Keen", "Gentle"], null, 4));
        List<int> picked = [];
        line.Picked += picked.Add;
        line.Label.ShouldBe("Face");
        line.Chosen.ShouldBe(1);
        line.Named.ShouldBe("Keen");
        line.FocusMode.ShouldBe(Control.FocusModeEnum.All);
        (await Shown(line)).ShouldBe(["Face", "<", "Keen", ">", "2 / 3"]);
        line.Size.X.ShouldBeGreaterThanOrEqualTo(660);

        line.Step(1);
        line.Step(1);
        line.Step(-1);
        picked.ShouldBe([2, 0, 2]);
        line.Pick(2);
        line.Pick(5);
        picked.ShouldBe([2, 0, 2]);
        line.Pick(-2);
        picked.ShouldBe([2, 0, 2, 1]);
        line.Named.ShouldBe("Keen");

        // Without the focus the line does not listen to the gamepad; with it, left and right go on to the next name.
        picked.Clear();
        await driver.Tap(JoyButton.DpadRight);
        picked.ShouldBeEmpty();
        line.GrabFocus();
        await driver.Tap(JoyButton.DpadRight);
        await driver.Tap(JoyButton.DpadRight);
        await driver.Tap(JoyButton.DpadLeft);
        await driver.Tap(JoyButton.DpadLeft);
        await driver.Tap(JoyButton.DpadLeft);
        picked.ShouldBe([2, 0, 2, 1, 0]);
        line.HasFocus().ShouldBeTrue();
        (await Shown(line)).ShouldBe(["Face", "<", "Bright", ">", "1 / 3"]);

        // A click on the right half of the names goes on, one on the left half goes back, and one on the label only takes the focus.
        picked.Clear();
        line.ReleaseFocus();
        await driver.Click(line, new Vector2(60, 15));
        line.HasFocus().ShouldBeTrue();
        picked.ShouldBeEmpty();
        await driver.Click(line, new Vector2(600, 15));
        await driver.Click(line, new Vector2(240, 15));
        await driver.Click(line, new Vector2(240, 15));
        picked.ShouldBe([1, 0, 2]);
        await driver.Click(line, new Vector2(600, 15), MouseButton.Right);
        picked.ShouldBe([1, 0, 2]);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>A line of colors shows a box for each with the chosen one larger, writes its name, and takes the color that is clicked on.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task ALineOfColorsShowsThemAll()
    {
        watch.Found.Clear();
        string[] names = ["Red", "Green", "Blue", "White", "Black"];
        LookPicker line = Show(new LookPicker(Ui, "Eyes", names, [Colors.Red, Colors.Green, Colors.Blue, Colors.White, Colors.Black], 0));
        List<int> picked = [];
        line.Picked += picked.Add;
        List<Rect2> boxes = [];
        Ui.Filling = (on, box) =>
        {
            if (on == line)
            {
                boxes.Add(box);
            }
        };
        (await Shown(line)).ShouldBe(["Eyes", "Red"]);
        boxes.Count.ShouldBe(names.Length);
        boxes[0].Size.Y.ShouldBeGreaterThan(boxes[1].Size.Y + 4);
        boxes.Skip(1).Select(box => box.Size).Distinct().Count().ShouldBe(1);
        boxes.ShouldAllBe(box => box.Position.X >= 200 && box.End.X <= line.Size.X + 1 && box.Size.X > 20);
        Enumerable.Range(1, names.Length - 1).ShouldAllBe(index => boxes[index].Position.X > boxes[index - 1].End.X);

        // With the focus the whole line is lit.
        line.GrabFocus();
        boxes.Clear();
        await Shown(line);
        boxes.Count.ShouldBe(names.Length + 1);
        boxes[0].Size.X.ShouldBeGreaterThan(line.Size.X);

        await driver.Tap(JoyButton.DpadLeft);
        picked.ShouldBe([4]);
        boxes.Clear();
        (await Shown(line)).ShouldBe(["Eyes", "Black"]);
        boxes[5].Size.Y.ShouldBeGreaterThan(boxes[1].Size.Y + 4);
        await driver.Tap(JoyButton.DpadRight);
        picked.ShouldBe([4, 0]);

        // Each color is clicked on where its box is.
        picked.Clear();

        foreach (int index in new[] { 3, 1, 4, 2, 0 })
        {
            await driver.Click(line, boxes[index + 1].GetCenter());
            line.Chosen.ShouldBe(index);
            line.Named.ShouldBe(names[index]);
        }

        picked.ShouldBe([3, 1, 4, 2, 0]);
        await driver.Click(line, boxes[1].GetCenter());
        picked.ShouldBe([3, 1, 4, 2, 0]);
        await driver.Click(line, new Vector2(line.Size.X - 1, 15));
        picked.ShouldBe([3, 1, 4, 2, 0, 4]);
        await driver.Click(line, new Vector2(100, 15));
        picked.ShouldBe([3, 1, 4, 2, 0, 4]);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>
    /// The page lists every choice with what the hero has now, and under the hair and the outfit a line for the color of each of
    /// their parts. Another way to wear the hair or another outfit brings the lines of its own parts, another body the hair and
    /// outfits made for it, and the place on the page is kept through it. The host is told of every look the page comes to rest on.
    /// </summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task TheHeroIsMadeOnItsPage()
    {
        watch.Found.Clear();
        FittingScreen page = Show(new FittingScreen(Ui, Wardrobe));
        List<Appearance> told = [];
        page.Dressed += told.Add;
        page.Open(Wardrobe.Starter, true);
        await driver.Frames(3);
        OutfitStyle outfit = Wardrobe.Outfit(page.Look);
        Labels(page).ShouldBe([.. usualLines, .. outfit.Parts.Select(part => part.Name)]);
        Lines(page).Select(line => line.Named).ShouldBe(["Masculine", "Bright", "Leaf", "Peach", "Tousled", "Auburn", "Wayfarer", .. outfit.Parts.Select(part => part.Dye.ToString())]);
        Lines(page)[0].HasFocus().ShouldBeTrue();
        page.Shot.ShouldBe(FittingShot.Body);
        await driver.Wait(0.4);
        told.ShouldBeEmpty();

        // The gamepad goes down the lines and changes the one it is on. Another body comes with hair and an outfit made for it.
        await driver.Tap(JoyButton.DpadRight);
        Lines(page)[0].Named.ShouldBe("Feminine");
        Lines(page)[0].HasFocus().ShouldBeTrue();
        Wardrobe.Hair(page.Look).Fashion.ShouldBe(Fashion.Feminine);
        Wardrobe.Outfit(page.Look).Fashion.ShouldBe(Fashion.Feminine);
        (await driver.Until(() => told.Count == 1)).ShouldBeTrue();
        told[0].ShouldBe(page.Look);
        await driver.Tap(JoyButton.DpadDown);
        await driver.Tap(JoyButton.DpadDown);
        Lines(page)[2].HasFocus().ShouldBeTrue();
        page.Shot.ShouldBe(FittingShot.Head);
        await driver.Tap(JoyButton.DpadLeft);
        page.Look[LookPart.Eyes].ShouldBe(Wardrobe.Starter[LookPart.Eyes] - 1);

        // A hat has parts of its own, each with a line for its color, and the line that brought them keeps the focus.
        LookPicker hairs = Line(page, "Hair and headwear");
        hairs.GrabFocus();
        hairs.Pick(Wardrobe.Hairs.Where(hair => hair is { IsOffered: true, Outfit: null, Fashion: Fashion.Feminine }).ToList().FindIndex(hair => hair.Name == "Beret"));
        await driver.Frames(3);
        GodotObject.IsInstanceValid(hairs).ShouldBeFalse();
        HairStyle hat = Wardrobe.Hair(page.Look);
        hat.Name.ShouldBe("Beret");
        Labels(page).ShouldBe([.. usualLines[..6], .. hat.Parts.Select(part => part.Name), "Outfit", .. Wardrobe.Outfit(page.Look).Parts.Select(part => part.Name)]);
        Line(page, "Hair and headwear").HasFocus().ShouldBeTrue();
        LookPicker band = Line(page, hat.Parts[1].Name);
        band.Pick((int)Dye.Lime);
        await driver.Frames(2);
        page.Look[LookPart.HeadSecond].ShouldBe((int)Dye.Lime);
        Line(page, hat.Parts[1].Name).ShouldBeSameAs(band);

        // A click on a color of a part takes it.
        LookPicker last = Lines(page)[^1];
        await driver.Click(last, new Vector2(200 + ((last.Size.X - 200) * ((int)Dye.Teal + 0.5f) / Wardrobe.Dyes.Count), 15));
        page.Look[LookPart.OutfitFirst + Wardrobe.Outfit(page.Look).Parts.Count - 1].ShouldBe((int)Dye.Teal);

        // Chance makes a whole new hero, and the look a hero starts with is one press away.
        Appearance dressed = page.Look;
        driver.Press(page, "Surprise me");
        await driver.Frames(3);
        page.Look.ShouldNotBe(dressed);
        Line(page, "Outfit").Named.ShouldBe(Wardrobe.Outfit(page.Look).Name);
        Line(page, "Body").Pick(0);
        driver.Press(page, "Start over");
        await driver.Frames(3);
        page.Look.ShouldBe(Wardrobe.Starter);
        (await driver.Until(() => told[^1] == page.Look)).ShouldBeTrue();
        await Leave(page);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Hair and outfits made for the other body are only offered once the player wants that, which is off at first.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task HairAndOutfitsCanBeMixed()
    {
        watch.Found.Clear();
        FittingScreen page = Show(new FittingScreen(Ui, Wardrobe));
        page.Open(Wardrobe.Starter, true);
        await driver.Frames(2);
        (await Shown(Line(page, "Outfit"))).ShouldContain("1 / 3");
        CheckButton toggle = driver.Below(page).OfType<CheckButton>().Single();
        toggle.ButtonPressed.ShouldBeFalse();
        toggle.Text.ShouldEndWith("off");
        toggle.ButtonPressed = true;
        await driver.Frames(2);
        driver.Below(page).OfType<CheckButton>().Single().Text.ShouldEndWith("on");
        (await Shown(Line(page, "Outfit"))).ShouldContain("1 / 6");
        (await Shown(Line(page, "Hair and headwear"))).ShouldContain($"1 / {Wardrobe.Hairs.Count(hair => hair is { IsOffered: true, Outfit: null })}");
        Line(page, "Outfit").Pick(5);
        await driver.Frames(2);
        Wardrobe.Outfit(page.Look).Fashion.ShouldBe(Fashion.Feminine);
        page.Look[LookPart.Body].ShouldBe(0);
        driver.Below(page).OfType<CheckButton>().Single().ButtonPressed = false;
        await driver.Frames(2);
        Wardrobe.Outfit(page.Look).Fashion.ShouldBe(Fashion.Masculine);
        await Leave(page);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>The page tells who has come and who is ready. Once locked in nothing can be changed until the player goes back to it, which is only possible while the party still gathers.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task ThePageTellsWhoIsReady()
    {
        watch.Found.Clear();
        FittingScreen page = Show(new FittingScreen(Ui, Wardrobe));
        List<string> asked = [];
        page.Dressed += _ => asked.Add("look");
        page.Locked += isLocked => asked.Add(isLocked ? "ready" : "not ready");
        StoryState story = new() { IsGathering = true };
        Dictionary<int, RosterName> players = new() { [World.FirstPlayerId] = new RosterName("Ada", Appearance.Plain) };
        story.Design(World.FirstPlayerId, true);
        page.Open(Wardrobe.Starter, true);
        page.Follow(story, players, World.FirstPlayerId, 4567);
        string[] texts = Texts(page);
        texts.ShouldContain("Ada");
        texts.ShouldContain("choosing");
        texts.ShouldContain(text => text.Contains("4567", StringComparison.Ordinal));

        players[World.FirstPlayerId + 1] = new RosterName("Bob", Appearance.Plain);
        players[World.FirstPlayerId + 2] = new RosterName("Cyd", Appearance.Plain);
        story.Design(World.FirstPlayerId + 1, true);
        page.Follow(story, players, World.FirstPlayerId, 4567);
        Texts(page).ShouldContain("Bob");
        Texts(page).Count(text => text == "ready").ShouldBe(1);
        Texts(page).ShouldNotContain(text => text.Contains("4567", StringComparison.Ordinal));

        // What was just picked is told before the player is ready with it.
        Line(page, "Skin").Step(1);
        driver.Press(page, "Lock in");
        asked.ShouldBe(["look", "ready"]);
        page.IsLocked.ShouldBeTrue();
        page.Shot.ShouldBe(FittingShot.Party);
        page.Follow(story, players, World.FirstPlayerId, 4567);
        Texts(page).ShouldContain("Waiting for Bob");
        Lines(page).ShouldAllBe(line => line.IsLocked);
        driver.Below(page).OfType<CheckButton>().Single().Disabled.ShouldBeTrue();
        story.Design(World.FirstPlayerId, false);
        story.Design(World.FirstPlayerId + 1, false);
        page.Follow(story, players, World.FirstPlayerId, 4567);
        Texts(page).ShouldContain("The story begins");
        driver.Press(page, "Change something");
        asked[^1].ShouldBe("not ready");
        Lines(page).ShouldAllBe(line => !line.IsLocked);

        // In a story that is under way there is no way back.
        story.IsGathering = false;
        page.Follow(story, players, World.FirstPlayerId, null);
        driver.Press(page, "Lock in");
        page.Follow(story, players, World.FirstPlayerId, null);
        Texts(page).ShouldContain("On your way...");
        driver.Below(page).OfType<Button>().Single(button => button.Text == "Lock in").Disabled.ShouldBeTrue();
        await Leave(page);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>The panel ends where the page does and leaves room on the screen, whatever the hero wears.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task ThePageFitsWhateverIsWorn()
    {
        watch.Found.Clear();
        FittingScreen page = Show(new FittingScreen(Ui, Wardrobe));
        page.Open(Wardrobe.Starter, true);
        driver.Below(page).OfType<CheckButton>().Single().ButtonPressed = true;

        foreach ((string label, int choices) in new[] { ("Outfit", 6), ("Hair and headwear", Wardrobe.Hairs.Count(hair => hair is { IsOffered: true, Outfit: null })) })
        {
            for (int choice = 0; choice < choices; choice++)
            {
                Line(page, label).Step(1);
                await driver.Frames(2);
                PanelContainer panel = driver.Below(page).OfType<PanelContainer>().First();
                Control inner = panel.GetChildren().OfType<Control>().Single();
                Rect2 whole = panel.GetGlobalRect();
                string name = Line(page, label).Named;
                driver.Below(inner).OfType<Control>().ShouldAllBe(part => whole.Encloses(part.GetGlobalRect()), name);
                (whole.End.Y - inner.GetGlobalRect().End.Y).ShouldBeInRange(1, 20, name);
                whole.End.Y.ShouldBeLessThan(890, name);
            }
        }

        await Leave(page);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>The panel lies behind everything on its page and ends where the page does, whichever page follows whichever.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task ThePanelFitsEveryPage()
    {
        watch.Found.Clear();
        Settings.Look = Wardrobe.Starter;
        MenuScreen menu = Show(Made.Menu(""));
        PanelContainer panel = driver.Below(menu).OfType<PanelContainer>().Single();
        MenuTab[] tabs = Enum.GetValues<MenuTab>();

        foreach ((MenuTab from, MenuTab to) in tabs.SelectMany(from => tabs.Select(to => (from, to))))
        {
            menu.Open(from);
            await driver.Frames(2);
            menu.Open(to);
            await Fits($"{to} after {from}");
        }

        await Leave(menu);
        watch.Found.ShouldBeEmpty();

        async Task Fits(string name)
        {
            await driver.Frames(2);
            Control page = panel.GetChildren().OfType<Control>().Single();
            Rect2 whole = panel.GetGlobalRect();
            driver.Below(page).OfType<Control>().ShouldAllBe(part => whole.Encloses(part.GetGlobalRect()), name);
            (whole.End.Y - page.GetGlobalRect().End.Y).ShouldBeInRange(1, 20, name);
            whole.End.Y.ShouldBeLessThan(900, name);
        }
    }

    private string[] Texts(Node screen)
        => [.. driver.Below(screen).OfType<Label>().Where(label => !label.IsQueuedForDeletion()).Select(label => label.Text)];

    private LookPicker[] Lines(Node page)
        => [.. driver.Below(page).OfType<LookPicker>().Where(line => !line.IsQueuedForDeletion())];

    // The lines by what they choose, without the space that sets the parts of something in from it.
    private string[] Labels(Node page)
        => [.. Lines(page).Select(line => line.Label.Trim())];

    // The first line by a label: a part of what is worn on the head comes before a part of the outfit by the same name.
    private LookPicker Line(Node page, string label)
        => Lines(page).First(line => line.Label.Trim() == label);

    // What a line writes when it is drawn anew.
    private async Task<List<string>> Shown(LookPicker line)
    {
        Ui.Written.Clear();
        line.QueueRedraw();
        await driver.Frames(2);
        return Ui.Written;
    }

    private T Show<T>(T screen)
        where T : Node
    {
        shown.Add(screen);
        TestScene.AddChild(screen);
        return screen;
    }

    private async Task Leave(Node screen)
    {
        await driver.LetGo();
        shown.Remove(screen);
        TestScene.RemoveChild(screen);
        screen.QueueFree();
        await driver.Frames(2);
    }
}
