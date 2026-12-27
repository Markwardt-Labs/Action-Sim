namespace Markwardt.LingeringSky;

/// <summary>What the pages of the hero are decorated with: plates, headings, bars, light and pictures of keys.</summary>
/// <param name="ui">The fonts and colors.</param>
/// <param name="keys">Knows what is written on the buttons.</param>
internal sealed class Flourish(IUiKit ui, IInputBindings keys)
{
    private readonly Color deep = new(0.05f, 0.045f, 0.15f, 0.9f);
    private readonly Color night = new(0.12f, 0.1f, 0.29f, 0.8f);
    private readonly Color lit = new(0.36f, 0.31f, 0.7f, 0.95f);
    private readonly Dictionary<(string Text, int Size, float Width, bool IsPad), KeyedText> texts = [];
    private readonly GradientTexture2D light = new()
    {
        Width = 128,
        Height = 128,
        Fill = GradientTexture2D.FillEnum.Radial,
        FillFrom = new Vector2(0.5f, 0.5f),
        FillTo = new Vector2(1, 0.5f),
        Gradient = new Gradient { Colors = [Colors.White, new Color(1, 1, 1, 0.42f), new Color(1, 1, 1, 0.1f), new Color(1, 1, 1, 0)], Offsets = [0, 0.3f, 0.65f, 1] }
    };

    /// <summary>The fonts and colors.</summary>
    public IUiKit Ui => ui;

    /// <summary>The color of what is better than before.</summary>
    public Color Better { get; } = new(0.56f, 0.95f, 0.6f);

    /// <summary>The color of what is worse than before.</summary>
    public Color Worse { get; } = new(1, 0.52f, 0.48f);

    /// <summary>Fills a slanted box from one color to another.</summary>
    /// <param name="on">What to draw on.</param>
    /// <param name="box">The box before it is slanted.</param>
    /// <param name="left">The color at its left end.</param>
    /// <param name="right">The color at its right end.</param>
    /// <param name="lean">How far the top is pushed to the right, as a share of the height.</param>
    public void Fade(CanvasItem on, Rect2 box, Color left, Color right, float lean = 0)
    {
        if (box.Size.X > 0 && box.Size.Y > 0)
        {
            float shift = box.Size.Y * lean;
            on.DrawPrimitive([box.Position + new Vector2(shift, 0), new Vector2(box.End.X + shift, box.Position.Y), box.End, new Vector2(box.Position.X, box.End.Y)], [left, right, right, left], []);
        }
    }

    /// <summary>Lets a place shine softly.</summary>
    /// <param name="on">What to draw on.</param>
    /// <param name="middle">Its middle.</param>
    /// <param name="size">How wide and tall the light is.</param>
    /// <param name="color">Its color.</param>
    public void Shine(CanvasItem on, Vector2 middle, Vector2 size, Color color)
        => on.DrawTextureRect(light, new Rect2(middle - (size * 0.5f), size), false, color);

    /// <summary>Draws the plate that a part of a page lies on.</summary>
    /// <param name="on">What to draw on.</param>
    /// <param name="box">Where.</param>
    public void Panel(CanvasItem on, Rect2 box)
    {
        ui.Slab(on, new Rect2(box.Position + new Vector2(6, 8), box.Size), ui.Ink with { A = 0.3f }, 0);
        on.DrawPrimitive([box.Position, new Vector2(box.End.X, box.Position.Y), box.End, new Vector2(box.Position.X, box.End.Y)], [night, night, deep, deep], []);
        ui.Edge(on, box, ui.Gold with { A = 0.34f }, 1.5f, 0);
        ui.Edge(on, box.Grow(-6), ui.Gold with { A = 0.13f }, 1, 0);

        foreach ((Vector2 corner, Vector2 inward) in new[] { (box.Position, Vector2.One), (new Vector2(box.End.X, box.Position.Y), new Vector2(-1, 1)), (box.End, -Vector2.One), (new Vector2(box.Position.X, box.End.Y), new Vector2(1, -1)) })
        {
            on.DrawPolyline([corner + new Vector2(inward.X * 26, 0), corner, corner + new Vector2(0, inward.Y * 26)], ui.Gold, 3, true);
            Diamond(on, corner + (inward * 6), 4, ui.Gold);
        }
    }

    /// <summary>Writes a heading with a line that runs out beside it.</summary>
    /// <param name="on">What to draw on.</param>
    /// <param name="at">Where its baseline starts.</param>
    /// <param name="text">The heading.</param>
    /// <param name="width">How far the line reaches.</param>
    /// <param name="size">The size of the letters.</param>
    public void Heading(CanvasItem on, Vector2 at, string text, float width, int size = 21)
    {
        ui.Write(on, ui.Title, at, text, size, ui.Gold, outline: 4);
        float start = at.X + ui.Title.GetStringSize(text, HorizontalAlignment.Left, -1, size).X + 18;
        float level = at.Y - (size * 0.33f);

        if (start < at.X + width - 20)
        {
            Diamond(on, new Vector2(start, level), 4, ui.Gold);
            Fade(on, new Rect2(start + 9, level - 1, at.X + width - start - 9, 2), ui.Gold with { A = 0.6f }, ui.Gold with { A = 0 });
        }
    }

    /// <summary>Draws what a thing that can be chosen lies on.</summary>
    /// <param name="on">What to draw on.</param>
    /// <param name="box">Where.</param>
    /// <param name="glow">How far the cursor has come to rest on it, from zero to one.</param>
    /// <param name="isChosen">Whether it is in use.</param>
    /// <param name="isFaint">Whether there is nothing in it.</param>
    /// <param name="lean">How far the top is pushed to the right, as a share of the height.</param>
    public void Plate(CanvasItem on, Rect2 box, float glow, bool isChosen, bool isFaint, float lean = 0)
    {
        float strength = isFaint ? 0.4f : 1;
        Color left = night.Lerp(isChosen ? new Color(0.44f, 0.31f, 0.2f, 0.92f) : night, 0.75f).Lerp(lit, glow);
        Color right = deep.Lerp(new Color(0.2f, 0.17f, 0.46f, 0.92f), glow);

        if (glow > 0.01f)
        {
            Shine(on, box.GetCenter(), box.Size + new Vector2(110, 90), ui.Gold with { A = 0.2f * glow });
        }

        Fade(on, box, left with { A = left.A * strength }, right with { A = right.A * strength }, lean);
        ui.Edge(on, box, (isChosen || glow > 0.01f ? ui.Gold : ui.Dim) with { A = Mathf.Lerp(isChosen ? 0.75f : 0.3f * strength, 1, glow) }, Mathf.Lerp(1.5f, 2.5f, glow), lean);
    }

    /// <summary>Draws the picture of a key and what it does.</summary>
    /// <param name="on">What to draw on.</param>
    /// <param name="at">The middle of its left end.</param>
    /// <param name="token">What the key does, as the bindings know it.</param>
    /// <param name="text">What to write beside it, or nothing.</param>
    /// <param name="alpha">How well it can be seen.</param>
    /// <returns>How wide both are.</returns>
    public float Key(CanvasItem on, Vector2 at, string token, string text = "", float alpha = 1)
    {
        string cap = keys.Cap(token);
        float wide = MathF.Max(ui.Bold.GetStringSize(cap, HorizontalAlignment.Left, -1, 17).X + 16, 30);
        Rect2 box = new(at.X, at.Y - 14, wide, 28);
        on.DrawRect(new Rect2(box.Position + new Vector2(0, 3), box.Size), ui.Dim with { A = 0.75f * alpha });
        on.DrawRect(box, ui.Paper with { A = 0.96f * alpha });
        ui.Write(on, ui.Bold, new Vector2(box.Position.X, at.Y + 6), cap, 17, ui.Ink with { A = alpha }, HorizontalAlignment.Center, wide, 0);

        if (text.Length == 0)
        {
            return wide;
        }

        ui.Write(on, ui.Text, new Vector2(box.End.X + 10, at.Y + 6), text, 19, ui.Paper with { A = 0.92f * alpha }, outline: 4);
        return wide + 10 + ui.Text.GetStringSize(text, HorizontalAlignment.Left, -1, 19).X;
    }

    /// <summary>Draws a bar that is filled in part.</summary>
    /// <param name="on">What to draw on.</param>
    /// <param name="box">Where.</param>
    /// <param name="share">How much of it is filled, from zero to one.</param>
    /// <param name="color">The color of what is filled.</param>
    /// <param name="other">Up to where it would be filled otherwise, or null for nothing to compare with.</param>
    public void Bar(CanvasItem on, Rect2 box, float share, Color color, float? other = null)
    {
        share = Math.Clamp(share, 0, 1);
        float then = Math.Clamp(other ?? share, 0, 1);
        ui.Slab(on, box, ui.Ink with { A = 0.85f });

        if (then > share)
        {
            ui.Slab(on, box with { Size = new Vector2(box.Size.X * then, box.Size.Y) }, Better);
        }

        Fade(on, box with { Size = new Vector2(box.Size.X * share, box.Size.Y) }, color.Darkened(0.25f), color.Lightened(0.15f), 0.28f);

        if (then < share)
        {
            ui.Slab(on, new Rect2(box.Position.X + (box.Size.X * then), box.Position.Y, box.Size.X * (share - then), box.Size.Y), Worse);
        }

        ui.Edge(on, box, ui.Paper with { A = 0.35f }, 1);
    }

    /// <summary>Writes a text that is broken into lines, in which words in braces stand for buttons.</summary>
    /// <param name="on">What to draw on.</param>
    /// <param name="at">Where the baseline of its first line starts.</param>
    /// <param name="text">The text.</param>
    /// <param name="size">The size of the letters.</param>
    /// <param name="width">How wide a line may be.</param>
    /// <param name="color">The color.</param>
    /// <param name="isCentered">Whether each line sits in the middle of that width.</param>
    /// <returns>Where the baseline of a line below it would be.</returns>
    public float Write(CanvasItem on, Vector2 at, string text, int size, float width, Color color, bool isCentered = false)
    {
        (string, int, float, bool) key = (text, size, width, keys.IsPad);

        if (!texts.TryGetValue(key, out KeyedText? laid))
        {
            laid = new KeyedText(ui, keys, text, size, width);
            texts.Add(key, laid);
        }

        laid.Draw(on, at, color, isCentered ? width : null);
        return at.Y + laid.Height;
    }

    /// <summary>Draws the plate that tells of one thing: its icon in a turning light, its name, and what there is to say about it.</summary>
    /// <param name="on">What to draw on.</param>
    /// <param name="box">Where.</param>
    /// <param name="icon">The icon.</param>
    /// <param name="name">What it is called.</param>
    /// <param name="kind">What kind of thing it is.</param>
    /// <param name="text">What there is to say.</param>
    /// <param name="use">What it does, or nothing.</param>
    /// <param name="clock">The time in seconds.</param>
    public void Tell(CanvasItem on, Rect2 box, IconId icon, string name, string kind, string text, string use, float clock)
    {
        Panel(on, box);
        float middle = box.GetCenter().X;
        Exhibit(on, icon, new Vector2(middle, box.Position.Y + 196), 204, clock, ui.Gold);
        float top = box.Position.Y + 390;
        ui.Write(on, ui.Title, new Vector2(box.Position.X, top), name, 33, ui.Paper, HorizontalAlignment.Center, box.Size.X, 6);
        ui.Write(on, ui.Bold, new Vector2(box.Position.X, top + 30), kind.ToUpperInvariant(), 16, ui.Gold, HorizontalAlignment.Center, box.Size.X, 3);
        Diamond(on, new Vector2(middle, top + 52), 4, ui.Gold);
        Fade(on, new Rect2(middle - 190, top + 51, 180, 2), ui.Gold with { A = 0 }, ui.Gold with { A = 0.7f });
        Fade(on, new Rect2(middle + 10, top + 51, 180, 2), ui.Gold with { A = 0.7f }, ui.Gold with { A = 0 });
        float below = Write(on, new Vector2(box.Position.X + 44, top + 88), text, 24, box.Size.X - 88, ui.Paper, true);

        if (use.Length > 0)
        {
            Write(on, new Vector2(box.Position.X + 44, below + 12), use, 24, box.Size.X - 88, Better, true);
        }
    }

    /// <summary>Draws a small diamond.</summary>
    /// <param name="on">What to draw on.</param>
    /// <param name="middle">Its middle.</param>
    /// <param name="size">How far its corners are from there.</param>
    /// <param name="color">Its color.</param>
    public void Diamond(CanvasItem on, Vector2 middle, float size, Color color)
        => on.DrawPrimitive([middle + new Vector2(0, -size), middle + new Vector2(size, 0), middle + new Vector2(0, size), middle + new Vector2(-size, 0)], [color], []);

    /// <summary>Draws an icon with the light it stands in.</summary>
    /// <param name="on">What to draw on.</param>
    /// <param name="icon">The icon.</param>
    /// <param name="middle">Its middle.</param>
    /// <param name="size">How large it is.</param>
    /// <param name="clock">The time in seconds, by which the light turns.</param>
    /// <param name="color">The color of the light.</param>
    public void Exhibit(CanvasItem on, IconId icon, Vector2 middle, float size, float clock, Color color)
    {
        Shine(on, middle, Vector2.One * size * 2.1f, color with { A = 0.34f });

        for (int ray = 0; ray < 12; ray++)
        {
            Vector2 way = Vector2.Right.Rotated((clock * 0.12f) + (ray * MathF.Tau / 12));
            float reach = size * (ray % 2 == 0 ? 0.92f : 0.74f);
            Color none = color with { A = 0 };
            on.DrawPrimitive([middle + (way * size * 0.3f), middle + (way.Rotated(0.1f) * reach), middle + (way.Rotated(-0.1f) * reach)], [color with { A = 0.2f }, none, none], []);
        }

        on.DrawArc(middle, size * 0.62f, 0, MathF.Tau, 72, color with { A = 0.5f }, 1.5f, true);
        on.DrawArc(middle, size * 0.66f, clock * 0.2f, (clock * 0.2f) + 1.4f, 24, color, 3, true);
        on.DrawArc(middle, size * 0.66f, (clock * 0.2f) + MathF.PI, (clock * 0.2f) + MathF.PI + 1.4f, 24, color, 3, true);
        ui.Icon(on, icon, middle + new Vector2(4, 8), size, new Color(0.04f, 0.02f, 0.12f, 0.45f));
        ui.Icon(on, icon, middle + new Vector2(0, 3 * MathF.Sin(clock * 1.6f)), size);
    }
}
