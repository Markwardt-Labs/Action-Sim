namespace Markwardt.ActionSim;

/// <summary>The menu over a match or the story. Either is everyone's, so it goes on while the menu is open.</summary>
internal sealed partial class PauseMenu : Control
{
    /// <summary>Builds the menu.</summary>
    /// <param name="ui">The fonts and colors.</param>
    /// <param name="keys">The input actions.</param>
    public PauseMenu(IUiKit ui, IInputBindings keys)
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
        VBoxContainer column = new();
        column.AddThemeConstantOverride("separation", 14);
        panel.AddChild(column);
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
        help = new ControlsList(ui, keys) { Visible = false };
        column.AddChild(Button("Controls", () => help.Visible = !help.Visible));
        column.AddChild(help);
        stop = Button("End the battle", () => Stopped?.Invoke());
        column.AddChild(stop);
        leave = Button("Leave the match", () => Left?.Invoke());
        column.AddChild(leave);
    }

    private readonly Button resume;
    private readonly ControlsList help;
    private readonly Label note;
    private readonly Button leave;
    private readonly Button stop;

    /// <summary>The player wants back into the match.</summary>
    public event Action? Resumed;

    /// <summary>The leader wants the battle to end and everyone to go back to the lobby.</summary>
    public event Action? Stopped;

    /// <summary>The player wants to leave the match.</summary>
    public event Action? Left;

    /// <summary>Shows the menu.</summary>
    /// <param name="isStory">Whether it lies over the story rather than over a match.</param>
    /// <param name="canStop">Whether the player may end the battle for everyone.</param>
    public void Open(bool isStory, bool canStop = false)
    {
        stop.Visible = canStop;
        note.Text = isStory ? "The story goes on while this menu is open. It is kept at every new part." : "The match goes on while this menu is open.";
        resume.Text = isStory ? "Back to the story" : "Back to the match";
        leave.Text = isStory ? "Leave the story" : "Leave the match";
        Visible = true;
        help.Visible = false;
        resume.GrabFocus();
    }

    private Button Button(string text, Action pressed)
    {
        Button button = new() { Text = text, CustomMinimumSize = new Vector2(380, 54) };
        button.Pressed += pressed;
        return button;
    }
}
