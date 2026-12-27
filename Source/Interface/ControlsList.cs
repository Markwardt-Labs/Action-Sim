namespace Markwardt.LingeringSky;

/// <summary>A table of what the player can do and the keys and buttons for it.</summary>
internal sealed partial class ControlsList : VBoxContainer
{
    /// <summary>Builds the table.</summary>
    /// <param name="ui">The fonts and colors.</param>
    /// <param name="keys">The input actions.</param>
    public ControlsList(IUiKit ui, IInputBindings keys)
    {
        this.ui = ui;
        this.keys = keys;
        AddThemeConstantOverride("separation", 3);
        Fill();
    }

    private readonly IUiKit ui;
    private readonly IInputBindings keys;
    private string filled = "";

    /// <inheritdoc />
    public override void _Notification(int what)
    {
        // The player may have changed their keys since the table was last looked at.
        if (what == NotificationVisibilityChanged && IsVisibleInTree() && filled != keys.Overrides)
        {
            foreach (Node old in GetChildren())
            {
                RemoveChild(old);
                old.QueueFree();
            }

            Fill();
        }
    }

    private void Fill()
    {
        filled = keys.Overrides;
        Row(ui, "", "Keyboard and mouse", "Gamepad", ui.Gold, 19);

        foreach ((string what, string board, string pad) in keys.Help)
        {
            Row(ui, what, board, pad, ui.Paper, 19);
        }
    }

    private void Row(IUiKit ui, string what, string board, string pad, Color color, int size)
    {
        HBoxContainer row = new();
        row.AddChild(Cell(ui, what, color, size, 400));
        row.AddChild(Cell(ui, board, color, size, 270));
        row.AddChild(Cell(ui, pad, color, size, 190));
        AddChild(row);
    }

    private Label Cell(IUiKit ui, string text, Color color, int size, float width)
    {
        Label cell = new() { Text = text, CustomMinimumSize = new Vector2(width, 0) };
        cell.AddThemeFontOverride("font", ui.Text);
        cell.AddThemeFontSizeOverride("font_size", size);
        cell.AddThemeColorOverride("font_color", color);
        return cell;
    }
}
