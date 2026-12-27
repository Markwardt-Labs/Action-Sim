namespace Markwardt.LingeringSky;

/// <summary>Draws the bubbles that everything in the story is said in: paper in a thick line of the speaker's color, with a bent tail to whoever speaks.</summary>
/// <param name="ui">The colors and fonts.</param>
internal sealed class BubblePainter(IUiKit ui)
{
    private readonly float line = 5;
    private readonly float step = 7;
    private readonly float feather = 1.4f;
    private readonly int bends = 12;
    private readonly Color night = new(0.13f, 0.11f, 0.27f, 0.94f);

    /// <summary>Gets the color of the words in a bubble.</summary>
    /// <param name="shape">How it is drawn.</param>
    /// <returns>The color.</returns>
    public Color Letters(BubbleShape shape)
        => shape == BubbleShape.Thought ? ui.Paper : ui.Ink;

    /// <summary>Makes a color dark and strong enough to be read on paper, and to stand out from what is behind it.</summary>
    /// <param name="color">The color somebody is known by.</param>
    /// <returns>The color their bubbles are drawn in.</returns>
    public Color Accent(Color color)
    {
        color.ToHsv(out float hue, out float saturation, out float value);
        return Color.FromHsv(hue, saturation < 0.08f ? saturation : Math.Clamp(saturation, 0.42f, 0.78f), Math.Clamp(value, 0.36f, 0.6f));
    }

    /// <summary>Draws a bubble without its words.</summary>
    /// <param name="on">What to draw on.</param>
    /// <param name="shape">How it is drawn.</param>
    /// <param name="box">The place of its body, without points and tail.</param>
    /// <param name="tip">Where its tail ends, or null for none.</param>
    /// <param name="accent">The color of its line.</param>
    /// <param name="alpha">How much of it is to be seen.</param>
    /// <param name="clock">The seconds that have passed, which keep a cloud and a shout moving.</param>
    public void Paint(CanvasItem on, BubbleShape shape, Rect2 box, Vector2? tip, Color accent, float alpha, float clock)
    {
        if (alpha <= 0.01f || box.Size.X < 8 || box.Size.Y < 8)
        {
            return;
        }

        Color fill = shape == BubbleShape.Thought ? night : ui.Paper;
        Color low = shape == BubbleShape.Thought ? night.Lerp(accent, 0.25f) : ui.Paper.Lerp(accent.Lightened(0.35f), 0.2f);
        Color rim = shape == BubbleShape.Thought ? accent.Lightened(0.45f) : accent;
        Vector2 fall = new(4, 7);
        Layer(on, shape, new Rect2(box.Position + fall, box.Size), tip + fall, line, 9, ui.Ink, ui.Ink, 0.3f * alpha, clock);
        Layer(on, shape, box, tip, shape == BubbleShape.Thought ? line * 0.6f : line, feather, rim, rim, alpha, clock);
        Layer(on, shape, box, tip, 0, feather, fill, low, alpha, clock);
    }

    /// <summary>Draws the ribbon with the name of whoever speaks, over the edge of a bubble.</summary>
    /// <param name="on">What to draw on.</param>
    /// <param name="box">The place of the bubble.</param>
    /// <param name="name">The name.</param>
    /// <param name="accent">The color.</param>
    /// <param name="alpha">How much of it is to be seen.</param>
    /// <param name="size">The size of its letters.</param>
    public void Name(CanvasItem on, Rect2 box, string name, Color accent, float alpha, int size = 20)
    {
        float wide = ui.Title.GetStringSize(name, HorizontalAlignment.Left, -1, size).X + (size * 1.5f);
        Rect2 ribbon = new(box.Position + new Vector2(22, size * -0.95f), new Vector2(wide, size * 1.62f));
        ui.Slab(on, new Rect2(ribbon.Position + new Vector2(2, 4), ribbon.Size), ui.Ink with { A = 0.35f * alpha }, 0.22f);
        ui.Slab(on, ribbon, accent with { A = alpha }, 0.22f);
        ui.Edge(on, ribbon, ui.Paper with { A = 0.85f * alpha }, 1.6f, 0.22f);
        ui.Write(on, ui.Title, ribbon.Position + new Vector2(size * 0.92f, size * 1.16f), name, size, ui.Paper with { A = alpha }, HorizontalAlignment.Left, -1, 0);
    }

    // The body and the tail in one color. The line around a bubble is the same shape once more, only larger and underneath.
    private void Layer(CanvasItem on, BubbleShape shape, Rect2 box, Vector2? tip, float grown, float soft, Color above, Color below, float alpha, float clock)
    {
        if (tip is { } end)
        {
            if (shape == BubbleShape.Thought)
            {
                Trail(on, box, end, grown, soft, below, alpha, clock);
            }
            else
            {
                Tail(on, shape, box, end, grown, soft, below, alpha);
            }
        }

        Vector2 middle = box.GetCenter();
        Rid canvas = on.GetCanvasItem();
        (Vector2 Place, Vector2 Way)[] rim = Rim(box, shape == BubbleShape.Reply ? box.Size.Y * 0.5f : MathF.Min(box.Size.Y * 0.5f, 38));
        List<Vector2> points = [middle];
        List<Color> colors = [Shade(middle.Y)];
        List<int> corners = [];

        for (int index = 0; index < rim.Length; index++)
        {
            Vector2 edge = rim[index].Place + (rim[index].Way * (Bulge(shape, index, rim.Length, clock) + grown));
            points.Add(edge);
            points.Add(edge + (rim[index].Way * soft));
            colors.Add(Shade(edge.Y));
            colors.Add(Shade(edge.Y) with { A = 0 });
            int here = 1 + (index * 2);
            int next = 1 + ((index + 1) % rim.Length * 2);
            corners.AddRange([0, here, next, here, here + 1, next, next, here + 1, next + 1]);
        }

        RenderingServer.CanvasItemAddTriangleArray(canvas, corners.ToArray(), points.ToArray(), colors.ToArray());

        Color Shade(float height)
        {
            float share = Math.Clamp((height - box.Position.Y) / box.Size.Y, 0, 1);
            Color shade = above.Lerp(below, share * share);
            return shade with { A = shade.A * alpha };
        }
    }

    // How far the edge of a bubble stands out from its box in one place.
    private float Bulge(BubbleShape shape, int index, int count, float clock)
    {
        float around = index / (float)count;

        switch (shape)
        {
            case BubbleShape.Shout:
                int points = Math.Max((int)MathF.Round(count / 7f), 8);
                float saw = Mathf.PosMod(around * points, 1);
                int number = (int)(around * points);
                float tall = 11 + (7 * MathF.Sin(number * 2.4f)) + (1.6f * MathF.Sin((clock * 9) + (number * 1.7f)));
                return 2 + (tall * MathF.Pow(1 - MathF.Abs((saw * 2) - 1), 1.5f));

            case BubbleShape.Thought:
                int puffs = Math.Max((int)MathF.Round(count / 8.5f), 6);
                return 9 * MathF.Abs(MathF.Sin(MathF.PI * around * puffs)) * (0.9f + (0.1f * MathF.Sin((clock * 1.4f) + (around * 19))));

            default:
                // A hand never draws it quite straight.
                return 1.6f * MathF.Sin((MathF.Tau * around * 3) + 0.8f + (clock * 0.7f));
        }
    }

    // Points all around a box with round corners, a few steps apart, each with the way out from there.
    private (Vector2 Place, Vector2 Way)[] Rim(Rect2 box, float radius)
    {
        List<(Vector2, Vector2)> rim = [];
        Vector2 inner = box.Size - (Vector2.One * radius * 2);
        (Vector2 Corner, float Start, Vector2 Along, float Length)[] sides =
        [
            (new Vector2(box.End.X - radius, box.Position.Y + radius), -MathF.PI * 0.5f, Vector2.Down, inner.Y),
            (box.End - (Vector2.One * radius), 0, Vector2.Left, inner.X),
            (new Vector2(box.Position.X + radius, box.End.Y - radius), MathF.PI * 0.5f, Vector2.Up, inner.Y),
            (box.Position + (Vector2.One * radius), MathF.PI, Vector2.Right, inner.X)
        ];

        foreach ((Vector2 corner, float start, Vector2 along, float length) in sides)
        {
            int turns = Math.Max((int)MathF.Ceiling(radius * MathF.PI * 0.5f / step), 2);

            for (int turn = 0; turn < turns; turn++)
            {
                Vector2 way = Vector2.FromAngle(start + (MathF.PI * 0.5f * turn / turns));
                rim.Add((corner + (way * radius), way));
            }

            Vector2 aside = Vector2.FromAngle(start + (MathF.PI * 0.5f));
            int steps = Math.Max((int)MathF.Ceiling(MathF.Max(length, 0) / step), 1);

            for (int index = 0; index < steps; index++)
            {
                rim.Add((corner + (aside * radius) + (along * (MathF.Max(length, 0) * index / steps)), aside));
            }
        }

        return [.. rim];
    }

    // It leaves the edge that is nearest to where it goes, bends a little on the way and ends in a point.
    private void Tail(CanvasItem on, BubbleShape shape, Rect2 box, Vector2 tip, float grown, float soft, Color color, float alpha)
    {
        (Vector2 root, Vector2 way) = Root(box, tip);
        float length = root.DistanceTo(tip);

        if (length < 8)
        {
            return;
        }

        float half = shape == BubbleShape.Reply ? 8 : MathF.Min(17, box.Size.Y * 0.3f);
        Vector2 bend = root + (way * length * 0.55f);
        List<Vector2> points = [];
        List<Color> colors = [];
        List<int> corners = [];
        Color full = color with { A = color.A * alpha };
        Vector2 inside = root - (way * 16);

        for (int index = 0; index <= bends; index++)
        {
            float share = index / (float)bends;
            float rest = 1 - share;
            Vector2 place = (inside * rest * rest) + (bend * 2 * share * rest) + (tip * share * share);
            Vector2 along = (((bend - inside) * rest) + ((tip - bend) * share)).Normalized();
            Vector2 aside = new(-along.Y, along.X);
            float wide = (half * MathF.Pow(rest, 0.85f)) + (grown * (0.35f + (0.65f * rest)));
            points.AddRange([place - (aside * (wide + soft)), place - (aside * wide), place + (aside * wide), place + (aside * (wide + soft))]);
            colors.AddRange([full with { A = 0 }, full, full, full with { A = 0 }]);

            if (index > 0)
            {
                int here = index * 4;

                for (int strip = 0; strip < 3; strip++)
                {
                    corners.AddRange([here - 4 + strip, here - 3 + strip, here + strip, here + strip, here - 3 + strip, here + 1 + strip]);
                }
            }
        }

        RenderingServer.CanvasItemAddTriangleArray(on.GetCanvasItem(), corners.ToArray(), points.ToArray(), colors.ToArray());
    }

    // What is only thought comes up from the head in puffs that grow.
    private void Trail(CanvasItem on, Rect2 box, Vector2 tip, float grown, float soft, Color color, float alpha, float clock)
    {
        (Vector2 root, Vector2 _) = Root(box, tip);

        for (int index = 0; index < 3; index++)
        {
            float share = 0.24f + (index * 0.31f);
            float size = 11 - (index * 3) + grown;
            Vector2 middle = root.Lerp(tip, share) + new Vector2(MathF.Sin((clock * 1.6f) + index) * 2, 0);

            if (root.DistanceTo(tip) < 20)
            {
                return;
            }

            List<Vector2> points = [middle];
            List<Color> colors = [color with { A = color.A * alpha }];
            List<int> corners = [];
            int around = 18;

            for (int corner = 0; corner < around; corner++)
            {
                Vector2 way = Vector2.FromAngle(MathF.Tau * corner / around);
                points.AddRange([middle + (way * size), middle + (way * (size + soft))]);
                colors.AddRange([colors[0], colors[0] with { A = 0 }]);
                int here = 1 + (corner * 2);
                int next = 1 + ((corner + 1) % around * 2);
                corners.AddRange([0, here, next, here, here + 1, next, next, here + 1, next + 1]);
            }

            RenderingServer.CanvasItemAddTriangleArray(on.GetCanvasItem(), corners.ToArray(), points.ToArray(), colors.ToArray());
        }
    }

    // Where a tail leaves the body, away from its round corners, and the way straight out from there.
    private (Vector2 Root, Vector2 Way) Root(Rect2 box, Vector2 tip)
    {
        Vector2 keep = new(MathF.Min(box.Size.X * 0.24f, 60), MathF.Min(box.Size.Y * 0.42f, 40));
        Vector2 near = tip.Clamp(box.Position + keep, box.End - keep);
        Vector2 off = tip - box.GetCenter();
        bool isAside = (MathF.Abs(off.X) - (box.Size.X * 0.5f)) > (MathF.Abs(off.Y) - (box.Size.Y * 0.5f));
        return isAside
            ? (new Vector2(off.X > 0 ? box.End.X : box.Position.X, near.Y), new Vector2(MathF.Sign(off.X), 0))
            : (new Vector2(near.X, off.Y > 0 ? box.End.Y : box.Position.Y), new Vector2(0, MathF.Sign(off.Y)));
    }
}
