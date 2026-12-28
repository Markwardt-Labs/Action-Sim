namespace Markwardt.LingeringSky;

/// <summary>
/// The settings, on the four pages of <see cref="SettingsTab"/>. Whatever is changed shows at once and is kept. It is the same on the
/// title screen and in the menu over a match.
/// </summary>
internal sealed partial class SettingsPanel : VBoxContainer
{
    /// <summary>Builds the panel, closed on its first page.</summary>
    /// <param name="ui">The fonts and colors.</param>
    /// <param name="keys">The input actions.</param>
    /// <param name="settings">What the player has set.</param>
    /// <param name="sounds">Plays the sounds, whose loudness is set here.</param>
    /// <param name="graphics">Draws the picture, which is set here.</param>
    public SettingsPanel(IUiKit ui, IInputBindings keys, ISettingsStore settings, SoundStage sounds, IGraphics graphics)
    {
        this.ui = ui;
        this.keys = keys;
        this.settings = settings;
        this.sounds = sounds;
        this.graphics = graphics;
        AddThemeConstantOverride("separation", 12);
        HBoxContainer head = new();
        head.AddThemeConstantOverride("separation", 10);
        AddChild(head);

        foreach (SettingsTab tab in Enum.GetValues<SettingsTab>())
        {
            Button button = new() { Text = tab.ToString(), ToggleMode = true, CustomMinimumSize = new Vector2(160, 48) };
            button.Pressed += () =>
            {
                sounds.Play(SoundKind.MenuConfirm, -8);
                Open(tab);
            };
            head.AddChild(button);
            tabs.Add(tab, button);
        }

        scroll = new ScrollContainer { CustomMinimumSize = new Vector2(width, height), HorizontalScrollMode = ScrollContainer.ScrollMode.Disabled, FollowFocus = true };
        AddChild(scroll);
        MarginContainer inset = new() { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        inset.AddThemeConstantOverride("margin_right", 18);
        inset.AddThemeConstantOverride("margin_left", 4);
        inset.AddThemeConstantOverride("margin_top", 4);
        inset.AddThemeConstantOverride("margin_bottom", 4);
        scroll.AddChild(inset);
        page = new VBoxContainer();
        page.AddThemeConstantOverride("separation", 8);
        inset.AddChild(page);
        Button restore = new() { Text = "Restore this page", CustomMinimumSize = new Vector2(280, 46), SizeFlagsHorizontal = SizeFlags.ShrinkBegin };
        restore.Pressed += Restore;
        AddChild(restore);
    }

    private readonly IUiKit ui;
    private readonly IInputBindings keys;
    private readonly ISettingsStore settings;
    private readonly SoundStage sounds;
    private readonly IGraphics graphics;
    private readonly FactorySettings factory = new();
    private readonly PictureBook pictures = new();
    private readonly Dictionary<SettingsTab, Button> tabs = [];
    private readonly List<(Button Button, Rebindable What, bool IsPad)> cells = [];
    private readonly ScrollContainer scroll;
    private readonly VBoxContainer page;
    private readonly float width = 690;
    private readonly float height = 444;
    private readonly float label = 290;
    private readonly float field = 360;
    private (StringName Action, bool IsPad, Button Button)? capture;
    private OptionButton? quality;

    /// <summary>The page that is shown.</summary>
    public SettingsTab Tab { get; private set; }

    /// <summary>Whether the next key or button is taken for an action.</summary>
    public bool IsCapturing => capture is not null;

    /// <summary>Shows one of the pages.</summary>
    /// <param name="tab">Which page.</param>
    public void Open(SettingsTab tab)
    {
        Tab = tab;
        capture = null;
        quality = null;
        cells.Clear();

        foreach ((SettingsTab each, Button button) in tabs)
        {
            button.SetPressedNoSignal(each == tab);
        }

        foreach (Node old in page.GetChildren())
        {
            page.RemoveChild(old);
            old.QueueFree();
        }

        switch (tab)
        {
            case SettingsTab.Gameplay:
                Gameplay();
                break;

            case SettingsTab.Video:
                Video();
                break;

            case SettingsTab.Sound:
                Sound();
                break;

            default:
                Controls();
                break;
        }

        scroll.ScrollVertical = 0;

        if (IsVisibleInTree())
        {
            tabs[tab].GrabFocus();
        }
    }

    /// <inheritdoc />
    public override void _Input(InputEvent @event)
    {
        if (capture is not { } wanted || !IsVisibleInTree() || @event is InputEventMouseMotion)
        {
            return;
        }

        // Nothing else gets to see what is pressed while a key is waited for, or the same press would move the cursor or close the menu.
        GetViewport().SetInputAsHandled();

        if (@event is InputEventKey { Pressed: true, PhysicalKeycode: Key.Escape } or InputEventJoypadButton { Pressed: true, ButtonIndex: JoyButton.Back })
        {
            Take(null);
            return;
        }

        bool fits = @event switch
        {
            InputEventKey key => !wanted.IsPad && key.Pressed && !key.Echo,
            InputEventMouseButton click => !wanted.IsPad && click.Pressed,
            InputEventJoypadButton button => wanted.IsPad && button.Pressed,
            InputEventJoypadMotion motion => wanted.IsPad && motion.AxisValue > 0.6f,
            _ => false
        };

        if (fits && keys.CanBind(@event))
        {
            Take(@event);
        }
    }

    /// <inheritdoc />
    public override void _UnhandledInput(InputEvent @event)
    {
        int step = @event.IsActionPressed(keys.PageOn) ? 1 : @event.IsActionPressed(keys.PageBack) ? -1 : 0;

        if (step != 0 && IsVisibleInTree())
        {
            SettingsTab[] all = Enum.GetValues<SettingsTab>();
            sounds.Play(SoundKind.MenuMove, -8);
            Open(all[Mathf.PosMod((int)Tab + step, all.Length)]);
            GetViewport().SetInputAsHandled();
        }
    }

    /// <inheritdoc />
    public override void _Notification(int what)
    {
        // A slider moved with the keys says nothing when it is let go of, so everything is written once more when the panel is left.
        if (what == NotificationVisibilityChanged && !IsVisibleInTree())
        {
            if (capture is not null)
            {
                Take(null);
            }

            settings.Save();
        }
    }

    /// <inheritdoc />
    public override void _ExitTree()
        => settings.Save();

    private void Gameplay()
    {
        Slider("CameraShake", "Camera shake", 0, 1, settings.CameraShake, Percent, value => settings.CameraShake = value);
        Toggle("IsTargetFollowed", "Camera follows the locked target", settings.IsTargetFollowed, value => settings.IsTargetFollowed = value);
        Pick("TextPace", "Talk is written", ["Slowly", "Normally", "Fast", "At once"], (int)settings.TextPace, index => settings.TextPace = (TextPace)index);
        Toggle("HasHints", "Hints in the story", settings.HasHints, value => settings.HasHints = value);
        Toggle("IsDevMode", "Dev mode", settings.IsDevMode, value => settings.IsDevMode = value);
        Note("For testing: the menu of a story you host skips to any part of it.");
    }

    private void Video()
    {
        Section("Display");
        Pick("ScreenMode", "Window", ["In a window", "Borderless fullscreen", "Exclusive fullscreen"], (int)settings.ScreenMode, index =>
        {
            settings.ScreenMode = (ScreenMode)index;
            graphics.ApplyWindow();
            Open(Tab);
            Focus("ScreenMode");
        });
        Vector2I[] sizes = [new(1280, 720), new(1600, 900), new(1920, 1080), new(2560, 1440), new(3840, 2160)];
        OptionButton size = Pick("WindowSize", "Window size", [.. sizes.Select(each => $"{each.X} x {each.Y}")], Array.IndexOf(sizes, settings.WindowSize), index =>
        {
            settings.WindowSize = sizes[index];
            graphics.ApplyWindow();
        });
        size.Disabled = settings.ScreenMode != ScreenMode.Windowed;
        Vector2I screen = DisplayServer.ScreenGetSize();

        for (int index = 0; index < sizes.Length; index++)
        {
            size.SetItemDisabled(index, screen.X > 0 && (sizes[index].X > screen.X || sizes[index].Y > screen.Y));
        }

        Toggle("IsVsync", "Vertical sync", settings.IsVsync, value =>
        {
            settings.IsVsync = value;
            graphics.ApplyWindow();
        });
        int[] limits = [0, 30, 60, 90, 120, 144, 240];
        Pick("FrameLimit", "Frame rate limit", [.. limits.Select(limit => limit == 0 ? "None" : $"{limit} per second")], Array.IndexOf(limits, settings.FrameLimit), index =>
        {
            settings.FrameLimit = limits[index];
            graphics.ApplyWindow();
        });

        Section("Quality");
        Detail[] levels = Enum.GetValues<Detail>();
        quality = Pick("Quality", "Overall", [.. levels.Select(level => level.ToString()), "Custom"], 0, index => Pick(pictures.All[levels[index]]));
        quality.SetItemDisabled(levels.Length, true);
        quality.Selected = (int?)pictures.Name(settings.Graphics) ?? levels.Length;
        GraphicsLevels now = settings.Graphics;
        int[] scales = [50, 67, 75, 85, 100, 125, 150, 200];
        Pick("RenderScale", "Render scale", [.. scales.Select(scale => $"{scale} %")], Array.IndexOf(scales, now.RenderScale), index => Change(levels => levels with { RenderScale = scales[index] }));
        Pick("Smoothing", "Edge smoothing", ["Off", "SMAA", "MSAA 2x", "MSAA 4x", "MSAA 8x"], (int)now.Smoothing, index => Change(levels => levels with { Smoothing = (Smoothing)index }));
        int[] samples = [2, 4, 8, 16];
        Pick("Filtering", "Texture filtering", [.. samples.Select(count => $"{count}x")], Array.IndexOf(samples, now.Filtering), index => Change(levels => levels with { Filtering = samples[index] }));
        Pick("Shadows", "Shadows", [.. levels.Select(level => level.ToString())], (int)now.Shadows, index => Change(levels => levels with { Shadows = (Detail)index }));
        Pick("Contact", "Contact shading", ["Off", "Standard", "Fine"], (int)now.Contact, index => Change(levels => levels with { Contact = (ContactShading)index }));
        Pick("Scenery", "Scenery detail and distance", [.. levels.Select(level => level.ToString())], (int)now.Scenery, index => Change(levels => levels with { Scenery = (Detail)index }));
        Toggle("HasWeather", "Cloud shadows, wind and glitter", now.HasWeather, value => Change(levels => levels with { HasWeather = value }));
        Toggle("HasBloom", "Glow", now.HasBloom, value => Change(levels => levels with { HasBloom = value }));
        Toggle("HasSoftFocus", "Soft background in talks", now.HasSoftFocus, value => Change(levels => levels with { HasSoftFocus = value }));

        Section("View");
        Slider("FieldOfView", "Field of view", 45, 75, settings.FieldOfView, value => $"{value:0}", value => settings.FieldOfView = value, 1);
        Slider("Brightness", "Brightness", 0.7f, 1.3f, settings.Brightness, Percent, value =>
        {
            settings.Brightness = value;
            graphics.Apply(GetViewport());
        });
        Toggle("IsStatsShown", "Show frame rate and connection", settings.IsStatsShown, value => settings.IsStatsShown = value);
    }

    private void Sound()
    {
        Volume("Master", "Everything", settings.Master, value => settings.Master = value);
        Volume("Music", "Music", settings.Music, value => settings.Music = value);
        Volume("Effects", "Sounds", settings.Effects, value => settings.Effects = value);
        Volume("Ambience", "Surroundings", settings.Ambience, value => settings.Ambience = value);
        Volume("Interface", "Menus", settings.Interface, value => settings.Interface = value);
        Volume("Voices", "Voices", settings.Voices, value => settings.Voices = value);
        Toggle("IsQuietInBackground", "Silent while in the background", settings.IsQuietInBackground, value => settings.IsQuietInBackground = value);
    }

    private void Controls()
    {
        Slider("MouseSensitivity", "Mouse camera speed", 0.2f, 3, settings.MouseSensitivity, Percent, value => settings.MouseSensitivity = value);
        Slider("Sensitivity", "Stick camera speed", 0.2f, 3, settings.Sensitivity, Percent, value => settings.Sensitivity = value);
        Toggle("InvertsTurn", "Invert camera turn", settings.InvertsTurn, value => settings.InvertsTurn = value);
        Toggle("InvertsLook", "Invert camera tilt", settings.InvertsLook, value => settings.InvertsLook = value);
        Slider("DeadZone", "Stick dead zone", 0.05f, 0.6f, settings.DeadZone, Percent, value => keys.DeadZone = settings.DeadZone = value);

        Section("Keys and buttons");
        Note("Choose one, then press what it should be on. Escape, or Back on a gamepad, leaves it as it was.");
        HBoxContainer heads = Line("");
        heads.AddChild(Small("Keyboard and mouse", ui.Gold, 180));
        heads.AddChild(Small("Gamepad", ui.Gold, 180));

        foreach (Rebindable rebindable in keys.Rebindables)
        {
            HBoxContainer row = Line(rebindable.What);
            Cell(row, rebindable, false);

            if (rebindable.HasPad)
            {
                Cell(row, rebindable, true);
            }
            else
            {
                row.AddChild(Small("Left stick", ui.Dim, 180));
            }
        }

        Note("Fixed: the camera is on the mouse and the right stick, the menu on Escape and Back, the start of a battle on Enter and Start, the figures on F3.");
        Note("Attack again and again for a combo that ends in a finisher. Guard just before a blow lands to turn it away, then strike back.");
        Fill();
    }

    private void Cell(Container row, Rebindable what, bool isPad)
    {
        Button button = new() { Name = $"{what.Action}_{(isPad ? "pad" : "key")}", CustomMinimumSize = new Vector2(180, 36), ClipText = true };
        button.AddThemeFontSizeOverride("font_size", 18);
        button.Pressed += () =>
        {
            Fill();
            capture = (what.Action, isPad, button);
            button.Text = isPad ? "Press a button" : "Press a key";
        };
        row.AddChild(button);
        cells.Add((button, what, isPad));
    }

    // Writes on every button what its action is on now.
    private void Fill()
    {
        foreach ((Button button, Rebindable what, bool isPad) in cells)
        {
            button.Text = button.TooltipText = keys.Label(what.Action, isPad);
        }
    }

    // Ends the wait for a key, with what was pressed or with nothing.
    private void Take(InputEvent? input)
    {
        if (capture is not { } wanted)
        {
            return;
        }

        capture = null;

        if (input is not null)
        {
            keys.Rebind(wanted.Action, input);
            settings.Bindings = keys.Overrides;
            settings.Save();
            sounds.Play(SoundKind.MenuConfirm, -6);
        }

        Fill();
    }

    private void Restore()
    {
        sounds.Play(SoundKind.MenuConfirm, -6);
        factory.Restore(settings, Tab);

        switch (Tab)
        {
            case SettingsTab.Video:
                graphics.ApplyWindow();
                graphics.Apply(GetViewport());
                break;

            case SettingsTab.Sound:
                sounds.Apply();
                break;

            case SettingsTab.Controls:
                keys.Overrides = settings.Bindings;
                keys.DeadZone = settings.DeadZone;
                break;
        }

        settings.Save();
        Open(Tab);
    }

    // Takes over levels as a whole, and writes the rows anew so that they show them.
    private void Pick(GraphicsLevels levels)
    {
        settings.Graphics = levels;
        graphics.Apply(GetViewport());
        settings.Save();
        int at = scroll.ScrollVertical;
        Open(Tab);
        scroll.ScrollVertical = at;
        Focus("Quality");
    }

    private void Change(Func<GraphicsLevels, GraphicsLevels> change)
    {
        settings.Graphics = change(settings.Graphics);
        graphics.Apply(GetViewport());

        if (quality is not null)
        {
            quality.Selected = (int?)pictures.Name(settings.Graphics) ?? Enum.GetValues<Detail>().Length;
        }
    }

    private void Focus(string name)
    {
        if (page.FindChild(name, true, false) is Control control && control.IsVisibleInTree())
        {
            control.GrabFocus();
        }
    }

    private void Volume(string name, string text, float value, Action<float> changed)
        => Slider(name, text, 0, 1, value, Percent, now =>
        {
            changed(now);
            sounds.Apply();
        });

    private void Slider(string name, string text, float low, float high, float value, Func<float, string> written, Action<float> changed, double step = 0.01)
    {
        HBoxContainer row = Line(text);
        HSlider slider = new() { Name = name, MinValue = low, MaxValue = high, Step = step, Value = value, CustomMinimumSize = new Vector2(field - 80, 36), SizeFlagsVertical = SizeFlags.ShrinkCenter };
        Label shown = Small(written(value), ui.Dim, 70);
        slider.ValueChanged += now =>
        {
            changed((float)now);
            shown.Text = written((float)now);
        };
        slider.DragEnded += _ =>
        {
            settings.Save();
            sounds.Play(SoundKind.MenuMove, -6);
        };
        row.AddChild(slider);
        row.AddChild(shown);
    }

    private void Toggle(string name, string text, bool value, Action<bool> changed)
    {
        CheckButton toggle = new() { Name = name, ButtonPressed = value };
        toggle.Toggled += now =>
        {
            changed(now);
            settings.Save();
            sounds.Play(SoundKind.MenuMove, -6);
        };
        Line(text).AddChild(toggle);
    }

    private OptionButton Pick(string name, string text, IReadOnlyList<string> names, int chosen, Action<int> changed)
    {
        OptionButton pick = new() { Name = name, CustomMinimumSize = new Vector2(field, 42), FitToLongestItem = false };
        pick.AddThemeFontSizeOverride("font_size", 21);

        foreach (string each in names)
        {
            pick.AddItem(each);
        }

        pick.Selected = chosen;
        pick.ItemSelected += index =>
        {
            sounds.Play(SoundKind.MenuMove, -6);
            changed((int)index);
            settings.Save();
        };
        Line(text).AddChild(pick);
        return pick;
    }

    private HBoxContainer Line(string text)
    {
        HBoxContainer row = new();
        row.AddThemeConstantOverride("separation", 10);
        row.AddChild(Small(text, ui.Paper, label));
        page.AddChild(row);
        return row;
    }

    private void Section(string text)
    {
        Label head = new() { Text = text };
        head.AddThemeFontOverride("font", ui.Title);
        head.AddThemeFontSizeOverride("font_size", 24);
        head.AddThemeColorOverride("font_color", ui.Gold);
        page.AddChild(head);
    }

    private void Note(string text)
    {
        Label note = Small(text, ui.Dim, width - 40);
        note.AutowrapMode = TextServer.AutowrapMode.WordSmart;
        page.AddChild(note);
    }

    private Label Small(string text, Color color, float wide)
    {
        Label made = new() { Text = text, CustomMinimumSize = new Vector2(wide, 0) };
        made.AddThemeFontSizeOverride("font_size", 20);
        made.AddThemeColorOverride("font_color", color);
        return made;
    }

    private string Percent(float share)
        => $"{share * 100:0} %";
}
