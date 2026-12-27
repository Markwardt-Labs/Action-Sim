namespace Markwardt.LingeringSky;

/// <summary>Knows how everything is made that hangs on the inner walls of rooms. It works in the frame of the wall, with X to the right, Y up and Z into the room.</summary>
internal sealed class HangingBook
{
    private readonly PlaceColors colors = new();
    private readonly Whittler whittler = new();
    private readonly Glazier glazier = new();
    private readonly Color walnut = new(0.46f, 0.32f, 0.25f);
    private readonly Color paper = new(0.93f, 0.87f, 0.72f);
    private readonly Color ink = new(0.3f, 0.27f, 0.32f);
    private readonly string[] words = ["", "LOST AND FOUND", "MIND YOUR BACK", "BACK SOON", "WARM BREAD", "LETTERS IN", "WARM WATER"];

    // Every train there is runs tomorrow.
    private readonly (string Train, string When)[] trains = [("MORNING TRAIN", "TOMORROW"), ("NOON TRAIN", "TOMORROW"), ("EVENING TRAIN", "TOMORROW"), ("LAST TRAIN", "ASK ORRIN")];

    /// <summary>Makes something.</summary>
    /// <param name="site">The frame of the wall, with its origin in the middle of the thing.</param>
    /// <param name="trinket">What it is.</param>
    /// <param name="random">What chance is taken from.</param>
    /// <returns>Whether it knows how.</returns>
    public bool Build(Site site, Trinket trinket, Random random)
    {
        Site scaled = site.In(new Transform3D(Basis.FromScale(Vector3.One * trinket.Size), Vector3.Zero));

        switch (trinket.Kind)
        {
            case TrinketKind.Timetable:
                Timetable(scaled);
                return true;

            case TrinketKind.Poster:
                Poster(scaled, trinket.Variant);
                return true;

            case TrinketKind.RouteMap:
                RouteMap(scaled);
                return true;

            case TrinketKind.CoatPegs:
                Coats(scaled, random);
                return true;

            case TrinketKind.Sconce:
                Sconce(scaled);
                return true;

            case TrinketKind.Barometer:
                Barometer(scaled);
                return true;

            case TrinketKind.PlateRail:
                Plates(site, trinket.Size, random);
                return true;

            case TrinketKind.Print:
                Prints(scaled, trinket.Variant, random);
                return true;

            case TrinketKind.Utensils:
                Utensils(site, trinket.Size, random);
                return true;

            case TrinketKind.Placard:
                Placard(site, words[trinket.Variant % words.Length], trinket.Size);
                return true;

            case TrinketKind.Quilt:
                Quilt(scaled, random);
                return true;

            case TrinketKind.MugHooks:
                Mugs(site, trinket.Size, random);
                return true;

            default:
                return false;
        }
    }

    private void Frame(Site site, Vector2 half, float wide, Color tint)
    {
        Brush wood = whittler.Paint(tint, 0.02f) with { Coating = Coating.Wood };

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Slab(wood, new Vector3(side * (half.X + (wide * 0.5f)), 0, 0.018f), new Vector3(wide * 0.5f, half.Y + wide, 0.018f), 0.009f, hidden: Hidden.Back);
            site.Main.Slab(wood.Lit(side * 0.08f), new Vector3(0, side * (half.Y + (wide * 0.5f)), 0.018f), new Vector3(half.X, wide * 0.5f, 0.018f), 0.009f, hidden: Hidden.Back);
        }
    }

    private void Fill(Site site, Vector2 middle, Vector2 half, float forth, Color tint, float light = 0, float shade = 0)
        => site.Main.Plate(whittler.Paint(tint, light), new Vector3(middle.X - half.X, middle.Y + half.Y, forth), new Vector3(middle.X + half.X, middle.Y + half.Y, forth), new Vector3(middle.X + half.X, middle.Y - half.Y, forth), new Vector3(middle.X - half.X, middle.Y - half.Y, forth), Vector3.Back, null, shade);

    private void Timetable(Site site)
    {
        Vector2 half = new(0.7f, 0.42f);
        Color board = new(0.27f, 0.37f, 0.36f);
        Fill(site, Vector2.Zero, half, 0.01f, board);
        Frame(site, half, 0.07f, walnut);
        glazier.Write(site.In(new Vector3(0, 0.34f, 0.014f)), "TRAINS", 0.15f, 1.38f, new Color(0.86f, 0.74f, 0.5f));

        for (int row = 0; row < trains.Length; row++)
        {
            float y = 0.165f - (row * 0.15f);
            glazier.Write(site.In(new Vector3(-0.27f, y, 0.014f)), trains[row].Train, 0.084f, 0.8f, new Color(0.9f, 0.85f, 0.7f));
            glazier.Write(site.In(new Vector3(0.42f, y, 0.014f)), trains[row].When, 0.084f, 0.52f, new Color(0.88f, 0.7f, 0.52f));
        }
    }

    // Painted in flat shapes: the walk over the mere, the mill on its hill, a lake steamer, a letter.
    private void Poster(Site site, int variant)
    {
        Vector2 half = new(0.29f, 0.42f);
        (Color sky, Color far, Color near, string word) = (variant % 4) switch
        {
            0 => (new Color(0.94f, 0.76f, 0.5f), new Color(0.62f, 0.56f, 0.62f), new Color(0.36f, 0.54f, 0.58f), "LONG WALK"),
            1 => (new Color(0.62f, 0.78f, 0.82f), new Color(0.66f, 0.68f, 0.44f), new Color(0.82f, 0.6f, 0.34f), "THE MILL"),
            2 => (new Color(0.9f, 0.86f, 0.68f), new Color(0.46f, 0.62f, 0.64f), new Color(0.3f, 0.42f, 0.5f), "THE MERE"),
            _ => (new Color(0.86f, 0.5f, 0.38f), new Color(0.92f, 0.82f, 0.6f), new Color(0.4f, 0.34f, 0.42f), "WRITE HOME")
        };
        Fill(site, Vector2.Zero, half, 0.006f, paper, 0.05f);
        Vector2 middle = new(0, 0.05f);
        Vector2 inner = new(0.26f, 0.33f);
        Fill(site, middle, inner, 0.008f, sky, 0.06f, -0.16f);
        glazier.Write(site.In(new Vector3(0, -0.35f, 0.009f)), word, 0.08f, 0.52f, paper);

        if (variant % 4 != 3)
        {
            site.Main.Turned(whittler.Paint(new Color(0.98f, 0.9f, 0.7f), 0.15f), new Vector3(0.1f, 0.2f, 0.009f), [new(0.065f, 0), new(0, 0.0005f)], 16, new Basis(Vector3.Right, MathF.PI * 0.5f));
            Hill(far, -0.02f, 0.09f, 0.0105f, 2.6f);
            Hill(near, -0.12f, 0.05f, 0.012f, 4.1f);
        }

        switch (variant % 4)
        {
            case 0:
                site.Main.Plate(whittler.Paint(new Color(0.86f, 0.74f, 0.54f)), new Vector3(-0.02f, -0.06f, 0.014f), new Vector3(0.01f, -0.06f, 0.014f), new Vector3(0.12f, -0.28f, 0.014f), new Vector3(-0.16f, -0.28f, 0.014f), Vector3.Back);

                for (int post = 0; post < 4; post++)
                {
                    float share = post / 3f;
                    site.Main.Plate(whittler.Paint(ink), new Vector3(-0.022f - (share * 0.12f), -0.04f - (share * 0.12f), 0.015f), new Vector3(-0.014f - (share * 0.115f), -0.04f - (share * 0.12f), 0.015f), new Vector3(-0.014f - (share * 0.115f), -0.075f - (share * 0.18f), 0.015f), new Vector3(-0.022f - (share * 0.12f), -0.075f - (share * 0.18f), 0.015f), Vector3.Back);
                }

                break;

            case 1:
                site.Main.Plate(whittler.Paint(new Color(0.95f, 0.9f, 0.78f)), new Vector3(-0.12f, 0.12f, 0.013f), new Vector3(-0.06f, 0.12f, 0.013f), new Vector3(-0.045f, -0.1f, 0.013f), new Vector3(-0.135f, -0.1f, 0.013f), Vector3.Back);

                for (int sail = 0; sail < 4; sail++)
                {
                    Basis turn = new(Vector3.Back, (sail * MathF.PI * 0.5f) + 0.5f);
                    site.Main.Plate(whittler.Paint(new Color(0.7f, 0.34f, 0.28f)), new Vector3(-0.09f, 0.11f, 0.015f) + (turn * new Vector3(0, 0.15f, 0)), new Vector3(-0.09f, 0.11f, 0.015f) + (turn * new Vector3(0.035f, 0.15f, 0)), new Vector3(-0.09f, 0.11f, 0.015f) + (turn * new Vector3(0.028f, 0.02f, 0)), new Vector3(-0.09f, 0.11f, 0.015f), Vector3.Back);
                }

                break;

            case 2:
                Fill(site, new Vector2(-0.04f, -0.05f), new Vector2(0.11f, 0.022f), 0.014f, new Color(0.78f, 0.36f, 0.3f));
                site.Main.Plate(whittler.Paint(paper, 0.1f), new Vector3(-0.05f, 0.18f, 0.0145f), new Vector3(-0.045f, 0.18f, 0.0145f), new Vector3(0.06f, -0.02f, 0.0145f), new Vector3(-0.05f, -0.02f, 0.0145f), Vector3.Back);
                break;

            default:
                Fill(site, new Vector2(0, 0.04f), new Vector2(0.17f, 0.11f), 0.01f, paper, 0.12f);
                site.Main.Plate(whittler.Paint(new Color(0.84f, 0.76f, 0.6f)), new Vector3(-0.17f, 0.15f, 0.0115f), new Vector3(0.17f, 0.15f, 0.0115f), new Vector3(0.004f, 0.02f, 0.0115f), new Vector3(-0.004f, 0.02f, 0.0115f), Vector3.Back);
                site.Main.Turned(whittler.Paint(new Color(0.7f, 0.26f, 0.24f)), new Vector3(0, 0.03f, 0.012f), [new(0.028f, 0), new(0, 0.001f)], 12, new Basis(Vector3.Right, MathF.PI * 0.5f));
                Fill(site, new Vector2(0, -0.2f), new Vector2(0.26f, 0.03f), 0.01f, near);
                break;
        }

        foreach (int side in new[] { -1, 1 })
        {
            foreach (int end in new[] { -1, 1 })
            {
                site.Fine.Lump(whittler.Paint(colors.Brass, 0.1f), new Vector3(side * 0.27f, end * 0.4f, 0.01f), Vector3.One * 0.009f, 0, 1, 6);
            }
        }

        void Hill(Color tint, float top, float swell, float forth, float phase)
            => site.Main.Sheet(whittler.Paint(tint), 10, 1, (u, v) => new Vector3(((u * 2) - 1) * inner.X, Mathf.Lerp(middle.Y - inner.Y, top + (swell * MathF.Sin((u * phase) + phase)), v), forth), Vector3.Back);
    }

    // The line runs from one end of the paper to the other, though nobody has been past the third stop.
    private void RouteMap(Site site)
    {
        Vector2 half = new(0.66f, 0.4f);
        Fill(site, Vector2.Zero, half, 0.008f, new Color(0.9f, 0.82f, 0.62f), 0.04f, 0.1f);
        Frame(site, half, 0.05f, walnut);
        Blot(new Vector2(-0.3f, 0.02f), new Vector2(0.21f, 0.15f), new Color(0.56f, 0.7f, 0.7f), 0.0095f);
        Blot(new Vector2(0.36f, -0.2f), new Vector2(0.2f, 0.11f), new Color(0.72f, 0.72f, 0.48f), 0.0095f);
        Blot(new Vector2(0.24f, 0.22f), new Vector2(0.26f, 0.09f), new Color(0.78f, 0.68f, 0.5f), 0.0095f);
        Vector2[] stops = [new(-0.56f, -0.24f), new(-0.34f, -0.17f), new(-0.06f, -0.06f), new(0.18f, 0.02f), new(0.38f, -0.02f), new(0.58f, 0.12f)];

        for (int leg = 0; leg + 1 < stops.Length; leg++)
        {
            Vector3 from = new(stops[leg].X, stops[leg].Y, 0.012f);
            Vector3 to = new(stops[leg + 1].X, stops[leg + 1].Y, 0.012f);

            // Beyond the third stop it is only dotted in.
            for (int dash = 0; dash < (leg < 2 ? 1 : 5); dash++)
            {
                (float begin, float end) = leg < 2 ? (0, 1) : (dash / 5f, (dash + 0.55f) / 5);
                site.Main.Beam(whittler.Paint(new Color(0.7f, 0.26f, 0.24f)), from.Lerp(to, begin), from.Lerp(to, end), 0.014f, 0.003f, Vector3.Back, 0, 0, Hidden.Back);
            }
        }

        foreach (Vector2 stop in stops)
        {
            site.Main.Turned(whittler.Paint(ink), new Vector3(stop.X, stop.Y, 0.013f), [new(0.02f, 0), new(0.02f, 0.002f), new(0, 0.002f)], 10, new Basis(Vector3.Right, MathF.PI * 0.5f));
            site.Fine.Turned(whittler.Paint(paper, 0.1f), new Vector3(stop.X, stop.Y, 0.0155f), [new(0.011f, 0), new(0, 0.0005f)], 9, new Basis(Vector3.Right, MathF.PI * 0.5f));
        }

        glazier.Write(site.In(new Vector3(0.26f, 0.32f, 0.011f)), "THE LINE", 0.09f, 0.6f, new Color(0.88f, 0.79f, 0.58f));
        glazier.Write(site.In(new Vector3(-0.2f, -0.3f, 0.011f)), "LULLMERE", 0.06f, 0.36f, new Color(0.88f, 0.79f, 0.58f));

        void Blot(Vector2 middle, Vector2 reach, Color tint, float forth)
            => site.Main.Sheet(whittler.Paint(tint), 16, 1, (u, v) =>
            {
                float turn = u * MathF.Tau;
                float stray = 1 + (0.16f * MathF.Sin((turn * 3) + middle.X)) + (0.08f * MathF.Sin(turn * 5));
                return new Vector3(middle.X + (MathF.Sin(turn) * reach.X * v * stray), middle.Y + (MathF.Cos(turn) * reach.Y * v * stray), forth);
            }, Vector3.Back);
    }

    private void Coats(Site site, Random random)
    {
        Brush wood = whittler.Paint(walnut) with { Coating = Coating.Wood };
        site.Main.Slab(wood, new Vector3(0, 0.36f, 0.014f), new Vector3(0.54f, 0.055f, 0.016f), 0.01f, hidden: Hidden.Back);
        Color[] cloths = [new(0.36f, 0.44f, 0.54f), new(0.62f, 0.36f, 0.3f), new(0.5f, 0.5f, 0.38f)];

        for (int peg = 0; peg < 5; peg++)
        {
            float x = (peg - 2) * 0.23f;
            site.Fine.Rod(whittler.Paint(colors.Brass, 0.06f), [new(x, 0.36f, 0.02f), new(x, 0.35f, 0.08f), new(x, 0.39f, 0.1f)], _ => 0.01f, 6);

            if (peg is 0 or 2 or 3)
            {
                // A coat hangs by its collar and falls in folds.
                Color dye = cloths[peg % 3];
                float tall = 0.72f + (random.NextSingle() * 0.12f);
                site.Main.Sheet(new Brush(Coating.Canvas, dye), 10, 6, (u, v) =>
                {
                    float wide = 0.045f + (0.12f * MathF.Pow(v, 0.45f)) + (0.03f * v);
                    float around = ((u * 2) - 1) * 1.45f;
                    return new Vector3(x + (MathF.Sin(around) * wide), 0.37f - (v * tall), 0.02f + (MathF.Cos(around) * (0.035f + (0.06f * MathF.Sqrt(v)))) + (0.012f * v * MathF.Sin(u * 19)));
                }, Vector3.Back, null, (u, v) => (0.12f * MathF.Sin(u * 19) * v) - (0.12f * MathF.Pow(MathF.Abs((u * 2) - 1), 3)), false, null, (_, v) => -0.001f - (0.006f * v * v));

                foreach (int side in new[] { -1, 1 })
                {
                    // An empty sleeve on each side.
                    site.Main.Rod(new Brush(Coating.Canvas, dye.Darkened(0.06f)), [new(x + (side * 0.05f), 0.33f, 0.05f), new(x + (side * 0.105f), 0.26f, 0.06f), new(x + (side * 0.125f), 0.05f, 0.075f), new(x + (side * 0.12f), -0.12f, 0.085f)], share => 0.04f - (0.008f * share), 8);
                }

                site.Fine.Sheet(new Brush(Coating.Canvas, dye.Darkened(0.2f)), 4, 1, (u, v) => new Vector3(x + ((u - 0.5f) * 0.13f), 0.375f - (v * 0.07f) - (0.02f * MathF.Sin(u * MathF.PI)), 0.075f + (0.02f * MathF.Sin(u * MathF.PI))), Vector3.Back, null, null, true);
            }
            else
            {
                Color felt = peg == 1 ? new Color(0.44f, 0.38f, 0.36f) : new Color(0.84f, 0.72f, 0.48f);
                Site hat = site.In(new Transform3D(new Basis(Vector3.Right, 1.25f), new Vector3(x, 0.33f, 0.055f)));
                hat.Main.Turned(whittler.Paint(felt), Vector3.Zero, [new(0.14f, 0.002f), new(0.145f, 0.01f), new(0.085f, 0.018f), new(0.08f, 0.09f), new(0.055f, 0.11f), new(0, 0.1f)], 14);
                hat.Fine.Turned(whittler.Paint(whittler.Dyes[peg]), Vector3.Zero, [new(0.087f, 0.02f), new(0.086f, 0.045f)], 14);
            }
        }
    }

    private void Sconce(Site site)
    {
        Brush brass = whittler.Paint(colors.Brass, 0.06f);
        site.Main.Turned(brass, new Vector3(0, -0.1f, 0), [new(0.055f, 0), new(0.05f, 0.012f), new(0.02f, 0.022f), new(0, 0.024f)], 12, new Basis(Vector3.Right, MathF.PI * 0.5f));
        site.Main.Rod(brass, [new(0, -0.1f, 0.01f), new(0, -0.15f, 0.07f), new(0, -0.1f, 0.13f), new(0, -0.06f, 0.13f)], _ => 0.011f, 7);
        site.Main.Turned(brass, new Vector3(0, -0.07f, 0.13f), [new(0.02f, 0), new(0.05f, 0.015f), new(0.045f, 0.03f), new(0.02f, 0.035f)], 11);
        site.Main.Turned(new Brush(Coating.Plain, new Color(1, 0.84f, 0.6f), 0.95f, 0.14f), new Vector3(0, -0.04f, 0.13f), [new(0.035f, 0), new(0.07f, 0.05f), new(0.075f, 0.11f), new(0.052f, 0.17f), new(0.058f, 0.2f)], 13);
        site.Main.Turned(new Brush(Coating.Plain, new Color(1, 0.94f, 0.8f), 1.2f, 0.2f), new Vector3(0, -0.04f, 0.13f), [new(0.054f, 0.18f), new(0, 0.182f)], 11);
    }

    private void Barometer(Site site)
    {
        Brush wood = whittler.Paint(walnut.Lightened(0.08f), 0.03f) with { Coating = Coating.Wood };
        Brush brass = whittler.Paint(colors.Brass, 0.08f);
        site.Main.Slab(wood, new Vector3(0, 0.16f, 0.018f), new Vector3(0.05f, 0.24f, 0.018f), 0.012f, hidden: Hidden.Back);
        Site dial = site.In(new Transform3D(new Basis(Vector3.Right, MathF.PI * 0.5f), new Vector3(0, -0.2f, 0)));
        dial.Main.Turned(wood, Vector3.Zero, [new(0.135f, 0), new(0.13f, 0.034f), new(0.105f, 0.04f)], 20);
        dial.Main.Turned(brass, Vector3.Zero, [new(0.108f, 0.038f), new(0.104f, 0.048f), new(0.096f, 0.046f)], 20);
        dial.Main.Turned(whittler.Paint(new Color(0.95f, 0.92f, 0.82f), 0.1f), Vector3.Zero, [new(0.1f, 0.042f), new(0, 0.0425f)], 20);
        dial.Fine.Slab(whittler.Paint(ink), new Basis(Vector3.Up, 2.2f) * new Vector3(0, 0.045f, 0.028f), new Vector3(0.0035f, 0.001f, 0.055f), 0, new Basis(Vector3.Up, 2.2f));

        for (int mark = 0; mark < 9; mark++)
        {
            Basis turn = new(Vector3.Up, 0.6f + (mark * 0.63f));
            dial.Fine.Slab(whittler.Paint(ink), turn * new Vector3(0, 0.0435f, 0.083f), new Vector3(0.0025f, 0.0005f, 0.008f), 0, turn);
        }

        site.Fine.Rod(whittler.Paint(new Color(0.76f, 0.3f, 0.26f)), [new(0, 0, 0.04f), new(0, 0.22f, 0.04f)], _ => 0.005f, 5);
        site.Fine.Slab(whittler.Paint(paper, 0.1f), new Vector3(0, 0.17f, 0.037f), new Vector3(0.024f, 0.16f, 0.002f), 0);
        site.Fine.Turned(brass, new Vector3(0, 0.4f, 0.02f), [new(0.03f, -0.006f), new(0.014f, 0.01f), new(0.02f, 0.03f), new(0, 0.05f)], 8);
    }

    private void Plates(Site site, float wide, Random random)
    {
        Brush wood = whittler.Paint(walnut.Lightened(0.06f)) with { Coating = Coating.Wood };
        site.Main.Slab(wood, new Vector3(0, -0.17f, 0.06f), new Vector3(wide * 0.5f, 0.014f, 0.06f), 0.008f);
        site.Fine.Slab(wood.Lit(0.06f), new Vector3(0, -0.145f, 0.112f), new Vector3(wide * 0.5f, 0.012f, 0.006f), 0);
        int count = Math.Max((int)(wide / 0.29f), 1);

        for (int plate = 0; plate < count; plate++)
        {
            float x = (((plate + 0.5f) / count) - 0.5f) * wide;
            float round = 0.125f - (plate % 2 * 0.02f);
            Site here = site.In(new Transform3D(new Basis(Vector3.Right, (MathF.PI * 0.5f) - 0.2f), new Vector3(x, -0.155f + round, 0.045f)));
            Color rim = whittler.Dyes[random.Next(7)].Lightened(0.05f);
            here.Main.Turned(whittler.Paint(new Color(0.94f, 0.92f, 0.85f), 0.08f), Vector3.Zero, [new(0, -0.006f), new(round * 0.6f, -0.004f), new(round, 0.012f), new(round * 0.7f, 0.006f), new(0, 0.003f)], 16);
            here.Fine.Turned(whittler.Paint(rim, 0.04f), new Vector3(0, 0.0015f, 0), [new(round * 0.95f, 0.0125f), new(round * 0.8f, 0.0085f)], 16);
            here.Fine.Turned(whittler.Paint(rim, 0.04f), new Vector3(0, 0.0015f, 0), [new(round * 0.26f, 0.0045f), new(0, 0.0035f)], 8);
        }
    }

    // A few small pictures hung together, or one large one: the mere, somebody who sat for it, a boat, a bird.
    private void Prints(Site site, int variant, Random random)
    {
        (Vector2 Middle, Vector2 Half, int View)[] pictures = (variant % 3) switch
        {
            0 => [(Vector2.Zero, new(0.32f, 0.23f), 0)],
            1 => [(new(-0.19f, 0.05f), new(0.13f, 0.17f), 1), (new(0.17f, 0.1f), new(0.13f, 0.1f), 2), (new(0.17f, -0.17f), new(0.1f, 0.08f), 3)],
            _ => [(new(-0.2f, 0), new(0.13f, 0.18f), 3), (new(0.18f, 0), new(0.15f, 0.2f), 1)]
        };

        foreach ((Vector2 middle, Vector2 half, int view) in pictures)
        {
            Site here = site.In(new Transform3D(new Basis(Vector3.Back, (random.NextSingle() - 0.5f) * 0.05f), new Vector3(middle.X, middle.Y, 0)));
            Frame(here, half, 0.03f, view % 2 == 0 ? walnut : new Color(0.72f, 0.56f, 0.32f));
            Fill(here, Vector2.Zero, half, 0.01f, paper, 0.08f);
            Vector2 inner = half * 0.84f;

            switch (view)
            {
                case 1:
                    Fill(here, Vector2.Zero, inner, 0.012f, new Color(0.5f, 0.52f, 0.46f), 0, 0.15f);
                    Oval(here, new Vector2(0, inner.Y * -0.72f), new Vector2(inner.X * 0.74f, inner.Y * 0.62f), whittler.Dyes[random.Next(7)].Darkened(0.2f), 0.0135f, inner.Y);
                    Oval(here, new Vector2(0, inner.Y * 0.2f), new Vector2(inner.X * 0.4f, inner.Y * 0.42f), new Color(0.88f, 0.7f, 0.56f), 0.0145f, inner.Y);
                    Oval(here, new Vector2(0, inner.Y * 0.5f), new Vector2(inner.X * 0.44f, inner.Y * 0.24f), new Color(0.4f, 0.3f, 0.26f), 0.0155f, inner.Y);
                    break;

                case 3:
                    Fill(here, Vector2.Zero, inner, 0.012f, new Color(0.88f, 0.84f, 0.7f), 0.05f);
                    Oval(here, new Vector2(0, -inner.Y * 0.05f), new Vector2(inner.X * 0.36f, inner.Y * 0.3f), new Color(0.44f, 0.56f, 0.62f), 0.0135f, inner.Y);
                    Oval(here, new Vector2(inner.X * 0.26f, inner.Y * 0.28f), new Vector2(inner.X * 0.18f, inner.Y * 0.16f), new Color(0.36f, 0.46f, 0.54f), 0.0145f, inner.Y);
                    here.Main.Beam(whittler.Paint(ink), new Vector3(-inner.X * 0.8f, -inner.Y * 0.4f, 0.0135f), new Vector3(inner.X * 0.8f, -inner.Y * 0.5f, 0.0135f), 0.008f, 0.002f, Vector3.Back, 0, 0, Hidden.Back);
                    break;

                default:
                    Fill(here, new Vector2(0, inner.Y * 0.3f), new Vector2(inner.X, inner.Y * 0.7f), 0.012f, new Color(0.72f, 0.82f, 0.84f), 0.05f, -0.2f);
                    Fill(here, new Vector2(0, -inner.Y * 0.7f), new Vector2(inner.X, inner.Y * 0.3f), 0.0125f, new Color(0.4f, 0.56f, 0.6f), 0, -0.1f);
                    here.Main.Sheet(whittler.Paint(new Color(0.56f, 0.58f, 0.46f)), 9, 1, (u, v) => new Vector3(((u * 2) - 1) * inner.X, (-inner.Y * 0.4f) + (v * inner.Y * (0.3f + (0.18f * MathF.Sin((u * 5) + view)))), 0.0135f), Vector3.Back);
                    here.Main.Plate(whittler.Paint(paper, 0.14f), new Vector3(0, 0, 0.0145f), new Vector3(inner.X * 0.03f, 0, 0.0145f), new Vector3(inner.X * 0.2f, -inner.Y * 0.6f, 0.0145f), new Vector3(0, -inner.Y * 0.6f, 0.0145f), Vector3.Back);
                    Oval(here, new Vector2(inner.X * 0.05f, -inner.Y * 0.68f), new Vector2(inner.X * 0.2f, inner.Y * 0.07f), new Color(0.6f, 0.34f, 0.28f), 0.0148f, inner.Y);
                    break;
            }
        }
    }

    // An oval that ends where the picture does.
    private void Oval(Site site, Vector2 middle, Vector2 half, Color tint, float forth, float end)
        => site.Main.Sheet(whittler.Paint(tint), 12, 1, (u, v) =>
        {
            float turn = u * MathF.Tau;
            return new Vector3(middle.X + (MathF.Sin(turn) * half.X * v), Math.Clamp(middle.Y + (MathF.Cos(turn) * half.Y * v), -end, end), forth);
        }, Vector3.Back);

    private void Utensils(Site site, float wide, Random random)
    {
        Brush iron = whittler.Paint(colors.Iron, 0.05f);
        Brush wood = whittler.Wood(random, new Color(0.74f, 0.56f, 0.38f));
        site.Main.Rod(iron, [new(-wide * 0.5f, 0.2f, 0.05f), new(wide * 0.5f, 0.2f, 0.05f)], _ => 0.009f, 6);

        foreach (int side in new[] { -1, 1 })
        {
            site.Fine.Rod(iron, [new(side * wide * 0.44f, 0.2f, 0), new(side * wide * 0.44f, 0.2f, 0.05f)], _ => 0.009f, 5);
        }

        int count = Math.Max((int)(wide / 0.16f), 2);

        for (int tool = 0; tool < count; tool++)
        {
            float x = (((tool + 0.5f) / count) - 0.5f) * wide * 0.92f;
            site.Fine.Rod(iron, [new(x, 0.21f, 0.05f), new(x, 0.17f, 0.06f), new(x, 0.15f, 0.05f)], _ => 0.005f, 4);

            switch (tool % 5)
            {
                case 0:
                    site.Main.Rod(iron, [new(x, 0.16f, 0.05f), new(x, -0.12f, 0.045f)], _ => 0.008f, 5);
                    site.Main.Lump(iron, new Vector3(x, -0.15f, 0.06f), new Vector3(0.045f, 0.04f, 0.035f), 0, 1, 9);
                    break;

                case 1:
                    site.Main.Rod(wood, [new(x, 0.16f, 0.05f), new(x, -0.02f, 0.045f)], _ => 0.012f, 6);

                    for (int wire = 0; wire < 4; wire++)
                    {
                        float turn = wire * MathF.PI / 4;
                        Vector3 way = new(MathF.Sin(turn) * 0.035f, 0, MathF.Cos(turn) * 0.035f);
                        site.Fine.Rod(whittler.Paint(new Color(0.7f, 0.7f, 0.72f), 0.08f), [new(x, -0.02f, 0.045f), new Vector3(x, -0.13f, 0.045f) + way, new(x, -0.19f, 0.045f), new Vector3(x, -0.13f, 0.045f) - way, new(x, -0.02f, 0.045f)], _ => 0.003f, 4, false);
                    }

                    break;

                case 2:
                    site.Main.Rod(wood, [new(x, 0.16f, 0.045f), new(x, 0.02f, 0.045f)], _ => 0.013f, 6);
                    site.Main.Slab(wood, new Vector3(x, -0.08f, 0.045f), new Vector3(0.04f, 0.1f, 0.008f), 0);
                    break;

                case 3:
                    site.Main.Turned(whittler.Paint(new Color(0.72f, 0.66f, 0.56f), 0.05f), new Vector3(x, 0.03f, 0.02f), [new(0.075f, 0), new(0.08f, 0.045f), new(0.07f, 0.045f), new(0.068f, 0.01f), new(0, 0.008f)], 13, new Basis(Vector3.Right, MathF.PI * 0.5f));
                    break;

                default:
                    site.Main.Rod(wood, [new(x, 0.16f, 0.045f), new(x, -0.1f, 0.045f)], _ => 0.01f, 6);
                    site.Main.Lump(wood, new Vector3(x, -0.14f, 0.05f), new Vector3(0.032f, 0.05f, 0.012f), 0, 1, 9);
                    break;
            }
        }
    }

    private void Placard(Site site, string text, float wide)
    {
        float tall = MathF.Min(0.17f, wide * 0.92f / (text.Length * 0.7f));
        site.Main.Slab(whittler.Paint(walnut) with { Coating = Coating.Wood }, new Vector3(0, 0, 0.012f), new Vector3(wide * 0.5f, (tall * 0.5f) + 0.035f, 0.016f), 0.01f, hidden: Hidden.Back);
        glazier.Write(site.In(new Vector3(0, 0, 0.0295f)), text, tall, wide - 0.05f, new Color(0.9f, 0.83f, 0.64f));
        site.Fine.Rod(whittler.Paint(whittler.Rope), [new(-wide * 0.36f, (tall * 0.5f) + 0.03f, 0.012f), new(0, (tall * 0.5f) + 0.13f, 0.006f), new(wide * 0.36f, (tall * 0.5f) + 0.03f, 0.012f)], _ => 0.005f, 5, false);
    }

    private void Quilt(Site site, Random random)
    {
        (int columns, int rows) = (8, 6);
        site.Main.Rod(whittler.Wood(random, new Color(0.7f, 0.52f, 0.36f)), [new(-0.76f, 0.51f, 0.04f), new(0.76f, 0.51f, 0.04f)], _ => 0.015f, 7);

        for (int patch = 0; patch < columns * rows; patch++)
        {
            (int column, int row) = (patch % columns, patch / columns);
            Color dye = (column + row) % 2 == 0 ? new Color(0.92f, 0.86f, 0.72f) : whittler.Dyes[((column * 3) + (row * 5)) % 7].Lightened(0.08f);
            site.Main.Sheet(new Brush(Coating.Canvas, dye), 2, 2, (u, v) =>
            {
                float x = ((column + u) / columns * 1.44f) - 0.72f;
                float y = 0.5f - ((row + v) / rows * 1.02f);
                return new Vector3(x, y, 0.03f + (0.016f * MathF.Sin(x * 9) * (0.5f - y)) + (0.006f * MathF.Sin(u * MathF.PI) * MathF.Sin(v * MathF.PI)));
            }, Vector3.Back, null, (u, v) => (0.12f * MathF.Sin(u * MathF.PI) * MathF.Sin(v * MathF.PI)) - 0.08f);
        }
    }

    private void Mugs(Site site, float wide, Random random)
    {
        Brush wood = whittler.Paint(walnut.Lightened(0.06f)) with { Coating = Coating.Wood };
        site.Main.Slab(wood, new Vector3(0, 0.1f, 0.014f), new Vector3(wide * 0.5f, 0.04f, 0.016f), 0.009f, hidden: Hidden.Back);
        int count = Math.Max((int)(wide / 0.15f), 2);

        for (int mug = 0; mug < count; mug++)
        {
            float x = (((mug + 0.5f) / count) - 0.5f) * wide * 0.94f;
            site.Fine.Rod(whittler.Paint(colors.Brass, 0.08f), [new(x, 0.09f, 0.02f), new(x, 0.08f, 0.07f), new(x, 0.1f, 0.08f)], _ => 0.005f, 5);
            site.Main.Turned(whittler.Paint(whittler.Dyes[random.Next(7)].Lightened(0.15f), 0.05f), new Vector3(x, -0.05f, 0.075f), [new(0, 0), new(0.036f, 0), new(0.04f, 0.085f), new(0.033f, 0.085f), new(0, 0.03f)], 11, new Basis(Vector3.Back, 0.35f));
            site.Fine.Rod(whittler.Paint(whittler.Dyes[mug % 7].Lightened(0.15f)), [new(x + 0.01f, 0.03f, 0.075f), new(x + 0.02f, 0.075f, 0.075f), new(x - 0.02f, 0.075f, 0.075f)], _ => 0.006f, 5);
        }
    }
}
