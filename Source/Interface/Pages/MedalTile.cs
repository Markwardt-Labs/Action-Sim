namespace Markwardt.LingeringSky;

/// <summary>A skill: a round medal that shines once the skill is trained.</summary>
/// <param name="art">What it is decorated with.</param>
/// <param name="box">Where on the page it is.</param>
/// <param name="name">The name of the skill.</param>
internal sealed partial class MedalTile(Flourish art, Rect2 box, string name) : Tile(art, box, name)
{
    /// <inheritdoc />
    protected override void Render(float glow)
    {
        Vector2 middle = new(Size.X * 0.5f, 74);
        float radius = 58 + (4 * glow);

        if (IsChosen || glow > 0.01f)
        {
            Art.Shine(this, middle, Vector2.One * radius * 4.2f, Ui.Gold with { A = MathF.Max(IsChosen ? 0.4f + (0.08f * MathF.Sin(Clock * 2)) : 0, 0.24f * glow) });
        }

        DrawCircle(middle, radius, new Color(0.1f, 0.08f, 0.24f, 0.95f).Lerp(new Color(0.3f, 0.24f, 0.56f), MathF.Max(glow * 0.7f, IsChosen ? 0.6f : 0)), true, -1, true);
        DrawArc(middle, radius, 0, MathF.Tau, 72, (IsChosen ? Ui.Gold : Ui.Dim).Lerp(Ui.Gold, glow) with { A = IsChosen ? 1 : 0.5f + (0.5f * glow) }, IsChosen ? 4 : 2, true);
        DrawArc(middle, radius - 7, 0, MathF.Tau, 72, Ui.Gold with { A = IsChosen ? 0.5f : 0.15f }, 1, true);

        for (int side = 0; side < 4 && IsChosen; side++)
        {
            Art.Diamond(this, middle + (Vector2.Up.Rotated(side * MathF.PI * 0.5f) * (radius + 1)), 7, Ui.Gold);
        }

        Ui.Icon(this, Emblem, middle, 90 + (6 * glow), IsFaint ? new Color(0.6f, 0.6f, 0.8f, 0.5f) : null);
        Ui.Write(this, Ui.Bold, new Vector2(0, 162), Text, 22, IsChosen ? Ui.Gold : IsFaint ? Ui.Dim : Ui.Paper, HorizontalAlignment.Center, Size.X, 5);
    }
}
