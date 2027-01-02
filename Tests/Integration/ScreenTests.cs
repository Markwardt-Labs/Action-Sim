namespace Markwardt.LingeringSky;

/// <summary>
/// The screens as a player meets them, run for real frames and on real sockets of this machine but without a picture: the title
/// screen with its pages, a match hosted from this game that plays by itself, and the way from one screen to the other.
/// </summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class ScreenTests(Node testScene) : TestClass(testScene)
{
    private readonly Backstage backstage = new();
    private readonly ErrorWatch watch = new();
    private readonly LocalMatchmaker matchmaker = new(new Matchmaker(TestWorld.Content));
    private readonly SceneDriver driver = new(testScene);
    private readonly List<Node> shown = [];
    private Screens? screens;

    private Screens Made => screens ?? throw new InvalidOperationException("The screens were not built.");

    private FakeSettings Settings => backstage.Settings;

    /// <summary>Builds what makes the screens, as the game does when it starts.</summary>
    [SetupAll]
    public void Build()
    {
        backstage.Views.Prepare();
        screens = backstage.Screens(matchmaker);
        TestScene.AddChild(screens.Sounds);
        TestScene.AddChild(screens.Titles);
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
        Made.Titles.QueueFree();
    }

    /// <summary>Lets go of every key and takes down whatever a test that failed has left standing.</summary>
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
        await driver.Frames(2);
    }

    /// <summary>
    /// The title screen shows what it was told and each of its pages, its settings take effect at once and are written down, and its
    /// buttons ask for a match to be hosted or joined with what the player entered.
    /// </summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task TheTitleScreenHostsAndJoins()
    {
        watch.Found.Clear();
        Settings.Mode = GameMode.Story;
        Settings.Port = 27999;
        MenuScreen menu = Show(Made.Menu("The host stopped."));
        int hosted = 0;
        string joined = "";
        bool quit = false;
        BattleKind battle = BattleKind.Rounds;
        menu.Hosted += (port, kind) => (hosted, battle) = (port, kind);
        menu.Joined += address => joined = address;
        menu.Quit += () => quit = true;
        await driver.Frames(3);
        driver.Below(menu).OfType<Label>().ShouldContain(label => label.Text == "The host stopped.");
        Button[] choices = Choices(menu);
        choices.Select(button => button.Text).ShouldBe(["Start", "Load", "Join", "Settings", "Quit"]);
        choices[0].HasFocus().ShouldBeTrue();
        choices[1].Disabled.ShouldBeTrue("no journey is under way");
        choices[1].FocusMode.ShouldBe(Control.FocusModeEnum.None);
        choices[2].GrabFocus();
        choices[2].HasFocus().ShouldBeTrue();

        foreach (MenuTab tab in Enum.GetValues<MenuTab>())
        {
            menu.Open(tab);
            await driver.Frames(3);
        }

        SettingsPanel options = driver.Below(menu).OfType<SettingsPanel>().Single();
        options.Tab.ShouldBe(SettingsTab.Gameplay);
        driver.Press(options, "Sound");
        HSlider master = Named<HSlider>(options, "Master");
        master.Value = 0.25;
        Settings.Master.ShouldBe(0.25f, 0.001f);
        AudioServer.GetBusVolumeDb(0).ShouldBe(Mathf.LinearToDb(0.25f), 0.01f);
        int saves = Settings.Saves;
        master.EmitSignal(Slider.SignalName.DragEnded, true);
        Settings.Saves.ShouldBe(saves + 1);
        driver.Press(options, "Controls");
        Named<HSlider>(options, "Sensitivity").Value = 2;
        Settings.Sensitivity.ShouldBe(2f, 0.001f);
        saves = Settings.Saves;
        CheckButton invert = Named<CheckButton>(options, "InvertsLook");
        invert.ButtonPressed = true;
        Settings.InvertsLook.ShouldBeTrue();
        Settings.Saves.ShouldBe(saves + 1);
        invert.ButtonPressed = false;
        Settings.Sensitivity = 1;

        driver.Press(menu, "Battle Mode");
        await driver.Frames(2);
        driver.Press(Column(menu), "Host");
        await driver.Frames(2);
        LineEdit name = driver.Below(menu).OfType<LineEdit>().First();
        name.Text = "Ada";
        name.EmitSignal(LineEdit.SignalName.TextChanged, name.Text);
        Settings.Name.ShouldBe("Ada");
        LineEdit port = driver.Below(menu).OfType<LineEdit>().Last();
        port.Text = "70000";
        port.EmitSignal(LineEdit.SignalName.TextChanged, port.Text);
        Settings.Port.ShouldBe(27999);
        port.Text = "28123";
        port.EmitSignal(LineEdit.SignalName.TextChanged, port.Text);
        Settings.Port.ShouldBe(28123);
        saves = Settings.Saves;
        port.EmitSignal(LineEdit.SignalName.TextSubmitted, port.Text);
        hosted.ShouldBe(28123);
        Settings.Saves.ShouldBe(saves + 1);
        hosted = 0;
        battle.ShouldBe(BattleKind.Rounds);
        OptionButton[] picks = [.. driver.Below(menu).OfType<OptionButton>()];
        picks.Length.ShouldBe(2);
        picks[0].ItemCount.ShouldBe(backstage.Journeys.Count);
        picks[0].EmitSignal(OptionButton.SignalName.ItemSelected, 2);
        backstage.Journeys.Last.ShouldBe(2);
        backstage.Journeys.Last = 0;
        Enumerable.Range(0, picks[1].ItemCount).Select(picks[1].GetItemText).ShouldBe(backstage.Content.Battles.All.Select(kind => kind.Name));
        picks[1].EmitSignal(OptionButton.SignalName.ItemSelected, (int)BattleKind.Teams);
        driver.Press(menu, "Start hosting");
        hosted.ShouldBe(28123);
        battle.ShouldBe(BattleKind.Teams);

        driver.Press(Column(menu), "Join");
        await driver.Frames(2);
        LineEdit address = driver.Below(menu).OfType<LineEdit>().Single(field => field.PlaceholderText.Contains("192.168", StringComparison.Ordinal));
        address.Text = "10.1.2.3:4567";
        address.EmitSignal(LineEdit.SignalName.TextChanged, address.Text);
        driver.Press(Page(menu), "Join");
        joined.ShouldBe("10.1.2.3:4567");
        Settings.Address.ShouldBe("10.1.2.3:4567");
        joined = "";
        address.EmitSignal(LineEdit.SignalName.TextSubmitted, address.Text);
        joined.ShouldBe("10.1.2.3:4567");
        quit.ShouldBeFalse();
        driver.Press(menu, "Quit");
        quit.ShouldBeTrue();

        saves = Settings.Saves;
        await Strike(menu);
        Settings.Saves.ShouldBe(saves + 1);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>A new journey takes an empty place, or one that holds a journey only when asked twice.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task ANewJourneyIsStarted()
    {
        watch.Found.Clear();
        FakeJourneys journeys = backstage.Journeys;
        Shortcut shortcut = new();
        journeys.Write(0, new JourneyRecord());
        journeys.Write(1, shortcut.To(StoryBeat.Tipping, WeaponId.Knife));
        journeys.Write(2, shortcut.To(StoryBeat.Magpie, WeaponId.Mallet));
        journeys.Last = 1;
        Settings.Mode = GameMode.Story;
        MenuScreen menu = Show(Made.Menu(""));
        List<int> begun = [];
        menu.Begun += begun.Add;
        driver.Press(Column(menu), "Start");
        await driver.Frames(3);
        StoryWords words = new();
        Button[] rows = Rows(menu);
        rows.Select(row => row.Text).ShouldBe(["1.  Empty", $"2.  {words.Beat(StoryBeat.Tipping)}", $"3.  {words.Beat(StoryBeat.Magpie)}"]);
        rows[0].HasFocus().ShouldBeTrue("the first empty place is offered");
        rows[2].EmitSignal(BaseButton.SignalName.Pressed);
        rows[2].Text.ShouldBe("Really start over?");
        begun.ShouldBeEmpty();
        journeys.Read(2).IsBegun.ShouldBeTrue();
        rows[2].EmitSignal(BaseButton.SignalName.Pressed);
        begun.ShouldBe([2]);
        journeys.Read(2).ShouldBe(new JourneyRecord());
        journeys.Last.ShouldBe(2);
        rows[0].EmitSignal(BaseButton.SignalName.Pressed);
        begun.ShouldBe([2, 0]);
        journeys.Read(1).IsBegun.ShouldBeTrue();
        await Strike(menu);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>The page to load from tells how far each of the player's journeys has come, goes on with the one that is chosen, and gives one up only when asked twice.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task TheJourneysAreLoaded()
    {
        watch.Found.Clear();
        FakeJourneys journeys = backstage.Journeys;
        Shortcut shortcut = new();
        journeys.Write(0, new JourneyRecord());
        journeys.Write(1, shortcut.To(StoryBeat.Tipping, WeaponId.Knife));
        journeys.Write(2, shortcut.To(StoryBeat.Magpie, WeaponId.Mallet));
        journeys.Last = 1;
        Settings.Mode = GameMode.Story;
        MenuScreen menu = Show(Made.Menu(""));
        List<int> begun = [];
        menu.Begun += begun.Add;
        driver.Press(Column(menu), "Load");
        await driver.Frames(3);
        StoryWords words = new();
        Button[] rows = Rows(menu);
        rows.Select(row => row.Text).ShouldBe(["1.  Empty", $"2.  {words.Beat(StoryBeat.Tipping)}", $"3.  {words.Beat(StoryBeat.Magpie)}"]);
        rows[0].Disabled.ShouldBeTrue();
        rows[1].HasFocus().ShouldBeTrue("the journey played last is offered");
        rows[2].TooltipText.ShouldBe("Charms: 6 of 6");
        rows[2].EmitSignal(BaseButton.SignalName.Pressed);
        begun.ShouldBe([2]);
        journeys.Last.ShouldBe(2);

        Button[] erasers = [.. driver.Below(menu).OfType<Button>().Where(button => button.Text == "Erase")];
        erasers.Length.ShouldBe(2);
        erasers[0].EmitSignal(BaseButton.SignalName.Pressed);
        erasers[0].Text.ShouldBe("Really erase?");
        journeys.Read(1).IsBegun.ShouldBeTrue();
        erasers[0].EmitSignal(BaseButton.SignalName.Pressed);
        journeys.Read(1).ShouldBe(new JourneyRecord());
        await driver.Frames(3);
        Button last = driver.Below(menu).OfType<Button>().Single(button => button.Text == "Erase");
        last.EmitSignal(BaseButton.SignalName.Pressed);
        last.EmitSignal(BaseButton.SignalName.Pressed);
        await driver.Frames(3);
        Page(menu).Visible.ShouldBeFalse("there is nothing left to load");
        Choices(menu)[1].Disabled.ShouldBeTrue();
        Choices(menu)[0].HasFocus().ShouldBeTrue();
        await Strike(menu);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>The keys that walk move through the title screen as the arrows do, and are still letters while a name is typed.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task TheMenuIsSteeredWithTheMovementKeys()
    {
        watch.Found.Clear();
        backstage.Journeys.Write(0, new Shortcut().To(StoryBeat.Tipping, WeaponId.Knife));
        Settings.Mode = GameMode.Story;
        MenuScreen menu = Show(Made.Menu(""));
        await driver.Frames(3);
        Button[] choices = Choices(menu);
        choices[0].HasFocus().ShouldBeTrue();
        await driver.Tap(Key.S);
        choices[1].HasFocus().ShouldBeTrue();
        await driver.Tap(Key.S);
        choices[2].HasFocus().ShouldBeTrue();
        await driver.Tap(Key.W);
        choices[1].HasFocus().ShouldBeTrue();
        await driver.Tap(Key.D);
        menu.Mode.ShouldBe(GameMode.Battle);
        await driver.Tap(Key.A);
        menu.Mode.ShouldBe(GameMode.Story);
        await driver.Tap(Key.D);

        menu.Open(MenuTab.Host);
        await driver.Frames(2);
        LineEdit name = driver.Below(menu).OfType<LineEdit>().First();
        name.GrabFocus();
        name.Edit();
        name.Text = "";

        foreach ((Key key, char letter) in new[] { (Key.W, 'w'), (Key.A, 'a'), (Key.S, 's'), (Key.D, 'd') })
        {
            Input.ParseInputEvent(new InputEventKey { Keycode = key, PhysicalKeycode = key, Unicode = letter, Pressed = true });
            await driver.Frames(3);
            Input.ParseInputEvent(new InputEventKey { Keycode = key, PhysicalKeycode = key, Pressed = false });
            await driver.Frames(2);
        }

        name.Text.ShouldBe("wasd");
        name.HasFocus().ShouldBeTrue();
        menu.Mode.ShouldBe(GameMode.Battle);

        // A field that the cursor comes to is written in at once, also after Enter, and the keys that turn the pages are letters in it.
        await driver.Tap(Key.Down);
        name.HasFocus().ShouldBeFalse();
        await driver.Tap(Key.Up);
        name.HasFocus().ShouldBeTrue();
        name.Text = "";

        foreach ((Key key, char letter) in new[] { (Key.Q, 'q'), (Key.Enter, '\0'), (Key.E, 'e') })
        {
            Input.ParseInputEvent(new InputEventKey { Keycode = key, PhysicalKeycode = key, Unicode = letter, Pressed = true });
            await driver.Frames(3);
            Input.ParseInputEvent(new InputEventKey { Keycode = key, PhysicalKeycode = key, Pressed = false });
            await driver.Frames(2);
        }

        name.Text.ShouldBe("qe");
        menu.Mode.ShouldBe(GameMode.Battle);
        await driver.Tap(Key.Escape);
        driver.Below(menu).OfType<LineEdit>().ShouldBeEmpty();
        await Strike(menu);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>
    /// When the game has just begun there is a sky behind the title screen from its first frame on and nothing that covers it, the camera
    /// comes down to the town once that stands, nobody is in it, and the screen can be used and left at any moment.
    /// </summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task TheTownLiesBehindTheStory()
    {
        watch.Found.Clear();
        Settings.Mode = GameMode.Story;

        // Screens of its own, whose town nobody has built yet.
        Screens own = backstage.Screens(matchmaker);
        Show(own.Sounds);
        TitleStage stage = Show(own.Titles);
        MenuScreen hasty = Show(own.Menu("", true));
        await driver.Frames(4);
        await Strike(hasty);
        MenuScreen menu = Show(own.Menu("", true));
        TitleScene scene = menu.Scene.ShouldBeOfType<HarborTitle>();
        scene.IsBuilt.ShouldBeFalse();
        driver.Below(stage).OfType<StorySky>().Count().ShouldBe(1);
        driver.Below(menu).ShouldNotContain(node => node is ColorRect);
        Camera3D lens = driver.Below(scene).OfType<Camera3D>().Single();
        lens.Current.ShouldBeTrue();
        Pitch(lens).ShouldBeGreaterThan(0.8f);
        Choices(menu)[0].HasFocus().ShouldBeTrue();
        (await driver.Until(() => scene.IsSettled, 60)).ShouldBeTrue();
        Pitch(lens).ShouldBeInRange(0.1f, 0.35f);
        SceneView town = driver.Below(stage).OfType<SceneView>().Single();
        town.IsVisibleInTree().ShouldBeTrue();
        town.Failure.ShouldBeNull();
        driver.Below(stage).ShouldNotContain(node => node is PlayerView || node is FolkView);
        await Strike(menu);
        own.Sounds.Hush();
        await driver.Wait(0.2);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>
    /// Each way to play has a scene and choices of its own, only one scene is shown at a time and is kept for later, the camera stands
    /// where it looks at it without coming down again, and the one last chosen is where the title screen opens again.
    /// </summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task EveryModeHasATitleOfItsOwn()
    {
        watch.Found.Clear();
        ModeBook modes = new();
        modes.All.Select(mode => mode.Mode).ShouldBe(Enum.GetValues<GameMode>());
        modes.All.Select(mode => mode.Track).ShouldBeUnique();
        modes.All.Select(mode => mode.Ambience).ShouldBeUnique();
        Settings.Mode = GameMode.Battle;
        MenuScreen menu = Show(Made.Menu("", true));
        await driver.Frames(2);
        menu.Mode.ShouldBe(GameMode.Battle);
        TitleScene court = menu.Scene.ShouldBeOfType<CourtTitle>();
        Choices(menu).Select(button => button.Text).ShouldBe(["Host", "Join", "Settings", "Quit"]);
        driver.Below(Made.Titles).OfType<Atmosphere>().Count().ShouldBe(1);
        (await driver.Until(() => court.IsSettled, 60)).ShouldBeTrue();
        driver.Below(Made.Titles).ShouldNotContain(node => node is PlayerView || node is EnemyView);

        await driver.Tap(Key.E);
        menu.Mode.ShouldBe(GameMode.Story);
        Settings.Mode.ShouldBe(GameMode.Story);
        court.IsVisibleInTree().ShouldBeFalse();
        driver.Below(Made.Titles).OfType<Atmosphere>().ShouldBeEmpty();
        driver.Below(Made.Titles).OfType<StorySky>().Count().ShouldBe(1);
        Camera3D lens = driver.Below(menu.Scene).OfType<Camera3D>().Single();
        Pitch(lens).ShouldBeLessThan(0.45f, "only the game's beginning starts in the sky");
        TitleScene harbor = menu.Scene;
        (await driver.Until(() => harbor.IsSettled, 60)).ShouldBeTrue();
        driver.Below(harbor).OfType<SceneView>().Single().IsVisibleInTree().ShouldBeTrue();
        Choices(menu)[0].HasFocus().ShouldBeTrue();
        await driver.Tap(Key.Right);
        menu.Mode.ShouldBe(GameMode.Battle);
        menu.Scene.ShouldBe(court);
        court.IsSettled.ShouldBeTrue();
        await driver.Tap(Key.Left);
        menu.Mode.ShouldBe(GameMode.Story);
        harbor.IsSettled.ShouldBeTrue();
        await driver.Tap(JoyButton.LeftShoulder);
        menu.Mode.ShouldBe(GameMode.Battle);

        // While a name is typed its letters are no keys, and Escape closes the page.
        menu.Open(MenuTab.Host);
        await driver.Frames(2);
        LineEdit name = driver.Below(menu).OfType<LineEdit>().First();
        name.GrabFocus();
        name.Edit();
        name.Text = "";
        Input.ParseInputEvent(new InputEventKey { Keycode = Key.E, PhysicalKeycode = Key.E, Unicode = 'e', Pressed = true });
        await driver.Frames(3);
        Input.ParseInputEvent(new InputEventKey { Keycode = Key.E, PhysicalKeycode = Key.E, Pressed = false });
        await driver.Frames(2);
        name.Text.ShouldBe("e");
        menu.Mode.ShouldBe(GameMode.Battle);
        driver.Below(menu).OfType<Button>().Last().GrabFocus();
        await driver.Tap(Key.Escape);
        driver.Below(menu).OfType<PanelContainer>().Single().Visible.ShouldBeFalse();
        Choices(menu)[0].HasFocus().ShouldBeTrue();

        // The pages of the settings are turned with the same keys.
        menu.Open(MenuTab.Settings);
        await driver.Frames(2);
        await driver.Tap(Key.E);
        menu.Mode.ShouldBe(GameMode.Battle);
        driver.Below(menu).OfType<SettingsPanel>().Single().Tab.ShouldBe(SettingsTab.Video);
        driver.Press(menu, "Story Mode");
        menu.Mode.ShouldBe(GameMode.Story);
        driver.Below(menu).OfType<PanelContainer>().Single().Visible.ShouldBeFalse();
        await Strike(menu);

        menu = Show(Made.Menu(""));
        menu.Mode.ShouldBe(GameMode.Story);
        await Strike(menu);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>A friend's story is listed where stories are looked for and a match is not, and the hero of the chosen journey comes along.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task AFriendsStoryIsFound()
    {
        watch.Found.Clear();
        using ServerRunner story = matchmaker.Serve("Bob's story", 0, 5, out string problem, new Shortcut().To(StoryBeat.Reeds, WeaponId.Knife)).ShouldNotBeNull(problem);
        Settings.Port = story.Port;
        MenuScreen menu = Show(Made.Menu(""));
        (string Address, int Slot)? asked = null;
        menu.Accompanied += (address, slot) => asked = (address, slot);
        menu.Open(MenuTab.Join);
        await driver.Wait(1);
        driver.Below(menu).OfType<ItemList>().Single().GetItemText(0).ShouldNotContain("story");
        menu.Open(MenuTab.Company);
        ItemList list = driver.Below(menu).OfType<ItemList>().Single();
        (await driver.Until(() => list.ItemCount == 1 && list.GetItemText(0).StartsWith("Bob's story", StringComparison.Ordinal))).ShouldBeTrue();
        list.GetItemText(0).ShouldContain($"0/{Tuning.PartySize}, {new StoryWords().Beat(StoryBeat.Reeds).ToLowerInvariant()}");
        OptionButton pick = driver.Below(menu).OfType<OptionButton>().Single();
        pick.Select(2);
        pick.EmitSignal(OptionButton.SignalName.ItemSelected, 2);
        list.EmitSignal(ItemList.SignalName.ItemSelected, 0);
        driver.Press(Page(menu), "Join");
        asked.ShouldBe(($"127.0.0.1:{story.Port}", 2));
        await Strike(menu);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>The join page finds a match that is hosted on this machine over real sockets.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task AMatchOnThisMachineIsFound()
    {
        watch.Found.Clear();
        using ServerRunner runner = matchmaker.Serve("Here", 0, 5, out string problem).ShouldNotBeNull(problem);
        Settings.Port = runner.Port;
        MenuScreen menu = Show(Made.Menu(""));
        menu.Open(MenuTab.Join);
        ItemList list = driver.Below(menu).OfType<ItemList>().Single();
        (await driver.Until(() => list.ItemCount == 1 && list.GetItemText(0).StartsWith("Here", StringComparison.Ordinal))).ShouldBeTrue();
        list.GetItemText(0).ShouldContain($"0/{Tuning.MaxPlayers}, Monster Rounds, in the lobby");
        list.GetItemText(0).ShouldContain($"127.0.0.1:{runner.Port}");
        list.GetItemMetadata(0).AsString().ShouldBe($"127.0.0.1:{runner.Port}");
        await Strike(menu);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>
    /// A match hosted from this game is entered, started by its leader and played by a bot until monsters are fought, with the display
    /// drawn over it every frame and the menu over it opened and closed, and leaving it stops its host.
    /// </summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task AHostedMatchIsPlayed()
    {
        watch.Found.Clear();
        MatchTicket ticket = matchmaker.Host("Ada", backstage.Wardrobe.Starter, 0, 5, out string problem).ShouldNotBeNull(problem);
        ServerRunner runner = ticket.Runner.ShouldNotBeNull();
        GameScreen game = Show(Made.Game(ticket, new BotInput(1)));
        string? closed = null;
        game.Closed += reason => closed = reason;
        (await driver.Until(() => game.Client.Status == ClientStatus.Playing && game.World.Self is not null && Lists(game, "Ada"), 6)).ShouldBeTrue();
        game.World.Match.Phase.ShouldBe(MatchPhase.Lobby);
        game.World.Scores.Select(line => line.Name).ShouldBe(["Ada"]);
        driver.Below(game).OfType<HudPanel>().Count().ShouldBeGreaterThan(6);

        game.Client.Start();
        (await driver.Until(() => game.World.Match.Phase == MatchPhase.Fight && game.World.Targets.Any(target => target.IsFoe), 10)).ShouldBeTrue();
        game.World.Match.Round.ShouldBe(1);

        PauseMenu pause = driver.Below(game).OfType<PauseMenu>().Single();
        pause.Visible.ShouldBeFalse();
        await driver.Tap(Key.Escape);
        pause.Visible.ShouldBeTrue();
        driver.Press(pause, "Settings");
        await driver.Frames(3);
        driver.Press(pause, "Back to the menu");
        driver.Press(pause, "Back to the match");
        pause.Visible.ShouldBeFalse();

        // On a gamepad, B goes back from the settings to the menu and from there to the match, and is not taken for a jump or for the pause menu after that.
        await driver.Tap(Key.Escape);
        driver.Press(pause, "Settings");
        await driver.Frames(3);
        await driver.Tap(JoyButton.B);
        pause.Visible.ShouldBeTrue();
        driver.Below(pause).OfType<SettingsPanel>().Single().IsVisibleInTree().ShouldBeFalse();
        await driver.Tap(JoyButton.B);
        pause.Visible.ShouldBeFalse();
        await driver.Tap(JoyButton.B);
        pause.Visible.ShouldBeFalse();

        int tick = game.Client.Prediction.ShouldNotBeNull().Tick;
        (await driver.Until(() => game.Client.Prediction.Tick > tick + 20)).ShouldBeTrue();
        game.Client.Stats.Ping.ShouldBeLessThan(100);
        closed.ShouldBeNull();
        runner.Failure.ShouldBeNull();

        await Strike(game);
        game.Client.Status.ShouldBe(ClientStatus.Closed);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>
    /// The game opens with the title screen, enters the match the player hosts from it, and comes back to the title screen with the
    /// reason when a match cannot be hosted or joined, is left or is ended by its host.
    /// </summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task TheGameGoesFromTheTitleToAMatchAndBack()
    {
        watch.Found.Clear();
        Settings.Mode = GameMode.Story;
        Screens own = backstage.Screens(matchmaker);
        SceneTree tree = TestScene.GetTree();
        bool accepts = tree.AutoAcceptQuit;
        Main main = Show(new Main { Content = backstage.Content, Kit = backstage.Kit, Wardrobe = backstage.Wardrobe, Views = backstage.Views, Keys = backstage.Keys, Settings = Settings, Matchmaker = matchmaker, Journeys = backstage.Journeys, Screens = own, Graphics = backstage.Graphics });
        tree.AutoAcceptQuit.ShouldBeFalse();
        tree.AutoAcceptQuit = accepts;
        LoadingScreen loading = driver.Below(main).OfType<LoadingScreen>().Single();
        main.Menu.ShouldBeNull();
        MenuScreen title = await Title(main);
        loading.Progress.ShouldBe(1f, 0.001f);
        title.Scene.IsBuilt.ShouldBeTrue("nothing is left to build once the title screen is shown");
        title.Scene.IsSettled.ShouldBeFalse("the camera comes down when the game has just begun");
        main.Game.ShouldBeNull();
        own.Sounds.GetParent().ShouldBe(main);
        own.Titles.GetParent().ShouldBe(main);
        driver.Below(title).OfType<Label>().ShouldNotContain(label => label.Text.Contains("already in use", StringComparison.Ordinal));

        using (UdpTransport free = new())
        {
            Settings.Port = free.Port;
        }

        Settings.Name = "Ada";
        Settings.Look = backstage.Wardrobe.Starter;
        title.Open(MenuTab.Host);
        driver.Press(title, "Start hosting");
        (await driver.Until(() => main.Game is not null)).ShouldBeTrue();
        main.Menu.ShouldBeNull();
        GameScreen hosted = main.Game.ShouldNotBeNull();
        (await driver.Until(() => hosted.Client.Status == ClientStatus.Playing && hosted.World.Self is not null && Lists(hosted, "Ada"), 6)).ShouldBeTrue();
        hosted.World.Scores.Select(line => line.Name).ShouldBe(["Ada"]);
        hosted.Client.Roster.Values.ShouldBe([new RosterName("Ada", backstage.Wardrobe.Starter)]);
        hosted.Controls.IsEnabled.ShouldBeTrue();

        main.Host("Bo", Appearance.Plain, Settings.Port, null, null);
        title = main.Menu.ShouldNotBeNull();
        main.Game.ShouldBeNull();
        driver.Below(title).OfType<Label>().ShouldContain(label => label.Text.Contains("already in use", StringComparison.Ordinal));
        await driver.Frames(3);
        hosted.Client.Status.ShouldBe(ClientStatus.Closed);

        await main.Join("1:2:3", "Bo", Appearance.Plain, null);
        title = main.Menu.ShouldNotBeNull();
        driver.Below(title).OfType<Label>().ShouldContain(label => label.Text == "'1:2:3' is not an address a match can be found at.");

        ServerRunner runner = matchmaker.Serve("Here", 0, 5, out string problem).ShouldNotBeNull(problem);
        await main.Join($"127.0.0.1:{runner.Port}", "Bo", backstage.Wardrobe.Shuffle(new Random(2)), new BotInput(3));
        GameScreen joined = main.Game.ShouldNotBeNull();
        (await driver.Until(() => joined.Client.Status == ClientStatus.Playing && joined.World.Self is not null, 6)).ShouldBeTrue();
        joined.Controls.IsEnabled.ShouldBeFalse();
        await driver.Tap(Key.Escape);
        driver.Press(joined, "Leave the match");
        (await driver.Until(() => main.Menu is not null)).ShouldBeTrue();
        title = main.Menu.ShouldNotBeNull();
        title.Scene.IsSettled.ShouldBeTrue("the camera does not come down a second time");
        driver.Below(title).OfType<Label>().ShouldNotContain(label => label.Text.Contains("match.", StringComparison.Ordinal));

        title.Open(MenuTab.Join);
        LineEdit address = driver.Below(title).OfType<LineEdit>().Single(field => field.PlaceholderText.Contains("192.168", StringComparison.Ordinal));
        address.Text = $"127.0.0.1:{runner.Port}";
        address.EmitSignal(LineEdit.SignalName.TextChanged, address.Text);
        driver.Press(Page(title), "Join");
        (await driver.Until(() => main.Game is not null)).ShouldBeTrue();
        joined = main.Game.ShouldNotBeNull();
        (await driver.Until(() => joined.Client.Status == ClientStatus.Playing && Lists(joined, "Ada"), 6)).ShouldBeTrue();
        joined.World.Scores.Select(line => line.Name).ShouldBe(["Ada"]);
        runner.Dispose();
        (await driver.Until(() => main.Menu is not null)).ShouldBeTrue();
        driver.Below(main.Menu.ShouldNotBeNull()).OfType<Label>().ShouldContain(label => label.Text == "The host ended the match.");

        own.Sounds.Hush();
        await driver.Wait(0.2);
        await Strike(main);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>A journey that is begun from the title screen is told and kept as it goes on, a friend can come along with the hero of a journey of their own, and leaving leads back to the title.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task AJourneyIsToldAndKept()
    {
        watch.Found.Clear();
        FakeJourneys journeys = backstage.Journeys;
        JourneyRecord journey = new Shortcut().To(StoryBeat.Memories, WeaponId.Mallet);
        journeys.Write(0, journey);
        journeys.Write(1, new Shortcut().To(StoryBeat.Tipping, WeaponId.Knife));
        Screens own = backstage.Screens(matchmaker);
        SceneTree tree = TestScene.GetTree();
        bool accepts = tree.AutoAcceptQuit;
        Settings.Port = 0;
        Settings.Look = backstage.Wardrobe.Starter;
        Main main = Show(new Main { Content = backstage.Content, Kit = backstage.Kit, Wardrobe = backstage.Wardrobe, Views = backstage.Views, Keys = backstage.Keys, Settings = Settings, Matchmaker = matchmaker, Journeys = journeys, Screens = own, Graphics = backstage.Graphics });
        tree.AutoAcceptQuit = accepts;
        await Title(main);
        main.Tell(0, "Ada", backstage.Wardrobe.Starter, 0);
        GameScreen told = main.Game.ShouldNotBeNull();
        (await driver.Until(() => told.World is { Story: not null, Self: not null }, 6)).ShouldBeTrue();
        told.World.Story.ShouldNotBeNull().Beat.ShouldBe(StoryBeat.Memories);
        told.World.Self.ShouldNotBeNull().Weapon.ShouldBe(WeaponId.Mallet);
        told.Host.ShouldNotBeNull().Port.ShouldBeGreaterThan(0);
        journeys.Read(0).Hero.Dress.ShouldNotBe(Dress.Oilskin);
        told.Client.Ask(RequestKind.Dress, (int)Dress.Oilskin);
        (await driver.Until(() => told.World.Self?.Dress == Dress.Oilskin)).ShouldBeTrue();
        await driver.Tap(Key.Escape);
        driver.Press(told, "Leave the story");
        (await driver.Until(() => main.Menu is not null)).ShouldBeTrue();
        journeys.Read(0).Beat.ShouldBe(StoryBeat.Memories);
        journeys.Read(0).Hero.Weapon.ShouldBe(WeaponId.Mallet);
        journeys.Read(0).Hero.Dress.ShouldBe(Dress.Oilskin);

        using ServerRunner friend = matchmaker.Serve("Bob's story", 0, 5, out string problem, new Shortcut().To(StoryBeat.Memories, WeaponId.Knife)).ShouldNotBeNull(problem);
        await main.Accompany($"127.0.0.1:{friend.Port}", 1, "Ada", backstage.Wardrobe.Starter);
        GameScreen joined = main.Game.ShouldNotBeNull();
        (await driver.Until(() => joined.World is { Story: not null, Self: not null }, 6)).ShouldBeTrue();
        joined.Host.ShouldBeNull();
        joined.World.Story.ShouldNotBeNull().Beat.ShouldBe(StoryBeat.Memories);
        friend.Dispose();
        (await driver.Until(() => main.Menu is not null)).ShouldBeTrue();
        journeys.Read(1).Beat.ShouldBe(StoryBeat.Tipping, "a friend's story does not carry the own one along");

        // Whoever gives the address of a story on the page for battles plays the story as well, and keeps what they find.
        using ServerRunner another = matchmaker.Serve("Cy's story", 0, 5, out problem, new Shortcut().To(StoryBeat.Memories, WeaponId.Knife)).ShouldNotBeNull(problem);
        journeys.Last = 1;
        journeys.Write(1, journeys.Read(1) with { Hero = new Shortcut().To(StoryBeat.Memories, WeaponId.Knife).Hero });
        journeys.Read(1).Hero.Dress.ShouldNotBe(Dress.Oilskin);
        await main.Join($"127.0.0.1:{another.Port}", "Ada", backstage.Wardrobe.Starter, null, journeys.Read(1).Hero);
        joined = main.Game.ShouldNotBeNull();
        (await driver.Until(() => joined.World is { Story: not null, Self: not null }, 6)).ShouldBeTrue();
        joined.Client.Ask(RequestKind.Dress, (int)Dress.Oilskin);
        (await driver.Until(() => journeys.Read(1).Hero.Dress == Dress.Oilskin)).ShouldBeTrue();
        journeys.Read(1).Beat.ShouldBe(StoryBeat.Tipping);
        another.Dispose();
        (await driver.Until(() => main.Menu is not null)).ShouldBeTrue();
        journeys.Last = 0;

        await main.Accompany("1:2:3", 1, "Ada", backstage.Wardrobe.Starter);
        driver.Below(main.Menu.ShouldNotBeNull()).OfType<Label>().ShouldContain(label => label.Text == "'1:2:3' is not an address a match can be found at.");
        own.Sounds.Hush();
        await driver.Wait(0.2);
        await Strike(main);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>
    /// With dev mode switched on, the menu of a story one hosts skips to the next part or to any other, and the journey stays as it
    /// was. Without it, and for a guest, the menu has nothing of the sort.
    /// </summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task DevModeSkipsThroughTheStory()
    {
        watch.Found.Clear();
        FakeJourneys journeys = backstage.Journeys;
        JourneyRecord journey = new Shortcut().To(StoryBeat.Parcels, WeaponId.Knife);
        journeys.Write(0, journey);
        Screens own = backstage.Screens(matchmaker);
        SceneTree tree = TestScene.GetTree();
        bool accepts = tree.AutoAcceptQuit;
        Settings.Port = 0;
        Settings.IsDevMode = false;
        Main main = Show(new Main { Content = backstage.Content, Kit = backstage.Kit, Wardrobe = backstage.Wardrobe, Views = backstage.Views, Keys = backstage.Keys, Settings = Settings, Matchmaker = matchmaker, Journeys = journeys, Screens = own, Graphics = backstage.Graphics });
        tree.AutoAcceptQuit = accepts;
        (await Title(main)).Open(MenuTab.Settings);
        Named<CheckButton>(main, "IsDevMode").ButtonPressed = true;
        Settings.IsDevMode.ShouldBeTrue();
        Settings.IsDevMode = false;
        main.Tell(0, "Ada", backstage.Wardrobe.Starter, 0);
        GameScreen told = main.Game.ShouldNotBeNull();
        (await driver.Until(() => told.World is { Story: not null, Self: not null }, 6)).ShouldBeTrue();
        Button Skip()
            => driver.Below(told).OfType<Button>().Single(button => button.Text == "Skip to next part");

        await driver.Tap(Key.Escape);
        Skip().IsVisibleInTree().ShouldBeFalse();
        await driver.Tap(Key.Escape);
        Settings.IsDevMode = true;
        await driver.Tap(Key.Escape);
        Skip().IsVisibleInTree().ShouldBeTrue();
        driver.Press(told, "Skip to next part");
        driver.Below(told).OfType<PauseMenu>().Single().Visible.ShouldBeFalse();
        (await driver.Until(() => told.World.Story is { Beat: StoryBeat.Reeds } && told.World.Self is { IsTrial: true }, 10)).ShouldBeTrue();

        await driver.Tap(Key.Escape);
        driver.Below(told).OfType<Label>().ShouldContain(label => label.Text.EndsWith("Nothing is kept since a part was skipped.", StringComparison.Ordinal));
        OptionButton parts = driver.Below(told).OfType<PauseMenu>().Single().FindChildren("*", nameof(OptionButton), true, false).OfType<OptionButton>().Single();
        parts.Selected.ShouldBe((int)StoryBeat.Reeds);
        parts.ItemCount.ShouldBe(Enum.GetValues<StoryBeat>().Length);
        parts.Selected = (int)StoryBeat.Memories;
        driver.Press(told, "Go to that part");
        (await driver.Until(() => told.World.Story is { Beat: StoryBeat.Memories } && told.World.Self is { Scene: SceneId.Train }, 10)).ShouldBeTrue();
        await driver.Tap(Key.Escape);
        driver.Press(told, "Leave the story");
        (await driver.Until(() => main.Menu is not null)).ShouldBeTrue();
        journeys.Read(0).ShouldBe(journey);

        using ServerRunner friend = matchmaker.Serve("Bob's story", 0, 5, out string problem, journey).ShouldNotBeNull(problem);
        await main.Accompany($"127.0.0.1:{friend.Port}", 0, "Ada", backstage.Wardrobe.Starter);
        GameScreen joined = main.Game.ShouldNotBeNull();
        (await driver.Until(() => joined.World is { Story: not null, Self: not null }, 6)).ShouldBeTrue();
        await driver.Tap(Key.Escape);
        driver.Below(joined).OfType<Button>().Single(button => button.Text == "Skip to next part").IsVisibleInTree().ShouldBeFalse();
        Settings.IsDevMode = false;
        own.Sounds.Hush();
        await driver.Wait(0.2);
        await Strike(main);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>
    /// A new journey begins with making its hero, and the title screen has no page for that. A friend who comes meanwhile makes
    /// theirs, both see what the other looks like, and once both have locked in the story begins and the look is kept with the journey.
    /// </summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task ANewJourneyBeginsWithItsHero()
    {
        watch.Found.Clear();
        FakeJourneys journeys = backstage.Journeys;
        journeys.Write(0, new JourneyRecord());
        journeys.Write(1, new JourneyRecord());
        journeys.Last = 1;
        Wardrobe wardrobe = backstage.Wardrobe;
        Screens own = backstage.Screens(matchmaker);
        SceneTree tree = TestScene.GetTree();
        bool accepts = tree.AutoAcceptQuit;
        Settings.Port = 0;
        Settings.Look = wardrobe.Pick(wardrobe.Starter, LookPart.Outfit, 1);
        Main main = Show(new Main { Content = backstage.Content, Kit = backstage.Kit, Wardrobe = wardrobe, Views = backstage.Views, Keys = backstage.Keys, Settings = Settings, Matchmaker = matchmaker, Journeys = journeys, Screens = own, Graphics = backstage.Graphics });
        tree.AutoAcceptQuit = accepts;
        MenuScreen title = await Title(main);
        driver.Below(title).OfType<Button>().ShouldNotContain(button => button.Text == "Hero");
        title.Open(MenuTab.Start);
        driver.Press(title, "2.  Empty");
        (await driver.Until(() => main.Game is not null)).ShouldBeTrue();
        GameScreen game = main.Game.ShouldNotBeNull();
        FittingScreen page = driver.Below(game).OfType<FittingScreen>().Single();
        (await driver.Until(() => page.Visible, 6)).ShouldBeTrue();
        FittingRoom room = driver.Below(game).OfType<FittingRoom>().Single();
        room.Lens.Current.ShouldBeTrue();
        game.Controls.IsEnabled.ShouldBeFalse();
        game.World.IsVisibleInTree().ShouldBeFalse();
        wardrobe.Outfit(page.Look).Name.ShouldBe("Wayfarer", "a new hero begins in one of the basic outfits");
        LookPicker eyes = driver.Below(page).OfType<LookPicker>().First(line => line.Label == "Eyes");
        eyes.GrabFocus();
        eyes.Pick(7);
        float near = room.Lens.Position.Length();
        (await driver.Until(() => room.Lens.Position.Length() < near - 0.5f)).ShouldBeTrue("the head is seen from close by");

        // The player's own hero turns when the mouse is dragged beside the page.
        float yaw = room.Heroes[game.World.SelfId].Rotation.Y;
        Vector2 beside = page.GetViewport().GetFinalTransform() * new Vector2(1200, 500);
        Input.ParseInputEvent(new InputEventMouseMotion { Position = beside, GlobalPosition = beside, ScreenRelative = new Vector2(200, 0), ButtonMask = MouseButtonMask.Left });
        await driver.Frames(3);
        MathF.Abs(Mathf.AngleDifference(yaw, room.Heroes[game.World.SelfId].Rotation.Y)).ShouldBeGreaterThan(0.8f);

        // The menu lies over the page and gives the line back that had the focus.
        await driver.Tap(Key.Escape);
        driver.Below(game).OfType<PauseMenu>().Single().Visible.ShouldBeTrue();
        await driver.Tap(Key.Escape);
        eyes.HasFocus().ShouldBeTrue();
        game.Controls.IsEnabled.ShouldBeFalse();

        Appearance other = wardrobe.Shuffle(new Random(12));
        int port = game.Host.ShouldNotBeNull().Port;
        using GameClient friend = matchmaker.Connect(matchmaker.Join(new IPEndPoint(IPAddress.Loopback, port), "Bob", wardrobe.Starter, null, true, true), new BotInput(1));
        Stopwatch time = Stopwatch.StartNew();
        double last = 0;
        driver.EachFrame = () =>
        {
            friend.Update(time.Elapsed.TotalSeconds - last);
            last = time.Elapsed.TotalSeconds;
        };
        (await driver.Until(() => friend.Status == ClientStatus.Playing && room.Heroes.Count == 2)).ShouldBeTrue();
        friend.Dress(other);
        friend.Ask(RequestKind.See, 1);
        (await driver.Until(() => game.Client.Roster[friend.PlayerId].Look == other)).ShouldBeTrue();
        driver.Press(page, "Lock in");
        (await driver.Until(() => game.World.Story is { } story && !story.IsDesigning(game.World.SelfId))).ShouldBeTrue();
        await driver.Wait(0.3);
        page.Visible.ShouldBeTrue("Bob is not ready");
        journeys.Read(1).IsBegun.ShouldBeFalse();
        Appearance made = page.Look;
        friend.Roster[game.World.SelfId].Look.ShouldBe(made);
        friend.Ask(RequestKind.Ready, 1);
        (await driver.Until(() => !page.Visible, 8)).ShouldBeTrue();
        driver.Below(game).OfType<FittingRoom>().Count(old => !old.IsQueuedForDeletion()).ShouldBe(0);
        game.Camera.Lens.Current.ShouldBeTrue();
        game.World.IsVisibleInTree().ShouldBeTrue();
        game.Controls.IsEnabled.ShouldBeTrue();
        journeys.Read(1).Look.ShouldBe(made);
        journeys.Read(1).IsBegun.ShouldBeTrue();
        journeys.Read(0).IsBegun.ShouldBeFalse();
        made[LookPart.Eyes].ShouldBe(7);
        (await driver.Until(() => game.World.Story?.Scene == SceneId.Town, 8)).ShouldBeTrue();
        await driver.Tap(Key.Escape);
        driver.Press(game, "Leave the story");
        (await driver.Until(() => main.Menu is not null)).ShouldBeTrue();

        // Nobody stands behind the title, whoever was played.
        driver.Below(main.Menu.ShouldNotBeNull()).ShouldNotContain(node => node is PlayerView);
        driver.EachFrame = null;
        own.Sounds.Hush();
        await driver.Wait(0.2);
        await Strike(main);
        watch.Found.ShouldBeEmpty();
    }

    // The scoreboard is only filled by the first picture of the match, and the names come with the roster, either of which may arrive a moment after the connection stands.
    private bool Lists(GameScreen screen, string name)
        => screen.World.Scores.Any(line => line.Name == name);

    // The title screen comes once the game has loaded.
    private async Task<MenuScreen> Title(Main main)
    {
        (await driver.Until(() => main.Menu is not null, 90)).ShouldBeTrue();
        return main.Menu.ShouldNotBeNull();
    }

    private T Named<T>(Node screen, string name)
        where T : Control
        => driver.Below(screen).OfType<T>().Single(control => control.Name == name);

    private T Show<T>(T screen)
        where T : Node
    {
        shown.Add(screen);
        TestScene.AddChild(screen);
        return screen;
    }

    private async Task Strike(Node screen)
    {
        await driver.LetGo();
        shown.Remove(screen);
        TestScene.RemoveChild(screen);
        screen.QueueFree();
        await driver.Frames(2);
    }

    // The column of what one can do, without the row above it and the page beside it.
    private VBoxContainer Column(MenuScreen menu)
        => driver.Below(menu).OfType<VBoxContainer>().First();

    private PanelContainer Page(MenuScreen menu)
        => driver.Below(menu).OfType<PanelContainer>().Single();

    private Button[] Choices(MenuScreen menu)
        => [.. Column(menu).GetChildren().OfType<Button>()];

    // The places for journeys on the page that is open, which are numbered.
    private Button[] Rows(MenuScreen menu)
        => [.. driver.Below(menu).OfType<Button>().Where(button => button.Text.Length > 2 && button.Text[1] == '.')];

    private float Pitch(Camera3D lens)
        => MathF.Asin(-lens.GlobalBasis.Z.Y);
}
