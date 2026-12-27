namespace Markwardt.LingeringSky;

/// <summary>The menu over a match or the story. Either is everyone's, so it goes on while the menu is open.</summary>
internal sealed partial class PauseMenu : Control
{
    /// <summary>Builds the menu.</summary>
    /// <param name="ui">The fonts and colors.</param>
    /// <param name="keys">The input actions.</param>
    /// <param name="settings">What the player has set.</param>
    /// <param name="sounds">Plays the sounds.</param>
    /// <param name="graphics">Draws the picture.</param>
    public PauseMenu(IUiKit ui, IInputBindings keys, ISettingsStore settings, SoundStage sounds, IGraphics graphics)
    {
        SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        Theme = ui.Theme;
        Visible = false;
        ColorRect shade = new() { Color = new Color(0.03f, 0.02f, 0.1f, 0.62f) };
        shade.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        AddChild(shade);
        CenterContainer middle = new();
        middle.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        AddChild(middle);
        PanelContainer panel = new();
        middle.AddChild(panel);
        VBoxContainer both = new();
        panel.AddChild(both);
        column = new VBoxContainer();
        column.AddThemeConstantOverride("separation", 14);
        both.AddChild(column);
        Label title = new() { Text = "MENU", HorizontalAlignment = HorizontalAlignment.Center };
        title.AddThemeFontOverride("font", ui.Title);
        title.AddThemeFontSizeOverride("font_size", 44);
        title.AddThemeColorOverride("font_color", ui.Gold);
        column.AddChild(title);
        note = new Label { Text = "The match goes on while this menu is open.", HorizontalAlignment = HorizontalAlignment.Center };
        note.AddThemeColorOverride("font_color", ui.Dim);
        note.AddThemeFontSizeOverride("font_size", 19);
        column.AddChild(note);
        resume = Button("Back to the match", () => Resumed?.Invoke());
        column.AddChild(resume);
        opener = Button("Settings", () => Set(true));
        column.AddChild(opener);
        options = new VBoxContainer { Visible = false };
        options.AddThemeConstantOverride("separation", 12);
        both.AddChild(options);
        panels = new SettingsPanel(ui, keys, settings, sounds, graphics);
        options.AddChild(panels);
        options.AddChild(Button("Back to the menu", () => Set(false)));
        dev = new VBoxContainer { Visible = false };
        dev.AddThemeConstantOverride("separation", 10);
        column.AddChild(dev);
        Label head = new() { Text = "Dev mode: nothing is kept after a skip.", HorizontalAlignment = HorizontalAlignment.Center };
        head.AddThemeColorOverride("font_color", ui.Dim);
        head.AddThemeFontSizeOverride("font_size", 19);
        dev.AddChild(head);
        next = Button("Skip to next part", () => Skipped?.Invoke(told + 1));
        dev.AddChild(next);
        parts = new OptionButton { CustomMinimumSize = new Vector2(380, 46) };

        foreach (StoryBeat beat in Enum.GetValues<StoryBeat>())
        {
            parts.AddItem($"{(int)beat + 1}.  {words.Beat(beat)}");
        }

        dev.AddChild(parts);
        dev.AddChild(Button("Go to that part", () => Skipped?.Invoke((StoryBeat)parts.Selected)));
        stop = Button("End the battle", () => Stopped?.Invoke());
        column.AddChild(stop);
        leave = Button("Leave the match", () => Left?.Invoke());
        column.AddChild(leave);
    }

    private readonly Button resume;
    private readonly Button opener;
    private readonly VBoxContainer column;
    private readonly VBoxContainer options;
    private readonly SettingsPanel panels;
    private readonly Label note;
    private readonly Button leave;
    private readonly Button stop;
    private readonly VBoxContainer dev;
    private readonly Button next;
    private readonly OptionButton parts;
    private readonly StoryWords words = new();
    private StoryBeat told;

    /// <summary>The player wants back into the match.</summary>
    public event Action? Resumed;

    /// <summary>The leader wants the battle to end and everyone to go back to the lobby.</summary>
    public event Action? Stopped;

    /// <summary>The player wants to leave the match.</summary>
    public event Action? Left;

    /// <summary>In dev mode, the player wants the story to jump to the beginning of a part.</summary>
    public event Action<StoryBeat>? Skipped;

    /// <summary>Shows the menu.</summary>
    /// <param name="isStory">Whether it lies over the story rather than over a match.</param>
    /// <param name="canStop">Whether the player may end the battle for everyone.</param>
    /// <param name="isKept">Whether the story is still written down as it goes on.</param>
    /// <param name="skipFrom">The part being told, when the player may skip to another one.</param>
    public void Open(bool isStory, bool canStop = false, bool isKept = true, StoryBeat? skipFrom = null)
    {
        stop.Visible = canStop;
        dev.Visible = skipFrom is not null;
        told = skipFrom ?? default;
        parts.Selected = (int)told;
        next.Disabled = told == StoryBeat.End;
        note.Text = !isStory ? "The match goes on while this menu is open." : $"The story goes on while this menu is open. {(isKept ? "It is kept at every new part." : "Nothing is kept since a part was skipped.")}";
        resume.Text = isStory ? "Back to the story" : "Back to the match";
        leave.Text = isStory ? "Leave the story" : "Leave the match";
        Visible = true;
        column.Visible = true;
        options.Visible = false;
        resume.GrabFocus();
    }

    /// <summary>Goes back from the settings to the menu.</summary>
    /// <returns>Whether the settings were open.</returns>
    public bool Back()
    {
        if (!options.Visible)
        {
            return false;
        }

        Set(false);
        return true;
    }

    private void Set(bool isOpen)
    {
        column.Visible = !isOpen;
        options.Visible = isOpen;

        if (isOpen)
        {
            panels.Open(SettingsTab.Gameplay);
        }
        else
        {
            opener.GrabFocus();
        }
    }

    private Button Button(string text, Action pressed)
    {
        Button button = new() { Text = text, CustomMinimumSize = new Vector2(380, 54) };
        button.Pressed += pressed;
        return button;
    }
}
