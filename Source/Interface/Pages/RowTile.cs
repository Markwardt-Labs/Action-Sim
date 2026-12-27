namespace Markwardt.LingeringSky;

/// <summary>A line of a list.</summary>
/// <param name="art">What it is decorated with.</param>
/// <param name="box">Where on the page it is.</param>
/// <param name="name">What is written on it.</param>
internal sealed partial class RowTile(Flourish art, Rect2 box, string name) : Tile(art, box, name)
{
    /// <summary>What is written at its right end.</summary>
    public string Note { get; set; } = "";

    /// <summary>The size of the letters.</summary>
    public int Letters { get; init; } = 23;

    /// <inheritdoc />
    protected override void Render(float glow)
    {
        Rect2 plate = new(8 * glow, 0, Size.X - 12, Size.Y);
        Art.Plate(this, plate, glow, IsChosen, IsFaint, 0.12f);
        Vector2 middle = plate.Position + new Vector2(14 + (Size.Y * 0.5f), Size.Y * 0.5f);

        if (Emblem == IconId.None)
        {
            Art.Diamond(this, middle, 5, Ui.Gold with { A = 0.5f + (0.5f * glow) });
        }
        else
        {
            Ui.Icon(this, Emblem, middle, Size.Y * 0.86f, IsFaint ? new Color(1, 1, 1, 0.4f) : null);
        }

        float level = (Size.Y * 0.5f) + (Letters * 0.33f);
        Color color = (IsChosen ? Ui.Gold : Ui.Paper).Lerp(Colors.White, glow);
        Ui.Write(this, Ui.Bold, new Vector2(middle.X + (Size.Y * 0.5f) + 10, level), Text, Letters, IsFaint ? Ui.Dim with { A = 0.7f } : color, outline: 4);

        if (Note.Length > 0)
        {
            Ui.Write(this, Ui.Bold, new Vector2(0, level - 1), Note, (int)(Letters * 0.78f), Ui.Gold, HorizontalAlignment.Right, plate.End.X - 16, 3);
        }

        Herald(new Vector2(plate.Position.X + 8, 8));
    }
}
