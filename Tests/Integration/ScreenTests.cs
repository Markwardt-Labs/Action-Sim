namespace Markwardt.ActionSim;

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
        Settings.Port = 27999;
        MenuScreen menu = Show(Made.Menu("The host stopped."));
        int hosted = 0;
        string joined = "";
        bool quit = false;
        menu.Hosted += port => hosted = port;
        menu.Joined += address => joined = address;
        menu.Quit += () => quit = true;
        await driver.Frames(3);
        driver.Below(menu).OfType<Label>().ShouldContain(label => label.Text == "The host stopped.");
        Button[] choices = [.. driver.Below(menu).OfType<Button>()];
        choices.Select(button => button.Text).ShouldBe(["Host Match", "Join Match", "Controls", "Settings", "Quit"]);
        driver.Below(menu).OfType<PlayerView>().Count().ShouldBe(1);
        choices[0].HasFocus().ShouldBeTrue();
        choices[2].GrabFocus();
        choices[2].HasFocus().ShouldBeTrue();

        foreach (MenuTab tab in Enum.GetValues<MenuTab>())
        {
            menu.Open(tab);
            await driver.Frames(3);
        }

        HSlider[] sliders = [.. driver.Below(menu).OfType<HSlider>()];
        sliders.Length.ShouldBe(4);
        sliders[0].Value = 0.25;
        Settings.Master.ShouldBe(0.25f, 0.001f);
        AudioServer.GetBusVolumeDb(0).ShouldBe(Mathf.LinearToDb(0.25f), 0.01f);
        sliders[3].Value = 2;
        Settings.Sensitivity.ShouldBe(2f, 0.001f);
        int saves = Settings.Saves;
        sliders[0].EmitSignal(Slider.SignalName.DragEnded, true);
        Settings.Saves.ShouldBe(saves + 1);
        CheckButton invert = driver.Below(menu).OfType<CheckButton>().First();
        invert.ButtonPressed = true;
        Settings.InvertsLook.ShouldBeTrue();
        Settings.Saves.ShouldBe(saves + 2);
        invert.ButtonPressed = false;
        Settings.Sensitivity = 1;

        driver.Press(menu, "Host Match");
        await driver.Frames(2);
        LineEdit name = driver.Below(menu).OfType<LineEdit>().First();
        name.Text = "Ada";
        name.EmitSignal(LineEdit.SignalName.TextChanged, name.Text);
        Settings.Name.ShouldBe("Ada");
        OptionButton colors = driver.Below(menu).OfType<OptionButton>().Single();
        colors.ItemCount.ShouldBe(backstage.Styles.All.Count);
        colors.Select(2);
        colors.EmitSignal(OptionButton.SignalName.ItemSelected, 2);
        Settings.Style.ShouldBe(2);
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
        driver.Press(menu, "Start hosting");
        hosted.ShouldBe(28123);

        driver.Press(menu, "Join Match");
        LineEdit address = driver.Below(menu).OfType<LineEdit>().Single(field => field.PlaceholderText.Contains("192.168", StringComparison.Ordinal));
        address.Text = "10.1.2.3:4567";
        address.EmitSignal(LineEdit.SignalName.TextChanged, address.Text);
        driver.Press(menu, "Join");
        joined.ShouldBe("10.1.2.3:4567");
        Settings.Address.ShouldBe("10.1.2.3:4567");
        joined = "";
        address.EmitSignal(LineEdit.SignalName.TextSubmitted, address.Text);
        joined.ShouldBe("10.1.2.3:4567");
        driver.Press(menu, "Controls");
        driver.Below(menu).OfType<ControlsList>().Count().ShouldBe(1);
        quit.ShouldBeFalse();
        driver.Press(menu, "Quit");
        quit.ShouldBeTrue();

        saves = Settings.Saves;
        await Strike(menu);
        Settings.Saves.ShouldBe(saves + 1);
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
        list.GetItemText(0).ShouldContain($"0/{Tuning.MaxPlayers} players, in the lobby");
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
        MatchTicket ticket = matchmaker.Host("Ada", 1, 0, 5, out string problem).ShouldNotBeNull(problem);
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
        driver.Press(pause, "Controls");
        await driver.Frames(3);
        driver.Press(pause, "Back to the match");
        pause.Visible.ShouldBeFalse();

        int tick = game.Client.Prediction.ShouldNotBeNull().Tick;
        (await driver.Until(() => game.Client.Prediction.Tick > tick + 60)).ShouldBeTrue();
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
        Screens own = backstage.Screens(matchmaker);
        SceneTree tree = TestScene.GetTree();
        bool accepts = tree.AutoAcceptQuit;
        Main main = Show(new Main { Content = backstage.Content, Kit = backstage.Kit, Styles = backstage.Styles, Views = backstage.Views, Keys = backstage.Keys, Settings = Settings, Matchmaker = matchmaker, Screens = own });
        tree.AutoAcceptQuit.ShouldBeFalse();
        tree.AutoAcceptQuit = accepts;
        await driver.Frames(3);
        MenuScreen title = main.Menu.ShouldNotBeNull();
        main.Game.ShouldBeNull();
        own.Sounds.GetParent().ShouldBe(main);
        driver.Below(title).OfType<Label>().ShouldNotContain(label => label.Text.Contains("already in use", StringComparison.Ordinal));

        using (UdpTransport free = new())
        {
            Settings.Port = free.Port;
        }

        Settings.Name = "Ada";
        Settings.Style = 1;
        title.Open(MenuTab.Host);
        driver.Press(title, "Start hosting");
        (await driver.Until(() => main.Game is not null)).ShouldBeTrue();
        main.Menu.ShouldBeNull();
        GameScreen hosted = main.Game.ShouldNotBeNull();
        (await driver.Until(() => hosted.Client.Status == ClientStatus.Playing && hosted.World.Self is not null && Lists(hosted, "Ada"), 6)).ShouldBeTrue();
        hosted.World.Scores.Select(line => line.Name).ShouldBe(["Ada"]);
        hosted.Controls.IsEnabled.ShouldBeTrue();

        main.Host("Bo", 0, Settings.Port, null, null);
        title = main.Menu.ShouldNotBeNull();
        main.Game.ShouldBeNull();
        driver.Below(title).OfType<Label>().ShouldContain(label => label.Text.Contains("already in use", StringComparison.Ordinal));
        await driver.Frames(3);
        hosted.Client.Status.ShouldBe(ClientStatus.Closed);

        main.Join("1:2:3", "Bo", 0, null);
        title = main.Menu.ShouldNotBeNull();
        driver.Below(title).OfType<Label>().ShouldContain(label => label.Text == "'1:2:3' is not an address a match can be found at.");

        ServerRunner runner = matchmaker.Serve("Here", 0, 5, out string problem).ShouldNotBeNull(problem);
        main.Join($"127.0.0.1:{runner.Port}", "Bo", 2, new BotInput(3));
        GameScreen joined = main.Game.ShouldNotBeNull();
        (await driver.Until(() => joined.Client.Status == ClientStatus.Playing && joined.World.Self is not null, 6)).ShouldBeTrue();
        joined.Controls.IsEnabled.ShouldBeFalse();
        await driver.Tap(Key.Escape);
        driver.Press(joined, "Leave the match");
        (await driver.Until(() => main.Menu is not null)).ShouldBeTrue();
        title = main.Menu.ShouldNotBeNull();
        driver.Below(title).OfType<Label>().ShouldNotContain(label => label.Text.Contains("match.", StringComparison.Ordinal));

        title.Open(MenuTab.Join);
        LineEdit address = driver.Below(title).OfType<LineEdit>().Single(field => field.PlaceholderText.Contains("192.168", StringComparison.Ordinal));
        address.Text = $"127.0.0.1:{runner.Port}";
        address.EmitSignal(LineEdit.SignalName.TextChanged, address.Text);
        driver.Press(title, "Join");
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

    // The scoreboard is only filled by the first picture of the match, and the names come with the roster, either of which may arrive a moment after the connection stands.
    private bool Lists(GameScreen screen, string name)
        => screen.World.Scores.Any(line => line.Name == name);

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
}
