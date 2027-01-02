namespace Markwardt.LingeringSky;

/// <summary>A match or the story as one player sees and plays it: the connection to the host, the world, the camera, the controls and the display.</summary>
internal sealed partial class GameScreen : Node
{
    /// <summary>Enters a match.</summary>
    /// <param name="ticket">Where the match is and who enters.</param>
    /// <param name="pilot">What plays instead of the player's hands, or null.</param>
    /// <param name="keeper">What writes down how far a story comes, or null for a match.</param>
    /// <param name="content">The game content.</param>
    /// <param name="kit">The shapes and materials.</param>
    /// <param name="views">Makes the bodies.</param>
    /// <param name="keys">The input actions.</param>
    /// <param name="settings">What the player has set.</param>
    /// <param name="ui">The fonts and colors.</param>
    /// <param name="wardrobe">What players pick their looks from.</param>
    /// <param name="folk">The people of the story.</param>
    /// <param name="sounds">Plays the sounds.</param>
    /// <param name="matchmaker">Connects to the host.</param>
    /// <param name="graphics">Draws the picture.</param>
    public GameScreen(MatchTicket ticket, IInputSource? pilot, JourneyKeeper? keeper, IGameContent content, IModelKit kit, IWorldViews views, IInputBindings keys, ISettingsStore settings, IUiKit ui, IWardrobe wardrobe, IFolkBook folk, SoundStage sounds, IMatchmaker matchmaker, IGraphics graphics)
    {
        this.ticket = ticket;
        this.pilot = pilot;
        this.keeper = keeper;
        this.ui = ui;
        this.content = content;
        this.keys = keys;
        this.settings = settings;
        this.sounds = sounds;
        this.kit = kit;
        this.views = views;
        stage = new Node3D();
        AddChild(stage);
        backdrop = new Backdrop(kit, views, content.Places);
        stage.AddChild(backdrop);
        EffectLayer effects = new(kit);
        stage.AddChild(effects);
        World = new WorldView(views, content, wardrobe, effects);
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

        if (pilot is StoryInput reader)
        {
            reader.Client = Client;
        }

        CanvasLayer layer = new();
        AddChild(layer);
        hud = new Hud(new HudContext(ui, content, wardrobe, folk, keys, settings, menu, World, Camera, Controls, Client), sounds, ticket.IsStory) { Theme = ui.Theme };
        layer.AddChild(hud);
        pack = new HeroMenu(ui, keys, content, kit, views, wardrobe);
        layer.AddChild(pack);
        pack.Asked += Client.Ask;
        pack.Eaten += code => Controls.Order(code);
        pack.Closed += Unpack;
        pack.Moved += () => sounds.Play(SoundKind.MenuMove, -10);
        pack.Confirmed += () => sounds.Play(SoundKind.MenuConfirm, -7);
        pack.Denied += () => sounds.Play(SoundKind.MenuDeny, -7);
        lobby = new LobbyScreen(ui, content);
        layer.AddChild(lobby);
        lobby.Asked += Client.Ask;
        lobby.Moved += () => sounds.Play(SoundKind.MenuMove, -8);
        lobby.Started += Client.Start;
        lobby.Closed += Unpack;
        fitting = new FittingScreen(ui, wardrobe);
        layer.AddChild(fitting);
        fitting.Dressed += Client.Dress;
        fitting.Locked += isLocked => Client.Ask(RequestKind.Ready, isLocked ? 1 : 0);
        fitting.Turned += by => room?.Turn(by);
        fitting.Moved += () => sounds.Play(SoundKind.MenuMove, -10);
        fitting.Confirmed += () => sounds.Play(SoundKind.MenuConfirm, -6);
        pause = new PauseMenu(ui, keys, settings, sounds, graphics);
        layer.AddChild(pause);
        pause.Resumed += () => Pause(false);
        pause.Stopped += () =>
        {
            Client.Ask(RequestKind.Stop, 0);
            Pause(false);
        };
        pause.Left += () => Leave("");
        pause.Skipped += Skip;
        director = new EventDirector(content, World, effects, sounds, Camera, hud, Client);
        World.Displaced += Displace;

        if (!ticket.IsStory)
        {
            backdrop.ShowArena(content.Arenas.All[0]);
        }
    }

    private readonly IUiKit ui;
    private readonly MatchTicket ticket;
    private readonly IInputSource? pilot;
    private readonly JourneyKeeper? keeper;
    private readonly IInputBindings keys;
    private readonly ISettingsStore settings;
    private readonly SoundStage sounds;
    private readonly IGameContent content;
    private readonly IModelKit kit;
    private readonly IWorldViews views;
    private readonly Node3D stage;
    private readonly FrameClock clock = new();
    private readonly Backdrop backdrop;
    private readonly SkyBreak breaking = new();
    private readonly DramaCamera filming = new();
    private readonly HeroMenu pack;
    private readonly LobbyScreen lobby;
    private readonly FittingScreen fitting;
    private readonly double longestWait = 25;
    private readonly Hud hud;
    private readonly PauseMenu pause;
    private readonly EventDirector director;
    private FittingRoom? room;
    private bool isOver;
    private double waited;
    private bool isBehind;
    private ShotId lastShot;
    private bool wasPlayed;
    private (MatchPhase Phase, int Stage, int Number, BoutPhase Fight) mark;
    private bool isSeen = true;
    private (Vector3 Head, float? Facing)? partner;
    private SceneId place = SceneId.Plaza;

    /// <summary>The match is over for this player. The text says why, or nothing when the player chose to leave.</summary>
    public event Action<string>? Closed;

    /// <summary>The connection to the host.</summary>
    public GameClient Client { get; }

    /// <summary>The world as it is shown.</summary>
    public WorldView World { get; }

    /// <summary>What runs the match, or null when somebody else hosts it.</summary>
    public ServerRunner? Host => ticket.Runner;

    /// <summary>The camera.</summary>
    public CameraRig Camera { get; }

    /// <summary>The take of a drama that is shown, counted from zero, or a negative number while none is.</summary>
    public int Take => filming.Take;

    /// <summary>The player's controls.</summary>
    public PlayerControls Controls { get; }

    // Whether the player's hands move the hero, rather than a pilot or whatever page lies over the game.
    private bool IsPlaying => pilot is null && !pause.Visible && !fitting.Visible;

    private bool IsLeader => World.Match.Leader == World.SelfId;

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
        World.Speaker = hud.Story.Dialog.IsWriting ? hud.Story.Dialog.Who : hud.Story.Barks.Voice;
        World.Update(Client, step);

        foreach (GameEvent happening in Client.TakeEvents())
        {
            director.Handle(happening);
        }

        director.Watch();

        if (World.Self is { } self)
        {
            hud.IsStory = Controls.IsStory = World.Story is not null;
            Camera.Ground = backdrop.Ground;
            Camera.Room = backdrop.Room;
            Aim(self, step);

            if (World.Story is { } story)
            {
                Tell(story, self, step);
                return;
            }

            Stage(self);
        }

        sounds.Ambience(AmbienceKind.None);
        sounds.Music(World.Match.Phase is MatchPhase.Lobby or MatchPhase.Results ? MusicTrack.Calm : MusicTrack.Battle);
    }

    /// <inheritdoc />
    public override void _Input(InputEvent @event)
    {
        keys.Notice(@event);

        // The page of the lobby has a cursor, which the engine would move on with this key.
        if (lobby.Visible && @event.IsActionPressed(keys.Pack))
        {
            Unpack();
            GetViewport().SetInputAsHandled();
        }
    }

    /// <inheritdoc />
    public override void _UnhandledInput(InputEvent @event)
    {
        bool isBack = @event.IsActionPressed(keys.Pause) || ((lobby.Visible || pause.Visible) && @event.IsActionPressed("ui_cancel"));

        if (isBack && lobby.Visible)
        {
            Unpack();
        }
        else if (isBack && !(pause.Visible && pause.Back()))
        {
            Pause(!pause.Visible);
        }
        else if (@event.IsActionPressed(keys.Pack) && !pause.Visible)
        {
            if (World is { Story: null, Self: { } hero })
            {
                Consult(hero);
            }
            else if (pilot is null && World is { Story.Shot: ShotId.None, Self: { Action: not PlayerAction.Talk } self })
            {
                pack.Open(Standing(self));
                Controls.IsEnabled = false;
                hud.Visible = false;
                Look(false);
            }
        }
        else if (@event.IsActionPressed(keys.Start) && !pause.Visible && World.Story is null)
        {
            Client.Start();
        }
        else if (@event.IsActionPressed(keys.Stats))
        {
            settings.IsStatsShown = !settings.IsStatsShown;
        }
    }

    /// <inheritdoc />
    public override void _ExitTree()
    {
        Input.MouseMode = Input.MouseModeEnum.Visible;
        Client.Dispose();
        ticket.Runner?.Dispose();
    }

    // Points the camera at what the player's hero does, or at the fighter who is watched.
    private void Aim(PlayerState self, float step)
    {
        if (self.IsWatching)
        {
            World.Watched = Controls.Target;
            ScoreLine? watched = World.Scores.FirstOrDefault(line => line.Id == World.Watched);
            int rival = watched?.State.Target ?? 0;
            Camera.Follow(World.Focus, watched?.State.Yaw ?? 0, rival != 0 ? World.CenterOf(rival) : null, true, 0, step);
            return;
        }

        World.Watched = 0;
        BoutState? bout = World.Bout;
        (MatchPhase Phase, int Stage, int Number, BoutPhase Fight) now = (World.Match.Phase, bout?.Stage ?? 0, bout?.Number ?? 0, bout?.Phase ?? BoutPhase.Waiting);

        // A battle, and every fight of a bout, begins with the camera behind the hero.
        isBehind |= now != mark && World.Story is null && (bout is null ? now.Phase == MatchPhase.Intro && World.Match.Kind != BattleKind.Rounds : bout.Phase == BoutPhase.Ready);
        mark = now;

        // So does whatever follows a shot that shows what lies before the hero.
        ShotId shot = World.Story?.Shot ?? ShotId.None;
        isBehind |= shot != lastShot && content.Shots[lastShot].EndsBehind;
        lastShot = shot;
        isBehind |= wasPlayed && World.Drama is null;
        wasPlayed = World.Drama is not null;

        if (isBehind)
        {
            isBehind = false;
            Camera.Place(World.SelfPosition, self.Yaw);
        }

        int aimed = pilot is null ? Controls.Target : self.Target;

        // A punt is too long to be seen from as near as a hero on foot.
        bool isWide = self.Riding != 0 || Client.Prediction is { IsFighting: true };
        Camera.Follow(World.SelfPosition, self.Yaw, aimed != 0 ? World.CenterOf(aimed) : null, isWide, self.Action == PlayerAction.Idle ? Heading.Flat(self.Velocity).Length() : 0, step);
    }

    // Shows the arena the battle is fought in, and the page of the lobby for as long as there is a lobby.
    private void Stage(PlayerState self)
    {
        backdrop.ShowArena(content.Arenas.Find(self.Scene) ?? content.Arenas.All[0]).Follow(World.Match.Phase, World.Bouts);

        if (lobby.Visible)
        {
            lobby.Follow(World.Match, self, World.Scores, IsLeader);

            if (World.Match.Phase != MatchPhase.Lobby)
            {
                Unpack();
            }
        }
    }

    // In the lobby the player opens the page of the battle, and later on the board with everybody's scores.
    private void Consult(PlayerState self)
    {
        if (World.Match.Phase == MatchPhase.Lobby)
        {
            lobby.Open(World.Match, self, World.Scores, IsLeader);
            Controls.IsEnabled = false;
            Look(false);
        }
        else
        {
            hud.Board.IsShown = !hud.Board.IsShown;
        }
    }

    // Brings the picture, the camera and the music up to where the story is.
    private void Tell(StoryState story, PlayerState self, float step)
    {
        // When the shot is over, or is cut short, the ground comes to rest by itself.
        Camera.Quake = breaking.Age(story, (float)World.Tick) is { } age ? breaking.Quake(age) : Mathf.MoveToward(Camera.Quake, 0, step * 0.5f);

        if (story.Shot != ShotId.None && content.Shots[story.Shot] is { } course)
        {
            float tick = MathF.Max(0, (float)(World.Tick - story.ShotStart));
            ShotKey key = course.At(tick);
            Camera.Take(course.Follows != PropKind.None && tick >= course.FollowsFrom ? Along(key, course.Follows) : key, step);
        }
        else if (filming.Follow(World, step) is { } filmed)
        {
            Camera.Take(filmed.Key, step, filmed.Soft);
        }
        else if (self is { Action: PlayerAction.Talk, Param: not 0 })
        {
            partner = hud.Story.Dialog.Who is { } who && World.Person(who) is { } person && person.Position.DistanceTo(World.SelfPosition) < 16 ? (person.Crown - new Vector3(0, 0.2f, 0), person.IsSettled ? person.Rotation.Y : null) : partner;

            if (partner is { } other)
            {
                Camera.Attend(World.SelfPosition, other.Head, other.Facing, step);
            }
        }
        else
        {
            partner = null;
        }

        backdrop.Show(story, (float)World.Tick, step, Camera.Lens.GlobalPosition, Camera.Focus);
        bool isDressing = Fit(story, step);

        if (place != story.Scene)
        {
            place = story.Scene;
            waited = 0;
        }

        // The picture stays dark until everything is there, but not forever: a slow machine shows what it has.
        waited = story.IsGathering ? 0 : waited + step;
        bool canSee = (backdrop.IsReady && World.IsSettled) || waited > longestWait;
        hud.Story.Veil.IsReady = canSee && !isDressing;

        if (canSee != isSeen)
        {
            isSeen = canSee;
            Client.Ask(RequestKind.See, canSee ? 1 : 0);
        }

        if (isDressing)
        {
            sounds.Music(MusicTrack.Calm);
            sounds.Ambience(AmbienceKind.None);
            return;
        }

        sounds.Music(story.Track);
        sounds.Ambience(story.Ambience);

        if (keeper?.Follow(story, self) == true)
        {
            hud.Feed.Add("Your journey is kept.", ui.Dim);
        }

        Rehearse(story.Beat);

        pack.Notice(self.Kit);

        if (pack.Visible)
        {
            pack.Follow(Standing(self), step);

            if (story.Shot != ShotId.None || self.Action == PlayerAction.Talk)
            {
                Unpack();
            }
        }
    }

    // Lets the player make the hero of the journey: everybody before the story begins, and whoever comes along later without one. Nothing else is seen or heard until then.
    private bool Fit(StoryState story, float step)
    {
        bool isDressing = pilot is null && (story.IsGathering || story.IsDesigning(World.SelfId));

        if (isDressing)
        {
            if (room is null)
            {
                room = new FittingRoom(kit, views, content.Arenas.All[0]);
                AddChild(room);
                room.Lens.MakeCurrent();
                fitting.Open(ticket.Look, keeper is not { Kept.IsBegun: true });
                Show(false);
            }

            fitting.Follow(story, Client.Roster, World.SelfId);
            room.Show(Client.Roster, World.SelfId, fitting.Look, fitting.Shot, step);

            // The town is built as soon as nothing has to be sewn any more.
            if (fitting.IsLocked && story.IsGathering)
            {
                backdrop.Prepare(SceneId.Town);
            }
        }
        else if (room is not null)
        {
            keeper?.Dress(fitting.Look);
            fitting.Visible = false;
            RemoveChild(room);
            room.QueueFree();
            room = null;
            Camera.Lens.MakeCurrent();
            Show(true);
        }

        return isDressing;

        void Show(bool isShown)
        {
            stage.Visible = isShown;
            hud.Visible = isShown;
            Controls.IsEnabled = IsPlaying;
            Look(IsPlaying);
        }
    }

    // Has the music of what comes next made while there is time.
    private void Rehearse(StoryBeat beat)
    {
        foreach (MusicTrack track in beat switch
        {
            StoryBeat.Fair => [MusicTrack.Breach],
            StoryBeat.Halt or StoryBeat.FoldedPlanks or StoryBeat.DryMere or StoryBeat.LongRise => [MusicTrack.Magpie],
            StoryBeat.Magpie => [MusicTrack.Departure],
            _ => (MusicTrack[])[]
        })
        {
            sounds.Prepare(track);
        }
    }

    // A place on a course that is measured from something under way.
    private ShotKey Along(ShotKey key, PropKind kind)
    {
        if (World.Props.Values.FirstOrDefault(prop => prop.Kind == kind) is not { } prop)
        {
            return key;
        }

        Transform3D from = content.Places.Departure.At((float)(World.Tick - prop.Since) * SimTime.Delta);
        return key with { Eye = from * key.Eye, Look = from * key.Look };
    }

    // When the ground folds, or somebody is fished out of the water, the picture does not whirl round but clears again behind the hero.
    private void Displace()
    {
        isBehind = true;

        if (World.Story is null)
        {
            return;
        }

        // While a shot runs nobody sees the hero move.
        if (!World.IsStaged && hud.Story.Veil.Darkness < 0.6f && Camera.Lens.GlobalPosition.DistanceTo(World.SelfPosition) > 12)
        {
            hud.Story.Veil.Mist();
        }
    }

    private HeroStanding Standing(PlayerState self)
        => new()
        {
            Self = self,
            Story = World.Story ?? new StoryState(),
            Party = World.Scores,
            Own = World.SelfId,
            Tick = World.Tick,
            IsHunted = World.Targets.Any(target => target.IsFoe && !target.IsPlayer)
        };

    private void Unpack()
    {
        if (pack.Visible)
        {
            pack.Close();
            hud.Visible = true;
        }

        lobby.Visible = false;
        Controls.IsEnabled = IsPlaying;
        Look(IsPlaying);
    }

    // Only whoever hosts a story can skip about in it, straight on the host and never over the network.
    private void Skip(StoryBeat beat)
    {
        Pause(false);
        Host?.Change(server => server.World.Story?.Skip(beat));
    }

    private void Pause(bool isPaused)
    {
        if (isPaused)
        {
            StoryState? story = World.Story;
            bool canStop = story is null && IsLeader && World.Match.Phase is not (MatchPhase.Lobby or MatchPhase.Results);
            bool canSkip = settings.IsDevMode && Host is not null && !fitting.Visible;
            pause.Open(story is not null, canStop, World.Self is not { IsTrial: true }, canSkip && story is { IsGathering: false } ? story.Beat : null);
        }
        else
        {
            pause.Visible = false;
        }

        Controls.IsEnabled = IsPlaying;
        Look(IsPlaying);

        if (!isPaused && fitting.Visible)
        {
            fitting.Resume();
        }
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
