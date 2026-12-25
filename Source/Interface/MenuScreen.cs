namespace Markwardt.ActionSim;

/// <summary>The title screen: host a match or join one, read the controls, change the settings.</summary>
internal sealed partial class MenuScreen : Node
{
    /// <summary>Builds the screen.</summary>
    /// <param name="notice">Something to tell the player, such as why the last match ended, or nothing.</param>
    /// <param name="kit">The shapes and materials.</param>
    /// <param name="views">Makes the bodies.</param>
    /// <param name="ui">The fonts and colors.</param>
    /// <param name="keys">The input actions.</param>
    /// <param name="settings">What the player has set.</param>
    /// <param name="styles">The colors players wear.</param>
    /// <param name="sounds">Plays the sounds.</param>
    /// <param name="matchmaker">Finds the matches of others.</param>
    public MenuScreen(string notice, IModelKit kit, IWorldViews views, IUiKit ui, IInputBindings keys, ISettingsStore settings, IHeroStyles styles, SoundStage sounds, IMatchmaker matchmaker)
    {
        this.ui = ui;
        this.keys = keys;
        this.settings = settings;
        this.styles = styles;
        this.sounds = sounds;
        this.matchmaker = matchmaker;
        Node3D stage = new();
        AddChild(stage);
        stage.AddChild(new Atmosphere(kit));
        stage.AddChild(new ArenaView(kit));
        hero = views.Player();
        stage.AddChild(hero);
        lens = new Camera3D { Fov = 40, Current = true };
        stage.AddChild(lens);
        CanvasLayer layer = new();
        AddChild(layer);
        root = new Control { Theme = ui.Theme };
        root.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
        layer.AddChild(root);
        root.AddChild(Words("ACTION SIM", ui.Title, 104, ui.Gold, new Vector2(76, 56), 14));
        root.AddChild(Words("Blades, magic and monsters for up to four players", ui.Text, 26, ui.Paper, new Vector2(84, 182), 6));
        VBoxContainer buttons = new() { Position = new Vector2(84, 290) };
        buttons.AddThemeConstantOverride("separation", 14);
        root.AddChild(buttons);
        first = Choice(buttons, "Host Match", () => Open(MenuTab.Host));
        Choice(buttons, "Join Match", () => Open(MenuTab.Join));
        Choice(buttons, "Controls", () => Open(MenuTab.Controls));
        Choice(buttons, "Settings", () => Open(MenuTab.Settings));
        Choice(buttons, "Quit", () => Quit?.Invoke());

        if (notice.Length > 0)
        {
            Label told = Words(notice, ui.Bold, 22, new Color(1, 0.62f, 0.62f), new Vector2(84, 650), 6);
            told.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            told.CustomMinimumSize = new Vector2(380, 0);
            root.AddChild(told);
        }

        panel = new PanelContainer { Position = new Vector2(500, 250), CustomMinimumSize = new Vector2(690, 0), Visible = false };
        root.AddChild(panel);
        root.AddChild(Words("An original game. Animations: Universal Animation Library by Quaternius (CC0). Fonts: Cinzel, Alegreya Sans (OFL).", ui.Text, 15, ui.Dim, new Vector2(84, 862), 4));
    }

    private readonly IUiKit ui;
    private readonly IInputBindings keys;
    private readonly ISettingsStore settings;
    private readonly IHeroStyles styles;
    private readonly SoundStage sounds;
    private readonly IMatchmaker matchmaker;
    private readonly PlayerView hero;
    private readonly Camera3D lens;
    private readonly Control root;
    private readonly PanelContainer panel;
    private readonly Button first;
    private readonly PlayerState standing = new();
    private LanBrowser? browser;
    private ItemList? found;
    private LineEdit? address;
    private string listed = "";
    private float clock;
    private float aside = 2.05f;

    /// <summary>The player wants to host a match on a port.</summary>
    public event Action<int>? Hosted;

    /// <summary>The player wants to join the match at an address.</summary>
    public event Action<string>? Joined;

    /// <summary>The player wants to leave the game.</summary>
    public event Action? Quit;

    /// <summary>Opens one of the pages.</summary>
    /// <param name="tab">Which page.</param>
    public void Open(MenuTab tab)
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
        VBoxContainer page = new();
        page.AddThemeConstantOverride("separation", 12);
        panel.AddChild(page);
        panel.Visible = true;
        panel.Size = Vector2.Zero;

        switch (tab)
        {
            case MenuTab.Host:
                Head(page, "HOST A MATCH", "You play in the match you host. Players on your network find it by themselves; anyone else enters your address. Monsters come in random waves, and everyone can strike everyone.");
                Who(page);
                LineEdit port = Field(page, "Port", settings.Port.ToString(CultureInfo.InvariantCulture), 5, text => settings.Port = int.TryParse(text, out int number) && number is >= 1024 and <= 65535 ? number : settings.Port);
                Button host = Act(page, "Start hosting", () =>
                {
                    settings.Save();
                    Hosted?.Invoke(settings.Port);
                });
                port.TextSubmitted += _ => host.EmitSignal(BaseButton.SignalName.Pressed);
                host.GrabFocus();
                break;

            case MenuTab.Join:
                Head(page, "JOIN A MATCH", "Pick a match found on your network, or enter the address of its host.");
                Who(page);
                address = Field(page, "Address", settings.Address, 64, text => settings.Address = text);
                address.PlaceholderText = $"192.168.1.20 or 192.168.1.20:{NetConfig.DefaultPort}";
                Button join = Act(page, "Join", Enter);
                address.TextSubmitted += _ => Enter();
                page.AddChild(Small("Matches on your network", ui.Gold));
                found = new ItemList { CustomMinimumSize = new Vector2(0, 150) };
                found.ItemSelected += index => address.Text = settings.Address = found.GetItemMetadata((int)index).AsString();
                found.ItemActivated += _ => Enter();
                page.AddChild(found);
                browser = matchmaker.Browse(settings.Port);
                listed = "?";
                join.GrabFocus();
                break;

            case MenuTab.Controls:
                Head(page, "CONTROLS", "Attack again and again for a combo that ends in a finisher. Guard just before a blow lands to turn it away, then strike back.");
                page.AddChild(new ControlsList(ui, keys));
                break;

            case MenuTab.Settings:
                Head(page, "SETTINGS", "");
                Slider(page, "Everything", 0, 1, settings.Master, value => settings.Master = value);
                Slider(page, "Music", 0, 1, settings.Music, value => settings.Music = value);
                Slider(page, "Sounds", 0, 1, settings.Effects, value => settings.Effects = value);
                Slider(page, "Camera speed", 0.2f, 3, settings.Sensitivity, value => settings.Sensitivity = value);
                Toggle(page, "Invert camera tilt", settings.InvertsLook, value => settings.InvertsLook = value);
                Toggle(page, "Fullscreen", settings.IsFullscreen, value =>
                {
                    settings.IsFullscreen = value;
                    DisplayServer.WindowSetMode(value ? DisplayServer.WindowMode.Fullscreen : DisplayServer.WindowMode.Windowed);
                });
                break;
        }
    }

    /// <inheritdoc />
    public override void _Ready()
    {
        Input.MouseMode = Input.MouseModeEnum.Visible;
        first.GrabFocus();
        sounds.Music(MusicTrack.Calm);
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        clock += (float)delta;
        float angle = 0.5f + (MathF.Sin(clock * 0.11f) * 0.45f);
        Vector3 eye = new(MathF.Sin(angle) * 6.6f, 1.85f, MathF.Cos(angle) * 6.6f);
        Vector3 side = new Vector3(eye.Z, 0, -eye.X).Normalized();

        // The hero stands to the right of the buttons and steps further aside while a page is open.
        aside = Mathf.Lerp(aside, panel.Visible ? 3.25f : 2.05f, 1 - MathF.Exp(-6 * (float)delta));
        lens.LookAtFromPosition(eye - (side * 0.4f), new Vector3(0, 1.05f, 0) - (side * aside), Vector3.Up);
        hero.Show(standing, Vector3.Zero, angle + 0.5f, clock * SimTime.TicksPerSecond, settings.Style, "", (float)delta);

        if (browser is not null && found is not null)
        {
            browser.Update(delta);
            IReadOnlyList<FoundGame> games = browser.Games;
            string now = string.Join('|', games.Select(game => $"{game.Address}/{game.Name}/{game.Players}/{game.Round}"));

            if (now != listed)
            {
                listed = now;
                found.Clear();

                foreach (FoundGame game in games)
                {
                    string stage = game.Round == 0 ? "in the lobby" : $"round {game.Round}";
                    int index = found.AddItem($"{game.Name}    {game.Players}/{game.Capacity} players, {stage}    {game.Address}{(game.IsCompatible ? "" : "    (other version)")}");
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
    public override void _ExitTree()
    {
        browser?.Dispose();
        settings.Save();
    }

    private void Enter()
    {
        settings.Save();
        Joined?.Invoke(settings.Address);
    }

    private void Head(Container page, string title, string text)
    {
        Label head = new() { Text = title };
        head.AddThemeFontOverride("font", ui.Title);
        head.AddThemeFontSizeOverride("font_size", 38);
        head.AddThemeColorOverride("font_color", ui.Gold);
        page.AddChild(head);

        if (text.Length > 0)
        {
            Label body = Small(text, ui.Dim);
            body.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            body.CustomMinimumSize = new Vector2(640, 0);
            page.AddChild(body);
        }
    }

    // Who the player is: a name and colors, which every match needs.
    private void Who(Container page)
    {
        LineEdit name = Field(page, "Name", settings.Name, NetConfig.MaxName, text => settings.Name = text);
        name.PlaceholderText = "Warden";
        HBoxContainer row = Row(page, "Colors");
        OptionButton colors = new() { CustomMinimumSize = new Vector2(300, 46) };

        foreach (HeroStyle style in styles.All)
        {
            colors.AddItem(style.Name);
        }

        colors.Selected = Mathf.PosMod(settings.Style, styles.All.Count);
        colors.ItemSelected += index =>
        {
            settings.Style = (int)index;
            sounds.Play(SoundKind.MenuMove, -8);
        };
        row.AddChild(colors);
    }

    private LineEdit Field(Container page, string label, string text, int length, Action<string> changed)
    {
        LineEdit field = new() { Text = text, MaxLength = length, CustomMinimumSize = new Vector2(420, 46) };
        field.TextChanged += value => changed(value);
        Row(page, label).AddChild(field);
        return field;
    }

    private void Slider(Container page, string label, float low, float high, float value, Action<float> changed)
    {
        HSlider slider = new() { MinValue = low, MaxValue = high, Step = 0.01, Value = value, CustomMinimumSize = new Vector2(420, 36) };
        slider.ValueChanged += now =>
        {
            changed((float)now);
            sounds.Apply();
        };
        slider.DragEnded += _ =>
        {
            settings.Save();
            sounds.Play(SoundKind.MenuMove, -6);
        };
        Row(page, label).AddChild(slider);
    }

    private void Toggle(Container page, string label, bool value, Action<bool> changed)
    {
        CheckButton toggle = new() { ButtonPressed = value };
        toggle.Toggled += now =>
        {
            changed(now);
            settings.Save();
            sounds.Play(SoundKind.MenuMove, -6);
        };
        Row(page, label).AddChild(toggle);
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
