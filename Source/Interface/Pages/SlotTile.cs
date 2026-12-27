namespace Markwardt.LingeringSky;

/// <summary>A place on the hero that something is carried in.</summary>
/// <param name="art">What it is decorated with.</param>
/// <param name="box">Where on the page it is.</param>
/// <param name="kind">What belongs there.</param>
internal sealed partial class SlotTile(Flourish art, Rect2 box, string kind) : Tile(art, box, kind)
{
    /// <summary>What is carried there.</summary>
    public string Holds { get; set; } = "";

    /// <inheritdoc />
    protected override void Render(float glow)
    {
        Rect2 plate = new(12 * glow, 0, Size.X - 22, Size.Y);
        Vector2 middle = plate.Position + new Vector2(62, Size.Y * 0.5f);
        Art.Plate(this, plate, glow, IsChosen, false, 0.1f);
        DrawCircle(middle, 36, Ui.Ink with { A = 0.75f }, true, -1, true);
        DrawArc(middle, 36, 0, MathF.Tau, 48, Ui.Gold with { A = 0.45f + (0.55f * glow) }, 2, true);
        Ui.Icon(this, Emblem, middle, 62, IsFaint ? new Color(1, 1, 1, 0.3f) : null);
        Ui.Write(this, Ui.Bold, plate.Position + new Vector2(118, 34), Text.ToUpperInvariant(), 15, Ui.Gold with { A = 0.85f }, outline: 3);
        Ui.Write(this, Ui.Bold, plate.Position + new Vector2(117, 64), Holds, 26, IsFaint ? Ui.Dim : Ui.Paper, HorizontalAlignment.Left, plate.Size.X - 150, 4);

        if (glow > 0.01f || IsChosen)
        {
            Vector2 tip = new(plate.End.X - 18, Size.Y * 0.5f);
            DrawPolyline([tip + new Vector2(-8, -10), tip, tip + new Vector2(-8, 10)], Ui.Gold with { A = MathF.Max(glow, IsChosen ? 0.7f : 0) }, 3, true);
        }
    }
}
