namespace Markwardt.LingeringSky;

/// <summary>Scatters what lies on a beach: pebbles in drifts, shells, sticks the water has worn smooth, and weed along the line it last reached.</summary>
/// <param name="plan">The place.</param>
/// <param name="terrain">Its land.</param>
/// <param name="land">Knows where there is sand.</param>
/// <param name="extents">How many meters each picture covers, by its number.</param>
internal sealed class Beachcomber(ScenePlan plan, Terrain terrain, Landscaper land, IReadOnlyList<Vector2> extents)
{
    private readonly float tide = 0.2f;
    private readonly float reach = 48;
    private readonly Weave weave = new(23);
    private readonly Color[] stones = [new(0.66f, 0.62f, 0.57f), new(0.52f, 0.54f, 0.57f), new(0.76f, 0.68f, 0.56f), new(0.6f, 0.49f, 0.41f), new(0.82f, 0.79f, 0.72f)];
    private readonly Color[] shells = [new(0.93f, 0.85f, 0.74f), new(0.87f, 0.68f, 0.58f), new(0.8f, 0.78f, 0.78f)];

    /// <summary>Scatters it over a square.</summary>
    /// <param name="corner">The corner with the least X and Z.</param>
    /// <param name="size">How wide it is.</param>
    /// <returns>What lies there.</returns>
    public IEnumerable<ScenePart> Strew(Vector2 corner, int size)
    {
        Random random = new((int)((corner.X * 57) + (corner.Y * 3)) + 91);
        (Crowd Lying, Func<Carver> Shape, bool IsLeaf)[] kinds =
        [
            (new Crowd(), () => Pebbles(1), false), (new Crowd(), () => Pebbles(2), false), (new Crowd(), Shell, false), (new Crowd(), Stick, false), (new Crowd(), Weed, true)
        ];

        for (int index = 0; index < size * size * 1.5f; index++)
        {
            Vector2 place = corner + (new Vector2(random.NextSingle(), random.NextSingle()) * size);
            float height = terrain.Height(place.X, place.Y);
            float above = height - (plan.Water ?? 0);
            float chance = random.NextSingle();

            if (above < -0.35f || above > 1.1f || !plan.Bounds.HasPoint(place) || land.Sandy(place) < 0.5f)
            {
                continue;
            }

            float drift = weave.Deep(place.X * 0.17f, place.Y * 0.17f, 64, 64);
            bool isTide = MathF.Abs(above - tide - (drift * 0.08f)) < 0.05f;
            int kind = isTide && chance < 0.42f ? 4 : chance < 0.3f + (drift * 0.7f) ? index % 2 : chance > 0.985f ? 3 : chance > 0.955f ? 2 : -1;

            if (kind < 0)
            {
                continue;
            }

            Vector3 slope = new Vector3(terrain.Height(place.X - 0.4f, place.Y) - terrain.Height(place.X + 0.4f, place.Y), 0.8f, terrain.Height(place.X, place.Y - 0.4f) - terrain.Height(place.X, place.Y + 0.4f)).Normalized();
            Basis lie = new Basis(new Quaternion(Vector3.Up, slope)) * new Basis(Vector3.Up, random.NextSingle() * MathF.Tau);
            Color tint = kind switch
            {
                2 => shells[random.Next(shells.Length)],
                3 => new Color(0.72f, 0.65f, 0.56f).Darkened(random.NextSingle() * 0.2f),
                4 => new Color(0.38f, 0.42f, 0.24f).Lerp(new Color(0.5f, 0.38f, 0.26f), random.NextSingle()),
                _ => stones[random.Next(stones.Length)].Darkened(random.NextSingle() * 0.12f)
            };
            float scale = 0.7f + (random.NextSingle() * 0.7f);
            kinds[kind].Lying.Add(new Transform3D(lie.Scaled(Vector3.One * scale), new Vector3(place.X, height - 0.008f, place.Y)), tint);
        }

        foreach ((Crowd lying, Func<Carver> shape, bool isLeaf) in kinds)
        {
            if (lying.Count > 0)
            {
                Carver carver = shape();
                yield return new ScenePart(isLeaf ? PaintKind.Foliage : PaintKind.Scenery, isLeaf ? carver.Leaf : carver.Solid) { Crowd = lying, Reach = reach, HasShadow = false };
            }
        }
    }

    private Carver Pebbles(int seed)
    {
        Carver carver = new(Transform3D.Identity, extents);
        Random random = new(seed);

        for (int index = 0; index < 5; index++)
        {
            float turn = index * 2.4f;
            float far = index * 0.055f;
            float size = 0.034f + (random.NextSingle() * random.NextSingle() * 0.085f);
            carver.Lump(new Brush(Coating.Plain, Colors.White.Darkened(random.NextSingle() * 0.22f), 0, 0.04f), new Vector3(MathF.Sin(turn) * far, size * 0.24f, MathF.Cos(turn) * far), new Vector3(size, size * 0.55f, size * (0.7f + (random.NextSingle() * 0.4f))), 0.1f, index + (seed * 9), 5);
        }

        return carver;
    }

    private Carver Shell()
    {
        Carver carver = new(Transform3D.Identity, extents);
        carver.Sheet(new Brush(Coating.Plain, Colors.White, 0, 0.1f), 6, 2, (u, v) =>
        {
            float turn = (u - 0.5f) * 2.3f;
            return new Vector3(MathF.Sin(turn) * v * 0.075f, (0.034f * MathF.Sin(v * MathF.PI * 0.85f)) + (0.004f * MathF.Cos(u * 38) * v), MathF.Cos(turn) * v * 0.075f);
        }, Vector3.Up, null, (u, v) => (0.22f * MathF.Cos(u * 38)) - (0.2f * (1 - v)), true);
        return carver;
    }

    private Carver Stick()
    {
        Carver carver = new(Transform3D.Identity, extents);
        Brush wood = new(Coating.Bark, Colors.White, 0, 0.12f);
        carver.Rod(wood, [new(-0.52f, 0.03f, 0), new(-0.15f, 0.06f, 0.06f), new(0.2f, 0.05f, 0.02f), new(0.6f, 0.09f, 0.12f)], share => 0.046f * (1 - (share * 0.6f)), 6);
        carver.Rod(wood, [new(0.1f, 0.05f, 0.03f), new(0.24f, 0.1f, -0.16f), new(0.3f, 0.12f, -0.26f)], share => 0.026f * (1 - (share * 0.7f)), 5);
        return carver;
    }

    // Weed the water has dropped lies flat, in a tangle of two sprays.
    private Carver Weed()
    {
        Carver carver = new(Transform3D.Identity, extents);
        carver.Card(Spray.Waterweed, Colors.White, new Vector3(0, 0.025f, 0), new Vector3(0.2f, 0, 0.03f), new Vector3(-0.05f, 0.012f, 0.36f), Vector3.Up, -0.1f, 0, 0, 0);
        carver.Card(Spray.Waterweed, Colors.White, new Vector3(0.12f, 0.035f, 0.05f), new Vector3(0.05f, 0, 0.18f), new Vector3(0.34f, 0.01f, -0.1f), Vector3.Up, 0.05f, 0, 0, 0);
        return carver;
    }
}
