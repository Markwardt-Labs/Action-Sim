namespace Markwardt.LingeringSky;

/// <summary>A stretch of the story as a lantern on a line: lit once it is behind the party, bright while it is being told, and dark before.</summary>
/// <param name="art">What it is decorated with.</param>
/// <param name="box">Where on the page it is.</param>
/// <param name="name">What the stretch is called.</param>
/// <param name="phase">When it swings, so that no two do so alike.</param>
internal sealed partial class LanternTile(Flourish art, Rect2 box, string name, float phase) : Tile(art, box, name)
{
    private readonly Color flame = new(1, 0.72f, 0.34f);

    /// <inheritdoc />
    protected override void Render(float glow)
    {
        float swing = 0.09f * MathF.Sin((Clock * 1.3f) + phase);
        float flicker = 0.92f + (0.08f * MathF.Sin((Clock * 7) + (phase * 3)));
        DrawSetTransform(new Vector2(Size.X * 0.5f, 0), swing, Vector2.One * (1 + (0.14f * glow)));
        DrawLine(Vector2.Zero, new Vector2(0, 12), Ui.Dim, 2, true);
        Vector2 middle = new(0, 42);

        if (!IsFaint)
        {
            Art.Shine(this, middle, Vector2.One * (IsChosen ? 190 : 112), flame with { A = (IsChosen ? 0.62f : 0.36f) * flicker });
        }

        Ui.Icon(this, IconId.Journey, middle, 68, IsFaint ? new Color(0.36f, 0.36f, 0.56f, 0.75f) : IsChosen ? new Color(1, 0.9f, 0.62f) : new Color(0.98f, 0.72f, 0.42f));

        if (IsChosen)
        {
            float bob = 3 * MathF.Sin(Clock * 3);
            Art.Diamond(this, new Vector2(0, 98 + bob), 7, Ui.Gold);
        }

        if (glow > 0.01f)
        {
            DrawArc(middle, 41, 0, MathF.Tau, 48, Ui.Gold with { A = glow }, 2.5f, true);
        }

        DrawSetTransform(Vector2.Zero);
    }
}
