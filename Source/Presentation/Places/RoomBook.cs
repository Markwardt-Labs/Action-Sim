namespace Markwardt.LingeringSky;

/// <summary>Knows how everything is built that stands in rooms, and the odds and ends that lie about.</summary>
internal sealed class RoomBook
{
    private readonly PlaceColors colors = new();
    private readonly Whittler whittler = new();
    private readonly Glazier glazier = new();
    private readonly Color rope = new(0.77f, 0.66f, 0.47f);

    /// <summary>Builds something in its own frame.</summary>
    /// <param name="site">The frame of the thing.</param>
    /// <param name="fixture">The thing.</param>
    /// <param name="random">What chance is taken from.</param>
    /// <returns>Whether it knows how.</returns>
    public bool Build(Site site, Fixture fixture, Random random)
    {
        switch (fixture.Kind)
        {
            case FixtureKind.Workbench:
                Workbench(site, random);
                return true;

            case FixtureKind.Counter:
                Counter(site, fixture, random);
                return true;

            case FixtureKind.Oven:
                Oven(site, random);
                return true;

            case FixtureKind.Shelf:
                Shelf(site, fixture, random);
                return true;

            case FixtureKind.Cot:
                Cot(site, random);
                return true;

            case FixtureKind.Table:
                Table(site, random);
                return true;

            case FixtureKind.Stove:
                Stove(site);
                return true;

            case FixtureKind.Clutter:
                Clutter(site, fixture.Variant, random);
                return true;

            default:
                return fixture.Kind == FixtureKind.Globe;
        }
    }

    private void Workbench(Site site, Random random)
    {
        Brush wood = new Brush(Coating.Wood, colors.Walk).Varied(random);
        site.Main.Slab(wood, new Vector3(0, 0.86f, 0), new Vector3(1.1f, 0.045f, 0.4f), 0.018f, null, 0.01f, 5);
        site.Main.Slab(wood.Varied(random).Lit(-0.15f), new Vector3(0, 0.3f, 0), new Vector3(0.98f, 0.02f, 0.32f), 0.012f);

        foreach (int x in new[] { -1, 1 })
        {
            foreach (int z in new[] { -1, 1 })
            {
                site.Main.Beam(wood.Varied(random), new Vector3(x * 0.95f, 0, z * 0.3f), new Vector3(x * 0.95f, 0.84f, z * 0.3f), 0.1f, 0.1f, Vector3.Back, random.Next(999), 0.018f);
            }
        }

        site.Main.Slab(new Brush(Coating.Wood, colors.Beam), new Vector3(0.7f, 0.74f, 0.45f), new Vector3(0.17f, 0.13f, 0.05f), 0.02f);
        site.Fine.Rod(new Brush(Coating.Plain, colors.Iron), [new(0.7f, 0.72f, 0.48f), new(0.7f, 0.72f, 0.62f)], _ => 0.02f, 6);
        site.Fine.Rod(new Brush(Coating.Wood, colors.Walk), [new(0.6f, 0.72f, 0.6f), new(0.8f, 0.72f, 0.6f)], _ => 0.012f, 5);
        site.Main.Slab(new Brush(Coating.Wood, new Color(0.7f, 0.5f, 0.32f)), new Vector3(-0.3f, 0.945f, 0.05f), new Vector3(0.17f, 0.04f, 0.045f), 0.015f, new Basis(Vector3.Up, 0.5f));
        site.Fine.Slab(new Brush(Coating.Plain, colors.Iron), new Vector3(-0.27f, 1, 0.05f), new Vector3(0.012f, 0.035f, 0.035f), 0, new Basis(Vector3.Up, 0.5f) * new Basis(Vector3.Back, 0.5f));
        Hammer(site.In(new Vector3(0.2f, 0.92f, -0.1f), 0.9f));

        for (int index = 0; index < 5; index++)
        {
            site.Fine.Sheet(new Brush(Coating.Plain, new Color(0.88f, 0.72f, 0.48f), 0, 0.1f), 5, 1, (u, v) => new Vector3(-0.55f + (index * 0.11f), 0.93f, 0.18f) + new Vector3(MathF.Cos(u * 5) * 0.035f, (MathF.Sin(u * 5) * 0.03f) + 0.02f, v * 0.04f), Vector3.Up, null, null, true);
        }
    }

    private void Hammer(Site site)
    {
        site.Fine.Rod(new Brush(Coating.Wood, colors.Walk), [new(0, 0, -0.16f), new(0, 0, 0.14f)], _ => 0.014f, 6);
        site.Fine.Slab(new Brush(Coating.Plain, colors.Iron, 0, 0.1f), new Vector3(0, 0, 0.15f), new Vector3(0.065f, 0.022f, 0.022f), 0.01f);
    }

    private void Counter(Site site, Fixture fixture, Random random)
    {
        float half = 1.5f * fixture.Size;
        Color paint = fixture.Variant switch { 0 => new Color(0.56f, 0.62f, 0.5f), 1 => new Color(0.4f, 0.5f, 0.56f), _ => new Color(0.6f, 0.45f, 0.34f) };
        site.Main.Slab(new Brush(Coating.Wood, paint), new Vector3(0, 0.47f, 0), new Vector3(half - 0.05f, 0.47f, 0.3f), 0.02f);
        site.Main.Slab(new Brush(Coating.Wood, colors.Walk.Lightened(0.08f)), new Vector3(0, 0.965f, 0), new Vector3(half, 0.035f, 0.36f), 0.016f, null, 0.006f, 2);
        int panels = (int)(half * 2 / 0.75f);

        for (int panel = 0; panel < panels; panel++)
        {
            float x = (((panel + 0.5f) / panels * 2) - 1) * (half - 0.08f);
            site.Main.Slab(new Brush(Coating.Wood, paint.Lightened(0.1f), 0, 0.04f), new Vector3(x, 0.5f, 0.31f), new Vector3((half / panels) - 0.07f, 0.31f, 0.018f), 0.014f);
        }

        switch (fixture.Variant)
        {
            case 0:
                for (int loaf = 0; loaf < 7; loaf++)
                {
                    Loaf(site.In(new Vector3((loaf - 3) * 0.32f, 1, (loaf % 2 * 0.2f) - 0.08f), random.NextSingle() * 3), 0.8f + (random.NextSingle() * 0.5f), random);
                }

                break;

            case 1:
                Papers(site.In(new Vector3(-0.8f, 1, 0.05f), 0.2f), 7, random);
                Papers(site.In(new Vector3(0.1f, 1, -0.05f), -0.3f), 4, random);
                Scales(site.In(new Vector3(0.85f, 1, 0)));
                break;

            default:
                Coil(site.In(new Vector3(-0.85f, 1, 0)), 0.17f, 4);
                glazier.Lantern(site.In(new Vector3(0.9f, 1.02f, 0.02f)), 0.85f);
                Jar(site.In(new Vector3(0.4f, 1, -0.06f)), new Color(0.66f, 0.7f, 0.6f), 1);
                break;
        }
    }

    private void Loaf(Site site, float size, Random random)
    {
        site.Main.Lump(new Brush(Coating.Plain, new Color(0.7f, 0.48f, 0.3f), 0, 0.02f).Varied(random), new Vector3(0, 0.055f * size, 0), new Vector3(0.14f, 0.075f, 0.09f) * size, 0.05f, random.Next(99), 9, 0.25f);

        for (int cut = -1; cut <= 1; cut++)
        {
            site.Fine.Slab(new Brush(Coating.Plain, new Color(0.86f, 0.72f, 0.52f), 0, 0.08f), new Vector3(cut * 0.07f, 0.122f - (cut * cut * 0.012f), 0) * size, new Vector3(0.011f, 0.006f, 0.05f) * size, 0, new Basis(Vector3.Up, 0.4f));
        }
    }

    private void Papers(Site site, int count, Random random)
    {
        for (int sheet = 0; sheet < count; sheet++)
        {
            site.Main.Slab(new Brush(Coating.Plain, new Color(0.93f, 0.87f, 0.73f), 0, 0.06f).Varied(random, 0.08f), new Vector3((random.NextSingle() - 0.5f) * 0.05f, 0.012f + (sheet * 0.021f), (random.NextSingle() - 0.5f) * 0.05f), new Vector3(0.13f, 0.009f, 0.085f), 0, new Basis(Vector3.Up, (random.NextSingle() - 0.5f) * 0.5f));
        }

        site.Fine.Lump(new Brush(Coating.Plain, new Color(0.72f, 0.24f, 0.22f)), new Vector3(0, 0.012f + (count * 0.021f), 0), new Vector3(0.022f, 0.008f, 0.022f), 0, 1, 7);
    }

    private void Scales(Site site)
    {
        Brush brass = new(Coating.Plain, colors.Brass, 0, 0.08f);
        site.Main.Turned(brass, Vector3.Zero, [new(0.1f, 0), new(0.09f, 0.03f), new(0.02f, 0.06f), new(0.016f, 0.36f), new(0, 0.4f)], 9);
        site.Main.Rod(brass, [new(-0.2f, 0.36f, 0), new(0, 0.33f, 0), new(0.2f, 0.31f, 0)], _ => 0.01f, 5);

        foreach (int side in new[] { -1, 1 })
        {
            float high = 0.13f - (side * 0.025f);
            site.Main.Turned(brass, new Vector3(side * 0.2f, high, 0), [new(0, 0), new(0.07f, 0.015f), new(0.085f, 0.035f)], 9);
            site.Fine.Rod(brass, [new(side * 0.2f, 0.335f - (side * 0.025f), 0), new((side * 0.2f) - 0.07f, high + 0.03f, 0)], _ => 0.004f, 3, false);
            site.Fine.Rod(brass, [new(side * 0.2f, 0.335f - (side * 0.025f), 0), new((side * 0.2f) + 0.07f, high + 0.03f, 0)], _ => 0.004f, 3, false);
        }
    }

    private void Jar(Site site, Color tint, float size)
    {
        site.Main.Turned(new Brush(Coating.Plain, tint, 0, 0.06f), Vector3.Zero, [new(0.055f * size, 0), new(0.07f * size, 0.03f * size), new(0.068f * size, 0.13f * size), new(0.045f * size, 0.17f * size), new(0.05f * size, 0.19f * size)], 9);
        site.Main.Turned(new Brush(Coating.Wood, colors.Walk), new Vector3(0, 0.185f * size, 0), [new(0.05f * size, 0), new(0.045f * size, 0.03f * size), new(0, 0.032f * size)], 8);
    }

    private void Coil(Site site, float radius, int turns)
    {
        for (int turn = 0; turn < turns; turn++)
        {
            float round = radius * (1 - (turn * 0.05f));
            site.Main.Rod(new Brush(Coating.Plain, rope, 0, 0.03f * turn), [.. Enumerable.Range(0, 13).Select(index => new Vector3(MathF.Sin(index * MathF.Tau / 12) * round, 0.025f + (turn * 0.046f), MathF.Cos(index * MathF.Tau / 12) * round))], _ => 0.027f, 5, false);
        }
    }

    private void Oven(Site site, Random random)
    {
        Brush brick = new(Coating.Rubble, new Color(0.74f, 0.56f, 0.45f));
        site.Main.Slab(brick, new Vector3(0, 0.45f, 0), new Vector3(1.3f, 0.45f, 0.7f), 0.03f);
        site.Main.Slab(new Brush(Coating.Stone, colors.Stone), new Vector3(0, 0.93f, 0.04f), new Vector3(1.34f, 0.05f, 0.72f), 0.02f);
        Brush clay = new(Coating.Plaster, new Color(0.85f, 0.7f, 0.55f));
        site.Main.Lump(clay, new Vector3(0, 0.95f, -0.05f), new Vector3(1.22f, 0.98f, 0.66f), 0.04f, 3, 16, 0.98f);

        // Its mouth is an arch of brick with the embers behind it.
        site.Main.Turned(new Brush(Coating.Plain, new Color(0.98f, 0.55f, 0.24f), 4.1f), new Vector3(0, 1.0f, 0.56f), [new(0.3f, 0), new(0, 0.05f)], 16, new Basis(Vector3.Right, MathF.PI * 0.5f));

        for (int stone = 0; stone < 9; stone++)
        {
            float turn = (stone / 8f * MathF.PI) - (MathF.PI * 0.5f);
            site.Main.Slab(new Brush(Coating.Stone, new Color(0.72f, 0.5f, 0.4f)).Varied(random), new Vector3(MathF.Sin(turn) * 0.38f, 1 + (MathF.Cos(turn) * 0.38f), 0.6f), new Vector3(0.062f, 0.1f, 0.07f), 0.016f, new Basis(Vector3.Back, -turn), 0.006f, random.Next(99));
        }

        site.Main.Slab(clay.Lit(-0.05f), new Vector3(0.55f, 2.2f, -0.32f), new Vector3(0.24f, 0.65f, 0.22f), 0.03f, null, 0.02f, 4);
        site.Fine.Rod(new Brush(Coating.Wood, colors.Walk), [new(-0.95f, 0.05f, 0.82f), new(-0.8f, 2, 0.62f)], _ => 0.018f, 5);
        site.Fine.Slab(new Brush(Coating.Wood, colors.Walk), new Vector3(-0.785f, 2.1f, 0.61f), new Vector3(0.12f, 0.18f, 0.012f), 0, new Basis(Vector3.Back, -0.08f));
    }

    private void Shelf(Site site, Fixture fixture, Random random)
    {
        float half = fixture.Size * 0.5f;
        Brush wood = new Brush(Coating.Wood, colors.Beam.Lightened(0.12f)).Varied(random);
        bool isLost = fixture.Variant == 4;
        float[] boards = isLost ? [0] : [0, 0.48f];

        foreach (float high in boards)
        {
            site.Main.Slab(wood.Varied(random), new Vector3(0, high - 0.02f, 0.09f), new Vector3(half, 0.022f, 0.15f), 0.012f, null, 0.006f, random.Next(99));

            foreach (int side in new[] { -1, 1 })
            {
                site.Main.Beam(wood, new Vector3(side * (half - 0.14f), high - 0.24f, -0.03f), new Vector3(side * (half - 0.14f), high - 0.04f, 0.18f), 0.045f, 0.04f, Vector3.Right, 1);
            }

            for (float x = -half + 0.14f; x < half - 0.1f; x += 0.21f + (random.NextSingle() * 0.09f))
            {
                // Between the things nobody has asked for, one place is kept free, and so are three on the shelf in the hulk.
                if ((isLost && MathF.Abs(x) < 0.36f) || (fixture.Variant == 5 && high == 0 && MathF.Abs(MathF.Abs(x) - 0.475f) > 0.12f))
                {
                    continue;
                }

                Thing(site.In(new Vector3(x, high, 0.09f), (random.NextSingle() - 0.5f) * 0.6f), fixture.Variant, random);
            }
        }
    }

    private void Thing(Site site, int variant, Random random)
    {
        float chance = random.NextSingle();
        Color[] glazes = [new(0.52f, 0.62f, 0.6f), new(0.8f, 0.62f, 0.4f), new(0.7f, 0.42f, 0.34f), new(0.62f, 0.64f, 0.46f)];

        if (variant == 0 && chance < 0.65f)
        {
            Loaf(site, 0.95f, random);
        }
        else if (variant == 2 && chance < 0.7f)
        {
            Papers(site, random.Next(2, 8), random);
        }
        else if (variant == 3 && chance < 0.35f)
        {
            Coil(site, 0.1f, 3);
        }
        else if (variant == 4 && chance < 0.5f)
        {
            // Things people left behind: small bags and boxes.
            Color tint = glazes[random.Next(4)].Darkened(0.15f);
            float tall = 0.08f + (random.NextSingle() * 0.07f);
            site.Main.Slab(new Brush(Coating.Canvas, tint), new Vector3(0, tall, 0), new Vector3(0.12f, tall, 0.07f), 0.025f, null, 0.006f, random.Next(99));
            site.Fine.Rod(new Brush(Coating.Plain, colors.Beam), [new(-0.05f, tall * 2, 0), new(0, (tall * 2) + 0.05f, 0), new(0.05f, tall * 2, 0)], _ => 0.009f, 5, false);
        }
        else if (chance < 0.86f)
        {
            Jar(site, glazes[random.Next(4)], 0.85f + (random.NextSingle() * 0.5f));
        }
        else
        {
            site.Main.Slab(new Brush(Coating.Wood, colors.Walk).Varied(random), new Vector3(0, 0.07f, 0), new Vector3(0.09f, 0.07f, 0.075f), 0.012f);
        }
    }

    private void Cot(Site site, Random random)
    {
        Brush wood = new Brush(Coating.Wood, colors.Beam.Lightened(0.08f)).Varied(random);

        foreach (int end in new[] { -1, 1 })
        {
            float tall = end < 0 ? 0.92f : 0.62f;
            site.Main.Slab(wood, new Vector3(0, tall * 0.55f, end * 1.02f), new Vector3(0.46f, tall * 0.4f, 0.03f), 0.016f);

            foreach (int side in new[] { -1, 1 })
            {
                site.Main.Turned(wood, new Vector3(side * 0.47f, 0, end * 1.02f), [new(0.04f, 0), new(0.045f, tall), new(0.03f, tall + 0.02f), new(0.05f, tall + 0.07f), new(0, tall + 0.12f)], 8);
            }
        }

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Slab(wood, new Vector3(side * 0.47f, 0.28f, 0), new Vector3(0.025f, 0.08f, 1), 0.012f);
        }

        site.Main.Slab(new Brush(Coating.Canvas, new Color(0.9f, 0.84f, 0.7f)), new Vector3(0, 0.38f, 0), new Vector3(0.45f, 0.1f, 0.98f), 0.06f, null, 0.012f, 2);
        Color cover = new[] { new Color(0.66f, 0.38f, 0.34f), new Color(0.42f, 0.52f, 0.58f), new Color(0.64f, 0.58f, 0.36f) }[random.Next(3)];
        site.Main.Sheet(new Brush(Coating.Canvas, cover), 8, 8, (u, v) =>
        {
            float x = (u - 0.5f) * 2;
            float drop = MathF.Max(MathF.Abs(x) - 0.84f, 0) * 1.9f;
            return new Vector3(Math.Clamp(x * 0.56f, -0.49f, 0.49f), 0.5f - drop + (0.014f * MathF.Sin((u * 13) + (v * 9))), -0.36f + (v * 1.34f));
        }, Vector3.Up, null, (u, v) => (0.1f * MathF.Sin((u * 13) + (v * 9))) + ((int)(u * 5) + (int)(v * 6) is var patch && patch % 2 == 0 ? 0.08f : -0.06f), true);
        site.Main.Lump(new Brush(Coating.Canvas, new Color(0.94f, 0.9f, 0.8f), 0, 0.06f), new Vector3(0, 0.53f, -0.72f), new Vector3(0.36f, 0.09f, 0.2f), 0.05f, 4, 12);
    }

    private void Table(Site site, Random random)
    {
        Brush wood = new Brush(Coating.Wood, colors.Walk.Darkened(0.05f)).Varied(random);
        site.Main.Turned(wood, Vector3.Zero, [new(0.53f, 0.7f), new(0.55f, 0.72f), new(0.55f, 0.745f), new(0.53f, 0.755f)], 20);
        whittler.Top(site, wood with { Coating = Coating.Boards, IsTurned = false }, 0.532f, 0.756f);
        site.Main.Turned(wood.Lit(-0.15f), Vector3.Zero, [new(0.06f, 0.05f), new(0.05f, 0.3f), new(0.08f, 0.42f), new(0.05f, 0.7f)], 9);

        for (int foot = 0; foot < 3; foot++)
        {
            float turn = (foot * MathF.Tau / 3) + 0.4f;
            Vector3 way = new(MathF.Sin(turn), 0, MathF.Cos(turn));
            site.Main.Rod(wood.Lit(-0.1f), [(way * 0.03f) + new Vector3(0, 0.22f, 0), (way * 0.24f) + new Vector3(0, 0.12f, 0), way * 0.38f], share => 0.04f - (share * 0.01f), 6);
        }

        site.Main.Turned(new Brush(Coating.Plain, new Color(0.9f, 0.84f, 0.72f), 0, 0.08f), new Vector3(0.16f, 0.757f, 0.1f), [new(0.03f, 0), new(0.045f, 0.03f), new(0.05f, 0.08f), new(0.042f, 0.08f), new(0, 0.03f)], 10);
        site.Main.Turned(new Brush(Coating.Plain, new Color(0.46f, 0.58f, 0.6f), 0, 0.06f), new Vector3(-0.13f, 0.757f, -0.05f), [new(0.06f, 0), new(0.1f, 0.06f), new(0.085f, 0.13f), new(0.03f, 0.16f), new(0, 0.175f)], 11);
        site.Fine.Rod(new Brush(Coating.Plain, new Color(0.46f, 0.58f, 0.6f)), [new(-0.05f, 0.8f, -0.02f), new(0.02f, 0.85f, 0.01f), new(0.03f, 0.9f, 0.015f)], share => 0.018f - (share * 0.006f), 6);
    }

    private void Stove(Site site)
    {
        Brush iron = new(Coating.Plain, colors.Iron, 0, 0.02f);
        site.Main.Turned(iron, Vector3.Zero, [new(0.3f, 0.12f), new(0.35f, 0.2f), new(0.31f, 0.5f), new(0.33f, 0.86f), new(0.37f, 0.92f), new(0.36f, 0.97f), new(0, 1)], 14);

        for (int foot = 0; foot < 4; foot++)
        {
            float turn = (foot + 0.5f) * MathF.PI * 0.5f;
            site.Main.Rod(iron, [new(MathF.Sin(turn) * 0.24f, 0.18f, MathF.Cos(turn) * 0.24f), new(MathF.Sin(turn) * 0.32f, 0, MathF.Cos(turn) * 0.32f)], _ => 0.03f, 6);
        }

        site.Main.Slab(iron.Lit(0.1f), new Vector3(0, 0.46f, 0.315f), new Vector3(0.15f, 0.12f, 0.025f), 0.02f);

        for (int slit = 0; slit < 4; slit++)
        {
            site.Main.Slab(new Brush(Coating.Plain, new Color(1, 0.55f, 0.24f), 4.3f), new Vector3((slit - 1.5f) * 0.062f, 0.46f, 0.336f), new Vector3(0.013f, 0.07f, 0.008f), 0);
        }

        site.Main.Rod(iron, [new(0, 0.96f, -0.1f), new(0, 1.9f, -0.1f), new(0, 2.06f, -0.16f), new(0, 2.1f, -0.42f)], _ => 0.07f, 9, false);
        site.Main.Turned(new Brush(Coating.Plain, new Color(0.62f, 0.4f, 0.32f), 0, 0.06f), new Vector3(0.1f, 0.995f, 0.08f), [new(0.1f, 0), new(0.12f, 0.06f), new(0.08f, 0.14f), new(0, 0.17f)], 10);
    }

    private void Clutter(Site site, int variant, Random random)
    {
        Brush wood = new(Coating.Wood, colors.Walk);

        switch (variant)
        {
            case 1:
                // A broken box, a boot and a few bottles that have rolled away.
                site.Main.Slab(wood.Varied(random), new Vector3(0, 0.16f, 0), new Vector3(0.3f, 0.16f, 0.22f), 0.014f, new Basis(Vector3.Up, 0.3f) * new Basis(Vector3.Back, 0.12f), 0.02f, 4);
                site.Main.Slab(wood.Varied(random), new Vector3(0.45f, 0.03f, 0.2f), new Vector3(0.32f, 0.018f, 0.07f), 0.01f, new Basis(Vector3.Up, -0.7f));

                for (int bottle = 0; bottle < 3; bottle++)
                {
                    site.Main.Turned(new Brush(Coating.Plain, new Color(0.4f, 0.55f, 0.46f), 0, 0.1f), new Vector3(-0.4f - (bottle * 0.14f), 0.06f, 0.3f - (bottle * 0.21f)), [new(0, 0), new(0.055f, 0), new(0.055f, 0.16f), new(0.02f, 0.22f), new(0.022f, 0.29f), new(0, 0.29f)], 9, new Basis(Vector3.Up, bottle * 1.3f) * new Basis(Vector3.Right, bottle == 1 ? 0 : MathF.PI * 0.5f));
                }

                Boot(site.In(new Vector3(0.12f, 0, 0.42f), 2.2f));
                break;

            case 2:
                site.Main.Slab(wood.Varied(random), new Vector3(-0.2f, 0.2f, -0.05f), new Vector3(0.26f, 0.2f, 0.2f), 0.016f, new Basis(Vector3.Up, 0.15f), 0.01f, 6);
                site.Main.Slab(wood.Varied(random, 0.2f), new Vector3(-0.18f, 0.52f, -0.04f), new Vector3(0.18f, 0.12f, 0.15f), 0.014f, new Basis(Vector3.Up, -0.3f), 0.01f, 7);
                site.Main.Turned(wood.Varied(random), new Vector3(0.34f, 0, 0.1f), [new(0, 0), new(0.12f, 0), new(0.16f, 0.27f), new(0.14f, 0.27f), new(0.12f, 0.05f), new(0, 0.04f)], 10);
                site.Main.Rod(wood.Varied(random), [new(0.55f, 0, -0.1f), new(0.42f, 1.35f, -0.28f)], _ => 0.018f, 6);
                site.Main.Turned(new Brush(Coating.Thatch, new Color(0.74f, 0.6f, 0.38f)), new Vector3(0.56f, 0, -0.09f), [new(0.13f, 0), new(0.09f, 0.18f), new(0.03f, 0.32f)], 8, new Basis(Vector3.Back, 0.1f));
                break;

            case 3:
                // Sacks of flour, one of them tired.
                foreach ((float x, float y, float z, float lean) in new[] { (-0.28f, 0f, 0f, 0f), (0.24f, 0, 0.05f, 0.1f), (-0.02f, 0.42f, -0.02f, 1.35f) })
                {
                    Site sack = site.In(new Transform3D(new Basis(Vector3.Up, x * 3) * new Basis(Vector3.Back, lean), new Vector3(x + (lean > 1 ? 0.2f : 0), y + (lean > 1 ? 0.14f : 0), z)));
                    sack.Main.Lump(new Brush(Coating.Canvas, colors.Canvas).Varied(random), new Vector3(0, 0.26f, 0), new Vector3(0.24f, 0.3f, 0.2f), 0.09f, random.Next(99), 11, 0.16f);
                    sack.Main.Turned(new Brush(Coating.Canvas, colors.Canvas, 0, 0.05f), new Vector3(0, 0.52f, 0), [new(0.07f, 0), new(0.045f, 0.05f), new(0.09f, 0.14f), new(0.02f, 0.11f)], 9);
                }

                break;

            default:
                Coil(site.In(new Vector3(-0.15f, 0, 0)), 0.27f, 4);
                site.Main.Rod(wood.Varied(random), [new(0.24f, 0.05f, -0.55f), new(0.32f, 0.07f, 0.95f)], _ => 0.026f, 6);
                site.Main.Slab(wood.Varied(random), new Vector3(0.34f, 0.075f, 1.2f), new Vector3(0.08f, 0.012f, 0.27f), 0.01f, new Basis(Vector3.Up, 0.05f));
                site.Main.Turned(wood.Varied(random), new Vector3(0.05f, 0, -0.5f), [new(0, 0), new(0.12f, 0), new(0.16f, 0.27f), new(0.14f, 0.27f), new(0.12f, 0.05f), new(0, 0.04f)], 10);
                break;
        }
    }

    private void Boot(Site site)
    {
        Brush leather = new(Coating.Plain, new Color(0.42f, 0.28f, 0.22f), 0, 0.05f);
        site.Main.Rod(leather, [new(0, 0.05f, 0), new(0, 0.18f, -0.01f), new(0.02f, 0.32f, -0.02f)], share => 0.055f + (share * 0.02f), 8, false);
        site.Main.Lump(leather, new Vector3(0, 0.045f, 0.09f), new Vector3(0.055f, 0.05f, 0.12f), 0, 1, 8);
    }
}
