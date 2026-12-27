namespace Markwardt.LingeringSky;

/// <summary>Knows how the ordinary things are made that stand around a house people live in: tubs, fences, chairs, stepping stones.</summary>
internal sealed class HomeBook
{
    private readonly PlaceColors colors = new();
    private readonly Whittler whittler = new();
    private readonly ShowBook shows = new();
    private readonly Glazier glazier = new();
    private readonly Color leaf = new(0.47f, 0.57f, 0.31f);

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
        Brush iron = whittler.Paint(colors.Iron);

        switch (fixture.Kind)
        {
            case FixtureKind.Planter:
                whittler.Trough(site, new Vector3(size * 0.5f, 0.36f, 0.2f), wood, new Color(0.42f, 0.33f, 0.27f));

                for (float x = (-size * 0.5f) + 0.18f; x < (size * 0.5f) - 0.1f; x += 0.3f)
                {
                    whittler.Bush(site, new Vector3(x, 0.3f, (random.NextSingle() - 0.5f) * 0.12f), 0.19f + (random.NextSingle() * 0.05f), leaf, whittler.Blooms[variant % 5], random);
                }

                return true;

            case FixtureKind.Tub:
                site.Main.Turned(new Brush(Coating.Boards, colors.Walk.Darkened(0.05f)).Varied(random), Vector3.Zero, [new(0.29f, 0), new(0.35f, 0.4f), new(0.31f, 0.4f), new(0.3f, 0.32f)], 11, null, [-0.25f, 0.08f, 0.1f, -0.4f]);
                site.Main.Turned(new Brush(Coating.Earth, new Color(0.42f, 0.33f, 0.27f)), Vector3.Zero, [new(0.31f, 0.34f), new(0, 0.38f)], 9);

                foreach (float high in new[] { 0.1f, 0.3f })
                {
                    site.Main.Turned(iron, Vector3.Zero, [new(0.31f + (high * 0.14f), high), new(0.316f + (high * 0.14f), high + 0.04f)], 11);
                }

                whittler.Bush(site, new Vector3(0, 0.34f, 0), 0.36f * size, leaf, variant < 5 ? whittler.Blooms[variant] : null, random);
                whittler.Bush(site, new Vector3(0.08f, 0.34f, 0.08f), 0.25f * size, leaf.Lightened(0.08f), variant < 5 ? whittler.Blooms[variant] : null, random);
                return true;

            case FixtureKind.WaterButt:
                site.Main.Turned(new Brush(Coating.Boards, colors.Walk.Darkened(0.12f)).Varied(random), Vector3.Zero, [new(0.29f, 0), new(0.35f, 0.3f), new(0.36f, 0.55f), new(0.34f, 0.85f), new(0.3f, 1.05f), new(0.26f, 1.05f), new(0.26f, 0.96f)], 12, null, [-0.25f, 0, 0.05f, 0.06f, 0.14f, 0.1f, -0.4f]);
                site.Main.Turned(whittler.Paint(new Color(0.44f, 0.58f, 0.62f), 0.2f), Vector3.Zero, [new(0.27f, 0.97f), new(0, 0.97f)], 10);

                foreach (float high in new[] { 0.16f, 0.5f, 0.84f })
                {
                    float round = 0.363f - (0.3f * (high - 0.52f) * (high - 0.52f));
                    site.Main.Turned(iron, Vector3.Zero, [new(round, high - 0.025f), new(round, high + 0.025f)], 12);
                }

                site.Fine.Rod(whittler.Paint(colors.Brass), [new(0, 0.2f, 0.33f), new(0, 0.2f, 0.44f), new(0, 0.15f, 0.45f)], _ => 0.018f, 5);
                return true;

            case FixtureKind.BirdTable:
                site.Main.Rod(new Brush(Coating.Bark, colors.Walk), [new(0, -0.2f, 0), new(0.02f, 1.1f, 0)], _ => 0.045f, 6);
                site.Main.Slab(wood, new Vector3(0, 1.13f, 0), new Vector3(0.26f, 0.022f, 0.22f), 0.01f);

                foreach (int side in new[] { -1, 1 })
                {
                    site.Main.Rod(wood, [new(side * 0.21f, 1.14f, 0), new(side * 0.21f, 1.42f, 0)], _ => 0.016f, 4);
                    site.Main.Slab(new Brush(Coating.Shingles, colors.Roofs[2].Tint), new Vector3(0, 1.49f, side * 0.11f), new Vector3(0.3f, 0.014f, 0.16f), 0.008f, new Basis(Vector3.Right, side * 0.6f));
                }

                for (int bird = 0; bird < 2; bird++)
                {
                    whittler.Duck(site.In(new Transform3D(new Basis(Vector3.Up, bird * 2.2f).Scaled(Vector3.One * 0.36f), new Vector3((bird * 0.2f) - 0.1f, 1.15f, (bird * 0.1f) - 0.04f))), bird == 0 ? new Color(0.5f, 0.42f, 0.36f) : new Color(0.46f, 0.52f, 0.62f), bird == 0 ? new Color(0.76f, 0.46f, 0.32f) : new Color(0.36f, 0.42f, 0.52f));
                }

                return true;

            case FixtureKind.Pickets:
                Pickets(site, size, variant, random);
                return true;

            case FixtureKind.GardenGate:
                Gate(site, variant, random);
                return true;

            case FixtureKind.SteppingStones:
                for (float z = 0.3f; z < size; z += 0.62f)
                {
                    Lay(site, new Vector3(((random.NextSingle() - 0.5f) * 0.16f) + (0.1f * MathF.Sin(z * 3)), 0.005f, (size * -0.5f) + z), 0.24f + (random.NextSingle() * 0.05f), new Brush(Coating.Stone, colors.Stone.Darkened(0.08f)).Varied(random), random);
                }

                return true;

            case FixtureKind.Doormat when variant == 9:
                // One new board among the old ones.
                site.Main.Slab(whittler.Wood(random, new Color(0.88f, 0.74f, 0.5f)), new Vector3(0, 0.006f, 0), new Vector3(0.84f, 0.012f, 0.12f), 0);
                return true;

            case FixtureKind.Doormat:
                site.Main.Slab(new Brush(Coating.Thatch, new Color(0.62f, 0.48f, 0.34f)), new Vector3(0, 0.012f, 0), new Vector3(0.42f, 0.012f, 0.24f), 0.006f);
                site.Fine.Plate(whittler.Paint(whittler.Dyes[variant % 7]), new Vector3(-0.34f, 0.026f, -0.17f), new Vector3(0.34f, 0.026f, -0.17f), new Vector3(0.34f, 0.026f, -0.13f), new Vector3(-0.34f, 0.026f, -0.13f), Vector3.Up);
                site.Fine.Plate(whittler.Paint(whittler.Dyes[variant % 7]), new Vector3(-0.34f, 0.026f, 0.13f), new Vector3(0.34f, 0.026f, 0.13f), new Vector3(0.34f, 0.026f, 0.17f), new Vector3(-0.34f, 0.026f, 0.17f), Vector3.Up);
                return true;

            case FixtureKind.WateringCan:
                Brush tin = whittler.Paint(variant == 0 ? new Color(0.56f, 0.62f, 0.62f) : whittler.Dyes[variant % 7], 0.05f);
                site.Main.Turned(tin, Vector3.Zero, [new(0.12f, 0), new(0.11f, 0.22f), new(0.05f, 0.25f), new(0, 0.25f)], 9);
                site.Main.Rod(tin, [new(0.1f, 0.05f, 0), new(0.27f, 0.25f, 0)], _ => 0.016f, 5);
                site.Main.Turned(tin, new Vector3(0.27f, 0.25f, 0), [new(0.015f, 0), new(0.045f, 0.04f), new(0, 0.045f)], 7, new Basis(Vector3.Back, -0.9f));
                site.Main.Rod(tin, [new(-0.1f, 0.06f, 0), new(-0.2f, 0.2f, 0), new(-0.06f, 0.33f, 0), new(0.06f, 0.24f, 0)], _ => 0.011f, 4, false);
                return true;

            case FixtureKind.FlowerBed:
                FlowerBed(site, size, variant, random);
                return true;

            case FixtureKind.ChoppingBlock:
                site.Main.Rod(new Brush(Coating.Bark, colors.Bark), [new(0, -0.05f, 0), new(0, 0.44f, 0)], _ => 0.25f, 9, false);
                site.Main.Turned(whittler.Paint(new Color(0.84f, 0.7f, 0.5f)), Vector3.Zero, [new(0.25f, 0.44f), new(0, 0.45f)], 9, null, [-0.2f, 0.12f]);
                site.Main.Rod(wood, [new(0.03f, 0.56f, 0), new(0.44f, 0.78f, 0.1f)], _ => 0.02f, 5);
                site.Main.Slab(whittler.Paint(new Color(0.56f, 0.58f, 0.62f), 0.1f), new Vector3(0.02f, 0.52f, 0), new Vector3(0.03f, 0.11f, 0.02f), 0.008f, new Basis(Vector3.Back, -0.3f));

                for (int log = 0; log < 5; log++)
                {
                    float turn = (log * 1.1f) + 0.6f;
                    site.Main.Rod(new Brush(Coating.Bark, colors.Bark).Varied(random), [new(MathF.Sin(turn) * 0.4f, 0.05f, MathF.Cos(turn) * 0.4f), new((MathF.Sin(turn) * 0.4f) + 0.24f, 0.06f, (MathF.Cos(turn) * 0.4f) + (random.NextSingle() * 0.16f))], _ => 0.055f, 6);
                }

                return true;

            case FixtureKind.Barrow:
                Barrow(site, variant, wood, random);
                return true;

            case FixtureKind.Chair:
                Chair(site, variant, wood, random);
                return true;

            case FixtureKind.PotRow:
                int pots = Math.Max((int)(size / 0.32f), 2);

                for (int pot = 0; pot < pots; pot++)
                {
                    float grown = 0.7f + (pot / (float)(pots - 1) * 0.65f);
                    Vector3 foot = new((((pot + 0.5f) / pots) - 0.5f) * size, 0, 0);

                    if (variant == 2)
                    {
                        // Those that did not come out well.
                        whittler.Jug(site.In(new Transform3D(new Basis(Vector3.Back, (random.NextSingle() - 0.5f) * 0.3f), foot)), Vector3.Zero, 0.22f + (random.NextSingle() * 0.24f), new Color(0.72f, 0.46f, 0.34f).Lerp(whittler.Dyes[pot % 7], random.NextSingle() * 0.6f), pot);
                        continue;
                    }

                    site.Main.Turned(whittler.Paint(new Color(0.76f, 0.46f, 0.33f)).Varied(random), foot, [new(0.075f * grown, 0), new(0.115f * grown, 0.17f * grown), new(0.13f * grown, 0.17f * grown), new(0.13f * grown, 0.21f * grown), new(0.1f * grown, 0.21f * grown), new(0, 0.18f * grown)], 9);
                    whittler.Bush(site, foot + new Vector3(0, 0.17f * grown, 0), 0.17f * grown, variant == 0 ? new Color(0.52f, 0.58f, 0.44f) : leaf, variant == 0 ? new Color(0.58f, 0.46f, 0.76f) : whittler.Blooms[pot % 5], random);
                }

                return true;

            case FixtureKind.LongBench:
                site.Main.Slab(wood, new Vector3(0, 0.41f, 0), new Vector3(size * 0.5f, 0.03f, 0.16f), 0.014f, null, 0.01f, 3);

                foreach (float share in size > 2.4f ? new[] { -0.42f, 0, 0.42f } : [-0.4f, 0.4f])
                {
                    site.Main.Slab(dark, new Vector3(share * size, 0.19f, 0), new Vector3(0.04f, 0.2f, 0.13f), 0.014f);
                }

                return true;

            case FixtureKind.Pail:
                whittler.Pail(site, Vector3.Zero, 1.1f, wood, variant switch { 1 => new Color(0.42f, 0.42f, 0.46f), 2 => new Color(0.3f, 0.36f, 0.5f), 3 => new Color(0.9f, 0.88f, 0.8f), _ => new Color(0.5f, 0.62f, 0.66f) });
                return true;

            case FixtureKind.Cat:
                whittler.Cat(site, new[] { new Color(0.86f, 0.55f, 0.3f), new Color(0.28f, 0.26f, 0.3f), new Color(0.72f, 0.7f, 0.68f), new Color(0.9f, 0.86f, 0.78f), new Color(0.55f, 0.46f, 0.38f) }[variant % 5], variant % 2 == 1);
                return true;

            case FixtureKind.DogBowl:
                site.Main.Turned(whittler.Paint(new Color(0.46f, 0.58f, 0.66f)), Vector3.Zero, [new(0.17f, 0), new(0.14f, 0.09f), new(0.12f, 0.09f), new(0.11f, 0.05f)], 11);
                site.Main.Turned(whittler.Paint(new Color(0.62f, 0.76f, 0.8f), 0.24f), Vector3.Zero, [new(0.12f, 0.065f), new(0, 0.065f)], 9);
                return true;

            case FixtureKind.SlateStand:
                foreach (int side in new[] { -1, 1 })
                {
                    site.Main.Slab(wood, new Vector3(0, 0.46f, side * 0.12f), new Vector3(0.31f, 0.46f, 0.016f), 0.01f, new Basis(Vector3.Right, side * -0.24f));
                }

                Site board = site.In(new Transform3D(new Basis(Vector3.Right, -0.24f), new Vector3(0, 0.5f, 0.14f)));
                glazier.Figure(board.In(new Transform3D(Basis.FromScale(new Vector3(0.72f, 1, 1)), Vector3.Zero)), new Vector3(0, 0, 0.004f), 11, 0.36f, Colors.White);
                glazier.Write(board.In(new Vector3(0, 0.27f, 0.008f)), shows.Notices[variant % shows.Notices.Count], 0.13f, 0.56f, new Color(0.9f, 0.84f, 0.68f));
                return true;

            case FixtureKind.Peat:
                Brush sod = variant == 0 ? new Brush(Coating.Earth, new Color(0.4f, 0.31f, 0.26f)) : new Brush(Coating.Bark, new Color(0.72f, 0.5f, 0.38f));

                for (int row = 0; row < 5; row++)
                {
                    for (int index = 0; index < 7 - (row / 2); index++)
                    {
                        float x = (index - ((6 - (row / 2)) * 0.5f)) * 0.235f;

                        if (variant == 0)
                        {
                            site.Main.Slab(sod.Varied(random, 0.16f), new Vector3(x, 0.09f + (row * 0.175f), (random.NextSingle() - 0.5f) * 0.05f), new Vector3(0.108f, 0.08f, 0.34f), 0.03f, new Basis(Vector3.Up, (random.NextSingle() - 0.5f) * 0.1f), 0.02f, random.Next(999));
                        }
                        else
                        {
                            site.Main.Rod(sod.Varied(random, 0.16f), [new(x, 0.09f + (row * 0.17f), -0.34f), new(x, 0.09f + (row * 0.17f), 0.34f)], _ => 0.092f, 7);
                        }
                    }
                }

                return true;

            case FixtureKind.PlankStack:
                for (int plank = 0; plank < 9; plank++)
                {
                    float half = 1.05f - (plank / 3 * 0.17f) - (random.NextSingle() * 0.04f);
                    site.Main.Slab(whittler.Wood(random, plank % 4 == 1 ? new Color(0.78f, 0.62f, 0.42f) : null), new Vector3(half - 1.05f, 0.1f + (plank / 3 * 0.15f), ((plank % 3) - 1) * 0.18f), new Vector3(half, 0.035f, 0.08f), 0.01f, null, 0.008f, random.Next(999));
                }

                foreach ((float x, int layer) in new[] { (-0.8f, 0), (0.6f, 0), (-0.8f, 1), (0.3f, 1), (-0.8f, 2), (0.1f, 2) })
                {
                    site.Main.Slab(dark, new Vector3(x, 0.03f + (layer * 0.15f), 0), new Vector3(0.035f, 0.03f, 0.27f), 0);
                }

                return true;

            case FixtureKind.Staves:
                for (int stave = 0; stave < (int)(size / 0.13f); stave++)
                {
                    float x = (((stave + 0.5f) / (int)(size / 0.13f)) - 0.5f) * size;
                    site.Main.Beam(whittler.Wood(random, stave % 3 == 0 ? new Color(0.76f, 0.6f, 0.42f) : null), new Vector3(x, 0, 0.2f), new Vector3(x + ((random.NextSingle() - 0.5f) * 0.08f), 1.05f + (random.NextSingle() * 0.12f), -0.14f), 0.1f, 0.03f, Vector3.Back, random.Next(999), 0.009f);
                }

                site.Main.Rod(dark, [new(-size * 0.52f, 0.86f, -0.14f), new(size * 0.52f, 0.86f, -0.14f)], _ => 0.035f, 6);

                foreach (int side in new[] { -1, 1 })
                {
                    site.Main.Rod(dark, [new(side * size * 0.5f, -0.1f, -0.2f), new(side * size * 0.5f, 1.02f, -0.16f)], _ => 0.04f, 6);
                }

                return true;

            case FixtureKind.PoleLantern:
                site.Main.Rod(dark, [new(0, -0.4f, 0), new(0.02f, 2.3f, 0)], share => 0.055f - (share * 0.02f), 7);
                site.Main.Rod(iron, [new(0.02f, 2.25f, 0), new(0.06f, 2.6f, 0), new(0.3f, 2.72f, 0), new(0.42f, 2.6f, 0)], _ => 0.018f, 5);
                glazier.Lantern(site.In(new Vector3(0.42f, 1.92f, 0)), 1.5f);
                return true;

            case FixtureKind.Sheep:
                whittler.Beast(site, new Color(0.92f, 0.88f, 0.78f), new Color(0.35f, 0.3f, 0.3f), true);
                return true;

            case FixtureKind.Goat:
                whittler.Beast(site, new Color(0.9f, 0.85f, 0.75f), new Color(0.66f, 0.52f, 0.4f), false);
                return true;

            case FixtureKind.Ducks:
                for (int duck = 0; duck < 3; duck++)
                {
                    whittler.Duck(site.In(new Vector3((duck - 1) * 0.3f, 0, duck % 2 * 0.16f), (random.NextSingle() - 0.5f) * 2), duck == 1 ? new Color(0.92f, 0.88f, 0.78f) : new Color(0.62f, 0.52f, 0.42f), duck == 1 ? new Color(0.92f, 0.88f, 0.78f) : new Color(0.3f, 0.48f, 0.4f));
                }

                return true;

            case FixtureKind.WhiteStones:
                for (float z = 0; z < size; z += 0.55f)
                {
                    site.Main.Lump(new Brush(Coating.Rock, new Color(0.96f, 0.93f, 0.86f), 0, 0.14f), new Vector3((random.NextSingle() - 0.5f) * 0.1f, 0.05f, z - (size * 0.5f)), new Vector3(0.12f, 0.1f, 0.11f) * (0.85f + (random.NextSingle() * 0.4f)), 0.12f, random.Next(999), 7);
                }

                return true;

            case FixtureKind.Hopscotch:
                Hopscotch(site, random);
                return true;

            default:
                return false;
        }
    }

    private void Lay(Site site, Vector3 middle, float size, Brush brush, Random random)
    {
        float phase = random.NextSingle() * 6;
        float Round(float turn)
            => size * (1 + (0.14f * MathF.Sin((turn * 3) + phase)) + (0.08f * MathF.Sin((turn * 5) - phase)));

        site.Main.Sheet(brush, 9, 1, (u, v) =>
        {
            float turn = u * MathF.Tau;
            return middle + new Vector3(MathF.Sin(turn) * Round(turn) * v, 0.03f, MathF.Cos(turn) * Round(turn) * v);
        }, Vector3.Up, (u, v) => new Vector2(MathF.Sin(u * MathF.Tau) * v * size, MathF.Cos(u * MathF.Tau) * v * size), (_, v) => 0.06f - (v * 0.1f));
        site.Main.Sheet(brush.Lit(-0.25f), 9, 1, (u, v) =>
        {
            float turn = u * MathF.Tau;
            return middle + new Vector3(MathF.Sin(turn) * Round(turn) * (1 + (v * 0.06f)), 0.03f - (v * 0.16f), MathF.Cos(turn) * Round(turn) * (1 + (v * 0.06f)));
        }, new Vector3(0, 0.2f, 0));
    }

    private void Pickets(Site site, float size, int variant, Random random)
    {
        Color tint = new[] { new Color(0.9f, 0.87f, 0.78f), colors.Walk, new Color(0.52f, 0.62f, 0.56f), new Color(0.7f, 0.46f, 0.36f), new Color(0.52f, 0.58f, 0.66f) }[variant % 5];
        Brush paint = new(Coating.Wood, tint);

        foreach (float high in new[] { 0.22f, 0.52f })
        {
            site.Main.Beam(paint.Lit(-0.08f), new Vector3(-size * 0.5f, high, -0.02f), new Vector3(size * 0.5f, high, -0.02f), 0.06f, 0.03f, Vector3.Back, 1, 0);
        }

        int count = Math.Max((int)(size / 0.17f), 2);

        for (int picket = 0; picket <= count; picket++)
        {
            float x = ((picket / (float)count) - 0.5f) * size;
            bool isPost = picket == 0 || picket == count;
            float tall = isPost ? 0.86f : 0.68f + (0.06f * MathF.Sin(picket * 0.9f)) + (random.NextSingle() * 0.03f);
            site.Main.Beam(paint.Varied(random, 0.08f), new Vector3(x, isPost ? -0.3f : 0.03f, 0.01f), new Vector3(x + ((random.NextSingle() - 0.5f) * 0.03f), tall, 0.01f), isPost ? 0.09f : 0.075f, isPost ? 0.09f : 0.022f, Vector3.Back, 0, 0);

            if (!isPost)
            {
                site.Fine.Turned(paint, new Vector3(x, tall, 0.01f), [new(0.04f, 0), new(0, 0.05f)], 4, new Basis(Vector3.Up, MathF.PI * 0.25f));
            }
        }
    }

    private void Gate(Site site, int variant, Random random)
    {
        Brush wood = whittler.Wood(random, variant == 1 ? new Color(0.5f, 0.56f, 0.46f) : new Color(0.66f, 0.56f, 0.46f));

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Beam(wood, new Vector3(side * 0.68f, -0.4f, 0), new Vector3(side * 0.68f, 1.16f, 0), 0.13f, 0.13f, Vector3.Back, random.Next(999), 0.025f);
            site.Main.Turned(wood, new Vector3(side * 0.68f, 1.16f, 0), [new(0.1f, 0), new(0.09f, 0.04f), new(0, 0.1f)], 7);
        }

        // It stands open along the way, unless it is the kind that has nothing to keep in.
        Basis turn = new(Vector3.Up, variant == 1 ? 0.05f : 1.35f);
        Site leafSite = site.In(new Transform3D(turn, new Vector3(-0.62f, 0, variant == 1 ? 0 : -0.05f)));

        foreach (float high in new[] { 0.2f, 0.62f, 0.96f })
        {
            leafSite.Main.Beam(wood, new Vector3(0, high, 0), new Vector3(1.18f, high, 0), 0.08f, 0.035f, Vector3.Back, 3, 0.008f);
        }

        leafSite.Main.Beam(wood, new Vector3(0.05f, 0.2f, 0.03f), new Vector3(1.1f, 0.94f, 0.03f), 0.07f, 0.025f, Vector3.Back, 4, 0.008f);

        for (int bar = 0; bar < 7; bar++)
        {
            leafSite.Main.Beam(wood.Varied(random), new Vector3(0.04f + (bar * 0.185f), 0.12f, -0.025f), new Vector3(0.04f + (bar * 0.185f), 1.02f, -0.025f), 0.065f, 0.02f, Vector3.Back, 0, 0);
        }
    }

    // Beds: lavender, marigolds and asters, herbs in rows, roses, cabbages.
    private void FlowerBed(Site site, float size, int variant, Random random)
    {
        float deep = variant == 2 ? 0.62f : 0.36f;
        site.Main.Sheet(new Brush(Coating.Earth, new Color(0.45f, 0.35f, 0.28f)), 4, 2, (u, v) => new Vector3((u - 0.5f) * size, 0.03f + (0.06f * MathF.Sin(v * MathF.PI)), (v - 0.5f) * 2 * deep), Vector3.Up);

        for (float x = (-size * 0.5f) + 0.1f; x < size * 0.5f; x += 0.24f)
        {
            foreach (int side in new[] { -1, 1 })
            {
                site.Main.Lump(new Brush(Coating.Rock, new Color(0.7f, 0.65f, 0.58f)).Varied(random), new Vector3(x, 0.02f, side * deep), new Vector3(0.12f, 0.08f, 0.08f), 0.1f, random.Next(99), 6);
            }
        }

        int rows = variant == 2 ? 3 : 2;

        for (int row = 0; row < rows; row++)
        {
            for (float x = (-size * 0.5f) + 0.2f; x < (size * 0.5f) - 0.1f; x += 0.32f)
            {
                Vector3 foot = new(x + (random.NextSingle() * 0.08f), 0.05f, ((row + 0.5f) / rows * 2 - 1) * (deep - 0.08f));
                int kind = variant == 2 ? row : variant;
                (float tall, Color green, Color? bloom) = kind switch
                {
                    0 => (0.22f, new Color(0.54f, 0.6f, 0.46f), new Color(0.58f, 0.46f, 0.76f)),
                    1 => (0.18f, leaf, whittler.Blooms[random.Next(3)]),
                    3 => (0.3f, leaf, new Color(0.9f, 0.48f, 0.5f)),
                    4 => (0.2f, new Color(0.56f, 0.66f, 0.46f), (Color?)null),
                    _ => (0.26f, new Color(0.62f, 0.66f, 0.5f), new Color(0.94f, 0.86f, 0.5f))
                };
                whittler.Bush(site, foot, tall * (0.85f + (random.NextSingle() * 0.3f)), green, bloom, random);
            }
        }
    }

    private void Barrow(Site site, int variant, Brush wood, Random random)
    {
        site.Main.Slab(wood, new Vector3(0, 0.36f, 0), new Vector3(0.28f, 0.02f, 0.42f), 0.01f);

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Slab(wood.Varied(random), new Vector3(side * 0.31f, 0.48f, 0), new Vector3(0.018f, 0.14f, 0.45f), 0.01f, new Basis(Vector3.Back, side * -0.25f));
            site.Main.Slab(wood.Varied(random), new Vector3(0, 0.48f, side * 0.42f), new Vector3(0.3f, 0.13f, 0.018f), 0.01f);
            site.Main.Beam(wood, new Vector3(side * 0.18f, 0.24f, 0.62f), new Vector3(side * 0.27f, 0.46f, -0.86f), 0.055f, 0.055f, Vector3.Up, 2, 0.012f);
            site.Main.Beam(wood, new Vector3(side * 0.24f, 0, -0.3f), new Vector3(side * 0.24f, 0.36f, -0.26f), 0.05f, 0.05f, Vector3.Back, 3, 0.01f);
        }

        whittler.Wheel(site, new Vector3(0, 0.24f, 0.62f), 0.24f, 6, wood);

        for (int load = 0; load < (variant == 0 ? 3 : 7); load++)
        {
            Vector3 place = new((random.NextSingle() - 0.5f) * 0.3f, 0.42f + (load * 0.03f), (random.NextSingle() - 0.5f) * 0.5f);

            switch (variant)
            {
                case 0:
                    // Parcels.
                    site.Main.Slab(whittler.Paint(new Color(0.78f, 0.62f, 0.42f)).Varied(random), new Vector3(0, 0.46f + (load * 0.15f), (load - 1) * 0.1f), new Vector3(0.2f - (load * 0.03f), 0.075f, 0.24f - (load * 0.05f)), 0.012f, new Basis(Vector3.Up, load * 0.4f));
                    site.Fine.Slab(whittler.Paint(new Color(0.72f, 0.34f, 0.28f)), new Vector3(0, 0.46f + (load * 0.15f), (load - 1) * 0.1f), new Vector3(0.012f, 0.079f, 0.245f - (load * 0.05f)), 0, new Basis(Vector3.Up, load * 0.4f));
                    break;

                case 1:
                    whittler.Bush(site, place, 0.18f, new Color(0.6f, 0.62f, 0.34f), null, random);
                    break;

                default:
                    site.Main.Lump(new Brush(Coating.Rock, colors.Stone).Varied(random), place, new Vector3(0.13f, 0.1f, 0.12f), 0.12f, load, 7);
                    break;
            }
        }
    }

    // A plain chair, a rocking chair, one with arms, and that of a barber.
    private void Chair(Site site, int variant, Brush wood, Random random)
    {
        bool isRocking = variant == 1;
        bool isGrand = variant == 3;
        Site here = isRocking ? site.In(new Transform3D(new Basis(Vector3.Right, -0.09f), new Vector3(0, 0.03f, 0))) : site;
        Brush seat = isGrand ? new Brush(Coating.Canvas, new Color(0.66f, 0.3f, 0.28f)) : wood;
        here.Main.Slab(seat, new Vector3(0, 0.44f, 0), new Vector3(0.23f, isGrand ? 0.06f : 0.022f, 0.22f), 0.014f);

        foreach (int side in new[] { -1, 1 })
        {
            here.Main.Rod(wood, [new(side * 0.2f, 0, 0.19f), new(side * 0.2f, 0.43f, 0.18f)], _ => 0.022f, 5);
            here.Main.Rod(wood, [new(side * 0.2f, 0, -0.2f), new(side * 0.2f, 0.45f, -0.19f), new(side * 0.2f, 0.98f, -0.27f)], _ => 0.022f, 5);

            if (variant > 0)
            {
                here.Main.Rod(wood, [new(side * 0.22f, 0.66f, -0.22f), new(side * 0.24f, 0.65f, 0.2f)], _ => 0.022f, 5);
                here.Main.Rod(wood, [new(side * 0.21f, 0.43f, 0.18f), new(side * 0.24f, 0.65f, 0.19f)], _ => 0.017f, 5);
            }

            if (isRocking)
            {
                here.Main.Rod(wood, [new(side * 0.2f, 0.09f, -0.46f), new(side * 0.2f, 0, -0.18f), new(side * 0.2f, -0.01f, 0.1f), new(side * 0.2f, 0.07f, 0.36f)], _ => 0.024f, 5);
            }
        }

        if (isGrand)
        {
            here.Main.Slab(seat, new Vector3(0, 0.76f, -0.23f), new Vector3(0.2f, 0.24f, 0.045f), 0.03f, new Basis(Vector3.Right, -0.15f));
            here.Main.Slab(seat, new Vector3(0, 1.1f, -0.28f), new Vector3(0.11f, 0.06f, 0.04f), 0.03f);
            return;
        }

        foreach (float high in new[] { 0.62f, 0.78f, 0.93f })
        {
            here.Main.Slab(wood.Varied(random), new Vector3(0, high, -0.2f - ((high - 0.45f) * 0.14f)), new Vector3(0.19f, 0.045f, 0.012f), 0.008f);
        }

        if (isRocking)
        {
            // Knitting that is meant for somebody.
            here.Main.Slab(new Brush(Coating.Canvas, new Color(0.78f, 0.56f, 0.32f)), new Vector3(0.03f, 0.49f, 0.02f), new Vector3(0.15f, 0.03f, 0.15f), 0.014f, new Basis(Vector3.Up, 0.3f));
            here.Fine.Rod(whittler.Paint(colors.Brass), [new(-0.12f, 0.5f, 0.1f), new(0.16f, 0.6f, -0.04f)], _ => 0.007f, 4);
        }
    }

    private void Hopscotch(Site site, Random random)
    {
        Brush chalk = new(Coating.Plain, new Color(0.96f, 0.94f, 0.86f), 0, 0.16f);
        (float X, float Z)[] squares = [(0, 0), (0, 1), (-0.5f, 2), (0.5f, 2), (0, 3), (-0.5f, 4), (0.5f, 4), (0, 5)];
        float cell = 0.42f;

        for (int index = 0; index < squares.Length; index++)
        {
            Vector3 middle = new(squares[index].X * cell, 0, (2.5f - squares[index].Z) * cell);
            site.Main.Slab(new Brush(Coating.Stone, colors.Stone.Darkened(0.12f)).Varied(random), middle + new Vector3(0, -0.02f, 0), new Vector3((cell * 0.5f) - 0.006f, 0.05f, (cell * 0.5f) - 0.006f), 0.014f, null, 0.004f, random.Next(999), Hidden.Below);

            foreach (int side in new[] { -1, 1 })
            {
                site.Main.Slab(chalk, middle + new Vector3(side * cell * 0.44f, 0.031f, 0), new Vector3(0.011f, 0.002f, cell * 0.45f), 0);
                site.Main.Slab(chalk, middle + new Vector3(0, 0.031f, side * cell * 0.44f), new Vector3(cell * 0.45f, 0.002f, 0.011f), 0);
            }

            Site flat = site.In(new Transform3D(new Basis(Vector3.Right, -MathF.PI * 0.5f), middle + new Vector3(0, 0.032f, 0)));
            glazier.Figure(flat, Vector3.Zero, (index + 1) % 10, 0.1f, new Color(0.9f, 0.86f, 0.74f));
        }
    }
}
