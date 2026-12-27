namespace Markwardt.LingeringSky;

/// <summary>Knows how the things are made that somebody needs for what they do, or has because of it: kettles, hives, looms, buoys, organ pipes.</summary>
internal sealed class TradeBook
{
    private readonly PlaceColors colors = new();
    private readonly Whittler whittler = new();
    private readonly ShowBook shows = new();
    private readonly Glazier glazier = new();
    private readonly Color copper = new(0.74f, 0.5f, 0.38f);
    private readonly Color cream = new(0.94f, 0.9f, 0.79f);

    /// <summary>Builds something in its own frame.</summary>
    /// <param name="site">The frame of the thing.</param>
    /// <param name="fixture">The thing.</param>
    /// <param name="random">What chance is taken from.</param>
    /// <returns>Whether it knows how.</returns>
    public bool Build(Site site, Fixture fixture, Random random)
    {
        float size = fixture.Size;
        int variant = fixture.Variant;
        Brush wood = whittler.Wood(random);
        Brush dark = whittler.Wood(random, colors.Beam);
        Brush iron = whittler.Paint(colors.Iron, 0.05f);
        Brush brass = whittler.Paint(colors.Brass, 0.06f);

        switch (fixture.Kind)
        {
            case FixtureKind.TarPot:
                site.Main.Turned(whittler.Paint(new Color(0.2f, 0.19f, 0.22f)), new Vector3(0, 0.18f, 0), [new(0.05f, 0), new(0.2f, 0.06f), new(0.25f, 0.22f), new(0.2f, 0.38f), new(0.23f, 0.42f), new(0.18f, 0.42f), new(0, 0.36f)], 11);

                for (int leg = 0; leg < 3; leg++)
                {
                    float turn = leg * MathF.Tau / 3;
                    site.Main.Rod(iron, [new(MathF.Sin(turn) * 0.17f, 0.3f, MathF.Cos(turn) * 0.17f), new(MathF.Sin(turn) * 0.28f, 0, MathF.Cos(turn) * 0.28f)], _ => 0.02f, 5);
                }

                site.Main.Rod(wood, [new(0.05f, 0.5f, 0), new(0.22f, 0.98f, 0.08f)], _ => 0.018f, 5);
                site.Main.Lump(whittler.Paint(new Color(0.95f, 0.5f, 0.24f), 0.1f) with { Trait = 3.4f }, new Vector3(0, 0.03f, 0), new Vector3(0.12f, 0.05f, 0.12f), 0.2f, 3, 6);
                return true;

            case FixtureKind.BasketStack:
                for (float high = 0; high < size - 0.1f; high += 0.21f)
                {
                    float round = 0.36f - (high * 0.05f) - (random.NextSingle() * 0.03f);
                    whittler.Basket(site.In(new Vector3((random.NextSingle() - 0.5f) * 0.07f, high, (random.NextSingle() - 0.5f) * 0.07f), random.NextSingle() * 3), Vector3.Zero, round, 0.26f, random, high > size - 0.36f && variant > 0 ? cream : null);
                }

                return true;

            case FixtureKind.Stand:
                site.Main.Turned(variant == 0 ? whittler.Paint(new Color(0.46f, 0.56f, 0.62f)) : new Brush(Coating.Boards, colors.Walk), Vector3.Zero, [new(0.15f, 0), new(0.18f, 0.5f), new(0.15f, 0.5f), new(0.14f, 0.1f)], 10, null, [-0.2f, 0.1f, 0.1f, -0.5f]);

                for (int stick = 0; stick < (variant == 0 ? 3 : 7); stick++)
                {
                    float turn = stick * 2.4f;
                    Vector3 foot = new(MathF.Sin(turn) * 0.06f, 0.05f, MathF.Cos(turn) * 0.06f);
                    Vector3 head = new(MathF.Sin(turn) * 0.17f, 0.9f + (random.NextSingle() * 0.1f), MathF.Cos(turn) * 0.17f);

                    if (variant == 0)
                    {
                        Color cloth = whittler.Dyes[(stick * 2) % 7];
                        site.Main.Rod(new Brush(Coating.Canvas, cloth), [foot, foot.Lerp(head, 0.5f), foot.Lerp(head, 0.8f)], share => share < 0.2f ? 0.015f : 0.05f - (share * 0.025f), 6);
                    }

                    site.Main.Rod(whittler.Wood(random, stick % 2 == 0 ? colors.Beam : null), [foot, head, head + new Vector3(0.03f, 0.07f, 0), head + new Vector3(0.1f, 0.06f, 0)], _ => 0.014f, 5);
                }

                return true;

            case FixtureKind.OilCans:
                foreach ((float x, float z, float tall, Color tint) in new[] { (-0.26f, 0f, 0.42f, new Color(0.36f, 0.48f, 0.46f)), (0.02f, 0.06f, 0.34f, new Color(0.74f, 0.42f, 0.28f)), (0.28f, -0.04f, 0.3f, colors.Brass) })
                {
                    Vector3 foot = new(x, 0, z);
                    site.Main.Turned(whittler.Paint(tint, 0.05f), foot, [new(0.12f, 0), new(0.12f, tall * 0.66f), new(0.03f, tall * 0.86f), new(0.03f, tall), new(0, tall)], 9);
                    site.Main.Rod(whittler.Paint(tint), [foot + new Vector3(0.09f, tall * 0.5f, 0), foot + new Vector3(0.24f, tall * 1.05f, 0)], share => 0.02f - (share * 0.012f), 5);
                    site.Fine.Rod(iron, [foot + new Vector3(-0.1f, tall * 0.62f, 0), foot + new Vector3(-0.06f, tall * 1.14f, 0), foot + new Vector3(0.02f, tall, 0)], _ => 0.009f, 4);
                }

                return true;

            case FixtureKind.Sacks:
                Color sack = variant switch { 1 => new Color(0.86f, 0.82f, 0.74f), 2 => new Color(0.62f, 0.5f, 0.38f), _ => new Color(0.84f, 0.74f, 0.56f) };

                foreach ((float x, float y, float z, float lean) in new[] { (-0.3f, 0.26f, 0f, 0.1f), (0.02f, 0.26f, 0.12f, -0.08f), (0.32f, 0.25f, -0.04f, -0.16f), (-0.1f, 0.56f, 0.02f, 1.4f) })
                {
                    Basis turn = new(Vector3.Back, lean);
                    site.Main.Lump(new Brush(Coating.Canvas, sack).Varied(random), new Vector3(x, y, z), new Vector3(0.2f, 0.29f, 0.17f), 0.07f, random.Next(99), 9, 0.1f, turn);
                    site.Main.Turned(new Brush(Coating.Canvas, sack.Darkened(0.08f)), new Vector3(x, y, z) + (turn * new Vector3(0, 0.25f, 0)), [new(0.05f, 0), new(0.1f, 0.09f), new(0, 0.06f)], 7, turn);
                }

                return true;

            case FixtureKind.BreadRack:
                foreach (int side in new[] { -1, 1 })
                {
                    site.Main.Slab(wood, new Vector3(side * 0.46f, 0.74f, 0), new Vector3(0.022f, 0.74f, 0.22f), 0.01f);
                }

                for (int shelf = 0; shelf < 4; shelf++)
                {
                    float y = 0.22f + (shelf * 0.36f);
                    site.Main.Slab(wood, new Vector3(0, y, 0), new Vector3(0.45f, 0.014f, 0.21f), 0, new Basis(Vector3.Right, 0.12f));

                    for (int loaf = 0; loaf < (shelf == 3 ? 2 : 4); loaf++)
                    {
                        site.Main.Lump(whittler.Paint(new Color(0.84f, 0.57f, 0.3f), 0.05f).Varied(random), new Vector3((loaf - 1.5f) * 0.21f, y + 0.07f, 0.02f), new Vector3(0.095f, 0.065f, 0.15f), 0.05f, loaf + shelf, 8);
                    }
                }

                return true;

            case FixtureKind.PostBox:
                Brush red = whittler.Paint(new Color(0.78f, 0.27f, 0.24f), 0.04f);
                site.Main.Turned(red, Vector3.Zero, [new(0.27f, -0.1f), new(0.27f, 0.08f), new(0.23f, 0.12f), new(0.23f, 1.06f), new(0.28f, 1.1f), new(0.28f, 1.15f), new(0.2f, 1.27f), new(0.05f, 1.33f), new(0, 1.33f)], 14, null, [-0.3f, -0.1f, 0, 0.05f, 0.1f, 0.1f, 0.14f, 0.18f, 0.18f]);
                site.Main.Slab(whittler.Paint(new Color(0.18f, 0.12f, 0.13f)), new Vector3(0, 0.94f, 0.222f), new Vector3(0.12f, 0.018f, 0.02f), 0);
                glazier.Figure(site, new Vector3(0, 0.68f, 0.245f), 12, 0.1f, Colors.White);
                site.Fine.Slab(brass, new Vector3(0, 0.36f, 0.225f), new Vector3(0.13f, 0.17f, 0.012f), 0.008f);
                return true;

            case FixtureKind.RopeStack:
                for (int coil = 0; coil < 3; coil++)
                {
                    float round = 0.41f - (coil * 0.055f);
                    whittler.Coil(site, new Vector3((random.NextSingle() - 0.5f) * 0.05f, 0.03f + (coil * 0.2f), 0), round, 4, false, coil == 1 ? new Color(0.62f, 0.5f, 0.36f) : null);
                    whittler.Coil(site, new Vector3(0, 0.04f + (coil * 0.2f), 0), round * 0.72f, 3, false, coil == 1 ? new Color(0.62f, 0.5f, 0.36f) : null);
                }

                return true;

            case FixtureKind.SlateStack:
                (Coating coating, Color stack) = colors.Roofs[variant % colors.Roofs.Count];

                for (int slate = 0; slate < 9; slate++)
                {
                    site.Main.Slab(new Brush(Coating.Plain, stack).Varied(random, 0.12f), new Vector3((random.NextSingle() - 0.5f) * 0.06f, 0.03f + (slate * 0.056f), (random.NextSingle() - 0.5f) * 0.05f), new Vector3(0.33f, 0.024f, 0.21f), coating == Coating.Tiles ? 0.018f : 0.006f, new Basis(Vector3.Up, (random.NextSingle() - 0.5f) * 0.14f), 0.006f, random.Next(999));
                }

                return true;

            case FixtureKind.StoneBlocks:
                Brush stone = new(Coating.Stone, colors.Stone, 0, 0.04f);
                site.Main.Slab(stone.Varied(random), new Vector3(-0.36f, 0.24f, 0), new Vector3(0.36f, 0.24f, 0.38f), 0.035f, new Basis(Vector3.Up, 0.05f), 0.02f, 3);
                site.Main.Slab(stone.Varied(random), new Vector3(0.42f, 0.22f, 0.03f), new Vector3(0.3f, 0.22f, 0.36f), 0.035f, new Basis(Vector3.Up, -0.08f), 0.02f, 4);
                site.Main.Slab(stone.Varied(random), new Vector3(-0.2f, 0.69f, 0), new Vector3(0.36f, 0.21f, 0.31f), 0.05f, new Basis(Vector3.Up, 0.16f), 0.02f, 5);
                site.Main.Rod(wood, [new(0.2f, 0.94f, 0.1f), new(0.44f, 0.5f, 0.24f)], _ => 0.024f, 5);
                site.Main.Turned(wood, new Vector3(0.18f, 0.97f, 0.09f), [new(0, -0.1f), new(0.08f, -0.1f), new(0.08f, 0.1f), new(0, 0.1f)], 8, new Basis(Vector3.Right, 1.2f));
                site.Main.Rod(iron, [new(-0.34f, 0.91f, 0.12f), new(-0.08f, 0.92f, 0.18f)], _ => 0.014f, 5);
                return true;

            case FixtureKind.Lion:
                Lion(site, random);
                return true;

            case FixtureKind.HenHouse:
                HenHouse(site, wood, random);
                return true;

            case FixtureKind.SmokeRack:
                foreach (int side in new[] { -1, 1 })
                {
                    site.Main.Rod(dark, [new(side * 0.86f, -0.2f, 0.22f), new(side * 0.86f, 1.62f, -0.02f)], _ => 0.035f, 6);
                    site.Main.Rod(dark, [new(side * 0.86f, -0.2f, -0.22f), new(side * 0.86f, 1.62f, 0.02f)], _ => 0.035f, 6);
                }

                for (int row = 0; row < 3; row++)
                {
                    float y = 1.52f - (row * 0.44f);
                    site.Main.Rod(wood, [new(-0.95f, y, 0), new(0.95f, y, 0)], _ => 0.022f, 5);

                    for (int fish = 0; fish < 8; fish++)
                    {
                        whittler.Fish(site, new Vector3((fish - 3.5f) * 0.22f, y - 0.01f, 0), 0.32f + (random.NextSingle() * 0.07f), new Color(0.66f, 0.6f, 0.5f).Lerp(new Color(0.76f, 0.48f, 0.26f), (row * 0.3f) + (random.NextSingle() * 0.3f)));
                    }
                }

                return true;

            case FixtureKind.Mast:
                site.Main.Rod(wood, [new(0, -0.6f, 0), new(0, 3.4f, 0), new(0.04f, 6.3f, 0)], share => 0.085f - (share * 0.045f), 8);
                site.Main.Rod(wood, [new(-0.8f, 4.3f, 0.02f), new(0.8f, 4.36f, 0.02f)], share => 0.035f, 6);
                site.Main.Lump(brass, new Vector3(0.04f, 6.36f, 0), Vector3.One * 0.075f, 0, 1, 7);
                site.Main.Turned(new Brush(Coating.Stone, colors.Stone), Vector3.Zero, [new(0.3f, -0.1f), new(0.26f, 0.12f), new(0.1f, 0.16f)], 9);

                foreach (int side in new[] { -1, 1 })
                {
                    site.Main.Rod(whittler.Paint(whittler.Rope), [new(side * 0.78f, 4.3f, 0.02f), new(side * 0.1f, 0.9f, 0.04f)], _ => 0.009f, 3, false);
                    site.Main.Rod(whittler.Paint(whittler.Rope), [new(side * 0.78f, 4.34f, 0.02f), new(0.03f, 5.9f, 0)], _ => 0.009f, 3, false);
                }

                // Gray for mist.
                site.Main.Sheet(new Brush(Coating.Canvas, new Color(0.7f, 0.74f, 0.76f)), 8, 3, (u, v) => new Vector3(0.05f + (u * 1.15f), 6.1f - (v * 0.7f) - (u * 0.12f), 0.1f * u * MathF.Sin(u * 7)), Vector3.Back, null, (u, _) => 0.12f * MathF.Sin(u * 7), true, (_, v) => MathF.Abs(v - 0.5f) < 0.2f ? new Color(0.95f, 0.93f, 0.88f) : new Color(0.62f, 0.68f, 0.73f), (u, _) => -0.002f - (0.16f * u));
                return true;

            case FixtureKind.Sheaves:
                for (int sheaf = 0; sheaf < 4; sheaf++)
                {
                    float turn = (sheaf * MathF.Tau / 4) + 0.4f;
                    Vector3 foot = new(MathF.Sin(turn) * 0.3f, 0, MathF.Cos(turn) * 0.3f);
                    site.Main.Rod(new Brush(Coating.Thatch, new Color(0.78f, 0.68f, 0.42f)).Varied(random), [foot, (foot * 0.5f) + new Vector3(0, 0.78f, 0), (foot * 0.62f) + new Vector3(0, 1.36f, 0)], share => share is > 0.4f and < 0.7f ? 0.1f : 0.15f, 8, true, share => (share * 0.24f) - 0.15f);
                    site.Main.Card(Spray.Reed, new Color(0.76f, 0.66f, 0.42f), (foot * 0.66f) + new Vector3(0, 1.4f, 0), new Vector3(MathF.Cos(turn), 0, -MathF.Sin(turn)) * 0.24f, new Vector3(0, 0.26f, 0), new Vector3(foot.X, 0.6f, foot.Z).Normalized(), 0.1f, 0, 0.04f);
                }

                return true;

            case FixtureKind.MusicStand:
                site.Main.Rod(iron, [new(0, 0.2f, 0), new(0, 1.02f, 0)], _ => 0.016f, 5);

                for (int leg = 0; leg < 3; leg++)
                {
                    float turn = leg * MathF.Tau / 3;
                    site.Main.Rod(iron, [new(0, 0.3f, 0), new(MathF.Sin(turn) * 0.24f, 0, MathF.Cos(turn) * 0.24f)], _ => 0.013f, 5);
                }

                site.Main.Slab(dark, new Vector3(0, 1.12f, 0), new Vector3(0.24f, 0.17f, 0.012f), 0.01f, new Basis(Vector3.Right, -0.4f));
                site.Main.Slab(whittler.Paint(cream, 0.1f), new Vector3(-0.02f, 1.13f, 0.02f), new Vector3(0.19f, 0.13f, 0.006f), 0, new Basis(Vector3.Right, -0.4f));
                return true;

            case FixtureKind.Kettle:
                Brush pan = whittler.Paint(copper, 0.08f);
                site.Main.Turned(pan, new Vector3(0, 0.08f, 0), [new(0.36f, 0), new(0.58f, 0.12f), new(0.66f, 0.4f), new(0.54f, 0.72f), new(0.34f, 0.84f), new(0.32f, 0.88f)], 16, null, [-0.7f, -0.35f, 0, 0.3f, 0.1f, -0.2f]);
                site.Main.Turned(brass, new Vector3(0, 0.08f, 0), [new(0.655f, 0.3f), new(0.675f, 0.34f), new(0.672f, 0.4f), new(0.65f, 0.43f)], 16);
                site.Main.Turned(pan.Lit(0.05f), new Vector3(0, 0.95f, 0), [new(0.36f, 0), new(0.28f, 0.08f), new(0.05f, 0.14f), new(0.08f, 0.22f), new(0, 0.25f)], 13);
                site.Main.Rod(pan, [new(0.52f, 0.42f, 0), new(0.82f, 0.6f, 0), new(0.92f, 0.94f, 0)], share => 0.12f - (share * 0.06f), 8);
                site.Main.Rod(dark, [new(-0.36f, 0.86f, 0), new(-0.34f, 1.24f, 0), new(0, 1.42f, 0), new(0.34f, 1.24f, 0), new(0.36f, 0.86f, 0)], _ => 0.035f, 6);

                foreach (int side in new[] { -1, 0, 1 })
                {
                    site.Main.Lump(new Brush(Coating.Rock, new Color(0.6f, 0.56f, 0.52f)), new Vector3(side * 0.3f, 0.02f, side == 0 ? 0.32f : -0.2f), new Vector3(0.13f, 0.09f, 0.12f), 0.1f, side + 2, 7);
                }

                return true;

            case FixtureKind.CopperSheets:
                for (int sheet = 0; sheet < 4; sheet++)
                {
                    site.Main.Slab(whittler.Paint(sheet == 2 ? new Color(0.46f, 0.66f, 0.58f) : copper, 0.05f + (sheet * 0.03f)).Varied(random), new Vector3((sheet - 1.5f) * 0.12f, 0.5f - (sheet * 0.03f), -0.08f + (sheet * 0.07f)), new Vector3(0.44f - (sheet * 0.03f), 0.52f - (sheet * 0.04f), 0.008f), 0, new Basis(Vector3.Right, -0.2f) * new Basis(Vector3.Back, (random.NextSingle() - 0.5f) * 0.08f));
                }

                return true;

            case FixtureKind.Mangle:
                foreach (int side in new[] { -1, 1 })
                {
                    site.Main.Slab(iron, new Vector3(side * 0.46f, 0.6f, 0), new Vector3(0.035f, 0.58f, 0.06f), 0.016f);
                    site.Main.Slab(iron, new Vector3(side * 0.46f, 0.05f, 0), new Vector3(0.05f, 0.05f, 0.28f), 0.016f);
                }

                site.Main.Rod(wood, [new(-0.44f, 0.78f, 0), new(0.44f, 0.78f, 0)], _ => 0.09f, 10);
                site.Main.Rod(wood.Lit(0.05f), [new(-0.44f, 0.97f, 0), new(0.44f, 0.97f, 0)], _ => 0.09f, 10);
                site.Main.Slab(wood, new Vector3(0, 0.66f, 0.22f), new Vector3(0.42f, 0.02f, 0.18f), 0.01f, new Basis(Vector3.Right, 0.2f));
                whittler.Wheel(site, new Vector3(0.54f, 0.88f, 0), 0.26f, 5, iron);
                site.Main.Rod(wood, [new(0.56f, 0.88f, 0.23f), new(0.68f, 0.88f, 0.23f)], _ => 0.024f, 5);
                whittler.Cloth(site.In(new Vector3(-0.05f, 0.86f, 0.1f)), new Brush(Coating.Canvas, new Color(0.62f, 0.72f, 0.76f)), 0.5f, 0.5f, 2, 0.03f);
                return true;

            case FixtureKind.SockBasket:
                whittler.Basket(site, Vector3.Zero, 0.32f, 0.34f, random, whittler.Dyes[2]);

                for (int sock = 0; sock < 7; sock++)
                {
                    float turn = sock * 0.9f;
                    Vector3 rim = new(MathF.Sin(turn) * 0.29f, 0.35f, MathF.Cos(turn) * 0.29f);
                    site.Main.Rod(new Brush(Coating.Canvas, whittler.Dyes[sock]), [rim * new Vector3(0.6f, 1, 0.6f), rim + new Vector3(0, 0.03f, 0), rim + new Vector3(MathF.Sin(turn) * 0.05f, -0.16f, MathF.Cos(turn) * 0.05f), rim + new Vector3((MathF.Sin(turn) * 0.05f) + 0.08f, -0.19f, MathF.Cos(turn) * 0.05f)], _ => 0.036f, 6);
                }

                site.Main.Rod(wood, [new(0.1f, 0.1f, -0.2f), new(0.1f, 0.86f, -0.22f)], _ => 0.018f, 5);
                site.Main.Slab(wood, new Vector3(0.1f, 0.86f, -0.2f), new Vector3(0.27f, 0.1f, 0.014f), 0.01f);
                glazier.Write(site.In(new Vector3(0.1f, 0.86f, -0.183f)), "Yours?", 0.14f, 0.5f, new Color(0.94f, 0.9f, 0.78f));
                return true;

            case FixtureKind.Vat:
                Color dye = whittler.Dyes[variant % 7];
                site.Main.Turned(new Brush(Coating.Boards, colors.Walk.Lerp(dye, 0.24f)), Vector3.Zero, [new(0.56f, 0), new(0.62f, 0.9f), new(0.56f, 0.9f), new(0.55f, 0.74f)], 15, null, [-0.3f, 0.05f, 0.12f, -0.3f]);
                site.Main.Turned(whittler.Paint(dye, 0.05f), Vector3.Zero, [new(0.56f, 0.78f), new(0, 0.79f)], 12);

                foreach (float high in new[] { 0.16f, 0.72f })
                {
                    site.Main.Turned(iron, Vector3.Zero, [new(0.572f + (high * 0.066f), high), new(0.576f + (high * 0.066f), high + 0.05f)], 15);
                }

                for (int run = 0; run < 5; run++)
                {
                    float turn = run * 1.4f;
                    Vector3 way = new(MathF.Sin(turn), 0, MathF.Cos(turn));
                    site.Main.Beam(whittler.Paint(dye), (way * 0.628f) + new Vector3(0, 0.92f, 0), (way * 0.6f) + new Vector3(0, 0.5f + (random.NextSingle() * 0.2f), 0), 0.05f, 0.012f, way, 0, 0);
                }

                site.Main.Rod(wood, [new(-0.1f, 0.6f, 0), new(0.5f, 1.3f, 0.2f)], _ => 0.026f, 6);
                return true;

            case FixtureKind.BarrelSeat:
                Barrel(site, wood, iron);
                return true;

            case FixtureKind.PotRack:
                foreach (int side in new[] { -1, 1 })
                {
                    site.Main.Slab(wood, new Vector3(side * 0.78f, 0.72f, 0), new Vector3(0.025f, 0.72f, 0.21f), 0.01f);
                }

                for (int shelf = 0; shelf < 3; shelf++)
                {
                    float y = 0.2f + (shelf * 0.46f);
                    site.Main.Slab(wood, new Vector3(0, y, 0), new Vector3(0.78f, 0.018f, 0.21f), 0.008f);

                    for (int jug = 0; jug < 6; jug++)
                    {
                        Color clay = shelf == 0 ? new Color(0.72f, 0.5f, 0.38f) : jug % 3 == 0 ? new Color(0.46f, 0.6f, 0.62f) : new Color(0.8f, 0.56f, 0.4f);
                        whittler.Jug(site, new Vector3((jug - 2.5f) * 0.25f, y + 0.02f, (random.NextSingle() - 0.5f) * 0.1f), 0.24f + (random.NextSingle() * 0.12f), clay, variant == 0 ? jug + shelf : jug * 2);
                    }
                }

                return true;

            case FixtureKind.Press:
                foreach (int side in new[] { -1, 1 })
                {
                    site.Main.Slab(dark, new Vector3(side * 0.44f, 0.82f, 0), new Vector3(0.07f, 0.84f, 0.08f), 0.02f);
                    site.Main.Slab(dark, new Vector3(side * 0.44f, 0.05f, 0), new Vector3(0.09f, 0.06f, 0.4f), 0.02f);
                }

                site.Main.Slab(dark, new Vector3(0, 1.56f, 0), new Vector3(0.52f, 0.11f, 0.11f), 0.025f);
                site.Main.Slab(wood, new Vector3(0, 0.36f, 0), new Vector3(0.44f, 0.05f, 0.34f), 0.016f);
                site.Main.Rod(iron, [new(0, 0.9f, 0), new(0, 1.74f, 0)], _ => 0.045f, 8);
                site.Main.Rod(wood, [new(-0.4f, 1.26f, 0.05f), new(0.4f, 1.26f, -0.05f)], _ => 0.026f, 6);

                if (variant == 0)
                {
                    site.Main.Turned(new Brush(Coating.Boards, colors.Walk), new Vector3(0, 0.42f, 0), [new(0.27f, 0), new(0.27f, 0.4f), new(0.23f, 0.4f), new(0.23f, 0.3f)], 12);
                    site.Main.Turned(wood, new Vector3(0, 0.72f, 0), [new(0.22f, 0), new(0.22f, 0.12f), new(0, 0.14f)], 10);
                    whittler.Pail(site, new Vector3(0, 0, 0.36f), 0.9f, wood, new Color(0.86f, 0.66f, 0.3f));
                }
                else
                {
                    site.Main.Slab(whittler.Paint(cream, 0.08f), new Vector3(0, 0.56f, 0), new Vector3(0.34f, 0.14f, 0.27f), 0.02f, null, 0.01f, 2);
                    site.Main.Slab(wood, new Vector3(0, 0.78f, 0), new Vector3(0.4f, 0.05f, 0.31f), 0.014f);
                }

                return true;

            case FixtureKind.Skeps:
                site.Main.Slab(wood, new Vector3(0, 0.42f, 0), new Vector3(0.92f, 0.03f, 0.24f), 0.012f);

                foreach (int side in new[] { -1, 1 })
                {
                    site.Main.Slab(dark, new Vector3(side * 0.74f, 0.2f, 0), new Vector3(0.04f, 0.2f, 0.2f), 0.012f);
                }

                for (int skep = 0; skep < 3; skep++)
                {
                    Skep(site.In(new Vector3((skep - 1) * 0.58f, 0.45f, 0)), 0.22f + (skep % 2 * 0.02f), random);
                }

                return true;

            case FixtureKind.Hive:
                Brush box = new(Coating.Boards, whittler.Dyes[variant % 7].Lerp(cream, 0.25f));

                foreach (int side in new[] { -1, 1 })
                {
                    site.Main.Slab(dark, new Vector3(side * 0.2f, 0.12f, 0), new Vector3(0.03f, 0.14f, 0.22f), 0.01f);
                }

                site.Main.Slab(box, new Vector3(0, 0.44f, 0), new Vector3(0.26f, 0.19f, 0.24f), 0.012f);
                site.Main.Slab(box.Lit(0.06f), new Vector3(0, 0.77f, 0), new Vector3(0.245f, 0.13f, 0.225f), 0.012f);
                site.Main.Slab(whittler.Paint(cream), new Vector3(0, 0.94f, 0), new Vector3(0.3f, 0.03f, 0.29f), 0.012f, new Basis(Vector3.Right, 0.08f));
                site.Main.Slab(whittler.Paint(new Color(0.2f, 0.16f, 0.16f)), new Vector3(0, 0.29f, 0.243f), new Vector3(0.13f, 0.018f, 0.004f), 0);
                site.Main.Slab(wood, new Vector3(0, 0.255f, 0.28f), new Vector3(0.18f, 0.01f, 0.06f), 0);
                site.Fine.Lump(new Brush(Coating.Rock, colors.Stone), new Vector3(0.05f, 1, 0), new Vector3(0.09f, 0.05f, 0.08f), 0.1f, 2, 6);
                return true;

            case FixtureKind.SawHorse:
                foreach (int side in new[] { -1, 1 })
                {
                    foreach (int leg in new[] { -1, 1 })
                    {
                        site.Main.Beam(wood, new Vector3(side * 0.5f, 0.62f, 0), new Vector3(side * 0.58f, 0, leg * 0.24f), 0.07f, 0.05f, Vector3.Right, random.Next(99), 0.012f);
                    }
                }

                site.Main.Beam(wood, new Vector3(-0.7f, 0.62f, 0), new Vector3(0.7f, 0.62f, 0), 0.1f, 0.09f, Vector3.Up, 3, 0.016f);

                if (variant == 1)
                {
                    // A sign that dries, painted by somebody who paints every sign but one.
                    glazier.Board(site.In(new Transform3D(new Basis(Vector3.Right, -1.2f), new Vector3(-0.2f, 0.72f, 0.02f))), 2, 0.34f, random);
                    whittler.Jug(site, new Vector3(0.42f, 0.67f, 0), 0.12f, whittler.Dyes[2], 3);
                    whittler.Jug(site, new Vector3(0.58f, 0.67f, 0.02f), 0.1f, whittler.Dyes[0], 3);
                }
                else
                {
                    site.Main.Beam(whittler.Wood(random, new Color(0.8f, 0.64f, 0.44f)), new Vector3(-0.95f, 0.7f, 0.06f), new Vector3(0.85f, 0.7f, -0.04f), 0.2f, 0.04f, Vector3.Up, 4, 0.01f);

                    for (int curl = 0; curl < 8; curl++)
                    {
                        site.Fine.Turned(whittler.Paint(new Color(0.88f, 0.74f, 0.52f)), new Vector3((random.NextSingle() - 0.5f) * 1.2f, 0.03f, (random.NextSingle() - 0.5f) * 0.7f), [new(0.03f, -0.02f), new(0.034f, 0.03f)], 6, new Basis(Vector3.Right, random.NextSingle() * 3));
                    }
                }

                return true;

            case FixtureKind.BeanPoles:
                for (float x = (-size * 0.5f) + 0.15f; x < size * 0.5f; x += 0.42f)
                {
                    foreach (int side in new[] { -1, 1 })
                    {
                        site.Main.Rod(new Brush(Coating.Bark, colors.Walk), [new(x, -0.1f, side * 0.24f), new(x + 0.03f, 1.75f, side * -0.05f)], _ => 0.017f, 4, false);
                    }

                    for (int leaf = 0; leaf < 8; leaf++)
                    {
                        float high = 0.16f + (leaf * 0.2f);
                        int side = leaf % 2 == 0 ? 1 : -1;
                        bool hasBloom = leaf % 4 == 2;
                        site.Main.Card(hasBloom ? Spray.Flowers : Spray.Ivy, hasBloom ? new Color(0.74f, 0.48f, 0.32f) : new Color(0.5f, 0.61f, 0.31f), new Vector3(x + ((random.NextSingle() - 0.5f) * 0.2f), high, side * 0.24f * (1 - (high / 2))), new Vector3(0.2f, 0.04f, 0), new Vector3(0, 0.19f, side * -0.03f), new Vector3(0.1f, 0.4f, side).Normalized(), 0.08f, 0.01f, 0.02f, 0.2f);
                    }
                }

                site.Main.Rod(new Brush(Coating.Bark, colors.Walk), [new(-size * 0.5f, 1.68f, 0), new(size * 0.5f, 1.7f, 0)], _ => 0.018f, 4);
                return true;

            case FixtureKind.SpinningWheel:
                whittler.Wheel(site.In(new Transform3D(new Basis(Vector3.Up, MathF.PI * 0.5f), Vector3.Zero)), new Vector3(0, 0.56f, 0.16f), 0.32f, 10, wood);
                site.Main.Slab(wood, new Vector3(0.05f, 0.32f, 0), new Vector3(0.46f, 0.03f, 0.08f), 0.012f, new Basis(Vector3.Back, 0.16f));

                foreach ((float x, float z) in new[] { (-0.3f, 0.12f), (-0.3f, -0.12f), (0.4f, 0) })
                {
                    site.Main.Rod(dark, [new(x * 0.9f, 0.32f + (x * 0.16f), 0), new(x, 0, z)], _ => 0.02f, 5);
                }

                site.Main.Rod(dark, [new(0.38f, 0.36f, 0), new(0.4f, 0.8f, 0)], _ => 0.018f, 5);
                site.Main.Lump(new Brush(Coating.Canvas, cream, 0, 0.14f), new Vector3(0.4f, 0.86f, 0), new Vector3(0.08f, 0.13f, 0.08f), 0.12f, 4, 8);
                return true;

            case FixtureKind.HungLine:
                HungLine(site, size, variant, random);
                return true;

            case FixtureKind.ColdFrame:
                site.Main.Slab(new Brush(Coating.Boards, colors.Walk), new Vector3(0, 0.12f, 0), new Vector3(0.6f, 0.13f, 0.4f), 0.012f);
                site.Main.Slab(new Brush(Coating.Panes, new Color(0.62f, 0.76f, 0.7f), 0, 0.2f), new Vector3(0, 0.33f, 0), new Vector3(0.6f, 0.014f, 0.42f), 0, new Basis(Vector3.Right, 0.26f));
                site.Main.Slab(wood, new Vector3(0, 0.345f, 0), new Vector3(0.02f, 0.016f, 0.43f), 0, new Basis(Vector3.Right, 0.26f));

                foreach (int side in new[] { -1, 1 })
                {
                    whittler.Bush(site, new Vector3(side * 0.3f, 0.12f, -0.16f), 0.13f, new Color(0.5f, 0.64f, 0.34f), null, random);
                }

                return true;

            case FixtureKind.Winch:
                foreach (int side in new[] { -1, 1 })
                {
                    site.Main.Beam(dark, new Vector3(side * 0.2f, 0, 0.18f), new Vector3(side * 0.2f, 1, 0), 0.08f, 0.07f, Vector3.Right, 2, 0.016f);
                    site.Main.Beam(dark, new Vector3(side * 0.2f, 0, -0.18f), new Vector3(side * 0.2f, 1, 0), 0.08f, 0.07f, Vector3.Right, 3, 0.016f);
                }

                site.Main.Rod(whittler.Paint(whittler.Rope), [new(-0.17f, 0.84f, 0), new(0.17f, 0.84f, 0)], _ => 0.1f, 9);
                whittler.Wheel(site, new Vector3(0.28f, 0.84f, 0), 0.3f, 6, wood);
                return true;

            case FixtureKind.Telescope:
                for (int leg = 0; leg < 3; leg++)
                {
                    float turn = leg * MathF.Tau / 3;
                    site.Main.Rod(wood, [new(0, 1.05f, 0), new(MathF.Sin(turn) * 0.32f, 0, MathF.Cos(turn) * 0.32f)], _ => 0.02f, 5);
                }

                site.Main.Rod(brass, [new(0, 1.06f, -0.34f), new(0, 1.22f, 0.12f)], _ => 0.036f, 8);
                site.Main.Rod(whittler.Paint(new Color(0.36f, 0.24f, 0.22f)), [new(0, 1.17f, -0.02f), new(0, 1.34f, 0.46f)], _ => 0.055f, 9);
                site.Main.Rod(brass, [new(0, 1.32f, 0.42f), new(0, 1.35f, 0.5f)], _ => 0.062f, 9);
                return true;

            case FixtureKind.BoatRibs:
                BoatRibs(site, wood, random);
                return true;

            case FixtureKind.DuckHouse:
                site.Main.Slab(new Brush(Coating.Boards, colors.Walk), new Vector3(0, 0.04f, 0), new Vector3(0.68f, 0.06f, 0.68f), 0.016f);

                foreach ((int x, int z) in new[] { (-1, -1), (-1, 1), (1, -1), (1, 1) })
                {
                    site.Main.Turned(new Brush(Coating.Boards, colors.Walk.Darkened(0.2f)), new Vector3(x * 0.42f, -0.12f, (z * 0.42f) - 0.2f), [new(0, 0), new(0.13f, 0), new(0.13f, 0.4f), new(0, 0.4f)], 8, new Basis(Vector3.Right, MathF.PI * 0.5f));
                }

                site.Main.Slab(new Brush(Coating.Boards, new Color(0.88f, 0.84f, 0.74f), 0, 0, true), new Vector3(0, 0.36f, -0.08f), new Vector3(0.4f, 0.27f, 0.36f), 0.014f);
                site.Main.Slab(whittler.Paint(new Color(0.22f, 0.17f, 0.17f)), new Vector3(0, 0.27f, 0.285f), new Vector3(0.12f, 0.16f, 0.008f), 0);
                site.Main.Beam(wood, new Vector3(0, 0.1f, 0.3f), new Vector3(0, 0.02f, 0.66f), 0.2f, 0.02f, Vector3.Up, 2, 0);

                foreach (int side in new[] { -1, 1 })
                {
                    for (int row = 0; row < 3; row++)
                    {
                        site.Main.Slab(new Brush(Coating.Shingles, new Color(0.72f, 0.4f, 0.3f)).Varied(random), new Vector3(side * (0.44f - (row * 0.15f)), 0.68f + (row * 0.12f), -0.08f), new Vector3(0.11f, 0.014f, 0.44f), 0.006f, new Basis(Vector3.Back, side * -0.66f));
                    }

                    // It has curtains, which is more than can be said of the first house.
                    site.Main.Slab(new Brush(Coating.Panes, new Color(0.6f, 0.68f, 0.7f), 0.7f), new Vector3(side * 0.405f, 0.42f, -0.08f), new Vector3(0.006f, 0.1f, 0.1f), 0);
                }

                return true;

            case FixtureKind.OrganPipes:
                int pipes = Math.Max((int)(size / 0.15f), 3);

                for (int pipe = 0; pipe < pipes; pipe++)
                {
                    float share = MathF.Abs(((pipe + 0.5f) / pipes * 2) - 1);
                    float tall = 1.05f + ((variant == 0 ? 1 - share : pipe / (float)pipes) * 1.2f);
                    float round = 0.04f + (tall * 0.014f);
                    Vector3 foot = new((((pipe + 0.5f) / pipes) - 0.5f) * size, 0.12f, 0);
                    Brush metal = whittler.Paint(pipe % 4 == 1 ? new Color(0.8f, 0.62f, 0.34f) : new Color(0.72f, 0.74f, 0.76f), 0.08f).Varied(random, 0.06f);
                    site.Main.Turned(metal, foot, [new(0.015f, 0), new(round, 0.2f), new(round, tall), new(round * 0.8f, tall), new(round * 0.7f, tall - 0.1f)], 9, null, [-0.2f, 0, 0.12f, 0.1f, -0.6f]);
                    site.Main.Slab(whittler.Paint(new Color(0.2f, 0.18f, 0.2f)), foot + new Vector3(0, 0.27f, round * 0.96f), new Vector3(round * 0.6f, 0.022f, 0.012f), 0);
                }

                site.Main.Slab(dark, new Vector3(0, 0.07f, 0), new Vector3(size * 0.5f, 0.07f, 0.16f), 0.018f);
                site.Main.Slab(dark, new Vector3(0, 0.86f, -0.09f), new Vector3(size * 0.5f, 0.05f, 0.025f), 0.012f);
                return true;

            case FixtureKind.Easel:
                site.Main.Rod(wood, [new(-0.26f, 0, 0.16f), new(0, 1.42f, -0.04f)], _ => 0.018f, 5);
                site.Main.Rod(wood, [new(0.26f, 0, 0.16f), new(0, 1.42f, -0.04f)], _ => 0.018f, 5);
                site.Main.Rod(wood, [new(0, 0, -0.36f), new(0, 1.36f, -0.05f)], _ => 0.018f, 5);
                site.Main.Slab(wood, new Vector3(0, 0.62f, 0.12f), new Vector3(0.3f, 0.018f, 0.045f), 0.008f);
                shows.Mere(site.In(new Transform3D(new Basis(Vector3.Right, -0.15f), new Vector3(0, 0.93f, 0.085f))), new Vector2(0.36f, 0.27f), variant, wood);
                return true;

            case FixtureKind.Buoy:
                Color stripe = whittler.Dyes[variant % 5];
                Basis tilt = new(Vector3.Back, variant % 2 == 0 ? 0.12f : -0.1f);
                site.Main.Turned(whittler.Paint(stripe), Vector3.Zero, [new(0.12f, 0), new(0.33f, 0.14f), new(0.36f, 0.32f)], 13, tilt, [-0.4f, -0.1f, 0]);
                site.Main.Turned(whittler.Paint(cream), Vector3.Zero, [new(0.36f, 0.32f), new(0.34f, 0.52f)], 13, tilt);
                site.Main.Turned(whittler.Paint(stripe), Vector3.Zero, [new(0.34f, 0.52f), new(0.24f, 0.74f)], 13, tilt);
                site.Main.Turned(whittler.Paint(cream), Vector3.Zero, [new(0.24f, 0.74f), new(0.1f, 0.94f), new(0.05f, 0.98f)], 13, tilt);
                site.Main.Rod(iron, [tilt * new Vector3(0, 0.95f, 0), tilt * new Vector3(0, 1.3f, 0)], _ => 0.02f, 5);

                for (int link = 0; link < 7; link++)
                {
                    float turn = link * 0.62f;
                    site.Fine.Turned(iron, new Vector3(MathF.Sin(turn) * 0.42f, 0.04f, MathF.Cos(turn) * 0.42f), [new(0.03f, -0.012f), new(0.055f, 0), new(0.03f, 0.012f)], 7, new Basis(Vector3.Up, turn) * new Basis(Vector3.Right, link % 2 * 1.4f));
                }

                return true;

            case FixtureKind.GreatBell:
                foreach (int side in new[] { -1, 1 })
                {
                    site.Main.Beam(dark, new Vector3(side * 0.56f, 0, 0.26f), new Vector3(side * 0.5f, 1.92f, 0), 0.13f, 0.12f, Vector3.Right, 2, 0.025f);
                    site.Main.Beam(dark, new Vector3(side * 0.56f, 0, -0.26f), new Vector3(side * 0.5f, 1.92f, 0), 0.13f, 0.12f, Vector3.Right, 3, 0.025f);
                }

                site.Main.Beam(dark, new Vector3(-0.68f, 1.94f, 0), new Vector3(0.68f, 1.94f, 0), 0.17f, 0.17f, Vector3.Up, 4, 0.03f);
                whittler.Bell(site.In(new Vector3(0, 1.86f, 0)), 0.4f, new Color(0.7f, 0.56f, 0.32f));
                site.Main.Rod(whittler.Paint(whittler.Rope), [new(0, 1.16f, 0), new(0.03f, 0.5f, 0.05f)], share => 0.016f + (share > 0.8f ? 0.02f : 0), 5);
                return true;

            case FixtureKind.EelTraps:
                for (int trap = 0; trap < 5; trap++)
                {
                    Site here = site.In(new Transform3D(new Basis(Vector3.Up, (random.NextSingle() - 0.5f) * 0.5f) * new Basis(Vector3.Back, MathF.PI * 0.5f), new Vector3(0.36f, 0.14f + (trap / 3 * 0.23f), ((trap % 3) - 1) * 0.22f + (trap / 3 * 0.1f))));
                    here.Main.Turned(new Brush(Coating.Thatch, new Color(0.6f, 0.48f, 0.35f)).Varied(random), Vector3.Zero, [new(0.03f, 0), new(0.1f, 0.12f), new(0.12f, 0.4f), new(0.09f, 0.58f), new(0.13f, 0.72f), new(0.06f, 0.56f)], 9);
                }

                return true;

            case FixtureKind.FruitCrates:
                foreach ((float x, float y) in new[] { (-0.24f, 0f), (0.24f, 0), (0, 0.32f) })
                {
                    Site crate = site.In(new Vector3(x, y, 0), (random.NextSingle() - 0.5f) * 0.12f);
                    whittler.Trough(crate, new Vector3(0.23f, 0.29f, 0.28f), wood, new Color(0.6f, 0.5f, 0.26f));

                    for (int pear = 0; pear < 9; pear++)
                    {
                        crate.Main.Turned(whittler.Paint(new Color(0.82f, 0.72f, 0.32f), 0.05f).Varied(random), new Vector3(((pear % 3) - 1) * 0.14f, 0.21f, ((pear / 3) - 1) * 0.17f), [new(0.03f, 0), new(0.066f, 0.05f), new(0.03f, 0.12f), new(0, 0.14f)], 6);
                    }
                }

                return true;

            case FixtureKind.MillWheel:
                whittler.Wheel(site.In(new Transform3D(new Basis(Vector3.Up, MathF.PI * 0.5f), Vector3.Zero)), new Vector3(0, 0.72f, 0), 0.66f, 8, dark);

                for (int paddle = 0; paddle < 12; paddle++)
                {
                    float turn = paddle * MathF.Tau / 12;
                    site.Main.Slab(wood, new Vector3(MathF.Sin(turn) * 0.68f, 0.72f + (MathF.Cos(turn) * 0.68f), 0.02f), new Vector3(0.09f, 0.015f, 0.18f), 0, new Basis(Vector3.Back, -turn + (MathF.PI * 0.5f)));
                }

                site.Main.Beam(wood, new Vector3(-1.2f, 1.62f, 0), new Vector3(-0.1f, 1.46f, 0), 0.26f, 0.06f, Vector3.Up, 3, 0.01f);
                site.Main.Rod(dark, [new(-1.1f, -0.2f, 0), new(-1.1f, 1.58f, 0)], _ => 0.045f, 6);
                site.Main.Rod(whittler.Paint(new Color(0.7f, 0.84f, 0.86f), 0.24f), [new(-0.12f, 1.5f, 0), new(0.12f, 1.38f, 0), new(0.32f, 1.1f, 0)], _ => 0.05f, 6, false);
                whittler.Trough(site, new Vector3(0.7f, 0.16f, 0.24f), wood, new Color(0.46f, 0.6f, 0.64f));
                return true;

            case FixtureKind.Kite:
                site.Main.Sheet(whittler.Paint(Colors.White), 2, 2, (u, v) => new Vector3((u - 0.5f) * 0.9f * (1 - MathF.Abs((v * 2) - 1)), 0.1f + (0.05f * v), (v - 0.4f) * 1.1f), Vector3.Up, null, null, true, (u, v) => (u > 0.5f) ^ (v > 0.5f) ? new Color(0.86f, 0.46f, 0.36f) : cream);
                site.Main.Rod(new Brush(Coating.Plain, cream, -0.04f), [new(0, 0.1f, -0.44f), new(0.2f, 0.06f, -0.72f), new(-0.05f, 0.05f, -1), new(0.12f, 0.03f, -1.3f)], _ => 0.012f, 4);

                for (int bow = 0; bow < 3; bow++)
                {
                    site.Main.Slab(new Brush(Coating.Canvas, whittler.Dyes[bow]), new Vector3(0.12f - (bow % 2 * 0.12f), 0.06f, -0.74f - (bow * 0.26f)), new Vector3(0.08f, 0.012f, 0.03f), 0);
                }

                return true;

            case FixtureKind.Yoke:
                site.Main.Rod(wood, [new(-0.62f, 0.05f, 0), new(-0.2f, 0.12f, 0.03f), new(0.2f, 0.12f, 0.03f), new(0.62f, 0.05f, 0)], share => share is > 0.3f and < 0.7f ? 0.055f : 0.035f, 7);

                foreach (int side in new[] { -1, 1 })
                {
                    whittler.Pail(site, new Vector3(side * 0.42f, 0, 0.26f), 1, wood);
                }

                return true;

            case FixtureKind.Grindstone:
                foreach (int side in new[] { -1, 1 })
                {
                    site.Main.Beam(dark, new Vector3(-0.36f, 0, side * 0.2f), new Vector3(-0.1f, 0.66f, side * 0.13f), 0.07f, 0.06f, Vector3.Back, 1, 0.014f);
                    site.Main.Beam(dark, new Vector3(0.36f, 0, side * 0.2f), new Vector3(0.1f, 0.66f, side * 0.13f), 0.07f, 0.06f, Vector3.Back, 2, 0.014f);
                }

                site.Main.Turned(new Brush(Coating.Stone, colors.Stone.Darkened(0.1f)), new Vector3(0, 0.64f, -0.06f), [new(0, 0), new(0.28f, 0), new(0.29f, 0.06f), new(0.28f, 0.12f), new(0, 0.12f)], 15, new Basis(Vector3.Right, MathF.PI * 0.5f));
                site.Main.Rod(iron, [new(0, 0.64f, -0.16f), new(0, 0.64f, 0.24f), new(0.14f, 0.54f, 0.24f), new(0.14f, 0.54f, 0.34f)], _ => 0.018f, 5);
                return true;

            case FixtureKind.Glassware:
                site.Main.Slab(wood, new Vector3(0, 0.46f, 0), new Vector3(0.6f, 0.025f, 0.19f), 0.01f);

                foreach (int side in new[] { -1, 1 })
                {
                    site.Main.Slab(dark, new Vector3(side * 0.48f, 0.22f, 0), new Vector3(0.03f, 0.22f, 0.16f), 0.01f);
                }

                for (int jar = 0; jar < 5; jar++)
                {
                    Color shard = new[] { new Color(0.42f, 0.66f, 0.56f), new Color(0.5f, 0.64f, 0.8f), new Color(0.88f, 0.74f, 0.4f), new Color(0.92f, 0.9f, 0.84f), new Color(0.8f, 0.46f, 0.42f) }[jar];
                    whittler.Jug(site, new Vector3((jar - 2) * 0.23f, 0.48f, 0), 0.27f, shard, 3, 0.45f);
                }

                return true;

            case FixtureKind.MapTable:
                site.Main.Slab(wood, new Vector3(0, 0.76f, 0), new Vector3(0.6f, 0.025f, 0.35f), 0.012f, new Basis(Vector3.Right, 0.12f));

                foreach ((int x, int z) in new[] { (-1, -1), (-1, 1), (1, -1), (1, 1) })
                {
                    site.Main.Rod(dark, [new(x * 0.52f, 0, z * 0.28f), new(x * 0.5f, 0.74f, z * 0.26f)], _ => 0.028f, 5);
                }

                Site map = site.In(new Transform3D(new Basis(Vector3.Right, 0.12f - (MathF.PI * 0.5f)), new Vector3(0, 0.79f, 0)));
                glazier.Figure(map, Vector3.Zero, 15, 0.27f, new Color(0.95f, 0.9f, 0.76f));

                for (int roll = 0; roll < 3; roll++)
                {
                    site.Main.Rod(whittler.Paint(cream, roll * 0.04f), [new(0.34f + (roll * 0.07f), 0.82f, -0.26f), new(0.32f + (roll * 0.08f), 0.8f, 0.24f)], _ => 0.032f, 7);
                }

                return true;

            default:
                return false;
        }
    }

    // It was meant to be a dog. The front of it is done.
    private void Lion(Site site, Random random)
    {
        Brush stone = new(Coating.Stone, new Color(0.88f, 0.85f, 0.78f), 0, 0.14f);
        site.Main.Slab(stone.Varied(random), new Vector3(0, 0.14f, 0), new Vector3(0.34f, 0.14f, 0.6f), 0.03f, null, 0.012f, 2);
        site.Main.Slab(stone, new Vector3(0, 0.52f, -0.3f), new Vector3(0.25f, 0.26f, 0.28f), 0.06f, null, 0.04f, 4);
        site.Main.Lump(stone, new Vector3(0, 0.56f, 0.08f), new Vector3(0.24f, 0.32f, 0.28f), 0.05f, 3, 11);
        site.Main.Lump(stone.Lit(0.03f), new Vector3(0, 0.88f, 0.2f), new Vector3(0.27f, 0.26f, 0.19f), 0.14f, 6, 13);
        site.Main.Lump(stone.Lit(0.08f), new Vector3(0, 0.88f, 0.33f), new Vector3(0.15f, 0.15f, 0.13f), 0.02f, 5, 10);
        site.Main.Lump(stone.Lit(0.1f), new Vector3(0, 0.83f, 0.44f), new Vector3(0.085f, 0.065f, 0.07f), 0, 5, 8);
        site.Main.Lump(new Brush(Coating.Plain, colors.Stone.Darkened(0.4f)), new Vector3(0, 0.86f, 0.51f), new Vector3(0.03f, 0.02f, 0.015f), 0, 5, 6);

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Rod(stone, [new(side * 0.15f, 0.56f, 0.24f), new(side * 0.16f, 0.32f, 0.36f), new(side * 0.16f, 0.32f, 0.52f)], share => 0.085f - (share * 0.015f), 8);
            site.Fine.Lump(new Brush(Coating.Plain, colors.Stone.Darkened(0.5f)), new Vector3(side * 0.06f, 0.93f, 0.445f), new Vector3(0.022f, 0.018f, 0.014f), 0, 1, 6);
        }

        for (int chip = 0; chip < 9; chip++)
        {
            site.Fine.Lump(stone, new Vector3((random.NextSingle() - 0.5f) * 1, 0.02f, (random.NextSingle() - 0.5f) * 1.5f), Vector3.One * (0.025f + (random.NextSingle() * 0.03f)), 0.3f, chip, 5);
        }
    }

    private void HenHouse(Site site, Brush wood, Random random)
    {
        Brush board = new(Coating.Boards, new Color(0.72f, 0.42f, 0.32f), 0, 0, true);
        site.Main.Slab(board, new Vector3(0, 0.66f, -0.7f), new Vector3(0.6f, 0.36f, 0.45f), 0.014f);

        foreach ((int x, int z) in new[] { (-1, -1), (-1, 1), (1, -1), (1, 1) })
        {
            site.Main.Slab(wood, new Vector3(x * 0.54f, 0.15f, -0.7f + (z * 0.4f)), new Vector3(0.04f, 0.17f, 0.04f), 0.01f);
        }

        foreach (int side in new[] { -1, 1 })
        {
            for (int row = 0; row < 3; row++)
            {
                site.Main.Slab(new Brush(Coating.Thatch, new Color(0.76f, 0.62f, 0.4f)).Varied(random), new Vector3(0, 1.08f + (row * 0.13f), -0.7f + (side * (0.5f - (row * 0.17f)))), new Vector3(0.72f, 0.024f, 0.14f), 0.01f, new Basis(Vector3.Right, side * 0.64f));
            }

            site.Main.Plate(board, new Vector3(side * 0.6f, 1.36f, -0.7f), new Vector3(side * 0.6f, 1.36f, -0.7f), new Vector3(side * 0.6f, 1.02f, -0.25f), new Vector3(side * 0.6f, 1.02f, -1.15f), new Vector3(side, 0, 0));
        }

        site.Main.Slab(whittler.Paint(new Color(0.2f, 0.15f, 0.15f)), new Vector3(0, 0.56f, -0.245f), new Vector3(0.13f, 0.17f, 0.008f), 0);
        site.Main.Beam(wood, new Vector3(0, 0.38f, -0.24f), new Vector3(0, 0.02f, 0.4f), 0.22f, 0.02f, Vector3.Up, 2, 0);

        // The run is wattle, which hens respect.
        foreach (int side in new[] { -1, 1 })
        {
            Wattle(new Vector3(side * 0.66f, 0, -0.1f), new Vector3(side * 0.66f, 0, 1.6f));
        }

        Wattle(new Vector3(-0.66f, 0, 1.6f), new Vector3(0.66f, 0, 1.6f));

        for (int hen = 0; hen < 3; hen++)
        {
            Site here = site.In(new Transform3D(new Basis(Vector3.Up, hen * 2.1f), new Vector3((hen - 1) * 0.34f, 0.08f, 0.62f + (hen % 2 * 0.5f))));
            Color plume = new[] { new Color(0.72f, 0.42f, 0.28f), new Color(0.92f, 0.88f, 0.8f), new Color(0.36f, 0.3f, 0.32f) }[hen];
            here.Main.Lump(whittler.Paint(plume), new Vector3(0, 0.13f, 0), new Vector3(0.095f, 0.11f, 0.15f), 0.03f, hen, 8);
            here.Main.Lump(whittler.Paint(plume.Darkened(0.12f)), new Vector3(0, 0.24f, -0.13f), new Vector3(0.04f, 0.1f, 0.05f), 0, 2, 6);
            here.Main.Lump(whittler.Paint(plume), new Vector3(0, 0.29f, 0.12f), new Vector3(0.042f, 0.075f, 0.045f), 0, 3, 7);
            here.Main.Lump(whittler.Paint(new Color(0.8f, 0.28f, 0.24f)), new Vector3(0, 0.37f, 0.12f), new Vector3(0.012f, 0.028f, 0.035f), 0, 4, 5);
            here.Main.Lump(whittler.Paint(new Color(0.9f, 0.7f, 0.32f)), new Vector3(0, 0.29f, 0.17f), new Vector3(0.012f, 0.012f, 0.026f), 0, 5, 5);
        }

        void Wattle(Vector3 from, Vector3 to)
        {
            int posts = Math.Max((int)(from.DistanceTo(to) / 0.3f), 2);

            for (int post = 0; post <= posts; post++)
            {
                Vector3 foot = from.Lerp(to, post / (float)posts);
                site.Main.Rod(new Brush(Coating.Bark, colors.Walk), [foot + new Vector3(0, -0.15f, 0), foot + new Vector3(0, 0.78f, 0)], _ => 0.022f, 5);
            }

            for (int row = 0; row < 5; row++)
            {
                site.Main.Rod(new Brush(Coating.Bark, new Color(0.64f, 0.5f, 0.38f)).Varied(random), [from + new Vector3(0, 0.1f + (row * 0.145f), 0), to + new Vector3(0, 0.12f + (row * 0.145f), 0)], _ => 0.028f, 4, false);
            }
        }
    }

    // It is where he thinks.
    private void Barrel(Site site, Brush wood, Brush iron)
    {
        Basis lying = new(Vector3.Right, MathF.PI * 0.5f);
        Vector3 back = new(0, 0.62f, -0.6f);
        site.Main.Turned(new Brush(Coating.Boards, colors.Walk), back, [new(0.48f, 0), new(0.6f, 0.4f), new(0.62f, 0.7f), new(0.56f, 1.16f), new(0.51f, 1.16f), new(0.56f, 0.7f), new(0.44f, 0.05f)], 16, lying, [-0.2f, 0, 0.05f, 0.1f, 0.1f, -0.4f, -0.5f]);
        site.Main.Turned(new Brush(Coating.Boards, colors.Walk.Darkened(0.1f)), back, [new(0.48f, 0.02f), new(0, 0.02f)], 14, lying);
        site.Main.Turned(new Brush(Coating.Boards, colors.Walk.Darkened(0.2f), 0, -0.3f), back, [new(0, 0.06f), new(0.46f, 0.06f)], 14, lying);

        foreach ((float along, float round) in new[] { (0.12f, 0.52f), (0.42f, 0.61f), (0.84f, 0.612f), (1.08f, 0.578f) })
        {
            site.Main.Turned(iron, back, [new(round, along - 0.03f), new(round, along + 0.03f)], 16, lying);
        }

        site.Main.Lump(new Brush(Coating.Canvas, new Color(0.76f, 0.36f, 0.3f)), new Vector3(0, 0.2f, 0.08f), new Vector3(0.36f, 0.09f, 0.32f), 0.03f, 3, 12);
        site.Main.Lump(new Brush(Coating.Canvas, new Color(0.9f, 0.76f, 0.46f)), new Vector3(0.05f, 0.45f, -0.36f), new Vector3(0.26f, 0.22f, 0.09f), 0.03f, 4, 10, 0, new Basis(Vector3.Right, -0.25f));

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Slab(wood, new Vector3(side * 0.48f, 0.08f, 0), new Vector3(0.09f, 0.1f, 0.5f), 0.03f, new Basis(Vector3.Back, side * 0.5f));
        }
    }

    private void Skep(Site site, float round, Random random)
    {
        for (int ring = 0; ring < 6; ring++)
        {
            float up = ring / 6f;
            float own = round * MathF.Sqrt(1 - (up * up * 0.86f));
            site.Main.Turned(new Brush(Coating.Thatch, new Color(0.82f, 0.66f, 0.4f)).Varied(random, 0.06f), new Vector3(0, ring * 0.066f, 0), [new(own * 0.95f, 0), new(own * 1.02f, 0.033f), new(own * (0.95f - (up * 0.08f)), 0.07f), new(ring == 5 ? 0 : own * 0.8f, 0.075f)], 11, null, [-0.2f, 0.06f, 0.05f, 0]);
        }

        site.Main.Slab(whittler.Paint(new Color(0.2f, 0.15f, 0.14f)), new Vector3(0, 0.035f, round * 0.98f), new Vector3(0.045f, 0.03f, 0.02f), 0.01f);
    }

    // What somebody here makes hangs between two posts: wool from pale to dark, white sheets, jerseys, dyed cloth, pages, paintings, strings.
    private void HungLine(Site site, float size, int variant, Random random)
    {
        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Rod(new Brush(Coating.Bark, colors.Walk).Varied(random), [new(side * size * 0.5f, -0.4f, 0), new(side * size * 0.5f, 1.98f, 0)], _ => 0.05f, 7);
        }

        float Line(float x)
            => 1.88f - (0.12f * (1 - MathF.Pow(x / (size * 0.5f), 2)));

        site.Main.Rod(whittler.Paint(whittler.Rope), [.. Enumerable.Range(0, 9).Select(index => ((index / 4f) - 1) * size * 0.5f).Select(x => new Vector3(x, Line(x), 0))], _ => 0.01f, 4, false);
        float step = variant switch { 0 => 0.24f, 1 => 0.95f, 2 => 0.42f, 3 => 0.62f, 4 => 0.34f, 5 => 0.9f, _ => 0.14f };
        int count = Math.Max((int)((size - 0.3f) / step), 1);

        for (int index = 0; index < count; index++)
        {
            float x = (((index + 0.5f) / count) - 0.5f) * (size - 0.3f);
            Site here = site.In(new Vector3(x, Line(x) - 0.01f, 0));

            switch (variant)
            {
                case 0:
                    Color wool = whittler.Pale(index / MathF.Max(count - 1, 1));
                    here.Main.Turned(whittler.Paint(wool, 0.04f), new Vector3(0, -0.62f, 0), [new(0.02f, 0), new(0.075f, 0.1f), new(0.07f, 0.44f), new(0.03f, 0.57f), new(0.032f, 0.63f)], 8, null, [-0.2f, 0, 0.05f, 0.1f, -0.1f]);
                    break;

                case 1:
                    // So white that people squint.
                    whittler.Cloth(here, new Brush(Coating.Canvas, new Color(0.98f, 0.97f, 0.94f), 0, 0.2f), 0.86f, 1.15f + (index % 2 * 0.16f), index, 0.18f);
                    break;

                case 2:
                    Color knit = whittler.Dyes[(index * 3) % 7].Lerp(Colors.White, 0.12f);
                    whittler.Cloth(here, new Brush(Coating.Canvas, knit), 0.24f, 0.32f, index, 0.06f);

                    foreach (int side in new[] { -1, 1 })
                    {
                        here.Main.Beam(new Brush(Coating.Canvas, knit, 0, -0.08f), new Vector3(side * 0.1f, -0.02f, 0.01f), new Vector3(side * 0.2f, -0.2f, 0.01f), 0.07f, 0.02f, Vector3.Back, 0, 0);
                    }

                    break;

                case 3:
                    whittler.Cloth(here, new Brush(Coating.Canvas, whittler.Dyes[index % 7], 0, 0.04f), 0.54f, 1.35f, index, 0.2f);
                    break;

                case 4:
                    whittler.Cloth(here, whittler.Paint(new Color(0.96f, 0.92f, 0.82f), 0.12f), 0.24f, 0.33f, index, 0.05f);
                    break;

                case 5:
                    shows.Mere(here.In(new Vector3(0, -0.36f, 0)), new Vector2(0.38f, 0.29f), index, whittler.Wood(random));
                    break;

                default:
                    here.Main.Rod(whittler.Paint(new Color(0.9f, 0.84f, 0.68f)), [Vector3.Zero, new(0.01f, -0.5f - (index % 4 * 0.12f), 0.01f)], _ => 0.006f, 4, false);
                    break;
            }
        }
    }

    private void BoatRibs(Site site, Brush wood, Random random)
    {
        Brush fresh = whittler.Wood(random, new Color(0.8f, 0.64f, 0.44f));
        site.Main.Rod(fresh, [new(0, 0.98f, -1.72f), new(0, 0.48f, -1.4f), new(0, 0.42f, 0), new(0, 0.48f, 1.3f), new(0, 1.1f, 1.7f)], _ => 0.05f, 6);

        for (int rib = 0; rib < 8; rib++)
        {
            float z = -1.28f + (rib * 0.36f);
            float wide = 0.7f * MathF.Pow(1 - MathF.Pow(MathF.Abs(z) / 1.75f, 2.4f), 0.6f);

            foreach (int side in new[] { -1, 1 })
            {
                site.Main.Rod(fresh.Varied(random), [new(0, 0.44f, z), new(side * wide * 0.7f, 0.54f, z), new(side * wide, 0.86f, z), new(side * wide * 1.04f, 1.14f, z)], _ => 0.028f, 5);
            }
        }

        // Two planks are on. It is a start.
        foreach ((int side, float high) in new[] { (1, 0.68f), (-1, 0.68f), (1, 0.84f) })
        {
            site.Main.Sheet(fresh.Lit(0.05f), 8, 1, (u, v) =>
            {
                float z = Mathf.Lerp(-1.5f, 1.5f, u);
                float wide = 0.7f * MathF.Pow(MathF.Max(1 - MathF.Pow(MathF.Abs(z) / 1.75f, 2.4f), 0), 0.6f);
                return new Vector3(side * ((wide * (0.82f + ((high + (v * 0.15f) - 0.68f) * 0.6f))) + 0.035f), high + (v * 0.15f) + (0.08f * z * z / 2), z);
            }, new Vector3(side, 0, 0), (u, v) => new Vector2(v * 0.15f, u * 3), null, true);
        }

        foreach (float z in new[] { -0.9f, 0.9f })
        {
            site.Main.Beam(wood, new Vector3(-0.6f, 0.34f, z), new Vector3(0.6f, 0.34f, z), 0.1f, 0.09f, Vector3.Up, 3, 0.02f);

            foreach (int side in new[] { -1, 1 })
            {
                site.Main.Beam(wood, new Vector3(side * 0.46f, 0.34f, z), new Vector3(side * 0.6f, 0, z + 0.14f), 0.07f, 0.06f, Vector3.Back, 4);
                site.Main.Beam(wood, new Vector3(side * 0.46f, 0.34f, z), new Vector3(side * 0.6f, 0, z - 0.14f), 0.07f, 0.06f, Vector3.Back, 5);
            }
        }

        for (int curl = 0; curl < 16; curl++)
        {
            site.Fine.Turned(whittler.Paint(new Color(0.88f, 0.74f, 0.52f), 0.06f), new Vector3((random.NextSingle() - 0.5f) * 1.5f, 0.03f, (random.NextSingle() - 0.5f) * 3), [new(0.03f, -0.02f), new(0.035f, 0.03f)], 6, new Basis(Vector3.Right, random.NextSingle() * 3));
        }
    }
}
