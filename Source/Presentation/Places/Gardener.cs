namespace Markwardt.ActionSim;

/// <summary>Grows everything green, gold and rust: trees, hedges, reeds, grass and what climbs up walls.</summary>
/// <param name="plan">The place it all grows in.</param>
internal sealed class Gardener(ScenePlan plan)
{
    private readonly PlaceColors colors = new();
    private readonly Color willow = new(0.62f, 0.65f, 0.34f);
    private readonly Color reed = new(0.66f, 0.62f, 0.34f);
    private readonly Color hedge = new(0.42f, 0.5f, 0.28f);

    /// <summary>Grows a tree.</summary>
    /// <param name="site">Where it is built, in the frame of the scene.</param>
    /// <param name="tree">The tree.</param>
    public void Tree(Site site, TreePlan tree)
    {
        Random random = new(tree.Seed * 7919);
        Basis lean = Basis.FromEuler(new Vector3(tree.Lean.X, random.NextSingle() * MathF.Tau, tree.Lean.Y));
        Site here = site.In(new Transform3D(lean, tree.Place));
        bool isLow = plan.Water is { } water && tree.Place.Y < water + 2.4f;

        if (isLow && tree.Seed % 5 < 3)
        {
            Willow(here, tree, random);
        }
        else
        {
            Broad(here, tree, random, IsOrchard(tree));
        }
    }

    /// <summary>Plants a hedge along a line.</summary>
    /// <param name="site">Where it is built, in the frame of the scene.</param>
    /// <param name="from">The middle of its top at its one end.</param>
    /// <param name="to">The middle of its top at its other end.</param>
    /// <param name="height">How far down it goes.</param>
    /// <param name="thickness">How thick it is.</param>
    /// <param name="seed">What chance is taken from.</param>
    public void Hedge(Site site, Vector3 from, Vector3 to, float height, float thickness, int seed)
    {
        Random random = new(seed);
        Vector3 along = to - from;
        float length = along.Length();
        Vector3 way = along / length;
        Vector3 side = way.Cross(Vector3.Up).Normalized();
        site.Main.Beam(new Brush(Coating.Leaves, hedge.Darkened(0.35f), 0, -0.5f), from + new Vector3(0, -(height * 0.5f) - 0.12f, 0) - (way * 0.1f), to + new Vector3(0, -(height * 0.5f) - 0.12f, 0) + (way * 0.1f), height - 0.1f, thickness * 0.75f, side, seed, 0.12f);

        for (float at = 0; at < length; at += 0.3f)
        {
            foreach (int face in new[] { -1, 1 })
            {
                for (float down = 0.12f; down < MathF.Min(height, 1.7f); down += 0.4f)
                {
                    Vector3 facing = ((side * face) + new Vector3(0, 0.45f - (down * 0.3f), 0)).Normalized();
                    Vector3 middle = from + (way * (at + (random.NextSingle() * 0.25f))) + (side * face * ((thickness * 0.5f) + (random.NextSingle() * 0.05f))) + new Vector3(0, -down + (random.NextSingle() * 0.12f), 0);
                    Leaves(site.Main, random.NextSingle() < 0.5f ? Spray.Hedge : Spray.Small, Mixed(hedge, colors.Leaves[1], random.NextSingle() * 0.35f), middle, facing, 0.33f, random, 0.18f - (down * 0.42f), 0.012f);
                }
            }

            Vector3 top = from + (way * (at + (random.NextSingle() * 0.25f))) + new Vector3(0, (random.NextSingle() * 0.12f) - 0.02f, 0) + (side * (random.NextSingle() - 0.5f) * thickness);
            Leaves(site.Main, Spray.Hedge, Mixed(hedge, colors.Leaves[4], random.NextSingle() * 0.4f), top, new Vector3((random.NextSingle() - 0.5f) * 0.7f, 1, (random.NextSingle() - 0.5f) * 0.7f).Normalized(), 0.32f, random, 0.3f, 0.015f);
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

    /// <summary>Makes the shape of a tuft of grass, about half a meter tall.</summary>
    /// <param name="carver">Carves it.</param>
    public void Tuft(Carver carver)
    {
        for (int index = 0; index < 2; index++)
        {
            float yaw = (index * MathF.PI * 0.5f) + 0.4f;
            carver.Card(Spray.Bunch, Colors.White, new Vector3(0, 0.2f, 0), new Vector3(MathF.Cos(yaw), 0, MathF.Sin(yaw)) * 0.3f, new Vector3(0, 0.23f, 0), Vector3.Up, 0.16f, 0, 0.05f, 0.4f);
        }
    }

    /// <summary>Tells how far on the sheet of leaves the spray of a tuft is from that of its shape.</summary>
    /// <param name="spray">The spray.</param>
    /// <returns>The way, as shares of the sheet.</returns>
    public Vector2 Shift(Spray spray)
        => new Vector2((int)spray % 4, (int)spray / 4) * 0.25f;

    private void Broad(Site site, TreePlan tree, Random random, bool isPear)
    {
        float crown = tree.Crown;
        Color tint = isPear ? Mixed(new Color(0.58f, 0.6f, 0.3f), colors.Leaves[4], random.NextSingle() * 0.5f) : colors.Leaves[tree.Tint % colors.Leaves.Count];
        Color other = colors.Leaves[(tree.Tint + 1 + (tree.Seed % 3)) % colors.Leaves.Count];
        float middle = tree.Height - (crown * 0.82f);
        Trunk(site, tree, random, middle);
        int puffs = 5 + (int)(crown * 1.6f);

        for (int index = 0; index < puffs; index++)
        {
            float turn = index * 2.39996f;
            float up = puffs == 1 ? 0 : ((index + 0.5f) / puffs * 1.7f) - 0.62f;
            float round = MathF.Sqrt(MathF.Max(1 - (up * up * 0.8f), 0.05f));
            Vector3 off = new(MathF.Sin(turn) * round * 0.62f, up * 0.62f, MathF.Cos(turn) * round * 0.62f);
            off += new Vector3(random.NextSingle() - 0.5f, (random.NextSingle() - 0.5f) * 0.6f, random.NextSingle() - 0.5f) * 0.3f;
            float size = crown * (0.4f + (random.NextSingle() * 0.16f)) * (index == puffs - 1 ? 0.95f : 1);
            Puff(site, new Vector3(0, middle, 0) + (off * crown), size, new Vector3(0, middle - (crown * 0.25f), 0), crown, Mixed(tint, other, (random.NextSingle() * 0.4f) + (up > 0.4f ? 0.12f : 0)), random, isPear);
        }
    }

    // A round mass of leaves: a dark heart, and sprays that lie on its outside like shingles, with a few that stick out.
    private void Puff(Site site, Vector3 middle, float size, Vector3 heart, float crown, Color tint, Random random, bool isPear)
    {
        site.Main.Lump(new Brush(Coating.Plain, tint.Darkened(0.2f), -0.03f, -0.36f), middle, new Vector3(size, size * 0.82f, size) * 0.74f, 0.2f, random.Next(1000), 7);
        int count = 13 + (int)(size * 4);

        for (int index = 0; index < count; index++)
        {
            float up = 1 - ((index + 0.5f) / count * 1.82f);
            float round = MathF.Sqrt(MathF.Max(1 - (up * up), 0));
            float turn = (index * 2.39996f) + (middle.X * 5);
            Vector3 way = new(MathF.Sin(turn) * round, up, MathF.Cos(turn) * round);
            Vector3 place = middle + (way * new Vector3(size, size * 0.86f, size) * (0.8f + (random.NextSingle() * 0.2f)));
            Vector3 facing = ((place - heart).Normalized() + (way * 0.55f)).Normalized();
            float height = (place.Y - heart.Y) / crown;
            float light = (up * 0.34f) + (height * 0.24f) - 0.1f + ((random.NextSingle() - 0.5f) * 0.12f);
            Color leaf = Mixed(tint, tint.Lightened(0.2f), Math.Clamp(up * 0.6f, 0, 0.5f));
            Leaves(site.Main, index % 4 == 3 ? Spray.Bough : Spray.Bunch, leaf, place, way, size * (0.5f + (random.NextSingle() * 0.16f)), random, light, 0.05f + (size * 0.02f), facing);

            // Sprays that stand out let the outline look leafy from every side.
            if (index % 3 == 1)
            {
                Vector3 across = way.Cross(new Vector3(random.NextSingle() - 0.5f, 0.6f, random.NextSingle() - 0.5f)).Normalized();
                float half = size * 0.42f;
                site.Main.Card(Spray.Wisp, leaf, middle + (way * size * 1.02f), across * half, across.Cross(way).Normalized() * half, facing, light + 0.05f, 0.06f, 0.08f, 0);
            }

            if (isPear && index % 5 == 2 && up < 0.35f)
            {
                site.Fine.Turned(new Brush(Coating.Plain, new Color(0.82f, 0.68f, 0.26f), -0.04f, 0.08f), place + (way * 0.05f) - new Vector3(0, 0.2f, 0), [new(0, 0), new(0.062f, 0.02f), new(0.078f, 0.07f), new(0.05f, 0.13f), new(0.025f, 0.18f), new(0, 0.2f)], 6);
            }
        }
    }

    private void Trunk(Site site, TreePlan tree, Random random, float middle)
    {
        float girth = 0.15f + (tree.Crown * 0.05f);
        Brush bark = new Brush(Coating.Bark, colors.Bark).Varied(random, 0.12f);
        Vector3 bend = new((random.NextSingle() - 0.5f) * 0.5f, 0, (random.NextSingle() - 0.5f) * 0.5f);
        List<Vector3> way = [new(0, -0.5f, 0), new(0, 0, 0), new(0, 0.35f, 0), (bend * 0.4f) + new Vector3(0, middle * 0.45f, 0), bend + new Vector3(0, middle * 0.8f, 0), (bend * 0.6f) + new Vector3(0, middle + (tree.Crown * 0.35f), 0)];
        site.Main.Rod(bark, way, share => girth * (share < 0.15f ? 1.7f : share < 0.35f ? 1.3f : share < 0.5f ? 1.05f : Mathf.Lerp(1.02f, 0.3f, (share - 0.5f) * 2)), 7, false, share => (share * -0.5f) + 0.1f);

        for (int root = 0; root < 4; root++)
        {
            float turn = (root * MathF.PI * 0.5f) + random.NextSingle();
            Vector3 aside = new(MathF.Sin(turn), 0, MathF.Cos(turn));
            site.Fine.Rod(bark, [(aside * girth * 0.8f) + new Vector3(0, 0.34f, 0), (aside * girth * 1.7f) + new Vector3(0, 0.08f, 0), (aside * girth * 3) + new Vector3(0, -0.1f, 0)], share => girth * 0.5f * (1 - (share * 0.6f)), 5, false);
        }

        for (int branch = 0; branch < 4; branch++)
        {
            float turn = (branch * MathF.PI * 0.5f) + (random.NextSingle() * 0.9f);
            Vector3 aside = new(MathF.Sin(turn), 0, MathF.Cos(turn));
            Vector3 start = (bend * 0.7f) + new Vector3(0, middle * (0.55f + (branch * 0.09f)), 0);
            site.Main.Rod(bark, [start, start + (aside * tree.Crown * 0.25f) + new Vector3(0, tree.Crown * 0.2f, 0), start + (aside * tree.Crown * 0.6f) + new Vector3(0, tree.Crown * 0.45f, 0)], share => girth * 0.55f * (1 - (share * 0.7f)), 5, false, _ => -0.2f);
        }
    }

    // A willow is a trunk with a tousled head from which curtains of leaves hang down almost to the ground.
    private void Willow(Site site, TreePlan tree, Random random)
    {
        float crown = tree.Crown * 1.05f;
        float top = tree.Height;
        Color tint = Mixed(willow, colors.Leaves[4], random.NextSingle() * 0.45f);
        Trunk(site, tree, random, top - (crown * 0.6f));
        site.Main.Lump(new Brush(Coating.Leaves, tint.Darkened(0.4f), -0.03f, -0.5f), new Vector3(0, top - (crown * 0.62f), 0), new Vector3(crown * 0.72f, crown * 0.5f, crown * 0.72f), 0.16f, tree.Seed, 9);

        for (int ring = 0; ring < 3; ring++)
        {
            float round = crown * (0.42f + (ring * 0.29f));
            int count = 8 + (ring * 4);
            float high = top - (ring * ring * crown * 0.12f) - (crown * 0.06f);

            for (int index = 0; index < count; index++)
            {
                float turn = (index + (random.NextSingle() * 0.7f) + (ring * 0.4f)) * MathF.Tau / count;
                Vector3 aside = new(MathF.Sin(turn), 0, MathF.Cos(turn));
                float fall = ring == 0 ? crown * 0.5f : MathF.Min((high - 0.5f) * (0.62f + (random.NextSingle() * 0.34f)), 1.4f + (crown * 1.05f)) * (ring == 1 ? 0.8f : 1);
                Vector3 across = new Vector3(aside.Z, 0, -aside.X) * (crown * 0.34f);
                Vector3 down = new((aside.X * -0.06f * fall) - (aside.X * 0.08f), fall * 0.5f, (aside.Z * -0.06f * fall) - (aside.Z * 0.08f));
                site.Main.Card(ring == 0 ? Spray.Bough : Spray.Willow, tint.Lightened(random.NextSingle() * 0.12f), (aside * round) + new Vector3(0, high - (fall * 0.5f), 0), across, down, (aside + new Vector3(0, 0.55f, 0)).Normalized(), 0.22f - (ring * 0.05f) + ((random.NextSingle() - 0.5f) * 0.14f), 0.2f, 0.03f, 0.34f);
            }
        }

        for (int index = 0; index < 14; index++)
        {
            float turn = index * 2.4f;
            float far = MathF.Sqrt(index / 14f);
            Vector3 way = new Vector3(MathF.Sin(turn) * far, 1.05f - (far * 0.55f), MathF.Cos(turn) * far).Normalized();
            Vector3 place = new Vector3(0, top - (crown * 0.6f), 0) + (way * new Vector3(crown * 0.8f, crown * 0.62f, crown * 0.8f));
            Leaves(site.Main, Spray.Bunch, tint.Lightened(0.1f), place, way, crown * 0.36f, random, 0.28f, 0.05f);
        }
    }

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
