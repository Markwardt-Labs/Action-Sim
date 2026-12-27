namespace Markwardt.LingeringSky;

/// <summary>A compartment of the bag.</summary>
/// <param name="art">What it is decorated with.</param>
/// <param name="box">Where on the page it is.</param>
/// <param name="name">What is in it.</param>
internal sealed partial class CellTile(Flourish art, Rect2 box, string name) : Tile(art, box, name)
{
    /// <summary>How many are in it, or null for something there is only one of.</summary>
    public int? Count { get; set; }

    /// <inheritdoc />
    protected override void Render(float glow)
    {
        Rect2 plate = new Rect2(Vector2.Zero, Size).Grow(4 * glow);
        Vector2 middle = plate.GetCenter();
        Art.Plate(this, plate, glow, IsChosen, IsFaint);

        if (IsFaint)
        {
            Art.Diamond(this, middle, 9, Ui.Dim with { A = 0.25f + (0.3f * glow) });
            Art.Diamond(this, middle, 5, Ui.Ink with { A = 0.8f });
            return;
        }

        Art.Shine(this, middle, Size * 1.05f, Colors.White with { A = 0.12f + (0.1f * glow) });
        Ui.Icon(this, Emblem, middle + new Vector2(3, 5), Size.Y * 0.8f, new Color(0.03f, 0.02f, 0.1f, 0.4f));
        Ui.Icon(this, Emblem, middle, Size.Y * (0.8f + (0.06f * glow)), Count == 0 ? new Color(1, 1, 1, 0.28f) : null);

        if (Count is { } count)
        {
            Ui.Write(this, Ui.Bold, new Vector2(plate.Position.X, plate.End.Y - 9), $"x{count}", 23, count == 0 ? Ui.Dim : Ui.Paper, HorizontalAlignment.Right, plate.Size.X - 10, 7);
        }

        if (IsChosen)
        {
            Vector2 mark = new(plate.End.X - 18, plate.Position.Y + 18);
            DrawCircle(mark, 12, Ui.Gold, true, -1, true);
            DrawPolyline([mark + new Vector2(-6, 0), mark + new Vector2(-1.5f, 5), mark + new Vector2(6, -5)], Ui.Ink, 3, true);
        }

        Herald(plate.Position + new Vector2(14, 14));
    }
}
