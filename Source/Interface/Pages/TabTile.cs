namespace Markwardt.LingeringSky;

/// <summary>The tab of a page. It is chosen with keys of its own or the mouse, so the cursor never rests on it.</summary>
internal sealed partial class TabTile : Tile
{
    /// <summary>Builds the tab.</summary>
    /// <param name="art">What it is decorated with.</param>
    /// <param name="box">Where it is.</param>
    /// <param name="name">The name of the page.</param>
    public TabTile(Flourish art, Rect2 box, string name)
        : base(art, box, name)
        => FocusMode = FocusModeEnum.None;

    private float open = -1;

    /// <inheritdoc />
    protected override void Render(float glow)
    {
        float goal = IsChosen ? 1 : 0;
        open = open < 0 ? goal : Mathf.Lerp(open, goal, 0.25f);
        float hover = IsHovered() && !IsChosen ? 1 : 0;
        Rect2 plate = new(0, 6 - (4 * open), Size.X - 14, Size.Y - 12 + (6 * open));

        if (open > 0.02f)
        {
            Art.Shine(this, plate.GetCenter() + new Vector2(7, 6), plate.Size * new Vector2(1.7f, 2.6f), Ui.Gold with { A = 0.3f * open });
        }

        Color rest = new(0.1f, 0.09f, 0.24f, 0.72f);
        Art.Fade(this, plate, rest.Lerp(new Color(1, 0.86f, 0.5f), open), rest.Lerp(new Color(0.93f, 0.62f, 0.24f), open), 0.24f);
        Ui.Edge(this, plate, Ui.Dim.Lerp(Ui.Gold, MathF.Max(open, hover)) with { A = 0.35f + (0.65f * MathF.Max(open, hover)) }, 1.5f + open, 0.24f);
        Color ink = Ui.Paper.Lerp(Ui.Gold, hover).Lerp(Ui.Ink, open);
        float level = plate.GetCenter().Y;
        float wide = Ui.Title.GetStringSize(Text, HorizontalAlignment.Left, -1, 20).X;
        float left = plate.GetCenter().X + 6 - ((wide + 40) * 0.5f);
        Ui.Icon(this, Emblem, new Vector2(left + 15, level), 32, Colors.White.Lerp(new Color(0.24f, 0.18f, 0.42f), open));
        Ui.Write(this, Ui.Title, new Vector2(left + 40, level + 7), Text, 20, ink, outline: open > 0.5f ? 0 : 4);
        Herald(new Vector2(plate.End.X, plate.Position.Y + 6));
    }
}
