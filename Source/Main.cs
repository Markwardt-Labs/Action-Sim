namespace Markwardt.LingeringSky;

/// <summary>The root of the game: moves between the title screen and a match, and owns the host when the game only hosts.</summary>
internal sealed partial class Main : Node
{
    private readonly double hushSeconds = 0.2;
    private readonly PictureBook pictures = new();
    private readonly List<PosixSignalRegistration> signals = [];
    private Node? screen;
    private bool isLoaded;
    private bool isArriving = true;
    private string awaited = "";
    private ServerRunner? server;
    private double? leaveIn;

    /// <summary>The game content.</summary>
    [Inject]
    public required IGameContent Content { get; init; }

    /// <summary>The shapes and materials.</summary>
    [Inject]
    public required IModelKit Kit { get; init; }

    /// <summary>What players pick their looks from.</summary>
    [Inject]
    public required IWardrobe Wardrobe { get; init; }

    /// <summary>Makes the bodies of everything a match shows.</summary>
    [Inject]
    public required IWorldViews Views { get; init; }

    /// <summary>The input actions.</summary>
    [Inject]
    public required IInputBindings Keys { get; init; }

    /// <summary>What the player has set.</summary>
    [Inject]
    public required ISettingsStore Settings { get; init; }

    /// <summary>Draws the picture as fine as the player wants it.</summary>
    [Inject]
    public required IGraphics Graphics { get; init; }

    /// <summary>Starts hosts and finds those of others.</summary>
    [Inject]
    public required IMatchmaker Matchmaker { get; init; }

    /// <summary>The player's journeys through the story.</summary>
    [Inject]
    public required IJourneyStore Journeys { get; init; }

    /// <summary>Makes the screens.</summary>
    [Inject]
    public required IScreens Screens { get; init; }

    /// <summary>The match being played, or null while the title screen is shown.</summary>
    public GameScreen? Game => screen as GameScreen;

    /// <summary>The title screen, or null while a match is played.</summary>
    public MenuScreen? Menu => screen as MenuScreen;

    // The hero of the journey that was played or picked last fights the player's battles.
    private HeroRecord Own => Journeys.Read(Journeys.Last).Hero;

    /// <summary>Shows the title screen. The first time, the loading screen comes before it.</summary>
    /// <param name="notice">Something to tell the player, or nothing.</param>
    public void ShowMenu(string notice)
    {
        if (!isLoaded)
        {
            Load(notice);
            return;
        }

        MenuScreen menu = Screens.Menu(notice, isArriving);
        isArriving = false;
        menu.Begun += slot => Callable.From(() => Tell(slot, Settings.Name, LookOf(slot), Settings.Port)).CallDeferred();
        menu.Accompanied += (address, slot) => Callable.From(() => { _ = Accompany(address, slot, Settings.Name, LookOf(slot)); }).CallDeferred();
        menu.Hosted += (port, battle) => Callable.From(() => Host(Settings.Name, LookOf(Journeys.Last), port, null, null, Own, battle)).CallDeferred();
        menu.Joined += address => Callable.From(() => { _ = Join(address, Settings.Name, LookOf(Journeys.Last), null, Own); }).CallDeferred();
        menu.Quit += Leave;
        Show(menu);
    }

    /// <summary>Goes on with one of the player's journeys, which friends can join. A new one begins with everybody who has come making a hero.</summary>
    /// <param name="slot">Which journey.</param>
    /// <param name="name">The player's name.</param>
    /// <param name="look">What the player's hero looks like.</param>
    /// <param name="port">The port to listen on, if it is free.</param>
    public void Tell(int slot, string name, Appearance look, int port)
    {
        JourneyRecord journey = Journeys.Read(slot);
        Tell(journey, new JourneyKeeper(Journeys, slot, true), name, look, port, null, !journey.IsBegun);
    }

    /// <summary>Tells the story from where a journey stands.</summary>
    /// <param name="journey">The journey.</param>
    /// <param name="keeper">What writes down how far it comes, or null for nothing.</param>
    /// <param name="name">The player's name.</param>
    /// <param name="look">What the player's hero looks like.</param>
    /// <param name="port">The port to listen on, if it is free.</param>
    /// <param name="pilot">What plays instead of the player's hands, or null.</param>
    /// <param name="gathers">Whether the story waits until everyone who has come has made a hero.</param>
    public void Tell(JourneyRecord journey, JourneyKeeper? keeper, string name, Appearance look, int port, IInputSource? pilot, bool gathers = false)
    {
        string problem = "";

        // Whoever plays alone does not care about the port, so a story is told on another when that one is taken: one that friends are looking at as well, if possible.
        foreach (int free in (int[])[port, .. NetConfig.SparePorts, 0])
        {
            if (Matchmaker.Host(name, look, free, null, out problem, journey, gathers: gathers) is { } ticket)
            {
                Play(ticket, pilot, keeper);
                return;
            }
        }

        ShowMenu(problem);
    }

    /// <summary>Joins the story of a friend.</summary>
    /// <param name="address">Where its host is.</param>
    /// <param name="slot">Which of the player's journeys the hero comes from.</param>
    /// <param name="name">The player's name.</param>
    /// <param name="look">What the player's hero looks like.</param>
    /// <returns>A task that ends once the story is entered or nothing was found.</returns>
    public async Task Accompany(string address, int slot, string name, Appearance look)
    {
        if (await Seek(address) is { } host)
        {
            JourneyRecord journey = Journeys.Read(slot);
            Play(Matchmaker.Join(host, name, look, journey.Hero, true, !journey.IsBegun), null, new JourneyKeeper(Journeys, slot, false));
        }
    }

    /// <summary>Hosts a match and enters it.</summary>
    /// <param name="name">The player's name.</param>
    /// <param name="look">What the player's hero looks like.</param>
    /// <param name="port">The port to listen on.</param>
    /// <param name="seed">The seed of the match, or null for a random one.</param>
    /// <param name="pilot">What plays instead of the player's hands, or null.</param>
    /// <param name="hero">What the player's hero brings, or null for a new one.</param>
    /// <param name="battle">The kind of battle the match is set up for at first.</param>
    public void Host(string name, Appearance look, int port, uint? seed, IInputSource? pilot, HeroRecord? hero = null, BattleKind battle = BattleKind.Rounds)
    {
        if (Matchmaker.Host(name, look, port, seed, out string problem, null, hero, battle) is { } ticket)
        {
            Play(ticket, pilot);
        }
        else
        {
            ShowMenu(problem);
        }
    }

    /// <summary>Enters someone else's match.</summary>
    /// <param name="address">Where its host is.</param>
    /// <param name="name">The player's name.</param>
    /// <param name="look">What the player's hero looks like.</param>
    /// <param name="pilot">What plays instead of the player's hands, or null.</param>
    /// <param name="hero">What the player's hero brings from the journey played last, or null for a new one.</param>
    /// <returns>A task that ends once the match is entered or nothing was found.</returns>
    public async Task Join(string address, string name, Appearance look, IInputSource? pilot, HeroRecord? hero = null)
    {
        if (await Seek(address) is { } host)
        {
            // It may be a story that is told there, and what the hero finds in it is kept as if it had been joined as one.
            Play(Matchmaker.Join(host, name, look, hero), pilot, hero is null ? null : new JourneyKeeper(Journeys, Journeys.Last, false));
        }
    }

    /// <summary>Ends the game, a moment after its sounds have stopped.</summary>
    public void Leave()
    {
        if (leaveIn is null)
        {
            Screens.Sounds.Hush();
            leaveIn = hushSeconds;
        }
    }

    /// <inheritdoc />
    public override void _Notification(int what)
    {
        if (what == NotificationWMCloseRequest && !GetTree().AutoAcceptQuit)
        {
            Leave();
        }
    }

    /// <inheritdoc />
    public override void _Ready()
    {
        // A test launch starts the main scene as well, but without the services it needs.
        if (Content is null)
        {
            return;
        }

        LaunchOptions options = new(OS.GetCmdlineUserArgs());
        Keys.Install();

        if (options.IsServer)
        {
            server = Matchmaker.Serve(options.Name ?? "Lingering Sky", options.Port ?? NetConfig.DefaultPort, (uint?)options.Seed, out string problem, null, options.Battle ?? BattleKind.Rounds);
            GD.Print(server is null ? problem : $"Hosting on UDP port {server.Port}. Close the window or press Ctrl+C to stop.");

            if (server is null)
            {
                GetTree().Quit(1);
                return;
            }

            // Whoever plays here is told that the host ends, which takes an orderly end.
            foreach (PosixSignal signal in (PosixSignal[])[PosixSignal.SIGINT, PosixSignal.SIGTERM])
            {
                signals.Add(PosixSignalRegistration.Create(signal, context =>
                {
                    context.Cancel = true;
                    Callable.From(() => GetTree().Quit()).CallDeferred();
                }));
            }

            return;
        }

        // Closing the window goes through Leave as well, so that the sounds are let go of before the engine shuts down.
        GetTree().AutoAcceptQuit = false;
        AddChild(Screens.Sounds);
        AddChild(Screens.Titles);

        // Scripted pictures are taken to be compared, so they are drawn the same whatever the player of this machine has set.
        Graphics.Hold(options.Quality is { } quality ? pictures.All[quality] : options.Auto is not null ? pictures.All[Detail.High] : null);
        Graphics.Apply(GetViewport());
        Keys.Overrides = Settings.Bindings;
        Keys.DeadZone = Settings.DeadZone;

        if (options.Auto is not null)
        {
            Views.Prepare();
            AddChild(new AutoPilot(this, options));
            return;
        }

        Graphics.ApplyWindow();

        // The loading screen has everything made that a match needs as well.
        if (options is { Story: null, IsHost: false, Join: null or "" })
        {
            ShowMenu("");
            return;
        }

        Views.Prepare();

        if (options.Story is { } slot)
        {
            int chosen = Math.Clamp(slot - 1, 0, Journeys.Count - 1);
            Tell(chosen, options.Name ?? Settings.Name, options.Look ?? LookOf(chosen), options.Port ?? Settings.Port);
        }
        else if (options.IsHost)
        {
            Host(options.Name ?? Settings.Name, options.Look ?? LookOf(Journeys.Last), options.Port ?? Settings.Port, (uint?)options.Seed, null, Own, options.Battle ?? BattleKind.Rounds);
        }
        else if (options.Join is { Length: > 0 } address)
        {
            _ = Join(address, options.Name ?? Settings.Name, options.Look ?? LookOf(Journeys.Last), null, Own);
        }
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        if (leaveIn is { } left)
        {
            leaveIn = left - delta;

            if (left <= 0)
            {
                GetTree().Quit();
            }
        }

        if (server?.Failure is { } failure)
        {
            GD.PrintErr($"The host stopped: {failure}");
            server = null;
            GetTree().Quit(1);
        }
    }

    /// <inheritdoc />
    public override void _ExitTree()
    {
        signals.ForEach(signal => signal.Dispose());
        server?.Dispose();
    }

    // What the hero of a journey looks like. One that nobody has designed yet begins with the look in the settings, and so does one from before heroes were designed on their journeys.
    private Appearance LookOf(int slot)
        => Journeys.Read(slot).Look ?? Settings.Look;

    // Finds out where a host is. Whoever has gone on to something else before a name was looked up is left alone.
    private async Task<IPEndPoint?> Seek(string address)
    {
        Node? asked = screen;
        Menu?.Tell($"Looking for {address.Trim()}...");
        (IPEndPoint? host, string problem) = await Matchmaker.Resolve(address);

        if (screen != asked)
        {
            return null;
        }

        if (host is null)
        {
            ShowMenu(problem);
        }

        return host;
    }

    private void Load(string notice)
    {
        awaited = notice;

        if (screen is LoadingScreen)
        {
            return;
        }

        LoadingScreen loading = Screens.Loading();
        loading.Loaded += () => Callable.From(() =>
        {
            isLoaded = true;

            // A match may have been entered in the meantime, which the title screen must not take the place of.
            if (screen == loading)
            {
                ShowMenu(awaited);
            }
        }).CallDeferred();
        Show(loading);
    }

    private void Play(MatchTicket ticket, IInputSource? pilot, JourneyKeeper? keeper = null)
    {
        isArriving = false;
        GameScreen game = Screens.Game(ticket, pilot, keeper);
        game.Closed += reason => Callable.From(() => ShowMenu(reason)).CallDeferred();
        Show(game);
    }

    private void Show(Node next)
    {
        if (screen is not null)
        {
            RemoveChild(screen);
            screen.QueueFree();
        }

        screen = next;
        AddChild(next);
    }
}
