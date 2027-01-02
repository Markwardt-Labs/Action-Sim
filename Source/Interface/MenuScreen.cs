namespace Markwardt.LingeringSky;

/// <summary>The title screen. Beneath the name of the game one chooses a way to play it, which brings a scene, sounds and choices of its own.</summary>
internal sealed partial class MenuScreen : Node
{
    /// <summary>Builds the screen.</summary>
    /// <param name="notice">Something to tell the player, such as why the last match ended, or nothing.</param>
    /// <param name="isArriving">Whether the game has just begun. The camera then comes down to the story's scene, if that is the one shown first.</param>
    /// <param name="titles">The scenes that lie behind the screen.</param>
    /// <param name="ui">The fonts and colors.</param>
    /// <param name="keys">The input actions.</param>
    /// <param name="settings">What the player has set.</param>
    /// <param name="sounds">Plays the sounds.</param>
    /// <param name="matchmaker">Finds the matches of others.</param>
    /// <param name="journeys">The player's journeys through the story.</param>
    /// <param name="graphics">Draws the picture.</param>
    public MenuScreen(string notice, bool isArriving, TitleStage titles, IUiKit ui, IInputBindings keys, ISettingsStore settings, SoundStage sounds, IMatchmaker matchmaker, IJourneyStore journeys, IGraphics graphics)
    {
        this.isArriving = isArriving;
        this.titles = titles;
        this.ui = ui;
        this.keys = keys;
        this.graphics = graphics;
        this.settings = settings;
        this.sounds = sounds;
        this.matchmaker = matchmaker;
        this.journeys = journeys;
        CanvasLayer layer = new();
        AddChild(layer);
        root = new Control { Theme = ui.Theme };
        root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        layer.AddChild(root);
        root.AddChild(Shade(new Vector2(0.62f, 0), 0.72f));
        root.AddChild(Shade(new Vector2(0, -0.3f), 0.6f));
        root.AddChild(Words("LINGERING SKY", ui.Title, 104, ui.Gold, new Vector2(76, 42), 8));
        root.AddChild(Rule(new Vector2(84, 168), 800));
        ui.Prepare();
        selector = new ModeSelector(new Flourish(ui, keys), modes) { Position = new Vector2(84, 180) };
        selector.Picked += Turn;
        root.AddChild(selector);
        choices = new VBoxContainer { Position = new Vector2(84, 266) };
        choices.AddThemeConstantOverride("separation", 14);
        root.AddChild(choices);

        told = Words(notice, ui.Bold, 22, new Color(1, 0.62f, 0.62f), new Vector2(84, 650), 6);
        told.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        told.CustomMinimumSize = new Vector2(380, 0);
        root.AddChild(told);

        panel = new PanelContainer { Position = new Vector2(500, 250), CustomMinimumSize = new Vector2(690, 0), Visible = false };
        root.AddChild(panel);
        root.AddChild(Words("An original game. Animations: Universal Animation Library by Quaternius (CC0). Fonts: Cinzel, Alegreya Sans (OFL).", ui.Text, 15, ui.Dim, new Vector2(84, 862), 4));
    }

    private readonly IUiKit ui;
    private readonly IInputBindings keys;
    private readonly IGraphics graphics;
    private readonly ISettingsStore settings;
    private readonly SoundStage sounds;
    private readonly IMatchmaker matchmaker;
    private readonly IJourneyStore journeys;
    private readonly StoryWords words = new();
    private readonly BattleBook battles = new();
    private readonly ModeBook modes = new();
    private readonly bool isArriving;
    private readonly TitleStage titles;
    private readonly Control root;
    private readonly Label told;
    private readonly PanelContainer panel;
    private readonly ModeSelector selector;
    private readonly VBoxContainer choices;
    private LanBrowser? browser;
    private ItemList? found;
    private LineEdit? address;
    private Button? load;
    private string listed = "";
    private bool isStory;
    private BattleKind battle;
    private int? erasing;
    private Action? entering;

    /// <summary>The player wants to go on with one of their journeys.</summary>
    public event Action<int>? Begun;

    /// <summary>The player wants to join a friend's story at an address, with the hero of one of their own journeys.</summary>
    public event Action<string, int>? Accompanied;

    /// <summary>The player wants to host a match on a port, set up for a kind of battle at first.</summary>
    public event Action<int, BattleKind>? Hosted;

    /// <summary>The player wants to join the match at an address.</summary>
    public event Action<string>? Joined;

    /// <summary>The player wants to leave the game.</summary>
    public event Action? Quit;

    /// <summary>The way to play that is chosen.</summary>
    public GameMode Mode => selector.Chosen;

    /// <summary>What lies behind the screen.</summary>
    public TitleScene Scene => titles.Find(Mode);

    /// <summary>Changes to another way to play, whose scene is there at once.</summary>
    /// <param name="mode">Which.</param>
    public void Turn(GameMode mode)
    {
        if (mode != Mode)
        {
            sounds.Play(SoundKind.MenuConfirm, -6);
            Show(mode);
        }
    }

    /// <summary>Tells the player something in place of what they were told last.</summary>
    /// <param name="notice">What.</param>
    public void Tell(string notice)
        => told.Text = notice;

    /// <summary>Opens one of the pages.</summary>
    /// <param name="tab">Which page.</param>
    public void Open(MenuTab tab)
    {
        Clear();
        isStory = tab == MenuTab.Company;
        erasing = null;
        VBoxContainer page = new();
        page.AddThemeConstantOverride("separation", 12);
        panel.AddChild(page);
        panel.Visible = true;

        switch (tab)
        {
            case MenuTab.Start:
                Head(page, "NEW JOURNEY");
                Who(page);
                Button[] fresh = [.. Enumerable.Range(0, journeys.Count).Select(slot => Fresh(page, slot))];
                int free = Enumerable.Range(0, journeys.Count).FirstOrDefault(slot => !journeys.Read(slot).IsBegun);
                fresh[free].GrabFocus();
                break;

            case MenuTab.Load:
                Head(page, "LOAD JOURNEY");
                Who(page);
                Button?[] kept = [.. Enumerable.Range(0, journeys.Count).Select(slot => Kept(page, slot))];
                (kept[journeys.Last] ?? kept.FirstOrDefault(button => button is not null))?.GrabFocus();
                break;

            case MenuTab.Company:
                Head(page, "JOIN A FRIEND");
                Who(page);
                Bring(page);
                Find(page, "Stories on your network", () => Accompanied?.Invoke(settings.Address, journeys.Last));
                break;

            case MenuTab.Host:
                Head(page, "HOST A MATCH");
                Who(page);
                Bring(page);
                Toggle(page, "Battle", [.. battles.All.Select(kind => kind.Name)], (int)battle, kind => battle = battles.All[kind].Kind);
                LineEdit port = Field(page, "Port", settings.Port.ToString(CultureInfo.InvariantCulture), 5, text => settings.Port = int.TryParse(text, out int number) && number is >= 1024 and <= 65535 ? number : settings.Port);
                Button host = Act(page, "Start hosting", () =>
                {
                    settings.Save();
                    Hosted?.Invoke(settings.Port, battle);
                });
                port.TextSubmitted += _ => host.EmitSignal(BaseButton.SignalName.Pressed);
                host.GrabFocus();
                break;

            case MenuTab.Join:
                Head(page, "JOIN A MATCH");
                Who(page);
                Bring(page);
                Find(page, "Matches on your network", () => Joined?.Invoke(settings.Address));
                break;

            case MenuTab.Settings:
                SettingsPanel options = new(ui, keys, settings, sounds, graphics);
                page.AddChild(options);
                options.Open(SettingsTab.Gameplay);
                break;
        }

        // The panel shrinks to a page that is whole: one that was shrunk before it had its lines is only made larger again when the page before was of another height.
        panel.Size = Vector2.Zero;
    }

    /// <inheritdoc />
    public override void _Ready()
    {
        Input.MouseMode = Input.MouseModeEnum.Visible;
        Show(settings.Mode, isArriving && settings.Mode == GameMode.Story);
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        if (browser is not null && found is not null)
        {
            browser.Update(delta);
            IReadOnlyList<FoundGame> games = [.. browser.Games.Where(game => game.Beat is not null == isStory)];
            string now = string.Join('|', games.Select(game => $"{game.Address}/{game.Name}/{game.Players}/{game.Round}/{game.Beat}/{game.Battle}/{game.IsUnderway}"));

            if (now != listed)
            {
                listed = now;
                found.Clear();

                foreach (FoundGame game in games)
                {
                    string stage = game.Beat is { } beat ? game.IsUnderway ? words.Beat(beat).ToLowerInvariant() : "making their heroes" : $"{battles[game.Battle].Name}, {(!game.IsUnderway ? "in the lobby" : game.Battle is BattleKind.Rounds && game.Round > 0 ? $"round {game.Round}" : "under way")}";
                    int index = found.AddItem($"{game.Name}    {game.Players}/{game.Capacity}, {stage}    {game.Address}{(game.IsCompatible ? "" : "    (other version)")}");
                    found.SetItemMetadata(index, game.Address.ToString());
                    found.SetItemDisabled(index, !game.IsCompatible);
                }

                if (games.Count == 0)
                {
                    found.AddItem("Searching...", null, false);
                }
            }
        }
    }

    /// <inheritdoc />
    public override void _UnhandledInput(InputEvent @event)
    {
        // Left and right belong to the page while one is open, and every letter to a field that is written in.
        int step = @event is InputEventKey && GetViewport().GuiGetFocusOwner() is LineEdit ? 0
            : @event.IsActionPressed(keys.PageOn) || (!panel.Visible && @event.IsActionPressed("ui_right")) ? 1
            : @event.IsActionPressed(keys.PageBack) || (!panel.Visible && @event.IsActionPressed("ui_left")) ? -1
            : 0;

        if (step != 0)
        {
            Turn(modes.Beside(Mode, step));
        }
        else if (panel.Visible && @event.IsActionPressed("ui_cancel"))
        {
            Close();
        }
        else
        {
            return;
        }

        GetViewport().SetInputAsHandled();
    }

    /// <inheritdoc />
    public override void _ExitTree()
    {
        browser?.Dispose();
        settings.Save();
        titles.Rest();
    }

    private void Show(GameMode mode, bool isPanning = false)
    {
        ModeDefinition definition = modes[mode];
        settings.Mode = mode;
        selector.Chosen = mode;

        titles.Show(mode, isPanning);
        sounds.Music(definition.Track);
        sounds.Ambience(definition.Ambience);

        foreach (Node old in choices.GetChildren())
        {
            choices.RemoveChild(old);
            old.QueueFree();
        }

        load = null;

        foreach ((string text, MenuTab tab) in definition.Choices)
        {
            Button choice = Choice(choices, text, () => Open(tab));
            load = tab == MenuTab.Load ? choice : load;
        }

        Allow();

        Choice(choices, "Settings", () => Open(MenuTab.Settings));
        Choice(choices, "Quit", () => Quit?.Invoke());
        Close();
    }

    private void Close()
    {
        Clear();
        panel.Visible = false;
        choices.GetChild<Button>(0).GrabFocus();
    }

    private void Clear()
    {
        foreach (Node old in panel.GetChildren())
        {
            panel.RemoveChild(old);
            old.QueueFree();
        }

        browser?.Dispose();
        browser = null;
        found = null;
        address = null;
    }

    private void Enter()
    {
        settings.Save();
        entering?.Invoke();
    }

    // The place of a host, typed or picked from those found on the network.
    private void Find(Container page, string title, Action enter)
    {
        entering = enter;
        address = Field(page, "Address", settings.Address, 64, text => settings.Address = text);
        address.PlaceholderText = $"192.168.1.20 or 192.168.1.20:{NetConfig.DefaultPort}";
        Button join = Act(page, "Join", Enter);
        address.TextSubmitted += _ => Enter();
        page.AddChild(Small(title, ui.Gold));
        found = new ItemList { CustomMinimumSize = new Vector2(0, 150) };
        found.ItemSelected += index => address.Text = settings.Address = found.GetItemMetadata((int)index).AsString();
        found.ItemActivated += _ => Enter();
        page.AddChild(found);
        browser = matchmaker.Browse(settings.Port);
        listed = "?";
        join.GrabFocus();
    }

    // Which of the player's heroes comes along, each with what it has found on its journey.
    private void Bring(Container page)
        => Toggle(page, "Hero", [.. Enumerable.Range(0, journeys.Count).Select(slot => $"From journey {slot + 1}")], journeys.Last, slot => journeys.Last = slot);

    // A place for a new journey. One that holds a journey already is only taken after asking once more, since what it holds is lost.
    private Button Fresh(Container page, int slot)
    {
        JourneyRecord journey = journeys.Read(slot);
        Button? taken = null;
        taken = Slot(page, journey, slot, () =>
        {
            if (journey.IsBegun)
            {
                if (erasing != slot)
                {
                    erasing = slot;
                    taken!.Text = "Really start over?";
                    return;
                }

                journeys.Write(slot, new JourneyRecord());
            }

            Begin(slot);
        });
        return taken;
    }

    // A journey under way, which can be given up as well. Returns nothing for a place that holds none.
    private Button? Kept(Container page, int slot)
    {
        JourneyRecord journey = journeys.Read(slot);
        HBoxContainer row = new();
        row.AddThemeConstantOverride("separation", 12);
        page.AddChild(row);
        Button play = Slot(row, journey, slot, () => Begin(slot));

        if (!journey.IsBegun)
        {
            play.Disabled = true;
            play.FocusMode = Control.FocusModeEnum.None;
            return null;
        }

        int charms = Enum.GetValues<CharmId>().Count(charm => charm != CharmId.None && journey.Hero.Kit.Holds(charm));
        play.TooltipText = $"Charms: {charms} of 6";
        Button erase = Act(row, "Erase", () => { });
        erase.CustomMinimumSize = new Vector2(180, 54);
        erase.Pressed += () =>
        {
            if (erasing != slot)
            {
                erasing = slot;
                erase.Text = "Really erase?";
                return;
            }

            journeys.Write(slot, new JourneyRecord());
            Allow();

            if (load is { Disabled: true })
            {
                Close();
            }
            else
            {
                Open(MenuTab.Load);
            }
        };
        return play;
    }

    // The button of one of the places for a journey, with how far the one in it has come.
    private Button Slot(Container page, JourneyRecord journey, int slot, Action pressed)
    {
        Button button = Act(page, $"{slot + 1}.  {(journey.IsBegun ? words.Beat(journey.Beat) : "Empty")}", pressed);
        button.CustomMinimumSize = new Vector2(430, 54);
        button.Alignment = HorizontalAlignment.Left;
        return button;
    }

    private void Begin(int slot)
    {
        settings.Save();
        journeys.Last = slot;
        Begun?.Invoke(slot);
    }

    // There is only something to load once a journey is under way.
    private void Allow()
    {
        if (load is not null)
        {
            load.Disabled = !Enumerable.Range(0, journeys.Count).Any(slot => journeys.Read(slot).IsBegun);
            load.FocusMode = load.Disabled ? Control.FocusModeEnum.None : Control.FocusModeEnum.All;
        }
    }

    // One of a few, gone through one after the other.
    private void Toggle(Container page, string label, IReadOnlyList<string> names, int chosen, Action<int> changed)
    {
        OptionButton pick = new() { CustomMinimumSize = new Vector2(420, 46) };

        foreach (string name in names)
        {
            pick.AddItem(name);
        }

        pick.Selected = chosen;
        pick.ItemSelected += index => changed((int)index);
        Row(page, label).AddChild(pick);
    }

    private void Head(Container page, string title)
    {
        Label head = new() { Text = title };
        head.AddThemeFontOverride("font", ui.Title);
        head.AddThemeFontSizeOverride("font_size", 38);
        head.AddThemeColorOverride("font_color", ui.Gold);
        page.AddChild(head);
    }

    // Who the player is: a name, which every match needs.
    private void Who(Container page)
    {
        LineEdit name = Field(page, "Name", settings.Name, NetConfig.MaxName, text => settings.Name = text);
        name.PlaceholderText = "Warden";
    }

    private LineEdit Field(Container page, string label, string text, int length, Action<string> changed)
    {
        LineEdit field = new() { Text = text, MaxLength = length, CustomMinimumSize = new Vector2(420, 46), KeepEditingOnTextSubmit = true };
        field.TextChanged += value => changed(value);

        // A field that the cursor came to with a key is not written in yet, and would pass over what is typed. One that is written in does not let go of the cursor by itself.
        field.FocusEntered += () => field.Edit();
        field.GuiInput += input => Leave(field, input);
        Row(page, label).AddChild(field);
        return field;
    }

    // Up, down and back mean in a field what they mean everywhere else on the page, unless they are letters.
    private void Leave(LineEdit field, InputEvent input)
    {
        if (input is InputEventKey { Unicode: not 0 })
        {
            return;
        }

        if (input.IsActionPressed("ui_cancel"))
        {
            field.AcceptEvent();
            Close();
        }
        else if ((input.IsActionPressed("ui_up") ? field.FindValidFocusNeighbor(Godot.Side.Top) : input.IsActionPressed("ui_down") ? field.FindValidFocusNeighbor(Godot.Side.Bottom) : null) is { } next)
        {
            field.AcceptEvent();
            next.GrabFocus();
        }
    }

    private HBoxContainer Row(Container page, string label)
    {
        HBoxContainer row = new();
        Label name = new() { Text = label, CustomMinimumSize = new Vector2(200, 0) };
        row.AddChild(name);
        page.AddChild(row);
        return row;
    }

    private Button Act(Container page, string text, Action pressed)
    {
        Button button = new() { Text = text, CustomMinimumSize = new Vector2(300, 54), SizeFlagsHorizontal = Control.SizeFlags.ShrinkBegin };
        button.Pressed += () =>
        {
            sounds.Play(SoundKind.MenuConfirm, -6);
            pressed();
        };
        page.AddChild(button);
        return button;
    }

    private Button Choice(Container column, string text, Action pressed)
    {
        Button button = new() { Text = text, CustomMinimumSize = new Vector2(340, 58), Alignment = HorizontalAlignment.Left };
        button.FocusEntered += () => sounds.Play(SoundKind.MenuMove, -10);
        button.Pressed += () =>
        {
            sounds.Play(SoundKind.MenuConfirm, -6);
            pressed();
        };
        column.AddChild(button);
        return button;
    }

    // Darkens the picture from one edge on, so that what is written there can be read over any sky and water.
    private TextureRect Shade(Vector2 reach, float strength)
    {
        Gradient fade = new() { Offsets = [0, 0.45f, 1], Colors = [ui.Ink with { A = strength }, ui.Ink with { A = strength * 0.55f }, ui.Ink with { A = 0 }] };
        Vector2 from = new(0, reach.Y < 0 ? 1 : 0);
        TextureRect shade = new()
        {
            Texture = new GradientTexture2D { Gradient = fade, Width = 256, Height = 256, FillFrom = from, FillTo = from + reach },
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.Scale,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };
        shade.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        return shade;
    }

    // The line beneath the name of the game, which fades out toward its end.
    private TextureRect Rule(Vector2 at, float length)
        => new()
        {
            Texture = new GradientTexture2D { Gradient = new Gradient { Offsets = [0, 0.55f, 1], Colors = [ui.Gold, ui.Gold with { A = 0.7f }, ui.Gold with { A = 0 }] }, Width = 256, Height = 1 },
            Position = at,
            Size = new Vector2(length, 2),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.Scale,
            MouseFilter = Control.MouseFilterEnum.Ignore
        };

    private Label Small(string text, Color color)
    {
        Label label = new() { Text = text };
        label.AddThemeFontSizeOverride("font_size", 20);
        label.AddThemeColorOverride("font_color", color);
        return label;
    }

    private Label Words(string text, Font font, int size, Color color, Vector2 at, int outline)
    {
        Label label = new() { Text = text, Position = at };
        label.AddThemeFontOverride("font", font);
        label.AddThemeFontSizeOverride("font_size", size);
        label.AddThemeColorOverride("font_color", color);
        label.AddThemeColorOverride("font_outline_color", ui.Ink);
        label.AddThemeConstantOverride("outline_size", outline);
        return label;
    }
}
