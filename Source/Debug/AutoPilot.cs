namespace Markwardt.ActionSim;

/// <summary>Plays scripted scenarios and writes pictures of them, to check the game without hands or a display.</summary>
/// <param name="main">The game.</param>
/// <param name="options">The launch options.</param>
[ExcludeFromCodeCoverage]
internal sealed partial class AutoPilot(Main main, LaunchOptions options) : Node
{
    private readonly List<Action<float>> showing = [];
    private readonly List<GameClient> guests = [];

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        foreach (Action<float> show in showing)
        {
            show((float)delta);
        }

        foreach (GameClient guest in guests)
        {
            guest.Update(delta);
            guest.TakeEvents();
        }
    }

    /// <inheritdoc />
    public override async void _Ready()
    {
        DirAccess.MakeDirRecursiveAbsolute(options.Out);

        try
        {
            switch (options.Auto)
            {
                case "gallery":
                    await ShowGallery();
                    break;

                case "monsters":
                    await ShowMonsters();
                    break;

                case "menu":
                    await ShowMenu();
                    break;

                case "match":
                    await PlayMatch();
                    break;

                case "magic":
                    await ShowMagic();
                    break;

                case "join":
                    await JoinMatch();
                    break;

                default:
                    GD.PrintErr($"There is no scenario '{options.Auto}'.");
                    break;
            }
        }
        catch (Exception exception)
        {
            GD.PrintErr(exception.ToString());
        }

        foreach (GameClient guest in guests)
        {
            guest.Dispose();
        }

        // The scenario ends the way a player ends the game, by closing the window.
        GetTree().Root.PropagateNotification((int)NotificationWMCloseRequest);
    }

    // The hero in every style and form, standing and in the middle of a few actions.
    private async Task ShowGallery()
    {
        Node3D stage = new();
        main.AddChild(stage);
        stage.AddChild(new Atmosphere(main.Kit));
        stage.AddChild(new ArenaView(main.Kit));
        Camera3D camera = new() { Fov = 42, Current = true };
        stage.AddChild(camera);
        camera.LookAtFromPosition(new Vector3(0, 1.9f, 8.2f), new Vector3(0, 1.0f, 0), Vector3.Up);
        (PlayerAction Action, int Param, float Tick, FormId Form, bool Grounded)[] poses =
        [
            (PlayerAction.Idle, 0, 0, FormId.Base, true),
            (PlayerAction.Move, (int)MoveId.Slash1, 7, FormId.Base, true),
            (PlayerAction.Move, (int)MoveId.Slash2, 7, FormId.Base, true),
            (PlayerAction.Move, (int)MoveId.BreakFinish, 15, FormId.Base, true),
            (PlayerAction.Guard, 0, 10, FormId.Ember, true),
            (PlayerAction.Cast, (int)SpellId.Frost, 10, FormId.Tide, true),
            (PlayerAction.Idle, 0, 0, FormId.Ember, false)
        ];

        for (int index = 0; index < poses.Length; index++)
        {
            (PlayerAction action, int param, float tick, FormId form, bool grounded) = poses[index];
            PlayerView view = main.Views.Player();
            stage.AddChild(view);
            PlayerState state = new() { Action = action, Param = param, ActionStart = 0, Form = form, Grounded = grounded };
            Vector3 place = new((index - ((poses.Length - 1) * 0.5f)) * 1.55f, grounded ? 0 : 0.8f, 0);
            int style = index;
            showing.Add(delta => view.Show(state, place, 0.35f, tick, style, main.Styles[style].Name, delta));
        }

        await Wait(0.8);
        await Shoot("gallery_front");
        camera.LookAtFromPosition(new Vector3(-5.5f, 2.4f, -6.5f), new Vector3(0, 1.0f, 0), Vector3.Up);
        await Wait(0.3);
        await Shoot("gallery_back");
        camera.Fov = 60;
        camera.LookAtFromPosition(new Vector3(0, 5.5f, 24), new Vector3(0, 2.5f, 0), Vector3.Up);
        await Wait(0.3);
        await Shoot("gallery_wide");
        camera.Fov = 30;
        camera.LookAtFromPosition(new Vector3(-1.2f, 1.6f, 3.4f), new Vector3(-2.3f, 1.25f, 0), Vector3.Up);
        await Wait(0.3);
        await Shoot("gallery_close");
    }

    // Every kind of monster, at rest and in the middle of an attack.
    private async Task ShowMonsters()
    {
        Node3D stage = new();
        main.AddChild(stage);
        stage.AddChild(new Atmosphere(main.Kit));
        stage.AddChild(new ArenaView(main.Kit));
        Camera3D camera = new() { Fov = 42, Current = true };
        stage.AddChild(camera);
        camera.LookAtFromPosition(new Vector3(0, 2.6f, 11.5f), new Vector3(0, 1.3f, 0), Vector3.Up);
        (EnemyKind Kind, EnemyAction Action, int Attack, float Tick, int Span, float X, float Z)[] poses =
        [
            (EnemyKind.Dummy, EnemyAction.Roam, 0, 0, 1, -6.4f, 0),
            (EnemyKind.Mote, EnemyAction.Roam, 0, 0, 1, -5.2f, 0.6f),
            (EnemyKind.Mote, EnemyAction.Strike, 0, 5, 12, -4.2f, -0.8f),
            (EnemyKind.Wisp, EnemyAction.Roam, 0, 0, 1, -3, 0.4f),
            (EnemyKind.Wisp, EnemyAction.Windup, 0, 28, 34, -1.9f, -1),
            (EnemyKind.Lancer, EnemyAction.Roam, 0, 0, 1, -0.6f, 0.5f),
            (EnemyKind.Lancer, EnemyAction.Strike, 0, 6, 26, 0.9f, -0.9f),
            (EnemyKind.Bulwark, EnemyAction.Roam, 0, 0, 1, 3, 0),
            (EnemyKind.Bulwark, EnemyAction.Windup, 0, 44, 46, 5.6f, -1.6f),
            (EnemyKind.Regent, EnemyAction.Roam, 0, 0, 1, 7.4f, 1.2f),
            (EnemyKind.Regent, EnemyAction.Strike, 0, 43, 60, 9.8f, -1.4f)
        ];

        foreach ((EnemyKind kind, EnemyAction action, int attack, float tick, int span, float x, float z) in poses)
        {
            EnemyView view = main.Views.Enemy(kind);
            stage.AddChild(view);
            EnemyState state = new() { Kind = kind, Action = action, Attack = attack, ActionStart = 0, ActionEnd = span, Health = 10, MaxHealth = 10 };
            Vector3 place = new(x - 1.6f, view.Definition.Hover, z);
            showing.Add(delta => view.Show(state, place, 0.3f, tick, delta));
        }

        await Wait(0.8);
        await Shoot("monsters_front");
        camera.Fov = 34;
        camera.LookAtFromPosition(new Vector3(-4.2f, 1.7f, 6), new Vector3(-5.2f, 0.9f, 0), Vector3.Up);
        await Wait(0.3);
        await Shoot("monsters_small");
        camera.LookAtFromPosition(new Vector3(-1.6f, 1.9f, 6.2f), new Vector3(-1.4f, 1.1f, 0), Vector3.Up);
        await Wait(0.3);
        await Shoot("monsters_lancer");
        camera.LookAtFromPosition(new Vector3(5.2f, 2.6f, 8.5f), new Vector3(5.4f, 1.6f, 0), Vector3.Up);
        await Wait(0.3);
        await Shoot("monsters_large");
        camera.LookAtFromPosition(new Vector3(9, 2.4f, -7), new Vector3(5.4f, 1.6f, 0), Vector3.Up);
        await Wait(0.3);
        await Shoot("monsters_back");
    }

    // The title screen and each of its pages, with a match hosted beside it so that the list of matches has something in it.
    private async Task ShowMenu()
    {
        using ServerRunner? other = main.Matchmaker.Serve("Mira's match", main.Settings.Port, 7, out string _);
        main.ShowMenu("");
        await Wait(1.2);
        await Shoot("menu_title");

        foreach (MenuTab tab in Enum.GetValues<MenuTab>())
        {
            main.Menu?.Open(tab);
            await Wait(tab == MenuTab.Join ? 1.6 : 0.4);
            await Shoot($"menu_{tab.ToString().ToLowerInvariant()}");
        }
    }

    // A whole match played by bots: the one whose picture is shown hosts, the others join it over the loopback.
    private async Task PlayMatch()
    {
        BotInput bot = new(3);
        int port = options.Port ?? 27981;
        main.Host(options.Name ?? "Ava", options.Style ?? 0, port, (uint)(options.Seed ?? 11), bot);
        string[] names = ["Ben", "Cyd", "Dee"];

        // Whoever enters first leads the match, and that should be the one who hosts it.
        await Wait(0.7);

        for (int index = 0; index < Math.Clamp(options.Bots ?? 1, 0, 3); index++)
        {
            Invite(names[index], index + 1, port, index + 20);
        }

        await Wait(2);
        await Shoot("match_lobby");
        main.Game?.Client.Start();
        int seconds = options.Seconds ?? 40;
        double pause = Math.Max(4, seconds / 14.0);
        HashSet<int> seen = [];

        for (int shot = 0; shot * pause < seconds && main.Game is { } playing && playing.World.Match.Phase != MatchPhase.Results; shot++)
        {
            await Wait(pause);
            await Shoot($"match_{shot:00}");

            // Every round is worth a picture of its own, whenever the regular ones fall.
            if (main.Game is { } running && running.World.Match.Phase == MatchPhase.Fight && seen.Add(running.World.Match.Round))
            {
                await Wait(2.5);
                await Shoot($"match_round{running.World.Match.Round}");
            }
        }

        if (main.Game?.World.Match.Phase == MatchPhase.Results)
        {
            await Wait(2);
            await Shoot("match_results");
        }

        GD.Print(main.Game is { } game ? $"Match: phase {game.World.Match.Phase}, round {game.World.Match.Round}, ping {game.Client.Stats.Ping:0} ms, corrections {game.Client.Prediction?.Corrections} over {game.Client.Prediction?.Drift:0.0} m" : "The match closed early.");
    }

    // Every spell and both forms, shown at the training post of the lobby.
    private async Task ShowMagic()
    {
        BotInput bot = new(5) { IsIdle = true };
        main.Host("Ava", options.Style ?? 0, options.Port ?? 27982, 3, bot);
        await Wait(2.5);
        await ShowForm(bot, CommandCode.Ember, FormId.Ember);
        await Give(bot, CommandCode.Revert, FormId.Base);
        await Shoot("magic_revert");
        (CommandCode Code, double Wait)[] spells = [(CommandCode.Flare, 0.45), (CommandCode.Frost, 0.3), (CommandCode.Volt, 0.5), (CommandCode.Pull, 0.9), (CommandCode.Mirror, 0.3), (CommandCode.Mend, 0.5)];

        foreach ((CommandCode code, double wait) in spells)
        {
            bot.Wanted = code;
            await Wait(wait);
            await Shoot($"magic_{code.ToString().ToLowerInvariant()}");
            await Wait(1.6);
        }

        await ShowForm(bot, CommandCode.Tide, FormId.Tide);
        GD.Print(main.Game?.World.Self is { } self ? $"Magic: form {self.Form}, surge {self.Surge}, magic {self.Magic}" : "The match closed early.");
    }

    // Fights until the gauge can pay for a form, takes it and fights on in it.
    private async Task ShowForm(BotInput bot, CommandCode code, FormId form)
    {
        string name = code.ToString().ToLowerInvariant();
        bot.IsIdle = false;

        for (int wait = 0; wait < 140 && main.Game?.World.Self is { } self && self.Surge < main.Content.Forms[form].Cost; wait++)
        {
            await Wait(0.25);
        }

        bot.IsIdle = true;
        await Wait(1.2);
        await Give(bot, code, form);
        await Wait(0.6);
        await Shoot($"magic_{name}");
        bot.IsIdle = false;
        await Wait(2.5);
        await Shoot($"magic_{name}_combo");
        bot.IsIdle = true;
        await Wait(1.2);
    }

    // A command that comes while a move still runs is dropped after a moment, as it is for a player, so it is given again until it took.
    private async Task Give(BotInput bot, CommandCode code, FormId form)
    {
        for (int attempt = 0; attempt < 10; attempt++)
        {
            bot.Wanted = code;
            await Wait(0.25);

            if (main.Game?.World.Self is not { } self || self.Form == form || self.Action == PlayerAction.Transform)
            {
                break;
            }
        }
    }

    // Joins the match of another process, to check that two games find each other over the network.
    private async Task JoinMatch()
    {
        BotInput bot = new(9);
        main.Join(options.Join ?? "127.0.0.1", options.Name ?? "Zed", options.Style ?? 2, bot);
        await Wait(3);
        await Shoot("join_lobby");
        main.Game?.Client.Start();
        int seconds = options.Seconds ?? 16;

        for (int shot = 0; shot * 4 < seconds && main.Game is not null; shot++)
        {
            await Wait(4);
            await Shoot($"join_{shot:00}");
        }

        GD.Print(main.Game is { } game ? $"Joined: status {game.Client.Status}, phase {game.World.Match.Phase}, players {game.World.Scores.Count}, ping {game.Client.Stats.Ping:0} ms" : $"Could not join: the game is back at the menu.");
    }

    private void Invite(string name, int style, int port, int seed)
    {
        BotInput bot = new(seed);
        GameClient guest = main.Matchmaker.Connect(new MatchTicket(new IPEndPoint(IPAddress.Loopback, port), name, style, null), bot);
        bot.World = new ClientSight(guest, main.Content);
        guests.Add(guest);
    }

    private async Task Wait(double seconds)
        => await ToSignal(GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);

    private async Task Shoot(string name)
    {
        await ToSignal(RenderingServer.Singleton, RenderingServerInstance.SignalName.FramePostDraw);
        string path = $"{options.Out}/{name}.png";
        Error result = GetViewport().GetTexture().GetImage().SavePng(path);
        GD.Print(result == Error.Ok ? $"Wrote {path}" : $"Could not write {path}: {result}");
    }
}
