namespace Markwardt.ActionSim;

/// <summary>A table of what the player can do and the keys and buttons for it.</summary>
internal sealed partial class ControlsList : VBoxContainer
{
    /// <summary>Builds the table.</summary>
    /// <param name="ui">The fonts and colors.</param>
    /// <param name="keys">The input actions.</param>
    public ControlsList(IUiKit ui, IInputBindings keys)
    {
        AddThemeConstantOverride("separation", 3);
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
