namespace Markwardt.ActionSim;

/// <summary>The title screen: play the story or a match, make a hero of one's own, read the controls, change the settings.</summary>
internal sealed partial class MenuScreen : Node
{
    /// <summary>Builds the screen.</summary>
    /// <param name="notice">Something to tell the player, such as why the last match ended, or nothing.</param>
    /// <param name="kit">The shapes and materials.</param>
    /// <param name="views">Makes the bodies.</param>
    /// <param name="ui">The fonts and colors.</param>
    /// <param name="keys">The input actions.</param>
    /// <param name="settings">What the player has set.</param>
    /// <param name="wardrobe">What players pick their looks from.</param>
    /// <param name="sounds">Plays the sounds.</param>
    /// <param name="matchmaker">Finds the matches of others.</param>
    /// <param name="journeys">The player's journeys through the story.</param>
    public MenuScreen(string notice, IModelKit kit, IWorldViews views, IUiKit ui, IInputBindings keys, ISettingsStore settings, IWardrobe wardrobe, SoundStage sounds, IMatchmaker matchmaker, IJourneyStore journeys)
    {
        this.ui = ui;
        this.keys = keys;
        this.settings = settings;
        this.wardrobe = wardrobe;
        this.sounds = sounds;
        this.matchmaker = matchmaker;
        this.journeys = journeys;
        Node3D stage = new();
        AddChild(stage);
        stage.AddChild(new Atmosphere(kit));
        stage.AddChild(new ArenaView(kit, new ArenaBook().All[0]));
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
        root.AddChild(Words("A town on the water, and what is under the sky of it", ui.Text, 26, ui.Paper, new Vector2(84, 182), 6));
        VBoxContainer buttons = new() { Position = new Vector2(84, 290) };
        buttons.AddThemeConstantOverride("separation", 14);
        root.AddChild(buttons);
        first = Choice(buttons, "Story Mode", () => Open(MenuTab.Story));
        Choice(buttons, "Battle Mode", () => Open(MenuTab.Battle));
        Choice(buttons, "Hero", () => Open(MenuTab.Hero));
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
    private readonly IWardrobe wardrobe;
    private readonly SoundStage sounds;
    private readonly IMatchmaker matchmaker;
    private readonly IJourneyStore journeys;
    private readonly StoryWords words = new();
    private readonly BattleBook battles = new();
    private readonly PlayerView hero;
    private readonly Camera3D lens;
    private readonly Control root;
    private readonly PanelContainer panel;
    private readonly Button first;
    private readonly PlayerState standing = new();
    private readonly List<LookPicker> pickers = [];
    private readonly Vector2 usualPlace = new(500, 250);
    private readonly Vector2 heroPlace = new(500, 216);
    private LanBrowser? browser;
    private ItemList? found;
    private LineEdit? address;
    private string listed = "";
    private float clock;
    private float aside = 0.31f;
    private float distance = 6.6f;
    private float level = 1.05f;
    private float turning;
    private int focused;
    private bool isDressing;
    private bool isStory;
    private BattleKind battle;
    private int? erasing;
    private Action? entering;
    private bool isCloseUp;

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
        pickers.Clear();
        isDressing = tab == MenuTab.Hero;
        isStory = tab == MenuTab.Company;
        erasing = null;
        VBoxContainer page = new();
        page.AddThemeConstantOverride("separation", 12);
        panel.AddChild(page);
        panel.Visible = true;
        panel.Position = isDressing ? heroPlace : usualPlace;

        switch (tab)
        {
            case MenuTab.Story:
                Head(page, "STORY MODE", "For one to three players. Friends on your network can join your story while you play it, and it is kept by itself at every new part.");
                Who(page);

                for (int slot = 0; slot < journeys.Count; slot++)
                {
                    Journey(page, slot);
                }

                Act(page, "Join a friend's story", () => Open(MenuTab.Company));
                break;

            case MenuTab.Company:
                Head(page, "JOIN A FRIEND", "Your hero comes along with everything they have, and keeps whatever they come by.");
                Who(page);
                Bring(page);
                Find(page, "Stories on your network", () => Accompanied?.Invoke(settings.Address, journeys.Last));
                break;

            case MenuTab.Battle:
                Head(page, "BATTLE MODE", "Blades, magic and monsters for up to 32 players: each for themselves, team against team, through a tournament, or everyone together against waves of monsters.");
                Act(page, "Host a match", () => Open(MenuTab.Host)).GrabFocus();
                Act(page, "Join a match", () => Open(MenuTab.Join));
                break;

            case MenuTab.Host:
                Head(page, "HOST A MATCH", "You play in the match you host. Players on your network find it by themselves; anyone else enters your address. Everything about the battle can still be changed in the lobby.");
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
                Head(page, "JOIN A MATCH", "Pick a match found on your network, or enter the address of its host.");
                Who(page);
                Bring(page);
                Find(page, "Matches on your network", () => Joined?.Invoke(settings.Address));
                break;

            case MenuTab.Hero:
                Head(page, "YOUR HERO", "");
                Dress(page);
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

        // The panel shrinks to a page that is whole: one that was shrunk before it had its lines is only made larger again when the page before was of another height.
        panel.Size = Vector2.Zero;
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
        float ease = 1 - MathF.Exp(-6 * (float)delta);
        float angle = 0.5f + (MathF.Sin(clock * 0.11f) * 0.45f);

        // The hero stands to the right of the buttons and steps further aside while a page is open. While the player dresses it, it is seen from close by, from closer still for its head, and turns to show itself.
        distance = Mathf.Lerp(distance, isDressing ? isCloseUp ? 1.8f : 3.8f : 6.6f, ease);
        level = Mathf.Lerp(level, isDressing ? isCloseUp ? 1.36f : 0.9f : 1.05f, ease);
        aside = Mathf.Lerp(aside, isDressing ? 0.45f : panel.Visible ? 0.49f : 0.31f, ease);
        turning = Mathf.Lerp(turning, isDressing ? 1 : 0, ease);
        Vector3 eye = new(MathF.Sin(angle) * distance, level + (0.12f * distance), MathF.Cos(angle) * distance);
        Vector3 side = new Vector3(eye.Z, 0, -eye.X).Normalized();
        lens.LookAtFromPosition(eye - (side * 0.06f * distance), new Vector3(0, level, 0) - (side * aside * distance), Vector3.Up);
        hero.Show(standing, Vector3.Zero, angle + 0.5f + (turning * MathF.Sin(clock * 0.7f) * 0.75f), clock * SimTime.TicksPerSecond, settings.Look, "", (float)delta);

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
                    string stage = game.Beat is { } beat ? words.Beat(beat).ToLowerInvariant() : $"{battles[game.Battle].Name}, {(!game.IsUnderway ? "in the lobby" : game.Battle is BattleKind.Rounds && game.Round > 0 ? $"round {game.Round}" : "under way")}";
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
    public override void _ExitTree()
    {
        browser?.Dispose();
        settings.Save();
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

    // One of the player's journeys: how far it is, and what is left of the room for it once it is given up.
    private void Journey(Container page, int slot)
    {
        JourneyRecord journey = journeys.Read(slot);
        HBoxContainer row = new();
        row.AddThemeConstantOverride("separation", 12);
        page.AddChild(row);
        int charms = Enum.GetValues<CharmId>().Count(charm => charm != CharmId.None && journey.Hero.Kit.Holds(charm));
        Button play = Act(row, journey.IsBegun ? $"{slot + 1}.  {words.Beat(journey.Beat)}" : $"{slot + 1}.  New journey", () =>
        {
            settings.Save();
            journeys.Last = slot;
            Begun?.Invoke(slot);
        });
        play.CustomMinimumSize = new Vector2(430, 54);
        play.Alignment = HorizontalAlignment.Left;

        if (slot == journeys.Last)
        {
            play.GrabFocus();
        }

        if (journey.IsBegun)
        {
            play.TooltipText = $"Charms: {charms} of 6";
            Button erase = Act(row, "Erase", () => { });
            erase.CustomMinimumSize = new Vector2(180, 54);
            erase.Pressed += () =>
            {
                if (erasing == slot)
                {
                    journeys.Write(slot, new JourneyRecord());
                    Open(MenuTab.Story);
                    return;
                }

                erasing = slot;
                erase.Text = "Really erase?";
            };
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

    // What the hero looks like: one line for every choice, and under the hair and the outfit one for the color of each of their parts.
    private void Dress(Container page)
    {
        VBoxContainer lines = new();
        lines.AddThemeConstantOverride("separation", 2);
        page.AddChild(lines);
        Appearance look = settings.Look;
        HairStyle hair = wardrobe.Hair(look);
        OutfitStyle outfit = wardrobe.Outfit(look);
        Line(lines, "Body", LookPart.Body, ["Male", "Female"], null, false);
        Line(lines, "Face", LookPart.Face, [.. wardrobe.Faces.Select(face => face.Name)], null, true);
        Line(lines, "Eyes", LookPart.Eyes, wardrobe.EyeColors, true);
        Line(lines, "Skin", LookPart.Skin, wardrobe.Skins, true);
        Line(lines, "Hair and headwear", LookPart.Hair, [.. wardrobe.Hairs.Select(style => style.Name)], null, true);
        Line(lines, "Hair color", LookPart.HairColor, wardrobe.HairColors, true);

        for (int index = 0; index < hair.Parts.Count; index++)
        {
            Line(lines, $"    {hair.Parts[index].Name}", LookPart.HeadFirst + index, wardrobe.Dyes, true);
        }

        Line(lines, "Outfit", LookPart.Outfit, [.. wardrobe.Outfits.Select(style => style.Name)], null, false);

        for (int index = 0; index < outfit.Parts.Count; index++)
        {
            Line(lines, $"    {outfit.Parts[index].Name}", LookPart.OutfitFirst + index, wardrobe.Dyes, false);
        }

        HBoxContainer row = new();
        row.AddThemeConstantOverride("separation", 14);
        page.AddChild(row);
        Act(row, "Surprise me", () => Wear(wardrobe.Shuffle(Random.Shared)));
        Act(row, "Start over", () => Wear(wardrobe.Starter));
        pickers[Math.Clamp(focused, 0, pickers.Count - 1)].GrabFocus();
    }

    private void Line(Container lines, string label, LookPart part, IReadOnlyList<Swatch> colors, bool isOfHead)
        => Line(lines, label, part, [.. colors.Select(color => color.Name)], [.. colors.Select(color => color.Color)], isOfHead);

    private void Line(Container lines, string label, LookPart part, IReadOnlyList<string> names, IReadOnlyList<Color>? colors, bool isOfHead)
    {
        int index = pickers.Count;
        int[] offered = [.. wardrobe.Offered(part)];
        int count = wardrobe.Count(part);
        LookPicker picker = new(ui, label, [.. offered.Select(choice => names[choice])], colors, Math.Max(Array.IndexOf(offered, settings.Look[part] % count), 0));
        picker.FocusEntered += () =>
        {
            focused = index;
            isCloseUp = isOfHead;
        };
        picker.Picked += choice =>
        {
            sounds.Play(SoundKind.MenuMove, -10);
            settings.Look = wardrobe.Pick(settings.Look, part, offered[choice]);

            // Another outfit, or another way to wear the hair, has other parts to give colors to.
            if (part is LookPart.Hair or LookPart.Outfit)
            {
                Open(MenuTab.Hero);
            }
        };
        pickers.Add(picker);
        lines.AddChild(picker);
    }

    private void Wear(Appearance look)
    {
        settings.Look = look;
        Open(MenuTab.Hero);
    }

    // Who the player is: a name, which every match needs.
    private void Who(Container page)
    {
        LineEdit name = Field(page, "Name", settings.Name, NetConfig.MaxName, text => settings.Name = text);
        name.PlaceholderText = "Warden";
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
