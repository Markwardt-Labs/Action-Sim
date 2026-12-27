namespace Markwardt.LingeringSky;

/// <summary>
/// Paints an icon in code, shape over shape. Every shape is rounded at its edge and lit from the upper left, with a warm light side, a shade that deepens its color and a dark line around it, so that all icons are of one hand. It needs nothing of the engine but its math.
/// </summary>
/// <param name="size">How many pixels wide and tall the icon is, which is a power of two.</param>
internal sealed class IconPainter(int size)
{
    private readonly Vector4[] pixels = new Vector4[size * size];
    private readonly Grain grain = new();
    private readonly Vector2 toLight = new Vector2(-0.52f, -0.85f).Normalized();
    private readonly Color ink = new(0.09f, 0.07f, 0.19f);
    private Transform2D frame = Transform2D.Identity;
    private Transform2D back = Transform2D.Identity;
    private float scale = 1;

    /// <summary>Turns, moves and sizes whatever is painted from here on.</summary>
    /// <param name="angle">How far it is turned, in degrees.</param>
    /// <param name="x">How far it is moved across.</param>
    /// <param name="y">How far it is moved down.</param>
    /// <param name="by">How much larger it is.</param>
    public void Place(float angle, float x = 0, float y = 0, float by = 1)
    {
        frame = new Transform2D(Mathf.DegToRad(angle), Vector2.One * by, 0, new Vector2(x, y));
        back = frame.AffineInverse();
        scale = by;
    }

    /// <summary>Paints a shape.</summary>
    /// <param name="shape">The shape.</param>
    /// <param name="color">Its color.</param>
    /// <param name="round">How far in from its edge it is rounded.</param>
    /// <param name="gloss">How brightly it shines where the light falls on it.</param>
    /// <param name="line">How wide the dark line around it is.</param>
    /// <param name="dye">Gets the color of a place, or null for the same one everywhere.</param>
    public void Paint(IconShape shape, Color color, float round = 0.16f, float gloss = 0, float line = 0.035f, Func<Vector2, Color>? dye = null)
    {
        float pixel = 2f / size;
        Rect2 reach = (frame * shape.Reach).Grow(line + (pixel * 2));
        int left = Math.Clamp(Pixel(reach.Position.X), 1, size - 2);
        int right = Math.Clamp(Pixel(reach.End.X), 1, size - 2);
        int top = Math.Clamp(Pixel(reach.Position.Y), 1, size - 2);
        int bottom = Math.Clamp(Pixel(reach.End.Y), 1, size - 2);
        int wide = right - left + 3;
        float[] depths = new float[wide * (bottom - top + 3)];

        for (int row = top - 1; row <= bottom + 1; row++)
        {
            for (int column = left - 1; column <= right + 1; column++)
            {
                depths[((row - top + 1) * wide) + column - left + 1] = shape.Depth(back * At(column, row)) * scale;
            }
        }

        for (int row = top; row <= bottom; row++)
        {
            for (int column = left; column <= right; column++)
            {
                int spot = ((row - top + 1) * wide) + column - left + 1;
                float depth = depths[spot];
                float outer = Math.Clamp(((depth + line) / pixel) + 0.5f, 0, 1);

                if (outer <= 0)
                {
                    continue;
                }

                Vector2 place = At(column, row);

                if (line > 0)
                {
                    Lay(row, column, ink.Lerp(Deepen(color, 1), 0.3f), outer * color.A);
                }

                float cover = Math.Clamp((depth / pixel) + 0.5f, 0, 1);

                if (cover > 0)
                {
                    Vector2 rise = new Vector2(depths[spot + 1] - depths[spot - 1], depths[spot + wide] - depths[spot - wide]) / (pixel * 2);
                    float slope = round > 0 ? 1 - Math.Clamp(depth / round, 0, 1) : 0;
                    float light = (-rise).Dot(toLight) * slope;
                    float fall = (place.Y - reach.Position.Y) / MathF.Max(reach.Size.Y, 0.01f);
                    float uneven = grain.At(place.X * 7, place.Y * 7) + (0.6f * grain.At((place.X * 3) + 40, place.Y * 19));
                    Color painted = Tone(dye?.Invoke(back * place) ?? color, (light * 0.62f) + (0.12f * (0.5f - fall)) + (0.035f * uneven));
                    float shine = gloss * Mathf.SmoothStep(0.5f, 0.86f, light) * (1 - Mathf.SmoothStep(0.86f, 1, slope));
                    Lay(row, column, painted.Lerp(Colors.White, shine), cover * color.A);
                }
            }
        }
    }

    /// <summary>Paints something flat onto what is there already, such as a stripe, a seam or a gleam.</summary>
    /// <param name="shape">The shape.</param>
    /// <param name="color">Its color.</param>
    public void Mark(IconShape shape, Color color)
        => Paint(shape, color, 0, 0, 0);

    /// <summary>Lets a place shine.</summary>
    /// <param name="x">Where across.</param>
    /// <param name="y">Where down.</param>
    /// <param name="radius">How far the light reaches.</param>
    /// <param name="color">Its color, with how strong it is.</param>
    public void Glow(float x, float y, float radius, Color color)
    {
        Vector2 middle = frame * new Vector2(x, y);

        for (int row = 0; row < size; row++)
        {
            for (int column = 0; column < size; column++)
            {
                float left = 1 - (At(column, row).DistanceTo(middle) / (radius * scale));

                if (left > 0)
                {
                    Lay(row, column, color, color.A * left * left);
                }
            }
        }
    }

    /// <summary>Makes a disc.</summary>
    /// <param name="x">Its middle across.</param>
    /// <param name="y">Its middle down.</param>
    /// <param name="radius">Its radius.</param>
    /// <returns>The shape.</returns>
    public IconShape Disc(float x, float y, float radius)
        => new(place => radius - place.DistanceTo(new Vector2(x, y)), Around(x, y, radius, radius));

    /// <summary>Makes an oval.</summary>
    /// <param name="x">Its middle across.</param>
    /// <param name="y">Its middle down.</param>
    /// <param name="wide">Half its width.</param>
    /// <param name="tall">Half its height.</param>
    /// <returns>The shape.</returns>
    public IconShape Oval(float x, float y, float wide, float tall)
        => new(
            place =>
            {
                Vector2 off = new((place.X - x) / wide, (place.Y - y) / tall);
                float far = off.Length();
                float steep = new Vector2(off.X / wide, off.Y / tall).Length();
                return far < 0.001f ? MathF.Min(wide, tall) : far * (1 - far) / steep;
            },
            Around(x, y, wide, tall));

    /// <summary>Makes a box with round corners.</summary>
    /// <param name="x">Its middle across.</param>
    /// <param name="y">Its middle down.</param>
    /// <param name="wide">Half its width.</param>
    /// <param name="tall">Half its height.</param>
    /// <param name="corner">How round its corners are.</param>
    /// <returns>The shape.</returns>
    public IconShape Box(float x, float y, float wide, float tall, float corner = 0.04f)
        => new(
            place =>
            {
                Vector2 off = (place - new Vector2(x, y)).Abs() - new Vector2(wide - corner, tall - corner);
                return corner - off.Max(Vector2.Zero).Length() - MathF.Min(MathF.Max(off.X, off.Y), 0);
            },
            Around(x, y, wide, tall));

    /// <summary>Makes a rod with round ends, which can be thicker at one of them.</summary>
    /// <param name="from">Its one end.</param>
    /// <param name="to">Its other end.</param>
    /// <param name="start">Its radius at the one end.</param>
    /// <param name="end">Its radius at the other.</param>
    /// <returns>The shape.</returns>
    public IconShape Rod((float X, float Y) from, (float X, float Y) to, float start, float end)
    {
        Vector2 first = new(from.X, from.Y);
        Vector2 way = new Vector2(to.X, to.Y) - first;
        return new IconShape(
            place =>
            {
                float share = Math.Clamp((place - first).Dot(way) / way.LengthSquared(), 0, 1);
                return Mathf.Lerp(start, end, share) - place.DistanceTo(first + (way * share));
            },
            new Rect2(first, Vector2.Zero).Expand(first + way).Grow(MathF.Max(start, end)));
    }

    /// <summary>Makes a shape from its outline.</summary>
    /// <param name="isRound">Whether the outline is rounded at its points.</param>
    /// <param name="points">The points of the outline in order.</param>
    /// <returns>The shape.</returns>
    public IconShape Outline(bool isRound, params (float X, float Y)[] points)
    {
        Track track = new([.. points.Select(point => new Vector2(point.X, point.Y))], isRound, true);
        return new IconShape(place => track.Depth(place.X, place.Y), track.Reach);
    }

    /// <summary>Makes a line of the brush.</summary>
    /// <param name="width">How wide it is.</param>
    /// <param name="tip">How wide it still is at its end, as a share.</param>
    /// <param name="points">The points it is drawn through.</param>
    /// <returns>The shape.</returns>
    public IconShape Stroke(float width, float tip, params (float X, float Y)[] points)
    {
        Track track = new([.. points.Select(point => new Vector2(point.X, point.Y))], true);
        return new IconShape(
            place =>
            {
                (float aside, float along) = track.Nearest(place.X, place.Y);
                return (width * 0.5f * Mathf.Lerp(1, tip, along / track.Length)) - MathF.Abs(aside);
            },
            track.Reach.Grow(width * 0.5f));
    }

    /// <summary>Makes a crescent, as a blade leaves it in the air: a part of a ring that runs out to a point at both ends.</summary>
    /// <param name="x">The middle of the ring across.</param>
    /// <param name="y">The middle of the ring down.</param>
    /// <param name="radius">The radius of the ring.</param>
    /// <param name="from">Where it begins, in degrees clockwise from the right.</param>
    /// <param name="to">Where it ends.</param>
    /// <param name="width">How wide it is in its middle.</param>
    /// <returns>The shape.</returns>
    public IconShape Crescent(float x, float y, float radius, float from, float to, float width)
    {
        Track track = new([.. Enumerable.Range(0, 13).Select(step => new Vector2(x, y) + (Vector2.Right.Rotated(Mathf.DegToRad(Mathf.Lerp(from, to, step / 12f))) * radius))], true);
        return new IconShape(
            place =>
            {
                (float aside, float along) = track.Nearest(place.X, place.Y);
                return (width * 0.5f * MathF.Sin(MathF.PI * Math.Clamp(along / track.Length, 0, 1))) - MathF.Abs(aside);
            },
            track.Reach.Grow(width * 0.5f));
    }

    /// <summary>Finishes the icon.</summary>
    /// <returns>The picture.</returns>
    public Picture Develop()
    {
        byte[] bytes = new byte[pixels.Length * 4];

        for (int index = 0; index < pixels.Length; index++)
        {
            Vector4 pixel = pixels[index];
            bool isBare = pixel.W <= 0.001f;
            bytes[index * 4] = Byte(isBare ? ink.R : pixel.X / pixel.W);
            bytes[(index * 4) + 1] = Byte(isBare ? ink.G : pixel.Y / pixel.W);
            bytes[(index * 4) + 2] = Byte(isBare ? ink.B : pixel.Z / pixel.W);
            bytes[(index * 4) + 3] = Byte(pixel.W);
        }

        return new Picture(size, bytes);
    }

    // Light warms a color and shade deepens it toward violet instead of graying it.
    private Color Tone(Color color, float light)
        => light >= 0 ? color.Lerp(new Color(1, 0.97f, 0.86f), Math.Clamp(light, 0, 0.8f)) : Deepen(color, Math.Clamp(-light * 1.5f, 0, 1));

    private Color Deepen(Color color, float by)
        => color.Lerp(new Color(color.R * 0.4f, color.G * 0.29f, (color.B * 0.42f) + 0.07f), by);

    private void Lay(int row, int column, Color color, float cover)
    {
        ref Vector4 under = ref pixels[(row * size) + column];
        under = new Vector4(color.R * cover, color.G * cover, color.B * cover, cover) + (under * (1 - cover));
    }

    private Vector2 At(int column, int row)
        => new(((column + 0.5f) * 2 / size) - 1, ((row + 0.5f) * 2 / size) - 1);

    private int Pixel(float place)
        => (int)MathF.Floor((place + 1) * size * 0.5f);

    private Rect2 Around(float x, float y, float wide, float tall)
        => new(x - wide, y - tall, wide * 2, tall * 2);

    private byte Byte(float share)
        => (byte)Math.Clamp((int)MathF.Round(share * 255), 0, 255);
}
