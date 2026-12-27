namespace Markwardt.LingeringSky;

/// <summary>Builds what one walks on between the houses: boards over the water, steps, bridges, the trestle and pieces of ground that have come loose. Their tops are where the ground of the plan is.</summary>
/// <param name="plan">The place.</param>
/// <param name="ground">How high the land is at a place, as X and Z.</param>
internal sealed class Joiner(ScenePlan plan, Func<Vector2, float> ground)
{
    private readonly PlaceColors colors = new();
    private readonly Weave weave = new(31);
    private readonly float gauge = 0.75f;

    /// <summary>Builds a deck.</summary>
    /// <param name="site">Where it is built, in the frame of the scene.</param>
    /// <param name="deck">The deck.</param>
    /// <param name="number">Its number in the plan.</param>
    public void Build(Site site, Deck deck, int number)
    {
        Random random = new((number * 577) + 3);

        // X runs to the right, Z along the deck, and Y straight up, whatever its slope.
        Site here = site.In(new Transform3D(new Basis(Vector3.Up, deck.Yaw), deck.From));
        Slope slope = new(deck.Length, deck.To.Y - deck.From.Y, deck.Width * 0.5f);

        switch (deck.Kind)
        {
            case DeckKind.Boards:
                Boards(here, deck, slope, random, number);
                Piles(here, deck, slope, random, 3.4f);
                Rails(here, deck, slope, random);
                break;

            case DeckKind.Loose:
                Loose(here, deck, slope, random);
                break;

            case DeckKind.Steps or DeckKind.Flight:
                Steps(here, deck, slope, random);
                Rails(here, deck, slope, random);
                Kerbs(here, deck, slope, random);
                break;

            case DeckKind.Stone:
                Flags(here, deck, slope, random);
                Kerbs(here, deck, slope, random);
                break;

            case DeckKind.Landing:
                Landing(here, deck, random);
                break;

            case DeckKind.Bridge:
                Bridge(here, deck, slope, random, number);
                break;

            case DeckKind.Trestle:
                Trestle(here, deck, slope, random);
                break;

            case DeckKind.Torn:
                Torn(here, deck, slope, random);
                break;
        }
    }

    /// <summary>Lays the rails that run on land, along the platform and up to the trestle.</summary>
    /// <param name="site">Where they are built, in the frame of the scene.</param>
    /// <param name="points">Their course, as X and Z.</param>
    /// <param name="level">The height of the top of the sleepers.</param>
    public void Track(Site site, IReadOnlyList<Vector2> points, float level)
    {
        Random random = new(77);

        for (int index = 0; index + 1 < points.Count; index++)
        {
            Vector3 from = new(points[index].X, level, points[index].Y);
            Vector3 to = new(points[index + 1].X, level, points[index + 1].Y);
            float length = from.DistanceTo(to);
            Site here = site.In(new Transform3D(new Basis(Vector3.Up, Heading.Of(to - from)), from));
            Sleepers(here, length, _ => 0, random, 1.25f);
            Iron(here, length, _ => 0);
        }

        // At their end stands a buffer of two old sleepers.
        Site end = site.In(new Transform3D(new Basis(Vector3.Up, Heading.Of(new Vector3(points[1].X - points[0].X, 0, points[1].Y - points[0].Y))), new Vector3(points[0].X, level, points[0].Y)));
        Brush wood = new(Coating.Wood, colors.Beam);

        foreach (int side in new[] { -1, 1 })
        {
            end.Main.Beam(wood.Varied(random), new Vector3(side * 0.75f, -0.4f, 0.1f), new Vector3(side * 0.75f, 0.95f, 0), 0.24f, 0.24f, Vector3.Back, 3, 0.03f);
            end.Main.Beam(wood.Varied(random), new Vector3(side * 0.75f, -0.2f, -0.9f), new Vector3(side * 0.75f, 0.8f, -0.05f), 0.18f, 0.18f, Vector3.Right, 4, 0.03f);
        }

        end.Main.Beam(new Brush(Coating.Wood, new Color(0.7f, 0.3f, 0.26f)), new Vector3(-1.2f, 0.78f, 0.16f), new Vector3(1.2f, 0.8f, 0.16f), 0.3f, 0.14f, Vector3.Back, 5, 0.03f);
    }

    private void Boards(Site here, Deck deck, Slope slope, Random random, int number)
    {
        float half = deck.Width * 0.5f;
        int count = Math.Max((int)MathF.Round(deck.Length / 0.235f), 1);
        float pitch = deck.Length / count;
        Basis tilt = new(Vector3.Right, -MathF.Atan2(slope.Rise, slope.Length));
        Brush wood = new Brush(Coating.Wood, colors.Walk).Varied(random, 0.05f);

        for (int index = 0; index < count; index++)
        {
            float along = (index + 0.5f) * pitch;
            float drop = Covered(here, number, deck, new Vector3(0, slope.At(along), along), half);

            if (drop < 0)
            {
                continue;
            }

            float aside = (random.NextSingle() - 0.5f) * 0.05f;
            float thick = 0.028f;
            Basis turn = tilt * new Basis(Vector3.Up, (random.NextSingle() - 0.5f) * 0.018f) * new Basis(Vector3.Back, (random.NextSingle() - 0.5f) * 0.006f);
            Brush board = wood.Varied(random, 0.15f).Lit((random.NextSingle() - 0.5f) * 0.12f);
            here.Main.Slab(board, new Vector3(aside, slope.At(along) - thick - drop - (random.NextSingle() * 0.007f), along), new Vector3(half + (random.NextSingle() * 0.04f), thick, (pitch * 0.5f) - 0.009f), 0.011f, turn, 0.006f, random.Next(9999), hidden: Hidden.Below);
        }

        Underside(here, slope, half);

        foreach (float share in deck.Width > 4 ? new[] { -0.8f, 0, 0.8f } : [-0.74f, 0.74f])
        {
            here.Main.Beam(new Brush(Coating.Wood, colors.Pile, 0, -0.18f).Varied(random), new Vector3(share * half, slope.At(0) - 0.17f, 0), new Vector3(share * half, slope.At(slope.Length) - 0.17f, slope.Length), 0.14f, 0.22f, Vector3.Right, random.Next(999));
        }
    }

    // What one sees of the boards from the water: one face for all of them, which is not there when seen from above.
    private void Underside(Site here, Slope slope, float half)
        => here.Main.Plate(new Brush(Coating.Boards, colors.Pile, 0, -0.45f, true), new Vector3(-half, slope.At(0) - 0.062f, 0), new Vector3(half, slope.At(0) - 0.062f, 0), new Vector3(half, slope.At(slope.Length) - 0.062f, slope.Length), new Vector3(-half, slope.At(slope.Length) - 0.062f, slope.Length), Vector3.Down);

    // Boards of a walk that another one lies on are left out where nobody sees them, and lie a little deeper at its edge.
    private float Covered(Site here, int number, Deck deck, Vector3 local, float half)
    {
        Vector3 middle = here.Main.Frame * local;
        Vector3 across = here.Main.Frame.Basis.X * half;
        float drop = 0;

        for (int index = 0; index < plan.Decks.Count; index++)
        {
            Deck other = plan.Decks[index];

            if (index == number || other.IsDistant || other.Kind != DeckKind.Boards || MathF.Abs(other.From.Y - other.To.Y) > 0.01f || Heading.FlatDistance(other.At(0.5f), middle) > other.Length + other.Width + half)
            {
                continue;
            }

            float above = other.From.Y - middle.Y;

            if (above > 0.06f || above < -0.012f || (MathF.Abs(above) < 0.002f && index < number))
            {
                continue;
            }

            int inside = Enumerable.Range(-1, 3).Count(end => IsOn(other, middle + (across * end * 0.97f)));

            if (inside == 3 && above >= -0.002f)
            {
                return -1;
            }

            drop = inside > 0 ? MathF.Max(drop, 0.012f - above) : drop;
        }

        return drop;
    }

    private bool IsOn(Deck deck, Vector3 place)
    {
        Vector3 way = Heading.Flat(deck.To - deck.From).Normalized();
        Vector3 off = Heading.Flat(place - deck.From);
        float along = off.Dot(way);
        float aside = off.Dot(new Vector3(way.Z, 0, -way.X));
        return along > 0.05f && along < deck.Length - 0.05f && MathF.Abs(aside) < (deck.Width * 0.5f) - 0.02f;
    }

    private void Piles(Site here, Deck deck, Slope slope, Random random, float apart)
    {
        float half = deck.Width * 0.5f;
        int count = Math.Max((int)MathF.Round(deck.Length / apart), 1);
        Brush pile = new(Coating.Bark, colors.Pile);

        for (int index = 0; index <= count; index++)
        {
            float along = Mathf.Lerp(0.25f, slope.Length - 0.25f, index / (float)count);
            float top = slope.At(along) - 0.06f;
            Vector3 left = Vector3.Zero;
            Vector3 low = Vector3.Zero;
            bool isDeep = false;

            foreach (int side in new[] { -1, 1 })
            {
                Vector3 head = new(side * (half - 0.16f), top, along + ((random.NextSingle() - 0.5f) * 0.1f));
                Vector3 world = here.Main.Frame * head;
                float bed = MathF.Max(ground(new Vector2(world.X, world.Z)), deck.IsDistant ? world.Y - 5 : (plan.Water ?? 0) - 3.4f);
                float deep = world.Y - bed + 0.5f;

                if (deep < 0.75f)
                {
                    continue;
                }

                Vector3 foot = head + new Vector3((side * 0.05f * deep) + ((random.NextSingle() - 0.5f) * 0.16f), -deep, (random.NextSingle() - 0.5f) * 0.2f);
                here.Main.Rod(pile.Varied(random), [head, foot], share => 0.1f + (0.025f * share), 7, true, share => -0.3f + (0.3f * share));

                if (side < 0)
                {
                    (left, low, isDeep) = (head, foot, deep > 2);
                }
                else if (isDeep && deep > 2)
                {
                    Vector3 cross = new(0, 0, 0.09f);
                    here.Main.Beam(new Brush(Coating.Wood, colors.Pile, 0, -0.22f), left.Lerp(low, 0.12f) + cross, head.Lerp(foot, 0.5f) + cross, 0.11f, 0.05f, Vector3.Back, random.Next(999));
                }
            }

            if (left != Vector3.Zero)
            {
                here.Main.Beam(new Brush(Coating.Wood, colors.Pile, 0, -0.2f), new Vector3(-half + 0.03f, top - 0.24f, along), new Vector3(half - 0.03f, top - 0.24f, along), 0.2f, 0.15f, Vector3.Back, random.Next(999), 0.02f);
            }
        }
    }

    private void Rails(Site here, Deck deck, Slope slope, Random random)
    {
        // Seen along the deck, its right is toward negative X, as Heading has it.
        foreach ((bool has, int side) in new[] { (deck.HasLeftRail, 1), (deck.HasRightRail, -1) })
        {
            if (!has)
            {
                continue;
            }

            Brush wood = new Brush(Coating.Wood, colors.Walk.Darkened(0.12f)).Varied(random);
            float x = side * ((deck.Width * 0.5f) - 0.06f);
            int count = Math.Max((int)MathF.Round(slope.Length / 1.7f), 1);
            float[] tops = [.. Enumerable.Range(0, count + 1).Select(_ => 0.9f + (random.NextSingle() * 0.04f))];

            for (int index = 0; index <= count; index++)
            {
                float along = Mathf.Lerp(0.09f, slope.Length - 0.09f, index / (float)count);
                here.Main.Rod(wood.Varied(random), [new(x, slope.At(along) - 0.35f, along), new(x + ((random.NextSingle() - 0.5f) * 0.05f), slope.At(along) + tops[index] + 0.07f, along + ((random.NextSingle() - 0.5f) * 0.05f))], share => 0.062f - (0.008f * share), 7);

                if (index < count)
                {
                    float next = Mathf.Lerp(0.09f, slope.Length - 0.09f, (index + 1) / (float)count);
                    here.Main.Rod(wood.Varied(random), [new(x, slope.At(along) + tops[index], along - 0.12f), new(x, slope.At((along + next) * 0.5f) + ((tops[index] + tops[index + 1]) * 0.5f) - 0.015f, (along + next) * 0.5f), new(x, slope.At(next) + tops[index + 1], next + 0.12f)], _ => 0.042f, 6);
                    here.Main.Rod(wood.Varied(random), [new(x, slope.At(along) + 0.48f, along), new(x, slope.At(next) + 0.46f, next)], _ => 0.032f, 5, false);
                }
            }
        }
    }

    // A few long boards that somebody laid down and nobody nailed.
    private void Loose(Site here, Deck deck, Slope slope, Random random)
    {
        int lanes = Math.Max((int)MathF.Round(deck.Width / 0.29f), 2);
        float wide = deck.Width / lanes;
        Basis tilt = new(Vector3.Right, -MathF.Atan2(slope.Rise, slope.Length));

        for (int lane = 0; lane < lanes; lane++)
        {
            float x = ((lane + 0.5f) * wide) - (deck.Width * 0.5f);
            float at = -0.05f - (random.NextSingle() * 0.25f);

            while (at < slope.Length)
            {
                float end = MathF.Min(at + 2.1f + (random.NextSingle() * 1.7f), slope.Length + 0.05f + (random.NextSingle() * 0.25f));
                float middle = (at + end) * 0.5f;
                Brush board = new Brush(Coating.Wood, colors.Walk).Varied(random, 0.2f).Lit((random.NextSingle() - 0.5f) * 0.16f);
                here.Main.Slab(board, new Vector3(x, slope.At(middle) - 0.03f - (random.NextSingle() * 0.012f), middle), new Vector3((wide * 0.5f) - 0.012f, 0.024f, (end - at) * 0.5f / tilt.Z.Z), 0.011f, tilt * new Basis(Vector3.Up, (random.NextSingle() - 0.5f) * 0.03f), 0.006f, random.Next(9999), hidden: Hidden.Below);
                at = end + 0.015f;
            }
        }

        Underside(here, slope, deck.Width * 0.5f);
        int bearers = Math.Max((int)(slope.Length / 1.9f), 1);

        for (int index = 0; index <= bearers; index++)
        {
            float along = Mathf.Lerp(0.2f, slope.Length - 0.2f, index / (float)bearers);
            Vector3 middle = new(0, slope.At(along) - 0.1f, along);
            here.Main.Beam(new Brush(Coating.Wood, colors.Pile, 0, -0.12f).Varied(random), middle - new Vector3(deck.Width * 0.5f, 0, 0), middle + new Vector3(deck.Width * 0.5f, 0, 0), 0.1f, 0.1f, Vector3.Back, random.Next(999));
            Vector3 world = here.Main.Frame * middle;
            float bed = ground(new Vector2(world.X, world.Z));

            // Between roofs they hang free. Over the water they lie on posts.
            if (world.Y - bed is > 0.3f and < 3.4f && index % 2 == 0)
            {
                foreach (int side in new[] { -1, 1 })
                {
                    Vector3 head = middle + new Vector3(side * deck.Width * 0.42f, 0.02f, 0.07f);
                    here.Main.Rod(new Brush(Coating.Bark, colors.Pile).Varied(random), [head, head + new Vector3((random.NextSingle() - 0.5f) * 0.3f, bed - world.Y - 0.5f, (random.NextSingle() - 0.5f) * 0.3f)], _ => 0.065f, 6);
                }
            }
        }
    }

    private void Steps(Site here, Deck deck, Slope slope, Random random)
    {
        bool isWood = plan.Terrain is null || deck.Kind == DeckKind.Flight;
        int count = Math.Max((int)MathF.Round(MathF.Abs(slope.Rise) / 0.135f), 2);
        float run = slope.Length / count;
        float half = deck.Width * 0.5f;

        // The middle of each tread lies on the slope that is walked on.
        for (int index = 0; index < count; index++)
        {
            float along = (index + 0.5f) * run;
            float top = slope.At(along);
            Brush brush = isWood ? new Brush(Coating.Wood, colors.Walk).Varied(random, 0.15f) : new Brush(Coating.Stone, colors.Stone.Darkened(0.04f)).Varied(random, 0.09f);

            if (isWood)
            {
                here.Main.Slab(brush, new Vector3((random.NextSingle() - 0.5f) * 0.04f, top - 0.03f, along), new Vector3(half + 0.02f, 0.03f, (run * 0.5f) + 0.03f), 0.012f, null, 0.008f, random.Next(9999), hidden: Hidden.Below);
                continue;
            }

            // Two or three stones make a step, worn hollow in the middle.
            float left = -half;

            while (left < half - 0.05f)
            {
                float right = MathF.Min(left + 0.7f + (random.NextSingle() * 0.7f), half);
                right = half - right < 0.35f ? half : right;
                here.Main.Slab(brush.Varied(random, 0.09f), new Vector3((left + right) * 0.5f, top - 0.2f - (random.NextSingle() * 0.012f), along), new Vector3(((right - left) * 0.5f) - 0.006f, 0.2f, (run * 0.5f) + 0.05f), 0.022f, null, 0.01f, random.Next(9999), hidden: Hidden.Below);
                left = right;
            }
        }

        foreach (int side in new[] { -1, 1 })
        {
            if (isWood)
            {
                here.Main.Beam(new Brush(Coating.Wood, colors.Pile).Varied(random), new Vector3(side * (half + 0.05f), slope.At(-0.1f) - 0.05f, -0.1f), new Vector3(side * (half + 0.05f), slope.At(slope.Length + 0.1f) - 0.05f, slope.Length + 0.1f), 0.32f, 0.08f, new Vector3(side, 0, 0), random.Next(999), 0.02f);
            }
        }

        if (isWood)
        {
            Underside(here, slope with { Lift = -0.01f }, half);
            Piles(here, deck, new Slope(slope.Length, slope.Rise, slope.Half) { Lift = -0.12f }, random, 3.2f);
        }
    }

    private void Flags(Site here, Deck deck, Slope slope, Random random)
    {
        float half = deck.Width * 0.5f;
        Brush stone = new Brush(Coating.Stone, colors.Stone).Varied(random, 0.05f);
        float rim = deck.Length > 8 ? 0.42f : 0;
        int columns = Math.Max((int)(deck.Length / 2), 1);
        bool isLaid = rim > 0 || deck.HasKerb;

        // It is laid with flagstones, row by row, no two of the same length.
        if (isLaid)
        {
            int rows = rim > 0 ? 4 : 3;
            float deep = (half - rim) * 2 / rows;

            for (int row = 0; row < rows; row++)
            {
                for (float at = row % 2 * -0.5f; at < slope.Length - 0.05f;)
                {
                    float next = at + 0.75f + (random.NextSingle() * 0.6f);
                    next = slope.Length - next < 0.4f ? slope.Length : next;
                    float start = MathF.Max(at, 0);
                    here.Main.Slab(stone.Varied(random, 0.17f).Lit((random.NextSingle() * 0.12f) - 0.05f), new Vector3((deep * (row + 0.5f)) - half + rim, slope.At((start + next) * 0.5f) - 0.08f - (random.NextSingle() * 0.012f), (start + next) * 0.5f), new Vector3((deep * 0.5f) - 0.01f, 0.08f, ((next - start) * 0.5f) - 0.01f), 0.02f, null, 0.012f, random.Next(9999), Hidden.Below);
                    at = next;
                }
            }
        }

        here.Main.Sheet(isLaid ? stone.Lit(-0.55f) : stone, 2, columns, (u, v) => new Vector3(((u * 2) - 1) * (half - rim), slope.At(v * slope.Length) - (isLaid ? 0.05f : 0), v * slope.Length), Vector3.Up, (u, v) => new Vector2(u * deck.Width, v * slope.Length), (u, v) => 0.1f * weave.At(u * 3, v * deck.Length * 0.4f, 64, 64));

        foreach (int side in new[] { -1, 1 })
        {
            here.Main.Sheet(new Brush(deck.Length > 8 ? Coating.Rubble : Coating.Stone, colors.Rubbles[1]), columns, 1, (u, v) => new Vector3(side * (half - 0.02f), slope.At(u * slope.Length) - 0.02f - (v * (deck.Depth + 0.4f)), u * slope.Length), new Vector3(side, 0, 0), null, (_, v) => -0.35f * v);

            for (float along = 0; rim > 0 && along < slope.Length - 0.1f;)
            {
                float next = MathF.Min(along + 0.8f + (random.NextSingle() * 0.35f), slope.Length);
                next = slope.Length - next < 0.4f ? slope.Length : next;
                here.Main.Slab(stone.Varied(random, 0.09f).Lit(0.05f), new Vector3(side * (half - (rim * 0.5f) + 0.03f), slope.At((along + next) * 0.5f) - 0.11f, (along + next) * 0.5f), new Vector3((rim * 0.5f) + 0.03f, 0.115f, ((next - along) * 0.5f) - 0.008f), 0.03f, null, 0.008f, random.Next(9999), hidden: Hidden.Below);
                along = next;
            }
        }

        foreach (float end in new[] { 0, slope.Length })
        {
            here.Main.Plate(new Brush(Coating.Rubble, colors.Rubbles[1], 0, -0.1f), new Vector3(-half, slope.At(end) - 0.01f, end), new Vector3(half, slope.At(end) - 0.01f, end), new Vector3(half, slope.At(end) - deck.Depth, end), new Vector3(-half, slope.At(end) - deck.Depth, end), new Vector3(0, 0, end > 0 ? 1 : -1), null, 0.3f);
        }
    }

    // Hewn blocks stand on edge along both sides, deep enough to hold the way where the land falls off beside it.
    private void Kerbs(Site here, Deck deck, Slope slope, Random random)
    {
        if (!deck.HasKerb)
        {
            return;
        }

        Basis tilt = new(Vector3.Right, -MathF.Atan2(slope.Rise, slope.Length));
        float deep = 0.42f;

        foreach (int side in new[] { -1, 1 })
        {
            for (float along = 0; along < slope.Length - 0.02f;)
            {
                float next = along + 0.55f + (random.NextSingle() * 0.4f);
                next = slope.Length - next < 0.35f ? slope.Length : next;
                Brush block = new Brush(Coating.Stone, colors.Stone.Lerp(colors.Rubbles[random.Next(4)], 0.45f), 0, 0.05f).Varied(random, 0.1f);
                here.Main.Slab(block, new Vector3(side * ((deck.Width + deck.Kerb) * 0.5f), slope.At((along + next) * 0.5f) + deck.KerbHeight - deep - (random.NextSingle() * 0.015f), (along + next) * 0.5f), new Vector3(deck.Kerb * 0.5f, deep, ((next - along) * 0.5f) - 0.006f), 0.035f, tilt, 0.014f, random.Next(9999), Hidden.Below);
                along = next;
            }
        }
    }

    // A round landing is laid in rings around one stone, and its outer ring is its edge.
    private void Landing(Site here, Deck deck, Random random)
    {
        float radius = deck.Width * 0.5f;
        Vector3 middle = new(0, 0, radius);
        Brush stone = new Brush(Coating.Stone, colors.Stone).Varied(random, 0.05f);
        here.Main.Turned(stone.Lit(-0.5f), middle, [new(radius - 0.05f, -deck.Depth - 0.3f), new(radius - 0.05f, -0.05f), new(0, -0.05f)], 26);
        here.Main.Turned(stone.Varied(random, 0.12f).Lit(0.04f), middle, [new(0.34f, -0.2f), new(0.35f, -0.02f), new(0.33f, 0), new(0, 0)], 9);

        foreach ((float inner, float outer, int count) in new[] { (0.36f, 0.92f, 7), (0.93f, 1.5f, 13), (1.51f, radius, 19) })
        {
            float shift = random.NextSingle();

            for (int index = 0; index < count; index++)
            {
                float from = (index + shift + (random.NextSingle() * 0.16f)) * MathF.Tau / count;
                float to = (index + shift + 1 - 0.02f + (random.NextSingle() * 0.12f)) * MathF.Tau / count;
                float drop = random.NextSingle() * 0.012f;
                Brush flag = stone.Varied(random, 0.16f).Lit((random.NextSingle() * 0.12f) - 0.05f);
                Vector3 At(float turn, float far, float height)
                    => middle + new Vector3(MathF.Sin(turn) * far, height, MathF.Cos(turn) * far);

                here.Main.Sheet(flag, 3, 1, (u, v) => At(Mathf.Lerp(from, to, u), Mathf.Lerp(inner, outer, v), -drop), Vector3.Up, (u, v) => new Vector2(Mathf.Lerp(from, to, u) * outer, v * (outer - inner)));

                if (outer >= radius)
                {
                    here.Main.Sheet(flag.Lit(-0.12f), 3, 1, (u, v) => At(Mathf.Lerp(from, to, u), radius, -drop - (v * 0.34f)), At((from + to) * 0.5f, 1, 0) - middle, (u, v) => new Vector2(Mathf.Lerp(from, to, u) * radius, v * 0.34f), (_, v) => -0.2f * v);
                }
            }
        }
    }

    // A bridge is three pieces in the plan, up, over and down, and one arch below all of them.
    private void Bridge(Site here, Deck deck, Slope slope, Random random, int number)
    {
        int place = plan.Decks.Take(number).Reverse().TakeWhile(other => other.Kind == DeckKind.Bridge).Count() % 3;
        float before = Enumerable.Range(1, place).Sum(back => plan.Decks[number - back].Length);
        float whole = plan.Decks.Skip(number - place).Take(3).Sum(part => part.Length);
        float reach = (whole * 0.5f) - 0.9f;
        float crown = MathF.Min(plan.Decks[number - place + 1].From.Y, plan.Decks[number - place + 1].To.Y);
        float half = deck.Width * 0.5f;
        float spring = plan.Water ?? 0;
        spring = MathF.Min(crown - 1.9f, spring - 0.4f);
        float low = deck.From.Y;
        here.Main.Sheet(new Brush(Coating.Cobbles, new Color(0.64f, 0.59f, 0.55f)), 4, 5, (u, v) => new Vector3(((u * 2) - 1) * half, slope.At(v * slope.Length), v * slope.Length), Vector3.Up, (u, v) => new Vector2(u * deck.Width, before + (v * slope.Length)), (u, _) => -0.35f * MathF.Pow(MathF.Abs((u * 2) - 1), 4));

        float Arch(float along)
        {
            float off = (before + along - (whole * 0.5f)) / reach;
            return MathF.Abs(off) < 1 ? Mathf.Lerp(spring, crown - 0.62f, MathF.Sqrt(1 - (off * off))) - low : spring - low - 1.4f;
        }

        int pieces = 12;
        here.Main.Sheet(new Brush(Coating.Stone, colors.Stone, 0, -0.35f), 2, pieces, (u, v) => new Vector3(((u * 2) - 1) * half, Arch(v * slope.Length), v * slope.Length), Vector3.Down);

        foreach (int side in new[] { -1, 1 })
        {
            Vector3 face = new(side, 0, 0);
            float x = side * half;
            here.Main.Sheet(new Brush(Coating.Rubble, colors.Rubbles[2]), pieces, 3, (u, v) => new Vector3(x, Mathf.Lerp(Arch(u * slope.Length), slope.At(u * slope.Length) + 0.03f, v), u * slope.Length), face, (u, v) => new Vector2(before + (u * slope.Length), -Mathf.Lerp(Arch(u * slope.Length), slope.At(u * slope.Length), v)), (_, v) => -0.3f + (0.3f * v));

            // Wedges of dressed stone follow the arch.
            for (int wedge = 0; wedge < 26; wedge++)
            {
                float turn = (wedge + 0.5f) / 26 * MathF.PI;
                float along = (whole * 0.5f) - (MathF.Cos(turn) * (reach + 0.13f)) - before;

                if (along < 0 || along >= slope.Length)
                {
                    continue;
                }

                float high = Mathf.Lerp(spring, crown - 0.62f, MathF.Sin(turn)) - low + (0.13f * MathF.Sin(turn));
                here.Main.Slab(new Brush(Coating.Stone, colors.Stone, 0, 0.06f).Varied(random), new Vector3(x + (side * 0.015f), high, along), new Vector3(0.05f, 0.2f, 0.17f), 0.025f, new Basis(Vector3.Right, MathF.Atan2(-MathF.Cos(turn) * reach, MathF.Sin(turn) * reach * 0.8f)), 0.01f, random.Next(999));
            }

            // The parapet is what the plan calls a rail.
            float middle = side * (half - 0.08f);
            here.Main.Sheet(new Brush(Coating.Rubble, colors.Rubbles[2]), 5, 1, (u, v) => new Vector3(middle + (side * 0.11f), slope.At(u * slope.Length) + (v * 0.84f), u * slope.Length), face, (u, v) => new Vector2(before + (u * slope.Length), -v * 0.84f), (_, v) => -0.12f + (0.12f * v));
            here.Main.Sheet(new Brush(Coating.Rubble, colors.Rubbles[2]), 5, 1, (u, v) => new Vector3(middle - (side * 0.11f), slope.At(u * slope.Length) + (v * 0.84f), u * slope.Length), -face, (u, v) => new Vector2(before + (u * slope.Length), -v * 0.84f), (_, v) => -0.28f + (0.26f * v));

            for (float along = 0; along < slope.Length - 0.05f;)
            {
                float next = MathF.Min(along + 0.55f + (random.NextSingle() * 0.25f), slope.Length);
                next = slope.Length - next < 0.3f ? slope.Length : next;
                Basis tilt = new(Vector3.Right, -MathF.Atan2(slope.Rise, slope.Length));
                here.Main.Slab(new Brush(Coating.Stone, colors.Stone, 0, 0.1f).Varied(random), new Vector3(middle, slope.At((along + next) * 0.5f) + 0.89f, (along + next) * 0.5f), new Vector3(0.175f, 0.062f, ((next - along) * 0.5f) - 0.005f), 0.028f, tilt, 0.01f, random.Next(999), hidden: Hidden.Below);
                along = next;
            }

            // Pillars stand at both ends of the parapet.
            foreach ((bool isEnd, float at) in new[] { (place == 0, 0.1f), (place == 2, slope.Length - 0.1f) })
            {
                if (isEnd)
                {
                    here.Main.Slab(new Brush(Coating.Stone, colors.Stone).Varied(random), new Vector3(middle, slope.At(at) + 0.5f, at), new Vector3(0.2f, 0.62f, 0.2f), 0.035f, null, 0.012f, random.Next(999));
                    here.Main.Turned(new Brush(Coating.Stone, colors.Stone, 0, 0.1f), new Vector3(middle, slope.At(at) + 1.1f, at), [new(0.24f, 0), new(0.24f, 0.07f), new(0.1f, 0.12f), new(0.15f, 0.22f), new(0.14f, 0.33f), new(0, 0.41f)], 9);
                }
            }
        }
    }

    private void Trestle(Site here, Deck deck, Slope slope, Random random)
    {
        Sleepers(here, slope.Length, slope.At, random, 1.55f);
        Iron(here, slope.Length, slope.At);
        Brush pile = new(Coating.Bark, colors.Pile);
        Brush beam = new(Coating.Wood, colors.Pile, 0, -0.1f);

        if (deck.BreaksOff)
        {
            Stump(here, slope, random);
        }

        // Boards between and beside the rails, for whoever walks over.
        foreach (float x in new[] { -1.32f, -1.04f, -0.42f, -0.14f, 0.14f, 0.42f, 1.04f, 1.32f })
        {
            for (float along = 0; along < slope.Length;)
            {
                float next = MathF.Min(along + 2.4f + (random.NextSingle() * 1.6f), slope.Length);
                here.Main.Slab(new Brush(Coating.Wood, colors.Walk.Darkened(0.06f)).Varied(random, 0.16f), new Vector3(x, slope.At((along + next) * 0.5f) - 0.028f, (along + next) * 0.5f), new Vector3(0.125f, 0.025f, ((next - along) * 0.5f) - 0.012f), 0.01f, new Basis(Vector3.Up, (random.NextSingle() - 0.5f) * 0.012f), 0.005f, random.Next(9999), hidden: Hidden.Below);
                along = next;
            }
        }

        Underside(here, slope with { Lift = -0.02f }, 1.45f);

        foreach (int side in new[] { -1, 1 })
        {
            here.Main.Beam(beam.Varied(random), new Vector3(side * 0.9f, slope.At(0) - 0.36f, 0), new Vector3(side * 0.9f, slope.At(slope.Length) - 0.36f, slope.Length), 0.22f, 0.34f, Vector3.Right, random.Next(999), 0.025f);
        }

        int bents = Math.Max((int)MathF.Round(slope.Length / 4.2f), 1);

        for (int bent = 0; bent < bents; bent++)
        {
            float along = (bent + 0.5f) / bents * slope.Length;
            float top = slope.At(along) - 0.52f;
            Vector3 world = here.Main.Frame * new Vector3(0, top, along);
            float bed = MathF.Max(ground(new Vector2(world.X, world.Z)), (plan.Water ?? 0) - 3.5f);
            float deep = world.Y - bed + 0.6f;
            here.Main.Beam(beam.Varied(random), new Vector3(-1.6f, top, along), new Vector3(1.6f, top, along), 0.26f, 0.24f, Vector3.Back, random.Next(999), 0.03f);

            foreach (float share in new[] { -1f, -0.36f, 0.36f, 1f })
            {
                Vector3 head = new(share * 1.25f, top - 0.05f, along);
                here.Main.Rod(pile.Varied(random), [head, head + new Vector3(share * 0.17f * deep, -deep, (random.NextSingle() - 0.5f) * 0.2f)], part => 0.13f + (part * 0.03f), 7, false, part => -0.35f + (part * 0.35f));
            }

            if (deep > 1.6f)
            {
                Vector3 off = new(0, 0, 0.15f);
                here.Main.Beam(beam.Varied(random), new Vector3(-1.35f, top - 0.2f, along) + off, new Vector3(1.5f, top - MathF.Min(deep, 2.1f), along) + off, 0.15f, 0.06f, Vector3.Back, random.Next(999));
                here.Main.Beam(beam.Varied(random), new Vector3(1.35f, top - 0.2f, along) - off, new Vector3(-1.5f, top - MathF.Min(deep, 2.1f), along) - off, 0.15f, 0.06f, Vector3.Back, random.Next(999));
            }
        }
    }

    // Where nobody has built on: the rails stick out a little way and droop, and what they once lay on hangs from them or is left as splinters.
    private void Stump(Site here, Slope slope, Random random)
    {
        float end = slope.Length;
        float level = slope.At(end);
        Brush iron = new(Coating.Plain, new Color(0.46f, 0.36f, 0.33f), 0, -0.1f);
        Brush wood = new(Coating.Wood, colors.Pile.Lightened(0.06f));

        foreach (int side in new[] { -1, 1 })
        {
            float reach = side < 0 ? 1.5f : 0.95f;
            Vector3 bend = new(side * gauge, level + 0.09f, end + (reach * 0.45f));
            Vector3 tip = new((side * gauge) + (side * 0.05f), level - (reach * 0.12f), end + reach);
            here.Main.Beam(iron, new Vector3(side * gauge, level + 0.1f, end - 0.05f), bend, 0.075f, 0.15f, Vector3.Up);
            here.Main.Beam(iron, bend - new Vector3(0, 0, 0.02f), tip, 0.075f, 0.15f, Vector3.Up);
        }

        here.Main.Slab(wood.Varied(random, 0.12f), new Vector3(-0.35f, level - 0.14f, end + 0.52f), new Vector3(1.5f, 0.09f, 0.12f), 0.02f, new Basis(Vector3.Up, 0.16f) * new Basis(Vector3.Back, 0.13f), 0.01f, random.Next(9999));

        foreach (float x in new[] { -1.28f, -0.98f, -0.4f, -0.12f, 0.16f, 0.44f, 1.02f, 1.3f })
        {
            float reach = 0.12f + (random.NextSingle() * 0.55f);
            here.Main.Beam(new Brush(Coating.Wood, colors.Walk.Darkened(0.06f)).Varied(random, 0.16f), new Vector3(x, level - 0.03f, end - 0.02f), new Vector3(x + ((random.NextSingle() - 0.5f) * 0.06f), level - 0.03f - (reach * 0.12f), end + reach), 0.2f, 0.045f, Vector3.Up, random.Next(999), 0.01f);
        }
    }

    private void Sleepers(Site here, float length, Func<float, float> at, Random random, float half)
    {
        int count = Math.Max((int)MathF.Round(length / 0.56f), 1);

        for (int index = 0; index < count; index++)
        {
            float along = (index + 0.5f) * length / count;
            here.Main.Slab(new Brush(Coating.Wood, colors.Pile.Lightened(0.06f)).Varied(random, 0.12f), new Vector3((random.NextSingle() - 0.5f) * 0.12f, at(along) - 0.1f - (random.NextSingle() * 0.012f), along), new Vector3(half, 0.09f, 0.125f), 0.02f, new Basis(Vector3.Up, (random.NextSingle() - 0.5f) * 0.05f), 0.01f, random.Next(9999), hidden: Hidden.Below);
        }
    }

    private void Iron(Site here, float length, Func<float, float> at)
    {
        foreach (int side in new[] { -1, 1 })
        {
            Vector3 low = new(side * gauge, at(0), -0.03f);
            Vector3 high = new(side * gauge, at(length), length + 0.03f);
            here.Main.Beam(new Brush(Coating.Plain, new Color(0.46f, 0.36f, 0.33f), 0, -0.1f), low + new Vector3(0, 0.065f, 0), high + new Vector3(0, 0.065f, 0), 0.05f, 0.13f, Vector3.Up);
            here.Main.Beam(new Brush(Coating.Plain, new Color(0.68f, 0.68f, 0.72f), 0, 0.12f), low + new Vector3(0, 0.155f, 0), high + new Vector3(0, 0.155f, 0), 0.085f, 0.05f, Vector3.Up);
        }
    }

    // A piece of ground that has come loose: lane and grass on top, and rock below that narrows into nothing.
    private void Torn(Site here, Deck deck, Slope slope, Random random)
    {
        float half = deck.Width * 0.5f;
        bool isWide = deck.Width > 9;
        int sides = isWide ? 40 : 30;
        float seed = random.NextSingle() * 40;
        float hang = 2.2f + (MathF.Min(deck.Width, slope.Length) * 0.42f);
        Transform3D frame = here.Main.Frame;
        Vector3 up = new Vector3(0, slope.Length, -slope.Rise).Normalized();
        int across = Math.Max((int)(deck.Width / 0.6f), 6);
        int along = Math.Max((int)(slope.Length / 0.6f), 6);
        int first = here.Soil.Corners;

        for (int row = 0; row <= along; row++)
        {
            for (int column = 0; column <= across; column++)
            {
                (float u, float v) = (((column / (float)across) * 2) - 1, row / (float)along);
                float x = u * half;
                float edge = MathF.Max(MathF.Abs(u), isWide ? MathF.Abs((v * 2) - 1) : 0);
                float lane = isWide ? 0.35f + (0.5f * weave.Deep(x * 0.2f, v * slope.Length * 0.2f, 64, 64)) : Math.Clamp((1 - MathF.Abs(x / MathF.Min(half - 0.6f, 2))) * 2.4f, 0, 0.95f);
                Color cover = new(lane, Math.Clamp(1.5f - (MathF.Abs(x) / (half * 0.7f)), 0, 0.8f), 0);
                here.Soil.Add(frame * new Vector3(x, slope.At(v * slope.Length), v * slope.Length), (frame.Basis * up).Normalized(), cover, -1 + (0.5f * MathF.Pow(edge, 8)), new Vector2(x, v), new Vector2(0.3f + (0.25f * weave.At(x * 0.4f, v * slope.Length * 0.4f, 64, 64)), 0.4f));

                if (row > 0 && column > 0)
                {
                    int corner = first + (row * (across + 1)) + column;
                    here.Soil.Quad(corner - across - 2, corner - across - 1, corner, corner - 1);
                }
            }
        }

        // The rim is torn a little further out than one can stand, never further in.
        int rings = 6;
        int start = here.Soil.Corners;

        for (int ring = 0; ring <= rings; ring++)
        {
            float down = ring / (float)rings;

            for (int side = 0; side <= sides; side++)
            {
                float turn = side % sides / (float)sides * MathF.Tau;
                Vector2 way = new(MathF.Sin(turn), MathF.Cos(turn));
                float square = 1 / MathF.Max(MathF.Abs(way.X), MathF.Abs(way.Y));
                Vector2 rim = way * square;
                float stray = weave.At((way.X * 2.3f) + seed, (way.Y * 2.3f) + (ring * 0.7f), 64, 64);
                float shrink = ring == 0 ? 1 : ring == 1 ? 1.05f + (0.03f * stray) : Mathf.Lerp(1.02f, 0.12f, MathF.Pow(down, 1.4f)) * (1 + (0.22f * stray));
                Vector2 at = (ring < 2 ? rim : rim.Lerp(way * 1.1f, down)) * shrink;
                float z = (at.Y + 1) * 0.5f * slope.Length;
                float high = slope.At(z) - (ring == 0 ? 0.005f : ring == 1 ? 0.22f + (0.1f * stray) : (hang * MathF.Pow(down, 1.2f) * (1 + (0.3f * stray))) + 0.2f);
                Vector3 normal = new Vector3(way.X, ring == 0 ? 0.9f : ring == 1 ? 0.25f : -0.5f, way.Y).Normalized();
                here.Soil.Add(frame * new Vector3(at.X * half, high, z), (frame.Basis * normal).Normalized(), new Color(0, ring < 2 ? 0.5f : 1, 0), -1 + (0.5f * down), at, new Vector2(ring < 2 ? 0.3f : 0, 0.4f));

                if (ring > 0 && side > 0)
                {
                    int corner = start + (ring * (sides + 1)) + side;
                    here.Soil.Quad(corner - sides - 2, corner - sides - 1, corner, corner - 1);
                }
            }
        }

        for (int root = 0; root < 9; root++)
        {
            float turn = random.NextSingle() * MathF.Tau;
            Vector3 from = new(MathF.Sin(turn) * half * 0.96f, 0, ((MathF.Cos(turn) * 0.96f) + 1) * 0.5f * slope.Length);
            from.Y = slope.At(from.Z) - 0.4f;
            Vector3 aside = new(MathF.Sin(turn) * 0.3f, 0, MathF.Cos(turn) * 0.3f);
            float fall = 0.7f + (random.NextSingle() * 1.5f);
            here.Main.Rod(new Brush(Coating.Bark, colors.Bark, -0.01f), [from, from + aside + new Vector3(0, -fall * 0.4f, 0), from + (aside * 0.6f) + new Vector3(0, -fall, 0)], share => 0.05f * (1 - (share * 0.85f)), 5, false);
        }

        for (int tuft = 0; tuft < (int)(slope.Length * (isWide ? 9 : 5)); tuft++)
        {
            int side = random.Next(2) == 0 ? -1 : 1;
            float x = side * half * (1.02f - (random.NextSingle() * (isWide ? 0.6f : 0.24f)));
            float z = random.NextSingle() * slope.Length;
            float turn = random.NextSingle() * MathF.PI;
            here.Fine.Card(random.NextSingle() < 0.8f ? Spray.Tuft : Spray.Flowers, new Color(0.6f, 0.61f, 0.32f), new Vector3(x, slope.At(z) + 0.17f, z), new Vector3(MathF.Cos(turn), 0, MathF.Sin(turn)) * 0.3f, new Vector3(0, 0.21f, 0), Vector3.Up, 0.12f, 0, 0.05f, 0.35f);
        }
    }

    // The top of a deck: how long it is, how far it rises on the way and half its width.
    private readonly record struct Slope(float Length, float Rise, float Half)
    {
        public float Lift { get; init; }

        public float At(float along)
            => (Rise * Math.Clamp(along / Length, 0, 1)) + Lift;
    }
}
