namespace Markwardt.LingeringSky;

/// <summary>Draws the pictures on the signs of the town, which nobody needs to read, and the numbers beside its doors. Both are laid out four by four.</summary>
internal sealed class EmblemBook
{
    private readonly int[] strokes = [0b1110111, 0b0100100, 0b1011101, 0b1101101, 0b0101110, 0b1101011, 0b1111011, 0b0100101, 0b1111111, 0b1101111];
    private readonly (float FromX, float FromY, float ToX, float ToY)[] places = [(-0.28f, -0.54f, 0.28f, -0.54f), (-0.3f, -0.5f, -0.3f, 0), (0.3f, -0.5f, 0.3f, 0), (-0.28f, 0, 0.28f, 0), (-0.3f, 0, -0.32f, 0.5f), (0.3f, 0, 0.28f, 0.5f), (-0.3f, 0.54f, 0.26f, 0.54f)];
    private readonly Weave weave = new(97);
    private readonly Color cream = new(0.95f, 0.9f, 0.74f);
    private readonly Color ink = new(0.22f, 0.2f, 0.28f);
    private readonly Color gold = new(0.93f, 0.68f, 0.28f);
    private readonly Color red = new(0.78f, 0.3f, 0.24f);
    private readonly Color blue = new(0.27f, 0.45f, 0.58f);
    private readonly Color green = new(0.36f, 0.5f, 0.32f);
    private readonly Color crust = new(0.78f, 0.5f, 0.24f);
    private readonly Color brown = new(0.45f, 0.3f, 0.22f);
    private readonly Color white = new(0.98f, 0.96f, 0.9f);

    /// <summary>Draws the pictures of the signs.</summary>
    /// <param name="u">Where across, from zero to one.</param>
    /// <param name="v">Where down, from zero to one.</param>
    /// <returns>What is there.</returns>
    public Touch Emblem(float u, float v)
    {
        (int number, Vector2 at) = Cell(u, v);
        Color ground = (number % 5) switch { 0 => cream, 1 => blue, 2 => new Color(0.86f, 0.78f, 0.56f), 3 => green, _ => new Color(0.72f, 0.4f, 0.3f) };
        Touch board = Touch.In(ground, (0.16f * weave.Deep(u * 40, v * 14, 40, 14)) - (0.1f * at.LengthSquared()));
        return number switch
        {
            0 => Over(Over(Over(board, Oval(at, 0, 0.08f, 0.66f, 0.4f), crust, 0.05f - (at.Y * 0.5f)), MathF.Min(Oval(at, 0, 0.08f, 0.62f, 0.36f), 0.05f - MathF.Abs((at.X * 0.8f) + (at.Y * 0.35f) + 0.28f)), gold, 0.2f), MathF.Min(Oval(at, 0, 0.08f, 0.62f, 0.36f), 0.05f - MathF.Abs((at.X * 0.8f) + (at.Y * 0.35f) - 0.2f)), gold, 0.2f),
            1 => Over(Over(Over(board, Box(at, 0, 0, 0.62f, 0.42f), white, 0.1f), MathF.Min(Box(at, 0, 0, 0.62f, 0.42f), 0.035f - MathF.Abs(MathF.Abs(at.X) - (0.62f - ((at.Y + 0.42f) * 1.3f)))), ink, 0), Oval(at, 0, 0.12f, 0.13f, 0.13f), red, 0.1f),
            2 => Over(Over(Over(Over(board, Ring(at, 0.46f, 0.12f, 0.2f, 0.05f), white, 0), Cup(at), white, 0.14f - (at.X * 0.3f)), Box(at, -0.02f, 0.52f, 0.52f, 0.05f), white, -0.1f), Steam(at), white, 0.1f),
            3 => Over(Over(Over(board, Ring(at, 0, 0.05f, 0.5f, 0.09f), gold, 0.2f * MathF.Sin(MathF.Atan2(at.Y, at.X) * 22)), Ring(at, 0, 0.05f, 0.3f, 0.09f), gold, 0.2f * MathF.Sin(MathF.Atan2(at.Y, at.X) * 15)), Line(at, 0.34f, 0.4f, 0.7f, 0.72f, 0.08f), gold, 0),
            4 => Over(Over(Over(board, Punt(at), brown, 0.2f - (at.Y * 0.8f)), Line(at, -0.1f, 0.3f, 0.36f, -0.7f, 0.035f), gold, 0.1f), Waves(at, 0.5f), white, 0),
            5 => Over(Over(Over(board, Fish(at), white, 0.15f - (at.Y * 0.9f)), Oval(at, -0.42f, -0.05f, 0.05f, 0.05f), ink, 0), 0.03f - MathF.Abs(Oval(at, -0.52f, 0, 0.34f, 0.5f) * 1), blue, 0),
            6 => Over(Over(Over(Over(board, Tub(at), brown, 0.12f * MathF.Sin(at.X * 34)), Box(at, 0, 0.3f, 0.56f, 0.045f), ink, 0.2f), Oval(at, -0.2f, -0.16f, 0.2f, 0.16f), white, 0.1f), MathF.Max(Oval(at, 0.14f, -0.3f, 0.2f, 0.2f), Oval(at, 0.3f, -0.06f, 0.13f, 0.12f)), white, 0),
            7 => Dial(board, at, 0.68f),
            8 => Over(Over(board, Box(at, 0, 0, 0.56f, 0.5f), crust, 0.14f * MathF.Sin(at.Y * 20)), MathF.Min(MathF.Max(0.06f - MathF.Abs(MathF.Abs(at.X) - 0.44f), 0.06f - MathF.Abs(at.X - (at.Y * 0.9f))), Box(at, 0, 0, 0.56f, 0.5f)), brown, 0),
            9 => Over(Over(board, MathF.Min(0.22f + (at.Y * 0.16f) - MathF.Abs(at.X), 0.72f - MathF.Abs(at.Y - 0.1f)), white, -at.X), MathF.Max(Line(at, -0.62f, -0.72f, 0.62f, 0.3f, 0.07f), Line(at, 0.5f, -0.8f, -0.5f, 0.4f, 0.07f)), red, 0.1f),
            10 => Over(Over(Over(board, Oval(at, 0, 0.02f, 0.42f, 0.5f), gold, 0.35f - (0.7f * at.LengthSquared()) + (0.14f * MathF.Sin(at.Y * 26))), Box(at, 0, -0.52f, 0.2f, 0.06f), brown, 0), Box(at, 0, 0.55f, 0.2f, 0.06f), brown, 0),
            11 => Over(Over(Over(Over(board, Line(at, -0.3f, 0.8f, -0.36f, -0.3f, 0.03f), cream, 0), Line(at, 0.06f, 0.8f, 0.06f, -0.5f, 0.03f), cream, 0), Line(at, 0.36f, 0.8f, 0.42f, -0.2f, 0.03f), cream, 0), MathF.Max(MathF.Max(Oval(at, -0.36f, -0.34f, 0.08f, 0.24f), Oval(at, 0.06f, -0.52f, 0.08f, 0.26f)), Oval(at, 0.42f, -0.24f, 0.08f, 0.24f)), brown, 0.1f),
            12 => Over(board, MathF.Max(Box(at, -0.16f, 0, 0.5f, 0.09f), MathF.Min(0.72f - at.X - (MathF.Abs(at.Y) * 1.2f), at.X - 0.24f)), ink, 0.1f),
            13 => Over(Over(Over(board, Waves(at, -0.3f), white, 0.1f), Waves(at, 0.1f), white, 0), Waves(at, 0.5f), white, -0.1f),
            14 => Over(Over(board, MathF.Min(Oval(at, -0.05f, 0, 0.6f, 0.6f), -Oval(at, 0.24f, -0.12f, 0.5f, 0.5f)), gold, 0.2f), MathF.Max(Star(at - new Vector2(0.42f, -0.2f)), Star(at - new Vector2(0.2f, 0.22f))), white, 0.2f),
            _ => Over(Over(Over(board, MathF.Max(Oval(at, 0, 0.24f, 0.42f, 0.4f), Oval(at, 0, -0.16f, 0.24f, 0.34f)), gold, 0.3f - (at.X * 0.7f)), Line(at, 0, -0.44f, 0.1f, -0.74f, 0.05f), brown, 0), Oval(at, 0.28f, -0.6f, 0.2f, 0.09f), green, 0.1f)
        };
    }

    /// <summary>Draws the numbers from zero to nine and, after them, a mat, a slate, a notice, the notice of the fair, a dial and a map.</summary>
    /// <param name="u">Where across, from zero to one.</param>
    /// <param name="v">Where down, from zero to one.</param>
    /// <returns>What is there.</returns>
    public Touch Numeral(float u, float v)
    {
        (int number, Vector2 at) = Cell(u, v);
        float wear = 0.12f * weave.Deep(u * 30, v * 30, 30, 30);
        return number switch
        {
            < 10 => Over(Over(Touch.In(blue, wear), Box(at, 0, 0, 0.86f, 0.86f), white, wear), Digit(number, at), blue, wear),
            10 => Touch.In(MathF.Abs(MathF.Abs(at.X) - 0.72f) < 0.09f || MathF.Abs(MathF.Abs(at.Y) - 0.72f) < 0.09f ? red : crust, (0.3f * MathF.Sin(at.X * 60) * MathF.Sin(at.Y * 40)) + wear),
            11 => Over(Over(Over(Touch.In(new Color(0.25f, 0.28f, 0.33f), wear * 2), Line(at, -0.6f, -0.5f, 0.4f, -0.54f, 0.035f), white, 0), Line(at, -0.6f, -0.1f, 0.6f, -0.14f, 0.035f), white, -0.2f), Line(at, -0.6f, 0.3f, 0.1f, 0.3f, 0.035f), white, 0),
            12 => Over(Over(Over(Touch.In(white, wear), Box(at, 0, -0.4f, 0.5f, 0.05f), ink, 0), Box(at, 0, -0.1f, 0.6f, 0.03f), brown, 0.2f), Box(at, -0.1f, 0.14f, 0.5f, 0.03f), brown, 0.2f),
            13 => Over(Over(Touch.In(new Color(0.96f, 0.82f, 0.5f), wear), MathF.Max(MathF.Max(Oval(at, 0, -0.1f, 0.3f, 0.36f), Oval(at, -0.56f, 0.1f, 0.17f, 0.22f)), Oval(at, 0.56f, 0.1f, 0.17f, 0.22f)), red, 0.3f - at.LengthSquared()), 0.03f - MathF.Abs(at.Y + 0.55f - (0.16f * at.X * at.X)), ink, 0),
            14 => Dial(Touch.In(brown, wear), at, 0.86f),
            _ => Over(Over(Touch.In(cream, wear), 0.05f - MathF.Abs(at.Y - (0.4f * MathF.Sin(at.X * 4))), blue, 0), MathF.Max(Box(at, -0.4f, -0.5f, 0.12f, 0.1f), Box(at, 0.3f, 0.5f, 0.12f, 0.1f)), red, 0)
        };
    }

    private (int Number, Vector2 At) Cell(float u, float v)
    {
        int column = Math.Min((int)(u * 4), 3);
        int row = Math.Min((int)(v * 4), 3);
        return ((row * 4) + column, new Vector2((((u * 4) - column) * 2) - 1, (((v * 4) - row) * 2) - 1));
    }

    // Lays a shape over what is there. A shape is told by how far inside it a place is.
    private Touch Over(Touch below, float inside, Color color, float light)
        => below.Mix(Touch.In(color, light), Math.Clamp((inside / 0.035f) + 0.5f, 0, 1));

    private float Oval(Vector2 at, float x, float y, float wide, float tall)
        => (1 - new Vector2((at.X - x) / wide, (at.Y - y) / tall).Length()) * MathF.Min(wide, tall);

    private float Box(Vector2 at, float x, float y, float wide, float tall)
        => MathF.Min(wide - MathF.Abs(at.X - x), tall - MathF.Abs(at.Y - y));

    private float Ring(Vector2 at, float x, float y, float radius, float girth)
        => girth - MathF.Abs(new Vector2(at.X - x, at.Y - y).Length() - radius);

    private float Line(Vector2 at, float fromX, float fromY, float toX, float toY, float girth)
    {
        Vector2 from = new(fromX, fromY);
        Vector2 way = new Vector2(toX, toY) - from;
        return girth - at.DistanceTo(from + (way * Math.Clamp((at - from).Dot(way) / way.LengthSquared(), 0, 1)));
    }

    private float Cup(Vector2 at)
        => MathF.Min(MathF.Min(at.Y + 0.16f, 0.46f - at.Y), 0.46f - (MathF.Max(at.Y, 0) * MathF.Max(at.Y, 0) * 1.1f) - MathF.Abs(at.X + 0.02f));

    private float Steam(Vector2 at)
        => MathF.Min(MathF.Max(0.04f - MathF.Abs(at.X + 0.18f - (0.08f * MathF.Sin(at.Y * 12))), 0.04f - MathF.Abs(at.X - 0.14f - (0.08f * MathF.Sin((at.Y * 12) + 1)))), 0.2f - MathF.Abs(at.Y + 0.46f));

    private float Punt(Vector2 at)
        => MathF.Min(MathF.Min(at.Y - 0.12f + (at.X * at.X * 0.24f), 0.42f - at.Y), 0.78f - (at.Y * 0.4f) - MathF.Abs(at.X));

    private float Waves(Vector2 at, float y)
        => MathF.Min(0.05f - MathF.Abs(at.Y - y - (0.07f * MathF.Sin(at.X * 11))), 0.84f - MathF.Abs(at.X));

    private float Fish(Vector2 at)
        => MathF.Max(Oval(at, -0.16f, 0, 0.56f, 0.3f), MathF.Min(MathF.Min(at.X - 0.3f, 0.74f - at.X), ((at.X - 0.28f) * 0.9f) - MathF.Abs(at.Y)));

    private float Tub(Vector2 at)
        => MathF.Min(MathF.Min(at.Y, 0.62f - at.Y), 0.66f - (at.Y * 0.24f) - MathF.Abs(at.X));

    private float Star(Vector2 at)
        => 0.05f - (MathF.Abs(at.X * at.Y) * 14) - (at.Length() * 0.2f);

    private Touch Dial(Touch below, Vector2 at, float radius)
    {
        Touch face = Over(Over(below, Oval(at, 0, 0, radius, radius), gold, -at.Y * 0.4f), Oval(at, 0, 0, radius * 0.86f, radius * 0.86f), white, 0.08f - (at.LengthSquared() * 0.2f));
        float hours = MathF.Abs(Mathf.Wrap(MathF.Atan2(at.Y, at.X) * 12 / MathF.Tau, -0.5f, 0.5f)) * at.Length() * 0.52f;
        face = Over(face, MathF.Min(0.03f - hours, 0.07f - MathF.Abs(at.Length() - (radius * 0.72f))), ink, 0);
        return Over(face, MathF.Max(Line(at, 0, 0, 0.26f * radius, -0.36f * radius, 0.045f), Line(at, 0, 0, -0.08f * radius, -0.62f * radius, 0.035f)), ink, 0);
    }

    // Seven strokes make every number, as somebody paints it who has painted many.
    private float Digit(int number, Vector2 at)
    {
        Vector2 leaning = new(at.X + (at.Y * 0.1f), at.Y);
        float inside = -1;

        for (int stroke = 0; stroke < places.Length; stroke++)
        {
            if ((strokes[number] & (1 << stroke)) != 0)
            {
                (float fromX, float fromY, float toX, float toY) = places[stroke];
                inside = MathF.Max(inside, Line(leaning, fromX, fromY, toX, toY, 0.095f));
            }
        }

        return inside;
    }
}
