namespace Markwardt.LingeringSky;

/// <summary>The fonts, the colors and the drawing habits that everything on the screen shares.</summary>
internal interface IUiKit
{
    /// <summary>The font of titles.</summary>
    Font Title { get; }

    /// <summary>The font of text.</summary>
    Font Text { get; }

    /// <summary>The font of what should stand out.</summary>
    Font Bold { get; }

    /// <summary>The look of buttons, fields and panels in the menus.</summary>
    Theme Theme { get; }

    /// <summary>The dark color panels are filled with and letters are outlined in.</summary>
    Color Ink { get; }

    /// <summary>The color of letters.</summary>
    Color Paper { get; }

    /// <summary>The color of what is chosen or matters.</summary>
    Color Gold { get; }

    /// <summary>The color of letters that matter less.</summary>
    Color Dim { get; }

    /// <summary>Fills a slanted box.</summary>
    /// <param name="on">What to draw on.</param>
    /// <param name="box">The box before it is slanted.</param>
    /// <param name="color">The color.</param>
    /// <param name="lean">How far the top is pushed to the right, as a share of the height.</param>
    void Slab(CanvasItem on, Rect2 box, Color color, float lean = 0.28f);

    /// <summary>Draws the outline of a slanted box.</summary>
    /// <param name="on">What to draw on.</param>
    /// <param name="box">The box before it is slanted.</param>
    /// <param name="color">The color.</param>
    /// <param name="width">The width of the line.</param>
    /// <param name="lean">How far the top is pushed to the right, as a share of the height.</param>
    void Edge(CanvasItem on, Rect2 box, Color color, float width = 2, float lean = 0.28f);

    /// <summary>Has the icons painted before anybody looks at one.</summary>
    void Prepare();

    /// <summary>Draws an icon, or nothing yet while it is still being painted.</summary>
    /// <param name="on">What to draw on.</param>
    /// <param name="icon">The icon.</param>
    /// <param name="middle">Where its middle is.</param>
    /// <param name="size">How wide and tall it is.</param>
    /// <param name="tint">What its colors are multiplied by, or null to leave them as they are.</param>
    void Icon(CanvasItem on, IconId icon, Vector2 middle, float size, Color? tint = null);

    /// <summary>Writes outlined text.</summary>
    /// <param name="on">What to draw on.</param>
    /// <param name="font">The font.</param>
    /// <param name="at">Where the baseline starts.</param>
    /// <param name="text">The text.</param>
    /// <param name="size">The size of the letters.</param>
    /// <param name="color">The color.</param>
    /// <param name="align">How the text sits within the width.</param>
    /// <param name="width">The width the text is aligned in, or less than zero for none.</param>
    /// <param name="outline">The width of the outline.</param>
    void Write(CanvasItem on, Font font, Vector2 at, string text, int size, Color color, HorizontalAlignment align = HorizontalAlignment.Left, float width = -1, int outline = 6);
}

/// <inheritdoc cref="IUiKit" />
internal sealed class UiKit : IUiKit
{
    /// <summary>Loads the fonts and builds the theme.</summary>
    public UiKit()
    {
        Title = ResourceLoader.Load<Font>("res://Assets/Interface/Fonts/Cinzel.ttf");
        Text = ResourceLoader.Load<Font>("res://Assets/Interface/Fonts/AlegreyaSans-Medium.ttf");
        Bold = ResourceLoader.Load<Font>("res://Assets/Interface/Fonts/AlegreyaSans-Bold.ttf");
        Theme = Build();
    }

    private readonly IconBook icons = new();

    /// <inheritdoc />
    public Font Title { get; }

    /// <inheritdoc />
    public Font Text { get; }

    /// <inheritdoc />
    public Font Bold { get; }

    /// <inheritdoc />
    public Theme Theme { get; }

    /// <inheritdoc />
    public Color Ink { get; } = new(0.07f, 0.06f, 0.17f);

    /// <inheritdoc />
    public Color Paper { get; } = new(0.98f, 0.96f, 0.9f);

    /// <inheritdoc />
    public Color Gold { get; } = new(1, 0.8f, 0.32f);

    /// <inheritdoc />
    public Color Dim { get; } = new(0.66f, 0.66f, 0.8f);

    /// <inheritdoc />
    public void Slab(CanvasItem on, Rect2 box, Color color, float lean = 0.28f)
    {
        // Drawn as a quad of its own and not as a polygon, which the engine first cuts into triangles: it refuses one, with an error, whose area is lost in the rounding of its coordinates, as that of the sliver left of a nearly empty bar is.
        if (box.Size.X > 0 && box.Size.Y > 0)
        {
            on.DrawPrimitive(Corners(box, lean), [color], []);
        }
    }

    /// <inheritdoc />
    public void Edge(CanvasItem on, Rect2 box, Color color, float width = 2, float lean = 0.28f)
    {
        Vector2[] corners = Corners(box, lean);
        on.DrawPolyline([.. corners, corners[0]], color, width, true);
    }

    /// <inheritdoc />
    public void Prepare()
        => icons.Prepare();

    /// <inheritdoc />
    public void Icon(CanvasItem on, IconId icon, Vector2 middle, float size, Color? tint = null)
    {
        if (icons.Find(icon) is { } picture)
        {
            on.DrawTextureRect(picture, new Rect2(middle - (Vector2.One * size * 0.5f), Vector2.One * size), false, tint);
        }
    }

    /// <inheritdoc />
    public void Write(CanvasItem on, Font font, Vector2 at, string text, int size, Color color, HorizontalAlignment align = HorizontalAlignment.Left, float width = -1, int outline = 6)
    {
        if (outline > 0)
        {
            on.DrawStringOutline(font, at, text, align, width, size, outline, Ink with { A = color.A });
        }

        on.DrawString(font, at, text, align, width, size, color);
    }

    private Vector2[] Corners(Rect2 box, float lean)
    {
        float shift = box.Size.Y * lean;
        return
        [
            new Vector2(box.Position.X + shift, box.Position.Y),
            new Vector2(box.End.X + shift, box.Position.Y),
            new Vector2(box.End.X, box.End.Y),
            new Vector2(box.Position.X, box.End.Y)
        ];
    }

    private Theme Build()
    {
        Theme theme = new() { DefaultFont = Text, DefaultFontSize = 24 };
        Color face = new(0.12f, 0.11f, 0.3f, 0.92f);

        foreach (string kind in new[] { "Button", "OptionButton" })
        {
            theme.SetStylebox("normal", kind, Box(face, Gold with { A = 0.45f }, 2, 0.16f));
            theme.SetStylebox("hover", kind, Box(new Color(0.2f, 0.2f, 0.5f, 0.96f), Gold, 2, 0.16f));
            theme.SetStylebox("focus", kind, Box(new Color(0.22f, 0.22f, 0.56f, 0.2f), Gold, 3, 0.16f));
            theme.SetStylebox("pressed", kind, Box(new Color(0.3f, 0.26f, 0.62f), Paper, 3, 0.16f));
            theme.SetStylebox("disabled", kind, Box(new Color(0.1f, 0.1f, 0.2f, 0.7f), Dim with { A = 0.3f }, 2, 0.16f));
            theme.SetFont("font", kind, Bold);
            theme.SetFontSize("font_size", kind, 26);
            theme.SetColor("font_color", kind, Paper);
            theme.SetColor("font_hover_color", kind, Gold);
            theme.SetColor("font_focus_color", kind, Gold);
            theme.SetColor("font_pressed_color", kind, Colors.White);
            theme.SetColor("font_disabled_color", kind, Dim with { A = 0.6f });
        }

        theme.SetStylebox("panel", "PopupMenu", Box(new Color(0.07f, 0.06f, 0.18f, 0.98f), Gold with { A = 0.7f }, 2, 0, 10));
        theme.SetStylebox("hover", "PopupMenu", Box(new Color(0.24f, 0.22f, 0.56f), Gold, 1, 0, 4));
        theme.SetColor("font_color", "PopupMenu", Paper);
        theme.SetColor("font_hover_color", "PopupMenu", Gold);
        theme.SetStylebox("panel", "PanelContainer", Box(new Color(0.07f, 0.06f, 0.18f, 0.86f), Gold with { A = 0.7f }, 2, 0, 26));
        theme.SetStylebox("panel", "Panel", Box(new Color(0.07f, 0.06f, 0.18f, 0.86f), Gold with { A = 0.7f }, 2, 0, 26));
        theme.SetStylebox("normal", "LineEdit", Box(new Color(0.04f, 0.04f, 0.12f, 0.95f), Dim with { A = 0.6f }, 2, 0, 10));
        theme.SetStylebox("focus", "LineEdit", Box(new Color(0.06f, 0.06f, 0.18f, 0.2f), Gold, 2, 0, 10));
        theme.SetColor("font_color", "LineEdit", Paper);
        theme.SetColor("caret_color", "LineEdit", Gold);
        theme.SetColor("font_color", "Label", Paper);
        theme.SetStylebox("panel", "ItemList", Box(new Color(0.04f, 0.04f, 0.12f, 0.95f), Dim with { A = 0.6f }, 2, 0, 8));
        theme.SetStylebox("focus", "ItemList", Box(new Color(0, 0, 0, 0), Gold, 2, 0, 8));
        theme.SetStylebox("selected", "ItemList", Box(new Color(0.24f, 0.22f, 0.56f), Gold, 1, 0, 4));
        theme.SetStylebox("selected_focus", "ItemList", Box(new Color(0.3f, 0.26f, 0.62f), Gold, 2, 0, 4));
        theme.SetColor("font_color", "ItemList", Paper);
        theme.SetColor("font_selected_color", "ItemList", Gold);
        theme.SetColor("font_color", "CheckButton", Paper);
        theme.SetColor("font_hover_color", "CheckButton", Gold);
        theme.SetColor("font_focus_color", "CheckButton", Gold);
        theme.SetColor("font_pressed_color", "CheckButton", Paper);
        theme.SetStylebox("focus", "CheckButton", Box(new Color(0, 0, 0, 0), Gold, 2, 0, 6));
        theme.SetStylebox("focus", "HSlider", Box(new Color(0, 0, 0, 0), Gold, 2, 0, 4));
        return theme;
    }

    private StyleBoxFlat Box(Color fill, Color border, int width, float skew, int margin = 18)
    {
        StyleBoxFlat box = new()
        {
            BgColor = fill,
            BorderColor = border,
            Skew = new Vector2(skew, 0),
            ContentMarginLeft = margin,
            ContentMarginRight = margin,
            ContentMarginTop = margin * 0.5f,
            ContentMarginBottom = margin * 0.5f,
            AntiAliasing = true
        };
        box.SetBorderWidthAll(width);
        box.SetCornerRadiusAll(6);
        return box;
    }
}

/// <summary>What is put together from the drawing habits of the kit.</summary>
internal static class UiKitExtensions
{
    extension(IUiKit ui)
    {
        /// <summary>Writes a line on a dark plate of its own, for whatever stands over the world itself, where no color of letters can be read on every ground.</summary>
        /// <param name="on">What to draw on.</param>
        /// <param name="font">The font.</param>
        /// <param name="at">Where the baseline starts.</param>
        /// <param name="text">The text.</param>
        /// <param name="size">The size of the letters.</param>
        /// <param name="color">The color, which fades the plate along with the letters.</param>
        /// <param name="align">How the text sits within the width.</param>
        /// <param name="width">The width the text is aligned in, which means nothing for a line that begins at the left.</param>
        public void Plate(CanvasItem on, Font font, Vector2 at, string text, int size, Color color, HorizontalAlignment align = HorizontalAlignment.Left, float width = 0)
        {
            if (text.Length == 0)
            {
                return;
            }

            float length = font.GetStringSize(text, HorizontalAlignment.Left, -1, size).X;
            float left = at.X + (align == HorizontalAlignment.Center ? (width - length) * 0.5f : align == HorizontalAlignment.Right ? width - length : 0);
            ui.Slab(on, new Rect2(left - 14, at.Y - size, length + 24, size * 1.36f), ui.Ink with { A = 0.66f * color.A });
            ui.Write(on, font, new Vector2(left, at.Y), text, size, color, HorizontalAlignment.Left, -1, 3);
        }

        /// <summary>Darkens a band across the picture that fades out to both sides, for the great words in the middle.</summary>
        /// <param name="on">What to draw on.</param>
        /// <param name="middle">Where its middle is from the left.</param>
        /// <param name="reach">How far it goes to either side.</param>
        /// <param name="top">Where it begins from above.</param>
        /// <param name="bottom">Where it ends.</param>
        /// <param name="alpha">How dark it is in the middle.</param>
        public void Band(CanvasItem on, float middle, float reach, float top, float bottom, float alpha)
        {
            Color dark = ui.Ink with { A = alpha };
            Color clear = ui.Ink with { A = 0 };

            foreach (float side in (float[])[-1, 1])
            {
                float far = middle + (side * reach);
                on.DrawPrimitive([new Vector2(middle, top), new Vector2(far, top), new Vector2(far, bottom), new Vector2(middle, bottom)], [dark, clear, clear, dark], []);
            }
        }
    }
}
