namespace Markwardt.LingeringSky;

/// <summary>Builds walls, quays, hedges and fences along the runs of the plan.</summary>
/// <param name="gardener">Plants the hedges.</param>
/// <param name="stream">The course of a stream that runs out under a quay, as X and Z.</param>
internal sealed class Waller(Gardener gardener, IReadOnlyList<Vector2> stream)
{
    private readonly PlaceColors colors = new();
    private readonly Weave weave = new(41);

    /// <summary>Builds one stretch of a run.</summary>
    /// <param name="site">Where it is built, in the frame of the scene.</param>
    /// <param name="run">The run.</param>
    /// <param name="index">The number of the corner the stretch begins at.</param>
    public void Build(Site site, Run run, int index)
    {
        Vector3 near = run.Points[index];
        Vector3 far = run.Points[index + 1];
        Random random = new((index * 733) + (int)(near.X * 10) + (int)(near.Z * 7));
        float top = MathF.Max(near.Y, far.Y);

        // X runs along the stretch and Y up from its top.
        Vector3 way = Heading.Flat(far - near);
        float length = way.Length();
        Site here = site.In(new Transform3D(new Basis(Vector3.Up, MathF.Atan2(-way.Z, way.X)), near with { Y = top }));
        float down = run.Height + (top - MathF.Min(near.Y, far.Y));

        switch (run.Kind)
        {
            case RunKind.Quay:
                Quay(here, length, down, run.Thickness * 0.5f, random);
                Outfall(here, near, far, run.Thickness * 0.5f, -here.Main.Frame.Origin.Y - 0.3f, 0.98f, random);
                break;

            case RunKind.Headwall:
                Quay(here, length, down, run.Thickness * 0.5f, random);
                Outfall(here, near, far, run.Thickness * 0.5f, 0.55f - down, 0.6f, random);
                break;

            case RunKind.Hedge:
                gardener.Hedge(site, near, far, run.Height, run.Thickness, random.Next(9999));
                break;

            case RunKind.Fence:
                Fence(site, near, far, run.Height, random, index + 2 == run.Points.Count);
                break;

            case RunKind.Rail:
                Rail(site, near, far, run.Height, random);
                break;

            default:
                Garden(here, length, down, run.Thickness * 0.5f, random);
                break;
        }
    }

    // Stones laid without mortar, with a row of upright ones on top.
    private void Garden(Site here, float length, float down, float half, Random random)
    {
        Brush stone = new Brush(Coating.Rubble, colors.Rubbles[random.Next(4)]).Varied(random, 0.06f);

        foreach (int side in new[] { -1, 1 })
        {
            here.Main.Sheet(stone, Math.Max((int)(length / 0.5f), 1), 3, (u, v) =>
            {
                float x = (u * (length + (half * 2))) - half;
                float y = -0.14f - (v * (down - 0.14f));
                return new Vector3(x, y, side * ((half * (0.86f + (0.2f * v))) + (0.05f * weave.At(x * 1.4f, (y * 1.6f) + (side * 5), 64, 64))));
            }, new Vector3(0, 0, side), (u, v) => new Vector2((u * length) + here.Main.Frame.Origin.X, v * down), (_, v) => 0.04f - (0.3f * v));
        }

        foreach (int end in new[] { 0, 1 })
        {
            float x = end == 0 ? -half : length + half;
            here.Main.Plate(stone.Lit(-0.1f), new Vector3(x, -0.1f, -half), new Vector3(x, -0.1f, half), new Vector3(x, -down, half), new Vector3(x, -down, -half), new Vector3((end * 2) - 1, 0, 0), null, 0.2f);
        }

        for (float at = -half; at < length + half - 0.05f;)
        {
            float wide = 0.17f + (random.NextSingle() * 0.17f);
            float high = 0.11f + (random.NextSingle() * 0.04f);
            here.Main.Slab(new Brush(Coating.Rock, colors.Rubbles[random.Next(4)], 0, 0.06f).Varied(random, 0.12f), new Vector3(at + (wide * 0.5f), -high - (random.NextSingle() * 0.03f), 0), new Vector3((wide * 0.5f) - 0.004f, high, half + 0.03f + (random.NextSingle() * 0.04f)), 0.045f, new Basis(Vector3.Back, (random.NextSingle() - 0.5f) * 0.3f), 0.03f, random.Next(9999));
            at += wide;
        }
    }

    // Dressed blocks down into the water, darker and green where it reaches them, under a kerb of long stones.
    private void Quay(Site here, float length, float down, float half, Random random)
    {
        Brush stone = new(Coating.Stone, colors.Stone.Darkened(0.06f));
        float level = -here.Main.Frame.Origin.Y;

        foreach (int side in new[] { -1, 1 })
        {
            here.Main.Sheet(stone, Math.Max((int)(length / 1.2f), 1), 8, (u, v) =>
            {
                float x = (u * (length + (half * 2))) - half;
                float y = -0.22f - (v * (down - 0.22f));
                return new Vector3(x, y, side * (half - 0.04f + (0.12f * v) + (0.03f * weave.At((x * 0.8f) + here.Main.Frame.Origin.X, y * 1.1f, 64, 64))));
            }, new Vector3(0, 0, side), (u, v) => new Vector2((u * length) + here.Main.Frame.Origin.X, v * down), (_, v) => -0.04f - (0.45f * Math.Clamp((level + 0.5f + (v * down)) / 0.7f, 0, 1)), false, (_, v) => stone.Tint.Lerp(new Color(0.42f, 0.48f, 0.34f), Math.Clamp((level + 0.42f + (v * down)) / 0.5f, 0, 0.85f)));
        }

        for (float at = -half * 0.5f; at < length + (half * 0.5f) - 0.05f;)
        {
            float next = MathF.Min(at + 0.85f + (random.NextSingle() * 0.4f), length + (half * 0.5f));
            next = length + (half * 0.5f) - next < 0.4f ? length + (half * 0.5f) : next;
            float rim = half - 0.62f;
            here.Main.Slab(stone.Varied(random, 0.09f).Lit(0.09f), new Vector3((at + next) * 0.5f, -0.145f - (random.NextSingle() * 0.012f), (rim + half + 0.05f) * 0.5f), new Vector3(((next - at) * 0.5f) - 0.008f, 0.145f, ((half + 0.05f - rim) * 0.5f) - 0.006f), 0.04f, null, 0.012f, random.Next(9999), Hidden.Below);
            at = next;
        }

        // Behind the kerb lie smaller flagstones, in two rows whose joints do not meet.
        for (int row = 0; row < 2; row++)
        {
            float deep = ((half * 2) - 0.6f) * 0.5f;
            float middle = -half + (deep * (row + 0.5f)) - 0.02f;

            for (float at = (-half * 0.5f) + (row * 0.3f) - 0.3f; at < length + (half * 0.5f) - 0.05f;)
            {
                float next = MathF.Min(at + 0.5f + (random.NextSingle() * 0.42f), length + (half * 0.5f));
                next = length + (half * 0.5f) - next < 0.25f ? length + (half * 0.5f) : next;
                here.Main.Slab(stone.Varied(random, 0.14f).Lit(-0.02f + (random.NextSingle() * 0.08f)), new Vector3((at + next) * 0.5f, -0.1f - (random.NextSingle() * 0.014f), middle), new Vector3(((next - at) * 0.5f) - 0.011f, 0.1f, (deep * 0.5f) - 0.011f), 0.022f, null, 0.012f, random.Next(9999), Hidden.Below);
                at = next;
            }
        }

        if (random.NextSingle() < 0.7f)
        {
            // An iron ring to tie a boat to.
            Vector3 ring = new(length * (0.3f + (random.NextSingle() * 0.4f)), -0.62f, half + 0.03f);
            here.Fine.Rod(new Brush(Coating.Plain, colors.Iron), [.. Enumerable.Range(0, 11).Select(index => ring + new Vector3(MathF.Sin(index * MathF.Tau / 10) * 0.12f, (MathF.Cos(index * MathF.Tau / 10) * 0.12f) - 0.1f, 0.02f))], _ => 0.016f, 5, false);
        }
    }

    // Where the stream meets a wall it runs in or out below it through an arch.
    private void Outfall(Site here, Vector3 near, Vector3 far, float half, float level, float reach, Random random)
    {
        (Vector2 from, Vector2 to) = (new Vector2(near.X, near.Z), new Vector2(far.X, far.Z));

        for (int index = 0; index + 1 < stream.Count; index++)
        {
            Variant met = Geometry2D.SegmentIntersectsSegment(from, to, stream[index], stream[index + 1]);

            if (met.VariantType != Variant.Type.Vector2)
            {
                continue;
            }

            float at = from.DistanceTo(met.AsVector2());
            float face = half + 0.075f;
            here.Main.Turned(new Brush(Coating.Plain, new Color(0.13f, 0.14f, 0.19f), 0, -0.85f), new Vector3(at, level, face), [new(reach, 0), new(0, 0.01f)], 20, new Basis(Vector3.Right, MathF.PI * 0.5f));

            for (int stone = 0; stone < 11; stone++)
            {
                float turn = ((stone + 0.5f) / 11 * MathF.PI) - (MathF.PI * 0.5f);
                Vector3 way = new(MathF.Sin(turn), MathF.Cos(turn), 0);
                here.Main.Slab(new Brush(Coating.Stone, colors.Stone, 0, 0.1f).Varied(random), new Vector3(at, level, face - 0.02f) + (way * (reach + 0.13f)), new Vector3(0.145f, 0.17f, 0.09f), 0.03f, new Basis(Vector3.Back, -turn), 0.014f, random.Next(999), Hidden.Back);
            }

            return;
        }
    }

    // Posts that reach down past the boards, an upper bar that lies on them and a lower one between.
    private void Rail(Site site, Vector3 from, Vector3 to, float height, Random random)
    {
        Brush wood = new Brush(Coating.Wood, colors.Walk.Darkened(0.12f)).Varied(random);
        int count = Math.Max((int)MathF.Round(from.DistanceTo(to) / 1.6f), 1);
        Vector3 along = (to - from).Normalized() * 0.08f;

        for (int index = 0; index <= count; index++)
        {
            Vector3 head = from.Lerp(to, index / (float)count);
            site.Main.Rod(wood.Varied(random), [head - new Vector3(0, height + 0.34f, 0), head + new Vector3(0, 0.05f, 0)], share => 0.062f - (0.006f * share), 7);

            if (index < count)
            {
                Vector3 next = from.Lerp(to, (index + 1) / (float)count);
                site.Main.Rod(wood.Varied(random), [head - along - new Vector3(0, 0.03f, 0), head.Lerp(next, 0.5f) - new Vector3(0, 0.05f, 0), next + along - new Vector3(0, 0.03f, 0)], _ => 0.044f, 6);
                site.Main.Rod(wood.Varied(random), [head - new Vector3(0, height * 0.5f, 0), next - new Vector3(0, height * 0.5f, 0)], _ => 0.032f, 5, false);
            }
        }
    }

    private void Fence(Site site, Vector3 from, Vector3 to, float height, Random random, bool isLast)
    {
        Brush wood = new Brush(Coating.Bark, colors.Walk.Darkened(0.1f)).Varied(random);
        float length = from.DistanceTo(to);
        int count = Math.Max((int)MathF.Round(length / 1.5f), 1);
        Vector3 side = Heading.Flat(to - from).Normalized().Cross(Vector3.Up);
        List<Vector3> heads = [];

        for (int index = 0; index <= count; index++)
        {
            Vector3 head = from.Lerp(to, index / (float)count) + (side * ((random.NextSingle() - 0.5f) * 0.05f));
            heads.Add(head);

            if (index < count || isLast)
            {
                site.Main.Rod(wood.Varied(random), [head + new Vector3(0, -height, 0), head + new Vector3((random.NextSingle() - 0.5f) * 0.1f, (random.NextSingle() * 0.08f) - 0.02f, (random.NextSingle() - 0.5f) * 0.1f)], share => 0.062f - (0.012f * share), 6);
            }
        }

        for (int index = 0; index < count; index++)
        {
            foreach (float low in new[] { 0.16f, 0.52f, 0.86f })
            {
                Vector3 along = (heads[index + 1] - heads[index]) * 0.06f;
                site.Main.Rod(wood.Varied(random, 0.14f), [heads[index] - along + (side * 0.055f) - new Vector3(0, low + ((random.NextSingle() - 0.5f) * 0.09f), 0), heads[index + 1] + along + (side * 0.055f) - new Vector3(0, low + ((random.NextSingle() - 0.5f) * 0.09f), 0)], share => 0.036f + (0.008f * MathF.Sin(share * 9)), 5);
            }
        }
    }
}
