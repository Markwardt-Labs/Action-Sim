namespace Markwardt.LingeringSky;

/// <summary>Knows how the things are made that make a room look lived in: rugs, luggage, plants, sacks, tubs, reels, and what hangs from the ceiling.</summary>
internal sealed class ChattelBook
{
    private readonly PlaceColors colors = new();
    private readonly Whittler whittler = new();
    private readonly Glazier glazier = new();
    private readonly Color honey = new(0.72f, 0.52f, 0.34f);
    private readonly Color[] skins = [new(0.62f, 0.4f, 0.27f), new(0.42f, 0.5f, 0.46f), new(0.7f, 0.55f, 0.36f), new(0.5f, 0.32f, 0.32f), new(0.38f, 0.42f, 0.52f)];

    // The colors of rugs: the ground, the border and the pattern.
    private readonly (Color Ground, Color Border, Color Figure)[] rugs =
    [
        (new(0.66f, 0.28f, 0.25f), new(0.3f, 0.36f, 0.42f), new(0.9f, 0.76f, 0.5f)),
        (new(0.34f, 0.46f, 0.5f), new(0.78f, 0.5f, 0.32f), new(0.92f, 0.85f, 0.68f)),
        (new(0.8f, 0.62f, 0.38f), new(0.55f, 0.3f, 0.28f), new(0.4f, 0.46f, 0.38f)),
        (new(0.5f, 0.55f, 0.4f), new(0.86f, 0.76f, 0.56f), new(0.72f, 0.38f, 0.3f))
    ];

    /// <summary>Builds something in its own frame.</summary>
    /// <param name="site">The frame of the thing.</param>
    /// <param name="fixture">The thing.</param>
    /// <param name="random">What chance is taken from.</param>
    /// <returns>Whether it knows how.</returns>
    public bool Build(Site site, Fixture fixture, Random random)
    {
        switch (fixture.Kind)
        {
            case FixtureKind.Rug:
                Rug(site, fixture.Size, fixture.Variant);
                return true;

            case FixtureKind.Luggage:
                Luggage(site, fixture.Variant, random);
                return true;

            case FixtureKind.LeafyPot:
                Plant(site, fixture.Size, fixture.Variant, random);
                return true;

            case FixtureKind.MailSacks:
                Mail(site, fixture.Variant, random);
                return true;

            case FixtureKind.WashTub:
                Tub(site, fixture.Variant, random);
                return true;

            case FixtureKind.Scuttle:
                Scuttle(site);
                return true;

            case FixtureKind.LuggageScale:
                Scale(site);
                return true;

            case FixtureKind.HandTruck:
                Truck(site, random);
                return true;

            case FixtureKind.RopeReels:
                Reels(site, random);
                return true;

            case FixtureKind.Overhead:
                Overhead(site, fixture.Size, fixture.Variant, random);
                return true;

            case FixtureKind.Regulator:
                Regulator(site, random);
                return true;

            default:
                return false;
        }
    }

    // A woven rug with a border, a row of diamonds and fringes at both ends. It does not lie quite flat.
    private void Rug(Site site, float size, int variant)
    {
        (Color ground, Color border, Color figure) = rugs[variant % rugs.Length];
        Vector2 half = new Vector2(0.92f, 0.6f) * size;
        Brush cloth = new(Coating.Canvas, ground);
        Layer(half, border, 0.012f);
        Layer(half * new Vector2(0.92f, 0.88f), figure, 0.015f);
        Layer(half * new Vector2(0.89f, 0.835f), ground, 0.018f);
        int count = 5;

        for (int row = -1; row <= 1; row++)
        {
            for (int index = 0; index < count - (row == 0 ? 0 : 1); index++)
            {
                float x = (index - ((count - (row == 0 ? 1 : 2)) * 0.5f)) * half.X * 0.33f;
                Diamond(new Vector2(x, row * half.Y * 0.42f), new Vector2(half.X * 0.12f, half.Y * 0.27f), row == 0 ? figure : border, 0.021f);
                Diamond(new Vector2(x, row * half.Y * 0.42f), new Vector2(half.X * 0.06f, half.Y * 0.13f), row == 0 ? border : figure, 0.024f);
            }
        }

        foreach (int side in new[] { -1, 1 })
        {
            for (int thread = 0; thread < 24; thread++)
            {
                float z = (((thread + 0.5f) / 12) - 1) * half.Y;
                site.Fine.Slab(whittler.Paint(new Color(0.9f, 0.84f, 0.7f)), new Vector3(side * (half.X + 0.03f), 0.008f, z), new Vector3(0.035f, 0.004f, half.Y * 0.02f), 0, new Basis(Vector3.Up, MathF.Sin(thread * 2.3f) * 0.2f));
            }
        }

        void Layer(Vector2 reach, Color tint, float high)
            => site.Main.Sheet(cloth with { Tint = tint }, 8, 5, (u, v) => new Vector3(((u * 2) - 1) * reach.X, high, ((v * 2) - 1) * reach.Y), Vector3.Up, null, (u, v) => 0.05f * MathF.Sin((u * 9) + (v * 5)));

        void Diamond(Vector2 middle, Vector2 reach, Color tint, float high)
            => site.Fine.Plate(cloth with { Tint = tint }, new Vector3(middle.X, high, middle.Y - reach.Y), new Vector3(middle.X + reach.X, high, middle.Y), new Vector3(middle.X, high, middle.Y + reach.Y), new Vector3(middle.X - reach.X, high, middle.Y), Vector3.Up);
    }

    private void Luggage(Site site, int variant, Random random)
    {
        switch (variant)
        {
            case 0:
                Trunk(site, new Vector3(0.5f, 0.24f, 0.28f), skins[0], random);
                Trunk(site.In(new Vector3(-0.08f, 0.5f, 0), 0.08f), new Vector3(0.38f, 0.17f, 0.23f), skins[1], random);
                Hatbox(site.In(new Vector3(-0.12f, 0.86f, 0)), new Color(0.74f, 0.54f, 0.5f));
                Umbrella(site.In(new Transform3D(new Basis(Vector3.Back, -0.2f), new Vector3(0.42f, 0.02f, 0.3f))), new Color(0.3f, 0.36f, 0.44f));
                break;

            case 1:
                Trunk(site, new Vector3(0.48f, 0.23f, 0.26f), skins[3], random);
                Bag(site.In(new Vector3(0.05f, 0.48f, 0), -0.15f), new Color(0.48f, 0.4f, 0.34f));
                break;

            case 2:
                Upright(site.In(new Vector3(-0.2f, 0, -0.06f)), new Vector3(0.25f, 0.2f, 0.09f), skins[2]);
                Upright(site.In(new Transform3D(new Basis(Vector3.Up, 0.12f) * new Basis(Vector3.Right, -0.12f), new Vector3(-0.12f, 0, 0.13f))), new Vector3(0.21f, 0.16f, 0.075f), skins[4]);
                Bag(site.In(new Vector3(0.28f, 0, 0), 0.2f), skins[3]);
                break;

            default:
                // Parcels in brown paper, tied up with string.
                (Vector3 Middle, Vector3 Half, float Turn)[] parcels = [(new(0, 0.17f, 0), new(0.36f, 0.17f, 0.26f), 0.05f), (new(-0.08f, 0.44f, -0.02f), new(0.25f, 0.1f, 0.2f), -0.14f), (new(-0.04f, 0.6f, 0), new(0.14f, 0.06f, 0.12f), 0.4f), (new(0.27f, 0.41f, 0.02f), new(0.08f, 0.07f, 0.16f), 0.1f)];

                foreach ((Vector3 middle, Vector3 half, float turn) in parcels)
                {
                    Site parcel = site.In(middle, turn);
                    parcel.Main.Slab(whittler.Paint(new Color(0.78f, 0.62f, 0.43f)).Varied(random), Vector3.Zero, half, 0.012f, null, 0.004f, random.Next(99));
                    parcel.Fine.Slab(whittler.Paint(new Color(0.9f, 0.84f, 0.68f)), Vector3.Zero, new Vector3(0.005f, half.Y + 0.004f, half.Z + 0.004f), 0);
                    parcel.Fine.Slab(whittler.Paint(new Color(0.9f, 0.84f, 0.68f)), Vector3.Zero, new Vector3(half.X + 0.004f, half.Y + 0.004f, 0.005f), 0);
                    parcel.Fine.Slab(whittler.Paint(new Color(0.94f, 0.9f, 0.8f), 0.08f), new Vector3(half.X * 0.4f, 0, half.Z + 0.002f), new Vector3(half.X * 0.32f, half.Y * 0.42f, 0.002f), 0);
                }

                break;
        }
    }

    // A trunk with straps, corners and labels of places it has been to.
    private void Trunk(Site site, Vector3 half, Color skin, Random random)
    {
        site.Main.Slab(new Brush(Coating.Canvas, skin), new Vector3(0, half.Y, 0), half, 0.028f, null, 0.004f, 3);
        site.Fine.Slab(whittler.Paint(skin.Darkened(0.35f)), new Vector3(0, half.Y * 1.36f, 0), new Vector3(half.X + 0.004f, 0.008f, half.Z + 0.004f), 0);

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Slab(whittler.Paint(skin.Darkened(0.42f)), new Vector3(side * half.X * 0.55f, half.Y, 0), new Vector3(0.026f, half.Y + 0.007f, half.Z + 0.007f), 0);
            site.Fine.Slab(whittler.Paint(colors.Brass, 0.08f), new Vector3(side * half.X * 0.55f, half.Y * 1.25f, half.Z + 0.01f), new Vector3(0.03f, 0.026f, 0.006f), 0);

            foreach (int end in new[] { 0, 2 })
            {
                site.Fine.Slab(whittler.Paint(colors.Brass, 0.04f), new Vector3(side * (half.X - 0.03f), half.Y * end, half.Z - 0.03f) + new Vector3(0, end == 0 ? 0.03f : -0.03f, 0), new Vector3(0.036f, 0.036f, 0.036f), 0.012f);
            }
        }

        site.Fine.Slab(whittler.Paint(colors.Brass, 0.1f), new Vector3(0, half.Y * 1.3f, half.Z + 0.006f), new Vector3(0.035f, 0.045f, 0.006f), 0);

        for (int label = 0; label < 3; label++)
        {
            Color tint = whittler.Dyes[random.Next(7)].Lightened(0.25f);
            site.Fine.Slab(whittler.Paint(tint, 0.06f), new Vector3((label - 1) * half.X * 0.28f + (half.X * 0.05f), half.Y * (0.55f + (label % 2 * 0.22f)), half.Z + 0.003f), new Vector3(0.05f, 0.034f, 0.002f), 0, new Basis(Vector3.Back, (random.NextSingle() - 0.5f) * 0.6f));
        }
    }

    private void Upright(Site site, Vector3 half, Color skin)
    {
        site.Main.Slab(new Brush(Coating.Canvas, skin), new Vector3(0, half.Y, 0), half, 0.024f);

        foreach (int side in new[] { -1, 1 })
        {
            site.Fine.Slab(whittler.Paint(skin.Darkened(0.4f)), new Vector3(side * half.X * 0.55f, half.Y, 0), new Vector3(0.016f, half.Y + 0.005f, half.Z + 0.005f), 0);
        }

        site.Fine.Rod(whittler.Paint(skin.Darkened(0.5f)), [new(-0.055f, half.Y * 2, 0), new(-0.05f, (half.Y * 2) + 0.035f, 0), new(0.05f, (half.Y * 2) + 0.035f, 0), new(0.055f, half.Y * 2, 0)], _ => 0.011f, 6);
        site.Fine.Slab(whittler.Paint(new Color(0.93f, 0.88f, 0.76f), 0.08f), new Vector3(half.X * 0.05f, half.Y * 0.9f, half.Z + 0.003f), new Vector3(0.05f, 0.035f, 0.002f), 0, new Basis(Vector3.Back, 0.2f));
    }

    private void Bag(Site site, Color skin)
    {
        site.Main.Sheet(whittler.Paint(skin, 0.02f), 14, 4, (u, v) =>
        {
            float turn = u * MathF.Tau;
            float close = 1 - (0.72f * v * v);
            return new Vector3(MathF.Sin(turn) * 0.19f * (1 - (v * 0.08f)), v * 0.23f, MathF.Cos(turn) * 0.1f * close);
        }, Vector3.Up, null, (u, v) => (0.1f * MathF.Cos(u * MathF.Tau)) - 0.05f + (v * 0.1f), true);
        site.Fine.Rod(whittler.Paint(colors.Brass, 0.08f), [new(-0.17f, 0.235f, 0), new(0.17f, 0.235f, 0)], _ => 0.014f, 6);
        site.Fine.Rod(whittler.Paint(skin.Darkened(0.4f)), [new(-0.08f, 0.24f, 0), new(-0.06f, 0.32f, 0), new(0.06f, 0.32f, 0), new(0.08f, 0.24f, 0)], _ => 0.011f, 6);
    }

    private void Hatbox(Site site, Color tint)
    {
        site.Main.Turned(new Brush(Coating.Canvas, tint), Vector3.Zero, [new(0.17f, 0), new(0.17f, 0.14f), new(0.182f, 0.14f), new(0.182f, 0.19f), new(0, 0.2f)], 16);
        site.Fine.Turned(whittler.Paint(new Color(0.93f, 0.86f, 0.7f)), Vector3.Zero, [new(0.172f, 0.05f), new(0.172f, 0.075f)], 16);
    }

    private void Umbrella(Site site, Color cloth)
    {
        site.Main.Turned(new Brush(Coating.Canvas, cloth), Vector3.Zero, [new(0.008f, 0), new(0.03f, 0.12f), new(0.036f, 0.42f), new(0.02f, 0.58f), new(0, 0.6f)], 8);
        site.Fine.Rod(whittler.Paint(honey), [new(0, 0.56f, 0), new(0, 0.76f, 0), new(0.02f, 0.82f, 0), new(0.06f, 0.82f, 0), new(0.075f, 0.77f, 0)], _ => 0.011f, 6);
    }

    // A fern, or something with broad leaves, in a pot on a saucer.
    private void Plant(Site site, float size, int variant, Random random)
    {
        Site here = site.In(new Transform3D(Basis.FromScale(Vector3.One * size), Vector3.Zero));
        Color clay = variant == 0 ? new Color(0.5f, 0.6f, 0.64f) : new Color(0.76f, 0.48f, 0.36f);
        here.Main.Turned(whittler.Paint(clay, 0.03f), Vector3.Zero, [new(0.2f, 0), new(0.21f, 0.025f), new(0.15f, 0.03f), new(0.19f, 0.3f), new(0.225f, 0.32f), new(0.225f, 0.38f), new(0.19f, 0.38f), new(0.17f, 0.34f)], 14);
        here.Main.Turned(new Brush(Coating.Earth, new Color(0.4f, 0.3f, 0.25f)), new Vector3(0, 0.345f, 0), [new(0.18f, 0), new(0, 0.01f)], 10);

        if (variant == 0)
        {
            for (int ring = 0; ring < 2; ring++)
            {
                whittler.Bush(here, new Vector3(0, 0.36f - (ring * 0.02f), 0), 0.27f + (ring * 0.08f), new Color(0.4f, 0.54f, 0.32f).Lerp(new Color(0.56f, 0.62f, 0.34f), ring), null, random);
            }

            return;
        }

        // Each leaf is a blade that bends over under its own weight.
        for (int leaf = 0; leaf < 15; leaf++)
        {
            float turn = leaf * 2.4f;
            float reach = 0.24f + (leaf % 3 * 0.1f);
            float high = 0.78f - (leaf % 3 * 0.15f) + (random.NextSingle() * 0.1f);
            Vector3 way = new(MathF.Sin(turn), 0, MathF.Cos(turn));
            Vector3 aside = new(way.Z, 0, -way.X);
            Color green = new Color(0.32f, 0.47f, 0.3f).Lerp(new Color(0.5f, 0.6f, 0.34f), random.NextSingle());
            here.Main.Sheet(whittler.Paint(green, 0.04f), 2, 7, (u, v) =>
            {
                float wide = 0.062f * MathF.Pow(MathF.Sin((0.04f + (v * 0.95f)) * MathF.PI), 0.7f);
                Vector3 spine = (way * reach * v * v * 1.25f) + new Vector3(0, 0.36f + (high * ((v * 1.5f) - (v * v * v * 0.72f))), 0);
                return spine + (aside * ((u * 2) - 1) * wide) + new Vector3(0, 0.016f * MathF.Abs((u * 2) - 1), 0);
            }, Vector3.Up, null, (u, v) => (u == 0.5f ? -0.14f : 0.06f) + (0.16f * v), true, null, (_, v) => -0.001f - (0.012f * v * v));
        }
    }

    // Sacks that hang open in a frame, or lie about filled.
    private void Mail(Site site, int variant, Random random)
    {
        Brush cloth = new Brush(Coating.Canvas, new Color(0.8f, 0.72f, 0.56f)).Varied(random, 0.05f);

        if (variant == 0)
        {
            Brush wood = whittler.Wood(random, honey);

            foreach (int side in new[] { -1, 1 })
            {
                site.Main.Slab(wood, new Vector3(side * 0.47f, 0.4f, 0), new Vector3(0.018f, 0.4f, 0.24f), 0.008f);
                site.Main.Sheet(cloth, 12, 6, (u, v) =>
                {
                    float turn = u * MathF.Tau;
                    float round = 0.2f + (0.025f * MathF.Sin(v * MathF.PI)) + (0.012f * MathF.Sin((turn * 5) + (v * 4)));
                    return new Vector3((side * 0.225f) + (MathF.Sin(turn) * round), 0.05f + ((1 - v) * 0.69f), MathF.Cos(turn) * round * 1.05f);
                }, Vector3.Up, null, (u, v) => (0.08f * MathF.Sin(u * 31)) - (0.15f * v), true);
                glazier.Write(site.In(new Vector3(side * 0.225f, 0.42f, 0.245f)), "POST", 0.13f, 0.36f, cloth.Tint);

                for (int letter = 0; letter < 8; letter++)
                {
                    site.Fine.Slab(whittler.Paint(new Color(0.94f, 0.89f, 0.77f), 0.06f).Varied(random, 0.08f), new Vector3((side * 0.225f) + ((random.NextSingle() - 0.5f) * 0.16f), 0.63f + (letter * 0.012f), (random.NextSingle() - 0.5f) * 0.16f), new Vector3(0.075f, 0.003f, 0.05f), 0, new Basis(Vector3.Up, random.NextSingle() * 3) * new Basis(Vector3.Right, (random.NextSingle() - 0.5f) * 0.9f));
                }
            }

            foreach (int end in new[] { -1, 1 })
            {
                site.Main.Slab(wood, new Vector3(0, 0.77f, end * 0.235f), new Vector3(0.48f, 0.02f, 0.015f), 0.006f);
            }

            return;
        }

        foreach ((float x, float y, float z, float lean) in new[] { (-0.24f, 0f, 0f, 0.05f), (0.24f, 0, 0.02f, -0.08f), (0.04f, 0.42f, -0.04f, 1.4f) })
        {
            Site sack = site.In(new Transform3D(new Basis(Vector3.Up, x) * new Basis(Vector3.Back, lean), new Vector3(x + (lean > 1 ? 0.22f : 0), y + (lean > 1 ? 0.16f : 0), z)));
            sack.Main.Lump(cloth.Varied(random, 0.05f), new Vector3(0, 0.24f, 0), new Vector3(0.23f, 0.28f, 0.19f), 0.07f, random.Next(99), 12, 0.14f);
            sack.Main.Turned(cloth.Lit(0.05f), new Vector3(0, 0.48f, 0), [new(0.07f, 0), new(0.045f, 0.05f), new(0.09f, 0.14f), new(0.02f, 0.11f)], 9);
            sack.Fine.Turned(whittler.Paint(new Color(0.7f, 0.34f, 0.28f)), new Vector3(0, 0.52f, 0), [new(0.052f, 0), new(0.052f, 0.02f)], 9);
        }
    }

    private void Tub(Site site, int variant, Random random)
    {
        Brush wood = whittler.Wood(random, new Color(0.7f, 0.56f, 0.42f));

        for (int leg = 0; leg < 3; leg++)
        {
            float turn = (leg * MathF.Tau / 3) + 0.4f;
            site.Main.Slab(wood.Lit(-0.1f), new Vector3(MathF.Sin(turn) * 0.33f, 0.17f, MathF.Cos(turn) * 0.33f), new Vector3(0.05f, 0.17f, 0.03f), 0.008f, new Basis(Vector3.Up, turn));
        }

        site.Main.Turned(new Brush(Coating.Boards, wood.Tint), new Vector3(0, 0.33f, 0), [new(0.36f, 0), new(0.43f, 0.38f), new(0.405f, 0.38f), new(0.39f, 0.26f)], 18, null, [-0.2f, 0.05f, 0.12f, -0.3f]);

        foreach (float high in new[] { 0.41f, 0.63f })
        {
            float round = 0.36f + ((high - 0.33f) * 0.184f) + 0.006f;
            site.Fine.Turned(whittler.Paint(colors.Iron), new Vector3(0, high, 0), [new(round, 0), new(round + 0.007f, 0.035f)], 18);
        }

        site.Main.Turned(whittler.Paint(variant == 0 ? new Color(0.72f, 0.83f, 0.86f) : new Color(0.6f, 0.66f, 0.8f), 0.14f), new Vector3(0, 0.6f, 0), [new(0.4f, 0), new(0, 0.004f)], 16);

        for (int bubble = 0; bubble < 17; bubble++)
        {
            float turn = bubble * 2.4f;
            float round = MathF.Sqrt(bubble / 17f) * 0.3f;
            float size = 0.05f + (random.NextSingle() * 0.045f);
            site.Fine.Lump(whittler.Paint(new Color(0.95f, 0.97f, 0.98f), 0.16f), new Vector3(MathF.Sin(turn) * round, 0.605f, MathF.Cos(turn) * round), new Vector3(size, size * 0.7f, size), 0, bubble, 7, 0.5f);
        }

        // The washboard leans in it, and something hangs over the rim.
        Site board = site.In(new Transform3D(new Basis(Vector3.Right, -0.42f), new Vector3(0.06f, 0.5f, -0.06f)));
        board.Main.Slab(wood.Lit(0.05f), new Vector3(0, 0.22f, -0.01f), new Vector3(0.17f, 0.26f, 0.008f), 0);

        for (int ridge = 0; ridge < 9; ridge++)
        {
            board.Fine.Rod(whittler.Paint(new Color(0.68f, 0.7f, 0.72f), 0.08f), [new(-0.15f, 0.08f + (ridge * 0.036f), 0.004f), new(0.15f, 0.08f + (ridge * 0.036f), 0.004f)], _ => 0.012f, 5, false);
        }

        foreach (int side in new[] { -1, 1 })
        {
            board.Main.Slab(wood, new Vector3(side * 0.165f, 0.2f, 0), new Vector3(0.016f, 0.3f, 0.016f), 0);
        }

        whittler.Cloth(site.In(new Vector3(-0.16f, 0.715f, 0.42f), -0.3f), new Brush(Coating.Canvas, variant == 0 ? new Color(0.9f, 0.7f, 0.6f) : new Color(0.93f, 0.9f, 0.8f)), 0.26f, 0.3f, 3, 0.008f);
    }

    private void Scuttle(Site site)
    {
        Brush iron = whittler.Paint(new Color(0.36f, 0.34f, 0.38f), 0.03f);
        site.Main.Turned(iron, Vector3.Zero, [new(0.12f, 0), new(0.1f, 0.03f), new(0.15f, 0.22f), new(0.17f, 0.27f), new(0.15f, 0.27f), new(0.12f, 0.2f)], 13);
        site.Fine.Rod(iron, [new(-0.155f, 0.25f, 0), new(-0.1f, 0.38f, 0), new(0.1f, 0.38f, 0), new(0.155f, 0.25f, 0)], _ => 0.009f, 5);

        for (int coal = 0; coal < 9; coal++)
        {
            float turn = coal * 2.4f;
            float round = MathF.Sqrt(coal / 9f) * 0.12f;
            site.Main.Lump(whittler.Paint(new Color(0.2f, 0.19f, 0.23f), 0.08f), new Vector3(MathF.Sin(turn) * round, 0.24f, MathF.Cos(turn) * round), Vector3.One * 0.045f, 0.35f, coal, 6);
        }

        site.Fine.Rod(whittler.Paint(colors.Brass, 0.05f), [new(0.2f, 0.01f, 0.1f), new(0.21f, 0.56f, -0.18f)], _ => 0.009f, 5);
        site.Fine.Lump(whittler.Paint(colors.Brass, 0.08f), new Vector3(0.21f, 0.58f, -0.19f), Vector3.One * 0.02f, 0, 1, 7);
    }

    private void Scale(Site site)
    {
        Brush iron = whittler.Paint(new Color(0.34f, 0.42f, 0.4f), 0.03f);
        Brush brass = whittler.Paint(colors.Brass, 0.08f);
        site.Main.Slab(iron, new Vector3(0, 0.07f, 0), new Vector3(0.28f, 0.07f, 0.33f), 0.016f);
        site.Main.Slab(whittler.Paint(new Color(0.55f, 0.53f, 0.52f)), new Vector3(0, 0.16f, 0.06f), new Vector3(0.25f, 0.018f, 0.25f), 0.008f);
        site.Main.Slab(iron, new Vector3(0, 0.62f, -0.26f), new Vector3(0.065f, 0.48f, 0.05f), 0.014f);
        Site dial = site.In(new Transform3D(new Basis(Vector3.Right, MathF.PI * 0.5f), new Vector3(0, 1.22f, -0.26f)));
        dial.Main.Turned(iron, Vector3.Zero, [new(0, -0.05f), new(0.18f, -0.05f), new(0.19f, 0.05f), new(0.165f, 0.06f)], 18);
        dial.Main.Turned(whittler.Paint(new Color(0.95f, 0.92f, 0.82f), 0.1f), Vector3.Zero, [new(0.168f, 0.055f), new(0, 0.056f)], 18);

        for (int mark = 0; mark < 12; mark++)
        {
            Basis turn = new(Vector3.Up, mark * MathF.Tau / 12);
            dial.Fine.Slab(whittler.Paint(new Color(0.3f, 0.27f, 0.3f)), turn * new Vector3(0, 0.058f, 0.135f), new Vector3(0.004f, 0.001f, mark % 3 == 0 ? 0.022f : 0.012f), 0, turn);
        }

        dial.Fine.Slab(whittler.Paint(new Color(0.74f, 0.28f, 0.24f)), new Basis(Vector3.Up, 2.7f) * new Vector3(0, 0.061f, 0.05f), new Vector3(0.006f, 0.001f, 0.07f), 0, new Basis(Vector3.Up, 2.7f));
        dial.Fine.Turned(brass, Vector3.Zero, [new(0.016f, 0.056f), new(0.014f, 0.07f), new(0, 0.072f)], 9);
    }

    private void Truck(Site site, Random random)
    {
        Brush wood = whittler.Wood(random, honey);
        Brush iron = whittler.Paint(colors.Iron);
        Site here = site.In(new Transform3D(new Basis(Vector3.Right, -0.2f), new Vector3(0, 0.06f, 0.04f)));

        foreach (int side in new[] { -1, 1 })
        {
            here.Main.Rod(wood, [new(side * 0.17f, 0, 0), new(side * 0.18f, 0.9f, 0), new(side * 0.2f, 1.14f, -0.08f)], _ => 0.022f, 7);
            whittler.Wheel(site, new Vector3(side * 0.23f, 0.11f, -0.02f), 0.11f, 5, iron);
        }

        for (int rung = 0; rung < 4; rung++)
        {
            here.Main.Slab(wood.Varied(random), new Vector3(0, 0.18f + (rung * 0.24f), 0.006f), new Vector3(0.17f, 0.03f, 0.012f), 0.006f);
        }

        here.Main.Slab(iron, new Vector3(0, 0, 0.09f), new Vector3(0.18f, 0.012f, 0.1f), 0.006f);
        site.Main.Rod(iron, [new(-0.23f, 0.11f, -0.02f), new(0.23f, 0.11f, -0.02f)], _ => 0.013f, 6);
    }

    private void Reels(Site site, Random random)
    {
        Brush wood = whittler.Wood(random, new Color(0.6f, 0.46f, 0.35f));

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Slab(wood, new Vector3(side * 0.58f, 0.57f, 0), new Vector3(0.022f, 0.57f, 0.05f), 0.008f);
            site.Main.Slab(wood, new Vector3(side * 0.58f, 0.025f, 0), new Vector3(0.03f, 0.025f, 0.25f), 0.008f);
        }

        foreach ((float high, float round) in new[] { (0.36f, 0.2f), (0.85f, 0.17f) })
        {
            site.Main.Rod(whittler.Paint(colors.Iron), [new(-0.6f, high, 0), new(0.6f, high, 0)], _ => 0.014f, 6);

            for (int reel = 0; reel < 3; reel++)
            {
                Site here = site.In(new Transform3D(new Basis(Vector3.Back, -MathF.PI * 0.5f), new Vector3((reel - 1) * 0.36f, high, 0)));
                Color rope = reel == 0 ? whittler.Rope : reel == 1 ? new Color(0.88f, 0.84f, 0.74f) : new Color(0.62f, 0.42f, 0.32f);
                float full = round * (0.72f + (random.NextSingle() * 0.2f));

                foreach (int side in new[] { -1, 1 })
                {
                    here.Main.Turned(wood.Lit(0.05f), Vector3.Zero, [new(0, (side * 0.13f) - 0.012f), new(round, (side * 0.13f) - 0.012f), new(round, (side * 0.13f) + 0.012f), new(0, (side * 0.13f) + 0.012f)], 14);
                }

                Vector2[] winding = [.. Enumerable.Range(0, 13).Select(step => new Vector2(full + (step % 2 == 0 ? 0 : 0.012f), -0.118f + (step * 0.0197f)))];
                here.Main.Turned(whittler.Paint(rope), Vector3.Zero, winding, 14, null, [.. Enumerable.Range(0, 13).Select(step => step % 2 == 0 ? -0.2f : 0.1f)]);
                site.Fine.Rod(whittler.Paint(rope), [new(((reel - 1) * 0.36f) + 0.05f, high + 0.02f, full), new(((reel - 1) * 0.36f) + 0.06f, high - 0.16f, full + 0.03f), new(((reel - 1) * 0.36f) + 0.02f, high - 0.24f, full + 0.01f)], _ => 0.01f, 5);
            }
        }
    }

    // What hangs from the ceiling, with its origin there: herbs and onions, coils and blocks, washing, a small ship, baskets.
    private void Overhead(Site site, float size, int variant, Random random)
    {
        Brush rope = whittler.Paint(whittler.Rope);
        float half = 0.55f * size;

        if (variant == 3)
        {
            Ship(site.In(new Transform3D(Basis.FromScale(Vector3.One * size), Vector3.Zero)), random);
            return;
        }

        float drop = variant == 2 ? 0.16f : 0.12f;
        site.Main.Rod(whittler.Wood(random, honey), [new(-half, -drop, 0), new(half, -drop, 0)], _ => 0.018f, 7);

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Rod(rope, [new(side * half * 0.8f, 0, 0), new(side * half * 0.8f, -drop, 0)], _ => 0.007f, 5, false);
        }

        switch (variant)
        {
            case 1:
                whittler.Coil(site, new Vector3(-half * 0.5f, -drop - 0.17f, 0), 0.15f, 3, true);
                whittler.Coil(site, new Vector3(half * 0.05f, -drop - 0.14f, 0.02f), 0.12f, 2, true, new Color(0.62f, 0.44f, 0.34f));

                for (int block = 0; block < 2; block++)
                {
                    Vector3 place = new(half * (0.45f + (block * 0.38f)), -drop - 0.17f - (block * 0.05f), 0);
                    site.Fine.Rod(rope, [new(place.X, -drop, 0), place], _ => 0.008f, 5, false);
                    site.Main.Lump(whittler.Wood(random, new Color(0.56f, 0.38f, 0.28f)), place, new Vector3(0.05f, 0.075f, 0.035f), 0, block, 8);
                    site.Fine.Rod(whittler.Paint(colors.Iron), [place - new Vector3(0, 0.07f, 0), place - new Vector3(0.02f, 0.12f, 0), place - new Vector3(-0.02f, 0.13f, 0), place - new Vector3(-0.025f, 0.1f, 0)], _ => 0.007f, 5);
                }

                break;

            case 2:
                Color[] cloths = [new(0.94f, 0.9f, 0.8f), new(0.74f, 0.82f, 0.86f), new(0.9f, 0.7f, 0.6f), new(0.93f, 0.86f, 0.66f)];
                int count = Math.Max((int)(half * 2 / 0.4f), 2);

                for (int cloth = 0; cloth < count; cloth++)
                {
                    float x = (((cloth + 0.5f) / count * 2) - 1) * half * 0.94f;
                    float tall = 0.34f + (random.NextSingle() * 0.12f);
                    whittler.Cloth(site.In(new Vector3(x, -drop + 0.012f, 0.02f)), new Brush(Coating.Canvas, cloths[(cloth + (int)(size * 3)) % 4]), 0.33f, tall, cloth, 0.012f);
                    whittler.Cloth(site.In(new Vector3(x, -drop + 0.012f, -0.02f)), new Brush(Coating.Canvas, cloths[(cloth + (int)(size * 3)) % 4], 0, -0.06f), 0.33f, tall * 0.7f, cloth + 1, 0.008f);
                }

                break;

            case 4:
                for (int basket = 0; basket < 3; basket++)
                {
                    float x = (basket - 1) * half * 0.62f;
                    float low = -drop - 0.3f - (basket % 2 * 0.05f);
                    site.Fine.Rod(rope, [new(x - 0.1f, low + 0.12f, 0), new(x, -drop, 0), new(x + 0.1f, low + 0.12f, 0)], _ => 0.007f, 5, false);
                    whittler.Basket(site, new Vector3(x, low, 0), 0.13f, 0.14f, random, basket == 1 ? new Color(0.78f, 0.5f, 0.32f) : null);
                }

                break;

            default:
                for (int bunch = 0; bunch < 6; bunch++)
                {
                    float x = (((bunch + 0.5f) / 3) - 1) * half * 0.92f;

                    if (bunch % 3 == 1)
                    {
                        // A string of onions.
                        for (int onion = 0; onion < 8; onion++)
                        {
                            float turn = onion * 2.2f;
                            site.Main.Lump(whittler.Paint(new Color(0.84f, 0.6f, 0.36f), 0.04f).Varied(random, 0.12f), new Vector3(x + (MathF.Sin(turn) * 0.035f), -drop - 0.08f - (onion * 0.042f), MathF.Cos(turn) * 0.035f), new Vector3(0.036f, 0.034f, 0.036f), 0, onion, 7);
                        }

                        continue;
                    }

                    Color herb = bunch % 2 == 0 ? new Color(0.52f, 0.6f, 0.42f) : new Color(0.66f, 0.56f, 0.7f);

                    for (int stalk = 0; stalk < 7; stalk++)
                    {
                        float turn = stalk * 0.9f;
                        Vector3 tip = new(x + (MathF.Sin(turn) * 0.06f), -drop - 0.24f - (random.NextSingle() * 0.09f), MathF.Cos(turn) * 0.06f);
                        site.Main.Rod(whittler.Paint(herb.Darkened(0.12f)), [new(x, -drop, 0), new(x, -drop - 0.06f, 0), tip], share => 0.006f + (0.013f * share), 5, true);
                    }
                }

                break;
        }
    }

    private void Ship(Site site, Random random)
    {
        Brush hull = whittler.Wood(random, new Color(0.6f, 0.4f, 0.3f));
        Site here = site.In(new Vector3(0, -0.52f, 0), 0.3f);

        foreach (float x in new[] { -0.22f, 0.22f })
        {
            here.Fine.Rod(whittler.Paint(new Color(0.85f, 0.8f, 0.68f)), [new(x, 0.09f, 0), new(x * 0.4f, 0.52f, 0)], _ => 0.004f, 4, false);
        }

        here.Main.Sheet(hull, 14, 5, (u, v) =>
        {
            float along = (u * 2) - 1;
            float wide = 0.085f * (1 - MathF.Pow(MathF.Abs(along), 2.6f));
            float turn = (v - 0.5f) * MathF.PI;
            return new Vector3(along * (0.34f - (0.05f * MathF.Cos(turn))), 0.09f + (0.03f * along * along) - (0.11f * MathF.Cos(turn) * (1 - (0.35f * along * along))), MathF.Sin(turn) * wide);
        }, Vector3.Down, null, (_, v) => 0.1f * MathF.Sin(v * MathF.Tau), true);
        here.Main.Sheet(whittler.Wood(random, honey), 10, 1, (u, v) =>
        {
            float along = (u * 2) - 1;
            return new Vector3(along * 0.33f, 0.082f + (0.03f * along * along), ((v * 2) - 1) * 0.082f * (1 - MathF.Pow(MathF.Abs(along), 2.6f)));
        }, Vector3.Up);
        Brush sail = new(Coating.Canvas, new Color(0.94f, 0.89f, 0.76f));

        foreach ((float x, float tall) in new[] { (-0.13f, 0.32f), (0.08f, 0.38f) })
        {
            here.Main.Rod(hull, [new(x, 0.08f, 0), new(x, 0.08f + tall, 0)], _ => 0.007f, 5);

            for (int row = 0; row < 2; row++)
            {
                float low = 0.13f + (row * tall * 0.42f);
                float wide = 0.1f - (row * 0.02f);
                here.Main.Sheet(sail, 5, 3, (u, v) => new Vector3(x + 0.012f + (0.035f * MathF.Sin(v * MathF.PI)), low + (v * tall * 0.36f), ((u * 2) - 1) * wide), Vector3.Right, null, (_, v) => 0.08f * v, true);
            }
        }

        here.Main.Sheet(sail, 2, 2, (u, v) => new Vector3(0.12f + (0.26f * v), 0.38f - (0.26f * v) - (0.16f * u * (1 - v)), 0.01f), Vector3.Back, null, null, true);
        here.Fine.Rod(hull, [new(0.3f, 0.11f, 0), new(0.42f, 0.15f, 0)], _ => 0.006f, 5);
    }

    // The case of the clock. What moves in it is made by whoever shows it.
    private void Regulator(Site site, Random random)
    {
        Brush wood = whittler.Wood(random, new Color(0.5f, 0.32f, 0.25f));
        Brush brass = whittler.Paint(colors.Brass, 0.08f);
        site.Main.Slab(wood.Lit(-0.25f), new Vector3(0, 0.62f, 0.015f), new Vector3(0.17f, 0.6f, 0.015f), 0);

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Slab(wood, new Vector3(side * 0.18f, 0.6f, 0.075f), new Vector3(0.02f, 0.58f, 0.075f), 0.008f);
        }

        site.Main.Slab(wood, new Vector3(0, 0.04f, 0.075f), new Vector3(0.2f, 0.035f, 0.08f), 0.01f);
        site.Main.Slab(wood.Lit(-0.05f), new Vector3(0, -0.02f, 0.06f), new Vector3(0.12f, 0.035f, 0.06f), 0.014f);
        site.Main.Slab(wood.Lit(0.08f), new Vector3(0, 1.2f, 0.08f), new Vector3(0.23f, 0.022f, 0.095f), 0.01f);
        site.Main.Sheet(wood.Lit(0.04f), 10, 1, (u, v) => new Vector3((u - 0.5f) * 0.4f, 1.22f + (v * 0.13f * MathF.Pow(MathF.Max(MathF.Sin(u * MathF.PI), 0), 1.6f)), 0.13f), Vector3.Back);
        site.Fine.Turned(brass, new Vector3(0, 1.34f, 0.11f), [new(0.02f, 0), new(0.014f, 0.02f), new(0.026f, 0.05f), new(0, 0.085f)], 8);
        site.Main.Slab(wood, new Vector3(0, 0.74f, 0.13f), new Vector3(0.17f, 0.018f, 0.014f), 0.006f);
        Site dial = site.In(new Transform3D(new Basis(Vector3.Right, MathF.PI * 0.5f), new Vector3(0, 0.97f, 0.11f)));
        dial.Main.Slab(wood.Lit(-0.05f), new Vector3(0, 0, 0), new Vector3(0.17f, 0.012f, 0.21f), 0);
        dial.Main.Turned(brass, Vector3.Zero, [new(0.15f, 0), new(0.166f, 0.024f), new(0.148f, 0.03f), new(0.145f, 0.016f)], 22);
        dial.Main.Turned(whittler.Paint(new Color(0.96f, 0.93f, 0.83f), 0.12f) with { Trait = 0.12f }, Vector3.Zero, [new(0.148f, 0.0165f), new(0, 0.017f)], 22);

        for (int hour = 0; hour < 12; hour++)
        {
            Basis turn = new(Vector3.Up, hour * MathF.Tau / 12);
            dial.Fine.Slab(whittler.Paint(new Color(0.24f, 0.2f, 0.24f)), turn * new Vector3(0, 0.0178f, 0.122f), new Vector3(hour % 3 == 0 ? 0.006f : 0.0035f, 0.0004f, hour % 3 == 0 ? 0.018f : 0.013f), 0, turn);
        }
    }
}
