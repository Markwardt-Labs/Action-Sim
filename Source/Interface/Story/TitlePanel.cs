namespace Markwardt.LingeringSky;

/// <summary>The large words over the picture: the name of the chapter, of a day, of a place or of a great foe.</summary>
/// <param name="hud">What the panels share.</param>
internal sealed partial class TitlePanel(HudContext hud) : HudPanel(hud)
{
    private readonly StoryWords words = new();
    private readonly float life = 5.2f;
    private TitleId title;
    private int start = -1;
    private float age = 99;

    /// <summary>Gets the words that are shown, or nothing.</summary>
    public string Head => age < life ? words.Title(title).Head : "";

    /// <inheritdoc />
    public override void _Draw()
    {
        if (age >= life || title == TitleId.None)
        {
            return;
        }

        IUiKit ui = Hud.Ui;
        (string head, string line) = words.Title(title);
        float fade = Math.Clamp(age * 1.3f, 0, 1) * Math.Clamp((life - age) * 1.1f, 0, 1);
        float middle = Size.Y * (title == TitleId.Magpie ? 0.74f : 0.4f);
        float drift = age * 3;
        int size = title is TitleId.Chapter or TitleId.End ? 84 : 62;
        ui.Write(this, ui.Title, new Vector2(0, middle - drift), head, size, ui.Paper with { A = fade }, HorizontalAlignment.Center, Size.X, 10);
        float half = MathF.Min(320, age * 260);
        Vector2 center = new(Size.X * 0.5f, middle + 26);
        DrawLine(center - new Vector2(half, 0), center - new Vector2(14, 0), ui.Gold with { A = 0.8f * fade }, 2, true);
        DrawLine(center + new Vector2(14, 0), center + new Vector2(half, 0), ui.Gold with { A = 0.8f * fade }, 2, true);
        DrawColoredPolygon([center + new Vector2(-7, 0), center + new Vector2(0, -7), center + new Vector2(7, 0), center + new Vector2(0, 7)], ui.Gold with { A = fade });
        ui.Write(this, ui.Text, new Vector2(0, middle + 66 + (drift * 0.5f)), line, 29, ui.Paper with { A = fade * 0.92f }, HorizontalAlignment.Center, Size.X, 6);
    }

    /// <inheritdoc />
    protected override void Advance(float delta)
    {
        age += delta;

        if (Hud.World.Story is { Title: not TitleId.None } story && story.TitleStart != start)
        {
            title = story.Title;
            start = story.TitleStart;

            // Whoever joins late is not shown what the others saw long ago.
            age = MathF.Max(0, (float)(Hud.World.Tick - start) * SimTime.Delta);
        }
    }
}
