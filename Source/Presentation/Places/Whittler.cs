namespace Markwardt.LingeringSky;

/// <summary>Makes the small shapes that turn up in one household after the other: pails, jugs, bushes, ropes, wheels, beasts.</summary>
internal sealed class Whittler
{
    private readonly PlaceColors colors = new();
    private readonly Vector3 outward = Vector3.Back;

    /// <summary>The color of rope.</summary>
    public Color Rope { get; } = new(0.77f, 0.66f, 0.47f);

    /// <summary>The colors of flowers.</summary>
    public IReadOnlyList<Color> Blooms { get; } = [new(0.88f, 0.48f, 0.38f), new(0.64f, 0.54f, 0.78f), new(0.94f, 0.76f, 0.36f), new(0.9f, 0.66f, 0.72f), new(0.94f, 0.9f, 0.8f)];

    /// <summary>The colors things are dyed or painted in.</summary>
    public IReadOnlyList<Color> Dyes { get; } = [new(0.76f, 0.32f, 0.27f), new(0.88f, 0.62f, 0.25f), new(0.36f, 0.53f, 0.62f), new(0.5f, 0.58f, 0.32f), new(0.58f, 0.4f, 0.56f), new(0.92f, 0.82f, 0.56f), new(0.3f, 0.46f, 0.46f)];

    /// <summary>Gets a brush for wood of a color that strays a little.</summary>
    /// <param name="random">What chance is taken from.</param>
    /// <param name="tint">The color, or null for that of walks.</param>
    /// <returns>The brush.</returns>
    public Brush Wood(Random random, Color? tint = null)
        => new Brush(Coating.Wood, tint ?? colors.Walk).Varied(random, 0.1f);

    /// <summary>Gets a brush for something painted, fired or forged in one color.</summary>
    /// <param name="tint">The color.</param>
    /// <param name="light">The light painted on it.</param>
    /// <returns>The brush.</returns>
    public Brush Paint(Color tint, float light = 0)
        => new(Coating.Plain, tint, 0, light);

    /// <summary>Gets the color of wool between the palest and the darkest.</summary>
    /// <param name="share">How dark it is, from zero to one.</param>
    /// <returns>The color.</returns>
    public Color Pale(float share)
        => share < 0.5f ? new Color(0.94f, 0.89f, 0.78f).Lerp(new Color(0.76f, 0.5f, 0.36f), share * 2) : new Color(0.76f, 0.5f, 0.36f).Lerp(new Color(0.34f, 0.26f, 0.32f), (share * 2) - 1);

    /// <summary>Lays the top of something round, with the grain running across all of it.</summary>
    /// <param name="site">Where it is, with its origin below the middle.</param>
    /// <param name="wood">What it is painted with.</param>
    /// <param name="reach">Its radius.</param>
    /// <param name="high">How high up it is.</param>
    public void Top(Site site, Brush wood, float reach, float high)
        => site.Main.Sheet(wood, 20, 2, (u, v) => new Vector3(MathF.Sin(u * MathF.Tau) * reach * v, high, MathF.Cos(u * MathF.Tau) * reach * v), Vector3.Up, (u, v) => new Vector2(MathF.Sin(u * MathF.Tau), MathF.Cos(u * MathF.Tau)) * reach * v, (_, v) => 0.06f - (0.1f * v * v));

    /// <summary>Grows a bush of a few sprays.</summary>
    /// <param name="site">Where it grows.</param>
    /// <param name="foot">Its foot.</param>
    /// <param name="size">Half its height.</param>
    /// <param name="leaf">The color of its leaves.</param>
    /// <param name="bloom">The color of its flowers, or null for none.</param>
    /// <param name="random">What chance is taken from.</param>
    public void Bush(Site site, Vector3 foot, float size, Color leaf, Color? bloom, Random random)
    {
        for (int index = 0; index < 5; index++)
        {
            float turn = (index * 1.257f) + random.NextSingle();
            Vector3 way = new(MathF.Sin(turn), 0.8f, MathF.Cos(turn));
            bool hasBloom = bloom is not null && index % 2 == 0;
            site.Main.Card(hasBloom ? Spray.Flowers : Spray.Bunch, hasBloom ? leaf.Lerp(bloom!.Value, 0.5f) : leaf, foot + new Vector3(0, size * 0.85f, 0) + (way * size * 0.25f), new Vector3(way.Z, 0, -way.X) * size * 0.8f, new Vector3(way.X * 0.25f, 1, way.Z * 0.25f) * size, way.Normalized(), 0.1f + (index * 0.03f), 0.004f, 0.02f, 0.34f);
        }
    }

    /// <summary>Hangs up a bell with its crown at the origin.</summary>
    /// <param name="site">Where it hangs.</param>
    /// <param name="size">The radius of its mouth.</param>
    /// <param name="tint">Its color.</param>
    public void Bell(Site site, float size, Color tint)
    {
        site.Main.Turned(Paint(tint, 0.05f), Vector3.Zero, [new(size * 0.82f, -size * 1.72f), new(size, -size * 1.8f), new(size * 0.8f, -size * 1.4f), new(size * 0.6f, -size * 0.8f), new(size * 0.54f, -size * 0.35f), new(size * 0.3f, -size * 0.12f), new(0, 0)], 12, null, [-0.4f, -0.1f, 0.05f, 0, 0.1f, 0.2f, 0.2f]);
        site.Fine.Lump(Paint(colors.Iron), new Vector3(0, -size * 1.76f, 0), new Vector3(size, size, size) * 0.2f, 0, 1, 6);
    }

    /// <summary>Puts up a rail with balusters.</summary>
    /// <param name="site">Where it stands.</param>
    /// <param name="from">Its foot at its one end.</param>
    /// <param name="to">Its foot at its other end.</param>
    /// <param name="tall">How tall it is.</param>
    /// <param name="wood">What it is made of.</param>
    /// <param name="random">What chance is taken from.</param>
    public void Rail(Site site, Vector3 from, Vector3 to, float tall, Brush wood, Random random)
    {
        Vector3 way = to - from;
        Vector3 face = new Vector3(way.Z, 0, -way.X).Normalized();
        Vector3 up = new(0, tall, 0);
        site.Main.Beam(wood, from + up, to + up, 0.09f, 0.07f, Vector3.Up, 1, 0.02f);
        site.Main.Beam(wood, from + (up * 0.14f), to + (up * 0.14f), 0.07f, 0.05f, face, 2);

        foreach (Vector3 end in new[] { from, to })
        {
            site.Main.Beam(wood, end, end + up + new Vector3(0, 0.08f, 0), 0.1f, 0.1f, face, 3, 0.02f);
        }

        int count = Math.Max((int)(way.Length() / 0.3f), 1);

        for (int index = 1; index < count; index++)
        {
            Vector3 foot = from + (way * index / count);
            site.Main.Beam(wood.Varied(random, 0.08f), foot + (up * 0.14f), foot + (up * 0.98f), index % 2 == 0 ? 0.085f : 0.05f, 0.03f, face, 0, 0);
        }
    }

    /// <summary>Makes a pail.</summary>
    /// <param name="site">Where it stands.</param>
    /// <param name="foot">Its foot.</param>
    /// <param name="size">A factor on its size, where one is 29 centimeters tall.</param>
    /// <param name="brush">What it is made of.</param>
    /// <param name="full">The color of what is in it, or null for nothing.</param>
    public void Pail(Site site, Vector3 foot, float size, Brush brush, Color? full = null)
    {
        site.Main.Turned(brush, foot, [new(0.115f * size, 0), new(0.15f * size, 0.29f * size), new(0.13f * size, 0.29f * size), new(0.12f * size, 0.18f * size)], 9, null, [-0.2f, 0.1f, 0.1f, -0.4f]);
        site.Main.Turned(Paint(full ?? brush.Tint.Darkened(0.4f)), foot, [new(0.13f * size, 0.21f * size), new(0, 0.23f * size)], 9);
        site.Fine.Rod(Paint(colors.Iron), [foot + new Vector3(-0.145f * size, 0.27f * size, 0), foot + new Vector3(-0.09f * size, 0.42f * size, 0), foot + new Vector3(0.09f * size, 0.42f * size, 0), foot + new Vector3(0.145f * size, 0.27f * size, 0)], _ => 0.008f, 4, false);
    }

    /// <summary>Weaves a basket.</summary>
    /// <param name="site">Where it stands.</param>
    /// <param name="foot">Its foot.</param>
    /// <param name="round">Its radius at the rim.</param>
    /// <param name="tall">Its height.</param>
    /// <param name="random">What chance is taken from.</param>
    /// <param name="full">The color of what is in it, or null for nothing.</param>
    public void Basket(Site site, Vector3 foot, float round, float tall, Random random, Color? full = null)
    {
        site.Main.Turned(new Brush(Coating.Thatch, new Color(0.76f, 0.6f, 0.4f)).Varied(random), foot, [new(round * 0.74f, 0), new(round * 0.96f, tall * 0.86f), new(round, tall), new(round * 0.88f, tall), new(round * 0.8f, tall * 0.6f)], 10, null, [-0.3f, 0, 0.16f, 0.1f, -0.4f]);
        site.Main.Turned(Paint(full ?? new Color(0.45f, 0.35f, 0.26f), full is null ? -0.3f : 0.05f), foot, [new(round * 0.86f, tall * 0.78f), new(round * 0.4f, tall * (full is null ? 0.7f : 1.05f)), new(0, tall * (full is null ? 0.7f : 1.1f))], 9);
    }

    /// <summary>Turns a jug, a pot or a bottle.</summary>
    /// <param name="site">Where it stands.</param>
    /// <param name="foot">Its foot.</param>
    /// <param name="tall">Its height.</param>
    /// <param name="tint">Its color.</param>
    /// <param name="form">Zero for a jug, one for a bowl, two for a bottle, three for a jar.</param>
    /// <param name="shine">How much it glows when the lamps are lit.</param>
    public void Jug(Site site, Vector3 foot, float tall, Color tint, int form, float shine = 0)
    {
        Vector2[] outline = (form % 4) switch
        {
            1 => [new(0.3f, 0), new(0.62f, 0.4f), new(0.66f, 0.5f), new(0.58f, 0.5f), new(0, 0.2f)],
            2 => [new(0.22f, 0), new(0.24f, 0.5f), new(0.09f, 0.7f), new(0.08f, 0.94f), new(0.11f, 1), new(0, 1)],
            3 => [new(0.3f, 0), new(0.33f, 0.72f), new(0.26f, 0.8f), new(0.29f, 0.84f), new(0.27f, 1), new(0, 1)],
            _ => [new(0.2f, 0), new(0.38f, 0.32f), new(0.36f, 0.56f), new(0.18f, 0.82f), new(0.24f, 1), new(0.16f, 0.98f), new(0, 0.8f)]
        };
        site.Main.Turned(new Brush(Coating.Plain, tint, shine, 0.05f), foot, [.. outline.Select(point => point * tall)], 9);

        if (form % 4 == 0)
        {
            site.Fine.Rod(Paint(tint), [foot + (new Vector3(0.2f, 0.9f, 0) * tall), foot + (new Vector3(0.5f, 0.78f, 0) * tall), foot + (new Vector3(0.36f, 0.42f, 0) * tall)], _ => 0.045f * tall, 5, false);
        }
    }

    /// <summary>Lays a coil of rope.</summary>
    /// <param name="site">Where it lies or hangs.</param>
    /// <param name="middle">Its middle.</param>
    /// <param name="radius">Its radius.</param>
    /// <param name="turns">How many turns it has.</param>
    /// <param name="isHung">Whether it hangs in the plane of a wall instead of lying.</param>
    /// <param name="tint">Its color, or null for that of rope.</param>
    public void Coil(Site site, Vector3 middle, float radius, int turns, bool isHung, Color? tint = null)
    {
        for (int turn = 0; turn < turns; turn++)
        {
            float own = isHung ? radius * (1 - (turn * 0.13f)) : radius;
            float off = isHung ? 0.012f * (turn % 2) : turn * 0.055f;
            Brush brush = Paint(tint ?? Rope, (turn % 2 * 0.12f) - 0.05f);
            site.Main.Rod(brush, [.. Enumerable.Range(0, 13).Select(index => index * MathF.Tau / 12).Select(angle => middle + (isHung ? new Vector3(MathF.Sin(angle) * own * 0.86f, (MathF.Cos(angle) * own * 1.12f) - (turn * 0.02f), off) : new Vector3(MathF.Sin(angle) * own, off, MathF.Cos(angle) * own)))], _ => 0.028f, 5, false);
        }
    }

    /// <summary>Makes a wheel with spokes, whose axle runs along X.</summary>
    /// <param name="site">Where it is.</param>
    /// <param name="middle">Its middle.</param>
    /// <param name="radius">Its radius.</param>
    /// <param name="spokes">How many spokes it has.</param>
    /// <param name="wood">What it is made of.</param>
    public void Wheel(Site site, Vector3 middle, float radius, int spokes, Brush wood)
    {
        Site here = site.In(new Transform3D(new Basis(Vector3.Back, MathF.PI * 0.5f), middle));
        float rim = MathF.Min(radius * 0.18f, 0.07f);
        here.Main.Turned(wood, Vector3.Zero, [new(radius - rim, -0.028f), new(radius, -0.028f), new(radius, 0.028f), new(radius - rim, 0.028f), new(radius - rim, -0.028f)], 14);
        here.Main.Turned(wood, Vector3.Zero, [new(0, -0.06f), new(rim, -0.05f), new(rim, 0.05f), new(0, 0.06f)], 7);

        for (int spoke = 0; spoke < spokes; spoke++)
        {
            float turn = spoke * MathF.Tau / spokes;
            Vector3 way = new(MathF.Sin(turn), 0, MathF.Cos(turn));
            here.Main.Rod(wood, [way * rim * 0.8f, way * (radius - (rim * 0.7f))], _ => 0.018f, 4, false);
        }
    }

    /// <summary>Hangs up a piece of cloth or paper by its upper edge, which lies along X at the origin.</summary>
    /// <param name="site">Where it hangs.</param>
    /// <param name="brush">What it is.</param>
    /// <param name="wide">Its width.</param>
    /// <param name="tall">Its length.</param>
    /// <param name="fold">What tells its folds from those of the next.</param>
    /// <param name="sway">How far the wind moves its lower edge.</param>
    public void Cloth(Site site, Brush brush, float wide, float tall, float fold, float sway = 0.1f)
        => site.Main.Sheet(brush, Math.Max((int)(wide / 0.16f), 2), Math.Max((int)(tall / 0.4f), 1), (u, v) => new Vector3((u - 0.5f) * wide * (1 - (v * 0.04f)), -v * tall * (1 + (0.03f * MathF.Sin((u * 8) + fold))), 0.035f * v * MathF.Sin((u * 11) + fold)), outward, null, (u, v) => (0.14f * MathF.Sin((u * 11) + fold) * v) - (0.1f * v), true, null, (_, v) => -0.002f - (sway * v * v));

    /// <summary>Makes a box of boards that is open at the top.</summary>
    /// <param name="site">Where it stands, with its foot at the origin.</param>
    /// <param name="half">Half its width, its height and half its depth.</param>
    /// <param name="wood">What it is made of.</param>
    /// <param name="fill">The color of what is in it.</param>
    public void Trough(Site site, Vector3 half, Brush wood, Color fill)
    {
        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Slab(wood, new Vector3(0, half.Y * 0.5f, side * (half.Z - 0.015f)), new Vector3(half.X, half.Y * 0.5f, 0.018f), 0.01f, new Basis(Vector3.Right, side * 0.06f));
            site.Main.Slab(wood.Lit(-0.05f), new Vector3(side * (half.X - 0.015f), half.Y * 0.5f, 0), new Vector3(0.018f, half.Y * 0.5f, half.Z - 0.02f), 0.01f);
        }

        site.Main.Plate(new Brush(Coating.Earth, fill), new Vector3(-half.X, half.Y * 0.84f, -half.Z), new Vector3(half.X, half.Y * 0.84f, -half.Z), new Vector3(half.X, half.Y * 0.84f, half.Z), new Vector3(-half.X, half.Y * 0.84f, half.Z), Vector3.Up);
    }

    /// <summary>Makes a duck that sits, looking toward positive Z.</summary>
    /// <param name="site">Where it sits.</param>
    /// <param name="tint">Its color.</param>
    /// <param name="head">The color of its head.</param>
    public void Duck(Site site, Color tint, Color head)
    {
        site.Main.Lump(Paint(tint), new Vector3(0, 0.1f, 0), new Vector3(0.1f, 0.1f, 0.18f), 0, 1, 8);
        site.Main.Lump(Paint(tint.Darkened(0.15f)), new Vector3(0, 0.15f, -0.16f), new Vector3(0.05f, 0.035f, 0.09f), 0, 2, 6);
        site.Main.Lump(Paint(head), new Vector3(0, 0.27f, 0.12f), new Vector3(0.052f, 0.056f, 0.065f), 0, 3, 7);
        site.Main.Rod(Paint(head), [new(0, 0.14f, 0.1f), new(0, 0.26f, 0.12f)], share => 0.05f - (share * 0.012f), 6, false);
        site.Main.Lump(Paint(new Color(0.88f, 0.62f, 0.26f)), new Vector3(0, 0.255f, 0.195f), new Vector3(0.028f, 0.012f, 0.04f), 0, 4, 6);
    }

    /// <summary>Makes a beast on four legs that looks toward positive Z.</summary>
    /// <param name="site">Where it stands.</param>
    /// <param name="coat">The color of its coat.</param>
    /// <param name="face">The color of its face and legs.</param>
    /// <param name="isWoolly">Whether it is a sheep rather than a goat.</param>
    public void Beast(Site site, Color coat, Color face, bool isWoolly)
    {
        site.Main.Lump(Paint(coat), new Vector3(0, 0.56f, -0.04f), new Vector3(isWoolly ? 0.26f : 0.17f, isWoolly ? 0.25f : 0.18f, 0.4f), isWoolly ? 0.14f : 0.02f, 3, isWoolly ? 11 : 9);

        foreach ((int x, int z) in new[] { (-1, -1), (-1, 1), (1, -1), (1, 1) })
        {
            site.Main.Rod(Paint(face, -0.1f), [new(x * 0.1f, 0.48f, (z * 0.24f) - 0.03f), new(x * 0.11f, 0.24f, (z * 0.25f) - 0.05f), new(x * 0.11f, 0, z * 0.25f)], share => 0.05f - (share * 0.02f), 6, false);
        }

        site.Main.Rod(Paint(isWoolly ? coat : face), [new(0, 0.62f, 0.28f), new(0, 0.8f, 0.44f)], share => 0.11f - (share * 0.035f), 7, false);
        site.Main.Lump(Paint(face), new Vector3(0, 0.83f, 0.54f), new Vector3(0.066f, 0.078f, 0.14f), 0, 2, 8, 0, new Basis(Vector3.Right, 0.4f));

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Lump(Paint(face, -0.1f), new Vector3(side * 0.11f, 0.87f, 0.46f), new Vector3(0.07f, 0.022f, 0.035f), 0, 4, 6);
            site.Fine.Lump(Paint(new Color(0.12f, 0.1f, 0.12f)), new Vector3(side * 0.062f, 0.87f, 0.58f), new Vector3(0.012f, 0.016f, 0.016f), 0, 5, 5);

            if (!isWoolly)
            {
                site.Main.Rod(Paint(new Color(0.55f, 0.48f, 0.4f)), [new(side * 0.035f, 0.9f, 0.46f), new(side * 0.06f, 1.05f, 0.38f), new(side * 0.09f, 1.1f, 0.27f)], share => 0.022f * (1 - (share * 0.7f)), 5);
            }
        }

        if (!isWoolly)
        {
            site.Main.Lump(Paint(coat, 0.1f), new Vector3(0, 0.7f, 0.6f), new Vector3(0.025f, 0.09f, 0.03f), 0.1f, 6, 6);
        }

        site.Main.Rod(Paint(coat), [new(0, 0.66f, -0.4f), new(0.02f, isWoolly ? 0.5f : 0.76f, -0.5f)], share => 0.04f * (1 - (share * 0.6f)), 5);
    }

    /// <summary>Makes a cat that sits or lies.</summary>
    /// <param name="site">Where it is.</param>
    /// <param name="tint">Its color.</param>
    /// <param name="isLying">Whether it lies.</param>
    public void Cat(Site site, Color tint, bool isLying)
    {
        Brush coat = Paint(tint);
        Vector3 head = isLying ? new Vector3(0.06f, 0.13f, 0.17f) : new Vector3(0, 0.33f, 0.07f);
        site.Main.Lump(coat, isLying ? new Vector3(0, 0.08f, 0) : new Vector3(0, 0.13f, 0), isLying ? new Vector3(0.12f, 0.085f, 0.2f) : new Vector3(0.095f, 0.17f, 0.12f), 0.02f, 1, 8);
        site.Main.Lump(coat.Lit(0.08f), head, new Vector3(0.066f, 0.058f, 0.06f), 0, 2, 8);

        foreach (int side in new[] { -1, 1 })
        {
            site.Main.Turned(coat, head + new Vector3(side * 0.038f, 0.036f, 0), [new(0.024f, 0), new(0, 0.05f)], 4);
        }

        site.Main.Rod(coat.Lit(-0.08f), isLying ? [new(-0.05f, 0.04f, -0.17f), new(0.1f, 0.03f, -0.19f), new(0.17f, 0.03f, -0.06f)] : [new(0, 0.05f, -0.1f), new(0.13f, 0.03f, -0.1f), new(0.17f, 0.03f, 0.04f)], share => 0.024f - (share * 0.008f), 5);

        if (!isLying)
        {
            foreach (int side in new[] { -1, 1 })
            {
                site.Main.Rod(coat, [new(side * 0.035f, 0.2f, 0.07f), new(side * 0.038f, 0, 0.12f)], _ => 0.022f, 5);
            }
        }
    }

    /// <summary>Makes a fish that hangs by its tail.</summary>
    /// <param name="site">Where it hangs.</param>
    /// <param name="tail">Its tail.</param>
    /// <param name="length">Its length.</param>
    /// <param name="tint">Its color.</param>
    public void Fish(Site site, Vector3 tail, float length, Color tint)
    {
        site.Main.Lump(Paint(tint, 0.05f), tail - new Vector3(0, length * 0.56f, 0), new Vector3(length * 0.09f, length * 0.42f, length * 0.17f), 0, 1, 7);
        site.Main.Sheet(Paint(tint, -0.1f), 1, 1, (u, v) => tail + new Vector3(0, -length * 0.2f * v, (u - 0.5f) * length * 0.36f * (1 - (v * 0.7f))), Vector3.Right, null, null, true);
    }
}
