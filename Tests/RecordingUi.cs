namespace Markwardt.LingeringSky;

/// <summary>The real fonts and colors, which also keep what was written with them, so that a test can read the display.</summary>
/// <param name="real">What does the drawing.</param>
internal sealed class RecordingUi(IUiKit real) : IUiKit
{
    /// <summary>Everything written since the list was last cleared.</summary>
    public List<string> Written { get; } = [];

    /// <summary>Is told of every box that is filled and of what it is drawn on, while a test wants to know.</summary>
    public Action<CanvasItem, Rect2>? Filling { get; set; }

    /// <inheritdoc />
    public Font Title => real.Title;

    /// <inheritdoc />
    public Font Text => real.Text;

    /// <inheritdoc />
    public Font Bold => real.Bold;

    /// <inheritdoc />
    public Theme Theme => real.Theme;

    /// <inheritdoc />
    public Color Ink => real.Ink;

    /// <inheritdoc />
    public Color Paper => real.Paper;

    /// <inheritdoc />
    public Color Gold => real.Gold;

    /// <inheritdoc />
    public Color Dim => real.Dim;

    /// <inheritdoc />
    public void Slab(CanvasItem on, Rect2 box, Color color, float lean = 0.28f)
    {
        Filling?.Invoke(on, box);
        real.Slab(on, box, color, lean);
    }

    /// <inheritdoc />
    public void Edge(CanvasItem on, Rect2 box, Color color, float width = 2, float lean = 0.28f)
        => real.Edge(on, box, color, width, lean);

    /// <inheritdoc />
    public void Prepare()
        => real.Prepare();

    /// <inheritdoc />
    public void Icon(CanvasItem on, IconId icon, Vector2 middle, float size, Color? tint = null)
        => real.Icon(on, icon, middle, size, tint);

    /// <inheritdoc />
    public void Write(CanvasItem on, Font font, Vector2 at, string text, int size, Color color, HorizontalAlignment align = HorizontalAlignment.Left, float width = -1, int outline = 6)
    {
        Written.Add(text);
        real.Write(on, font, at, text, size, color, align, width, outline);
    }
}
