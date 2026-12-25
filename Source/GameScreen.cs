namespace Markwardt.ActionSim;

/// <summary>A match as one player sees and plays it: the connection to the host, the world, the camera, the controls and the display.</summary>
internal sealed partial class GameScreen : Node
{
    /// <summary>Enters a match.</summary>
    /// <param name="ticket">Where the match is and who enters.</param>
    /// <param name="pilot">What plays instead of the player's hands, or null.</param>
    /// <param name="content">The game content.</param>
    /// <param name="kit">The shapes and materials.</param>
    /// <param name="views">Makes the bodies.</param>
    /// <param name="keys">The input actions.</param>
    /// <param name="settings">What the player has set.</param>
    /// <param name="ui">The fonts and colors.</param>
    /// <param name="wardrobe">What players pick their looks from.</param>
    /// <param name="sounds">Plays the sounds.</param>
    /// <param name="matchmaker">Connects to the host.</param>
    public GameScreen(MatchTicket ticket, IInputSource? pilot, IGameContent content, IModelKit kit, IWorldViews views, IInputBindings keys, ISettingsStore settings, IUiKit ui, IWardrobe wardrobe, SoundStage sounds, IMatchmaker matchmaker)
    {
        this.ticket = ticket;
        this.pilot = pilot;
        this.keys = keys;
        this.sounds = sounds;
        Node3D stage = new();
        AddChild(stage);
        stage.AddChild(new Atmosphere(kit));
        stage.AddChild(new ArenaView(kit));
        EffectLayer effects = new(kit);
        stage.AddChild(effects);
        World = new WorldView(views, content, effects);
        stage.AddChild(World);
        Camera = new CameraRig(keys, settings);
        stage.AddChild(Camera);
        CommandMenu menu = new(content);
        Controls = new PlayerControls(keys, menu, World, Camera) { IsEnabled = pilot is null };
        AddChild(Controls);
        Controls.Moved += () => sounds.Play(SoundKind.MenuMove, -8);
        Controls.Confirmed += () => sounds.Play(SoundKind.MenuConfirm, -8);
        Controls.Denied += () => sounds.Play(SoundKind.MenuDeny, -6);

        if (pilot is BotInput bot)
        {
            bot.World = World;
        }

        Client = matchmaker.Connect(ticket, pilot ?? Controls);
        CanvasLayer layer = new();
        AddChild(layer);
        hud = new Hud(new HudContext(ui, content, wardrobe, keys, menu, World, Camera, Controls, Client)) { Theme = ui.Theme };
        layer.AddChild(hud);
        pause = new PauseMenu(ui, keys);
        layer.AddChild(pause);
        pause.Resumed += () => Pause(false);
        pause.Left += () => Leave("");
        director = new EventDirector(content, World, effects, sounds, Camera, hud.Feed, Client);
    }

    private readonly MatchTicket ticket;
    private readonly IInputSource? pilot;
    private readonly IInputBindings keys;
    private readonly SoundStage sounds;
    private readonly FrameClock clock = new();
    private readonly Hud hud;
    private readonly PauseMenu pause;
    private readonly EventDirector director;
    private bool isOver;

    /// <summary>The match is over for this player. The text says why, or nothing when the player chose to leave.</summary>
    public event Action<string>? Closed;

    /// <summary>The connection to the host.</summary>
    public GameClient Client { get; }

    /// <summary>The world as it is shown.</summary>
    public WorldView World { get; }

    /// <summary>The camera.</summary>
    public CameraRig Camera { get; }

    /// <summary>The player's controls.</summary>
    public PlayerControls Controls { get; }

    /// <inheritdoc />
    public override void _Ready()
        => Look(pilot is null);

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        if (isOver)
        {
            return;
        }

        double lap = clock.Lap();

        if (ticket.Runner?.Failure is { } failure)
        {
            Leave($"The host stopped: {failure.Message}");
            return;
        }

        Client.Update(lap);

        if (Client.Status == ClientStatus.Closed)
        {
            Leave(Client.CloseReason);
            return;
        }

        float step = (float)lap;
        World.Update(Client, step);

        foreach (GameEvent happening in Client.TakeEvents())
        {
            director.Handle(happening);
        }

        director.Watch();

        if (World.Self is { } self)
        {
            int aimed = pilot is null ? Controls.Target : self.Target;
            Camera.Follow(World.SelfPosition, self.Yaw, aimed != 0 ? World.CenterOf(aimed) : null, step);
        }

        sounds.Music(World.Match.Phase is MatchPhase.Lobby or MatchPhase.Results ? MusicTrack.Calm : MusicTrack.Battle);
    }

    /// <inheritdoc />
    public override void _UnhandledInput(InputEvent @event)
    {
        if (@event.IsActionPressed(keys.Pause))
        {
            Pause(!pause.Visible);
        }
        else if (@event.IsActionPressed(keys.Start) && !pause.Visible)
        {
            Client.Start();
        }
        else if (@event.IsActionPressed(keys.Stats))
        {
            hud.Stats.IsShown = !hud.Stats.IsShown;
        }
    }

    /// <inheritdoc />
    public override void _ExitTree()
    {
        Input.MouseMode = Input.MouseModeEnum.Visible;
        Client.Dispose();
        ticket.Runner?.Dispose();
    }

    private void Pause(bool isPaused)
    {
        if (isPaused)
        {
            pause.Open();
        }
        else
        {
            pause.Visible = false;
        }

        Controls.IsEnabled = !isPaused && pilot is null;
        Look(!isPaused && pilot is null);
    }

    private void Look(bool isLooking)
    {
        Camera.IsLooking = isLooking;
        Input.MouseMode = isLooking ? Input.MouseModeEnum.Captured : Input.MouseModeEnum.Visible;
    }

    private void Leave(string reason)
    {
        if (!isOver)
        {
            isOver = true;
            Closed?.Invoke(reason);
        }
    }
}
