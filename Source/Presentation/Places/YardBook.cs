namespace Markwardt.LingeringSky;

/// <summary>Knows how the things are built that people leave standing in lanes, gardens and fields.</summary>
internal sealed class YardBook
{
    private readonly PlaceColors colors = new();
    private readonly Color straw = new(0.86f, 0.72f, 0.42f);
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
            case FixtureKind.Parlor:
                Parlor(site, random);
                return true;

            case FixtureKind.Hives:
                Hives(site, random);
                return true;

            case FixtureKind.Scarecrow:
                Scarecrow(site, random);
                return true;

            case FixtureKind.Stook:
                Stook(site.In(new Transform3D(Basis.FromScale(Vector3.One * fixture.Size), Vector3.Zero)), fixture.Variant, random);
                return true;

            case FixtureKind.Haycock:
                Haycock(site.In(new Transform3D(Basis.FromScale(Vector3.One * fixture.Size), Vector3.Zero)), random);
                return true;

            case FixtureKind.Millstone:
                Millstone(site);
                return true;

            case FixtureKind.Stump:
                Stump(site.In(new Transform3D(Basis.FromScale(Vector3.One * fixture.Size), Vector3.Zero)), fixture.Variant, random);
                return true;

            case FixtureKind.Log:
                Log(site, fixture.Size, random);
                return true;

            case FixtureKind.Hearth:
                Hearth(site, random);
                return true;

            case FixtureKind.Milestone:
                Milestone(site, fixture.Variant);
                return true;

            case FixtureKind.Pump:
                Pump(site, random);
                return true;

            case FixtureKind.Bunting:
                Bunting(site, fixture.Size, random);
                return true;

            case FixtureKind.Baskets:
                Baskets(site, fixture.Variant, random);
                return true;

            case FixtureKind.Dovecote:
                Dovecote(site, random);
                return true;

            case FixtureKind.Frame:
                Frame(site, random);
                return true;

            default:
                return false;
        }
    }

    // Leaves and flowers around a middle, each turned away from it.
    private void Tuft(Site site, Vector3 middle, float radius, int count, Color leaf, Color bloom, Random random)
    {
        for (int index = 0; index < count; index++)
        {
            float high = 1 - ((index + 0.5f) * 1.7f / count);
            float round = MathF.Sqrt(MathF.Max(1 - (high * high), 0));
            float turn = index * 2.4f;
            Vector3 way = new(MathF.Sin(turn) * round, high, MathF.Cos(turn) * round);
            Vector3 across = MathF.Abs(way.Y) > 0.95f ? Vector3.Right : Vector3.Up.Cross(way).Normalized();
            bool isBloom = index % 2 == 0;
            site.Main.Card(isBloom ? Spray.Flowers : Spray.Bunch, (isBloom ? bloom : leaf).Lightened(random.NextSingle() * 0.08f), middle + (way * radius * 0.62f), across * radius * 0.62f, way.Cross(across).Normalized() * -radius * 0.62f, way, 0.1f * high, 0.006f, 0.02f, 0.22f);
        }
    }

    private void Parlor(Site site, Random random)
    {
        Brush wood = new Brush(Coating.Wood, colors.Walk).Varied(random);
        site.Main.Turned(wood, new Vector3(0, 0.7f, 0), [new(0, 0), new(0.5f, 0), new(0.52f, 0.02f), new(0.5f, 0.045f), new(0, 0.045f)], 16);
        site.Main.Turned(new Brush(Coating.Wood, colors.Beam), Vector3.Zero, [new(0.26f, 0), new(0.24f, 0.05f), new(0.07f, 0.1f), new(0.055f, 0.4f), new(0.09f, 0.6f), new(0.2f, 0.7f)], 9);

        for (int index = 0; index < 3; index++)
        {
            float turn = index * 2.094f;
            Site stool = site.In(new Vector3(MathF.Sin(turn) * 0.95f, 0, MathF.Cos(turn) * 0.95f), turn + random.NextSingle());
            stool.Main.Turned(wood.Varied(random), new Vector3(0, 0.41f, 0), [new(0, 0), new(0.18f, 0), new(0.19f, 0.02f), new(0.17f, 0.045f), new(0, 0.04f)], 11);

            for (int leg = 0; leg < 3; leg++)
            {
                Vector3 way = new(MathF.Sin(leg * 2.094f), 0, MathF.Cos(leg * 2.094f));
                stool.Main.Rod(new Brush(Coating.Wood, colors.Beam), [way * 0.17f, (way * 0.1f) + new Vector3(0, 0.42f, 0)], _ => 0.02f, 5);
            }
        }

        Site top = site.In(new Vector3(0, 0.745f, 0), 0.3f);
        top.Fine.Slab(new Brush(Coating.Wood, colors.Canvas.Darkened(0.08f)), new Vector3(0, 0.012f, 0), new Vector3(0.2f, 0.012f, 0.2f), 0.004f);

        for (int index = 0; index < 13; index++)
        {
            Color piece = index % 2 == 0 ? new Color(0.7f, 0.34f, 0.27f) : new Color(0.36f, 0.42f, 0.46f);
            top.Fine.Turned(new Brush(Coating.Plain, piece), new Vector3(((index * 5 % 6) - 2.5f) * 0.062f, 0.024f, ((index * 7 % 5) - 2) * 0.07f), [new(0.022f, 0), new(0.024f, 0.012f), new(0.01f, 0.03f), new(0.015f, 0.045f), new(0, 0.055f)], 7);
        }

        foreach ((float x, float z) in new[] { (0.34f, 0.12f), (-0.2f, -0.33f) })
        {
            top.Fine.Turned(new Brush(Coating.Plain, new Color(0.5f, 0.6f, 0.62f)), new Vector3(x, 0, z), [new(0.034f, 0), new(0.042f, 0.08f), new(0.036f, 0.08f), new(0.03f, 0.02f), new(0, 0.02f)], 9);
        }
    }

    private void Hives(Site site, Random random)
    {
        Brush wood = new Brush(Coating.Wood, colors.Walk).Varied(random);
        site.Main.Slab(wood, new Vector3(0, 0.42f, 0), new Vector3(1.15f, 0.03f, 0.31f), 0.012f);

        foreach (int side in new[] { -1, 1 })
        {
            foreach (int end in new[] { -1, 1 })
            {
                site.Main.Slab(wood.Varied(random), new Vector3(side * 0.95f, 0.18f, end * 0.22f), new Vector3(0.045f, 0.22f, 0.045f), 0.01f);
            }
        }

        foreach (float x in new[] { -0.74f, 0f, 0.74f })
        {
            for (int ring = 0; ring < 6; ring++)
            {
                float round = 0.27f * MathF.Sqrt(1 - MathF.Pow(ring / 6.4f, 2.4f));
                site.Main.Turned(new Brush(Coating.Thatch, straw, 0, 0.02f * ring).Varied(random, 0.06f), new Vector3(x, 0.45f + (ring * 0.082f), 0), [new(round - 0.02f, 0), new(round + 0.008f, 0.04f), new(round - 0.025f, 0.085f)], 12, null, [-0.2f, 0.1f, -0.05f]);
            }

            site.Main.Lump(new Brush(Coating.Thatch, straw, 0, 0.1f), new Vector3(x, 0.93f, 0), new Vector3(0.11f, 0.06f, 0.11f), 0, 1, 9);
            site.Main.Lump(new Brush(Coating.Plain, new Color(0.28f, 0.2f, 0.17f)), new Vector3(x, 0.5f, 0.255f), new Vector3(0.05f, 0.032f, 0.025f), 0, 1, 8);
        }
    }

    private void Scarecrow(Site site, Random random)
    {
        Brush pole = new(Coating.Bark, colors.Walk);
        site.Main.Rod(pole.Varied(random), [new(0, -0.4f, 0), new(0, 1.75f, 0)], _ => 0.04f, 6);
        site.Main.Rod(pole.Varied(random), [new(-0.82f, 1.34f, 0), new(0.82f, 1.4f, 0)], _ => 0.03f, 6);
        Color coat = new[] { new Color(0.44f, 0.5f, 0.58f), new Color(0.6f, 0.42f, 0.34f), new Color(0.5f, 0.53f, 0.38f) }[random.Next(3)];
        Brush cloth = new(Coating.Canvas, coat);
        site.Main.Sheet(cloth, 14, 5, (u, v) =>
        {
            float turn = u * MathF.Tau;
            float round = 0.2f + (v * 0.16f) + (0.03f * MathF.Sin((u * 25) + (v * 2)) * v);
            return new Vector3(MathF.Sin(turn) * round, 1.42f - (v * 0.82f), MathF.Cos(turn) * round * 0.72f);
        }, Vector3.Back, null, (u, v) => (0.1f * MathF.Sin(u * 25) * v) - (0.1f * v), true, null, (_, v) => -0.002f - (0.05f * v * v));

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Rod(cloth.Lit(-0.03f), [new(side * 0.12f, 1.36f, 0), new(side * 0.44f, 1.36f, 0), new(side * 0.7f, 1.3f, 0.02f)], share => 0.105f - (share * 0.02f), 8);

            for (int stalk = 0; stalk < 5; stalk++)
            {
                site.Fine.Rod(new Brush(Coating.Plain, straw), [new(side * 0.68f, 1.31f, 0), new(side * (0.86f + (random.NextSingle() * 0.08f)), 1.2f + (stalk * 0.045f), (stalk - 2) * 0.03f)], _ => 0.009f, 3, false);
            }
        }

        site.Main.Lump(new Brush(Coating.Canvas, colors.Canvas), new Vector3(0, 1.72f, 0), new Vector3(0.17f, 0.2f, 0.17f), 0.05f, 4, 11);

        foreach (int side in new[] { -1, 1 })
        {
            site.Fine.Lump(new Brush(Coating.Plain, new Color(0.26f, 0.22f, 0.26f)), new Vector3(side * 0.062f, 1.75f, 0.158f), new Vector3(0.022f, 0.026f, 0.012f), 0, 1, 7);
        }

        site.Fine.Rod(new Brush(Coating.Plain, new Color(0.45f, 0.28f, 0.24f)), [new(-0.07f, 1.65f, 0.158f), new(0, 1.63f, 0.17f), new(0.075f, 1.66f, 0.156f)], _ => 0.008f, 4);
        site.Main.Turned(new Brush(Coating.Thatch, straw.Darkened(0.08f)), new Vector3(0, 1.83f, 0), [new(0.36f, -0.02f), new(0.33f, 0.02f), new(0.17f, 0.04f), new(0.13f, 0.2f), new(0, 0.22f)], 12, new Basis(Vector3.Right, -0.1f), [-0.2f, 0.1f, -0.1f, 0.12f, 0.15f]);
        site.Main.Turned(new Brush(Coating.Thatch, straw.Darkened(0.3f), 0, -0.2f), new Vector3(0, 1.805f, 0), [new(0, 0), new(0.35f, 0)], 12, new Basis(Vector3.Right, -0.1f));
        site.Main.Turned(new Brush(Coating.Plain, new Color(0.7f, 0.36f, 0.28f)), new Vector3(0, 1.46f, 0), [new(0.13f, 0), new(0.15f, 0.05f), new(0.11f, 0.1f)], 10);
    }

    private void Stook(Site site, int variant, Random random)
    {
        // Grain in the fields, reed on the shore.
        Color tint = variant % 2 == 0 ? straw : new Color(0.7f, 0.66f, 0.42f);

        for (int sheaf = 0; sheaf < 6; sheaf++)
        {
            float turn = (sheaf * MathF.Tau / 6) + (random.NextSingle() * 0.2f);
            Vector3 way = new(MathF.Sin(turn), 0, MathF.Cos(turn));
            Vector3 foot = way * 0.38f;
            Vector3 head = (way * 0.07f) + new Vector3(0, 1.12f, 0);
            Brush brush = new Brush(Coating.Thatch, tint).Varied(random, 0.09f);
            site.Main.Rod(brush, [foot, foot.Lerp(head, 0.55f), head, head + (way * 0.08f) + new Vector3(0, 0.22f, 0)], share => share < 0.4f ? 0.17f - (share * 0.14f) : share < 0.8f ? 0.1f : 0.15f, 8, true, share => (share * 0.3f) - 0.2f);
            site.Fine.Card(Spray.Seeds, tint, head + (way * 0.12f) + new Vector3(0, 0.22f, 0), new Vector3(way.Z, 0, -way.X) * 0.26f, new Vector3(0, 0.24f, 0) + (way * 0.08f), way, 0.12f, 0.01f, 0.04f, 0.15f);
        }

        site.Main.Turned(new Brush(Coating.Plain, rope), new Vector3(0, 0.68f, 0), [new(0.285f, 0), new(0.3f, 0.025f), new(0.27f, 0.05f)], 12);
    }

    private void Haycock(Site site, Random random)
    {
        int seed = random.Next(999);
        site.Main.Rod(new Brush(Coating.Bark, colors.Walk), [new(0, 1, 0), new(0.06f, 2.15f, 0.02f)], _ => 0.034f, 6);
        site.Main.Turned(new Brush(Coating.Thatch, straw.Lerp(colors.Meadow, 0.12f)), Vector3.Zero, [new(1.14f, -0.1f), new(1.18f, 0.24f), new(1.06f, 0.7f), new(0.78f, 1.2f), new(0.4f, 1.58f), new(0.08f, 1.74f), new(0, 1.74f)], 16, null, [-0.34f, -0.08f, 0.04f, 0.1f, 0.14f, 0.16f, 0.16f]);

        for (int index = 0; index < 22; index++)
        {
            float turn = index * 2.4f;
            float high = 0.08f + (index / 22f * 1.3f);
            float round = 1.16f - (0.42f * high * high);
            Vector3 way = new(MathF.Sin(turn), 0.35f, MathF.Cos(turn));
            site.Main.Card(Spray.Tuft, straw.Darkened(((seed + index) % 4) * 0.03f), new Vector3(MathF.Sin(turn) * round, high, MathF.Cos(turn) * round), new Vector3(way.Z, 0, -way.X) * 0.34f, new Vector3(-way.X * 0.1f, 0.24f, -way.Z * 0.1f), way.Normalized(), 0.05f, 0, 0.02f, 0.2f);
        }
    }

    private void Millstone(Site site)
    {
        Brush stone = new(Coating.Stone, colors.Stone.Darkened(0.08f));
        ReadOnlySpan<Vector2> outline = [new(0.09f, 0.1f), new(0.09f, -0.1f), new(0.6f, -0.1f), new(0.63f, -0.07f), new(0.63f, 0.07f), new(0.6f, 0.1f), new(0.09f, 0.1f)];
        float[] light = [-0.3f, -0.2f, 0, 0.05f, 0.05f, 0.05f, -0.05f];
        site.Main.Turned(stone, new Vector3(0, 0.1f, -0.1f), outline, 20, null, light);
        site.Main.Turned(stone.Lit(-0.03f), new Vector3(0.1f, 0.64f, 0.3f), outline, 20, new Basis(Vector3.Up, 0.2f) * new Basis(Vector3.Right, 1.2f), light);

        for (int groove = 0; groove < 10; groove++)
        {
            float turn = groove * MathF.Tau / 10;
            site.Fine.Slab(stone.Lit(-0.3f), new Vector3(MathF.Sin(turn) * 0.34f, 0.2f, -0.1f + (MathF.Cos(turn) * 0.34f)), new Vector3(0.012f, 0.004f, 0.22f), 0, new Basis(Vector3.Up, turn + 0.3f));
        }
    }

    private void Stump(Site site, int variant, Random random)
    {
        site.Main.Turned(new Brush(Coating.Bark, colors.Bark).Varied(random), Vector3.Zero, [new(0.52f, -0.1f), new(0.4f, 0.09f), new(0.35f, 0.4f), new(0.33f, 0.44f)], 11, null, [-0.3f, -0.05f, 0.08f, 0.1f]);
        site.Main.Turned(new Brush(Coating.Wood, new Color(0.84f, 0.7f, 0.5f)), new Vector3(0, 0.44f, 0), [new(0.33f, 0), new(0.18f, 0.008f), new(0, 0.01f)], 11, null, [-0.05f, 0.1f, -0.05f]);

        for (int root = 0; root < 4; root++)
        {
            float turn = (root * 1.6f) + random.NextSingle();
            Vector3 way = new(MathF.Sin(turn), 0, MathF.Cos(turn));
            site.Main.Rod(new Brush(Coating.Bark, colors.Bark), [(way * 0.28f) + new Vector3(0, 0.16f, 0), way * 0.55f, (way * 0.8f) + new Vector3(0, -0.12f, 0)], share => 0.11f - (share * 0.07f), 6);
        }

        if (variant % 2 == 1)
        {
            site.Main.Rod(new Brush(Coating.Wood, colors.Walk), [new(0.04f, 0.5f, 0), new(-0.42f, 0.98f, 0.06f)], _ => 0.02f, 6);
            site.Main.Slab(new Brush(Coating.Plain, new Color(0.6f, 0.62f, 0.66f)), new Vector3(0.05f, 0.5f, 0), new Vector3(0.09f, 0.075f, 0.018f), 0.012f, new Basis(Vector3.Back, 0.8f));

            for (int split = 0; split < 5; split++)
            {
                float turn = split * 1.3f;
                site.Main.Slab(new Brush(Coating.Wood, new Color(0.8f, 0.64f, 0.45f)).Varied(random), new Vector3(MathF.Sin(turn) * 0.85f, 0.05f, MathF.Cos(turn) * 0.85f), new Vector3(0.055f, 0.05f, 0.18f), 0.016f, new Basis(Vector3.Up, random.NextSingle() * 3), 0.02f, split);
            }
        }
    }

    private void Log(Site site, float size, Random random)
    {
        float half = 1.6f * size;
        Brush cut = new(Coating.Wood, new Color(0.84f, 0.7f, 0.5f));
        site.Main.Rod(new Brush(Coating.Bark, colors.Bark).Varied(random), [new(-half, 0.24f, 0), new(0, 0.25f, 0.05f), new(half, 0.22f, 0)], share => 0.27f - (0.05f * share), 10, false);

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Turned(cut, new Vector3(side * half, side < 0 ? 0.24f : 0.22f, 0), [new(side < 0 ? 0.27f : 0.22f, 0), new(0, 0.01f)], 10, new Basis(Vector3.Back, side * -MathF.PI * 0.5f));
        }

        site.Main.Rod(new Brush(Coating.Bark, colors.Bark), [new(0.3f * size, 0.4f, 0), new(0.42f * size, 0.72f, 0.16f)], share => 0.06f - (share * 0.02f), 6);
        site.Main.Lump(new Brush(Coating.Grass, new Color(0.5f, 0.56f, 0.28f)), new Vector3(-0.5f * size, 0.38f, 0.02f), new Vector3(0.5f, 0.12f, 0.2f), 0.14f, 6, 9);

        for (int index = 0; index < 4; index++)
        {
            site.Fine.Card(Spray.Weed, new Color(0.5f, 0.56f, 0.3f), new Vector3((index - 1.5f) * 0.8f * size, 0.16f, index % 2 == 0 ? 0.32f : -0.32f), new Vector3(0.22f, 0, 0), new Vector3(0, 0.2f, 0), index % 2 == 0 ? Vector3.Back : Vector3.Forward, 0, 0, 0.03f);
        }
    }

    private void Hearth(Site site, Random random)
    {
        site.Main.Lump(new Brush(Coating.Earth, new Color(0.34f, 0.31f, 0.32f)), Vector3.Zero, new Vector3(0.52f, 0.07f, 0.52f), 0.1f, 3, 12, 0.5f);

        for (int index = 0; index < 11; index++)
        {
            float turn = index * MathF.Tau / 11;
            site.Main.Lump(new Brush(Coating.Rock, new Color(0.6f, 0.56f, 0.53f)).Varied(random), new Vector3(MathF.Sin(turn) * 0.58f, 0.06f, MathF.Cos(turn) * 0.58f), new Vector3(0.17f, 0.12f, 0.14f) * (0.8f + (random.NextSingle() * 0.4f)), 0.16f, random.Next(999), 7, 0, new Basis(Vector3.Up, turn));
        }

        for (int index = 0; index < 4; index++)
        {
            float turn = (index * 1.55f) + 0.2f;
            Vector3 way = new(MathF.Sin(turn), 0, MathF.Cos(turn));
            site.Main.Rod(new Brush(Coating.Bark, new Color(0.28f, 0.24f, 0.25f)).Varied(random), [(way * 0.42f) + new Vector3(0, 0.07f, 0), new Vector3(0, 0.2f, 0) - (way * 0.05f)], _ => 0.042f, 6);
        }
    }

    private void Milestone(Site site, int variant)
    {
        site.Main.Slab(new Brush(Coating.Stone, colors.Stone.Darkened(0.05f)), new Vector3(0, 0.2f, 0), new Vector3(0.19f, 0.36f, 0.1f), 0.04f, new Basis(Vector3.Back, ((variant % 3) - 1) * 0.05f), 0.02f, variant);
        site.Main.Turned(new Brush(Coating.Stone, colors.Stone, 0, 0.08f), new Vector3(0, 0.54f, 0), [new(0, -0.095f), new(0.185f, -0.095f), new(0.19f, 0), new(0.185f, 0.095f), new(0, 0.095f)], 14, new Basis(Vector3.Right, MathF.PI * 0.5f));
        site.Main.Lump(new Brush(Coating.Grass, new Color(0.5f, 0.56f, 0.3f)), new Vector3(0.08f, 0.68f, -0.03f), new Vector3(0.1f, 0.04f, 0.08f), 0.12f, variant, 8);

        for (int notch = 0; notch <= variant % 5; notch++)
        {
            site.Fine.Slab(new Brush(Coating.Plain, new Color(0.42f, 0.37f, 0.35f)), new Vector3((notch - (variant % 5 * 0.5f)) * 0.05f, 0.42f, 0.103f), new Vector3(0.009f, 0.07f, 0.004f), 0);
        }
    }

    private void Pump(Site site, Random random)
    {
        Brush stone = new(Coating.Stone, colors.Stone);
        Brush iron = new(Coating.Plain, new Color(0.34f, 0.44f, 0.42f));

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Slab(stone.Varied(random), new Vector3(side * 0.36f, 0.2f, 0.28f), new Vector3(0.06f, 0.24f, 0.4f), 0.025f, null, 0.01f, 1);
            site.Main.Slab(stone.Varied(random), new Vector3(0, 0.2f, 0.28f + (side * 0.35f)), new Vector3(0.36f, 0.24f, 0.06f), 0.025f, null, 0.01f, 2);
        }

        site.Main.Slab(new Brush(Coating.Plain, new Color(0.4f, 0.53f, 0.58f), 0, 0.06f), new Vector3(0, 0.33f, 0.28f), new Vector3(0.31f, 0.006f, 0.3f), 0);
        site.Main.Slab(stone, new Vector3(0, 0.05f, -0.28f), new Vector3(0.24f, 0.1f, 0.2f), 0.03f);
        site.Main.Turned(iron, new Vector3(0, 0.12f, -0.28f), [new(0.13f, 0), new(0.1f, 0.06f), new(0.075f, 0.1f), new(0.075f, 0.9f), new(0.1f, 0.94f), new(0.1f, 1.04f), new(0.04f, 1.14f), new(0.02f, 1.22f), new(0, 1.24f)], 10);
        site.Main.Rod(iron, [new(0, 0.82f, -0.24f), new(0, 0.86f, 0.02f), new(0, 0.74f, 0.12f)], share => 0.044f - (share * 0.008f), 7);
        site.Main.Rod(iron.Lit(-0.06f), [new(0, 1.12f, -0.3f), new(0.06f, 1.2f, -0.46f), new(0.1f, 0.72f, -0.64f)], _ => 0.02f, 6);
    }

    private void Bunting(Site site, float size, Random random)
    {
        Color[] cloths = [new(0.8f, 0.42f, 0.33f), new(0.9f, 0.76f, 0.46f), new(0.42f, 0.58f, 0.6f), new(0.92f, 0.86f, 0.74f), new(0.56f, 0.6f, 0.38f)];
        float half = size * 0.5f;

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Rod(new Brush(Coating.Wood, colors.Canvas.Darkened(0.12f)).Varied(random), [new(side * half, -0.4f, 0), new(side * half, 3.1f, 0)], share => 0.055f - (share * 0.015f), 7);
            site.Main.Lump(new Brush(Coating.Plain, cloths[0]), new Vector3(side * half, 3.12f, 0), new Vector3(0.07f, 0.07f, 0.07f), 0, 1, 7);
        }

        float Line(float x)
            => 3 - (0.11f * half * (1 - MathF.Pow(x / half, 2)));

        site.Main.Rod(new Brush(Coating.Plain, rope), [.. Enumerable.Range(0, 13).Select(index => ((index / 6f) - 1) * half).Select(x => new Vector3(x, Line(x), 0))], _ => 0.012f, 4, false);
        int count = (int)(size / 0.36f);

        for (int index = 0; index < count; index++)
        {
            float x = -half + ((index + 0.5f) * size / count);
            site.Main.Sheet(new Brush(Coating.Canvas, cloths[index % cloths.Length]), 2, 3, (u, v) => new Vector3(x + ((u - 0.5f) * 0.27f * (1 - (v * 0.96f))), Line(x) - 0.01f - (v * 0.33f), 0.03f * v * MathF.Sin((x * 5) + u)), Vector3.Back, null, null, true, null, (_, v) => -0.002f - (0.14f * v * v));
        }
    }

    private void Baskets(Site site, int variant, Random random)
    {
        foreach ((float x, float z, float size) in new[] { (-0.2f, 0.02f, 1.2f), (0.27f, 0.16f, 0.95f), (0.12f, -0.28f, 0.85f) })
        {
            Brush wicker = new Brush(Coating.Thatch, new Color(0.74f, 0.58f, 0.38f)).Varied(random);
            site.Main.Turned(wicker, new Vector3(x, 0, z), [new(0.17f * size, 0), new(0.225f * size, 0.24f * size), new(0.24f * size, 0.27f * size), new(0.21f * size, 0.27f * size), new(0.19f * size, 0.2f * size), new(0, 0.19f * size)], 11, null, [-0.3f, 0.02f, 0.14f, 0.12f, -0.2f, -0.35f]);
            site.Fine.Rod(wicker, [.. Enumerable.Range(0, 9).Select(index => index * MathF.PI / 8).Select(turn => new Vector3(x + (MathF.Cos(turn) * 0.225f * size), (0.26f + (MathF.Sin(turn) * 0.24f)) * size, z))], _ => 0.014f, 5, false);

            if (variant % 3 == 1)
            {
                site.Main.Lump(new Brush(Coating.Canvas, new Color(0.92f, 0.88f, 0.8f)).Varied(random, 0.05f), new Vector3(x, 0.24f * size, z), new Vector3(0.2f, 0.12f, 0.19f) * size, 0.16f, random.Next(99), 10);
                continue;
            }

            Color fruit = variant % 3 == 0 ? new Color(0.78f, 0.32f, 0.24f).Lerp(new Color(0.82f, 0.68f, 0.32f), size > 1 ? 0 : random.NextSingle()) : new Color(0.62f, 0.66f, 0.66f);

            for (int piece = 0; piece < 9; piece++)
            {
                float turn = piece * 2.4f;
                float round = MathF.Sqrt(piece / 9f) * 0.17f * size;
                Vector3 radii = variant % 3 == 0 ? new Vector3(0.062f, 0.058f, 0.062f) : new Vector3(0.035f, 0.045f, 0.13f);
                site.Main.Lump(new Brush(Coating.Plain, fruit, 0, 0.05f).Varied(random, 0.14f), new Vector3(x + (MathF.Sin(turn) * round), (0.27f * size) - (round * 0.2f), z + (MathF.Cos(turn) * round)), radii * size, 0, piece, 7, 0, new Basis(Vector3.Up, turn));
            }
        }
    }

    private void Dovecote(Site site, Random random)
    {
        Brush wood = new(Coating.Boards, new Color(0.88f, 0.83f, 0.74f));
        site.Main.Rod(new Brush(Coating.Wood, colors.Beam), [new(0, -0.5f, 0), new(0, 2.5f, 0)], _ => 0.09f, 8);
        site.Main.Turned(wood, new Vector3(0, 2.4f, 0), [new(0.1f, 0), new(0.5f, 0.06f), new(0.5f, 0.11f), new(0.38f, 0.11f), new(0.38f, 0.86f)], 6, null, [-0.4f, -0.3f, 0.1f, -0.1f, 0.06f]);
        site.Main.Turned(new Brush(Coating.Shingles, new Color(0.62f, 0.42f, 0.34f)), new Vector3(0, 3.24f, 0), [new(0.36f, -0.02f), new(0.56f, -0.04f), new(0.3f, 0.28f), new(0.06f, 0.62f), new(0, 0.66f)], 6, null, [-0.4f, -0.05f, 0.06f, 0.14f, 0.14f]);

        for (int side = 0; side < 6; side++)
        {
            float turn = (side + 0.5f) * MathF.Tau / 6;
            Vector3 way = new(MathF.Sin(turn), 0, MathF.Cos(turn));
            float high = side % 2 == 0 ? 2.72f : 2.96f;
            site.Main.Lump(new Brush(Coating.Plain, new Color(0.26f, 0.21f, 0.21f)), (way * 0.325f) + new Vector3(0, high, 0), new Vector3(0.075f, 0.09f, 0.02f), 0, 1, 9, 0, new Basis(Vector3.Up, turn));
            site.Fine.Slab(wood.Lit(0.05f), (way * 0.4f) + new Vector3(0, high - 0.11f, 0), new Vector3(0.1f, 0.012f, 0.07f), 0.004f, new Basis(Vector3.Up, turn));

            if (side is 1 or 4)
            {
                Site dove = site.In((way * 0.42f) + new Vector3(0, high - 0.04f, 0), turn + 0.6f + random.NextSingle());
                Brush feather = new(Coating.Plain, new Color(0.86f, 0.84f, 0.84f));
                dove.Main.Lump(feather, Vector3.Zero, new Vector3(0.05f, 0.052f, 0.09f), 0, 1, 8, 0, new Basis(Vector3.Right, -0.35f));
                dove.Main.Lump(feather, new Vector3(0, 0.075f, 0.065f), new Vector3(0.032f, 0.034f, 0.036f), 0, 1, 7);
                dove.Main.Slab(feather.Lit(-0.1f), new Vector3(0, -0.03f, -0.11f), new Vector3(0.03f, 0.006f, 0.06f), 0.003f);
                dove.Fine.Lump(new Brush(Coating.Plain, new Color(0.82f, 0.56f, 0.3f)), new Vector3(0, 0.072f, 0.105f), new Vector3(0.01f, 0.01f, 0.018f), 0, 1, 5);
            }
        }
    }

    private void Frame(Site site, Random random)
    {
        Brush wood = new Brush(Coating.Wood, colors.Walk).Varied(random);
        site.Main.Slab(wood.Varied(random), new Vector3(0, 0.2f, -0.52f), new Vector3(0.84f, 0.22f, 0.025f), 0.01f);
        site.Main.Slab(wood.Varied(random), new Vector3(0, 0.11f, 0.52f), new Vector3(0.84f, 0.13f, 0.025f), 0.01f);

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Beam(wood.Varied(random), new Vector3(side * 0.83f, 0.15f, -0.52f), new Vector3(side * 0.83f, 0.08f, 0.52f), 0.4f, 0.03f, new Vector3(side, 0, 0), 2);
        }

        site.Main.Slab(new Brush(Coating.Earth, new Color(0.46f, 0.35f, 0.28f)), new Vector3(0, 0.06f, 0), new Vector3(0.8f, 0.06f, 0.5f), 0);

        for (int plant = 0; plant < 8; plant++)
        {
            Vector3 place = new(((plant % 4) - 1.5f) * 0.38f, 0.17f, plant < 4 ? -0.2f : 0.22f);
            site.Fine.Card(Spray.Cabbage, new Color(0.54f, 0.64f, 0.36f), place, new Vector3(0.12f, 0, 0.03f), new Vector3(0, 0.09f, 0.03f), Vector3.Up, 0.1f, 0, 0, 0.2f);
            site.Fine.Card(Spray.Cabbage, new Color(0.54f, 0.64f, 0.36f), place, new Vector3(-0.03f, 0, 0.12f), new Vector3(0.03f, 0.09f, 0), Vector3.Up, 0.1f, 0, 0, 0.2f);
        }

        // One light lies on the frame, the other has been pushed up for air.
        foreach ((float x, float lift) in new[] { (-0.42f, 0f), (0.42f, 0.42f) })
        {
            Site pane = site.In(new Transform3D(new Basis(Vector3.Right, 0.17f - lift), new Vector3(x, 0.44f, -0.52f)));

            foreach (float rib in new[] { -0.39f, 0f, 0.39f })
            {
                pane.Main.Slab(wood.Lit(0.08f), new Vector3(rib, 0, 0.53f), new Vector3(0.022f, 0.018f, 0.54f), 0.005f);
            }

            foreach (float z in new[] { 0.02f, 0.53f, 1.05f })
            {
                pane.Main.Slab(wood.Lit(0.06f), new Vector3(0, 0, z), new Vector3(0.4f, 0.016f, 0.022f), 0.005f);
            }
        }
    }
}
