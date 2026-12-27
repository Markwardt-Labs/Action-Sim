namespace Markwardt.LingeringSky;

/// <summary>Knows how everything is built that stands about in the lanes, on the quay and in the gardens.</summary>
/// <param name="plan">The place it all stands in, or null when a piece is made for itself.</param>
internal sealed class StreetBook(ScenePlan? plan = null)
{
    private readonly PlaceColors colors = new();
    private readonly Glazier glazier = new();
    private readonly RoomBook rooms = new();
    private readonly FurnitureBook furniture = new();
    private readonly ChattelBook chattels = new();
    private readonly HomeBook homes = new();
    private readonly TradeBook trades = new();
    private readonly QuayBook quay = new();
    private readonly YardBook yard = new();
    private readonly Gardener gardener = new(plan ?? new ScenePlan { Id = SceneId.Town, Name = "", Bounds = default });

    /// <summary>Tells whether it knows how something is built.</summary>
    /// <param name="kind">What it is.</param>
    /// <returns>Whether it does.</returns>
    public bool Knows(FixtureKind kind)
        => kind is not (FixtureKind.Windmill or FixtureKind.Hulk or FixtureKind.Engine or FixtureKind.Car or FixtureKind.WaterTower or FixtureKind.Clock or FixtureKind.Boat or FixtureKind.Gears or FixtureKind.Wreck or FixtureKind.Sail or FixtureKind.Cabin or FixtureKind.Raft);

    /// <summary>Tells where something stands and how it is turned.</summary>
    /// <param name="fixture">The thing.</param>
    /// <returns>Its frame.</returns>
    public Transform3D Stand(Fixture fixture)
        => new(new Basis(Vector3.Up, fixture.Yaw) * Basis.FromEuler(new Vector3(fixture.Lean.X, 0, fixture.Lean.Y)), fixture.Place);

    /// <summary>Builds something in its own frame, or a plain block of its size when it does not know how.</summary>
    /// <param name="site">The frame of the thing.</param>
    /// <param name="fixture">The thing.</param>
    public void Build(Site site, Fixture fixture)
    {
        Random random = new((int)(fixture.Place.X * 97) + (int)(fixture.Place.Z * 61) + ((int)fixture.Kind * 7));

        switch (fixture.Kind)
        {
            case FixtureKind.Well:
                Well(site, random);
                break;

            case FixtureKind.Bench:
                Bench(site, random);
                break;

            case FixtureKind.Lamp:
                Lamp(site, random);
                break;

            case FixtureKind.Post:
                Post(site, fixture, random);
                break;

            case FixtureKind.Crate:
                Crate(site, fixture.Size, random);
                break;

            case FixtureKind.Stack:
                Crate(site, 1.22f, random, 0.9f);
                Crate(site.In(new Vector3(0.03f, 0.9f, 0), 0.14f), 0.94f, random, 0.8f);
                Crate(site.In(new Vector3(1.1f, 0, 0.1f), -0.08f), 1.06f, random, 0.9f);
                break;

            case FixtureKind.Barrel:
                Barrel(site, random);
                break;

            case FixtureKind.Cart:
                Cart(site, random);
                break;

            case FixtureKind.Hull:
                Hull(site, random);
                break;

            case FixtureKind.Nets:
                Nets(site, random);
                break;

            case FixtureKind.Washing:
                Washing(site, fixture.Size, random);
                break;

            case FixtureKind.Board:
                Board(site, random);
                break;

            case FixtureKind.Sign:
                Sign(site, fixture, random);
                break;

            case FixtureKind.Wood:
                Wood(site, random);
                break;

            case FixtureKind.Trough:
                Trough(site, random);
                break;

            case FixtureKind.Bollard:
                Bollard(site, random);
                break;

            case FixtureKind.Stall:
                Stall(site, fixture.Variant, random);
                break;

            case FixtureKind.Bed:
                Bed(site, fixture, random);
                break;

            case FixtureKind.Reeds:
                gardener.Reeds(site.Main.In(new Transform3D(Basis.FromScale(new Vector3(fixture.Size, 1, fixture.Size)), Vector3.Zero)), fixture.Variant % 3);
                break;

            case FixtureKind.Boulder:
                Boulder(site, fixture.Size, random);
                break;

            case FixtureKind.SideStair:
                SideStair(site, fixture, random);
                break;

            case FixtureKind.Plank:
                Plank(site, fixture.Size, random);
                break;

            case FixtureKind.Pot:
                Pot(site, fixture.Size, random);
                break;

            case FixtureKind.BlindDoor:
                BlindDoor(site, random);
                break;

            default:
                if (!rooms.Build(site, fixture, random) && !furniture.Build(site, fixture, random) && !chattels.Build(site, fixture, random) && !homes.Build(site, fixture, random) && !trades.Build(site, fixture, random) && !quay.Build(site, fixture, random) && !yard.Build(site, fixture, random))
                {
                    Block(site, fixture);
                }

                break;
        }
    }

    /// <summary>Makes a fish that swims in a globe of water, one unit long, with its head toward positive Z.</summary>
    /// <param name="carver">Carves it.</param>
    /// <param name="tint">Its color.</param>
    public void Fish(Carver carver, Color tint)
    {
        Brush scales = new(Coating.Plain, tint, 0, 0.1f);
        carver.Lump(scales, Vector3.Zero, new Vector3(0.13f, 0.22f, 0.4f), 0, 1, 10);
        carver.Sheet(scales.Lit(-0.1f), 2, 3, (u, v) => new Vector3(0, (v - 0.5f) * (0.12f + (u * 0.42f)), -0.34f - (u * 0.3f) + (0.1f * MathF.Pow(MathF.Abs((v * 2) - 1), 2) * -u)), Vector3.Right, null, null, true);
        carver.Sheet(scales.Lit(-0.05f), 4, 1, (u, v) => new Vector3(0, 0.17f + (v * 0.16f * MathF.Sin(u * MathF.PI)), 0.18f - (u * 0.4f)), Vector3.Right, null, null, true);

        foreach (int side in new[] { -1, 1 })
        {
            carver.Lump(new Brush(Coating.Plain, new Color(0.12f, 0.12f, 0.18f)), new Vector3(side * 0.095f, 0.05f, 0.27f), new Vector3(0.022f, 0.032f, 0.032f), 0, 2, 7);
            carver.Sheet(scales, 2, 1, (u, v) => new Vector3(side * (0.1f + (u * 0.18f)), -0.06f - (u * 0.08f), 0.1f - (v * 0.13f) - (u * 0.09f)), Vector3.Up, null, null, true);
        }
    }

    /// <summary>Makes a paper lantern that hangs with its top at the origin.</summary>
    /// <param name="carver">Carves it.</param>
    /// <param name="tint">The color of its paper.</param>
    /// <param name="size">Its radius.</param>
    /// <param name="number">Tells apart round ones from long ones.</param>
    public void Lantern(Carver carver, Color tint, float size, int number)
    {
        float tall = number % 3 == 0 ? 2.5f : 1.75f;
        Vector2[] outline = [.. Enumerable.Range(0, 9).Select(index => new Vector2(size * (0.32f + (0.68f * MathF.Pow(MathF.Sin((index + 0.6f) / 9.2f * MathF.PI), 0.7f))), -size * tall * (1 - (index / 8f))))];
        carver.Turned(new Brush(Coating.Plain, tint, 1.0f, 0.1f), new Vector3(0, -0.1f, 0), outline, 11);
        carver.Turned(new Brush(Coating.Wood, colors.Beam), new Vector3(0, -0.11f, 0), [new(size * 0.36f, 0), new(size * 0.36f, 0.03f), new(0, 0.035f)], 8);
        carver.Turned(new Brush(Coating.Wood, colors.Beam), new Vector3(0, -0.13f - (size * tall), 0), [new(0, 0), new(size * 0.36f, 0.005f), new(size * 0.36f, 0.035f)], 8);
        carver.Rod(new Brush(Coating.Plain, colors.Paints[1], -0.01f), [new(0, -0.13f - (size * tall), 0), new(0, -0.27f - (size * tall), 0)], share => 0.007f + (share * 0.014f), 5);
    }

    private void Well(Site site, Random random)
    {
        Brush stone = new(Coating.Rubble, colors.Rubbles[1]);
        site.Main.Turned(stone, Vector3.Zero, [new(1.18f, -0.8f), new(1.15f, 0), new(1.08f, 0.68f)], 22, null, [-0.3f, -0.24f, 0.05f]);
        site.Main.Turned(stone.Lit(-0.5f), Vector3.Zero, [new(0.76f, 0.7f), new(0.76f, -0.6f)], 16);
        site.Main.Turned(new Brush(Coating.Plain, new Color(0.2f, 0.3f, 0.36f), 0, -0.1f), Vector3.Zero, [new(0.77f, 0.12f), new(0, 0.12f)], 16);

        for (int index = 0; index < 13; index++)
        {
            float turn = index * MathF.Tau / 13;
            Basis basis = new(Vector3.Up, turn);
            site.Main.Slab(new Brush(Coating.Stone, colors.Stone, 0, 0.08f).Varied(random, 0.1f), basis * new Vector3(0, 0.76f - (random.NextSingle() * 0.012f), 0.955f), new Vector3(0.232f, 0.09f, 0.215f), 0.04f, basis, 0.015f, random.Next(999));
        }

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Beam(new Brush(Coating.Wood, colors.Beam).Varied(random), new Vector3(side * 0.98f, 0.8f, 0), new Vector3(side * 0.95f, 2.5f, 0), 0.15f, 0.15f, Vector3.Back, random.Next(999), 0.025f);
            site.Fine.Beam(new Brush(Coating.Wood, colors.Beam), new Vector3(side * 0.94f, 2, 0), new Vector3(side * 0.95f, 2.42f, 0.42f), 0.08f, 0.08f, Vector3.Right, 3);
            site.Fine.Beam(new Brush(Coating.Wood, colors.Beam), new Vector3(side * 0.94f, 2, 0), new Vector3(side * 0.95f, 2.42f, -0.42f), 0.08f, 0.08f, Vector3.Right, 4);
        }

        site.Main.Rod(new Brush(Coating.Bark, colors.Walk), [new(-1.05f, 1.72f, 0), new(1.12f, 1.72f, 0)], share => share is > 0.3f and < 0.7f ? 0.1f : 0.07f, 8);
        site.Main.Rod(new Brush(Coating.Plain, colors.Iron), [new(1.1f, 1.72f, 0), new(1.24f, 1.72f, 0), new(1.24f, 1.46f, 0.12f), new(1.38f, 1.46f, 0.12f)], _ => 0.022f, 6);
        site.Main.Rod(new Brush(Coating.Plain, new Color(0.74f, 0.62f, 0.44f)), [new(0.12f, 1.66f, 0.08f), new(0.12f, 1.22f, 0.08f)], _ => 0.014f, 5);
        Bucket(site.In(new Vector3(0.12f, 0.86f, 0.08f)), random);

        foreach (int side in new[] { -1, 1 })
        {
            for (int course = 0; course < 5; course++)
            {
                float low = course / 5f;
                site.Main.Slab(new Brush(Coating.Shingles, colors.Roofs[2].Tint).Varied(random, 0.07f), new Vector3(0, 2.36f + (low * 0.66f) + 0.09f, side * (0.92f - (low * 0.92f) - 0.09f)), new Vector3(1.3f, 0.02f, 0.155f), 0.012f, new Basis(Vector3.Right, side * 0.62f), 0.015f, random.Next(999));
            }
        }

        site.Main.Rod(new Brush(Coating.Wood, colors.Beam), [new(-1.36f, 3.05f, 0), new(1.36f, 3.05f, 0)], _ => 0.055f, 7);
    }

    private void Bucket(Site site, Random random)
    {
        site.Main.Turned(new Brush(Coating.Wood, colors.Walk).Varied(random), Vector3.Zero, [new(0, 0), new(0.115f, 0), new(0.15f, 0.29f), new(0.13f, 0.29f), new(0.11f, 0.06f), new(0, 0.05f)], 10);
        site.Fine.Turned(new Brush(Coating.Plain, colors.Iron), Vector3.Zero, [new(0.138f, 0.18f), new(0.146f, 0.21f)], 10);
        site.Fine.Rod(new Brush(Coating.Plain, colors.Iron), [.. Enumerable.Range(0, 7).Select(index => new Vector3(MathF.Cos(index * MathF.PI / 6) * 0.145f, 0.27f + (MathF.Sin(index * MathF.PI / 6) * 0.17f), 0))], _ => 0.007f, 4, false);
    }

    private void Bench(Site site, Random random)
    {
        Brush wood = new Brush(Coating.Wood, colors.Walk).Varied(random);

        foreach (float z in new[] { -0.13f, 0.11f })
        {
            site.Main.Slab(wood.Varied(random, 0.12f), new Vector3(0, 0.42f, z), new Vector3(0.9f, 0.03f, 0.112f), 0.014f, null, 0.01f, random.Next(999));
        }

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Slab(new Brush(Coating.Wood, colors.Beam).Varied(random), new Vector3(side * 0.68f, 0.18f, 0), new Vector3(0.05f, 0.21f, 0.18f), 0.02f, null, 0.012f, random.Next(999));
            site.Main.Beam(new Brush(Coating.Wood, colors.Beam).Varied(random), new Vector3(side * 0.7f, 0.36f, -0.2f), new Vector3(side * 0.7f, 0.9f, -0.31f), 0.08f, 0.06f, Vector3.Back, random.Next(999));
        }

        site.Main.Slab(wood.Varied(random, 0.12f), new Vector3(0, 0.78f, -0.255f), new Vector3(0.88f, 0.09f, 0.02f), 0.014f, new Basis(Vector3.Right, -0.2f), 0.01f, random.Next(999));
    }

    private void Lamp(Site site, Random random)
    {
        Brush wood = new Brush(Coating.Wood, colors.Beam.Lightened(0.06f)).Varied(random);
        Vector3 bend = new((random.NextSingle() - 0.5f) * 0.12f, 0, (random.NextSingle() - 0.5f) * 0.12f);
        site.Main.Turned(new Brush(Coating.Stone, colors.Stone, 0, -0.05f), Vector3.Zero, [new(0.24f, -0.6f), new(0.24f, 0.14f), new(0.2f, 0.22f), new(0.1f, 0.25f)], 9);
        site.Main.Rod(wood, [new(0, 0.1f, 0), bend + new Vector3(0, 1.5f, 0), new(0, 2.72f, 0)], share => 0.085f - (0.022f * share), 8);
        site.Main.Turned(new Brush(Coating.Plain, colors.Iron), new Vector3(0, 2.66f, 0), [new(0.062f, 0), new(0.1f, 0.05f), new(0.05f, 0.1f), new(0.12f, 0.16f)], 8);
        glazier.Lantern(site.In(new Vector3(0, 2.82f, 0)), 1.45f);
        site.Main.Rod(new Brush(Coating.Plain, colors.Iron), [new(-0.27f, 2.5f, 0), new(0.27f, 2.5f, 0)], _ => 0.018f, 5);

        foreach (int side in new[] { -1, 1 })
        {
            site.Fine.Rod(new Brush(Coating.Plain, colors.Iron), [new(side * 0.07f, 2.24f, 0), new(side * 0.17f, 2.34f, 0), new(side * 0.21f, 2.49f, 0)], _ => 0.012f, 5, false);
        }
    }

    private void Post(Site site, Fixture fixture, Random random)
    {
        float tall = 0.9f * fixture.Size;
        site.Main.Rod(new Brush(Coating.Bark, colors.Pile).Varied(random), [new(0, -3, 0), new(0, 0, 0), new((random.NextSingle() - 0.5f) * 0.06f, tall, (random.NextSingle() - 0.5f) * 0.06f)], share => 0.145f - (0.02f * share), 9, true, share => (share * 0.4f) - 0.25f);

        for (int turn = 0; turn < 3; turn++)
        {
            Rope(site, new Vector3(0, tall - 0.3f + (turn * 0.045f), 0), 0.148f, 0.024f);
        }
    }

    private void Rope(Site site, Vector3 middle, float radius, float girth)
        => site.Fine.Rod(new Brush(Coating.Plain, new Color(0.77f, 0.66f, 0.47f)), [.. Enumerable.Range(0, 11).Select(index => middle + new Vector3(MathF.Sin(index * MathF.Tau / 10) * radius, 0, MathF.Cos(index * MathF.Tau / 10) * radius))], _ => girth, 5, false);

    private void Crate(Site site, float size, Random random, float? height = null)
    {
        float half = 0.45f * size;
        float tall = (height ?? (0.9f * size)) * 0.5f;
        Brush wood = new Brush(Coating.Boards, colors.Walk.Lightened(0.05f)).Varied(random, 0.12f);
        site.Main.Slab(wood.Lit(-0.12f), new Vector3(0, tall, 0), new Vector3(half - 0.03f, tall - 0.012f, half - 0.03f), 0.012f);
        Brush edge = new Brush(Coating.Wood, colors.Walk.Darkened(0.06f)).Varied(random);

        foreach (int x in new[] { -1, 1 })
        {
            foreach (int z in new[] { -1, 1 })
            {
                site.Main.Slab(edge.Varied(random), new Vector3(x * (half - 0.045f), tall, z * (half - 0.045f)), new Vector3(0.05f, tall, 0.05f), 0.014f, null, 0.006f, random.Next(999));
            }

            foreach (float y in new[] { 0.055f, (tall * 2) - 0.055f })
            {
                site.Main.Slab(edge.Varied(random), new Vector3(0, y, x * (half - 0.018f)), new Vector3(half - 0.09f, 0.05f, 0.02f), 0.01f, null, 0.005f, random.Next(999));
                site.Main.Slab(edge.Varied(random), new Vector3(x * (half - 0.018f), y, 0), new Vector3(0.02f, 0.05f, half - 0.09f), 0.01f, null, 0.005f, random.Next(999));
            }

            site.Fine.Beam(edge.Varied(random), new Vector3(-half + 0.1f, 0.1f, x * (half - 0.018f)), new Vector3(half - 0.1f, (tall * 2) - 0.1f, x * (half - 0.018f)), 0.08f, 0.03f, new Vector3(0, 0, x), random.Next(999), 0.009f);
        }
    }

    private void Barrel(Site site, Random random)
    {
        Brush wood = new Brush(Coating.Boards, colors.Walk.Darkened(0.04f)).Varied(random, 0.12f);
        site.Main.Turned(wood, Vector3.Zero, [new(0.3f, 0), new(0.365f, 0.26f), new(0.38f, 0.48f), new(0.365f, 0.7f), new(0.31f, 0.95f), new(0.27f, 0.95f), new(0.27f, 0.9f), new(0, 0.9f)], 14, null, [-0.25f, -0.1f, 0.04f, 0.08f, 0.1f, 0.16f, -0.3f, 0]);

        foreach (float at in new[] { 0.13f, 0.31f, 0.64f, 0.82f })
        {
            float round = 0.383f - (0.32f * (at - 0.48f) * (at - 0.48f));
            site.Main.Turned(new Brush(Coating.Plain, colors.Iron, 0, 0.06f), new Vector3(0, at, 0), [new(round, -0.028f), new(round, 0.028f)], 14);
        }
    }

    private void Wheel(Site site, Vector3 middle, float radius, Random random)
    {
        Site here = site.In(new Transform3D(new Basis(Vector3.Back, MathF.PI * 0.5f), middle));
        Brush wood = new Brush(Coating.Wood, colors.Beam.Lightened(0.1f)).Varied(random);
        here.Main.Turned(wood, Vector3.Zero, [new(radius - 0.075f, -0.03f), new(radius, -0.03f), new(radius, 0.03f), new(radius - 0.075f, 0.03f), new(radius - 0.075f, -0.03f)], 16);
        here.Main.Turned(wood, Vector3.Zero, [new(0, -0.07f), new(0.07f, -0.07f), new(0.08f, 0), new(0.07f, 0.07f), new(0, 0.07f)], 9);

        for (int spoke = 0; spoke < 8; spoke++)
        {
            float turn = spoke * MathF.Tau / 8;
            Vector3 way = new(MathF.Sin(turn), 0, MathF.Cos(turn));
            here.Main.Rod(wood, [way * 0.06f, way * (radius - 0.05f)], _ => 0.021f, 5, false);
        }
    }

    private void Cart(Site site, Random random)
    {
        Brush wood = new Brush(Coating.Wood, colors.Walk).Varied(random);
        site.Main.Slab(wood, new Vector3(0, 0.45f, 0), new Vector3(0.52f, 0.03f, 0.92f), 0.012f);

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Slab(wood.Varied(random, 0.12f), new Vector3(side * 0.54f, 0.6f, 0), new Vector3(0.022f, 0.15f, 0.96f), 0.012f, new Basis(Vector3.Back, side * -0.1f), 0.01f, random.Next(999));
            site.Main.Slab(wood.Varied(random, 0.12f), new Vector3(0, 0.6f, side * 0.93f), new Vector3(0.53f, 0.14f, 0.022f), 0.012f, null, 0.01f, random.Next(999));
            Wheel(site, new Vector3(side * 0.7f, 0.44f, -0.12f), 0.44f, random);
            site.Main.Beam(wood.Varied(random), new Vector3(side * 0.44f, 0.4f, -0.8f), new Vector3(side * 0.4f, 0.58f, 1.72f), 0.07f, 0.07f, Vector3.Up, random.Next(999), 0.02f);
            site.Main.Beam(wood.Varied(random), new Vector3(side * 0.42f, 0, 0.72f), new Vector3(side * 0.42f, 0.46f, 0.72f), 0.07f, 0.07f, Vector3.Back, random.Next(999), 0.02f);
        }

        site.Main.Rod(wood, [new(-0.42f, 0.56f, 1.62f), new(0.42f, 0.56f, 1.62f)], _ => 0.028f, 6);

        for (int index = 0; index < 11; index++)
        {
            float size = 0.13f + (random.NextSingle() * 0.09f);
            Pumpkin(site.In(new Vector3((random.NextSingle() - 0.5f) * 0.78f, 0.5f + (index > 7 ? 0.2f : 0.02f), (random.NextSingle() - 0.5f) * 1.5f), random.NextSingle() * 6), size, random);
        }
    }

    private void Pumpkin(Site site, float size, Random random)
    {
        Color tint = new Color(0.88f, 0.52f, 0.2f).Lerp(new Color(0.72f, 0.64f, 0.34f), random.NextSingle() * 0.7f);

        for (int rib = 0; rib < 6; rib++)
        {
            float turn = rib * MathF.Tau / 6;
            site.Main.Lump(new Brush(Coating.Plain, tint), new Vector3(MathF.Sin(turn) * size * 0.44f, size * 0.72f, MathF.Cos(turn) * size * 0.44f), new Vector3(size * 0.62f, size * 0.74f, size * 0.62f), 0, rib, 7);
        }

        site.Main.Rod(new Brush(Coating.Plain, new Color(0.45f, 0.5f, 0.28f)), [new(0, size * 1.25f, 0), new(size * 0.12f, size * 1.6f, 0), new(size * 0.4f, size * 1.72f, 0)], share => size * (0.13f - (share * 0.05f)), 5);
    }

    // A punt that lies on two trestles with its bottom up, waiting for its tar.
    private void Hull(Site site, Random random)
    {
        Brush wood = new Brush(Coating.Boards, new Color(0.5f, 0.45f, 0.42f), 0, 0, true).Varied(random);

        Vector3 At(float u, float v)
        {
            float along = (v * 2) - 1;
            float wide = 0.72f * MathF.Pow(MathF.Max(1 - MathF.Pow(MathF.Abs(along), 2.6f), 0), 0.55f);
            float side = (u * 2) - 1;
            float round = MathF.Sign(side) * MathF.Pow(MathF.Abs(side), 0.72f);
            float high = 0.76f - (0.1f * along * along) - (0.44f * MathF.Pow(MathF.Abs(side), 3.2f));
            return new Vector3(round * wide, high, along * 1.98f);
        }

        site.Main.Sheet(wood, 12, 14, At, Vector3.Up, (u, v) => new Vector2(u * 1.9f, v * 4), (u, v) => 0.1f - (0.4f * MathF.Pow(MathF.Abs((u * 2) - 1), 3)) + (0.05f * MathF.Sin(v * 40)), true);
        site.Main.Rod(new Brush(Coating.Wood, colors.Beam), [.. Enumerable.Range(0, 9).Select(index => At(0.5f, index / 8f) + new Vector3(0, 0.015f, 0))], _ => 0.035f, 6);

        foreach (float z in new[] { -1.05f, 1.05f })
        {
            site.Main.Beam(new Brush(Coating.Wood, colors.Walk).Varied(random), new Vector3(-0.62f, 0.33f, z), new Vector3(0.62f, 0.33f, z), 0.09f, 0.09f, Vector3.Up, random.Next(999), 0.02f);

            foreach (int side in new[] { -1, 1 })
            {
                site.Main.Beam(new Brush(Coating.Wood, colors.Walk).Varied(random), new Vector3(side * 0.44f, 0.33f, z), new Vector3(side * 0.62f, -0.05f, z + 0.16f), 0.07f, 0.06f, Vector3.Back, random.Next(999));
                site.Main.Beam(new Brush(Coating.Wood, colors.Walk).Varied(random), new Vector3(side * 0.44f, 0.33f, z), new Vector3(side * 0.62f, -0.05f, z - 0.16f), 0.07f, 0.06f, Vector3.Back, random.Next(999));
            }
        }
    }

    private void Nets(Site site, Random random)
    {
        Brush wood = new(Coating.Bark, colors.Walk);

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Rod(wood.Varied(random), [new(side * 1.46f, -0.3f, 0.09f), new(side * 1.46f, 1.78f, -0.02f)], _ => 0.05f, 7);
            site.Main.Rod(wood.Varied(random), [new(side * 1.42f, -0.1f, -0.42f), new(side * 1.46f, 1.66f, 0)], _ => 0.04f, 6);
        }

        site.Main.Rod(wood.Varied(random), [new(-1.75f, 1.68f, 0), new(0, 1.63f, 0), new(1.75f, 1.69f, 0)], _ => 0.045f, 7);
        Brush twine = new(Coating.Plain, new Color(0.62f, 0.5f, 0.38f), -0.02f, -0.05f);

        Vector3 At(float u, float v)
        {
            float x = (u - 0.5f) * 2.75f;
            float fall = 1.66f - (v * (1.18f + (0.16f * MathF.Sin(u * 11))));
            return new Vector3(x + (0.05f * MathF.Sin((v * 7) + (u * 5))), fall, 0.06f + (0.12f * v) + (0.055f * MathF.Sin((u * 19) + (v * 2))));
        }

        // Its meshes stand on their points, as those of a net that hangs do.
        for (int line = -7; line < 15; line++)
        {
            foreach (int lean in new[] { -1, 1 })
            {
                List<Vector3> way = [];

                for (int step = 0; step <= 8; step++)
                {
                    float v = step / 8f;
                    float u = ((lean > 0 ? line : 14 - line) + (lean * v * 7)) / 14f;

                    if (u is >= -0.001f and <= 1.001f)
                    {
                        way.Add(At(u, v));
                    }
                }

                if (way.Count > 1)
                {
                    (line % 2 == 0 ? site.Main : site.Fine).Rod(twine, way, _ => 0.0085f, 3, false);
                }
            }
        }

        for (int index = 0; index < 8; index++)
        {
            site.Main.Lump(new Brush(Coating.Plain, index % 3 == 0 ? new Color(0.78f, 0.36f, 0.28f) : new Color(0.82f, 0.68f, 0.48f), -0.02f), At((index + 0.5f) / 8, 1) + new Vector3(0, -0.03f, 0), new Vector3(0.055f, 0.045f, 0.055f), 0, index, 7);
        }
    }

    // Whatever hangs on the line moves in the wind, the more the further down.
    private void Washing(Site site, float size, Random random)
    {
        Brush wood = new(Coating.Bark, colors.Walk);

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Rod(wood.Varied(random), [new(side * size * 0.5f, -0.4f, 0), new(side * size * 0.5f, 2.14f, 0)], _ => 0.055f, 7);
            site.Main.Rod(wood.Varied(random), [new(side * size * 0.5f, 2.02f, -0.3f), new(side * size * 0.5f, 2.02f, 0.3f)], _ => 0.032f, 6);
        }

        float Line(float x)
            => 2.02f - (0.17f * (1 - MathF.Pow(x / (size * 0.5f), 2)));

        site.Main.Rod(new Brush(Coating.Plain, new Color(0.86f, 0.79f, 0.63f)), [.. Enumerable.Range(0, 9).Select(index => (((index / 8f) * 2) - 1) * size * 0.5f).Select(x => new Vector3(x, Line(x), 0))], _ => 0.011f, 4, false);
        Color[] cloths = [new(0.93f, 0.88f, 0.77f), new(0.55f, 0.66f, 0.7f), new(0.85f, 0.55f, 0.42f), new(0.88f, 0.76f, 0.5f), new(0.93f, 0.9f, 0.84f), new(0.6f, 0.62f, 0.45f)];

        for (float at = -size * 0.5f + 0.42f; at < (size * 0.5f) - 0.5f;)
        {
            float wide = 0.55f + (random.NextSingle() * 0.65f);
            float tall = 0.7f + (random.NextSingle() * 0.55f);
            Color tint = cloths[random.Next(cloths.Length)];
            float left = at;
            float fold = random.NextSingle() * 6;
            bool isShirt = random.NextSingle() < 0.4f;
            wide = isShirt ? 0.62f : MathF.Min(wide, (size * 0.5f) - 0.2f - at);
            site.Main.Sheet(new Brush(Coating.Canvas, tint, 0, 0.04f), 6, 5, (u, v) =>
            {
                float x = left + (u * wide);
                return new Vector3(x + (v * 0.03f * MathF.Sin(u * 5)), Line(x) - (v * tall * (1 + (0.05f * MathF.Sin((u * 8) + fold)))), 0.045f * v * MathF.Sin((u * 13) + fold));
            }, Vector3.Back, null, (u, v) => (0.14f * MathF.Sin((u * 13) + fold) * v) - (0.1f * v), true, null, (_, v) => -0.002f - (0.2f * v * v));

            if (isShirt)
            {
                foreach (int side in new[] { -1, 1 })
                {
                    float shoulder = left + (side < 0 ? 0 : wide);
                    site.Main.Sheet(new Brush(Coating.Canvas, tint, -0.04f, -0.04f), 2, 3, (u, v) => new Vector3(shoulder + (side * ((u * 0.24f) + (v * 0.16f)) * (1 - (u * 0.1f))), Line(shoulder) - (v * 0.5f) - (u * 0.1f), 0.015f * side), Vector3.Back, null, null, true, null, (_, v) => -0.002f - (0.13f * v));
                }
            }

            foreach (float share in new[] { 0.06f, 0.94f })
            {
                site.Fine.Slab(new Brush(Coating.Wood, colors.Walk.Lightened(0.2f)), new Vector3(left + (wide * share), Line(left + (wide * share)) + 0.012f, 0), new Vector3(0.012f, 0.05f, 0.016f), 0);
            }

            at += wide + (isShirt ? 0.5f : 0.12f) + (random.NextSingle() * 0.2f);
        }
    }

    private void Board(Site site, Random random)
    {
        Brush wood = new Brush(Coating.Wood, colors.Beam).Varied(random);

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Beam(wood.Varied(random), new Vector3(side * 0.86f, -0.4f, 0), new Vector3(side * 0.85f, 2.08f, 0), 0.14f, 0.14f, Vector3.Back, random.Next(999), 0.025f);
        }

        site.Main.Slab(new Brush(Coating.Boards, colors.Walk).Varied(random), new Vector3(0, 1.32f, 0), new Vector3(0.82f, 0.62f, 0.035f), 0.014f);

        foreach (int side in new[] { -1, 1 })
        {
            for (int course = 0; course < 3; course++)
            {
                site.Main.Slab(new Brush(Coating.Shingles, colors.Roofs[2].Tint).Varied(random), new Vector3(0, 2.1f + (course * 0.1f), side * (0.34f - (course * 0.13f))), new Vector3(1.12f, 0.018f, 0.12f), 0.01f, new Basis(Vector3.Right, side * 0.62f), 0.012f, random.Next(999));
            }
        }

        (int Figure, float X, float Y, float Half)[] notices = [(13, -0.4f, 1.42f, 0.36f), (12, 0.32f, 1.6f, 0.2f), (15, 0.42f, 1.13f, 0.25f), (12, -0.06f, 1, 0.17f), (12, 0.04f, 1.56f, 0.14f)];

        foreach ((int figure, float x, float y, float half) in notices)
        {
            Site paper = site.In(new Transform3D(new Basis(Vector3.Back, (random.NextSingle() - 0.5f) * 0.16f), new Vector3(x, y, 0.045f + (random.NextSingle() * 0.012f))));
            glazier.Figure(paper, Vector3.Zero, figure, half, new Color(0.93f, 0.87f, 0.72f));
        }

        glazier.Figure(site.In(new Transform3D(new Basis(Vector3.Up, MathF.PI), new Vector3(0.2f, 1.4f, -0.045f))), Vector3.Zero, 12, 0.24f, new Color(0.9f, 0.84f, 0.7f));
    }

    // The arms of a signpost point where things really are, except on the lane that climbs for too long, where they point anywhere at the same thing.
    private void Sign(Site site, Fixture fixture, Random random)
    {
        Brush wood = new Brush(Coating.Wood, colors.Beam).Varied(random);
        site.Main.Rod(wood, [new(0, -0.5f, 0), new(0.02f, 1.2f, 0.01f), new(-0.02f, 2.42f, 0)], share => 0.085f - (share * 0.02f), 8);
        site.Main.Turned(wood.Lit(0.1f), new Vector3(-0.02f, 2.4f, 0), [new(0.1f, 0), new(0.1f, 0.04f), new(0, 0.16f)], 8);
        (Vector3 Place, int Emblem)[] aims = plan?.Id == SceneId.LongRise
            ? [(new(0, 60, -40), 9), (new(-60, -30, 40), 9), (new(70, 10, 30), 9)]
            : [.. new (Vector3, int)[] { (new(-76.5f, 0, -98.5f), 9), (new(107, 0, -5), 7), (new(-36, 0, -27), 0), (new(-44, 0, 50), 5), (new(-147, 0, 40), 11), (new(38, 0, 15), 4) }.Where(aim => Heading.FlatDistance(aim.Item1, fixture.Place) > 26).OrderBy(aim => Heading.FlatDistance(aim.Item1, fixture.Place)).Take(3)];

        for (int index = 0; index < aims.Length; index++)
        {
            Vector3 way = aims[index].Place - fixture.Place;
            float yaw = MathF.Atan2(-way.Z, way.X) - fixture.Yaw;
            float rise = plan?.Id == SceneId.LongRise ? MathF.Atan2(way.Y, Heading.Flat(way).Length()) : (random.NextSingle() - 0.5f) * 0.12f;
            Site arm = site.In(new Transform3D(new Basis(Vector3.Up, yaw) * new Basis(Vector3.Back, rise), new Vector3(0, 2.12f - (index * 0.34f), 0)));
            Brush paint = new Brush(Coating.Wood, colors.Walk.Lightened(0.12f)).Varied(random, 0.12f);
            arm.Main.Slab(paint, new Vector3(0.42f, 0, 0), new Vector3(0.48f, 0.135f, 0.024f), 0.014f, null, 0.01f, random.Next(999));

            foreach (int side in new[] { -1, 1 })
            {
                // It ends in a point.
                arm.Main.Plate(paint.Lit(0.03f), new Vector3(0.89f, 0.135f, side * 0.023f), new Vector3(1.1f, 0.01f, side * 0.018f), new Vector3(1.1f, -0.01f, side * 0.018f), new Vector3(0.89f, -0.135f, side * 0.023f), new Vector3(0, 0, side));
                Rect2 part = new(new Vector2(aims[index].Emblem % 4, aims[index].Emblem / 4) * 0.25f, new Vector2(0.25f, 0.25f));
                float x = 0.48f;
                arm.Main.Plate(new Brush(Coating.Emblems, Colors.White * 0.5f), new Vector3(x - (side * 0.12f), 0.12f, side * 0.027f), new Vector3(x + (side * 0.12f), 0.12f, side * 0.027f), new Vector3(x + (side * 0.12f), -0.12f, side * 0.027f), new Vector3(x - (side * 0.12f), -0.12f, side * 0.027f), new Vector3(0, 0, side), part);
            }

            arm.Main.Plate(paint.Lit(-0.2f), new Vector3(0.89f, 0.135f, -0.023f), new Vector3(1.1f, 0.01f, -0.018f), new Vector3(1.1f, 0.01f, 0.018f), new Vector3(0.89f, 0.135f, 0.023f), Vector3.Up);
            arm.Main.Plate(paint.Lit(-0.3f), new Vector3(0.89f, -0.135f, -0.023f), new Vector3(1.1f, -0.01f, -0.018f), new Vector3(1.1f, -0.01f, 0.018f), new Vector3(0.89f, -0.135f, 0.023f), Vector3.Down);
        }
    }

    private void Wood(Site site, Random random)
    {
        float radius = 0.098f;

        for (int row = 0; row < 5; row++)
        {
            int count = row % 2 == 0 ? 11 : 10;

            for (int log = 0; log < count; log++)
            {
                float x = ((log - ((count - 1) * 0.5f)) * 0.2f) + ((random.NextSingle() - 0.5f) * 0.01f);
                float y = radius + (row * 0.172f);
                float reach = 0.33f + (random.NextSingle() * 0.05f);
                Brush bark = new Brush(Coating.Bark, colors.Bark).Varied(random, 0.15f);
                site.Main.Rod(bark, [new(x, y, -reach), new(x, y, reach)], _ => radius, 7, false);

                foreach (int side in new[] { -1, 1 })
                {
                    site.Main.Turned(new Brush(Coating.Plain, new Color(0.84f, 0.68f, 0.47f), 0, random.NextSingle() * 0.12f).Varied(random), new Vector3(x, y, side * reach), [new(radius, 0), new(0, 0.012f)], 7, new Basis(Vector3.Right, side * MathF.PI * 0.5f), [-0.28f, 0.06f]);
                }
            }
        }

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Rod(new Brush(Coating.Bark, colors.Walk), [new(side * 1.16f, -0.2f, 0), new(side * 1.17f, 1.06f, 0)], _ => 0.045f, 6);
        }
    }

    private void Trough(Site site, Random random)
    {
        Brush stone = new Brush(Coating.Stone, colors.Stone.Darkened(0.05f)).Varied(random);

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Slab(stone, new Vector3(0, 0.3f, side * 0.29f), new Vector3(0.9f, 0.3f, 0.06f), 0.03f, null, 0.015f, random.Next(999));
            site.Main.Slab(stone, new Vector3(side * 0.84f, 0.3f, 0), new Vector3(0.06f, 0.29f, 0.26f), 0.025f, null, 0.012f, random.Next(999));
        }

        site.Main.Plate(new Brush(Coating.Plain, new Color(0.38f, 0.54f, 0.58f), 0, 0.12f), new Vector3(-0.8f, 0.48f, -0.25f), new Vector3(0.8f, 0.48f, -0.25f), new Vector3(0.8f, 0.48f, 0.25f), new Vector3(-0.8f, 0.48f, 0.25f), Vector3.Up);
        site.Main.Plate(new Brush(Coating.Plain, new Color(0.66f, 0.8f, 0.82f), 0, 0.2f), new Vector3(-0.5f, 0.484f, -0.12f), new Vector3(0.2f, 0.484f, -0.17f), new Vector3(0.1f, 0.484f, -0.1f), new Vector3(-0.42f, 0.484f, -0.05f), Vector3.Up);
    }

    private void Bollard(Site site, Random random)
    {
        site.Main.Turned(new Brush(Coating.Stone, colors.Stone.Darkened(0.12f)).Varied(random), Vector3.Zero, [new(0.24f, -0.3f), new(0.23f, 0.04f), new(0.16f, 0.12f), new(0.15f, 0.36f), new(0.21f, 0.46f), new(0.2f, 0.56f), new(0.12f, 0.61f), new(0, 0.63f)], 11);

        for (int turn = 0; turn < 3; turn++)
        {
            Rope(site, new Vector3(0, 0.17f + (turn * 0.05f), 0), 0.17f, 0.026f);
        }
    }

    private void Stall(Site site, int variant, Random random)
    {
        Brush wood = new Brush(Coating.Wood, colors.Walk.Darkened(0.05f)).Varied(random);
        Color stripes = new[] { new Color(0.82f, 0.44f, 0.32f), new Color(0.4f, 0.57f, 0.6f), new Color(0.78f, 0.56f, 0.28f), new Color(0.56f, 0.6f, 0.36f), new Color(0.6f, 0.42f, 0.55f) }[variant % 5];
        site.Main.Slab(new Brush(Coating.Boards, colors.Walk).Varied(random), new Vector3(0, 0.44f, 0.25f), new Vector3(1.22f, 0.44f, 0.38f), 0.014f);
        site.Main.Slab(wood, new Vector3(0, 0.915f, 0.25f), new Vector3(1.32f, 0.035f, 0.47f), 0.014f, null, 0.008f, 3);
        site.Main.Sheet(new Brush(Coating.Stripes, stripes, 0, -0.03f), 10, 2, (u, v) => new Vector3((u - 0.5f) * 2.56f, 0.94f - (v * (0.5f + (0.05f * MathF.Sin(u * 17)))), 0.735f + (0.02f * v * MathF.Sin(u * 21))), Vector3.Back, (u, v) => new Vector2(u * 2.6f, v * 0.5f), (_, v) => 0.05f - (0.22f * v), true);

        foreach (int x in new[] { -1, 1 })
        {
            site.Main.Rod(wood.Varied(random), [new(x * 1.24f, -0.2f, 0.72f), new(x * 1.24f, 2.22f, 0.78f)], _ => 0.042f, 7);
            site.Main.Rod(wood.Varied(random), [new(x * 1.24f, -0.2f, -0.72f), new(x * 1.24f, 2.5f, -0.74f)], _ => 0.042f, 7);
        }

        site.Main.Sheet(new Brush(Coating.Stripes, stripes, -0.012f), 10, 6, (u, v) => new Vector3((u - 0.5f) * 2.86f, 2.54f - (v * 0.36f) - (0.1f * MathF.Sin(v * MathF.PI)) - (0.05f * MathF.Sin(u * MathF.PI)), -0.86f + (v * 1.82f)), new Vector3(0, 1, 0.2f), (u, v) => new Vector2(u * 2.86f, v * 1.8f), (_, v) => 0.12f - (v * 0.08f), true);

        for (int index = 0; index < 9; index++)
        {
            float left = ((index / 9f) - 0.5f) * 2.86f;
            site.Main.Sheet(new Brush(Coating.Stripes, stripes, -0.025f, -0.05f), 4, 1, (u, v) => new Vector3(left + (u * 2.86f / 9), 2.185f - (0.05f * MathF.Sin((left / 2.86f + 0.5f) * MathF.PI)) - (v * (0.09f + (0.1f * MathF.Sin(u * MathF.PI)))), 0.965f), Vector3.Back, (u, _) => new Vector2(left + 1.43f + (u * 2.86f / 9), 0.7f), null, true);
        }

        Wares(site.In(new Vector3(0, 0.95f, 0.25f)), variant % 5, random);
    }

    private void Wares(Site site, int variant, Random random)
    {
        for (int index = 0; index < 4; index++)
        {
            float x = (index - 1.5f) * 0.62f;
            Site here = site.In(new Vector3(x, 0, (random.NextSingle() - 0.5f) * 0.16f), (random.NextSingle() - 0.5f) * 0.4f);

            switch (variant)
            {
                case 1:
                    // Fish on a slab of ice, all looking the same way and none of them pleased.
                    for (int fish = 0; fish < 3; fish++)
                    {
                        Site laid = here.In(new Transform3D(new Basis(Vector3.Up, 0.2f - (fish * 0.1f)) * new Basis(Vector3.Back, MathF.PI * 0.5f), new Vector3((fish - 1) * 0.15f, 0.05f, 0)));
                        Fish(laid.Main.In(Transform3D.Identity.ScaledLocal(new Vector3(0.42f, 0.42f, 0.5f))), new Color(0.6f, 0.68f, 0.72f).Lerp(new Color(0.85f, 0.55f, 0.42f), fish == 1 ? 0.6f : 0.1f));
                    }

                    break;

                case 2:
                    Lantern(here.Main.In(new Vector3(0, 0.46f, 0)), new[] { new Color(0.93f, 0.6f, 0.34f), new Color(0.92f, 0.8f, 0.5f), new Color(0.82f, 0.42f, 0.36f), new Color(0.66f, 0.74f, 0.62f) }[index], 0.16f, index);
                    break;

                case 3:
                    Basket(here, random);

                    for (int loaf = 0; loaf < 5; loaf++)
                    {
                        here.Main.Lump(new Brush(Coating.Plain, new Color(0.82f, 0.56f, 0.3f), 0, 0.05f).Varied(random), new Vector3((random.NextSingle() - 0.5f) * 0.26f, 0.17f + (loaf * 0.02f), (random.NextSingle() - 0.5f) * 0.26f), new Vector3(0.1f, 0.065f, 0.075f), 0.06f, random.Next(99), 8, 0, new Basis(Vector3.Up, random.NextSingle() * 3));
                    }

                    break;

                case 4:
                    for (int pot = 0; pot < 3; pot++)
                    {
                        float size = 0.7f + (random.NextSingle() * 0.6f);
                        Color glaze = new[] { new Color(0.42f, 0.56f, 0.6f), new Color(0.8f, 0.6f, 0.38f), new Color(0.66f, 0.36f, 0.3f) }[(pot + index) % 3];
                        here.Main.Turned(new Brush(Coating.Plain, glaze, 0, 0.05f), new Vector3((pot - 1) * 0.2f, 0, (pot % 2 * 0.22f) - 0.1f), [new(0.05f * size, 0), new(0.1f * size, 0.08f * size), new(0.1f * size, 0.16f * size), new(0.05f * size, 0.25f * size), new(0.065f * size, 0.3f * size), new(0.045f * size, 0.29f * size), new(0, 0.2f * size)], 9);
                    }

                    break;

                default:
                    Basket(here, random);
                    Color fruit = new[] { new Color(0.8f, 0.3f, 0.24f), new Color(0.82f, 0.7f, 0.32f), new Color(0.88f, 0.54f, 0.24f), new Color(0.6f, 0.62f, 0.3f) }[index];

                    for (int piece = 0; piece < 11; piece++)
                    {
                        here.Main.Lump(new Brush(Coating.Plain, fruit, 0, 0.06f).Varied(random, 0.14f), new Vector3((random.NextSingle() - 0.5f) * 0.32f, 0.15f + (piece > 7 ? 0.08f : 0), (random.NextSingle() - 0.5f) * 0.32f), new Vector3(0.058f, 0.055f, 0.058f), 0, piece, 6);
                    }

                    break;
            }
        }
    }

    private void Basket(Site site, Random random)
        => site.Main.Turned(new Brush(Coating.Thatch, new Color(0.76f, 0.6f, 0.4f)).Varied(random), Vector3.Zero, [new(0.17f, 0), new(0.235f, 0.15f), new(0.25f, 0.17f), new(0.225f, 0.18f), new(0.2f, 0.12f), new(0, 0.11f)], 11, null, [-0.3f, 0, 0.14f, 0.16f, -0.2f, -0.35f]);

    private void Bed(Site site, Fixture fixture, Random random)
    {
        (float x, float z) = (3.6f * fixture.Size, 0.95f * fixture.Size);
        site.Main.Sheet(new Brush(Coating.Earth, new Color(0.46f, 0.35f, 0.28f)), 12, 8, (u, v) => new Vector3(((u * 2) - 1) * (x - 0.05f), 0.16f + (0.05f * MathF.Sin(v * MathF.PI * 6)), ((v * 2) - 1) * (z - 0.05f)), Vector3.Up, null, (_, v) => 0.12f * MathF.Sin(v * MathF.PI * 6));

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Beam(new Brush(Coating.Wood, colors.Pile).Varied(random), new Vector3(-x, 0.05f, side * z), new Vector3(x, 0.05f, side * z), 0.36f, 0.07f, new Vector3(0, 0, side), random.Next(999), 0.02f);
            site.Main.Beam(new Brush(Coating.Wood, colors.Pile).Varied(random), new Vector3(side * x, 0.05f, -z), new Vector3(side * x, 0.05f, z), 0.36f, 0.07f, new Vector3(side, 0, 0), random.Next(999), 0.02f);
        }

        for (int row = -1; row <= 1; row++)
        {
            for (float at = -x + 0.4f; at < x - 0.25f; at += fixture.Variant == 2 ? 1.15f : 0.62f)
            {
                Vector3 place = new(at + ((random.NextSingle() - 0.5f) * 0.12f), 0.2f, row * 0.58f);
                int crop = (fixture.Variant + row + 3) % 3;

                if (crop == 0)
                {
                    for (int leaf = 0; leaf < 6; leaf++)
                    {
                        float turn = leaf * 1.05f;
                        Vector3 way = new(MathF.Sin(turn), 0.55f, MathF.Cos(turn));
                        site.Main.Card(Spray.Cabbage, new Color(0.56f, 0.66f, 0.45f).Lerp(new Color(0.5f, 0.42f, 0.55f), row > 0 ? 0.45f : 0), place + (way * 0.1f), new Vector3(way.Z, 0, -way.X) * 0.19f, (way + new Vector3(0, 0.3f, 0)).Normalized() * 0.17f, way.Normalized(), 0.1f + (0.05f * (leaf % 2)), 0, 0.01f, 0.35f);
                    }
                }
                else if (crop == 1)
                {
                    // Beans climb up two poles that lean together.
                    foreach (int side in new[] { -1, 1 })
                    {
                        site.Main.Rod(new Brush(Coating.Bark, colors.Walk), [place + new Vector3(0, -0.1f, side * 0.14f), place + new Vector3(0, 1.35f, -side * 0.05f)], _ => 0.015f, 4, false);
                    }

                    for (int leaf = 0; leaf < 6; leaf++)
                    {
                        float turn = leaf * 2.4f;
                        Vector3 way = new(MathF.Sin(turn), 0.4f, MathF.Cos(turn));
                        site.Main.Card(leaf == 3 ? Spray.Flowers : Spray.Ivy, new Color(0.52f, 0.61f, 0.3f), place + (way * 0.09f) + new Vector3(0, leaf * 0.21f, 0), new Vector3(way.Z, 0, -way.X) * 0.2f, new Vector3(0, 0.2f, 0), way.Normalized(), 0.08f, 0.01f, 0.02f, 0.2f);
                    }
                }
                else
                {
                    Pumpkin(site.In(place, random.NextSingle() * 6), 0.13f + (random.NextSingle() * 0.12f), random);
                    site.Main.Card(Spray.Trail, new Color(0.52f, 0.6f, 0.32f), place + new Vector3(0.28f, 0.06f, 0), new Vector3(0.3f, 0, 0.1f), new Vector3(-0.08f, 0.05f, 0.24f), Vector3.Up, 0.05f, 0, 0, 0);
                }
            }
        }
    }

    private void Boulder(Site site, float size, Random random)
    {
        int seed = random.Next(9999);
        site.Main.Lump(new Brush(Coating.Rock, new Color(0.62f, 0.58f, 0.54f)).Varied(random), new Vector3(0, 0.12f * size, 0), new Vector3(0.84f, 0.65f, 0.8f) * size, 0.13f, seed, 14);
        site.Main.Lump(new Brush(Coating.Grass, new Color(0.52f, 0.58f, 0.3f)), new Vector3(0.04f * size, 0.2f * size, -0.02f * size), new Vector3(0.62f, 0.585f, 0.58f) * size, 0.13f, seed, 12, 0.02f);

        for (int index = 0; index < 5; index++)
        {
            float turn = (index * 1.3f) + random.NextSingle();
            site.Main.Lump(new Brush(Coating.Rock, new Color(0.6f, 0.56f, 0.52f)).Varied(random), new Vector3(MathF.Sin(turn) * 0.95f, 0.02f, MathF.Cos(turn) * 0.95f) * size, new Vector3(0.18f, 0.13f, 0.15f) * size * (0.6f + random.NextSingle()), 0.16f, random.Next(999), 7);
        }
    }

    private void SideStair(Site site, Fixture fixture, Random random)
    {
        float rise = fixture.Variant * 0.1f;
        float half = fixture.Size * 0.5f;
        int count = Math.Max((int)MathF.Round(rise / 0.16f), 1);
        float run = fixture.Size / count;
        Brush wood = new Brush(Coating.Wood, colors.Walk).Varied(random);

        for (int step = 0; step < count; step++)
        {
            float at = -half + ((step + 0.5f) * run);
            site.Main.Slab(wood.Varied(random, 0.14f), new Vector3(at, ((step + 0.5f) / count * rise) - 0.03f, 0), new Vector3((run * 0.5f) + 0.04f, 0.03f, 0.5f), 0.012f, null, 0.008f, random.Next(999));
        }

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Beam(new Brush(Coating.Wood, colors.Beam).Varied(random), new Vector3(-half, -0.12f, side * 0.5f), new Vector3(half, rise - 0.12f, side * 0.5f), 0.24f, 0.05f, new Vector3(0, 0, side), random.Next(999));
            site.Main.Beam(new Brush(Coating.Wood, colors.Beam).Varied(random), new Vector3(half + 1.1f, -0.4f, side * 0.42f), new Vector3(half + 1.1f, rise - 0.05f, side * 0.42f), 0.12f, 0.12f, new Vector3(0, 0, side), random.Next(999));
        }

        for (int board = 0; board < 5; board++)
        {
            site.Main.Slab(wood.Varied(random, 0.14f), new Vector3(half + 0.12f + (board * 0.24f), rise - 0.03f, 0), new Vector3(0.112f, 0.03f, 0.5f), 0.012f, null, 0.006f, random.Next(999));
        }
    }

    private void Plank(Site site, float size, Random random)
    {
        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Slab(new Brush(Coating.Wood, colors.Walk).Varied(random, 0.16f), new Vector3(side * 0.16f, -0.035f, (random.NextSingle() - 0.5f) * 0.1f), new Vector3(0.15f, 0.035f, size * 0.5f), 0.014f, new Basis(Vector3.Up, side * 0.008f), 0.008f, random.Next(999));
        }

        foreach (float share in new[] { -0.36f, 0.34f })
        {
            site.Main.Slab(new Brush(Coating.Wood, colors.Pile).Varied(random), new Vector3(0, -0.1f, size * share), new Vector3(0.33f, 0.035f, 0.05f), 0.012f);
        }
    }

    private void Pot(Site site, float size, Random random)
    {
        site.Main.Turned(new Brush(Coating.Plain, new Color(0.76f, 0.45f, 0.32f)).Varied(random), Vector3.Zero, [new(0.15f * size, 0), new(0.23f * size, 0.3f * size), new(0.26f * size, 0.31f * size), new(0.26f * size, 0.38f * size), new(0.21f * size, 0.38f * size), new(0.19f * size, 0.3f * size), new(0, 0.3f * size)], 13, null, [-0.2f, 0.02f, 0.05f, 0.12f, 0, -0.3f, -0.35f]);

        for (int index = 0; index < 9; index++)
        {
            float turn = index * 2.4f;
            Vector3 way = new(MathF.Sin(turn), 0.9f, MathF.Cos(turn));
            site.Main.Card(index % 3 == 0 ? Spray.Flowers : Spray.Bunch, index % 3 == 0 ? new Color(0.62f, 0.5f, 0.42f) : new Color(0.48f, 0.57f, 0.32f), new Vector3(0, 0.44f * size, 0) + (way * 0.12f * size), new Vector3(way.Z, 0, -way.X) * 0.21f * size, way.Normalized() * 0.21f * size, way.Normalized(), 0.12f, 0.005f, 0.02f, 0.3f);
        }
    }

    // A door in a frame that stands for itself and has never led anywhere.
    private void BlindDoor(Site site, Random random)
    {
        HouseStyle style = new()
        {
            Wall = new Brush(Coating.Plaster, colors.Plasters[0]),
            Plinth = new Brush(Coating.Rubble, colors.Rubbles[0]),
            Beam = new Brush(Coating.Wood, colors.Beam),
            Roof = new Brush(Coating.Shingles, colors.Roofs[2].Tint),
            Shutter = colors.Paints[0],
            Door = colors.Paints[random.Next(colors.Paints.Count)]
        };
        glazier.Door(site, 0, 0.12f, style, random, false);
    }

    // What nobody has built yet stands there as plain painted blocks of the size of its solids.
    private void Block(Site site, Fixture fixture)
    {
        Fixture plain = fixture with { Place = Vector3.Zero, Yaw = 0, Lean = Vector2.Zero, IsDistant = false };

        foreach (Solid solid in plain.Solids())
        {
            Vector3 middle = new(solid.Middle.X, (solid.Bottom + solid.Top) * 0.5f, solid.Middle.Y);
            float half = (solid.Top - solid.Bottom) * 0.5f;
            Brush brush = new(solid.Surface == Surface.Wood ? Coating.Boards : Coating.Rubble, solid.Surface == Surface.Wood ? colors.Walk : colors.Rubbles[0]);

            if (solid.IsRound)
            {
                site.Main.Turned(brush, middle with { Y = solid.Bottom }, [new(solid.Half.X, 0), new(solid.Half.X, half * 2), new(0, half * 2)], 14);
            }
            else
            {
                site.Main.Slab(brush, middle, new Vector3(solid.Half.X, half, solid.Half.Y), 0.03f, new Basis(Vector3.Up, solid.Yaw));
            }
        }
    }
}
