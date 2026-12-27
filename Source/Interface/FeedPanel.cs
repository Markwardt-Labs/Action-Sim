namespace Markwardt.LingeringSky;

/// <summary>The last few things that happened in the match, as lines that fade.</summary>
/// <param name="hud">What the display reads from.</param>
internal sealed partial class FeedPanel(HudContext hud) : HudPanel(hud)
{
    private readonly List<(string Text, Color Color, float Age)> lines = [];
    private readonly float life = 7;
    private readonly int most = 6;

    /// <summary>Adds a line.</summary>
    /// <param name="text">What happened.</param>
    /// <param name="color">The color of the line.</param>
    public void Add(string text, Color color)
    {
        lines.Add((text, color, 0));

        if (lines.Count > most)
        {
            lines.RemoveAt(0);
        }
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        for (int index = 0; index < lines.Count; index++)
        {
            (string text, Color color, float age) = lines[index];
            float fade = Math.Clamp((life - age) * 1.5f, 0, 1) * Math.Clamp(age * 6, 0, 1);
            Hud.Ui.Write(this, Hud.Ui.Bold, new Vector2(34 - ((1 - Math.Clamp(age * 6, 0, 1)) * 30), 330 + (index * 30)), text, 21, color with { A = fade }, HorizontalAlignment.Left, -1, 5);
        }
    }

    /// <inheritdoc />
    protected override void Advance(float delta)
    {
        for (int index = lines.Count - 1; index >= 0; index--)
        {
            (string text, Color color, float age) = lines[index];
            lines[index] = (text, color, age + delta);

            if (age + delta > life)
            {
                lines.RemoveAt(index);
            }
        }
    }
}
