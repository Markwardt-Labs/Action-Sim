namespace Markwardt.LingeringSky;

/// <summary>
/// Sows grass, flowers and ferns wherever nothing is paved, trodden or built. A lawn of short blades is only there around the eye, taller
/// growth in drifts reaches further, and broad tufts stand in for both of them in the distance.
/// </summary>
/// <param name="plan">The place.</param>
/// <param name="terrain">Its land.</param>
/// <param name="land">Knows what the land is covered with.</param>
/// <param name="extents">How many meters each picture covers, by its number.</param>
internal sealed class Sower(ScenePlan plan, Terrain terrain, Landscaper land, IReadOnlyList<Vector2> extents)
{
    private readonly Weave weave = new(5);
    private readonly Building[] rooms = [.. plan.Buildings.Where(building => building.IsHollow)];
    private readonly float blend = 12;
    private readonly float dense = 0.5f;
    private readonly float loose = 0.72f;
    private readonly float sparse = 1.5f;
    private Facets? lawn;
    private Facets? tall;
    private Facets? broad;
    private Facets? fern;

    /// <summary>How many meters wide the squares are that it sows one by one.</summary>
    public int Square => 80;

    /// <summary>Gets the shapes ready that everything it sows has.</summary>
    public void Prepare()
    {
        lawn = Shaped(3, 0.36f, 0.15f, 0.24f);
        tall = Shaped(3, 0.4f, 0.33f, 0.05f);
        broad = Shaped(2, 0.95f, 0.27f, 0);
        Site site = new(new Carver(Transform3D.Identity, extents), new Carver(Transform3D.Identity, extents), new Facets());
        new TreeBook().Grow(site, PlantKind.Fern, 1, Colors.White, new Color(1, 0.9f, 0.8f), false);
        fern = site.Main.Leaf;
        fern.Seal();
    }

    /// <summary>Sows a square.</summary>
    /// <param name="corner">Its corner with the least X and Z.</param>
    /// <returns>What grows there.</returns>
    public IEnumerable<ScenePart> Sow(Vector2 corner)
    {
        Random random = new((int)((corner.X * 131) + corner.Y));

        // The nearer to the eye something goes out, the smaller are the parts that can be left out as a whole.
        Crowd[] lawns = [.. Enumerable.Range(0, 16).Select(_ => new Crowd())];
        Crowd[] drifts = [.. Enumerable.Range(0, 4).Select(_ => new Crowd())];
        (Crowd ferns, Crowd tufts) = (new(), new());
        float[] steps = [dense, loose, sparse];

        for (int layer = 0; layer < 3; layer++)
        {
            // One try in each cell of a grid leaves no bare patches, as plain chance would.
            int columns = (int)(Square / steps[layer]);

            for (int index = 0; index < columns * columns; index++)
            {
                Vector2 place = corner + ((new Vector2(index % columns, index / columns) + new Vector2(random.NextSingle(), random.NextSingle())) * Square / columns);
                float chance = random.NextSingle();
                float fertile = land.Fertile(place);

                if (fertile < 0.16f + (chance * 0.7f) || Behind(place) > 2 || rooms.Any(room => room.IsInside(place)))
                {
                    continue;
                }

                if (layer == 1)
                {
                    Drift(drifts[Part(place - corner, 2)], ferns, place, random);
                }
                else if (layer == 2)
                {
                    Lawn(tufts, place, random, true);
                }
                else
                {
                    Lawn(lawns[Part(place - corner, 4)], place, random, false);
                }
            }
        }

        foreach (Crowd crowd in lawns)
        {
            yield return new ScenePart(PaintKind.Grass, lawn!) { Crowd = crowd, Span = new Vector3(0, 30, blend), HasShadow = false };
        }

        foreach (Crowd crowd in drifts)
        {
            yield return new ScenePart(PaintKind.Grass, tall!) { Crowd = crowd, Span = new Vector3(0, 56, blend), HasShadow = false };
        }

        yield return new ScenePart(PaintKind.Grass, fern!) { Crowd = ferns, Span = new Vector3(0, 50, blend), HasShadow = false };
        yield return new ScenePart(PaintKind.Grass, broad!) { Crowd = tufts, Span = new Vector3(30, 100, blend), HasShadow = false };
    }

    // The number of the part a place lies in when a square is divided into so many each way.
    private int Part(Vector2 off, int parts)
        => Math.Min((int)(off.X * parts / Square), parts - 1) + (Math.Min((int)(off.Y * parts / Square), parts - 1) * parts);

    private float Behind(Vector2 place)
        => plan.Forest?.Depth(place) ?? (plan.Bounds.Grow(14).HasPoint(place) ? -99 : 99);

    // Short grass takes its color from the meadow under it. Here and there clover or daisies stand in it.
    private void Lawn(Crowd crowd, Vector2 place, Random random, bool isFar)
    {
        float bloom = weave.Deep(place.X * 0.09f, (place.Y * 0.09f) + 20, 64, 64);
        float chance = random.NextSingle();
        Spray spray = isFar ? (chance < 0.6f ? Spray.Turf : Spray.Meadow)
            : bloom > 0.3f && chance < 0.3f ? Spray.Clover
            : bloom < -0.34f && chance < 0.2f ? Spray.Daisy
            : chance > 0.93f ? Spray.Weed
            : Spray.Turf;
        float size = 0.8f + (random.NextSingle() * 0.5f);
        float high = size * (0.72f + (random.NextSingle() * 0.6f)) * (spray == Spray.Turf ? 1 : 1.15f);
        Put(crowd, place, random, new Vector3(size, high, size), spray, spray is Spray.Turf or Spray.Meadow ? null : new Color(0.42f, 0.54f, 0.26f));
    }

    // Taller growth stands together with its own kind: ferns under trees, broad blades and bellflowers where it is damp, heather high up where it is dry.
    private void Drift(Crowd crowd, Crowd ferns, Vector2 place, Random random)
    {
        float chance = random.NextSingle();
        float drift = weave.Deep(place.X * 0.07f, place.Y * 0.07f, 64, 64);
        float shade = land.Littered(place);
        float edge = Behind(place);

        if (drift + (shade * 0.5f) + (edge > -5 ? 0.35f : 0) < -0.3f + (chance * 0.75f))
        {
            return;
        }

        float kind = random.NextSingle();
        float bloom = weave.Deep((place.X * 0.1f) + 31, place.Y * 0.1f, 64, 64);
        float above = terrain.Height(place.X, place.Y) - (plan.Water ?? 0);
        bool isShaded = shade > 0.5f || edge > -3.5f;
        Spray spray = isShaded ? (kind < 0.22f ? Spray.Fern : kind < 0.5f ? Spray.Weed : kind < 0.7f ? Spray.Bell : Spray.Meadow)
            : above < 1.7f ? (kind < 0.2f ? Spray.Blades : kind < 0.36f && bloom > 0 ? Spray.Bell : kind < 0.62f ? Spray.Plume : Spray.Meadow)
            : above > 8 && bloom > 0.12f ? (kind < 0.62f ? Spray.Heather : kind < 0.75f ? Spray.Plume : Spray.Meadow)
            : bloom > 0.32f ? (kind < 0.3f ? Spray.Daisy : kind < 0.42f ? Spray.Flowers : Spray.Meadow)
            : bloom < -0.34f ? (kind < 0.32f ? Spray.Bell : kind < 0.42f ? Spray.Weed : Spray.Meadow)
            : kind < 0.62f ? Spray.Meadow : kind < 0.8f ? Spray.Plume : kind < 0.92f ? Spray.Seeds : Spray.Tuft;
        float size = (0.62f + (random.NextSingle() * 0.5f)) * (1 + (Math.Clamp(drift, -0.3f, 0.6f) * 0.5f));
        Color? tint = spray switch
        {
            Spray.Fern => new Color(0.44f, 0.55f, 0.27f).Lerp(new Color(0.72f, 0.54f, 0.27f), random.NextSingle() * random.NextSingle()),
            Spray.Weed or Spray.Blades or Spray.Heather or Spray.Bell or Spray.Daisy => new Color(0.4f, 0.52f, 0.27f).Lerp(new Color(0.53f, 0.57f, 0.3f), random.NextSingle()),
            _ => null
        };
        Put(spray == Spray.Fern ? ferns : crowd, place, random, new Vector3(size, size * (0.78f + (random.NextSingle() * 0.5f)) * (spray is Spray.Daisy or Spray.Bell or Spray.Weed or Spray.Blades ? 0.76f : 1), size), spray, tint);
    }

    private void Put(Crowd crowd, Vector2 place, Random random, Vector3 size, Spray spray, Color? tint)
    {
        float tone = 0.9f + (random.NextSingle() * 0.2f);
        Color color = tint ?? new Color(0.59f, 0.59f, 0.59f);
        float height = terrain.Height(place.X, place.Y);

        // Nothing holds on where it is steep. Elsewhere its foot follows the slope, or one side of it would hang in the air.
        (float east, float south) = (terrain.Height(place.X + 0.5f, place.Y) - height, terrain.Height(place.X, place.Y + 0.5f) - height);

        if ((east * east) + (south * south) > 0.16f)
        {
            return;
        }

        Basis turn = new Basis(Vector3.Up, random.NextSingle() * MathF.Tau) * Basis.FromScale(size);
        turn.X += new Vector3(0, ((turn.X.X * east) + (turn.X.Z * south)) * 2, 0);
        turn.Z += new Vector3(0, ((turn.Z.X * east) + (turn.Z.Z * south)) * 2, 0);
        crowd.Add(new Transform3D(turn, new Vector3(place.X, height - 0.03f, place.Y)), new Color(color.R * tone, color.G * tone, color.B * tone), new Vector4(spray == Spray.Fern ? 0 : spray.Corner.X, spray == Spray.Fern ? 0 : spray.Corner.Y, land.Dryness(place), tint is null ? 1 : 0));
    }

    private Facets Shaped(int cards, float wide, float high, float off)
    {
        Carver carver = new(Transform3D.Identity, extents);

        for (int card = 0; card < cards; card++)
        {
            float yaw = (card * MathF.PI / cards) + 0.4f;
            Vector3 across = new(MathF.Cos(yaw), 0, MathF.Sin(yaw));
            carver.Card(Spray.Bunch, Colors.White, new Vector3(across.Z * off * (card - 1), high * 0.98f, -across.X * off * (card - 1)), across * wide, new Vector3(0, high, 0), Vector3.Up, 0.1f, 0, high * 0.16f, 0.2f);
        }

        carver.Leaf.Seal();
        return carver.Leaf;
    }
}
