namespace Markwardt.LingeringSky;

/// <summary>Knows how the things are built that belong to boats, to fishing and to the trains.</summary>
internal sealed class QuayBook
{
    private readonly PlaceColors colors = new();
    private readonly Color rope = new(0.77f, 0.66f, 0.47f);
    private readonly Color[] paints = [new(0.78f, 0.36f, 0.28f), new(0.36f, 0.54f, 0.6f), new(0.86f, 0.7f, 0.36f), new(0.88f, 0.83f, 0.72f), new(0.46f, 0.56f, 0.4f)];

    /// <summary>Builds something in its own frame.</summary>
    /// <param name="site">The frame of the thing.</param>
    /// <param name="fixture">The thing.</param>
    /// <param name="random">What chance is taken from.</param>
    /// <returns>Whether it knows how.</returns>
    public bool Build(Site site, Fixture fixture, Random random)
    {
        switch (fixture.Kind)
        {
            case FixtureKind.Punt:
                Punt(site, fixture.Variant, random);
                return true;

            case FixtureKind.Creels:
                Creels(site, random);
                return true;

            case FixtureKind.FishRack:
                FishRack(site, random);
                return true;

            case FixtureKind.Floats:
                Floats(site, random);
                return true;

            case FixtureKind.Anchor:
                Anchor(site);
                return true;

            case FixtureKind.Flag:
                Flag(site, fixture.Variant, random);
                return true;

            case FixtureKind.Castle:
                Castle(site, random);
                return true;

            case FixtureKind.Trolley:
                Trolley(site, random);
                return true;

            case FixtureKind.Churns:
                Churns(site, random);
                return true;

            case FixtureKind.Signal:
                Signal(site, random);
                return true;

            case FixtureKind.Coal:
                Coal(site, random);
                return true;

            case FixtureKind.Sleepers:
                Sleepers(site, random);
                return true;

            default:
                return false;
        }
    }

    // A flat boat with raised ends, two thwarts and a pair of oars laid along them.
    private void Punt(Site site, int variant, Random random)
    {
        Color paint = paints[variant % paints.Length];
        Brush outside = new Brush(Coating.Boards, paint, 0, 0, true).Varied(random, 0.06f);
        Brush inside = new Brush(Coating.Boards, colors.Walk.Darkened(0.06f), 0, -0.1f, true).Varied(random);
        Brush wood = new Brush(Coating.Wood, colors.Walk).Varied(random);

        Vector3 At(float around, float along, float inset)
        {
            float length = (along * 2) - 1;
            float wide = (0.66f - inset) * MathF.Pow(MathF.Max(1 - MathF.Pow(MathF.Abs(length), 3.2f), 0.02f), 0.5f);
            float side = (around * 2) - 1;
            float rise = 0.14f * length * length;
            float depth = MathF.Pow(MathF.Abs(side), 3.4f);
            return new Vector3(MathF.Sign(side) * MathF.Pow(MathF.Abs(side), 0.6f) * wide, -0.12f + inset + rise + (depth * (0.52f - inset)), length * (1.9f - inset));
        }

        site.Main.Sheet(outside, 12, 12, (u, v) => At(u, v, 0), Vector3.Down, (u, v) => new Vector2(u * 1.8f, v * 3.8f), (u, _) => 0.12f - (0.3f * (1 - MathF.Abs((u * 2) - 1))));
        site.Main.Sheet(inside, 12, 12, (u, v) => At(u, v, 0.035f), Vector3.Up, (u, v) => new Vector2(u * 1.8f, v * 3.8f), (u, _) => -0.18f + (0.24f * MathF.Abs((u * 2) - 1)));

        foreach (int side in new[] { 0, 1 })
        {
            site.Main.Rod(new Brush(Coating.Wood, colors.Beam).Varied(random), [.. Enumerable.Range(0, 11).Select(index => At(side, index / 10f, 0.01f))], _ => 0.032f, 6);
        }

        foreach (int end in new[] { 0, 1 })
        {
            site.Main.Sheet(outside, 8, 2, (u, v) => At(u, end, 0).Lerp(new Vector3(At(u, end, 0).X, At(0, end, 0).Y + 0.02f, At(0, end, 0).Z), v), new Vector3(0, 0, (end * 2) - 1), null, null, true);
            site.Main.Slab(wood, new Vector3(0, 0.5f, ((end * 2) - 1) * 1.72f), new Vector3(0.3f, 0.016f, 0.17f), 0.01f);
        }

        foreach (float z in new[] { -0.85f, 0.35f })
        {
            site.Main.Slab(wood.Varied(random), new Vector3(0, 0.26f, z), new Vector3(0.58f, 0.022f, 0.13f), 0.01f, null, 0.008f, random.Next(99));
        }

        foreach (int side in new[] { -1, 1 })
        {
            Vector3 blade = new(side * 0.2f, 0.31f, -1.2f);
            site.Fine.Rod(wood.Varied(random), [blade, new(side * 0.13f, 0.31f, 1.1f)], _ => 0.022f, 6);
            site.Fine.Slab(new Brush(Coating.Wood, paint), blade + new Vector3(0, 0, -0.2f), new Vector3(0.065f, 0.012f, 0.24f), 0.01f);
        }

        Ring(site.Fine, new Vector3(0, 0.08f, 1.05f), 0.19f, 0.025f, rope);
        Ring(site.Fine, new Vector3(0.01f, 0.12f, 1.05f), 0.17f, 0.025f, rope);
    }

    private void Ring(Carver carver, Vector3 middle, float radius, float girth, Color tint)
        => carver.Rod(new Brush(Coating.Plain, tint), [.. Enumerable.Range(0, 11).Select(index => middle + new Vector3(MathF.Sin(index * MathF.Tau / 10) * radius, 0, MathF.Cos(index * MathF.Tau / 10) * radius))], _ => girth, 5, false);

    // Each is a bottle of wicker, with a throat that lets an eel in and not out.
    private void Creels(Site site, Random random)
    {
        foreach ((float x, float y, float z, float yaw) in new[] { (-0.4f, 0.19f, 0f, 0.1f), (0f, 0.19f, 0.04f, -0.08f), (0.41f, 0.19f, -0.03f, 0.04f), (-0.2f, 0.52f, 0.02f, 0.05f), (0.22f, 0.52f, 0, -0.12f) })
        {
            Site creel = site.In(new Transform3D(new Basis(Vector3.Up, yaw) * new Basis(Vector3.Right, MathF.PI * 0.5f), new Vector3(x, y, z)));
            Brush wicker = new Brush(Coating.Thatch, new Color(0.7f, 0.56f, 0.38f)).Varied(random);
            creel.Main.Turned(wicker, new Vector3(0, -0.48f, 0), [new(0.06f, 0), new(0.12f, 0.06f), new(0.18f, 0.3f), new(0.185f, 0.7f), new(0.15f, 0.92f), new(0.17f, 0.96f), new(0.05f, 0.74f), new(0, 0.74f)], 10, null, [-0.2f, 0, 0.1f, 0.08f, 0, 0.12f, -0.5f, -0.6f]);

            foreach (float at in new[] { -0.2f, 0.05f, 0.3f })
            {
                Ring(creel.Fine, new Vector3(0, at, 0), 0.19f, 0.014f, new Color(0.55f, 0.42f, 0.28f));
            }
        }

        Ring(site.Fine, new Vector3(0.62f, 0.03f, 0.42f), 0.15f, 0.022f, rope);
        site.Main.Lump(new Brush(Coating.Plain, paints[random.Next(3)]), new Vector3(-0.66f, 0.09f, 0.42f), new Vector3(0.09f, 0.1f, 0.09f), 0, 3, 8);
    }

    private void FishRack(Site site, Random random)
    {
        Brush wood = new(Coating.Bark, colors.Walk);

        foreach (int side in new[] { -1, 1 })
        {
            foreach (int lean in new[] { -1, 1 })
            {
                site.Main.Rod(wood.Varied(random), [new(side * 1.1f, -0.2f, lean * 0.42f), new(side * 1.1f, 1.86f, lean * -0.05f)], _ => 0.036f, 6);
            }
        }

        foreach ((float y, float z) in new[] { (1.76f, 0f), (1.12f, 0.19f), (1.12f, -0.19f) })
        {
            site.Main.Rod(wood.Varied(random), [new(-1.24f, y, z), new(1.24f, y, z)], _ => 0.027f, 6);

            for (int index = 0; index < 8; index++)
            {
                if (random.NextSingle() < 0.86f)
                {
                    float x = -0.94f + (index * 0.268f);
                    float size = 0.85f + (random.NextSingle() * 0.3f);
                    Brush skin = new Brush(Coating.Plain, new Color(0.68f, 0.62f, 0.56f).Lerp(new Color(0.8f, 0.56f, 0.4f), random.NextSingle()), -0.012f).Varied(random);
                    site.Main.Lump(skin, new Vector3(x, y - (0.25f * size), z), new Vector3(0.028f, 0.19f * size, 0.062f * size), 0, index, 7, 0, new Basis(Vector3.Up, random.NextSingle()));
                    site.Main.Sheet(skin.Lit(-0.08f), 1, 1, (u, v) => new Vector3(x, y - (0.42f * size) - (v * 0.1f * size), z + ((u - 0.5f) * (0.03f + (v * 0.13f * size)))), Vector3.Right, null, null, true);
                    site.Fine.Rod(new Brush(Coating.Plain, rope), [new(x, y, z), new(x, y - (0.08f * size), z)], _ => 0.006f, 3, false);
                }
            }
        }
    }

    private void Floats(Site site, Random random)
    {
        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Rod(new Brush(Coating.Bark, colors.Pile).Varied(random), [new(side * 1, -0.3f, 0), new(side * 1, 1.45f, 0)], _ => 0.052f, 7);
        }

        site.Main.Rod(new Brush(Coating.Bark, colors.Pile).Varied(random), [new(-1.12f, 1.36f, 0), new(1.12f, 1.36f, 0)], _ => 0.036f, 6);

        for (int index = 0; index < 7; index++)
        {
            float x = -0.8f + (index * 0.266f);
            float fall = 0.24f + (random.NextSingle() * 0.42f);
            Color paint = paints[random.Next(paints.Length)];
            site.Fine.Rod(new Brush(Coating.Plain, rope), [new(x, 1.38f, 0.02f), new(x, 1.38f - fall, 0.05f)], _ => 0.01f, 4, false);
            Vector3 foot = new(x, 1.38f - fall - 0.36f, 0.05f);
            site.Main.Turned(new Brush(Coating.Plain, paint).Varied(random), foot, [new(0, 0), new(0.06f, 0.03f), new(0.095f, 0.14f)], 9);
            site.Main.Turned(new Brush(Coating.Plain, paints[(random.Next(2) * 2) + 1]), foot, [new(0.095f, 0.14f), new(0.098f, 0.22f)], 9);
            site.Main.Turned(new Brush(Coating.Plain, paint, 0, 0.08f), foot, [new(0.098f, 0.22f), new(0.07f, 0.32f), new(0.02f, 0.37f), new(0, 0.37f)], 9);
        }
    }

    private void Anchor(Site site)
    {
        Site here = site.In(new Transform3D(new Basis(Vector3.Right, -0.42f), new Vector3(0, 0.1f, 0.18f)));
        Brush iron = new(Coating.Rock, new Color(0.42f, 0.36f, 0.36f));
        here.Main.Rod(iron, [new(0, 0, 0), new(0, 1.35f, 0)], share => 0.062f - (0.016f * share), 8);
        here.Main.Rod(iron, [.. Enumerable.Range(0, 9).Select(index => (index - 4) * 0.3f).Select(turn => new Vector3(MathF.Sin(turn) * 0.62f, 0.6f - (MathF.Cos(turn) * 0.62f), 0))], share => 0.034f + (0.03f * MathF.Sin(share * MathF.PI)), 7);
        here.Main.Rod(new Brush(Coating.Wood, colors.Beam), [new(0, 1.16f, -0.62f), new(0, 1.16f, 0.62f)], share => 0.034f + (0.03f * MathF.Sin(share * MathF.PI)), 7);

        foreach (int side in new[] { -1, 1 })
        {
            here.Main.Slab(iron, new Vector3(side * 0.53f, 0.42f, 0), new Vector3(0.035f, 0.13f, 0.1f), 0.02f, new Basis(Vector3.Back, side * -0.75f));
        }

        here.Main.Rod(iron, [.. Enumerable.Range(0, 9).Select(index => index * MathF.Tau / 8).Select(turn => new Vector3(MathF.Sin(turn) * 0.11f, 1.46f + (MathF.Cos(turn) * 0.11f), 0))], _ => 0.022f, 5, false);
    }

    private void Flag(Site site, int variant, Random random)
    {
        site.Main.Turned(new Brush(Coating.Stone, colors.Stone, 0, -0.05f), Vector3.Zero, [new(0.32f, -0.4f), new(0.32f, 0.16f), new(0.24f, 0.24f), new(0.08f, 0.26f)], 9);
        site.Main.Rod(new Brush(Coating.Wood, colors.Canvas.Darkened(0.05f)).Varied(random), [new(0, 0.1f, 0), new(0, 6.1f, 0)], share => 0.075f - (0.035f * share), 8);
        site.Main.Lump(new Brush(Coating.Plain, colors.Brass), new Vector3(0, 6.16f, 0), new Vector3(0.09f, 0.09f, 0.09f), 0, 1, 8);
        Color cloth = paints[variant % paints.Length];
        site.Main.Sheet(new Brush(Coating.Canvas, cloth), 12, 3, (u, v) => new Vector3(0.05f + (u * 2.1f), 5.95f - (u * 0.24f) - ((v - 0.5f) * (0.62f - (u * 0.5f))) - 0.31f, 0.13f * u * MathF.Sin(u * 8)), Vector3.Back, null, (u, _) => 0.12f * MathF.Sin(u * 8), true, (_, v) => v is > 0.3f and < 0.7f ? colors.Canvas : cloth, (u, _) => -0.002f - (0.3f * u * u));
        site.Fine.Rod(new Brush(Coating.Plain, rope), [new(0.07f, 5.9f, 0.02f), new(0.12f, 3.2f, 0.03f), new(0.07f, 1.1f, 0.02f)], _ => 0.009f, 4, false);
        site.Fine.Slab(new Brush(Coating.Plain, colors.Iron), new Vector3(0.07f, 1.1f, 0.02f), new Vector3(0.02f, 0.09f, 0.02f), 0.006f);
    }

    private void Castle(Site site, Random random)
    {
        Brush sand = new(Coating.Sand, new Color(0.8f, 0.69f, 0.5f));
        site.Main.Lump(sand, Vector3.Zero, new Vector3(0.62f, 0.13f, 0.55f), 0.1f, 5, 12, 0.5f);

        foreach ((float x, float z, float size) in new[] { (0f, 0f, 1.35f), (-0.32f, 0.22f, 0.9f), (0.33f, 0.2f, 1f), (-0.28f, -0.26f, 0.85f), (0.3f, -0.24f, 0.7f) })
        {
            site.Main.Turned(sand.Varied(random, 0.05f), new Vector3(x, 0.06f, z), [new(0.13f * size, 0), new(0.105f * size, 0.24f * size), new(0.12f * size, 0.25f * size), new(0.11f * size, 0.3f * size), new(0.07f * size, 0.3f * size), new(0.06f * size, 0.27f * size), new(0, 0.27f * size)], 9, null, [-0.2f, 0, 0.1f, 0.14f, 0.1f, -0.1f, -0.1f]);
        }

        site.Fine.Rod(new Brush(Coating.Wood, colors.Walk), [new(0, 0.4f, 0), new(0.01f, 0.72f, 0)], _ => 0.007f, 4);
        site.Fine.Lump(new Brush(Coating.Plain, new Color(0.9f, 0.88f, 0.84f)), new Vector3(0.05f, 0.66f, 0), new Vector3(0.05f, 0.085f, 0.008f), 0, 2, 7, 0, new Basis(Vector3.Back, -0.6f));
        site.Main.Turned(new Brush(Coating.Plain, paints[1]), new Vector3(0.78f, 0.09f, 0.3f), [new(0.075f, 0), new(0.105f, 0.19f), new(0.09f, 0.19f), new(0.065f, 0.03f), new(0, 0.03f)], 9, new Basis(Vector3.Back, 1.35f));
    }

    private void Trolley(Site site, Random random)
    {
        Brush wood = new Brush(Coating.Wood, colors.Beam.Lightened(0.1f)).Varied(random);
        Brush iron = new(Coating.Plain, colors.Iron);
        site.Main.Slab(wood, new Vector3(0, 0.34f, 0), new Vector3(0.52f, 0.035f, 0.92f), 0.014f);

        foreach (int side in new[] { -1, 1 })
        {
            foreach (float z in new[] { -0.6f, 0.6f })
            {
                site.Main.Turned(iron, new Vector3(side * 0.44f, 0.16f, z), [new(0, -0.03f), new(0.16f, -0.03f), new(0.16f, 0.03f), new(0, 0.03f)], 12, new Basis(Vector3.Back, MathF.PI * 0.5f));
            }

            site.Main.Rod(iron, [new(side * 0.42f, 0.36f, -0.86f), new(side * 0.42f, 1.1f, -1), new(side * 0.36f, 1.2f, -1.03f)], _ => 0.024f, 6);
        }

        site.Main.Rod(iron, [new(-0.38f, 1.2f, -1.03f), new(0.38f, 1.2f, -1.03f)], _ => 0.026f, 6);
        Color[] skins = [new(0.62f, 0.4f, 0.27f), new(0.42f, 0.5f, 0.46f), new(0.7f, 0.55f, 0.36f), new(0.5f, 0.32f, 0.32f), new(0.38f, 0.42f, 0.52f)];
        (Vector3 Middle, Vector3 Half, float Yaw)[] cases = [(new(0, 0.62f, -0.44f), new(0.42f, 0.24f, 0.3f), 0.04f), (new(-0.06f, 0.54f, 0.34f), new(0.36f, 0.16f, 0.26f), -0.09f), (new(0.04f, 0.98f, -0.43f), new(0.33f, 0.11f, 0.22f), 0.2f), (new(-0.02f, 0.81f, 0.33f), new(0.27f, 0.1f, 0.2f), 0.26f)];

        for (int index = 0; index < cases.Length; index++)
        {
            Case(site.In(cases[index].Middle, cases[index].Yaw), cases[index].Half, skins[index]);
        }
    }

    private void Case(Site site, Vector3 half, Color skin)
    {
        site.Main.Slab(new Brush(Coating.Canvas, skin), Vector3.Zero, half, 0.03f);

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Slab(new Brush(Coating.Plain, skin.Darkened(0.35f)), new Vector3(side * half.X * 0.55f, 0, 0), new Vector3(0.028f, half.Y + 0.008f, half.Z + 0.008f), 0.006f);
            site.Fine.Slab(new Brush(Coating.Plain, colors.Brass), new Vector3(side * half.X * 0.55f, half.Y * 0.2f, half.Z + 0.012f), new Vector3(0.03f, 0.03f, 0.008f), 0.004f);
        }

        site.Fine.Rod(new Brush(Coating.Plain, skin.Darkened(0.4f)), [new(-0.09f, half.Y * 0.3f, half.Z), new(-0.07f, half.Y * 0.3f, half.Z + 0.05f), new(0.07f, half.Y * 0.3f, half.Z + 0.05f), new(0.09f, half.Y * 0.3f, half.Z)], _ => 0.014f, 5);
    }

    private void Churns(Site site, Random random)
    {
        foreach ((float x, float z) in new[] { (-0.36f, 0.02f), (0.02f, -0.08f), (0.39f, 0.05f) })
        {
            Brush tin = new Brush(Coating.Plain, new Color(0.66f, 0.68f, 0.68f)).Varied(random, 0.06f);
            site.Main.Turned(tin, new Vector3(x, 0, z), [new(0.165f, 0), new(0.175f, 0.03f), new(0.165f, 0.06f), new(0.165f, 0.42f), new(0.1f, 0.54f), new(0.095f, 0.62f), new(0.125f, 0.66f), new(0.12f, 0.7f), new(0, 0.72f)], 12, null, [-0.3f, -0.1f, -0.1f, 0.05f, 0.12f, 0, 0.12f, 0.15f, 0.15f]);

            foreach (int side in new[] { -1, 1 })
            {
                site.Fine.Rod(tin.Lit(-0.1f), [new(x + (side * 0.13f), 0.47f, z), new(x + (side * 0.2f), 0.5f, z), new(x + (side * 0.19f), 0.38f, z), new(x + (side * 0.165f), 0.36f, z)], _ => 0.012f, 4);
            }
        }
    }

    private void Signal(Site site, Random random)
    {
        Brush iron = new(Coating.Plain, colors.Iron);
        site.Main.Turned(new Brush(Coating.Stone, colors.Stone, 0, -0.05f), Vector3.Zero, [new(0.3f, -0.4f), new(0.3f, 0.14f), new(0.13f, 0.18f)], 9);
        site.Main.Rod(new Brush(Coating.Wood, colors.Canvas).Varied(random, 0.04f), [new(0, 0.1f, 0), new(0, 5, 0)], share => 0.11f - (0.035f * share), 8);
        site.Main.Turned(iron, new Vector3(0, 5, 0), [new(0.1f, 0), new(0.1f, 0.05f), new(0.03f, 0.12f), new(0.035f, 0.3f), new(0, 0.38f)], 8);
        Site arm = site.In(new Transform3D(new Basis(Vector3.Back, 0.55f), new Vector3(0, 4.6f, 0.13f)));
        arm.Main.Slab(new Brush(Coating.Wood, paints[0]), new Vector3(0.62f, 0, 0), new Vector3(0.62f, 0.12f, 0.02f), 0.01f);
        arm.Main.Slab(new Brush(Coating.Wood, colors.Canvas), new Vector3(0.98f, 0, 0.004f), new Vector3(0.07f, 0.121f, 0.02f), 0.004f);
        arm.Main.Turned(iron, new Vector3(-0.16f, 0, 0), [new(0, -0.03f), new(0.15f, -0.03f), new(0.15f, 0.03f), new(0, 0.03f)], 10, new Basis(Vector3.Right, MathF.PI * 0.5f));
        arm.Main.Lump(new Brush(Coating.Plain, new Color(0.42f, 0.66f, 0.56f), 0.6f), new Vector3(-0.16f, 0, 0.03f), new Vector3(0.095f, 0.095f, 0.03f), 0, 1, 9);
        site.Main.Rod(iron, [new(-0.09f, 4.55f, 0.13f), new(-0.13f, 0.7f, 0.05f)], _ => 0.013f, 4);
        site.Main.Slab(iron, new Vector3(-0.13f, 0.5f, 0.04f), new Vector3(0.05f, 0.24f, 0.06f), 0.012f);

        for (int rung = 0; rung < 13; rung++)
        {
            site.Fine.Rod(iron, [new(-0.18f, 0.6f + (rung * 0.3f), -0.12f), new(0.18f, 0.6f + (rung * 0.3f), -0.12f)], _ => 0.014f, 4);
        }

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Rod(iron, [new(side * 0.18f, 0, -0.14f), new(side * 0.18f, 4.5f, -0.12f)], _ => 0.017f, 5);
        }
    }

    private void Coal(Site site, Random random)
    {
        Brush wood = new(Coating.Wood, colors.Pile);

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Slab(wood.Varied(random), new Vector3(side * 1.28f, 0.36f, 0), new Vector3(0.04f, 0.42f, 0.85f), 0.014f, null, 0.01f, random.Next(99));
        }

        site.Main.Slab(wood.Varied(random), new Vector3(0, 0.42f, -0.84f), new Vector3(1.3f, 0.48f, 0.04f), 0.014f, null, 0.01f, random.Next(99));
        site.Main.Slab(wood.Varied(random), new Vector3(0, 0.12f, 0.84f), new Vector3(1.3f, 0.18f, 0.04f), 0.014f, null, 0.01f, random.Next(99));
        site.Main.Lump(new Brush(Coating.Rock, new Color(0.27f, 0.26f, 0.31f)), new Vector3(0, 0, -0.12f), new Vector3(1.24f, 0.76f, 0.86f), 0.12f, 9, 16, 0.6f);

        for (int index = 0; index < 22; index++)
        {
            float x = (random.NextSingle() - 0.5f) * 2.1f;
            float z = 0.25f + (random.NextSingle() * 0.62f);
            site.Fine.Lump(new Brush(Coating.Rock, new Color(0.3f, 0.29f, 0.34f)).Varied(random), new Vector3(x, MathF.Max(0.6f * (1 - MathF.Abs(x)) * (1 - z), 0) + 0.16f, z), Vector3.One * (0.06f + (random.NextSingle() * 0.06f)), 0.2f, index, 5);
        }

        site.Main.Rod(new Brush(Coating.Wood, colors.Walk), [new(1.05f, 0.42f, 0.42f), new(0.9f, 1.25f, 1.02f)], _ => 0.02f, 6);
        site.Main.Slab(new Brush(Coating.Plain, colors.Iron), new Vector3(1.08f, 0.32f, 0.34f), new Vector3(0.12f, 0.16f, 0.012f), 0.01f, new Basis(Vector3.Right, 0.62f));
    }

    private void Sleepers(Site site, Random random)
    {
        for (int layer = 0; layer < 3; layer++)
        {
            for (int index = 0; index < 4; index++)
            {
                float across = (index - 1.5f) * 0.31f;
                bool isAlong = layer % 2 == 0;
                Vector3 middle = isAlong ? new Vector3((random.NextSingle() - 0.5f) * 0.08f, 0.1f + (layer * 0.205f), across) : new Vector3(across * 2, 0.1f + (layer * 0.205f), 0);
                site.Main.Slab(new Brush(Coating.Wood, colors.Beam.Lightened(0.04f)).Varied(random, 0.16f), middle, isAlong ? new Vector3(1.22f, 0.1f, 0.125f) : new Vector3(0.125f, 0.1f, 0.6f), 0.02f, null, 0.01f, random.Next(999));
            }
        }
    }
}
