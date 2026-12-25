namespace Markwardt.ActionSim;

/// <summary>
/// The page of the title screen a player makes their hero on, and the lines it is made of: built for real, played with a gamepad
/// and the mouse the way the engine reports them, and read back through what they write and through the settings they change.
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
    /// their parts. A choice is kept at once and shown on the hero beside the page, another way to wear the hair or another outfit
    /// brings the lines of its own parts, and the place on the page is kept through it.
    /// </summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task TheHeroIsDressedOnItsPage()
    {
        watch.Found.Clear();
        Settings.Look = Wardrobe.Starter;
        MenuScreen menu = Show(Made.Menu(""));
        await driver.Frames(3);
        driver.Below(menu).OfType<LookPicker>().ShouldBeEmpty();
        driver.Press(menu, "Hero");
        await driver.Frames(3);
        OutfitStyle outfit = Wardrobe.Outfit(Settings.Look);
        Labels(menu).ShouldBe([.. usualLines, .. outfit.Parts.Select(part => part.Name)]);
        Lines(menu).Select(line => line.Named).ShouldBe(["Male", "Bright", "Leaf", "Peach", "Tousled", "Auburn", "Wayfarer", .. outfit.Parts.Select(part => part.Dye.ToString())]);
        Lines(menu)[0].HasFocus().ShouldBeTrue();
        driver.Below(menu).OfType<Label>().ShouldContain(label => label.Text == "YOUR HERO");
        PlayerView hero = driver.Below(menu).OfType<PlayerView>().Single();
        (await driver.Until(() => hero.Tint == Wardrobe.Tint(Settings.Look))).ShouldBeTrue();

        // The gamepad goes down the lines and changes the one it is on.
        await driver.Tap(JoyButton.DpadRight);
        Settings.Look.ShouldBe(Wardrobe.Starter.With(LookPart.Body, 1));
        Lines(menu)[0].Named.ShouldBe("Female");
        await driver.Tap(JoyButton.DpadDown);
        await driver.Tap(JoyButton.DpadDown);
        Lines(menu)[2].HasFocus().ShouldBeTrue();
        await driver.Tap(JoyButton.DpadLeft);
        Settings.Look[LookPart.Eyes].ShouldBe(Wardrobe.Starter[LookPart.Eyes] - 1);
        Line(menu, "Eyes").Named.ShouldBe(Wardrobe.EyeColors[Settings.Look[LookPart.Eyes]].Name);

        // A hat has parts of its own, each with a line for its color, and the line that brought them keeps the focus.
        int pointed = Wardrobe.Hairs.ToList().FindIndex(hair => hair.Name == "Pointed hat");
        LookPicker hairs = Line(menu, "Hair and headwear");
        hairs.GrabFocus();
        hairs.Pick(pointed);
        await driver.Frames(3);
        GodotObject.IsInstanceValid(hairs).ShouldBeFalse();
        HairStyle hat = Wardrobe.Hair(Settings.Look);
        hat.Name.ShouldBe("Pointed hat");
        hat.Parts.Count.ShouldBe(3);
        Labels(menu).ShouldBe([.. usualLines[..6], .. hat.Parts.Select(part => part.Name), "Outfit", .. outfit.Parts.Select(part => part.Name)]);
        Line(menu, "Hair and headwear").HasFocus().ShouldBeTrue();
        Line(menu, "Hair and headwear").Named.ShouldBe("Pointed hat");

        for (int index = 0; index < hat.Parts.Count; index++)
        {
            Line(menu, hat.Parts[index].Name).Named.ShouldBe(hat.Parts[index].Dye.ToString());
            Settings.Look[LookPart.HeadFirst + index].ShouldBe((int)hat.Parts[index].Dye);
        }

        // A color for a part is kept and leaves the page as it is.
        LookPicker band = Line(menu, hat.Parts[1].Name);
        band.Pick((int)Dye.Lime);
        await driver.Frames(2);
        Settings.Look[LookPart.HeadSecond].ShouldBe((int)Dye.Lime);
        Wardrobe.Color(Settings.Look, LookPart.HeadSecond).ShouldBe(Wardrobe.Dyes[(int)Dye.Lime].Color);
        GodotObject.IsInstanceValid(band).ShouldBeTrue();
        Line(menu, hat.Parts[1].Name).ShouldBeSameAs(band);

        // Another outfit comes with its own parts in its own colors, and the color of the hat stays.
        Appearance before = Settings.Look;
        Line(menu, "Outfit").GrabFocus();
        Line(menu, "Outfit").Step(1);
        await driver.Frames(3);
        OutfitStyle next = Wardrobe.Outfit(Settings.Look);
        next.ShouldBeSameAs(Wardrobe.Outfits[1]);
        Settings.Look.ShouldBe(Wardrobe.Pick(before, LookPart.Outfit, 1));
        Settings.Look[LookPart.HeadSecond].ShouldBe((int)Dye.Lime);
        Labels(menu).ShouldBe([.. usualLines[..6], .. hat.Parts.Select(part => part.Name), "Outfit", .. next.Parts.Select(part => part.Name)]);
        Line(menu, "Outfit").HasFocus().ShouldBeTrue();
        Line(menu, next.Parts[0].Name).Step(-1);
        Settings.Look[LookPart.OutfitFirst].ShouldBe(Mathf.PosMod((int)next.Parts[0].Dye - 1, Wardrobe.Dyes.Count));
        (await driver.Until(() => hero.Tint == Wardrobe.Tint(Settings.Look))).ShouldBeTrue();
        hero.Tint.ShouldBe(Wardrobe.Dyes[Settings.Look[LookPart.OutfitFirst]].Color);

        // A click on a color of a part takes it.
        LookPicker last = Line(menu, next.Parts[^1].Name);
        await driver.Click(last, new Vector2(200 + ((last.Size.X - 200) * ((int)Dye.Teal + 0.5f) / Wardrobe.Dyes.Count), 15));
        last.HasFocus().ShouldBeTrue();
        Settings.Look[LookPart.OutfitFirst + next.Parts.Count - 1].ShouldBe((int)Dye.Teal);

        // Chance makes a whole new hero, and the look a hero starts with is one press away.
        Appearance dressed = Settings.Look;
        driver.Press(menu, "Surprise me");
        await driver.Frames(3);
        Settings.Look.ShouldNotBe(dressed);
        Enum.GetValues<LookPart>().ShouldAllBe(part => Settings.Look[part] < Wardrobe.Count(part));
        Lines(menu).Length.ShouldBe(7 + Wardrobe.Hair(Settings.Look).Parts.Count + Wardrobe.Outfit(Settings.Look).Parts.Count);
        Line(menu, "Outfit").Named.ShouldBe(Wardrobe.Outfit(Settings.Look).Name);
        Line(menu, "Skin").Named.ShouldBe(Wardrobe.Skins[Settings.Look[LookPart.Skin]].Name);
        driver.Press(menu, "Start over");
        await driver.Frames(3);
        Settings.Look.ShouldBe(Wardrobe.Starter);
        Labels(menu).ShouldBe([.. usualLines, .. outfit.Parts.Select(part => part.Name)]);

        // The page closes with the pages after it, and what was chosen is written down when the screen is left.
        menu.Open(MenuTab.Controls);
        await driver.Frames(3);
        driver.Below(menu).OfType<LookPicker>().ShouldBeEmpty();
        int saves = Settings.Saves;
        await Leave(menu);
        Settings.Saves.ShouldBe(saves + 1);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>The panel lies behind everything on its page and ends where the page does, whichever page follows whichever: one with just as many lines, as when a player leafs through the outfits, too.</summary>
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

        menu.Open(MenuTab.Hero);
        await Fits("the page of the hero");

        foreach ((string label, int choices) in new[] { ("Outfit", Wardrobe.Outfits.Count), ("Hair and headwear", Wardrobe.Hairs.Count) })
        {
            for (int choice = 0; choice < choices; choice++)
            {
                Line(menu, label).Step(1);
                await Fits(Line(menu, label).Named);
            }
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

    /// <summary>While the hero is dressed it is seen from close by, from closer still while its head is chosen for, and from afar again on the other pages.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task TheHeroIsSeenFromCloseBy()
    {
        watch.Found.Clear();
        Settings.Look = Wardrobe.Pick(Wardrobe.Starter, LookPart.Hair, Wardrobe.Hairs.ToList().FindIndex(hair => hair.Name == "Knight helm"));
        MenuScreen menu = Show(Made.Menu(""));
        Camera3D lens = driver.Below(menu).OfType<Camera3D>().Single();
        PlayerView hero = driver.Below(menu).OfType<PlayerView>().Single();
        (await driver.Until(() => Away(lens) > 6.2f)).ShouldBeTrue();
        float turned = Turning(hero, lens);
        menu.Open(MenuTab.Hero);
        (await driver.Until(() => Away(lens) is > 3.5f and < 4.1f)).ShouldBeTrue();
        lens.Position.Y.ShouldBeLessThan(1.6f);

        // The hero turns to show itself while it is dressed, and stands as it stood on the other pages.
        (await driver.Until(() => MathF.Abs(Mathf.AngleDifference(turned, Turning(hero, lens))) > 0.4f, 8)).ShouldBeTrue();

        foreach (string label in new[] { "Eyes", "Plume" })
        {
            Line(menu, label).GrabFocus();
            (await driver.Until(() => Away(lens) < 2)).ShouldBeTrue(label);
            Line(menu, "Outfit").GrabFocus();
            (await driver.Until(() => Away(lens) is > 3.5f and < 4.1f)).ShouldBeTrue(label);
        }

        foreach (string label in new[] { "Body", Wardrobe.Outfits[0].Parts[^1].Name })
        {
            Line(menu, "Hair color").GrabFocus();
            (await driver.Until(() => Away(lens) < 2)).ShouldBeTrue(label);
            Line(menu, label).GrabFocus();
            (await driver.Until(() => Away(lens) is > 3.5f and < 4.1f)).ShouldBeTrue(label);
        }

        // The head is in the picture from close by: the camera looks at about its height.
        Line(menu, "Face").GrabFocus();
        (await driver.Until(() => Away(lens) < 1.9f)).ShouldBeTrue();
        lens.Position.Y.ShouldBeInRange(1.3f, 1.8f);
        menu.Open(MenuTab.Settings);
        (await driver.Until(() => Away(lens) > 6.2f)).ShouldBeTrue();
        float after = 0;
        (await driver.Until(() => MathF.Abs(after = Mathf.AngleDifference(turned, Turning(hero, lens))) < 0.05f)).ShouldBeTrue($"turned by {after}");
        await Leave(menu);
        watch.Found.ShouldBeEmpty();
    }

    // How far the camera is from where the hero stands, over the ground.
    private float Away(Camera3D lens)
        => new Vector2(lens.Position.X, lens.Position.Z).Length();

    // Where the hero faces, seen from where the camera is: both go around the plaza together, so this only changes when the hero turns by itself.
    private float Turning(PlayerView hero, Camera3D lens)
        => Mathf.AngleDifference(MathF.Atan2(lens.Position.X, lens.Position.Z), hero.Rotation.Y);

    private LookPicker[] Lines(Node menu)
        => [.. driver.Below(menu).OfType<LookPicker>().Where(line => !line.IsQueuedForDeletion())];

    // The lines by what they choose, without the space that sets the parts of something in from it.
    private string[] Labels(Node menu)
        => [.. Lines(menu).Select(line => line.Label.Trim())];

    // The first line by a label: a part of what is worn on the head comes before a part of the outfit by the same name.
    private LookPicker Line(Node menu, string label)
        => Lines(menu).First(line => line.Label.Trim() == label);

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
