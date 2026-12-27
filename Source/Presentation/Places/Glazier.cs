namespace Markwardt.LingeringSky;

/// <summary>Sets the windows, doors, lamps and signs into the walls of houses. It works in the frame of a wall, with X to the right, Y up and Z out of it.</summary>
internal sealed class Glazier
{
    private readonly PlaceColors colors = new();
    private readonly LetterBook letters = new();
    private readonly Vector3 outward = Vector3.Back;

    /// <summary>Sets a window into a wall, or rather onto it, so that the wall needs no hole.</summary>
    /// <param name="site">The frame of the wall.</param>
    /// <param name="middle">The middle of its glass, on the face of the wall.</param>
    /// <param name="size">How wide and tall its glass is.</param>
    /// <param name="style">What the house is like.</param>
    /// <param name="random">What chance is taken from.</param>
    /// <param name="hasShutters">Whether it has shutters.</param>
    /// <param name="hasBox">Whether flowers stand before it.</param>
    /// <param name="isLit">Whether anyone sits behind it at dusk.</param>
    public void Window(Site site, Vector3 middle, Vector2 size, HouseStyle style, Random random, bool hasShutters, bool hasBox, bool isLit)
    {
        float tilt = (random.NextSingle() - 0.5f) * 0.05f;
        Site here = site.In(new Transform3D(new Basis(outward, tilt), middle));
        (float x, float y) = (size.X * 0.5f, size.Y * 0.5f);
        Brush frame = style.Beam.Lit(0.05f);
        here.Main.Plate(new Brush(Coating.Panes, new Color(0.5f, 0.56f, 0.6f), isLit ? 0.75f + (random.NextSingle() * 0.3f) : 0.05f, -0.08f), new Vector3(-x, y, 0.025f), new Vector3(x, y, 0.025f), new Vector3(x, -y, 0.025f), new Vector3(-x, -y, 0.025f), outward, new Rect2(0, 0, 1, 1));

        // The lintel is stouter than the sides, and the sill sticks out to keep the rain off the wall.
        here.Main.Slab(frame, new Vector3(0, y + 0.07f, 0.035f), new Vector3(x + 0.14f, 0.075f, 0.075f), 0.018f, new Basis(outward, (random.NextSingle() - 0.5f) * 0.03f), 0.008f, random.Next(999), hidden: Hidden.Back);
        here.Main.Slab(frame, new Vector3(-x - 0.03f, 0, 0.03f), new Vector3(0.05f, y + 0.02f, 0.06f), 0.014f, null, 0.006f, random.Next(999), hidden: Hidden.Back);
        here.Main.Slab(frame, new Vector3(x + 0.03f, 0, 0.03f), new Vector3(0.05f, y + 0.02f, 0.06f), 0.014f, null, 0.006f, random.Next(999), hidden: Hidden.Back);
        here.Main.Slab(style.HasQuoins ? new Brush(Coating.Stone, colors.Stone) : frame, new Vector3(0, -y - 0.055f, 0.06f), new Vector3(x + 0.13f, 0.05f, 0.12f), 0.018f, null, 0.008f, random.Next(999), hidden: Hidden.Back);
        here.Fine.Slab(frame.Lit(0.1f), new Vector3(0, 0, 0.035f), new Vector3(0.022f, y, 0.024f), 0.008f, hidden: Hidden.Back);
        here.Fine.Slab(frame.Lit(0.1f), new Vector3(0, y * 0.18f, 0.035f), new Vector3(x, 0.02f, 0.022f), 0.008f, hidden: Hidden.Back);

        if (style.Curtain is { } curtain)
        {
            foreach (int side in new[] { -1, 1 })
            {
                here.Main.Sheet(new Brush(Coating.Canvas, curtain, 0, 0.1f), 3, 1, (u, v) => new Vector3(side * x * (1 - (u * (0.42f + (0.12f * v)))), y - (v * size.Y), 0.03f + (0.012f * (int)(u * 3) % 2)), outward, null, (u, v) => (0.1f * MathF.Sin(u * 9)) - (v * 0.08f));
            }
        }

        if (style.IsShut)
        {
            foreach (int side in new[] { -1, 1 })
            {
                Brush paint = new Brush(Coating.Boards, style.Shutter).Varied(random, 0.08f);
                here.Main.Slab(paint, new Vector3(side * x * 0.5f, 0, 0.085f), new Vector3((x * 0.5f) - 0.008f, y + 0.02f, 0.02f), 0.01f, null, 0.006f, random.Next(999), hidden: Hidden.Back);

                foreach (float high in new[] { -0.6f, 0.6f })
                {
                    here.Fine.Slab(paint.Lit(0.16f), new Vector3(side * x * 0.5f, high * y, 0.112f), new Vector3(x * 0.44f, 0.045f, 0.012f), 0.006f, hidden: Hidden.Back);
                }
            }
        }
        else if (hasShutters)
        {
            foreach (int side in new[] { -1, 1 })
            {
                float open = 0.06f + (random.NextSingle() * (random.NextSingle() < 0.2f ? 0.9f : 0.16f));
                float half = x * 0.52f;
                Basis turn = new(Vector3.Up, side * open * -1);
                Vector3 hinge = new(side * (x + 0.09f), 0, 0.05f);
                Vector3 leaf = hinge + (turn * new Vector3(side * half, 0, 0.02f));
                Brush paint = new Brush(Coating.Boards, style.Shutter, 0, 0.02f).Varied(random, 0.08f);
                here.Main.Slab(paint, leaf, new Vector3(half, y + 0.03f, 0.022f), 0.01f, turn, 0.008f, random.Next(999));

                foreach (float high in new[] { -0.6f, 0.6f })
                {
                    here.Fine.Slab(paint.Lit(0.16f), leaf + (turn * new Vector3(0, high * y, 0.03f)), new Vector3(half * 0.94f, 0.045f, 0.014f), 0.008f, turn, hidden: Hidden.Back);
                }
            }
        }

        if (hasBox)
        {
            here.Main.Slab(new Brush(Coating.Wood, style.Shutter.Darkened(0.12f)), new Vector3(0, -y - 0.17f, 0.2f), new Vector3(x + 0.02f, 0.1f, 0.12f), 0.02f, null, 0.01f, random.Next(999));
            Color bloom = random.NextSingle() < 0.5f ? new Color(0.88f, 0.5f, 0.4f) : new Color(0.86f, 0.74f, 0.8f);

            for (int index = 0; index < 5; index++)
            {
                float at = ((index / 4f) - 0.5f) * size.X * 0.92f;
                here.Main.Card(index % 2 == 0 ? Spray.Flowers : Spray.Trail, index % 2 == 0 ? new Color(0.46f, 0.55f, 0.3f).Lerp(bloom, 0.12f) : new Color(0.5f, 0.56f, 0.3f), new Vector3(at, -y - (index % 2 == 0 ? -0.06f : 0.2f), 0.25f + (index % 2 * 0.09f)), new Vector3(0.2f, 0, (random.NextSingle() - 0.5f) * 0.1f), new Vector3(0, 0.2f, 0.03f), new Vector3(0, 0.5f, 0.9f).Normalized(), 0.12f, 0.004f, 0.02f);
            }
        }
    }

    /// <summary>Sets a door onto a wall, with its frame, its step, and a lamp and a number beside it.</summary>
    /// <param name="site">The frame of the wall.</param>
    /// <param name="at">How far to the right of the middle of the wall it is.</param>
    /// <param name="step">How far below it the ground is.</param>
    /// <param name="style">What the house is like.</param>
    /// <param name="random">What chance is taken from.</param>
    /// <param name="hasHood">Whether a little roof covers it.</param>
    public void Door(Site site, float at, float step, HouseStyle style, Random random, bool hasHood)
    {
        Site here = site.In(new Vector3(at, 0, style.Wall.Coating == Coating.Plaster ? 0.055f : 0));
        Brush leaf = new Brush(Coating.Boards, style.Door, 0, 0.02f).Varied(random, 0.06f);
        (float half, float tall) = (0.55f, 2.02f);

        if (style.HasRoundDoor)
        {
            Arch(here, half, tall, leaf, style, random);
        }
        else
        {
            here.Main.Slab(leaf, new Vector3(0, tall * 0.5f, 0.03f), new Vector3(half, tall * 0.5f, 0.035f), 0.012f, hidden: Hidden.Back);
            Frame(here, half, tall, style, random);
        }

        foreach (float high in new[] { 0.36f, 1.62f })
        {
            here.Fine.Slab(new Brush(Coating.Plain, colors.Iron), new Vector3(-0.16f, high, 0.075f), new Vector3(0.36f, 0.032f, 0.012f), 0.008f, hidden: Hidden.Back);
        }

        here.Fine.Turned(new Brush(Coating.Plain, colors.Brass, 0, 0.1f), new Vector3(0.42f, 0.98f, 0.07f), [new(0.02f, 0), new(0.02f, 0.04f), new(0.045f, 0.06f), new(0.04f, 0.1f), new(0, 0.115f)], 8, new Basis(Vector3.Right, MathF.PI * 0.5f));

        if (random.NextSingle() < 0.45f)
        {
            here.Main.Plate(new Brush(Coating.Panes, new Color(0.5f, 0.56f, 0.6f), 0.8f), new Vector3(-0.2f, 1.82f, 0.07f), new Vector3(0.2f, 1.82f, 0.07f), new Vector3(0.2f, 1.36f, 0.07f), new Vector3(-0.2f, 1.36f, 0.07f), outward, new Rect2(0, 0, 0.5f, 0.5f));
        }

        Steps(here, step, random);

        if (hasHood)
        {
            Hood(here, style, random);
        }

        Lamp(here, new Vector3(-0.92f, 1.86f, 0));
    }

    /// <summary>Frames an opening in a wall.</summary>
    /// <param name="site">The frame of the wall, with its origin at the foot of the opening.</param>
    /// <param name="half">Half the width of the opening.</param>
    /// <param name="tall">Its height.</param>
    /// <param name="style">What the house is like.</param>
    /// <param name="random">What chance is taken from.</param>
    public void Frame(Site site, float half, float tall, HouseStyle style, Random random)
    {
        if (style.HasQuoins)
        {
            for (int side = -1; side <= 1; side += 2)
            {
                for (int stone = 0; stone < 6; stone++)
                {
                    float wide = stone % 2 == 0 ? 0.17f : 0.11f;
                    float high = tall / 6;
                    site.Main.Slab(new Brush(Coating.Stone, colors.Stone).Varied(random), new Vector3(side * (half + wide), (stone + 0.5f) * high, 0.03f), new Vector3(wide, (high * 0.5f) - 0.008f, 0.07f), 0.022f, null, 0.008f, random.Next(999), hidden: Hidden.Back);
                }
            }

            for (int stone = -2; stone <= 2; stone++)
            {
                float turn = stone * -0.09f;
                site.Main.Slab(new Brush(Coating.Stone, colors.Stone, 0, 0.05f).Varied(random), new Vector3(stone * half * 0.48f, tall + 0.17f - (stone * stone * 0.014f), 0.04f), new Vector3((half * 0.24f) - 0.008f, 0.17f, stone == 0 ? 0.1f : 0.08f), 0.022f, new Basis(outward, turn), 0.006f, random.Next(999), hidden: Hidden.Back);
            }
        }
        else
        {
            Brush beam = style.Beam;
            site.Main.Beam(beam.Varied(random), new Vector3(-half - 0.08f, -0.02f, 0.035f), new Vector3(-half - 0.07f, tall + 0.02f, 0.035f), 0.17f, 0.15f, outward, random.Next(999), 0.02f, hidden: Hidden.Back);
            site.Main.Beam(beam.Varied(random), new Vector3(half + 0.08f, -0.02f, 0.035f), new Vector3(half + 0.07f, tall + 0.02f, 0.035f), 0.17f, 0.15f, outward, random.Next(999), 0.02f, hidden: Hidden.Back);
            site.Main.Beam(beam.Varied(random), new Vector3(-half - 0.27f, tall + 0.09f, 0.045f), new Vector3(half + 0.27f, tall + 0.1f, 0.045f), 0.2f, 0.18f, outward, random.Next(999), 0.025f, hidden: Hidden.Back);
        }
    }

    /// <summary>Hangs a lamp on a wall.</summary>
    /// <param name="site">The frame of the wall.</param>
    /// <param name="place">Where it hangs.</param>
    public void Lamp(Site site, Vector3 place)
    {
        Site here = site.In(place);
        Brush iron = new(Coating.Plain, colors.Iron);
        here.Main.Rod(iron, [new(0, -0.18f, 0.02f), new(0, 0.06f, 0.05f), new(0, 0.16f, 0.16f), new(0, 0.12f, 0.28f), new(0, 0.05f, 0.27f)], _ => 0.016f, 5);
        Lantern(here.In(new Vector3(0, -0.27f, 0.27f)), 0.8f);
    }

    /// <summary>Makes a lantern of iron and glass that stands or hangs with its foot at the origin.</summary>
    /// <param name="site">Its frame.</param>
    /// <param name="size">How large it is, where one is 40 cm tall.</param>
    public void Lantern(Site site, float size)
    {
        Brush iron = new(Coating.Plain, colors.Iron);
        site.Main.Turned(new Brush(Coating.Plain, new Color(0.96f, 0.82f, 0.58f), 1.05f, 0.12f), Vector3.Zero, [new(0.062f * size, 0.045f * size), new(0.1f * size, 0.13f * size), new(0.105f * size, 0.22f * size), new(0.07f * size, 0.29f * size)], 8);
        site.Main.Turned(iron, Vector3.Zero, [new(0, -0.02f * size), new(0.085f * size, 0), new(0.09f * size, 0.035f * size), new(0.06f * size, 0.05f * size)], 8);
        site.Main.Turned(iron, Vector3.Zero, [new(0.135f * size, 0.27f * size), new(0.128f * size, 0.295f * size), new(0.05f * size, 0.37f * size), new(0.025f * size, 0.4f * size), new(0.032f * size, 0.43f * size), new(0, 0.455f * size)], 8);

        for (int rib = 0; rib < 4; rib++)
        {
            float turn = (rib + 0.5f) * MathF.PI * 0.5f;
            Vector3 aside = new(MathF.Sin(turn), 0, MathF.Cos(turn));
            site.Fine.Rod(iron, [(aside * 0.075f * size) + new Vector3(0, 0.03f * size, 0), (aside * 0.115f * size) + new Vector3(0, 0.17f * size, 0), (aside * 0.09f * size) + new Vector3(0, 0.29f * size, 0)], _ => 0.009f * size, 4, false);
        }
    }

    /// <summary>Hangs a sign over the lane, with a picture of what one gets inside.</summary>
    /// <param name="site">The frame of the wall.</param>
    /// <param name="place">Where its arm leaves the wall.</param>
    /// <param name="emblem">The number of the picture.</param>
    /// <param name="random">What chance is taken from.</param>
    public void Sign(Site site, Vector3 place, int emblem, Random random)
    {
        Site here = site.In(place);
        Brush iron = new(Coating.Plain, colors.Iron);
        here.Main.Rod(iron, [new(0, 0, 0), new(0, 0.05f, 0.5f), new(0, 0.02f, 1.08f)], _ => 0.022f, 6);
        here.Main.Rod(iron, [new(0, -0.42f, 0.01f), new(0, -0.3f, 0.24f), new(0, 0, 0.56f)], _ => 0.015f, 5);
        here.Fine.Rod(iron, [new(0, 0.02f, 1.08f), new(0, 0.09f, 1.15f), new(0, 0.14f, 1.08f), new(0, 0.1f, 1.02f)], share => 0.018f * (1 - (share * 0.6f)), 5);
        Board(here.In(new Transform3D(new Basis(Vector3.Up, MathF.PI * 0.5f) * new Basis(outward, (random.NextSingle() - 0.5f) * 0.08f), new Vector3(0, -0.5f, 0.68f))), emblem, 0.43f, random);

        foreach (float along in new[] { 0.42f, 0.94f })
        {
            here.Fine.Rod(iron, [new(0, 0.02f, along), new(0, -0.12f, along)], _ => 0.009f, 4, false);
        }
    }

    /// <summary>Makes a round-shouldered board with a picture on both sides.</summary>
    /// <param name="site">Its frame, with the picture toward positive and negative Z.</param>
    /// <param name="emblem">The number of the picture.</param>
    /// <param name="half">Half its width.</param>
    /// <param name="random">What chance is taken from.</param>
    public void Board(Site site, int emblem, float half, Random random)
    {
        site.Main.Slab(new Brush(Coating.Wood, colors.Beam.Lightened(0.08f)), Vector3.Zero, new Vector3(half, half * 0.92f, 0.03f), 0.04f, null, 0.01f, random.Next(999));
        Rect2 part = new(new Vector2(emblem % 4, emblem / 4) * 0.25f, new Vector2(0.25f, 0.25f));
        float inner = half * 0.86f;

        foreach (int side in new[] { -1, 1 })
        {
            float z = side * 0.034f;
            site.Main.Plate(new Brush(Coating.Emblems, Colors.White * 0.5f, 0, 0.06f), new Vector3(-inner * side, inner * 0.92f, z), new Vector3(inner * side, inner * 0.92f, z), new Vector3(inner * side, -inner * 0.92f, z), new Vector3(-inner * side, -inner * 0.92f, z), new Vector3(0, 0, side), part);
        }
    }

    /// <summary>Stretches an awning over a shop window.</summary>
    /// <param name="site">The frame of the wall.</param>
    /// <param name="middle">The middle of its upper edge.</param>
    /// <param name="wide">How wide it is.</param>
    /// <param name="deep">How far it reaches out.</param>
    /// <param name="tint">The color of its stripes.</param>
    public void Awning(Site site, Vector3 middle, float wide, float deep, Color tint)
    {
        Site here = site.In(middle);
        here.Main.Sheet(new Brush(Coating.Stripes, tint, -0.012f), 8, 4, (u, v) => new Vector3((u - 0.5f) * wide, (-0.42f * v) - (0.09f * MathF.Sin(v * MathF.PI)) - (0.03f * MathF.Sin(u * MathF.PI) * v), 0.04f + (deep * v)), new Vector3(0, 1, 0.4f), (u, v) => new Vector2(u * wide, v * 0.8f), (_, v) => 0.14f - (v * 0.1f), true);
        int scallops = Math.Max((int)(wide / 0.3f), 2);

        for (int index = 0; index < scallops; index++)
        {
            float left = ((index / (float)scallops) - 0.5f) * wide;
            float right = (((index + 1) / (float)scallops) - 0.5f) * wide;
            here.Main.Sheet(new Brush(Coating.Stripes, tint, -0.02f, -0.06f), 4, 1, (u, v) => new Vector3(Mathf.Lerp(left, right, u), -0.42f - (v * (0.08f + (0.1f * MathF.Sin(u * MathF.PI)))), 0.045f + deep), outward, (u, v) => new Vector2(Mathf.Lerp(left, right, u) + (wide * 0.5f), 0.7f + (v * 0.1f)), null, true);
        }

        foreach (int side in new[] { -1, 1 })
        {
            here.Main.Rod(new Brush(Coating.Plain, colors.Iron), [new(side * wide * 0.48f, -0.62f, 0.02f), new(side * wide * 0.48f, -0.44f, deep * 0.96f)], _ => 0.014f, 5);
        }
    }

    /// <summary>Paints a number on a plate beside a door.</summary>
    /// <param name="site">The frame of the wall.</param>
    /// <param name="place">Where the plate is.</param>
    /// <param name="number">The number.</param>
    public void Number(Site site, Vector3 place, int number)
    {
        string digits = number.ToString(CultureInfo.InvariantCulture);
        float half = 0.075f + (digits.Length * 0.045f);
        Site here = site.In(place);
        here.Main.Slab(new Brush(Coating.Plain, new Color(0.34f, 0.44f, 0.5f), 0, 0.05f), new Vector3(0, 0, 0.015f), new Vector3(half, 0.115f, 0.018f), 0.012f, hidden: Hidden.Back);

        for (int index = 0; index < digits.Length; index++)
        {
            Figure(here, new Vector3((index - ((digits.Length - 1) * 0.5f)) * 0.1f, 0, 0.036f), digits[index] - '0', 0.08f, new Color(0.95f, 0.9f, 0.78f));
        }
    }

    /// <summary>Hangs up a board with the name of a house on it.</summary>
    /// <param name="site">The frame of the wall, with its origin at the middle of the board.</param>
    /// <param name="name">The name.</param>
    /// <param name="rows">In how many lines it is written at most.</param>
    /// <param name="paint">The color of its rim.</param>
    public void NameBoard(Site site, string name, int rows, Color paint)
    {
        string[] words = name.Split(' ');
        int split = Enumerable.Range(1, words.Length).MinBy(count => Math.Max(string.Join(' ', words[..count]).Length, string.Join(' ', words[count..]).Length));
        string[] lines = rows > 1 && words.Length > 1 ? [string.Join(' ', words[..split]), string.Join(' ', words[split..])] : [name];
        float tall = MathF.Min(0.125f, (rows > 1 ? 0.78f : 1.5f) / (lines.Max(line => line.Length) * 0.7f));
        float wide = MathF.Max(lines.Max(line => line.Length) * tall * 0.7f * 0.5f, 0.2f) + 0.05f;
        float high = (lines.Length * tall * 0.5f) + 0.03f;
        site.Main.Slab(new Brush(Coating.Wood, paint.Darkened(0.1f)), new Vector3(0, 0, 0.012f), new Vector3(wide + 0.035f, high + 0.035f, 0.02f), 0.012f, hidden: Hidden.Back);

        for (int line = 0; line < lines.Length; line++)
        {
            Write(site.In(new Vector3(0, (((lines.Length - 1) * 0.5f) - line) * tall, 0.036f)), lines[line], tall, wide * 2, new Color(0.9f, 0.84f, 0.68f));
        }
    }

    /// <summary>Writes a line on a strip of its own color.</summary>
    /// <param name="site">The frame of whatever it is written on, with its origin at the middle of the line.</param>
    /// <param name="text">What is written.</param>
    /// <param name="tall">How tall the strip is.</param>
    /// <param name="wide">How wide it is.</param>
    /// <param name="ground">Its color.</param>
    public void Write(Site site, string text, float tall, float wide, Color ground)
    {
        float cell = tall * 0.7f;
        float reach = text.Length * cell * 0.5f;
        Brush brush = new(Coating.Letters, ground, 0, 0.08f);

        for (int index = 0; index < text.Length; index++)
        {
            Strip((index * cell) - reach, ((index + 1) * cell) - reach, letters.Part(text[index]));
        }

        if (wide * 0.5f > reach + 0.01f)
        {
            Strip(-wide * 0.5f, -reach, letters.Part(' '));
            Strip(reach, wide * 0.5f, letters.Part(' '));
        }

        void Strip(float left, float right, Rect2 part)
            => site.Main.Plate(brush, new Vector3(left, tall * 0.5f, 0), new Vector3(right, tall * 0.5f, 0), new Vector3(right, -tall * 0.5f, 0), new Vector3(left, -tall * 0.5f, 0), outward, part);
    }

    /// <summary>Paints a figure on a wall.</summary>
    /// <param name="site">The frame of the wall.</param>
    /// <param name="middle">Its middle.</param>
    /// <param name="figure">The number of its picture.</param>
    /// <param name="half">Half its height.</param>
    /// <param name="tint">Its color.</param>
    public void Figure(Site site, Vector3 middle, int figure, float half, Color tint)
    {
        Rect2 part = new(new Vector2(figure % 4, figure / 4) * 0.25f, new Vector2(0.25f, 0.25f));
        site.Main.Plate(new Brush(Coating.Numerals, tint), middle + new Vector3(-half, half, 0), middle + new Vector3(half, half, 0), middle + new Vector3(half, -half, 0), middle + new Vector3(-half, -half, 0), outward, part);
    }

    /// <summary>Lays steps before a door.</summary>
    /// <param name="site">The frame of the wall, with its origin at the foot of the door.</param>
    /// <param name="step">How far below the door the ground is.</param>
    /// <param name="random">What chance is taken from.</param>
    public void Steps(Site site, float step, Random random)
    {
        int count = Math.Clamp((int)MathF.Ceiling(step / 0.2f), 1, 4);

        for (int index = 0; index < count; index++)
        {
            float high = -0.015f - (index * 0.17f);
            site.Main.Slab(new Brush(Coating.Stone, colors.Stone.Darkened(0.05f), 0, 0.03f).Varied(random), new Vector3(0, high - 0.15f, 0.27f + (index * 0.13f)), new Vector3(0.78f + (index * 0.08f), 0.15f, 0.3f + (index * 0.14f)), 0.03f, new Basis(Vector3.Up, (random.NextSingle() - 0.5f) * 0.05f), 0.015f, random.Next(999), hidden: Hidden.Below);
        }
    }

    // A door that is round at the top, in a frame of wedges.
    private void Arch(Site site, float half, float tall, Brush leaf, HouseStyle style, Random random)
    {
        float spring = tall - half;
        site.Main.Sheet(leaf, 10, 1, (u, v) =>
        {
            float x = ((u * 2) - 1) * half;
            return new Vector3(x, v * (spring + MathF.Sqrt(MathF.Max((half * half) - (x * x), 0))), 0.06f);
        }, outward, (u, v) => new Vector2(u * half * 2, -v * tall), (_, v) => 0.05f - (0.2f * (1 - v)));
        Brush frame = style.HasQuoins ? new Brush(Coating.Stone, colors.Stone, 0, 0.04f) : style.Beam;

        for (int wedge = 0; wedge < 9; wedge++)
        {
            float turn = ((wedge + 0.5f) / 9 * MathF.PI) - (MathF.PI * 0.5f);
            Vector3 way = new(MathF.Sin(turn), MathF.Cos(turn), 0);
            site.Main.Slab(frame.Varied(random), new Vector3(0, spring, 0.045f) + (way * (half + 0.09f)), new Vector3(0.108f, 0.1f, wedge == 4 ? 0.1f : 0.075f), 0.018f, new Basis(outward, -turn), 0.006f, random.Next(999), hidden: Hidden.Back);
        }

        foreach (int side in new[] { -1, 1 })
        {
            for (int stone = 0; stone < 4; stone++)
            {
                site.Main.Slab(frame.Varied(random), new Vector3(side * (half + 0.09f), (stone + 0.5f) * spring / 4, 0.045f), new Vector3(0.1f, (spring / 8) - 0.007f, 0.075f), 0.018f, null, 0.006f, random.Next(999), hidden: Hidden.Back);
            }
        }
    }

    // A few shingles on two brackets keep whoever looks for a key dry.
    private void Hood(Site site, HouseStyle style, Random random)
    {
        for (int side = -1; side <= 1; side += 2)
        {
            site.Main.Rod(style.Beam, [new(side * 0.78f, 2.12f, 0.03f), new(side * 0.78f, 2.2f, 0.34f), new(side * 0.78f, 2.52f, 0.62f)], _ => 0.04f, 6);
        }

        for (int course = 0; course < 4; course++)
        {
            float along = course / 4f;
            Vector3 low = new(0, 2.5f + (along * 0.42f), 0.74f - (along * 0.74f));
            site.Main.Slab(style.Roof.Varied(random, 0.06f), low + new Vector3(0, 0.03f, -0.09f), new Vector3(0.95f - (along * 0.05f), 0.022f, 0.15f), 0.012f, new Basis(Vector3.Right, 0.42f), 0.012f, random.Next(999));
        }
    }
}
