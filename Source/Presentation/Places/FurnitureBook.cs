namespace Markwardt.LingeringSky;

/// <summary>Knows how the furniture is built that stands along the walls of rooms: benches, cases, desks, tables, the booth of the station and the chimneypiece. Whatever leans on a wall ends at the back of its solid.</summary>
internal sealed class FurnitureBook
{
    private readonly PlaceColors colors = new();
    private readonly Whittler whittler = new();
    private readonly Glazier glazier = new();
    private readonly Color cherry = new(0.52f, 0.32f, 0.24f);
    private readonly Color honey = new(0.72f, 0.52f, 0.34f);
    private readonly Color dark = new(0.42f, 0.3f, 0.25f);
    private readonly Color paper = new(0.93f, 0.87f, 0.73f);
    private readonly Color china = new(0.93f, 0.92f, 0.86f);
    private readonly Color glaze = new(0.42f, 0.56f, 0.64f);
    private readonly Color ember = new(1, 0.5f, 0.2f);

    /// <summary>Builds something in its own frame.</summary>
    /// <param name="site">The frame of the thing.</param>
    /// <param name="fixture">The thing.</param>
    /// <param name="random">What chance is taken from.</param>
    /// <returns>Whether it knows how.</returns>
    public bool Build(Site site, Fixture fixture, Random random)
    {
        switch (fixture.Kind)
        {
            case FixtureKind.Settle:
                Settle(site, fixture.Size, random);
                return true;

            case FixtureKind.WindowSeat:
                WindowSeat(site, fixture.Size, random);
                return true;

            case FixtureKind.TicketBooth:
                Booth(site, random);
                return true;

            case FixtureKind.Dresser:
                Dresser(site, random);
                return true;

            case FixtureKind.Bookcase:
                Bookcase(site, fixture.Variant, random);
                return true;

            case FixtureKind.Cupboard:
                Cupboard(site, fixture.Variant, random);
                return true;

            case FixtureKind.Sideboard:
                Sideboard(site, fixture.Variant, random);
                return true;

            case FixtureKind.Nightstand:
                Nightstand(site, random);
                return true;

            case FixtureKind.Desk:
                Desk(site, fixture.Variant, random);
                return true;

            case FixtureKind.Stool:
                Stool(site, random);
                return true;

            case FixtureKind.KneadingTable:
                Kneading(site, random);
                return true;

            case FixtureKind.IroningTable:
                Ironing(site, random);
                return true;

            case FixtureKind.SortingRack:
                Sorting(site, random);
                return true;

            case FixtureKind.NewsRack:
                News(site, random);
                return true;

            case FixtureKind.Fireplace:
                Fireplace(site, fixture.Size, random);
                return true;

            case FixtureKind.Chest:
                Chest(site, random);
                return true;

            default:
                return false;
        }
    }

    // A bench with a back of panels between turned posts, and cushions somebody brought from home.
    private void Settle(Site site, float size, Random random)
    {
        Brush wood = whittler.Wood(random, cherry);
        float half = size * 0.5f;
        site.Main.Slab(wood.Lit(0.06f), new Vector3(0, 0.44f, 0.02f), new Vector3(half, 0.022f, 0.24f), 0.012f, null, 0.004f, 3);
        site.Main.Slab(wood.Lit(-0.12f), new Vector3(0, 0.36f, 0.2f), new Vector3(half - 0.05f, 0.06f, 0.014f), 0.008f);
        site.Main.Slab(wood.Lit(-0.06f), new Vector3(0, 0.82f, -0.235f), new Vector3(half - 0.03f, 0.36f, 0.012f), 0);
        site.Main.Slab(wood.Lit(0.1f), new Vector3(0, 1.19f, -0.215f), new Vector3(half + 0.02f, 0.032f, 0.045f), 0.014f);
        site.Fine.Slab(wood, new Vector3(0, 0.52f, -0.215f), new Vector3(half - 0.03f, 0.035f, 0.022f), 0.008f);
        site.Fine.Slab(wood, new Vector3(0, 1.1f, -0.215f), new Vector3(half - 0.03f, 0.04f, 0.022f), 0.008f);
        int panels = Math.Max((int)(size / 0.42f), 2);

        for (int panel = 0; panel <= panels; panel++)
        {
            float x = ((panel / (float)panels * 2) - 1) * (half - 0.06f);
            site.Fine.Slab(wood.Varied(random, 0.05f), new Vector3(x, 0.81f, -0.215f), new Vector3(0.032f, 0.28f, 0.02f), 0.008f);

            if (panel < panels)
            {
                float middle = x + ((half - 0.06f) / panels);
                site.Fine.Slab(wood.Varied(random, 0.06f).Lit(0.05f), new Vector3(middle, 0.81f, -0.222f), new Vector3(((half - 0.06f) / panels) - 0.075f, 0.2f, 0.014f), 0.012f);
            }
        }

        foreach (int side in new[] { -1, 1 })
        {
            float x = side * (half - 0.03f);
            site.Main.Turned(wood, new Vector3(x, 0, 0.21f), [new(0.03f, 0), new(0.022f, 0.05f), new(0.036f, 0.16f), new(0.024f, 0.3f), new(0.034f, 0.44f), new(0.022f, 0.52f), new(0.034f, 0.62f), new(0.02f, 0.68f)], 8);
            site.Main.Slab(wood, new Vector3(x, 0.6f, -0.235f), new Vector3(0.036f, 0.6f, 0.03f), 0.01f);
            site.Main.Slab(wood.Lit(0.08f), new Vector3(x, 0.7f, 0), new Vector3(0.04f, 0.022f, 0.25f), 0.012f);
            site.Main.Turned(whittler.Paint(colors.Brass, 0.06f), new Vector3(x, 1.2f, -0.23f), [new(0.03f, 0), new(0.02f, 0.03f), new(0.036f, 0.07f), new(0, 0.11f)], 8);
        }

        for (float x = 0.72f; x < half - 0.2f; x += 0.8f)
        {
            foreach (int side in new[] { -1, 1 })
            {
                site.Main.Slab(wood.Lit(-0.1f), new Vector3(side * (x - 0.35f), 0.21f, 0), new Vector3(0.03f, 0.21f, 0.2f), 0.01f);
            }
        }

        foreach (int side in new[] { -1, 1 })
        {
            Color dye = whittler.Dyes[random.Next(whittler.Dyes.Count)];
            Cushion(site.In(new Transform3D(new Basis(Vector3.Up, side * 0.12f) * new Basis(Vector3.Right, side < 0 ? -0.24f : -1.45f), new Vector3(side * (half - 0.36f), side < 0 ? 0.63f : 0.53f, side < 0 ? -0.12f : 0.03f))), 0.19f, dye);
        }
    }

    private void Cushion(Site site, float half, Color dye)
        => site.Main.Lump(new Brush(Coating.Canvas, dye), Vector3.Zero, new Vector3(half * 1.12f, half, 0.075f), 0.03f, 5, 10);

    private void WindowSeat(Site site, float size, Random random)
    {
        Brush paint = whittler.Wood(random, new Color(0.42f, 0.52f, 0.48f));
        float half = size * 0.5f;
        site.Main.Slab(paint, new Vector3(0, 0.21f, -0.01f), new Vector3(half, 0.21f, 0.23f), 0.012f);
        int doors = Math.Max((int)(size / 0.55f), 2);

        for (int door = 0; door < doors; door++)
        {
            float x = (((door + 0.5f) / doors * 2) - 1) * half;
            site.Fine.Slab(paint.Lit(0.1f), new Vector3(x, 0.21f, 0.225f), new Vector3((half / doors) - 0.035f, 0.15f, 0.012f), 0.01f);
            site.Fine.Lump(whittler.Paint(colors.Brass, 0.1f), new Vector3(x + ((half / doors) * 0.7f), 0.23f, 0.245f), new Vector3(0.015f, 0.015f, 0.015f), 0, 1, 6);
        }

        Brush cloth = new(Coating.Canvas, new Color(0.72f, 0.36f, 0.3f));
        site.Main.Slab(cloth, new Vector3(0, 0.46f, 0), new Vector3(half - 0.01f, 0.05f, 0.245f), 0.035f, null, 0.006f, 9);
        site.Fine.Slab(cloth.Lit(0.2f), new Vector3(0, 0.46f, 0.243f), new Vector3(half - 0.04f, 0.008f, 0.006f), 0);

        for (int cushion = 0; cushion < (int)(size / 0.75f); cushion++)
        {
            float x = half - 0.26f - (cushion * 0.72f);
            Cushion(site.In(new Transform3D(new Basis(Vector3.Up, (cushion % 2 * 0.5f) - 0.25f) * new Basis(Vector3.Right, -0.3f), new Vector3(x, 0.68f, -0.1f))), 0.18f, whittler.Dyes[((cushion * 3) + 1) % whittler.Dyes.Count]);
        }
    }

    // Panels below, a counter, a window with bars of brass and a cornice above. A lamp burns behind the glass, whether anybody is there or not.
    private void Booth(Site site, Random random)
    {
        Brush wood = whittler.Wood(random, cherry);
        Brush panel = whittler.Wood(random, new Color(0.38f, 0.49f, 0.45f));
        Brush brass = whittler.Paint(colors.Brass, 0.08f);
        (float half, float deep, float tall) = (1.3f, 0.75f, 2.4f);
        site.Main.Slab(panel, new Vector3(0, 0.52f, 0), new Vector3(half - 0.03f, 0.52f, deep - 0.03f), 0.01f);
        site.Main.Slab(wood.Lit(-0.06f), new Vector3(0, 0.07f, 0), new Vector3(half, 0.07f, deep), 0.014f);
        site.Main.Slab(wood.Lit(0.12f), new Vector3(0, 1.06f, 0.05f), new Vector3(half + 0.02f, 0.03f, deep + 0.05f), 0.016f);

        foreach (int side in new[] { -1, 1 })
        {
            foreach (int end in new[] { -1, 1 })
            {
                site.Main.Slab(wood, new Vector3(side * (half - 0.045f), 1.2f, end * (deep - 0.045f)), new Vector3(0.045f, 1.16f, 0.045f), 0.012f);
            }

            // The sides are boarded, with one pane each that lets out a little light.
            site.Main.Slab(panel.Lit(-0.05f), new Vector3(side * (half - 0.05f), 1.66f, 0), new Vector3(0.02f, 0.58f, deep - 0.08f), 0);
            site.Main.Slab(new Brush(Coating.Panes, new Color(0.62f, 0.6f, 0.5f), 3.42f), new Vector3(side * (half - 0.03f), 1.68f, 0.1f), new Vector3(0.006f, 0.3f, 0.3f), 0);
            site.Fine.Slab(wood, new Vector3(side * (half - 0.024f), 1.68f, 0.1f), new Vector3(0.012f, 0.32f, 0.014f), 0);
            site.Fine.Slab(wood, new Vector3(side * (half - 0.024f), 1.68f, 0.1f), new Vector3(0.012f, 0.014f, 0.32f), 0);

            for (int inset = 0; inset < 2; inset++)
            {
                site.Fine.Slab(panel.Lit(0.09f), new Vector3(side * (half - 0.026f), 0.58f, (inset - 0.5f) * 0.68f), new Vector3(0.014f, 0.34f, 0.26f), 0.01f);
            }
        }

        site.Main.Slab(panel.Lit(-0.1f), new Vector3(0, 1.7f, -deep + 0.03f), new Vector3(half - 0.08f, 0.64f, 0.02f), 0);
        site.Main.Slab(wood, new Vector3(0, 2.28f, 0), new Vector3(half - 0.01f, 0.07f, deep - 0.01f), 0.012f);
        site.Main.Slab(wood.Lit(0.12f), new Vector3(0, 2.37f, 0), new Vector3(half + 0.06f, 0.03f, deep + 0.06f), 0.018f);
        site.Fine.Slab(wood.Lit(0.04f), new Vector3(0, 2.42f, 0), new Vector3(half + 0.02f, 0.025f, deep + 0.02f), 0.012f);

        for (int inset = 0; inset < 4; inset++)
        {
            float x = (inset - 1.5f) * 0.62f;
            site.Fine.Slab(panel.Lit(0.09f), new Vector3(x, 0.58f, deep - 0.026f), new Vector3(0.24f, 0.34f, 0.014f), 0.012f);
            site.Fine.Slab(panel.Lit(-0.04f), new Vector3(x, 0.58f, deep - 0.014f), new Vector3(0.17f, 0.26f, 0.01f), 0.008f);
        }

        // The window in the middle stands open above the counter, and two that do not open are beside it.
        foreach ((float x, float wide) in new[] { (-0.86f, 0.32f), (0.86f, 0.32f) })
        {
            site.Main.Slab(new Brush(Coating.Panes, new Color(0.62f, 0.6f, 0.5f), 3.5f), new Vector3(x, 1.62f, deep - 0.07f), new Vector3(wide, 0.46f, 0.006f), 0);
            site.Fine.Slab(wood, new Vector3(x, 1.62f, deep - 0.055f), new Vector3(0.014f, 0.46f, 0.014f), 0);
            site.Fine.Slab(wood, new Vector3(x, 1.76f, deep - 0.055f), new Vector3(wide, 0.014f, 0.014f), 0);
        }

        foreach (float x in new[] { -0.47f, 0.47f })
        {
            site.Main.Slab(wood, new Vector3(x, 1.65f, deep - 0.055f), new Vector3(0.05f, 0.57f, 0.04f), 0.012f);
        }

        site.Main.Plate(new Brush(Coating.Wood, dark, 0, -0.35f), new Vector3(-0.42f, 2.2f, deep - 0.3f), new Vector3(0.42f, 2.2f, deep - 0.3f), new Vector3(0.42f, 1.09f, deep - 0.3f), new Vector3(-0.42f, 1.09f, deep - 0.3f), Vector3.Back);
        site.Main.Sheet(brass, 12, 1, (u, v) =>
        {
            float turn = (u - 0.5f) * MathF.PI;
            float reach = 0.42f - (v * 0.05f);
            return new Vector3(MathF.Sin(turn) * reach, 1.66f + (MathF.Cos(turn) * reach), deep - 0.05f);
        }, Vector3.Back);

        for (int bar = -3; bar <= 3; bar++)
        {
            float x = bar * 0.11f;
            site.Fine.Rod(brass, [new(x, 1.34f, deep - 0.055f), new(x, 1.66f + MathF.Sqrt((0.4f * 0.4f) - (x * x)), deep - 0.055f)], _ => 0.007f, 5, false);
        }

        site.Fine.Rod(brass, [new(-0.42f, 1.34f, deep - 0.055f), new(0.42f, 1.34f, deep - 0.055f)], _ => 0.012f, 6, false);
        glazier.Lantern(site.In(new Vector3(0.2f, 1.5f, deep - 0.2f)), 0.7f);
        site.Fine.Turned(brass, new Vector3(-0.62f, 1.09f, deep - 0.02f), [new(0.05f, 0), new(0.05f, 0.012f), new(0.036f, 0.04f), new(0.012f, 0.055f), new(0.012f, 0.075f), new(0, 0.08f)], 10);

        for (int ticket = 0; ticket < 4; ticket++)
        {
            site.Fine.Slab(whittler.Paint(ticket % 2 == 0 ? paper : new Color(0.86f, 0.6f, 0.44f), 0.06f), new Vector3(0.6f + (ticket * 0.024f), 1.096f + (ticket * 0.004f), deep - 0.02f), new Vector3(0.05f, 0.002f, 0.028f), 0, new Basis(Vector3.Up, ticket * 0.5f));
        }

        site.Main.Slab(wood.Lit(-0.1f), new Vector3(0, 2.16f, deep - 0.02f), new Vector3(0.56f, 0.085f, 0.03f), 0.012f);
        glazier.Write(site.In(new Vector3(0, 2.16f, deep + 0.013f)), "TICKETS", 0.12f, 1, new Color(0.9f, 0.82f, 0.62f));

        // Somebody keeps a hatbox and a parcel up there.
        site.Main.Turned(new Brush(Coating.Canvas, new Color(0.7f, 0.5f, 0.52f)), new Vector3(-0.7f, 2.44f, -0.1f), [new(0.2f, 0), new(0.2f, 0.17f), new(0.215f, 0.17f), new(0.215f, 0.22f), new(0, 0.23f)], 14);
        site.Main.Slab(whittler.Paint(new Color(0.76f, 0.6f, 0.42f)), new Vector3(0.6f, 2.55f, -0.15f), new Vector3(0.24f, 0.11f, 0.17f), 0.012f, new Basis(Vector3.Up, 0.3f));
    }

    // The frame of a tall case, open in front.
    private void Case(Site site, float half, float deep, float tall, Brush wood, IReadOnlyList<float> boards, float from = 0)
    {
        site.Main.Slab(wood.Lit(-0.25f), new Vector3(0, (from + tall) * 0.5f, -deep + 0.012f), new Vector3(half - 0.02f, (tall - from) * 0.5f, 0.01f), 0);
        site.Main.Slab(wood.Lit(0.1f), new Vector3(0, tall - 0.02f, 0.012f), new Vector3(half + 0.03f, 0.025f, deep + 0.012f), 0.012f);

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Slab(wood, new Vector3(side * (half - 0.018f), (from + tall - 0.04f) * 0.5f, 0), new Vector3(0.018f, (tall - from - 0.04f) * 0.5f, deep), 0.008f);
        }

        foreach (float board in boards)
        {
            site.Main.Slab(wood.Lit(-0.04f), new Vector3(0, board - 0.013f, 0.005f), new Vector3(half - 0.03f, 0.013f, deep - 0.015f), 0);
        }
    }

    private void Dresser(Site site, Random random)
    {
        Brush wood = whittler.Wood(random, new Color(0.46f, 0.56f, 0.56f));
        Brush top = whittler.Wood(random, honey);
        site.Main.Slab(wood, new Vector3(0, 0.44f, 0), new Vector3(0.64f, 0.44f, 0.215f), 0.012f);
        site.Main.Slab(top, new Vector3(0, 0.9f, 0.005f), new Vector3(0.68f, 0.022f, 0.235f), 0.012f);
        Case(site.In(new Vector3(0, 0, -0.12f)), 0.62f, 0.11f, 2, wood, [1.28f, 1.64f], 0.92f);

        for (int part = 0; part < 3; part++)
        {
            float x = (part - 1) * 0.42f;
            site.Fine.Slab(wood.Lit(0.09f), new Vector3(x, 0.76f, 0.215f), new Vector3(0.185f, 0.07f, 0.014f), 0.009f);
            site.Fine.Slab(wood.Lit(0.09f), new Vector3(x, 0.35f, 0.215f), new Vector3(0.185f, 0.27f, 0.014f), 0.009f);
            site.Fine.Lump(whittler.Paint(colors.Brass, 0.1f), new Vector3(x, 0.76f, 0.24f), Vector3.One * 0.016f, 0, 1, 6);
            site.Fine.Lump(whittler.Paint(colors.Brass, 0.1f), new Vector3(x + 0.14f, 0.4f, 0.24f), Vector3.One * 0.016f, 0, 1, 6);
        }

        for (int plate = 0; plate < 8; plate++)
        {
            Vector3 middle = new(((plate % 4) - 1.5f) * 0.29f, plate < 4 ? 1.4f : 1.76f, -0.17f);
            Plate(site.In(new Transform3D(new Basis(Vector3.Right, (MathF.PI * 0.5f) - 0.2f), middle)), 0.115f, plate % 3 == 1 ? glaze : china, plate % 3 == 1 ? china : glaze);
        }

        for (int cup = 0; cup < 6; cup++)
        {
            whittler.Jug(site, new Vector3((cup - 2.5f) * 0.19f, 1.13f, -0.06f), 0.09f, cup % 2 == 0 ? china : new Color(0.84f, 0.6f, 0.42f), 1);
        }

        whittler.Jug(site, new Vector3(-0.42f, 0.922f, 0.06f), 0.24f, new Color(0.84f, 0.62f, 0.4f), 0);
        whittler.Basket(site, new Vector3(0.36f, 0.922f, 0.05f), 0.15f, 0.1f, random, new Color(0.8f, 0.44f, 0.3f));
        site.Fine.Turned(whittler.Paint(china, 0.05f), new Vector3(0, 0.922f, 0.08f), [new(0.05f, 0), new(0.11f, 0.06f), new(0.1f, 0.06f), new(0, 0.02f)], 12);
    }

    private void Plate(Site site, float round, Color tint, Color rim)
    {
        site.Fine.Turned(whittler.Paint(tint, 0.1f), Vector3.Zero, [new(0, -0.006f), new(round * 0.6f, -0.004f), new(round, 0.012f), new(round * 0.72f, 0.008f), new(0, 0.004f)], 14);
        site.Fine.Turned(whittler.Paint(rim, 0.05f), new Vector3(0, 0.002f, 0), [new(round * 0.94f, 0.014f), new(round * 0.8f, 0.0105f)], 14);
    }

    // Zero holds books, one the ledgers of the railway, and two what nobody has asked for in years.
    private void Bookcase(Site site, int variant, Random random)
    {
        Brush wood = whittler.Wood(random, variant == 2 ? honey : cherry);
        float[] boards = [0.1f, 0.5f, 0.88f, 1.25f, 1.6f];
        Case(site, 0.55f, 0.17f, 2, wood, boards);
        site.Main.Slab(wood.Lit(-0.05f), new Vector3(0, 0.045f, 0.15f), new Vector3(0.53f, 0.045f, 0.012f), 0);

        for (int row = 0; row < boards.Length; row++)
        {
            Site board = site.In(new Vector3(0, boards[row], 0));

            if (variant == 2 && row != 1)
            {
                Lost(board, row, random);
            }
            else
            {
                Books(board, row == boards.Length - 1 ? 0.26f : 0.3f, variant == 1, random);
            }
        }

        if (variant != 2)
        {
            whittler.Jug(site, new Vector3(-0.3f, 2, 0), 0.2f, glaze, 3);
            site.Main.Slab(whittler.Paint(new Color(0.7f, 0.54f, 0.38f)), new Vector3(0.22f, 2.07f, 0), new Vector3(0.2f, 0.07f, 0.12f), 0.01f, new Basis(Vector3.Up, 0.2f));
        }
        else
        {
            Case(site.In(new Vector3(0.12f, 2, 0)), new Vector3(0.3f, 0.1f, 0.14f), new Color(0.62f, 0.4f, 0.28f));
        }
    }

    private void Books(Site site, float tall, bool isLedgers, Random random)
    {
        float x = -0.5f;

        while (x < 0.44f)
        {
            if (random.NextSingle() < 0.12f)
            {
                // A gap, where a book lies on its side.
                float flat = 0.1f + (random.NextSingle() * 0.03f);
                site.Fine.Slab(whittler.Paint(whittler.Dyes[random.Next(7)].Darkened(0.2f)), new Vector3(x + flat, 0.03f, 0.02f), new Vector3(flat, 0.028f, 0.09f), 0);
                x += (flat * 2) + 0.02f;
                continue;
            }

            float thick = isLedgers ? 0.034f + (random.NextSingle() * 0.012f) : 0.016f + (random.NextSingle() * 0.018f);
            float high = tall * (isLedgers ? 0.92f : 0.62f + (random.NextSingle() * 0.34f));
            Color dye = isLedgers ? new Color(0.42f, 0.32f, 0.28f).Lerp(new Color(0.36f, 0.46f, 0.42f), random.Next(3) * 0.5f) : whittler.Dyes[random.Next(7)].Lerp(dark, 0.25f + (random.NextSingle() * 0.3f));
            Basis lean = new(Vector3.Back, random.NextSingle() < 0.14f ? 0.14f : 0);
            site.Fine.Slab(whittler.Paint(dye), new Vector3(x + thick, high * 0.5f, 0.02f), new Vector3(thick - 0.002f, high * 0.5f, 0.1f), 0, lean);
            site.Fine.Slab(whittler.Paint(isLedgers ? paper : colors.Brass, 0.08f), new Vector3(x + thick, high * (isLedgers ? 0.62f : 0.76f), 0.121f), new Vector3(thick * 0.8f, isLedgers ? 0.035f : 0.008f, 0.0015f), 0, lean);
            x += thick * 2;
        }
    }

    private void Lost(Site site, int row, Random random)
    {
        switch (row)
        {
            case 0:
                Boots(site.In(new Vector3(-0.32f, 0, 0.02f), 0.2f), new Color(0.42f, 0.3f, 0.24f));
                Boots(site.In(new Vector3(0.02f, 0, 0.02f), -0.1f), new Color(0.6f, 0.36f, 0.28f));
                whittler.Pail(site, new Vector3(0.34f, 0, 0), 0.8f, whittler.Wood(random));
                break;

            case 2:
                Hat(site.In(new Vector3(-0.3f, 0, 0)), new Color(0.36f, 0.34f, 0.4f), new Color(0.7f, 0.34f, 0.3f));
                Hat(site.In(new Vector3(0.03f, 0, 0.02f)), new Color(0.84f, 0.72f, 0.46f), new Color(0.38f, 0.5f, 0.6f));
                Hat(site.In(new Vector3(0.34f, 0, 0)), new Color(0.55f, 0.42f, 0.32f), new Color(0.3f, 0.26f, 0.26f));
                break;

            case 3:
                // A wooden horse, a ball, a pair of gloves, a spyglass.
                Horse(site.In(new Vector3(-0.32f, 0, 0), 1.3f), random);
                site.Main.Lump(whittler.Paint(new Color(0.8f, 0.36f, 0.3f), 0.06f), new Vector3(-0.05f, 0.075f, 0.02f), Vector3.One * 0.075f, 0, 1, 10);
                site.Main.Rod(whittler.Paint(colors.Brass, 0.06f), [new(0.08f, 0.035f, 0.05f), new(0.26f, 0.035f, -0.02f), new(0.4f, 0.035f, -0.06f)], share => 0.035f - (share * 0.012f), 9);
                break;

            default:
                Case(site.In(new Vector3(-0.27f, 0, 0), 0.1f), new Vector3(0.2f, 0.1f, 0.12f), new Color(0.44f, 0.36f, 0.32f));
                Case(site.In(new Vector3(0.24f, 0, 0), -0.06f), new Vector3(0.22f, 0.08f, 0.12f), new Color(0.4f, 0.48f, 0.42f));
                break;
        }
    }

    private void Case(Site site, Vector3 half, Color skin)
    {
        site.Main.Slab(new Brush(Coating.Canvas, skin), new Vector3(0, half.Y, 0), half, 0.02f);

        foreach (int side in new[] { -1, 1 })
        {
            site.Fine.Slab(whittler.Paint(skin.Darkened(0.35f)), new Vector3(side * half.X * 0.55f, half.Y, 0), new Vector3(0.018f, half.Y + 0.004f, half.Z + 0.004f), 0);
        }

        site.Fine.Rod(whittler.Paint(skin.Darkened(0.45f)), [new(-0.06f, half.Y * 1.2f, half.Z), new(-0.04f, half.Y * 1.2f, half.Z + 0.03f), new(0.04f, half.Y * 1.2f, half.Z + 0.03f), new(0.06f, half.Y * 1.2f, half.Z)], _ => 0.009f, 5);
    }

    private void Boots(Site site, Color skin)
    {
        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Rod(whittler.Paint(skin), [new(side * 0.055f, 0.03f, -0.03f), new(side * 0.055f, 0.14f, -0.035f), new(side * 0.055f, 0.25f, -0.04f)], share => 0.042f + (share * 0.012f), 8, false);
            site.Main.Lump(whittler.Paint(skin), new Vector3(side * 0.055f, 0.035f, 0.03f), new Vector3(0.042f, 0.036f, 0.085f), 0, 1, 8);
        }
    }

    private void Hat(Site site, Color felt, Color band)
    {
        site.Main.Turned(whittler.Paint(felt), Vector3.Zero, [new(0.15f, 0.004f), new(0.155f, 0.012f), new(0.09f, 0.02f), new(0.085f, 0.1f), new(0.06f, 0.125f), new(0, 0.115f)], 14);
        site.Fine.Turned(whittler.Paint(band), Vector3.Zero, [new(0.092f, 0.022f), new(0.091f, 0.05f)], 14);
    }

    private void Horse(Site site, Random random)
    {
        Brush wood = whittler.Wood(random, honey);
        site.Main.Lump(wood, new Vector3(0, 0.12f, 0), new Vector3(0.035f, 0.04f, 0.08f), 0, 1, 8);
        site.Main.Rod(wood, [new(0, 0.13f, 0.06f), new(0, 0.2f, 0.09f), new(0, 0.2f, 0.13f)], share => 0.03f - (share * 0.012f), 7);

        foreach ((int x, int z) in new[] { (-1, -1), (1, -1), (-1, 1), (1, 1) })
        {
            site.Fine.Rod(wood, [new(x * 0.02f, 0.1f, z * 0.05f), new(x * 0.03f, 0, z * 0.07f)], _ => 0.012f, 5);
        }
    }

    // Behind the door that stands ajar lie folded sheets, or in the bakery the bowls.
    private void Cupboard(Site site, int variant, Random random)
    {
        Brush wood = whittler.Wood(random, variant == 0 ? new Color(0.55f, 0.6f, 0.5f) : honey);
        float[] boards = [0.12f, 0.52f, 0.92f, 1.32f, 1.7f];
        Case(site, 0.55f, 0.23f, 2.02f, wood, boards);
        site.Main.Slab(wood.Lit(-0.1f), new Vector3(0, 0.05f, 0.2f), new Vector3(0.53f, 0.05f, 0.015f), 0);
        Door(site.In(new Vector3(-0.53f, 0, 0.235f)));
        Door(site.In(new Transform3D(new Basis(Vector3.Up, 0.55f) * Basis.FromScale(new Vector3(-1, 1, 1)), new Vector3(0.53f, 0, 0.235f))));

        for (int row = 1; row < boards.Length; row++)
        {
            if (variant == 0)
            {
                for (int fold = 0; fold < 3; fold++)
                {
                    site.Fine.Slab(new Brush(Coating.Canvas, new[] { new Color(0.94f, 0.9f, 0.8f), new Color(0.7f, 0.8f, 0.84f), new Color(0.92f, 0.76f, 0.66f) }[(fold + row) % 3]), new Vector3(0.24f, boards[row] + 0.03f + (fold * 0.055f), 0), new Vector3(0.2f, 0.026f, 0.16f), 0.012f, null, 0.004f, row);
                }
            }
            else
            {
                whittler.Jug(site, new Vector3(0.14f, boards[row], 0.04f), 0.18f, row % 2 == 0 ? china : glaze, 1);
                whittler.Jug(site, new Vector3(0.36f, boards[row], 0), 0.24f, new Color(0.8f, 0.56f, 0.38f), 3);
            }
        }

        whittler.Basket(site, new Vector3(-0.2f, 2.02f, 0), 0.2f, 0.2f, random, variant == 0 ? new Color(0.9f, 0.86f, 0.76f) : null);
        whittler.Jug(site, new Vector3(0.3f, 2.02f, 0), 0.26f, new Color(0.76f, 0.5f, 0.36f), 0);

        void Door(Site here)
        {
            here.Main.Slab(wood.Lit(0.03f), new Vector3(0.262f, 1.05f, 0), new Vector3(0.26f, 0.93f, 0.014f), 0.008f);

            foreach ((float low, float high) in new[] { (0.24f, 0.86f), (1, 1.86f) })
            {
                here.Fine.Slab(wood.Lit(0.12f), new Vector3(0.262f, (low + high) * 0.5f, 0.012f), new Vector3(0.18f, (high - low) * 0.5f, 0.012f), 0.01f);
            }

            here.Fine.Lump(whittler.Paint(colors.Brass, 0.1f), new Vector3(0.48f, 1, 0.03f), Vector3.One * 0.018f, 0, 1, 7);
        }
    }

    // Zero has the urn of the station with cups for whoever waits, one a basin to wash in.
    private void Sideboard(Site site, int variant, Random random)
    {
        Brush wood = whittler.Wood(random, variant == 0 ? cherry : honey);
        site.Main.Slab(wood, new Vector3(0, 0.46f, 0), new Vector3(0.72f, 0.38f, 0.215f), 0.012f);
        site.Main.Slab(wood.Lit(0.1f), new Vector3(0, 0.86f, 0.004f), new Vector3(0.76f, 0.022f, 0.236f), 0.012f);

        foreach (int side in new[] { -1, 1 })
        {
            foreach (int end in new[] { -1, 1 })
            {
                site.Main.Turned(wood, new Vector3(side * 0.66f, 0, end * 0.17f), [new(0.022f, 0), new(0.036f, 0.05f), new(0.03f, 0.1f)], 8);
            }

            site.Fine.Slab(wood.Lit(0.08f), new Vector3(side * 0.35f, 0.38f, 0.216f), new Vector3(0.31f, 0.25f, 0.014f), 0.01f);
            site.Fine.Slab(wood.Lit(0.02f), new Vector3(side * 0.35f, 0.38f, 0.228f), new Vector3(0.22f, 0.17f, 0.01f), 0.008f);
            site.Fine.Slab(wood.Lit(0.08f), new Vector3(side * 0.35f, 0.73f, 0.216f), new Vector3(0.31f, 0.06f, 0.014f), 0.009f);
            site.Fine.Rod(whittler.Paint(colors.Brass, 0.1f), [new((side * 0.35f) - 0.05f, 0.74f, 0.23f), new((side * 0.35f) - 0.04f, 0.715f, 0.25f), new((side * 0.35f) + 0.04f, 0.715f, 0.25f), new((side * 0.35f) + 0.05f, 0.74f, 0.23f)], _ => 0.007f, 5);
            site.Fine.Lump(whittler.Paint(colors.Brass, 0.1f), new Vector3(side * 0.09f, 0.42f, 0.24f), Vector3.One * 0.015f, 0, 1, 6);
        }

        Site top = site.In(new Vector3(0, 0.882f, 0));

        if (variant == 1)
        {
            top.Main.Turned(whittler.Paint(china, 0.06f), new Vector3(-0.1f, 0, 0), [new(0.1f, 0), new(0.2f, 0.1f), new(0.22f, 0.12f), new(0.2f, 0.12f), new(0, 0.03f)], 16);
            top.Fine.Turned(whittler.Paint(new Color(0.62f, 0.78f, 0.82f), 0.16f), new Vector3(-0.1f, 0.075f, 0), [new(0.165f, 0), new(0, 0.001f)], 14);
            whittler.Jug(top, new Vector3(0.28f, 0, -0.04f), 0.32f, china, 0);
            top.Fine.Slab(new Brush(Coating.Canvas, new Color(0.72f, 0.82f, 0.84f)), new Vector3(0.56f, 0.03f, 0.04f), new Vector3(0.12f, 0.03f, 0.1f), 0.012f);
            top.Fine.Slab(whittler.Paint(new Color(0.9f, 0.82f, 0.6f), 0.06f), new Vector3(-0.44f, 0.02f, 0.06f), new Vector3(0.045f, 0.02f, 0.03f), 0.01f);
            return;
        }

        // The urn, a tray of cups, a plate of buns under a cloth.
        Brush copper = whittler.Paint(new Color(0.8f, 0.52f, 0.36f), 0.08f);
        top.Fine.Slab(new Brush(Coating.Canvas, new Color(0.93f, 0.9f, 0.82f)), new Vector3(0, 0.004f, 0.02f), new Vector3(0.66f, 0.004f, 0.17f), 0);
        top.Main.Turned(copper, new Vector3(-0.38f, 0.008f, -0.02f), [new(0.1f, 0), new(0.11f, 0.03f), new(0.05f, 0.07f), new(0.13f, 0.14f), new(0.15f, 0.3f), new(0.13f, 0.4f), new(0.15f, 0.42f), new(0.08f, 0.48f), new(0.02f, 0.51f), new(0.03f, 0.54f), new(0, 0.56f)], 14);
        top.Fine.Rod(whittler.Paint(colors.Brass, 0.1f), [new(-0.38f, 0.16f, 0.12f), new(-0.38f, 0.16f, 0.2f), new(-0.38f, 0.13f, 0.2f)], _ => 0.012f, 6);

        foreach (int side in new[] { -1, 1 })
        {
            top.Fine.Rod(copper, [new(-0.38f + (side * 0.14f), 0.32f, -0.02f), new(-0.38f + (side * 0.2f), 0.34f, -0.02f), new(-0.38f + (side * 0.2f), 0.25f, -0.02f), new(-0.38f + (side * 0.145f), 0.24f, -0.02f)], _ => 0.011f, 5);
        }

        top.Main.Turned(whittler.Paint(new Color(0.5f, 0.36f, 0.3f)), new Vector3(0.06f, 0.008f, 0.02f), [new(0, 0), new(0.18f, 0), new(0.2f, 0.024f), new(0.185f, 0.012f), new(0, 0.01f)], 16);

        for (int cup = 0; cup < 6; cup++)
        {
            float turn = cup * MathF.Tau / 6;
            whittler.Jug(top, new Vector3(0.06f + (MathF.Sin(turn) * 0.11f), 0.018f, 0.02f + (MathF.Cos(turn) * 0.11f)), 0.075f, cup % 2 == 0 ? china : glaze, 1);
        }

        Plate(top.In(new Vector3(0.5f, 0.012f, 0.02f)), 0.15f, china, glaze);

        for (int bun = 0; bun < 5; bun++)
        {
            float turn = bun * 1.3f;
            top.Main.Lump(whittler.Paint(new Color(0.8f, 0.55f, 0.32f), 0.05f), new Vector3(0.5f + (MathF.Sin(turn) * 0.06f * MathF.Min(bun, 1)), 0.04f + (bun == 4 ? 0.045f : 0), 0.02f + (MathF.Cos(turn) * 0.06f * MathF.Min(bun, 1))), new Vector3(0.045f, 0.032f, 0.045f), 0.04f, bun, 8);
        }
    }

    private void Nightstand(Site site, Random random)
    {
        Brush wood = whittler.Wood(random, honey);
        site.Main.Slab(wood.Lit(0.08f), new Vector3(0, 0.58f, 0), new Vector3(0.22f, 0.018f, 0.2f), 0.01f);
        site.Main.Slab(wood, new Vector3(0, 0.49f, 0), new Vector3(0.19f, 0.07f, 0.17f), 0.008f);
        site.Main.Slab(wood.Lit(-0.08f), new Vector3(0, 0.18f, 0), new Vector3(0.18f, 0.014f, 0.16f), 0.006f);
        site.Fine.Lump(whittler.Paint(colors.Brass, 0.1f), new Vector3(0, 0.49f, 0.182f), Vector3.One * 0.014f, 0, 1, 6);

        foreach ((int x, int z) in new[] { (-1, -1), (1, -1), (-1, 1), (1, 1) })
        {
            site.Main.Slab(wood, new Vector3(x * 0.185f, 0.29f, z * 0.165f), new Vector3(0.018f, 0.29f, 0.018f), 0);
        }

        site.Fine.Slab(whittler.Paint(whittler.Dyes[random.Next(7)]), new Vector3(0.07f, 0.615f, 0.05f), new Vector3(0.07f, 0.017f, 0.09f), 0, new Basis(Vector3.Up, 0.3f));
        site.Fine.Slab(whittler.Paint(whittler.Dyes[random.Next(7)]), new Vector3(0.06f, 0.645f, 0.05f), new Vector3(0.06f, 0.013f, 0.08f), 0, new Basis(Vector3.Up, -0.2f));
        site.Main.Turned(whittler.Paint(colors.Brass, 0.08f), new Vector3(-0.1f, 0.598f, -0.04f), [new(0.06f, 0), new(0.062f, 0.012f), new(0.02f, 0.02f), new(0.018f, 0.05f)], 10);
        site.Main.Turned(whittler.Paint(new Color(0.95f, 0.91f, 0.8f), 0.1f), new Vector3(-0.1f, 0.63f, -0.04f), [new(0.014f, 0), new(0.013f, 0.09f), new(0, 0.092f)], 7);
        site.Main.Lump(new Brush(Coating.Plain, new Color(1, 0.76f, 0.4f), 1.2f), new Vector3(-0.1f, 0.742f, -0.04f), new Vector3(0.008f, 0.02f, 0.008f), 0, 1, 6);
        site.Fine.Rod(whittler.Paint(new Color(0.46f, 0.36f, 0.32f)), [new(-0.12f, 0.2f, 0.02f), new(0.12f, 0.2f, 0.06f)], _ => 0.035f, 7);
    }

    // Zero is that of the stationmaster, with a telegraph and a lamp under a green shade. At the other one letters are written.
    private void Desk(Site site, int variant, Random random)
    {
        Brush wood = whittler.Wood(random, variant == 0 ? cherry : honey);
        site.Main.Slab(wood.Lit(0.08f), new Vector3(0, 0.76f, 0), new Vector3(0.68f, 0.02f, 0.34f), 0.012f);
        site.Main.Slab(whittler.Paint(new Color(0.32f, 0.44f, 0.38f)), new Vector3(0, 0.782f, 0.08f), new Vector3(0.36f, 0.003f, 0.2f), 0);
        site.Main.Slab(wood.Lit(-0.1f), new Vector3(0, 0.6f, -0.3f), new Vector3(0.62f, 0.14f, 0.014f), 0);

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Slab(wood, new Vector3(side * 0.47f, 0.38f, 0), new Vector3(0.19f, 0.36f, 0.31f), 0.01f);

            for (int drawer = 0; drawer < 3; drawer++)
            {
                site.Fine.Slab(wood.Lit(0.07f), new Vector3(side * 0.47f, 0.17f + (drawer * 0.21f), 0.312f), new Vector3(0.16f, 0.085f, 0.014f), 0.01f);
                site.Fine.Lump(whittler.Paint(colors.Brass, 0.1f), new Vector3(side * 0.47f, 0.17f + (drawer * 0.21f), 0.335f), Vector3.One * 0.014f, 0, 1, 6);
            }
        }

        // Pigeonholes along the back.
        site.Main.Slab(wood.Lit(-0.2f), new Vector3(0, 0.92f, -0.31f), new Vector3(0.64f, 0.14f, 0.012f), 0);
        site.Main.Slab(wood.Lit(0.06f), new Vector3(0, 1.07f, -0.24f), new Vector3(0.66f, 0.014f, 0.09f), 0.008f);

        for (int wall = 0; wall <= 6; wall++)
        {
            site.Fine.Slab(wood, new Vector3((wall - 3) * 0.21f, 0.92f, -0.24f), new Vector3(0.008f, 0.14f, 0.075f), 0);

            if (wall < 6 && wall % 3 != 1)
            {
                Roll(site.In(new Vector3(((wall - 2.5f) * 0.21f) - 0.03f, 0.81f, -0.24f)), random);
            }
            else if (wall < 6)
            {
                Sheets(site.In(new Vector3((wall - 2.5f) * 0.21f, 0.782f, -0.24f)), new Vector2(0.075f, 0.055f), 7, random);
            }
        }

        Sheets(site.In(new Vector3(-0.04f, 0.786f, 0.1f), 0.1f), new Vector2(0.11f, 0.15f), 3, random);
        Sheets(site.In(new Vector3(0.47f, 0.782f, 0.12f), -0.3f), new Vector2(0.11f, 0.14f), 8, random);
        site.Fine.Rod(whittler.Paint(new Color(0.9f, 0.88f, 0.8f), 0.1f), [new(0.13f, 0.8f, 0.12f), new(0.24f, 0.86f, -0.02f)], share => 0.004f + (share * 0.012f), 5);
        site.Fine.Turned(whittler.Paint(new Color(0.26f, 0.28f, 0.4f), 0.1f), new Vector3(0.24f, 0.782f, -0.06f), [new(0.032f, 0), new(0.034f, 0.035f), new(0.016f, 0.044f), new(0.02f, 0.052f), new(0, 0.05f)], 9);

        // The lamp.
        Site lamp = site.In(new Vector3(-0.44f, 0.782f, -0.02f));
        lamp.Main.Turned(whittler.Paint(colors.Brass, 0.08f), Vector3.Zero, [new(0.075f, 0), new(0.07f, 0.02f), new(0.014f, 0.04f), new(0.012f, 0.3f)], 10);
        lamp.Main.Turned(whittler.Paint(variant == 0 ? new Color(0.3f, 0.52f, 0.42f) : new Color(0.78f, 0.5f, 0.36f), 0.1f) with { Trait = 0.35f }, Vector3.Zero, [new(0.14f, 0.25f), new(0.12f, 0.31f), new(0.05f, 0.36f), new(0, 0.37f)], 12);
        lamp.Main.Turned(new Brush(Coating.Plain, new Color(1, 0.88f, 0.62f), 1.1f, 0.2f), Vector3.Zero, [new(0, 0.258f), new(0.125f, 0.258f)], 12);

        if (variant == 0)
        {
            // The telegraph: a key, two coils and a reel of tape that has run out onto the desk.
            Site key = site.In(new Vector3(0.12f, 0.782f, -0.1f), -0.2f);
            key.Main.Slab(wood.Lit(-0.15f), new Vector3(0, 0.014f, 0), new Vector3(0.13f, 0.014f, 0.07f), 0.006f);
            key.Fine.Rod(whittler.Paint(colors.Brass, 0.12f), [new(-0.09f, 0.05f, 0.03f), new(0.09f, 0.055f, 0.03f)], _ => 0.007f, 5);
            key.Fine.Lump(whittler.Paint(new Color(0.2f, 0.18f, 0.2f)), new Vector3(0.1f, 0.066f, 0.03f), new Vector3(0.02f, 0.01f, 0.02f), 0, 1, 7);

            foreach (float x in new[] { -0.06f, 0 })
            {
                key.Fine.Turned(whittler.Paint(new Color(0.76f, 0.42f, 0.28f), 0.05f), new Vector3(x, 0.028f, -0.03f), [new(0.022f, 0), new(0.022f, 0.06f), new(0, 0.062f)], 9);
            }

            key.Fine.Turned(whittler.Paint(paper), new Vector3(0.08f, 0.09f, -0.03f), [new(0, -0.01f), new(0.05f, -0.01f), new(0.05f, 0.01f), new(0, 0.01f)], 12, new Basis(Vector3.Right, MathF.PI * 0.5f));
            key.Fine.Sheet(whittler.Paint(paper, 0.1f), 14, 1, (u, v) => new Vector3(0.1f + (u * 0.24f), 0.012f + (0.02f * MathF.Abs(MathF.Sin(u * 13))), 0.02f + (0.03f * MathF.Sin(u * 9)) + (v * 0.02f)), Vector3.Up, null, null, true);
        }
        else
        {
            whittler.Jug(site, new Vector3(0.6f, 1.085f, -0.24f), 0.13f, glaze, 3);
            site.Fine.Turned(whittler.Paint(colors.Brass, 0.1f), new Vector3(0.5f, 1.085f, -0.24f), [new(0.02f, 0), new(0.012f, 0.012f), new(0.03f, 0.05f), new(0, 0.05f)], 8);
        }
    }

    private void Roll(Site site, Random random)
        => site.Fine.Rod(whittler.Paint(paper, 0.04f), [new(random.NextSingle() * 0.05f, 0, -0.06f), new(0.02f, 0, 0.075f)], _ => 0.022f, 7);

    private void Sheets(Site site, Vector2 half, int count, Random random)
    {
        for (int sheet = 0; sheet < count; sheet++)
        {
            site.Fine.Slab(whittler.Paint(paper, 0.05f).Varied(random, 0.06f), new Vector3((random.NextSingle() - 0.5f) * 0.02f, 0.003f + (sheet * 0.007f), (random.NextSingle() - 0.5f) * 0.02f), new Vector3(half.X, 0.003f, half.Y), 0, new Basis(Vector3.Up, (random.NextSingle() - 0.5f) * 0.25f));
        }

        for (int line = 0; line < 4; line++)
        {
            site.Fine.Slab(whittler.Paint(new Color(0.42f, 0.38f, 0.42f)), new Vector3(-half.X * 0.1f, 0.0075f + ((count - 1) * 0.007f), half.Y * ((line * 0.36f) - 0.56f)), new Vector3(half.X * (line == 3 ? 0.4f : 0.66f), 0.0004f, 0.003f), 0);
        }
    }

    private void Stool(Site site, Random random)
    {
        Brush wood = whittler.Wood(random, honey);
        site.Main.Turned(wood.Lit(0.06f), Vector3.Zero, [new(0.15f, 0.425f), new(0.18f, 0.435f), new(0.18f, 0.46f), new(0.16f, 0.47f)], 14);
        whittler.Top(site, wood.Lit(0.06f), 0.162f, 0.469f);

        for (int leg = 0; leg < 3; leg++)
        {
            float turn = leg * MathF.Tau / 3;
            Vector3 way = new(MathF.Sin(turn), 0, MathF.Cos(turn));
            site.Main.Rod(wood, [(way * 0.1f) + new Vector3(0, 0.43f, 0), (way * 0.13f) + new Vector3(0, 0.22f, 0), way * 0.17f], share => 0.02f + (0.008f * MathF.Sin(share * MathF.PI)), 7);
            Vector3 next = new(MathF.Sin(turn + (MathF.Tau / 3)), 0, MathF.Cos(turn + (MathF.Tau / 3)));
            site.Fine.Rod(wood.Lit(-0.06f), [(way * 0.13f) + new Vector3(0, 0.19f, 0), (next * 0.13f) + new Vector3(0, 0.19f, 0)], _ => 0.011f, 5, false);
        }
    }

    private void Kneading(Site site, Random random)
    {
        Trestle(site, new Vector2(0.8f, 0.36f), 0.84f, whittler.Wood(random, new Color(0.78f, 0.64f, 0.46f)), random);
        Site top = site.In(new Vector3(0, 0.84f, 0));
        top.Fine.Turned(whittler.Paint(new Color(0.95f, 0.92f, 0.84f), 0.12f), new Vector3(-0.05f, 0.002f, 0.04f), [new(0.34f, 0), new(0.2f, 0.004f), new(0, 0.005f)], 13);
        top.Main.Lump(whittler.Paint(new Color(0.93f, 0.85f, 0.68f), 0.06f), new Vector3(-0.1f, 0.05f, 0.05f), new Vector3(0.17f, 0.07f, 0.13f), 0.06f, 3, 12, 0.4f);
        top.Main.Rod(whittler.Wood(random, honey), [new(0.12f, 0.035f, 0.2f), new(0.42f, 0.035f, 0.1f)], _ => 0.032f, 9);
        top.Fine.Rod(whittler.Wood(random, honey), [new(0.05f, 0.035f, 0.223f), new(0.49f, 0.035f, 0.077f)], _ => 0.012f, 6);
        whittler.Jug(top, new Vector3(0.6f, 0, -0.12f), 0.26f, china, 1);
        whittler.Jug(top, new Vector3(0.36f, 0, -0.2f), 0.24f, new Color(0.62f, 0.72f, 0.74f), 0);
        whittler.Pail(top, new Vector3(-0.6f, 0, -0.14f), 0.7f, whittler.Wood(random), new Color(0.95f, 0.92f, 0.84f));

        for (int loaf = 0; loaf < 4; loaf++)
        {
            top.Main.Lump(whittler.Paint(new Color(0.92f, 0.82f, 0.62f), 0.05f), new Vector3(-0.66f + (loaf % 2 * 0.15f), 0.03f, 0.08f + (loaf / 2 * 0.17f)), new Vector3(0.06f, 0.045f, 0.07f), 0.03f, loaf, 9, 0.3f);
        }

        whittler.Basket(site, new Vector3(-0.35f, 0.22f, 0), 0.2f, 0.18f, random, new Color(0.7f, 0.42f, 0.3f));
        whittler.Jug(site, new Vector3(0.3f, 0.22f, 0), 0.34f, new Color(0.7f, 0.52f, 0.38f), 3);
    }

    // A table on four legs with a board below for whatever is not needed now.
    private void Trestle(Site site, Vector2 half, float tall, Brush wood, Random random)
    {
        site.Main.Slab(wood.Lit(0.06f), new Vector3(0, tall - 0.022f, 0), new Vector3(half.X, 0.022f, half.Y), 0.014f, null, 0.004f, 5);
        site.Main.Slab(wood.Lit(-0.05f), new Vector3(0, tall - 0.1f, 0), new Vector3(half.X - 0.06f, 0.055f, half.Y - 0.05f), 0.008f);
        site.Main.Slab(wood.Lit(-0.14f), new Vector3(0, 0.2f, 0), new Vector3(half.X - 0.05f, 0.016f, half.Y - 0.05f), 0.008f);

        foreach ((int x, int z) in new[] { (-1, -1), (1, -1), (-1, 1), (1, 1) })
        {
            site.Main.Slab(wood.Varied(random, 0.06f), new Vector3(x * (half.X - 0.07f), (tall - 0.04f) * 0.5f, z * (half.Y - 0.06f)), new Vector3(0.038f, (tall - 0.04f) * 0.5f, 0.038f), 0.01f);
        }
    }

    private void Ironing(Site site, Random random)
    {
        Trestle(site, new Vector2(0.75f, 0.26f), 0.84f, whittler.Wood(random, honey), random);
        Site top = site.In(new Vector3(0, 0.84f, 0));
        top.Main.Slab(new Brush(Coating.Canvas, new Color(0.93f, 0.89f, 0.78f)), new Vector3(-0.16f, 0.012f, 0), new Vector3(0.56f, 0.014f, 0.25f), 0.008f);
        whittler.Cloth(top.In(new Vector3(0.05f, 0.02f, 0.266f)), new Brush(Coating.Canvas, new Color(0.76f, 0.84f, 0.88f)), 0.5f, 0.34f, 2, 0.008f);
        top.Fine.Slab(new Brush(Coating.Canvas, new Color(0.76f, 0.84f, 0.88f)), new Vector3(0.05f, 0.03f, 0.06f), new Vector3(0.25f, 0.005f, 0.2f), 0);

        foreach ((float x, float z, float turn) in new[] { (-0.42f, 0.04f, 0.4f), (0.16f, 0.06f, -0.5f) })
        {
            Site iron = top.In(new Vector3(x, 0.036f, z), turn);
            iron.Main.Sheet(whittler.Paint(colors.Iron, 0.05f), 6, 2, (u, v) =>
            {
                float angle = (u - 0.5f) * MathF.Tau;
                float wide = 0.055f * MathF.Sin(MathF.Min(MathF.Abs(angle) * 0.62f, 1.57f));
                return new Vector3(MathF.CopySign(wide, angle), 0.045f * v, 0.1f * MathF.Cos(angle));
            }, Vector3.Up, null, null, true);
            iron.Fine.Slab(whittler.Paint(colors.Iron, 0.1f), new Vector3(0, 0.046f, -0.015f), new Vector3(0.045f, 0.006f, 0.07f), 0);
            iron.Fine.Rod(whittler.Paint(colors.Iron), [new(0, 0.05f, -0.06f), new(0, 0.11f, -0.055f), new(0, 0.11f, 0.05f), new(0, 0.05f, 0.05f)], _ => 0.01f, 5);
        }

        for (int fold = 0; fold < 5; fold++)
        {
            top.Main.Slab(new Brush(Coating.Canvas, new[] { new Color(0.94f, 0.9f, 0.8f), new Color(0.86f, 0.66f, 0.56f), new Color(0.72f, 0.8f, 0.82f) }[fold % 3]), new Vector3(0.56f, 0.03f + (fold * 0.052f), -0.02f), new Vector3(0.15f, 0.025f, 0.17f), 0.012f, new Basis(Vector3.Up, (random.NextSingle() - 0.5f) * 0.1f), 0.004f, fold);
        }

        whittler.Basket(site, new Vector3(-0.3f, 0.22f, 0), 0.2f, 0.24f, random, new Color(0.92f, 0.88f, 0.78f));
    }

    private void Sorting(Site site, Random random)
    {
        Brush wood = whittler.Wood(random, honey);
        site.Main.Slab(wood, new Vector3(0, 0.36f, 0), new Vector3(0.88f, 0.36f, 0.165f), 0.01f);
        site.Main.Slab(wood.Lit(0.1f), new Vector3(0, 0.74f, 0.005f), new Vector3(0.92f, 0.02f, 0.185f), 0.01f);
        Case(site, 0.9f, 0.16f, 2.05f, wood, [0.98f, 1.2f, 1.42f, 1.64f, 1.86f], 0.76f);

        for (int door = 0; door < 4; door++)
        {
            site.Fine.Slab(wood.Lit(0.08f), new Vector3((door - 1.5f) * 0.43f, 0.38f, 0.166f), new Vector3(0.19f, 0.27f, 0.012f), 0.009f);
            site.Fine.Lump(whittler.Paint(colors.Brass, 0.1f), new Vector3(((door - 1.5f) * 0.43f) + (door % 2 == 0 ? 0.14f : -0.14f), 0.44f, 0.188f), Vector3.One * 0.014f, 0, 1, 6);
        }

        for (int wall = 1; wall < 9; wall++)
        {
            site.Fine.Slab(wood.Lit(-0.04f), new Vector3((wall - 4.5f) * 0.194f, 1.38f, 0), new Vector3(0.007f, 0.62f, 0.14f), 0);
        }

        for (int hole = 0; hole < 54; hole++)
        {
            Vector3 foot = new(((hole % 9) - 4) * 0.194f, 0.762f + (hole / 9 * 0.22f), 0);
            int letters = random.Next(5);

            for (int letter = 0; letter < letters; letter++)
            {
                Color tint = random.NextSingle() < 0.2f ? new Color(0.72f, 0.8f, 0.86f) : random.NextSingle() < 0.15f ? new Color(0.88f, 0.68f, 0.56f) : paper;
                float x = (letter - (letters * 0.5f)) * 0.022f;
                site.Fine.Slab(whittler.Paint(tint, 0.05f), foot + new Vector3(x, 0.068f, 0.03f), new Vector3(0.0035f, 0.062f + (random.NextSingle() * 0.012f), 0.09f), 0, new Basis(Vector3.Back, 0.16f + (random.NextSingle() * 0.1f)));
            }

            if (hole / 9 is > 0 and < 5 && hole % 2 == 0)
            {
                site.Fine.Slab(whittler.Paint(paper, 0.08f), foot + new Vector3(0, -0.012f, 0.158f), new Vector3(0.035f, 0.009f, 0.0015f), 0);
            }
        }
    }

    private void News(Site site, Random random)
    {
        Brush wood = whittler.Wood(random, cherry);

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Slab(wood, new Vector3(side * 0.38f, 0.65f, -0.04f), new Vector3(0.018f, 0.65f, 0.13f), 0.008f);
        }

        site.Main.Slab(wood.Lit(-0.2f), new Vector3(0, 0.68f, -0.16f), new Vector3(0.37f, 0.6f, 0.01f), 0);
        site.Main.Slab(wood.Lit(0.08f), new Vector3(0, 1.3f, -0.05f), new Vector3(0.4f, 0.016f, 0.15f), 0.008f);

        for (int row = 0; row < 4; row++)
        {
            float low = 0.14f + (row * 0.29f);
            Site shelf = site.In(new Transform3D(new Basis(Vector3.Right, -0.34f), new Vector3(0, low, 0.08f - (row * 0.02f))));
            shelf.Main.Slab(wood, new Vector3(0, 0, 0.03f), new Vector3(0.365f, 0.03f, 0.012f), 0.006f);

            for (int sheet = 0; sheet < 3; sheet++)
            {
                float x = (sheet - 1) * 0.235f;
                Color tint = row % 2 == 0 ? paper : new[] { new Color(0.84f, 0.6f, 0.46f), new Color(0.66f, 0.76f, 0.76f), new Color(0.88f, 0.78f, 0.5f) }[(sheet + row) % 3];
                shelf.Fine.Slab(whittler.Paint(tint, 0.05f).Varied(random, 0.05f), new Vector3(x, 0.115f, 0.004f), new Vector3(0.1f, 0.13f, 0.008f), 0);
                shelf.Fine.Slab(whittler.Paint(new Color(0.3f, 0.28f, 0.32f)), new Vector3(x, 0.215f, 0.0125f), new Vector3(0.08f, 0.012f, 0.0005f), 0);

                for (int line = 0; line < 4; line++)
                {
                    shelf.Fine.Slab(whittler.Paint(new Color(0.5f, 0.47f, 0.48f)), new Vector3(x, 0.178f - (line * 0.032f), 0.0125f), new Vector3(line == 3 ? 0.05f : 0.08f, 0.0055f, 0.0005f), 0);
                }
            }
        }
    }

    // A mantel of stone or wood around a brick mouth, with a fire that is never quite out, and the breast of the chimney up to the ceiling.
    private void Fireplace(Site site, float tall, Random random)
    {
        Brush stone = new Brush(Coating.Stone, colors.Stone).Varied(random, 0.05f);
        Brush brick = new(Coating.Rubble, new Color(0.7f, 0.5f, 0.42f));
        site.Main.Slab(new Brush(Coating.Plain, new Color(0.9f, 0.84f, 0.72f), 0, -0.04f), new Vector3(0, (tall + 1.2f) * 0.5f, -0.06f), new Vector3(0.56f, (tall - 1.2f) * 0.5f, 0.18f), 0.01f);
        site.Main.Slab(new Brush(Coating.Stone, colors.Stone.Darkened(0.1f)), new Vector3(0, 0.025f, 0.1f), new Vector3(0.8f, 0.025f, 0.36f), 0.012f);

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Slab(stone, new Vector3(side * 0.64f, 0.56f, 0), new Vector3(0.17f, 0.56f, 0.24f), 0.018f, null, 0.006f, side + 3);
            site.Fine.Slab(stone.Lit(0.1f), new Vector3(side * 0.64f, 0.56f, 0.236f), new Vector3(0.1f, 0.38f, 0.014f), 0.01f);
            site.Main.Slab(brick.Lit(-0.3f), new Vector3(side * 0.45f, 0.45f, -0.02f), new Vector3(0.03f, 0.43f, 0.2f), 0);
        }

        site.Main.Slab(brick.Lit(-0.5f), new Vector3(0, 0.5f, -0.21f), new Vector3(0.47f, 0.48f, 0.02f), 0);
        site.Main.Slab(stone.Lit(0.04f), new Vector3(0, 1.02f, 0), new Vector3(0.81f, 0.13f, 0.24f), 0.018f, null, 0.006f, 8);
        site.Main.Slab(whittler.Wood(random, dark).Lit(0.12f), new Vector3(0, 1.19f, 0.03f), new Vector3(0.9f, 0.035f, 0.27f), 0.018f);

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Rod(whittler.Paint(colors.Iron), [new(side * 0.22f, 0.05f, 0.14f), new(side * 0.22f, 0.26f, 0.14f)], _ => 0.018f, 6);
            site.Fine.Lump(whittler.Paint(colors.Brass, 0.1f), new Vector3(side * 0.22f, 0.29f, 0.14f), Vector3.One * 0.03f, 0, 1, 7);
        }

        for (int log = 0; log < 4; log++)
        {
            float z = -0.08f + (log % 2 * 0.12f);
            site.Main.Rod(new Brush(Coating.Bark, new Color(0.4f, 0.3f, 0.27f), 0, -0.1f), [new(-0.27f + (log * 0.02f), 0.13f + (log / 2 * 0.09f), z), new(0.27f - (log * 0.03f), 0.13f + (log / 2 * 0.09f) + (log == 3 ? 0.05f : 0), z + 0.05f)], _ => 0.045f, 7);
        }

        site.Main.Lump(new Brush(Coating.Plain, ember, 4.1f), new Vector3(0, 0.07f, -0.02f), new Vector3(0.26f, 0.05f, 0.13f), 0.3f, 3, 10);

        for (int flame = 0; flame < 5; flame++)
        {
            float x = (flame - 2) * 0.085f;
            float high = 0.17f + (0.1f * MathF.Cos((flame - 2) * 0.8f)) + (random.NextSingle() * 0.04f);
            site.Main.Turned(new Brush(Coating.Plain, flame % 2 == 0 ? new Color(1, 0.62f, 0.24f) : ember, 4.6f), new Vector3(x, 0.16f, -0.02f + (flame % 2 * 0.05f)), [new(0.012f, 0), new(0.04f, high * 0.3f), new(0.022f, high * 0.7f), new(0, high)], 7);
        }

        // On the mantel: two candlesticks, a jug, a painted plate, and a shell.
        foreach (float x in new[] { -0.7f, 0.72f })
        {
            site.Main.Turned(whittler.Paint(colors.Brass, 0.08f), new Vector3(x, 1.225f, 0.06f), [new(0.05f, 0), new(0.045f, 0.015f), new(0.014f, 0.04f), new(0.02f, 0.1f), new(0.012f, 0.15f), new(0.024f, 0.17f)], 9);
            site.Main.Turned(whittler.Paint(new Color(0.95f, 0.91f, 0.8f), 0.1f), new Vector3(x, 1.39f, 0.06f), [new(0.013f, 0), new(0.012f, 0.1f), new(0, 0.102f)], 7);
        }

        whittler.Jug(site, new Vector3(-0.42f, 1.225f, 0.18f), 0.19f, glaze, 0);
        Plate(site.In(new Transform3D(new Basis(Vector3.Right, (MathF.PI * 0.5f) - 0.16f), new Vector3(0.06f, 1.36f, 0.15f))), 0.14f, china, glaze);
        site.Fine.Lump(whittler.Paint(new Color(0.92f, 0.78f, 0.66f), 0.05f), new Vector3(0.4f, 1.25f, 0.2f), new Vector3(0.06f, 0.035f, 0.045f), 0.2f, 4, 8);

        // A kettle hangs over it.
        site.Main.Rod(whittler.Paint(colors.Iron), [new(0.36f, 0.86f, -0.08f), new(0.02f, 0.84f, 0), new(0.02f, 0.68f, 0)], _ => 0.012f, 5);
        site.Main.Turned(whittler.Paint(new Color(0.34f, 0.32f, 0.36f), 0.04f), new Vector3(0.02f, 0.46f, 0), [new(0.08f, 0), new(0.12f, 0.05f), new(0.1f, 0.13f), new(0.03f, 0.16f), new(0, 0.18f)], 11);
        site.Fine.Rod(whittler.Paint(colors.Iron), [new(-0.08f, 0.57f, 0), new(-0.04f, 0.68f, 0), new(0.08f, 0.68f, 0), new(0.12f, 0.57f, 0)], _ => 0.008f, 5);
        site.Fine.Rod(whittler.Paint(new Color(0.34f, 0.32f, 0.36f)), [new(0.12f, 0.52f, 0), new(0.18f, 0.56f, 0), new(0.2f, 0.61f, 0)], share => 0.02f - (share * 0.008f), 6);
    }

    private void Chest(Site site, Random random)
    {
        Brush wood = whittler.Wood(random, new Color(0.56f, 0.4f, 0.3f));
        Brush iron = whittler.Paint(colors.Iron);
        site.Main.Slab(wood, new Vector3(0, 0.17f, 0), new Vector3(0.44f, 0.17f, 0.24f), 0.012f);
        site.Main.Sheet(wood.Lit(0.08f), 2, 8, (u, v) => new Vector3(((u * 2) - 1) * 0.45f, 0.34f + (0.14f * MathF.Sin(v * MathF.PI)), 0.25f * MathF.Cos(v * MathF.PI)), Vector3.Up);

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Sheet(wood.Lit(-0.05f), 8, 1, (u, v) => new Vector3(side * 0.449f, 0.34f + (0.14f * MathF.Sin(u * MathF.PI) * v), 0.25f * MathF.Cos(u * MathF.PI)), Vector3.Right * side);
            site.Fine.Sheet(iron, 1, 8, (u, v) => new Vector3((side * 0.28f) + ((u - 0.5f) * 0.05f), 0.345f + (0.143f * MathF.Sin(v * MathF.PI)), 0.256f * MathF.Cos(v * MathF.PI)), Vector3.Up);
            site.Fine.Slab(iron, new Vector3(side * 0.28f, 0.17f, 0.242f), new Vector3(0.025f, 0.17f, 0.006f), 0);
            site.Fine.Rod(whittler.Paint(whittler.Rope), [new(side * 0.45f, 0.24f, -0.07f), new(side * 0.49f, 0.16f, 0), new(side * 0.45f, 0.24f, 0.07f)], _ => 0.012f, 5);
        }

        site.Fine.Slab(whittler.Paint(colors.Brass, 0.08f), new Vector3(0, 0.3f, 0.246f), new Vector3(0.045f, 0.055f, 0.01f), 0.004f);
    }
}
