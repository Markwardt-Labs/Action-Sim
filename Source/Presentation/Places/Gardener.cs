namespace Markwardt.LingeringSky;

/// <summary>Grows everything green, gold and rust: trees, hedges, reeds, grass and what climbs up walls.</summary>
/// <param name="plan">The place it all grows in.</param>
internal sealed class Gardener(ScenePlan plan)
{
    private readonly PlaceColors colors = new();
    private readonly TreeBook book = new();
    private readonly Color willow = new(0.53f, 0.66f, 0.36f);
    private readonly Color reed = new(0.66f, 0.62f, 0.34f);
    private readonly Color hedge = new(0.4f, 0.51f, 0.27f);

    /// <summary>Tells what kind of tree one of the plan is: a willow by the water, a pear in the orchard, and among the others now and then a birch or a conifer.</summary>
    /// <param name="tree">The tree.</param>
    /// <returns>Its kind.</returns>
    public PlantKind KindOf(TreePlan tree)
        => plan.Water is { } water && tree.Place.Y < water + 2.4f && tree.Seed % 5 < 3 ? PlantKind.Willow
            : IsOrchard(tree) ? PlantKind.Pear
            : (tree.Seed % 9) switch { 2 => PlantKind.Birch, 5 => PlantKind.Spruce, 7 => PlantKind.Pine, _ => PlantKind.Broad };

    /// <summary>Tells how a tree stands: where, how it is turned and leans, and how far its usual size is stretched.</summary>
    /// <param name="tree">The tree.</param>
    /// <returns>Its frame.</returns>
    public Transform3D Stand(TreePlan tree)
    {
        PlantKind kind = KindOf(tree);
        (float crown, float height) = book.Stature(kind);
        Vector3 size = kind is PlantKind.Broad or PlantKind.Pear or PlantKind.Willow ? new Vector3(tree.Crown / crown, tree.Height / height, tree.Crown / crown) : Vector3.One * (0.5f + (tree.Crown * 0.19f));
        return new Transform3D(Basis.FromEuler(new Vector3(tree.Lean.X, new Random(tree.Seed * 7919).NextSingle() * MathF.Tau, tree.Lean.Y)) * Basis.FromScale(size), tree.Place);
    }

    /// <summary>Gets the color of the leaves of a plant.</summary>
    /// <param name="kind">Its kind.</param>
    /// <param name="tint">Which of the five colors of autumn it has, when its kind has any.</param>
    /// <param name="seed">What chance is taken from.</param>
    /// <returns>The color.</returns>
    public Color TintOf(PlantKind kind, int tint, int seed)
    {
        Random random = new(seed + 17);
        float chance = random.NextSingle();
        Color autumn = colors.Leaves[tint % colors.Leaves.Count];
        Color color = kind switch
        {
            PlantKind.Willow => Mixed(willow, new Color(0.74f, 0.7f, 0.34f), chance * 0.6f),
            PlantKind.Pear => Mixed(new Color(0.58f, 0.6f, 0.3f), colors.Leaves[4], chance * 0.5f),
            PlantKind.Birch => Mixed(colors.Leaves[4], new Color(0.66f, 0.66f, 0.3f), chance * 0.8f),
            PlantKind.Poplar => Mixed(colors.Leaves[4], colors.Leaves[2], 0.3f + (chance * 0.6f)),
            PlantKind.Spruce => Mixed(new Color(0.27f, 0.41f, 0.33f), new Color(0.36f, 0.46f, 0.3f), chance),
            PlantKind.Pine => Mixed(new Color(0.37f, 0.53f, 0.35f), new Color(0.47f, 0.57f, 0.33f), chance),
            PlantKind.Shrub => chance < 0.3f ? Mixed(hedge, colors.Leaves[tint % 2 * 3], 0.45f) : Mixed(hedge, new Color(0.55f, 0.58f, 0.3f), chance),
            PlantKind.Blossom => Mixed(hedge, new Color(0.36f, 0.48f, 0.32f), chance),
            PlantKind.Bramble => Mixed(new Color(0.36f, 0.46f, 0.26f), new Color(0.62f, 0.38f, 0.26f), chance * 0.6f),
            PlantKind.Fern => Mixed(new Color(0.43f, 0.55f, 0.27f), new Color(0.72f, 0.54f, 0.27f), chance * chance),
            _ => autumn
        };
        return Mixed(color, color.Darkened(0.16f), random.NextSingle());
    }

    /// <summary>Grows a tree by itself, as fine as it is seen from nearby.</summary>
    /// <param name="site">Where it is built, in the frame of the scene.</param>
    /// <param name="tree">The tree.</param>
    public void Tree(Site site, TreePlan tree)
    {
        PlantKind kind = KindOf(tree);
        Color tint = TintOf(kind, tree.Tint, tree.Seed);
        book.Grow(site.In(Stand(tree)), kind, tree.Seed, tint, Mixed(tint, colors.Leaves[(tree.Tint + 1) % colors.Leaves.Count], 0.4f), true);
    }

    /// <summary>Plants a bush by itself.</summary>
    /// <param name="site">Where it is built, in the frame of the scene.</param>
    /// <param name="foot">Where it stands.</param>
    /// <param name="size">How large it is, with one for a shrub as tall as a person.</param>
    /// <param name="kind">Which of the four it is: a round shrub, a shrub in flower, a bramble with berries or a clump of ferns.</param>
    /// <param name="seed">What chance is taken from.</param>
    public void Bush(Site site, Vector3 foot, float size, int kind, int seed)
    {
        PlantKind plant = (kind & 3) switch { 0 => PlantKind.Shrub, 1 => PlantKind.Blossom, 2 => PlantKind.Bramble, _ => PlantKind.Fern };
        Color tint = TintOf(plant, seed, seed);
        book.Grow(site.In(new Transform3D(new Basis(Vector3.Up, seed * 2.4f).Scaled(Vector3.One * size), foot)), plant, seed % 5, tint, Mixed(tint, colors.Leaves[4], 0.35f), true);
    }

    /// <summary>Lays down what is in the way in a forest without growing there: a fallen trunk with stumps of its boughs and ferns on it, or a boulder with moss on top.</summary>
    /// <param name="site">Where it is built, in the frame of the scene.</param>
    /// <param name="plant">What it is.</param>
    public void Obstacle(Site site, PlantPlan plant)
    {
        Random random = new(plant.Seed);

        if (plant.Kind == PlantKind.Boulder)
        {
            site.Main.Lump(new Brush(Coating.Rock, new Color(0.58f, 0.57f, 0.5f)).Varied(random), plant.Place + new Vector3(0, 0.25f * plant.Size, 0), new Vector3(1, 0.78f, 0.86f) * plant.Size, 0.22f, plant.Seed, 12, 0, new Basis(Vector3.Up, plant.Seed));
            Leaves(site.Main, Spray.Clover, hedge, plant.Place + new Vector3(0.1f, 1.02f * plant.Size, 0), Vector3.Up, 0.4f * plant.Size, random, 0.05f, 0.01f);
            return;
        }

        Brush bark = new(Coating.Bark, colors.Bark);
        Vector3 half = new(6.2f, 0.35f, 1.1f);
        List<Vector3> way = [.. new[] { -1f, -0.5f, 0, 0.5f, 1 }.Select(share => plant.Place + (half * share) + new Vector3(0, 0.12f * share * share, 0))];
        site.Main.Rod(bark, way, share => 0.52f - (0.16f * share), 10, true, share => 0.05f * MathF.Sin(share * 20));

        for (int bough = 0; bough < 6; bough++)
        {
            Vector3 start = way[0].Lerp(way[^1], 0.15f + (bough * 0.14f));
            Vector3 aside = new Vector3((random.NextSingle() - 0.5f) * 0.8f, 0.5f + random.NextSingle(), (bough % 2 * 2) - 1).Normalized();
            site.Main.Rod(bark, [start, start + (aside * 0.8f), start + (aside * (1.2f + random.NextSingle())) + new Vector3(0.3f, 0.2f, 0)], share => 0.14f * (1 - (share * 0.75f)), 5);
        }

        for (int tuft = 0; tuft < 9; tuft++)
        {
            Vector3 place = way[0].Lerp(way[^1], 0.06f + (tuft * 0.11f)) + new Vector3(0, 0.4f, (random.NextSingle() - 0.5f) * 0.4f);
            Bush(site, place, 0.3f + (random.NextSingle() * 0.26f), tuft % 3 == 0 ? 2 : 3, tuft + 40);
        }
    }

    /// <summary>Plants a clipped hedge along a line. It is one closed body that is painted with leaves itself, rounded off a little beyond both ends so that it closes with whatever comes next, and sprays that lie on it.</summary>
    /// <param name="site">Where it is built, in the frame of the scene.</param>
    /// <param name="from">The middle of its top at its one end.</param>
    /// <param name="to">The middle of its top at its other end.</param>
    /// <param name="height">How far down it goes.</param>
    /// <param name="thickness">How thick it is.</param>
    /// <param name="seed">What chance is taken from.</param>
    public void Hedge(Site site, Vector3 from, Vector3 to, float height, float thickness, int seed)
    {
        Random random = new(seed);
        Weave weave = new(23);
        Vector3 along = to - from;
        float length = along.Length();
        Vector3 way = along / length;
        Vector3 side = way.Cross(Vector3.Up).Normalized();
        float half = (thickness * 0.5f) + 0.13f;
        float round = half * 0.9f;
        float whole = length + (round * 2);
        int columns = Math.Max((int)(whole / 0.42f), 4);

        // How far down it is from the line of its top to a little below the ground.
        float Down(Vector3 line)
            => plan.Terrain is { } terrain ? Math.Clamp(line.Y - terrain.Height(line.X, line.Z) + 0.12f, 0.3f, height) : height;

        // Around the hedge from the foot of its one side over its top to that of the other, by the way one goes: across a top that is a little higher in the middle, around the edge and down. The points beside its line of growth are where the next stretch has them, too.
        (Vector2 Off, Vector2 Way) Outline(float v, float down)
        {
            float edge = half * 0.62f;
            (float flat, float arc) = (half - edge, edge * MathF.PI * 0.5f);
            float gone = MathF.Abs((v * 2) - 1) * (flat + arc + down - edge);
            float aside = v < 0.5f ? -1 : 1;

            if (gone < flat)
            {
                return (new Vector2(aside * gone, 0.02f), new Vector2(aside * 0.2f, 1));
            }

            (float sine, float cosine) = MathF.SinCos(Math.Clamp((gone - flat) / edge, 0, MathF.PI * 0.5f));
            float below = MathF.Max(gone - flat - arc, 0);
            return (new Vector2(aside * (flat + (edge * sine) - (0.05f * below)), (edge * (cosine - 1)) - below), new Vector2(aside * sine, cosine + 0.12f));
        }

        Vector3 Body(float u, float v, float ease)
        {
            float at = (u * whole) - round;
            float beyond = MathF.Max(MathF.Max(-at, at - length), 0) / round;
            float shrink = MathF.Sqrt(MathF.Max(1 - (beyond * beyond), 0));
            Vector3 line = from + (way * at);
            (Vector2 off, Vector2 outward) = Outline(v, Down(line));
            float bulge = ease + (0.06f * weave.At((line.X + line.Z) * 1.3f, (v * 5) + (line.X * 0.4f), 64, 64));
            off += outward.Normalized() * bulge;
            return line + (side * off.X * (0.3f + (0.7f * shrink))) + new Vector3(0, off.Y - (0.24f * (1 - shrink)), 0);
        }

        Vector3 Facing(float u, float v)
        {
            Vector2 outward = Outline(v, height).Way;
            float at = (u * whole) - round;
            float beyond = at < 0 ? at / round : at > length ? (at - length) / round : 0;
            return ((side * outward.X) + new Vector3(0, outward.Y + 0.2f, 0) + (way * beyond * 1.4f)).Normalized();
        }

        float Light(float v)
            => 0.24f - (0.62f * MathF.Pow(MathF.Abs((v * 2) - 1), 1.5f));

        Color Tint(Vector3 place)
            => Mixed(hedge, new Color(0.55f, 0.58f, 0.29f), 0.4f + (weave.Deep(place.X * 0.8f, (place.Z * 0.8f) + place.Y, 64, 64) * 0.7f));

        site.Main.Quilt(Spray.Mass, new Vector2I(columns, 8), columns, 16, (u, v) => Body(u, v, 0), Facing, (u, v) => (Tint(Body(u, v, 0)), Light(v) - 0.1f), (_, v) => 0.015f * MathF.Sin(v * MathF.PI));

        // Both ends are closed by a face as well, since they only shrink to a rib.
        foreach (int end in new[] { 0, 1 })
        {
            site.Main.Quilt(Spray.Mass, new Vector2I(1, 2), 2, 6, (u, v) => Body(end, v * 0.5f, 0).Lerp(Body(end, 1 - (v * 0.5f), 0), u), (_, _) => way * ((end * 2) - 1), (_, v) => (Tint(Body(end, 0.5f, 0)), Light(v * 0.5f) - 0.12f));
        }

        int count = (int)(whole * ((Down((from + to) * 0.5f) * 2) + thickness) * 9.5f);

        for (int index = 0; index < count; index++)
        {
            float u = (index * 0.61803f) % 1;
            float v = 0.03f + (0.94f * ((index + random.NextSingle()) / count));
            Vector3 place = Body(u, v, 0.015f + (random.NextSingle() * 0.03f));
            float size = 0.2f + (random.NextSingle() * 0.09f);

            if (place.Y < from.Lerp(to, u).Y - Down(from.Lerp(to, u)) + (size * 0.5f))
            {
                continue;
            }

            Leaves(site.Main, index % 5 == 0 ? Spray.Bunch : index % 2 == 0 ? Spray.Small : Spray.Hedge, Tint(place), place, Facing(u, v), size, random, Light(v) + 0.06f + ((random.NextSingle() - 0.5f) * 0.14f), 0.012f);
        }

        for (float at = 0; at < length; at += 0.32f)
        {
            foreach (int face in new[] { -1, 1 })
            {
                Vector3 foot = from + (way * (at + (random.NextSingle() * 0.2f))) + (side * face * (half + 0.04f + (random.NextSingle() * 0.12f))) - new Vector3(0, Down(from + (way * at)) - 0.12f, 0);
                float turn = random.NextSingle() * MathF.Tau;

                site.Fine.Card(random.NextSingle() < 0.8f ? Spray.Turf : Spray.Weed, new Color(0.45f, 0.54f, 0.26f), foot + new Vector3(0, 0.13f, 0), new Vector3(MathF.Cos(turn), 0, MathF.Sin(turn)) * 0.3f, new Vector3(0, 0.17f, 0), Vector3.Up, 0.02f, 0, 0.03f, 0.35f);
            }
        }
    }

    /// <summary>Lets ivy climb up a wall.</summary>
    /// <param name="site">Where it is built, with the wall in the plane of X and Y and its face toward positive Z.</param>
    /// <param name="root">Where it comes out of the ground.</param>
    /// <param name="size">How wide and tall it spreads.</param>
    /// <param name="random">What chance is taken from.</param>
    public void Ivy(Site site, Vector3 root, Vector2 size, Random random)
    {
        int count = (int)(size.X * size.Y * 7);

        for (int index = 0; index < count; index++)
        {
            float up = MathF.Pow(random.NextSingle(), 1.25f);
            float aside = (random.NextSingle() - 0.5f) * (1 - (up * 0.55f)) * (0.75f + (0.5f * MathF.Sin(up * 9)));
            Vector3 middle = root + new Vector3(aside * size.X, up * size.Y, 0.05f + (random.NextSingle() * 0.07f));
            Color tint = Mixed(new Color(0.42f, 0.5f, 0.27f), new Color(0.75f, 0.33f, 0.22f), Math.Clamp((up * 1.1f) - 0.25f + ((random.NextSingle() - 0.5f) * 0.5f), 0, 1));
            Leaves(site.Main, Spray.Ivy, tint, middle, new Vector3((random.NextSingle() - 0.5f) * 0.5f, 0.35f, 1).Normalized(), 0.24f + (random.NextSingle() * 0.1f), random, (random.NextSingle() * 0.4f) - 0.2f, 0.012f);
        }
    }

    /// <summary>Makes the shape of a stand of reeds, one meter around.</summary>
    /// <param name="carver">Carves it, in the frame of the stand.</param>
    /// <param name="variant">Which of the three stands it is.</param>
    public void Reeds(Carver carver, int variant)
    {
        Random random = new(variant + 40);

        for (int index = 0; index < 15; index++)
        {
            float turn = index * 2.4f;
            float far = MathF.Sqrt((index + 0.4f) / 15) * 0.82f;
            Vector3 foot = new(MathF.Sin(turn) * far, 0, MathF.Cos(turn) * far);
            float yaw = random.NextSingle() * MathF.PI;
            float half = 1.06f + (random.NextSingle() * 0.34f);
            Vector3 lean = new((random.NextSingle() - 0.5f) * 0.25f, half, (random.NextSingle() - 0.5f) * 0.25f);
            carver.Card(Spray.Reed, Colors.White, foot + lean, new Vector3(MathF.Cos(yaw), 0, MathF.Sin(yaw)) * 0.46f, lean, new Vector3(foot.X, 1.1f, foot.Z).Normalized(), 0.12f, 0, 0.17f, 0.75f);
        }
    }

    /// <summary>Gets the color of a stand of reeds.</summary>
    /// <param name="random">What chance is taken from.</param>
    /// <returns>The color.</returns>
    public Color ReedTint(Random random)
        => Mixed(reed, random.NextSingle() < 0.5f ? new Color(0.5f, 0.56f, 0.33f) : new Color(0.78f, 0.64f, 0.38f), random.NextSingle() * 0.8f);

    private bool IsOrchard(TreePlan tree)
        => !tree.IsDistant && plan.Trees.Count(other => other.Place.DistanceTo(tree.Place) < 9) > 4;

    private Color Mixed(Color one, Color other, float share)
        => one.Lerp(other, share);

    // Lays a spray on a surface that faces a way, turned about it by chance.
    private void Leaves(Carver carver, Spray spray, Color tint, Vector3 place, Vector3 way, float half, Random random, float light, float sway, Vector3? facing = null)
    {
        Vector3 across = (MathF.Abs(way.Y) > 0.95f ? Vector3.Right : Vector3.Up).Cross(way).Normalized();
        Vector3 up = way.Cross(across);
        float turn = (random.NextSingle() - 0.5f) * 1.5f;
        Vector3 tilt = way * ((random.NextSingle() - 0.5f) * 0.7f);
        Vector3 right = (((across * MathF.Cos(turn)) + (up * MathF.Sin(turn))) + tilt).Normalized();
        Vector3 rise = ((up * MathF.Cos(turn)) - (across * MathF.Sin(turn)) + (way * 0.22f)).Normalized();
        carver.Card(spray, tint, place, right * half, rise * half, facing ?? way, light, sway, sway, 0.1f);
    }
}
