namespace Markwardt.LingeringSky;

/// <summary>
/// The woods around Lullmere. They close the town in from shore to shore on both sides of the inlet, and only three lanes lead into
/// them, each to a place where the ground folds.
/// </summary>
internal sealed class ForestPlan
{
    private readonly Terrain terrain;
    private readonly Outline[] lanes;
    private readonly Rect2 area = new(-230, -200, 460, 270);
    private readonly float passage = 2.4f;
    private readonly float wall = 1.6f;
    private readonly float deepest = -1.25f;
    private readonly Forest shape;

    // The edges of the woods, which run on through the shallows as far as somebody can wade.
    private readonly Outline[] stands =
    [
        new(
        [
            new(-180.6f, 36.4f), new(-179, 32), new(-172.4f, 24), new(-171.6f, 14), new(-172, 0), new(-170, -30), new(-169, -63), new(-168, -100), new(-150, -128), new(-125, -148), new(-95, -150), new(-60, -152),
            new(-30, -150), new(-8, -148), new(8.5f, -147), new(45, -140), new(64, -146), new(77, -147.5f), new(77.4f, -152), new(79.4f, -162), new(89, -190), new(89, -230), new(-260, -230),
            new(-260, 66), new(-210, 55), new(-192, 50), new(-184, 46.6f), new(-179.2f, 42.6f)
        ], true),
        new(
        [
            new(76.6f, -64), new(84, -66), new(100, -58), new(125, -52), new(150, -50), new(175, -45), new(188, -32), new(191, -22.6f), new(204, -21.4f), new(216, -20), new(260, -20), new(260, -230),
            new(88, -230), new(95, -185), new(89.4f, -165), new(87.2f, -152), new(87.6f, -144), new(90.6f, -130), new(90.4f, -125), new(89, -122), new(81.2f, -109), new(79, -101), new(80, -93.5f),
            new(82.8f, -82.5f), new(83, -77.5f), new(81.8f, -73)
        ], true)
    ];

    // Where lanes lead in, up to a little behind the place where the ground folds.
    private readonly Outline[] ways =
    [
        new([new(-160, -67.5f), new(-164.75f, -67), new(-175.75f, -63), new(-180.75f, -62), new(-187, -62.4f)], false),
        new([new(2.25f, -136.5f), new(4.5f, -141), new(8.5f, -147), new(10.75f, -151.5f), new(11.5f, -155), new(11.5f, -158.75f), new(10.25f, -167.75f), new(9.9f, -170)], false),
        new([new(-161.25f, 15.5f), new(-166.25f, 18.25f), new(-173.25f, 24.75f), new(-179, 31.5f), new(-181.6f, 34.6f)], false)
    ];

    /// <summary>Marks out the woods.</summary>
    /// <param name="terrain">The land.</param>
    /// <param name="lanes">The lanes of the town.</param>
    public ForestPlan(Terrain terrain, IReadOnlyList<LanePlan> lanes)
    {
        (this.terrain, this.lanes) = (terrain, [.. lanes.Select(lane => new Outline(lane.Points, false))]);
        shape = new Forest(area, Reckon);
    }

    /// <summary>The part of the world the mist closes around, which lies far enough behind the edge of the woods to leave that in sight.</summary>
    public Rect2 Haze { get; } = new(-236, -206, 472, 308);

    /// <summary>The places where the three lanes fold, each a few steps into the woods.</summary>
    public IReadOnlyList<Fold> Folds =>
    [
        new("over", On(-184, -62.2f), 4.6f, new Vector3(-26, 14, -115.6f), 1.9f),
        new("stream", On(10.4f, -167), 4.6f, new Vector3(-168, 2.4f, 20), -0.9f),
        new("shore", On(-180, 33), 4.5f, On(10.9f, -154.5f), 2.9f)
    ];

    /// <summary>Plants the woods.</summary>
    /// <returns>The woods with everything that grows in them.</returns>
    public Forest Grow()
        => shape with { Plants = [.. Trees(), .. Undergrowth(), .. Barrier()], Posts = [.. shape.Line(wall, 0.85f).Select(point => On(point.X, point.Y)).Where(post => post.Y > deepest)] };

    /// <summary>Leaves out the trees of the town that stand within the woods, and lets a few more stray out of them.</summary>
    /// <param name="trees">The trees of the town.</param>
    /// <returns>The trees that stand by themselves.</returns>
    public IEnumerable<TreePlan> Thin(IEnumerable<TreePlan> trees)
    {
        List<TreePlan> kept = [.. trees.Where(tree => shape.Depth(new Vector2(tree.Place.X, tree.Place.Z)) < -2)];
        Random random = new(77);
        float step = 6.5f;

        for (float x = area.Position.X; x < area.End.X; x += step)
        {
            for (float z = area.Position.Y; z < area.End.Y; z += step)
            {
                Vector2 place = new(x + (random.NextSingle() * step), z + (random.NextSingle() * step));
                (float chance, float size, int tint) = (random.NextSingle(), 1.7f + (random.NextSingle() * 1.5f), random.Next(5));
                float before = -shape.Depth(place);

                if (before is < 2.6f or > 20 || chance > 0.62f - (before * 0.028f) || terrain.Height(place.X, place.Y) < 0.45f || ToLane(place) < 3.4f
                    || kept.Any(tree => new Vector2(tree.Place.X, tree.Place.Z).DistanceTo(place) < (tree.Crown + size) * 0.8f))
                {
                    continue;
                }

                kept.Add(new TreePlan(On(place.X, place.Y), size, tint, 300 + kept.Count));
            }
        }

        return kept;
    }

    private Vector3 On(float x, float z)
        => new(x, terrain.Height(x, z), z);

    private float ToLane(Vector2 place)
        => lanes.Min(lane => lane.Nearest(place).Distance);

    // The edge winds in and out, except where a lane leads through it.
    private float Reckon(Vector2 place)
    {
        float inside = stands.Max(stand => stand.Depth(place));
        float beside = ways.Min(way => way.Nearest(place).Distance) - passage;
        float winding = ((MathF.Sin((place.X * 0.13f) + (place.Y * 0.05f)) * 1.1f) + (MathF.Sin((place.Y * 0.21f) - (place.X * 0.09f) + 1.7f) * 0.8f)) * Math.Clamp((beside - 2) / 8, 0, 1);
        return MathF.Min(inside + winding, beside);
    }

    // Close behind the edge the trunks stand near each other. Further back every crown still hides the gap between two others.
    private IEnumerable<PlantPlan> Trees()
    {
        Random random = new(31);
        List<PlantPlan> trees = [];

        foreach ((float step, float from, float to) in new[] { (3.3f, 2.7f, 9f), (4.9f, 9, 48) })
        {
            for (float x = area.Position.X; x < area.End.X; x += step)
            {
                for (float z = area.Position.Y; z < area.End.Y; z += step)
                {
                    Vector2 place = new(x + (random.NextSingle() * step * 0.85f), z + (random.NextSingle() * step * 0.85f));
                    (float chance, float size, int seed) = (random.NextSingle(), random.NextSingle(), random.Next(100000));
                    float depth = shape.Depth(place);
                    float height = terrain.Height(place.X, place.Y);

                    if (depth < from || depth >= to || height < 0.1f)
                    {
                        continue;
                    }

                    // Each kind keeps together, as trees do that seeded themselves.
                    float grove = MathF.Sin((place.X * 0.055f) + 0.7f) + MathF.Sin((place.Y * 0.063f) + (place.X * 0.021f)) + ((chance - 0.5f) * 1.5f);
                    PlantKind kind = height < 1.1f && chance < 0.6f ? PlantKind.Willow
                        : grove > 0.95f ? PlantKind.Spruce
                        : grove > 0.55f ? PlantKind.Pine
                        : grove < -1.35f ? PlantKind.Birch
                        : grove is < -0.1f and > -0.24f ? PlantKind.Poplar
                        : PlantKind.Broad;
                    trees.Add(new PlantPlan(kind, On(place.X, place.Y), 0.86f + (size * 0.42f) + MathF.Min(depth * 0.006f, 0.2f), seed, depth));
                }
            }
        }

        return trees;
    }

    // Three rows of shrubs, brambles and young spruces stand along what stops a body, with ferns at their feet.
    private IEnumerable<PlantPlan> Undergrowth()
    {
        Random random = new(53);

        foreach ((float depth, float spacing, float size, float ferns) in new[] { (0.05f, 1.5f, 0.62f, 1f), (1.35f, 1.15f, 1, 0.1f), (2.6f, 1.5f, 1.25f, 0.06f), (4.4f, 2.1f, 1.45f, 0.1f), (7, 3, 1.4f, 0.4f) })
        {
            foreach (Vector2 point in shape.Line(depth, spacing))
            {
                Vector2 place = point + (new Vector2(random.NextSingle() - 0.5f, random.NextSingle() - 0.5f) * spacing * 0.4f);
                (float chance, float grown, int seed) = (random.NextSingle(), random.NextSingle(), random.Next(100000));
                Vector3 foot = On(place.X, place.Y);

                if (foot.Y < (depth < 1 ? 0.25f : -0.8f))
                {
                    continue;
                }

                PlantKind kind = chance < ferns ? PlantKind.Fern
                    : foot.Y < 0.35f ? PlantKind.Shrub
                    : grown > 0.88f && depth > 2 ? PlantKind.Spruce
                    : (MathF.Sin(place.X * 0.19f) + MathF.Sin(place.Y * 0.23f) + (chance * 1.6f)) switch { > 1.7f => PlantKind.Blossom, > 0.6f => PlantKind.Bramble, _ => PlantKind.Shrub };
                yield return new PlantPlan(kind, foot, kind == PlantKind.Spruce ? 0.4f + (chance * 0.14f) : size * (0.88f + (grown * 0.34f)), seed, depth);
            }
        }
    }

    // Where the stream comes out of the woods a trunk has fallen across it, and boulders lie in its bed.
    private IEnumerable<PlantPlan> Barrier()
    {
        yield return new PlantPlan(PlantKind.Log, new Vector3(0.2f, terrain.Height(-4.6f, -147.2f) + 0.35f, -146.9f), 1, 3, 0.6f);

        foreach ((float x, float z, float size) in new[] { (-1.6f, -147.4f, 0.95f), (0.5f, -148, 1.15f), (2.3f, -147.2f, 0.8f), (-0.6f, -149.2f, 1.3f), (1.5f, -149.6f, 1.1f), (-3.2f, -148.6f, 1.05f), (3.6f, -148.6f, 1) })
        {
            yield return new PlantPlan(PlantKind.Boulder, On(x, z), size, (int)(x * 100) + 900, 1);
        }
    }
}
