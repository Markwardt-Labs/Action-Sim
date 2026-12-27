namespace Markwardt.LingeringSky;

/// <summary>Knows what people put into their windows, and what is painted, drawn or written in the town.</summary>
internal sealed class ShowBook
{
    private readonly PlaceColors colors = new();
    private readonly Whittler whittler = new();
    private readonly Glazier glazier = new();
    private readonly Vector3 outward = Vector3.Back;

    /// <summary>What is written on boards at the houses.</summary>
    public IReadOnlyList<string> Notices { get; } = ["Lemonade", "Advice", "Haircuts", "Rooms", "Yours?", "Tea", "Pots", "Knock twice", "Mind the step", "Eggs", "Baskets", "Keys", "Bread", "Warm water"];

    /// <summary>Puts something into a window.</summary>
    /// <param name="site">The frame of the window, with its origin in the middle of its sill.</param>
    /// <param name="half">Half the width and half the height of its glass.</param>
    /// <param name="variant">What is shown.</param>
    /// <param name="random">What chance is taken from.</param>
    public void Build(Site site, Vector2 half, int variant, Random random)
    {
        switch (variant)
        {
            case 1:
                Loom(site, half, random);
                break;

            case 2:
                DressForm(site.In(new Vector3(-half.X * 0.45f, 0, 0.06f)), Math.Min(half.Y * 1.75f, 1.05f));

                for (int bolt = 0; bolt < 3; bolt++)
                {
                    site.Main.Rod(new Brush(Coating.Canvas, whittler.Dyes[(bolt * 2) + 1]), [new(half.X * 0.05f, 0.08f + (bolt * 0.13f), 0.06f), new(half.X * 0.92f, 0.08f + (bolt * 0.13f), 0.06f)], _ => 0.065f, 8);
                }

                break;

            case 3:
                // Shelves of ledgers.
                for (int shelf = 0; shelf < 3; shelf++)
                {
                    float y = 0.03f + (shelf * half.Y * 0.64f);
                    site.Main.Slab(whittler.Wood(random), new Vector3(0, y, 0.01f), new Vector3(half.X, 0.012f, 0.04f), 0);

                    for (float x = -half.X + 0.04f; x < half.X - 0.03f; x += 0.052f)
                    {
                        float tall = half.Y * (0.36f + (random.NextSingle() * 0.18f));
                        site.Main.Slab(whittler.Paint(new[] { new Color(0.62f, 0.32f, 0.28f), new Color(0.36f, 0.46f, 0.44f), new Color(0.72f, 0.56f, 0.34f), new Color(0.44f, 0.36f, 0.42f) }[random.Next(4)]), new Vector3(x, y + (tall * 0.5f), 0.012f), new Vector3(0.022f, tall * 0.5f, 0.026f), 0, new Basis(outward, random.NextSingle() < 0.12f ? 0.2f : 0), hidden: Hidden.Back);
                    }
                }

                break;

            case 4:
                for (int bottle = 0; bottle < (int)(half.X * 9); bottle++)
                {
                    float x = (((bottle + 0.5f) / (int)(half.X * 9)) - 0.5f) * half.X * 1.9f;
                    whittler.Jug(site, new Vector3(x, 0, 0.05f), 0.2f + (random.NextSingle() * 0.2f), new[] { new Color(0.42f, 0.64f, 0.5f), new Color(0.5f, 0.62f, 0.74f), new Color(0.76f, 0.56f, 0.32f), new Color(0.66f, 0.4f, 0.42f) }[bottle % 4], bottle % 3 == 1 ? 3 : 2, 0.5f);
                }

                break;

            case 5:
                // A globe that has only the town on it.
                site.Main.Turned(whittler.Wood(random), new Vector3(0, 0, 0.09f), [new(0.1f, 0), new(0.03f, 0.04f), new(0.025f, 0.12f)], 8);
                site.Main.Lump(whittler.Paint(new Color(0.46f, 0.62f, 0.68f), 0.08f), new Vector3(0, 0.29f, 0.09f), Vector3.One * 0.18f, 0, 1, 14);
                site.Main.Lump(whittler.Paint(new Color(0.62f, 0.66f, 0.38f), 0.1f), new Vector3(0.02f, 0.33f, 0.13f), new Vector3(0.12f, 0.1f, 0.15f), 0.12f, 6, 10);
                site.Main.Slab(whittler.Paint(new Color(0.82f, 0.42f, 0.32f)), new Vector3(0.03f, 0.36f, 0.27f), new Vector3(0.02f, 0.02f, 0.02f), 0);
                break;

            case 6:
                for (int ball = 0; ball < 5; ball++)
                {
                    site.Main.Lump(new Brush(Coating.Plain, new[] { new Color(0.42f, 0.66f, 0.62f), new Color(0.5f, 0.64f, 0.78f), new Color(0.88f, 0.7f, 0.36f) }[ball % 3], 0.8f, 0.24f), new Vector3((ball - 2) * half.X * 0.38f, half.Y * (0.7f + (ball % 2 * 0.5f)), 0.08f), Vector3.One * (0.085f + (ball % 3 * 0.015f)), 0, ball, 10);
                    site.Fine.Rod(whittler.Paint(whittler.Rope), [new((ball - 2) * half.X * 0.38f, half.Y * (0.7f + (ball % 2 * 0.5f)), 0.08f), new((ball - 2) * half.X * 0.38f, half.Y * 2, 0.06f)], _ => 0.005f, 3, false);
                }

                break;

            case 7:
                for (int map = 0; map < Math.Max((int)(half.X * 2.6f), 1); map++)
                {
                    int count = Math.Max((int)(half.X * 2.6f), 1);
                    Site sheet = site.In(new Transform3D(new Basis(outward, (random.NextSingle() - 0.5f) * 0.14f), new Vector3((((map + 0.5f) / count) - 0.5f) * half.X * 1.9f, half.Y * (0.9f + (map % 2 * 0.2f)), 0.002f)));
                    glazier.Figure(sheet, Vector3.Zero, 15, MathF.Min(half.Y * 0.62f, half.X * 0.9f / count * 1.2f), new Color(0.95f, 0.9f, 0.76f));
                }

                break;

            case 8:
                whittler.Pail(site, new Vector3(-half.X * 0.5f, 0, 0.12f), 0.7f, whittler.Paint(new Color(0.9f, 0.84f, 0.5f)), new Color(0.94f, 0.82f, 0.4f));

                for (int cup = 0; cup < 4; cup++)
                {
                    whittler.Jug(site, new Vector3((cup * 0.13f) - (half.X * 0.05f), 0, 0.14f), 0.12f, new Color(0.9f, 0.88f, 0.78f), 3);
                }

                break;

            case 9:
                foreach (int side in new[] { -1, 0, 1 })
                {
                    whittler.Bush(site, new Vector3(side * half.X * 0.6f, 0.06f, 0.1f), 0.15f, new Color(0.46f, 0.57f, 0.3f), whittler.Blooms[(side + 1) % 5], random);
                    whittler.Jug(site, new Vector3(side * half.X * 0.6f, 0, 0.1f), 0.13f, new Color(0.76f, 0.46f, 0.34f), 1);
                }

                break;

            case 10:
                for (int loaf = 0; loaf < (int)(half.X * 8); loaf++)
                {
                    float x = (((loaf + 0.5f) / (int)(half.X * 8)) - 0.5f) * half.X * 1.8f;
                    site.Main.Lump(whittler.Paint(new Color(0.84f, 0.58f, 0.3f), 0.06f).Varied(random), new Vector3(x, 0.07f + (loaf % 2 * 0.26f), 0.05f), new Vector3(0.1f, 0.065f, 0.055f), 0.05f, loaf, 8);
                }

                site.Main.Slab(whittler.Wood(random), new Vector3(0, 0.26f, 0.03f), new Vector3(half.X, 0.012f, 0.06f), 0);
                break;

            default:
                break;
        }
    }

    /// <summary>Paints the mere, which nobody has painted twice in the same way.</summary>
    /// <param name="site">The frame of the canvas, with its origin in its middle.</param>
    /// <param name="half">Half its width and half its height.</param>
    /// <param name="variant">Which of the days it is.</param>
    /// <param name="wood">What its frame is made of.</param>
    public void Mere(Site site, Vector2 half, int variant, Brush wood)
    {
        (Color sky, Color far, Color water) = (variant % 6) switch
        {
            1 => (new Color(0.92f, 0.68f, 0.46f), new Color(0.6f, 0.44f, 0.46f), new Color(0.76f, 0.54f, 0.46f)),
            2 => (new Color(0.66f, 0.74f, 0.8f), new Color(0.46f, 0.54f, 0.5f), new Color(0.44f, 0.58f, 0.66f)),
            3 => (new Color(0.86f, 0.84f, 0.78f), new Color(0.7f, 0.72f, 0.7f), new Color(0.76f, 0.79f, 0.78f)),
            4 => (new Color(0.4f, 0.44f, 0.6f), new Color(0.26f, 0.3f, 0.42f), new Color(0.32f, 0.38f, 0.54f)),
            5 => (new Color(0.95f, 0.86f, 0.62f), new Color(0.62f, 0.62f, 0.4f), new Color(0.62f, 0.76f, 0.72f)),
            _ => (new Color(0.8f, 0.84f, 0.8f), new Color(0.52f, 0.6f, 0.46f), new Color(0.5f, 0.66f, 0.68f))
        };
        site.Main.Slab(wood, new Vector3(0, 0, -0.012f), new Vector3(half.X + 0.02f, half.Y + 0.02f, 0.014f), 0.006f);
        site.Main.Sheet(whittler.Paint(Colors.White), 6, 7, (u, v) => new Vector3(((u * 2) - 1) * half.X, (1 - (v * 2)) * half.Y, 0.006f), outward, null, null, false, (u, v) => v < 0.36f + (0.04f * MathF.Sin(u * 7)) ? sky.Lightened(v * 0.3f) : v < 0.52f ? far : water.Lerp(sky, 0.4f * MathF.Abs(MathF.Sin((u * 9) + (v * 23)))));
    }

    /// <summary>Makes a dress form with something on it.</summary>
    /// <param name="site">Where it stands.</param>
    /// <param name="tall">Its height.</param>
    public void DressForm(Site site, float tall)
    {
        site.Main.Turned(new Brush(Coating.Canvas, new Color(0.62f, 0.34f, 0.4f)), Vector3.Zero, [new(0.24f * tall, 0.06f * tall), new(0.17f * tall, 0.3f * tall), new(0.1f * tall, 0.5f * tall), new(0.16f * tall, 0.68f * tall), new(0.14f * tall, 0.82f * tall)], 10);
        site.Main.Turned(new Brush(Coating.Canvas, new Color(0.88f, 0.8f, 0.66f)), Vector3.Zero, [new(0.14f * tall, 0.82f * tall), new(0.05f * tall, 0.9f * tall), new(0.05f * tall, 0.97f * tall), new(0, 0.98f * tall)], 9);
        site.Main.Turned(whittler.Paint(colors.Brass), Vector3.Zero, [new(0.105f * tall, 0.49f * tall), new(0.105f * tall, 0.53f * tall)], 10);
    }

    // A cloth that is never finished, with the frame it is on.
    private void Loom(Site site, Vector2 half, Random random)
    {
        Brush wood = whittler.Wood(random);

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Slab(wood, new Vector3(side * half.X * 0.8f, half.Y, 0.02f), new Vector3(0.03f, half.Y * 0.94f, 0.03f), 0.008f);
        }

        site.Main.Rod(wood, [new(-half.X * 0.84f, half.Y * 1.72f, 0.03f), new(half.X * 0.84f, half.Y * 1.72f, 0.03f)], _ => 0.034f, 7);
        site.Main.Sheet(new Brush(Coating.Canvas, Colors.White, 0, 0.05f), 12, 8, (u, v) => new Vector3(((u * 2) - 1) * half.X * 0.74f, 0.05f + (v * half.Y * 1.05f), 0.02f), outward, null, null, false, (u, v) => v switch
        {
            < 0.2f => new Color(0.42f, 0.58f, 0.64f),
            < 0.6f => ((int)(u * 12) % 3, v) switch { (0, < 0.45f) => new Color(0.88f, 0.76f, 0.58f), (1, < 0.5f) => new Color(0.78f, 0.42f, 0.3f), _ => new Color(0.52f, 0.58f, 0.34f) },
            < 0.8f => new Color(0.6f, 0.62f, 0.36f),
            _ => new Color(0.88f, 0.82f, 0.68f)
        });

        for (int warp = 0; warp < 14; warp++)
        {
            float x = ((warp / 13f * 2) - 1) * half.X * 0.72f;
            site.Fine.Rod(whittler.Paint(new Color(0.93f, 0.88f, 0.76f)), [new(x, half.Y * 1.08f, 0.02f), new(x, half.Y * 1.7f, 0.03f)], _ => 0.004f, 3, false);
        }
    }
}
