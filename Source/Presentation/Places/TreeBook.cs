namespace Markwardt.LingeringSky;

/// <summary>
/// Grows every kind of tree and shrub in its usual size, as fine as it is seen from nearby or as simple as it is from further away.
/// The heart of a crown is itself painted with leaves, so that a gap between two sprays only shows more leaves in the shade.
/// </summary>
internal sealed class TreeBook
{
    private readonly PlaceColors colors = new();
    private readonly Color pale = new(0.86f, 0.82f, 0.76f);
    private readonly Color red = new(0.56f, 0.4f, 0.32f);

    /// <summary>Tells how large a kind usually is.</summary>
    /// <param name="kind">The kind.</param>
    /// <returns>The radius of its crown and its height.</returns>
    public (float Crown, float Height) Stature(PlantKind kind)
        => kind switch
        {
            PlantKind.Broad => (2.6f, 6.2f),
            PlantKind.Pear => (2.4f, 5.6f),
            PlantKind.Willow => (3, 6.9f),
            PlantKind.Birch => (1.9f, 8.2f),
            PlantKind.Poplar => (1.35f, 10.5f),
            PlantKind.Spruce => (2.2f, 9.6f),
            PlantKind.Pine => (2.5f, 9.6f),
            PlantKind.Bramble => (1.25f, 1.25f),
            PlantKind.Fern => (0.85f, 0.75f),
            _ => (1.1f, 1.6f)
        };

    /// <summary>Grows a plant.</summary>
    /// <param name="site">Where it is built, with its foot at the origin.</param>
    /// <param name="kind">Its kind, which is none of what only lies about.</param>
    /// <param name="variant">Which of its kind it is.</param>
    /// <param name="tint">The color of its leaves.</param>
    /// <param name="other">Another color that some of them have.</param>
    /// <param name="isNear">Whether it is seen from nearby. Otherwise everything about it is a sheet of leaves.</param>
    public void Grow(Site site, PlantKind kind, int variant, Color tint, Color other, bool isNear)
    {
        Random random = new(((int)kind * 101) + (variant * 7919) + 5);

        switch (kind)
        {
            case PlantKind.Willow:
                Willow(site, random, tint, other, isNear);
                break;

            case PlantKind.Birch:
                Slender(site, random, tint, other, isNear, pale, 9, 0.3f, 0.86f);
                break;

            case PlantKind.Poplar:
                Slender(site, random, tint, other, isNear, colors.Bark, 12, 0.13f, 0.93f);
                break;

            case PlantKind.Spruce:
                Spruce(site, random, tint, other, isNear);
                break;

            case PlantKind.Pine:
                Pine(site, random, tint, other, isNear);
                break;

            case PlantKind.Shrub or PlantKind.Blossom:
                Shrub(site, random, tint, other, isNear, kind == PlantKind.Blossom);
                break;

            case PlantKind.Bramble:
                Bramble(site, random, tint, other, isNear);
                break;

            case PlantKind.Fern:
                Fern(site, random, tint, other, isNear);
                break;

            default:
                Broad(site, random, tint, other, isNear, kind == PlantKind.Pear);
                break;
        }
    }

    private Color Mixed(Color one, Color other, float share)
        => one.Lerp(other, Math.Clamp(share, 0, 1));

    private Vector3 Round(float turn)
        => new(MathF.Sin(turn), 0, MathF.Cos(turn));

    private void Broad(Site site, Random random, Color tint, Color other, bool isNear, bool isPear)
    {
        (float crown, float height) = Stature(isPear ? PlantKind.Pear : PlantKind.Broad);
        float middle = height - (crown * 0.84f);
        Vector3 bend = new((random.NextSingle() - 0.5f) * 0.5f, 0, (random.NextSingle() - 0.5f) * 0.5f);
        Stem(site, random, [new(0, -0.5f, 0), new(0, 0, 0), new(0, 0.35f, 0), (bend * 0.4f) + new Vector3(0, middle * 0.45f, 0), bend + new Vector3(0, middle * 0.8f, 0), (bend * 0.6f) + new Vector3(0, middle + (crown * 0.35f), 0)], 0.15f + (crown * 0.05f), colors.Bark, true, isNear);

        for (int branch = 0; branch < 5 && isNear; branch++)
        {
            Vector3 aside = Round((branch * MathF.Tau / 5) + (random.NextSingle() * 0.8f));
            Vector3 start = (bend * 0.7f) + new Vector3(0, middle * (0.55f + (branch * 0.07f)), 0);
            site.Main.Rod(new Brush(Coating.Bark, colors.Bark), [start, start + (aside * crown * 0.25f) + new Vector3(0, crown * 0.2f, 0), start + (aside * crown * 0.6f) + new Vector3(0, crown * 0.45f, 0)], share => 0.15f * (1 - (share * 0.7f)), 5, false, _ => -0.2f);
        }

        int count = 9;
        Vector3 heart = new(0, middle - (crown * 0.25f), 0);

        for (int index = 0; index < count; index++)
        {
            float up = ((index + 0.5f) / count * 1.7f) - 0.62f;
            float round = MathF.Sqrt(MathF.Max(1 - (up * up * 0.8f), 0.05f));
            Vector3 off = (Round(index * 2.39996f) * round * 0.62f) + new Vector3(0, up * 0.62f, 0) + (new Vector3(random.NextSingle() - 0.5f, (random.NextSingle() - 0.5f) * 0.6f, random.NextSingle() - 0.5f) * 0.3f);
            float size = crown * (0.42f + (random.NextSingle() * 0.15f));
            Color own = Mixed(tint, other, (random.NextSingle() * 0.6f) + (up > 0.4f ? 0.15f : 0));
            int seed = random.Next(100000);
            Puff(site, new Vector3(0, middle, 0) + (off * crown), new Vector3(size, size * 0.86f, size), heart, crown, own, new Random(seed), isPear ? Spray.Small : Spray.Bunch, isPear ? Spray.Bunch : Spray.Bough, isNear, isPear);
        }
    }

    // Tall and narrow: puffs of leaves one above the other around a stem that goes all the way up.
    private void Slender(Site site, Random random, Color tint, Color other, bool isNear, Color bark, int count, float from, float to)
    {
        (float crown, float height) = Stature(count > 9 ? PlantKind.Poplar : PlantKind.Birch);
        Vector3 bend = new((random.NextSingle() - 0.5f) * 0.6f, 0, (random.NextSingle() - 0.5f) * 0.6f);
        Stem(site, random, [new(0, -0.5f, 0), new(0, 0, 0), new(0, 0.3f, 0), (bend * 0.5f) + new Vector3(0, height * 0.3f, 0), bend + new Vector3(0, height * 0.6f, 0), (bend * 0.5f) + new Vector3(0, height * 0.86f, 0)], 0.17f, bark, false, isNear);

        for (int index = 0; index < count; index++)
        {
            float share = (index + 0.5f) / count;
            float up = Mathf.Lerp(from, to, share);
            float wide = crown * MathF.Sin(MathF.PI * (0.18f + (share * 0.72f)));
            Vector3 middle = (bend * up) + new Vector3(0, height * up, 0) + (Round((index * 2.39996f) + random.NextSingle()) * wide * (count > 9 ? 0.26f : 0.42f));
            float size = (wide * (count > 9 ? 0.72f : 0.52f)) + (crown * 0.1f);
            Color own = Mixed(tint, other, random.NextSingle() * 0.6f);
            int seed = random.Next(100000);
            Puff(site, middle, new Vector3(size, size * (count > 9 ? 1.35f : 1.05f), size), new Vector3(0, middle.Y - (size * 0.8f), 0), crown * 1.4f, own, new Random(seed), Spray.Small, Spray.Bunch, isNear, false);
        }
    }

    // A round mass of leaves: a closed heart that is painted with leaves itself, and sprays that lie on its outside like shingles, with a few that stick out.
    private void Puff(Site site, Vector3 middle, Vector3 radii, Vector3 heart, float crown, Color tint, Random random, Spray first, Spray second, bool isNear, bool isPear)
    {
        float Lit(Vector3 way, Vector3 place)
            => (way.Y * 0.32f) + ((place.Y - heart.Y) / crown * 0.24f) - 0.1f;

        Heart(site, Spray.Mass, middle, radii * (isNear ? 0.8f : 0.93f), tint, (way, place) => Lit(way, place) - (isNear ? 0.17f : 0.05f), isNear, random.Next(1000));
        float size = MathF.Max(radii.X, radii.Y);
        int count = isNear ? 15 + (int)(size * 3) : 3;

        for (int index = 0; index < count; index++)
        {
            float up = isNear ? 1 - ((index + 0.5f) / count * 1.84f) : 0.45f - (index * 0.45f);
            Vector3 way = (Round((index * 2.39996f) + (middle.X * 5)) * MathF.Sqrt(MathF.Max(1 - (up * up), 0))) + new Vector3(0, up, 0);
            Vector3 place = middle + (way * radii * (0.84f + (random.NextSingle() * 0.18f)));
            Vector3 facing = ((place - heart).Normalized() + (way * 0.55f)).Normalized();
            Color leaf = Mixed(tint, tint.Lightened(0.16f), up * 0.6f);
            float light = Lit(way, place) + ((random.NextSingle() - 0.5f) * 0.12f);
            Lay(site.Main, index % 4 == 3 ? second : first, leaf, place, way, size * (isNear ? 0.5f + (random.NextSingle() * 0.16f) : 0.86f), random, light, 0.05f + (size * 0.02f), facing);

            // Sprays that stand out let the outline look leafy from every side.
            if (isNear && index % 3 == 1)
            {
                Vector3 across = way.Cross(new Vector3(random.NextSingle() - 0.5f, 0.6f, random.NextSingle() - 0.5f)).Normalized();
                float half = size * 0.42f;
                site.Main.Card(Spray.Wisp, leaf, middle + (way * radii * 1.03f), across * half, across.Cross(way).Normalized() * half, facing, light + 0.05f, 0.06f, 0.08f, 0);
            }

            if (isNear && isPear && index % 6 == 2 && up < 0.35f)
            {
                site.Main.Turned(new Brush(Coating.Plain, new Color(0.84f, 0.68f, 0.26f), 0, 0.08f), place + (way * 0.07f) - new Vector3(0, 0.2f, 0), [new(0, 0), new(0.078f, 0.06f), new(0.04f, 0.15f), new(0, 0.2f)], 5);
            }
        }
    }

    private void Heart(Site site, Spray spray, Vector3 middle, Vector3 radii, Color tint, Func<Vector3, Vector3, float> light, bool isNear, int seed)
    {
        (int columns, int rows) = isNear ? (8, 6) : (6, 4);

        Vector3 Way(float u, float v)
            => new(MathF.Sin(u * MathF.Tau) * MathF.Sin(v * MathF.PI), MathF.Cos(v * MathF.PI), MathF.Cos(u * MathF.Tau) * MathF.Sin(v * MathF.PI));

        Vector3 At(float u, float v)
            => middle + (Way(u, v) * radii * (1 + (0.08f * MathF.Sin((u * MathF.Tau * 3) + seed) * MathF.Sin(v * MathF.PI))));

        site.Main.Quilt(spray, new Vector2I(columns / 2, 2), columns, rows, At, (u, v) => (Way(u, v) + new Vector3(0, 0.45f, 0)).Normalized(), (u, v) => (tint, MathF.Max(light(Way(u, v), At(u, v)), -0.32f)), (_, _) => 0.05f);
    }

    private void Stem(Site site, Random random, IReadOnlyList<Vector3> way, float girth, Color bark, bool hasRoots, bool isNear)
    {
        float Girth(float share)
            => girth * (share < 0.15f ? 1.7f : share < 0.35f ? 1.3f : share < 0.5f ? 1.05f : Mathf.Lerp(1.02f, 0.3f, (share - 0.5f) * 2));

        if (!isNear)
        {
            Vector3 top = way[^2];
            site.Main.Quilt(Spray.Bark, new Vector2I(2, 2), 4, 2, (u, v) => (top * (1 - v)) + (Round(u * MathF.Tau) * Girth(1 - (v * 0.94f)) * (v > 0.4f ? 1.1f : 1.5f)), (u, _) => Round(u * MathF.Tau), (_, v) => (Colors.White, (bark.R > 0.7f ? 0.55f : 0.05f) - (0.3f * (1 - v))));
            return;
        }

        Brush brush = new Brush(Coating.Bark, bark).Varied(random, 0.12f);
        site.Main.Rod(brush, way, Girth, 7, false, share => (share * -0.5f) + 0.1f);

        for (int root = 0; root < 5 && hasRoots; root++)
        {
            Vector3 aside = Round((root * MathF.Tau / 5) + (random.NextSingle() * 0.8f));
            site.Main.Rod(brush, [(aside * girth * 0.8f) + new Vector3(0, 0.34f, 0), (aside * girth * 1.7f) + new Vector3(0, 0.08f, 0), (aside * girth * 3) + new Vector3(0, -0.12f, 0)], share => girth * 0.5f * (1 - (share * 0.6f)), 5, false);
        }
    }

    // A willow: limbs that rise and bend over, a dome of leaves on them, and curtains that hang from the dome in tiers, each over the upper edge of the next.
    private void Willow(Site site, Random random, Color tint, Color other, bool isNear)
    {
        (float crown, float height) = Stature(PlantKind.Willow);
        Vector3 bend = new((random.NextSingle() - 0.5f) * 0.7f, 0, (random.NextSingle() - 0.5f) * 0.7f);
        float fork = height * 0.36f;
        Stem(site, random, [new(0, -0.5f, 0), new(0, 0, 0), new(0, 0.4f, 0), (bend * 0.6f) + new Vector3(0, fork * 0.6f, 0), bend + new Vector3(0, fork * 1.1f, 0), (bend * 1.2f) + new Vector3(0, height * 0.7f, 0)], 0.36f, colors.Bark, true, isNear);

        for (int limb = 0; limb < 7 && isNear; limb++)
        {
            Vector3 aside = Round((limb * MathF.Tau / 7) + (random.NextSingle() * 0.6f));
            Vector3 start = (bend * (0.8f + (limb * 0.04f))) + new Vector3(0, fork * (0.8f + (limb * 0.07f)), 0);
            float reach = crown * (0.54f + (random.NextSingle() * 0.14f));
            site.Main.Rod(new Brush(Coating.Bark, colors.Bark), [start, start + (aside * reach * 0.25f) + new Vector3(0, height * 0.2f, 0), start + (aside * reach * 0.62f) + new Vector3(0, height * 0.39f, 0), start + (aside * reach) + new Vector3(0, height * 0.36f, 0)], share => 0.17f * (1 - (share * 0.82f)), 5, false, share => -0.12f - (share * 0.2f));
        }

        float lobes = random.NextSingle() * MathF.Tau;

        // Where the dome is, by the way around it and how far one has come from its top to its rim.
        Vector3 Dome(float turn, float share, float ease)
        {
            float round = MathF.Sin(share * 1.42f) * crown * (0.9f + (0.1f * MathF.Sin((turn * 3) + lobes)) + (0.05f * MathF.Sin((turn * 7) - lobes)) + ease);
            float high = height - (crown * 0.86f * (1 - MathF.Cos(share * 1.42f))) - (0.13f * crown * share * MathF.Sin((turn * 4) + (lobes * 2)));
            return (Round(turn) * round) + new Vector3(bend.X * 0.6f, high + (ease * crown), bend.Z * 0.6f);
        }

        Vector3 Out(float turn, float share)
            => ((Round(turn) * MathF.Sin(share * 1.42f)) + new Vector3(0, MathF.Cos(share * 1.42f) + 0.25f, 0)).Normalized();

        // Seen from below it is a ceiling of leaves with the limbs in front of it.
        site.Main.Quilt(Spray.Mass, new Vector2I(isNear ? 7 : 4, isNear ? 4 : 3), isNear ? 14 : 8, isNear ? 4 : 3, (u, v) => Dome(u * MathF.Tau, v * 0.94f, isNear ? -0.045f : -0.03f), (u, v) => Out(u * MathF.Tau, v), (_, v) => (Mixed(tint, other, 0.2f), 0.2f - (0.3f * v)), (_, v) => 0.05f * v);
        // Where a tier begins on the dome, how many curtains it has, how far they fall, how light they are, how far they stand off the dome and how far below it they begin.
        (float From, int Count, float Fall, float Light, float Ease, float Below)[] tiers = isNear
            ? [
                (0.02f, 7, 1.4f, 0.32f, 0.012f, 0), (0.18f, 10, 1.6f, 0.26f, 0.014f, 0), (0.36f, 13, 1.8f, 0.19f, 0.012f, 0), (0.54f, 15, 2, 0.12f, 0.01f, 0), (0.7f, 16, 2.1f, 0.06f, 0.006f, 0),
                (0.86f, 17, 2.3f, 0, 0, 0), (0.95f, 15, 2.2f, -0.04f, -0.015f, 0.7f), (0.99f, 11, 2.3f, -0.08f, -0.03f, 1.6f), (0.68f, 9, 2.6f, -0.16f, -0.1f, 0.1f), (0.62f, 5, 2.4f, -0.2f, -0.12f, 0.8f)
            ]
            : [(0.02f, 6, 2, 0.3f, 0.012f, 0), (0.34f, 9, 2.4f, 0.18f, 0.014f, 0), (0.64f, 10, 2.8f, 0.07f, 0.006f, 0), (0.88f, 11, 3, -0.02f, 0, 0), (0.94f, 12, 2.7f, -0.05f, -0.012f, 0.5f), (0.98f, 8, 2.5f, -0.1f, -0.03f, 1.3f)];

        foreach ((float from, int count, float fall, float light, float ease, float below) in tiers)
        {
            for (int index = 0; index < count; index++)
            {
                float turn = ((index + (random.NextSingle() * 0.5f)) / count * MathF.Tau) + (from * 9) + below;
                float spread = MathF.Tau / count * (below > 1 ? 0.98f : 1.36f) * (0.86f + (random.NextSingle() * 0.24f));
                float off = ease + (random.NextSingle() * 0.03f);
                float length = fall * (0.66f + (random.NextSingle() * 0.56f));
                float over = MathF.Min(1 - from, 0.3f) * crown * 1.42f;
                Color own = Mixed(tint, other, random.NextSingle() * 0.55f);
                float tone = light + ((random.NextSingle() - 0.5f) * 0.16f);
                float least = 0.55f + (random.NextSingle() * 1.1f);
                site.Main.Quilt(Spray.Veil, Vector2I.One, 2, isNear ? 4 : 3, (u, v) =>
                {
                    // It lies on the dome as far as that goes, and hangs down from its rim.
                    float gone = v * length;
                    float way = turn + ((u - 0.5f) * spread);
                    Vector3 place = Dome(way, below > 0 ? from : from + (MathF.Min(gone, over) / (crown * 1.42f)), off);
                    float hanging = below > 0 ? gone : MathF.Max(gone - over, 0);
                    place += (Round(way) * hanging * 0.1f) - new Vector3(0, below + hanging, 0);
                    return place with { Y = MathF.Max(place.Y, least * v) };
                }, (u, v) => (Out(turn + ((u - 0.5f) * spread), from) + new Vector3(0, 0.25f * (1 - v), 0)).Normalized(), (_, v) => (own, tone + 0.07f - (0.2f * v)), (_, v) => (below > 0 ? 0.08f : 0.02f) + (0.14f * v * v));
            }
        }
    }

    // Boughs in tiers, each a little shorter than the one below, around a cone that is painted with needles itself.
    private void Spruce(Site site, Random random, Color tint, Color other, bool isNear)
    {
        (float crown, float height) = Stature(PlantKind.Spruce);

        if (isNear)
        {
            site.Main.Rod(new Brush(Coating.Bark, red), [new(0, -0.5f, 0), new(0, 0.4f, 0), new(0, height * 0.5f, 0), new(0, height * 0.97f, 0)], share => 0.22f * (1 - (share * 0.92f)), 6, false, _ => -0.25f);
        }

        float Wide(float share)
            => crown * MathF.Pow(1 - share, 0.86f);

        site.Main.Quilt(Spray.Pelt, new Vector2I(isNear ? 5 : 3, 4), isNear ? 10 : 6, isNear ? 8 : 4, (u, v) =>
        {
            float share = 0.97f - (v * 0.93f);
            return (Round(u * MathF.Tau) * Wide(share) * (isNear ? 0.6f : 0.7f) * (1 + (0.1f * MathF.Sin((u * 5 * MathF.Tau) + (v * 40))))) + new Vector3(0, height * share, 0);
        }, (u, _) => (Round(u * MathF.Tau) + new Vector3(0, 0.4f, 0)).Normalized(), (_, v) => (tint, (isNear ? -0.2f : -0.08f) + (0.24f * (1 - v)) - (0.12f * v)), (_, _) => 0.03f);
        int tiers = isNear ? 14 : 9;

        for (int tier = 0; tier < tiers; tier++)
        {
            float share = 0.03f + (0.93f * MathF.Pow(tier / (float)tiers, 0.9f));
            int count = isNear ? 5 + (int)((1 - share) * 6) : 4 + (int)((1 - share) * 2.5f);

            for (int bough = 0; bough < count; bough++)
            {
                float turn = ((bough + (random.NextSingle() * 0.5f)) / count * MathF.Tau) + (tier * 1.7f);
                float reach = (Wide(share) * (0.78f + (random.NextSingle() * 0.42f))) + 0.12f;
                Vector3 aside = Round(turn);
                Vector3 root = new(0, height * (share + 0.045f), 0);
                Vector3 tip = (aside * reach) + new Vector3(0, (height * share) - (reach * 0.3f) + 0.1f, 0);
                float half = (reach * 0.4f) + (isNear ? 0.12f : 0.34f);
                float light = -0.12f + (0.26f * share) + ((random.NextSingle() - 0.5f) * 0.16f);
                site.Main.Card(Spray.Needle, Mixed(tint, other, random.NextSingle() * 0.6f), (root + tip) * 0.5f, Round(turn - (MathF.PI * 0.5f)) * half, (root - tip) * 0.52f, (aside + new Vector3(0, 0.75f, 0)).Normalized(), light - 0.08f, 0.06f, 0, -0.26f);
            }
        }

        site.Main.Card(Spray.Needle, other, new Vector3(0, height * 0.97f, 0), new Vector3(0.24f, 0, 0), new Vector3(0, 0.42f, 0), Vector3.Up, 0.1f, 0.02f, 0.04f, 0.1f);
        site.Main.Card(Spray.Needle, other, new Vector3(0, height * 0.97f, 0), new Vector3(0, 0, 0.24f), new Vector3(0, 0.42f, 0), Vector3.Up, 0.1f, 0.02f, 0.04f, 0.1f);
    }

    // A bare, red trunk with flat clouds of needles at its head.
    private void Pine(Site site, Random random, Color tint, Color other, bool isNear)
    {
        (float crown, float height) = Stature(PlantKind.Pine);
        Vector3 bend = new((random.NextSingle() - 0.5f) * 1.4f, 0, (random.NextSingle() - 0.5f) * 1.4f);
        Stem(site, random, [new(0, -0.5f, 0), new(0, 0, 0), new(0, 0.4f, 0), (bend * 0.3f) + new Vector3(0, height * 0.3f, 0), (bend * 0.8f) + new Vector3(0, height * 0.62f, 0), bend + new Vector3(0, height * 0.9f, 0)], 0.22f, red, true, isNear);

        for (int cloud = 0; cloud < 8; cloud++)
        {
            float share = cloud / 7f;
            float up = 0.5f + (0.42f * share);
            float off = crown * (0.56f - (0.3f * share)) * (cloud == 7 ? 0.1f : 1);
            Vector3 aside = Round((cloud * 2.39996f) + (random.NextSingle() * 0.6f));
            Vector3 stem = (bend * Math.Clamp(up, 0, 0.9f)) + new Vector3(0, height * (up - 0.07f), 0);
            Vector3 middle = stem + (aside * off) + new Vector3(0, height * 0.07f, 0);
            float size = crown * (0.5f - (0.07f * share)) * (0.9f + (random.NextSingle() * 0.2f));

            if (isNear)
            {
                site.Main.Rod(new Brush(Coating.Bark, red), [stem - new Vector3(0, 0.3f, 0), stem.Lerp(middle, 0.55f), middle], part => 0.09f * (1 - (part * 0.6f)), 4, false, _ => -0.2f);
            }

            Color own = Mixed(tint, other, random.NextSingle() * 0.7f);
            Random fine = new(random.Next(100000));
            Vector3 radii = new(size, size * 0.66f, size);
            Heart(site, Spray.Pelt, middle, radii * (isNear ? 0.8f : 0.94f), own, (way, _) => (way.Y * 0.3f) - (isNear ? 0.1f : 0) + (share * 0.12f), isNear, cloud * 3);
            int count = isNear ? 20 : 5;

            for (int index = 0; index < count; index++)
            {
                float turn = index * 2.39996f;
                float rise = isNear ? 0.92f - (index / 20f * 1.5f) : 0.3f - (index * 0.14f);
                Vector3 way = (Round(turn) * MathF.Sqrt(MathF.Max(1 - (rise * rise), 0))) + new Vector3(0, rise, 0);
                Vector3 place = middle + (way * radii * 0.92f);

                // Its tufts of needles point outward and up, as if they reached for the light.
                Vector3 stretch = ((Round(turn) * 0.75f) + new Vector3(0, 0.35f + (rise * 0.5f), 0)).Normalized();
                float half = size * (isNear ? 0.34f + (fine.NextSingle() * 0.14f) : 0.66f);
                site.Main.Card(Spray.Needle, Mixed(own, other, fine.NextSingle() * 0.5f), place, Round(turn - (MathF.PI * 0.5f)) * half, stretch * -half, (way + new Vector3(0, 0.6f, 0)).Normalized(), (rise * 0.26f) + (share * 0.12f) + ((fine.NextSingle() - 0.5f) * 0.16f), 0.07f, 0.03f, -0.1f);
            }
        }
    }

    private void Shrub(Site site, Random random, Color tint, Color other, bool isNear, bool isBlooming)
    {
        int count = 5;
        Vector3 heart = new(0, 0.15f, 0);

        for (int index = 0; index < count; index++)
        {
            bool isTop = index == count - 1;
            float size = isTop ? 0.66f : 0.56f + (random.NextSingle() * 0.12f);
            Vector3 middle = isTop ? new Vector3((random.NextSingle() - 0.5f) * 0.3f, 1.02f, (random.NextSingle() - 0.5f) * 0.3f) : (Round((index + (random.NextSingle() * 0.4f)) * MathF.Tau / (count - 1)) * 0.52f) + new Vector3(0, 0.42f + (random.NextSingle() * 0.14f), 0);
            Color own = Mixed(tint, other, random.NextSingle() * 0.5f);
            int seed = random.Next(100000);
            Puff(site, middle, new Vector3(size, size * 0.96f, size), heart, 1.5f, own, new Random(seed), isBlooming ? Spray.Blossom : Spray.Small, isBlooming ? Spray.Small : Spray.Bunch, isNear, false);
        }
    }

    // A low mound of leaves with canes that arch over it and hang down in front.
    private void Bramble(Site site, Random random, Color tint, Color other, bool isNear)
    {
        for (int index = 0; index < 3; index++)
        {
            Vector3 middle = (Round((index * MathF.Tau / 3) + random.NextSingle()) * 0.42f) + new Vector3(0, 0.34f, 0);
            Heart(site, Spray.Mass, middle, new Vector3(0.68f, 0.5f, 0.68f), Mixed(tint, other, random.NextSingle() * 0.4f), (way, _) => (way.Y * 0.28f) - 0.2f, isNear, index + 3);
        }

        int count = isNear ? 17 : 6;

        for (int cane = 0; cane < count; cane++)
        {
            float turn = cane * 2.39996f;
            float far = isNear ? 0.28f + (0.62f * ((cane * 0.618f) % 1)) : 0.62f;
            float half = 0.46f + (random.NextSingle() * 0.16f);
            float high = 1.06f - (far * 0.62f) + (random.NextSingle() * 0.16f);
            Vector3 lean = (Round(turn) * 0.24f) + new Vector3(0, half * 0.92f, 0);
            site.Main.Card(Spray.Bramble, Mixed(tint, other, random.NextSingle() * 0.8f), (Round(turn) * far) + new Vector3(0, high - (half * 0.62f), 0), Round(turn + (MathF.PI * 0.5f) + ((random.NextSingle() - 0.5f) * 0.9f)) * half * 1.1f, lean, (Round(turn) + new Vector3(0, 0.6f, 0)).Normalized(), 0.12f - (far * 0.12f) + ((random.NextSingle() - 0.5f) * 0.12f), 0, 0.05f, 0.3f);
        }
    }

    // Fronds rise from one root and bow outward to all sides.
    private void Fern(Site site, Random random, Color tint, Color other, bool isNear)
    {
        int count = isNear ? 13 : 7;

        for (int frond = 0; frond < count; frond++)
        {
            float turn = frond * 2.39996f;
            float length = (0.72f + (random.NextSingle() * 0.34f)) * (frond < count / 3 ? 0.8f : 1);
            float rise = frond < count / 3 ? 0.78f : 0.42f + (random.NextSingle() * 0.2f);
            float wide = 0.46f + (random.NextSingle() * 0.1f);
            Vector3 aside = Round(turn);
            Vector3 across = Round(turn + (MathF.PI * 0.5f)) * wide;
            Color own = Mixed(tint, other, random.NextSingle() * 0.7f);
            site.Main.Quilt(Spray.Fern, Vector2I.One, 1, isNear ? 4 : 2, (u, v) =>
            {
                float share = 1 - v;
                return (aside * length * share * (0.55f + (0.45f * share))) + new Vector3(0, (rise * MathF.Sin(share * 2.15f)) - 0.03f, 0) + (across * (u - 0.5f));
            }, (_, v) => ((aside * 0.5f * (1 - v)) + Vector3.Up).Normalized(), (_, v) => (own, 0.16f - (0.42f * v * v)), (_, v) => 0.05f * (1 - v));
        }
    }

    // Lays a spray on a surface that faces a way, turned about it by chance.
    private void Lay(Carver carver, Spray spray, Color tint, Vector3 place, Vector3 way, float half, Random random, float light, float sway, Vector3 facing)
    {
        Vector3 across = (MathF.Abs(way.Y) > 0.95f ? Vector3.Right : Vector3.Up).Cross(way).Normalized();
        Vector3 up = way.Cross(across);
        float turn = (random.NextSingle() - 0.5f) * 1.5f;
        Vector3 tilt = way * ((random.NextSingle() - 0.5f) * 0.7f);
        Vector3 right = ((across * MathF.Cos(turn)) + (up * MathF.Sin(turn)) + tilt).Normalized();
        Vector3 rise = ((up * MathF.Cos(turn)) - (across * MathF.Sin(turn)) + (way * 0.22f)).Normalized();
        carver.Card(spray, tint, place, right * half, rise * half, facing, light, sway, sway, 0.1f);
    }
}
