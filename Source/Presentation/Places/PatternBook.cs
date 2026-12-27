namespace Markwardt.LingeringSky;

/// <summary>
/// Paints the tiling pictures the places are covered with. Their red, green and blue say how a color changes from place to place and
/// their alpha how much light is painted on, so that one picture serves for walls of every color.
/// </summary>
internal sealed class PatternBook
{
    /// <summary>How many pixels wide and tall each picture is.</summary>
    public int Size { get; } = 512;

    private readonly Weave coarse = new(3);
    private readonly Weave fine = new(29);
    private readonly Weave chance = new(71);
    private readonly EmblemBook emblems = new();
    private readonly LetterBook letters = new();
    private readonly Vector2 toLight = new Vector2(-0.55f, -0.83f).Normalized();

    /// <summary>Paints a picture.</summary>
    /// <param name="coating">Which one.</param>
    /// <returns>Its pixels, row by row, four bytes each.</returns>
    public byte[] Paint(Coating coating)
    {
        Func<float, float, Touch> touch = Painter(coating);
        byte[] pixels = new byte[Size * Size * 4];

        Parallel.For(0, Size, Workshop.Spread, row =>
        {
            for (int column = 0; column < Size; column++)
            {
                Touch place = touch((column + 0.5f) / Size, (row + 0.5f) / Size);
                int at = ((row * Size) + column) * 4;
                pixels[at] = Level(place.Red);
                pixels[at + 1] = Level(place.Green);
                pixels[at + 2] = Level(place.Blue);
                pixels[at + 3] = Level(0.5f + (place.Light * 0.5f));
            }
        });

        return pixels;
    }

    /// <summary>Tells how many meters of a surface a picture covers.</summary>
    /// <param name="coating">Which one.</param>
    /// <returns>Its width and height in meters.</returns>
    public Vector2 Extent(Coating coating)
        => coating switch
        {
            Coating.Plain => new Vector2(2.4f, 2.4f),
            Coating.Plaster => new Vector2(3.6f, 3.6f),
            Coating.Rubble => new Vector2(2.15f, 2.15f),
            Coating.Stone => new Vector2(1.5f, 1.5f),
            Coating.Boards => new Vector2(1.32f, 2.6f),
            Coating.Wood => new Vector2(0.62f, 2.4f),
            Coating.Tiles => new Vector2(1.76f, 2.2f),
            Coating.Shingles => new Vector2(1.6f, 2.2f),
            Coating.Slates => new Vector2(1.9f, 2.2f),
            Coating.Thatch => new Vector2(1.4f, 2.2f),
            Coating.Bark => new Vector2(0.9f, 1.8f),
            Coating.Cobbles => new Vector2(2.6f, 2.6f),
            Coating.Grass => new Vector2(4.2f, 4.2f),
            Coating.Earth => new Vector2(3.4f, 3.4f),
            Coating.Leaves => new Vector2(2.4f, 2.4f),
            Coating.Sand => new Vector2(5, 5),
            Coating.Mud => new Vector2(4, 4),
            Coating.Rock => new Vector2(4.4f, 4.4f),
            Coating.Stripes => new Vector2(1.6f, 1.6f),
            Coating.Canvas => new Vector2(1.2f, 1.2f),
            Coating.Netting => new Vector2(0.9f, 0.9f),
            _ => Vector2.One
        };

    private Func<float, float, Touch> Painter(Coating coating)
        => coating switch
        {
            Coating.Plaster => Plaster,
            Coating.Rubble => Rubble,
            Coating.Stone => Stone,
            Coating.Boards => Boards,
            Coating.Wood => (u, v) => Wood(u, v, 0),
            Coating.Tiles => Tiles,
            Coating.Shingles => (u, v) => Courses(u, v, 9, 0.35f, 0.5f, false),
            Coating.Slates => (u, v) => Courses(u, v, 8, 0.12f, 1, true),
            Coating.Thatch => Thatch,
            Coating.Bark => Bark,
            Coating.Cobbles => Cobbles,
            Coating.Grass => Grass,
            Coating.Earth => Earth,
            Coating.Leaves => Leaves,
            Coating.Sand => Sand,
            Coating.Mud => Mud,
            Coating.Rock => Rock,
            Coating.Emblems => emblems.Emblem,
            Coating.Numerals => emblems.Numeral,
            Coating.Stripes => Stripes,
            Coating.Canvas => Canvas,
            Coating.Panes => Panes,
            Coating.Netting => Netting,
            Coating.Letters => letters.Letter,
            _ => Plain
        };

    private byte Level(float share)
        => (byte)MathF.Round(Math.Clamp(share, 0, 1) * 255);

    private float Bell(float distance)
        => MathF.Exp(-distance * distance);

    private float Step(float from, float to, float value)
    {
        float share = Math.Clamp((value - from) / (to - from), 0, 1);
        return share * share * (3 - (2 * share));
    }

    // Broad strokes that run mostly one way, as a brush leaves them.
    private float Strokes(float u, float v, int wide, int tall)
    {
        float bend = coarse.At(u * 4, v * 4, 4, 4) * 0.35f;
        return (fine.At((u * wide) + bend, v * tall, wide, tall) * 0.62f) + (fine.At((u * wide * 2) + (bend * 2), v * tall * 2, wide * 2, tall * 2) * 0.38f);
    }

    private Touch Plain(float u, float v)
        => Touch.Of(0.35f * coarse.Deep(u * 3, v * 3, 3, 3, 2), (0.16f * coarse.Deep(u * 4, v * 4, 4, 4)) + (0.1f * Strokes(u, v, 26, 7)));

    private Touch Stone(float u, float v)
    {
        float crack = MathF.Abs(coarse.Deep((u * 3) + (0.3f * fine.At(u * 9, v * 9, 9, 9)), v * 4, 3, 4, 2));
        return Touch.Of(0.7f * coarse.Deep(u * 2, v * 2, 2, 2, 2), (0.3f * coarse.Deep(u * 5, v * 5, 5, 5)) + (0.16f * Strokes(u, v, 18, 12)) - (0.5f * Bell(crack / 0.018f) * Step(0.1f, 0.5f, chance.At(u * 3, v * 3, 3, 3))));
    }

    private Touch Plaster(float u, float v)
    {
        float hue = 0.6f * coarse.Deep(u * 2, v * 2, 2, 2, 2);
        float cloud = coarse.Deep((u * 4) + 0.5f, v * 4, 4, 4, 4);
        float light = (0.2f * cloud) + (0.12f * Strokes(u, v, 13, 24));

        // Fine cracks run through it here and there.
        float crack = MathF.Abs(coarse.Deep((u * 3) + (0.2f * fine.At(u * 11, v * 11, 11, 11)), (v * 3) + 0.4f, 3, 3, 3));
        return Touch.Of(hue, light - (0.34f * Bell(crack / 0.012f) * Step(0.2f, 0.6f, chance.At(u * 4, v * 4, 4, 4))));
    }

    private Touch Rubble(float u, float v)
    {
        float bend = 0.012f;
        float across = u + (bend * coarse.At(u * 9, v * 9, 9, 9));
        float along = v + (bend * coarse.At((u * 9) + 4.5f, (v * 9) + 2.5f, 9, 9));
        (int number, Vector2 off, float edge) = coarse.Cell(across, along, 5, 8, 0.75f);
        float joint = Step(0.03f, 0.09f, edge);
        float side = off.LengthSquared() > 0.0001f ? off.Normalized().Dot(toLight) : 0;
        float light = 0.36f * (chance.Roll(number, 5) - 0.5f);
        light += side * 0.38f * Bell((edge - 0.1f) / 0.075f);
        light += (0.16f * off.Dot(toLight)) + (0.2f * coarse.Deep(u * 8, v * 8, 8, 8)) + (0.08f * Strokes(u, v, 26, 30));
        Touch stone = Touch.Of((chance.Roll(number, 9) * 1.4f) - 0.7f, light, 0.88f + (0.24f * chance.Roll(number, 13)));
        Touch gap = Touch.Of(0.4f, -0.46f + (0.2f * fine.At(u * 40, v * 40, 40, 40)), 0.82f);
        return gap.Mix(stone, joint);
    }

    private Touch Cobbles(float u, float v)
    {
        float across = u + (0.009f * coarse.At(u * 8, v * 8, 8, 8));
        (int number, Vector2 off, float edge) = coarse.Cell(across, v, 12, 14, 0.62f);
        float side = off.LengthSquared() > 0.0001f ? off.Normalized().Dot(toLight) : 0;
        float light = (0.3f * (chance.Roll(number, 3) - 0.5f)) + (side * 0.32f * Bell((edge - 0.16f) / 0.13f)) + (0.2f * Step(0.1f, 0.45f, edge)) + (0.14f * coarse.Deep(u * 14, v * 14, 14, 14, 2));
        Touch stone = Touch.Of((chance.Roll(number, 7) * 1.2f) - 0.6f, light, 0.9f + (0.2f * chance.Roll(number, 17)));
        Touch gap = Touch.Of(0.4f, -0.38f + (0.24f * fine.At(u * 44, v * 44, 44, 44)), 0.8f);
        return gap.Mix(stone, Step(0.05f, 0.15f, edge));
    }

    // The grain of wood runs along the picture and bends around a knot here and there.
    private Touch Wood(float u, float v, int number)
    {
        float knots = 0;
        float bend = 0.1f * coarse.At((u * 2) + (number * 3.7f), v * 2, 64, 2);

        for (int index = 0; index < 2; index++)
        {
            Vector2 knot = new(0.2f + (0.6f * chance.Roll(number + index, 31)), chance.Roll(number + index, 37));
            float down = v - knot.Y;
            down -= MathF.Round(down);
            Vector2 off = new((u - knot.X) * 1.4f, down * 4.4f);
            float near = MathF.Exp(-off.LengthSquared() * 26);
            bend += (u - knot.X) * near * 0.7f;
            knots += MathF.Exp(-off.LengthSquared() * 230);
        }

        float grain = (0.6f * fine.At(((u + bend) * 15) + (number * 5.3f), v * 3, 256, 3)) + (0.4f * fine.At(((u + bend) * 34) + (number * 7.1f), v * 5, 512, 5));
        float cracks = Step(0.62f, 0.9f, fine.At(((u + bend) * 22) + (number * 2.9f), (v * 3) + 0.5f, 512, 3));
        float light = (0.3f * grain) + (0.14f * coarse.Deep((u * 2) + number, v * 5, 64, 5, 2)) - (0.42f * cracks) - (0.6f * knots);
        return Touch.Of((0.5f * coarse.At((u * 2) + (number * 1.7f), v * 3, 64, 3)) + (0.3f * knots), light);
    }

    private Touch Boards(float u, float v)
    {
        int count = 6;
        int number = Math.Min((int)(u * count), count - 1);
        float within = (u * count) - number;

        // Every board ends somewhere, with a nail on either side of the joint.
        float joint = chance.Roll(number, 41);
        float down = v - joint;
        down -= MathF.Round(down);
        int piece = number + (v > joint ? 10 : 0);
        Touch wood = Wood(within, v, piece);
        float edge = MathF.Min(within, 1 - within);
        float light = wood.Light + (0.42f * (chance.Roll(piece, 43) - 0.5f)) + (0.34f * Bell((within - 0.1f) / 0.05f)) - (0.2f * Bell((within - 0.9f) / 0.06f));
        light -= (0.95f * Bell(edge / 0.034f)) + (0.9f * Bell(down / 0.0045f));

        foreach (float side in new[] { 0.26f, 0.74f })
        {
            float nail = new Vector2((within - side) * 0.22f, (MathF.Abs(down) - 0.022f) * 2.6f).Length();
            light += (0.3f * Bell((nail - 0.011f) / 0.004f)) - (0.7f * Bell(nail / 0.008f));
        }

        float tone = 0.9f + (0.22f * chance.Roll(piece, 47));
        return new Touch(wood.Red * tone, wood.Green * tone, wood.Blue * (tone + (0.08f * (chance.Roll(piece, 53) - 0.5f))), light);
    }

    // Round ended tiles, each course of which lies on the one below it. The end of a tile is down, where the picture ends.
    private Touch Tiles(float u, float v)
    {
        int count = 8;
        Touch found = Touch.Of(0, -0.8f, 0.8f);

        // The course that covers this place and, where that one is cut round, the course below.
        for (int layer = 1; layer >= 0; layer--)
        {
            float down = (v * count) + layer;
            int course = (int)MathF.Floor(down);
            float within = down - course;
            int row = ((course - layer) % count + count) % count;
            float over = (u * count) + (row % 2 * 0.5f);
            int tile = (int)MathF.Floor(over);
            float aside = (over - tile - 0.5f) * 2;
            int number = (row * 16) + (tile % count);
            float length = 0.9f + (0.1f * chance.Roll(number, 3));
            float end = length - (0.26f * aside * aside * MathF.Abs(aside));
            float reach = layer == 0 ? end - within : 1;

            if (reach < 0 || MathF.Abs(aside) > 0.965f)
            {
                continue;
            }

            float light = (0.5f * (chance.Roll(number, 5) - 0.5f)) + (0.3f * (1 - (aside * aside))) - (0.28f * MathF.Max(aside, 0)) - 0.1f;
            light += layer == 0 ? (0.42f * Bell((reach - 0.1f) / 0.06f)) - (0.4f * Bell(reach / 0.035f)) : -0.62f;
            light -= layer == 0 ? 0.5f * Bell(within / 0.16f) : 0;
            light += (0.16f * coarse.Deep(u * 12, v * 12, 12, 12)) + (0.1f * Strokes(u, v, 34, 12));
            found = Touch.Of((chance.Roll(number, 7) * 2) - 1, light, 0.82f + (0.34f * chance.Roll(number, 9)));
        }

        return found;
    }

    // Shingles and slates: rectangles of uneven width in courses, the lower corners cut off slates.
    private Touch Courses(float u, float v, int count, float ragged, float spread, bool isCut)
    {
        int rows = 8;
        int row = Math.Min((int)(v * rows), rows - 1);
        float within = (v * rows) - row;
        float over = (u * count) + (row % 2 * 0.5f);
        int tile = (int)MathF.Floor(over);
        float side = over - tile;

        // Each joint is moved a little, so that no two are equally wide.
        float left = ragged * 0.6f * (chance.Roll((row * 32) + (tile % count), 61) - 0.5f);
        float right = 1 + (ragged * 0.6f * (chance.Roll((row * 32) + ((tile + 1) % count), 61) - 0.5f));

        if (side < left)
        {
            tile--;
            side++;
            (left, right) = (ragged * 0.6f * (chance.Roll((row * 32) + ((tile + count) % count), 61) - 0.5f), 1 + left);
        }
        else if (side > right)
        {
            tile++;
            side--;
            (left, right) = (right - 1, 1 + (ragged * 0.6f * (chance.Roll((row * 32) + ((tile + 1) % count), 61) - 0.5f)));
        }

        int number = (row * 32) + ((tile + count) % count);
        float aside = (side - left) / (right - left);
        float edge = MathF.Min(aside, 1 - aside);
        float reach = 1 - (ragged * 0.34f * chance.Roll(number, 63)) - within;

        if (isCut)
        {
            reach -= MathF.Max(0.16f - edge, 0) * 0.9f;
        }

        Touch grain = isCut ? Stone(u, v) : Wood(aside * 0.5f, v * 2, number);
        float light = (grain.Light * (isCut ? 0.7f : 0.9f)) + (0.44f * (chance.Roll(number, 67) - 0.5f)) - (0.8f * Bell(edge / 0.04f)) + (0.16f * Bell((aside - 0.13f) / 0.06f));
        light += reach > 0 ? (0.36f * Bell((reach - 0.1f) / 0.05f)) - (0.45f * Bell(within / 0.13f)) : -0.75f;
        return Touch.Of(((chance.Roll(number, 69) * 2) - 1) * spread, light, 0.84f + (0.3f * chance.Roll(number, 73)));
    }

    private Touch Thatch(float u, float v)
    {
        float bend = 0.02f * coarse.At(u * 5, v * 3, 5, 3);
        float straw = (0.6f * fine.At((u + bend) * 46, v * 5, 46, 5)) + (0.4f * fine.At((u + bend) * 92, v * 9, 92, 9));
        float tier = (v * 4) - MathF.Floor(v * 4) + (0.05f * fine.At(u * 24, 0, 24, 1));
        return Touch.Of(0.6f * coarse.Deep(u * 4, v * 4, 4, 4, 2), (0.42f * straw) + (0.3f * Step(0.4f, 0.9f, tier)) - (0.5f * Bell((tier - 0.02f) / 0.07f)));
    }

    private Touch Bark(float u, float v)
    {
        float bend = 0.05f * coarse.At(u * 4, v * 3, 4, 3);
        float ridge = MathF.Abs(coarse.Deep((u + bend) * 9, v * 4, 9, 4, 3));
        return Touch.Of(0.6f * coarse.Deep(u * 3, v * 3, 3, 3, 2), (0.42f * Step(0.02f, 0.4f, ridge)) - (0.75f * Bell(ridge / 0.05f)) + (0.14f * Strokes(u, v, 30, 9)) - 0.06f);
    }

    // Grass is painted in soft clumps with a few blades that catch the light. What stands up from it is made of leaves of its own.
    private Touch Grass(float u, float v)
    {
        float patch = coarse.Deep(u * 3, v * 3, 3, 3, 3);
        float light = 0.2f * patch;
        float hue = 0.8f * coarse.Deep((u * 4) + 1.5f, v * 4, 4, 4, 2);

        for (int layer = 0; layer < 3; layer++)
        {
            int count = 13 + (layer * 5);
            float down = (v * count) + (layer * 0.37f);
            float over = (u * count) + (layer * 0.61f);
            int row = (int)MathF.Floor(down);
            int column = (int)MathF.Floor(over);

            for (int index = 0; index < 9; index++)
            {
                int y = row + (index / 3) - 1;
                int x = column + (index % 3) - 1;
                int number = (((y % count) + count) % count * count) + (((x % count) + count) % count) + (layer * 5000);
                float lean = (chance.Roll(number, 3) - 0.5f) * 1.5f;
                Vector2 foot = new(x + chance.Roll(number, 5), y + chance.Roll(number, 7));
                float up = foot.Y - down;
                float length = 0.7f + (0.5f * chance.Roll(number, 9));

                if (up < 0 || up > length)
                {
                    continue;
                }

                float share = up / length;
                float off = MathF.Abs(over - foot.X - (lean * share * share * 0.6f));
                float blade = Step(0.1f * (1 - share), 0.03f * (1 - share), off);
                light = Mathf.Lerp(light, (0.55f * share) - 0.2f + (0.34f * (chance.Roll(number, 11) - 0.5f)) + (0.12f * patch), blade * 0.62f);
                hue += blade * 0.5f * (chance.Roll(number, 13) - 0.4f);
            }
        }

        return Touch.Of(hue, light + (0.06f * fine.At(u * 50, v * 50, 50, 50)));
    }

    private Touch Earth(float u, float v)
    {
        float light = (0.26f * coarse.Deep(u * 4, v * 4, 4, 4, 4)) + (0.08f * fine.At(u * 60, v * 60, 60, 60));
        float hue = 0.5f * coarse.Deep((u * 3) + 0.5f, v * 3, 3, 3, 2);
        (int number, Vector2 off, float edge) = coarse.Cell(u, v, 16, 16, 0.9f);

        // A pebble lies in every fourth cell or so.
        if (chance.Roll(number, 19) < 0.3f)
        {
            float size = 0.16f + (0.2f * chance.Roll(number, 21));
            float reach = size - off.Length();
            float cover = Step(0, 0.05f, reach);
            float side = off.LengthSquared() > 0.0001f ? off.Normalized().Dot(toLight) : 0;
            light = Mathf.Lerp(light - (0.5f * Bell(reach / 0.07f)), (0.34f * side) + 0.16f + (0.3f * (chance.Roll(number, 25) - 0.5f)), cover);
            hue = Mathf.Lerp(hue, -0.9f, cover * 0.8f);
        }

        return Touch.Of(hue, light + (0.02f * edge));
    }

    private Touch Leaves(float u, float v)
    {
        Touch found = Touch.Of(-0.2f, -0.62f, 0.7f);

        for (int layer = 0; layer < 4; layer++)
        {
            int count = 11;
            float down = (v * count) + (layer * 0.29f);
            float over = (u * count) + (layer * 0.53f);
            int row = (int)MathF.Floor(down);
            int column = (int)MathF.Floor(over);

            for (int index = 0; index < 9; index++)
            {
                int y = row + (index / 3) - 1;
                int x = column + (index % 3) - 1;
                int number = (((y % count) + count) % count * count) + (((x % count) + count) % count) + (layer * 3000);
                Vector2 off = new(over - x - chance.Roll(number, 3), down - y - chance.Roll(number, 5));
                float turn = chance.Roll(number, 7) * MathF.Tau;
                Vector2 local = off.Rotated(turn);
                float length = 0.42f + (0.2f * chance.Roll(number, 9));
                float share = (local.X / length * 0.5f) + 0.5f;

                if (share is < 0 or > 1)
                {
                    continue;
                }

                float half = 0.42f * length * MathF.Sin(share * MathF.PI) * (1 - (0.35f * share));
                float reach = half - MathF.Abs(local.Y);
                float cover = Step(0, 0.03f, reach);

                if (cover > 0)
                {
                    float light = (0.5f * (chance.Roll(number, 11) - 0.45f)) + (local.Y > 0 ? 0.16f : -0.12f) - (0.4f * Bell(local.Y / 0.018f)) + (0.2f * Bell((reach - 0.05f) / 0.03f)) - (0.14f * (3 - layer));
                    float kind = chance.Roll(number, 13);
                    Touch leaf = kind < 0.4f ? new Touch(0.55f, 0.46f, 0.33f, light) : kind < 0.72f ? new Touch(0.58f, 0.39f, 0.28f, light) : kind < 0.9f ? new Touch(0.5f, 0.5f, 0.32f, light) : new Touch(0.42f, 0.3f, 0.24f, light);
                    found = found.Mix(leaf, cover);
                }
            }
        }

        return found;
    }

    private Touch Sand(float u, float v)
    {
        float bend = (0.05f * coarse.Deep(u * 3, v * 3, 3, 3, 2)) + (0.012f * coarse.At(u * 11, v * 11, 11, 11));
        float wave = ((v + bend) * 13) - MathF.Floor((v + bend) * 13);
        float fade = Step(-0.45f, 0.3f, coarse.Deep((u * 4) + 0.4f, v * 4, 4, 4, 2));
        float ripple = (0.3f * Bell((wave - 0.42f) / 0.16f)) - (0.34f * Bell((wave - 0.78f) / 0.13f));
        return Touch.Of(0.5f * coarse.Deep(u * 2, v * 2, 2, 2, 2), (ripple * fade) + (0.14f * coarse.Deep(u * 6, v * 6, 6, 6)) + (0.05f * fine.At(u * 90, v * 90, 90, 90)));
    }

    private Touch Mud(float u, float v)
    {
        float deep = coarse.Deep(u * 4, v * 4, 4, 4, 4);
        float pool = Step(0.12f, 0.24f, deep);
        float light = Mathf.Lerp((0.3f * deep) + (0.12f * Strokes(u, v, 20, 8)), 0.16f, pool) + (0.3f * Bell((deep - 0.15f) / 0.035f));
        return Touch.Of(Mathf.Lerp(0.3f, -1, pool), light, Mathf.Lerp(1, 0.9f, pool));
    }

    private Touch Rock(float u, float v)
    {
        float across = u + (0.04f * coarse.Deep(u * 5, v * 5, 5, 5, 2));
        (int number, Vector2 off, float edge) = coarse.Cell(across, v + (0.03f * coarse.At(u * 6, v * 6, 6, 6)), 4, 6, 1);
        Vector2 slope = new(chance.Roll(number, 3) - 0.5f, chance.Roll(number, 5) - 0.5f);
        float light = (0.5f * (chance.Roll(number, 7) - 0.5f)) + (0.5f * slope.Dot(off)) - (0.42f * Bell(edge / 0.035f)) + (0.3f * Bell((edge - 0.07f) / 0.035f) * MathF.Max(off.Normalized().Dot(toLight), 0));
        return Touch.Of((chance.Roll(number, 9) * 1.6f) - 0.8f, light + (0.24f * coarse.Deep(u * 9, v * 9, 9, 9)) + (0.1f * Strokes(u, v, 14, 30)));
    }

    private Touch Stripes(float u, float v)
    {
        float band = (u * 4) - MathF.Floor(u * 4);
        bool isPale = band < 0.5f;
        float seam = MathF.Min(MathF.Abs(band - 0.5f), MathF.Min(band, 1 - band));
        Touch cloth = isPale ? new Touch(0.96f, 0.92f, 0.8f, 0) : Touch.Of(0, 0);
        return cloth with { Light = (0.2f * coarse.Deep(u * 4, v * 3, 4, 3)) + (0.1f * Strokes(u, v, 30, 6)) - (0.3f * Bell(seam / 0.03f)) };
    }

    private Touch Canvas(float u, float v)
        => Touch.Of(0.4f * coarse.Deep(u * 3, v * 3, 3, 3, 2), (0.2f * coarse.Deep(u * 4, v * 4, 4, 4)) + (0.1f * MathF.Sin(u * MathF.Tau * 48) * MathF.Sin(v * MathF.Tau * 48)) + (0.08f * Strokes(u, v, 9, 30)));

    // Two by three panes between bars. The glass is darker below and carries a streak of the sky. Its red is one, which tells it from the bars.
    private Touch Panes(float u, float v)
    {
        Vector2 at = new(u * 2, v * 3);
        Vector2 within = new(at.X - MathF.Floor(at.X), at.Y - MathF.Floor(at.Y));
        int number = ((int)at.X * 3) + (int)at.Y;
        float edge = MathF.Min(MathF.Min(within.X, 1 - within.X) * 0.5f, MathF.Min(within.Y, 1 - within.Y) * 0.4f);
        float bar = Step(0.035f, 0.026f, edge);
        float streak = Bell((within.X + (within.Y * 0.7f) - 0.62f - (0.2f * chance.Roll(number, 3))) / 0.12f);
        float glass = (0.5f * (1 - v)) - 0.42f + (0.24f * (chance.Roll(number, 7) - 0.5f)) + (0.34f * streak) + (0.12f * coarse.Deep(u * 4, v * 4, 4, 4, 2)) - (0.4f * Bell((edge - 0.03f) / 0.03f));
        return new Touch(0.45f, 0.51f, 0.55f, glass).Mix(new Touch(0.74f, 0.66f, 0.54f, 0.1f + (0.3f * Bell((edge - 0.012f) / 0.012f))), bar);
    }

    private Touch Netting(float u, float v)
    {
        float sag = 0.03f * MathF.Sin(u * MathF.Tau * 2);
        float first = MathF.Abs(((u + v + sag) * 9) - MathF.Round((u + v + sag) * 9));
        float second = MathF.Abs(((u - v + sag) * 9) - MathF.Round((u - v + sag) * 9));
        float cord = MathF.Max(Bell(first / 0.09f), Bell(second / 0.09f));
        return Touch.Of(0.3f * cord, -0.72f + (cord * 1.05f) + (0.2f * coarse.Deep(u * 3, v * 3, 3, 3, 2)));
    }
}
