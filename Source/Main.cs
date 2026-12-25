namespace Markwardt.ActionSim;

/// <summary>The root of the game: moves between the title screen and a match, and owns the host when the game only hosts.</summary>
internal sealed partial class Main : Node
{
    private readonly double hushSeconds = 0.2;
    private Node? screen;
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

    /// <summary>Starts hosts and finds those of others.</summary>
    [Inject]
    public required IMatchmaker Matchmaker { get; init; }

    /// <summary>Makes the screens.</summary>
    [Inject]
    public required IScreens Screens { get; init; }

    /// <summary>The match being played, or null while the title screen is shown.</summary>
    public GameScreen? Game => screen as GameScreen;

    /// <summary>The title screen, or null while a match is played.</summary>
    public MenuScreen? Menu => screen as MenuScreen;

    /// <summary>Shows the title screen.</summary>
    /// <param name="notice">Something to tell the player, or nothing.</param>
    public void ShowMenu(string notice)
    {
        MenuScreen menu = Screens.Menu(notice);
        menu.Hosted += port => Callable.From(() => Host(Settings.Name, Settings.Look, port, null, null)).CallDeferred();
        menu.Joined += address => Callable.From(() => Join(address, Settings.Name, Settings.Look, null)).CallDeferred();
        menu.Quit += Leave;
        Show(menu);
    }

    /// <summary>Hosts a match and enters it.</summary>
    /// <param name="name">The player's name.</param>
    /// <param name="look">What the player's hero looks like.</param>
    /// <param name="port">The port to listen on.</param>
    /// <param name="seed">The seed of the match, or null for a random one.</param>
    /// <param name="pilot">What plays instead of the player's hands, or null.</param>
    public void Host(string name, Appearance look, int port, uint? seed, IInputSource? pilot)
    {
        if (Matchmaker.Host(name, look, port, seed, out string problem) is { } ticket)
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
    public void Join(string address, string name, Appearance look, IInputSource? pilot)
    {
        if (Matchmaker.Join(address, name, look, out string problem) is { } ticket)
        {
            Play(ticket, pilot);
        }
        else
        {
            ShowMenu(problem);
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
            server = Matchmaker.Serve(options.Name ?? "Action Sim", options.Port ?? NetConfig.DefaultPort, (uint?)options.Seed, out string problem);
            GD.Print(server is null ? problem : $"Hosting on UDP port {server.Port}. Close the window or press Ctrl+C to stop.");

            if (server is null)
            {
                GetTree().Quit(1);
            }

            return;
        }

        // Closing the window goes through Leave as well, so that the sounds are let go of before the engine shuts down.
        GetTree().AutoAcceptQuit = false;
        AddChild(Screens.Sounds);
        Views.Prepare();

        if (options.Auto is not null)
        {
            AddChild(new AutoPilot(this, options));
            return;
        }

        if (Settings.IsFullscreen)
        {
            DisplayServer.WindowSetMode(DisplayServer.WindowMode.Fullscreen);
        }

        if (options.IsHost)
        {
            Host(options.Name ?? Settings.Name, options.Look ?? Settings.Look, options.Port ?? Settings.Port, (uint?)options.Seed, null);
        }
        else if (options.Join is { Length: > 0 } address)
        {
            Join(address, options.Name ?? Settings.Name, options.Look ?? Settings.Look, null);
        }
        else
        {
            ShowMenu("");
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
        => server?.Dispose();

    private void Play(MatchTicket ticket, IInputSource? pilot)
    {
        GameScreen game = Screens.Game(ticket, pilot);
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
