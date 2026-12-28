namespace Markwardt.LingeringSky;

/// <summary>
/// What the people of Lullmere have left standing outside: each thing where somebody needs it, and moved a little or left out
/// where it would stand on a lane, before a door or in something else.
/// </summary>
/// <param name="map">The map of the town.</param>
/// <param name="terrain">The land.</param>
/// <param name="lanes">The lanes, which stay free.</param>
/// <param name="buildings">The houses.</param>
/// <param name="decks">Everything made of boards or steps.</param>
/// <param name="runs">Walls, fences and rails.</param>
/// <param name="standing">What stands there already.</param>
internal sealed class ClutterPlan(TownMap map, Terrain terrain, IReadOnlyList<LanePlan> lanes, IReadOnlyList<Building> buildings, IReadOnlyList<Deck> decks, IReadOnlyList<Run> runs, IReadOnlyList<Fixture> standing)
{
    private readonly (Outline Line, float Half)[] ways = [.. lanes.Select(lane => (new Outline(lane.Points, false), lane.Width * 0.5f)), (new Outline(map.Stair, false), 1.6f), (new Outline(map.Rails, false), 1.9f)];
    private readonly Outline stream = new(map.Stream, false);
    private readonly Outline quay = new(map.Quay, false);
    private readonly Solid[] blocks = [.. buildings.SelectMany(building => building.Solids()), .. decks.SelectMany(deck => deck.Solids()), .. runs.SelectMany(run => run.Solids())];
    private readonly List<(Fixture Fixture, Solid[] Solids)> taken = [.. standing.Select(fixture => (fixture, fixture.Solids().ToArray()))];
    private readonly Vector2[] doors = [.. buildings.Select(building => building.Doorstep(0.9f)).Select(door => new Vector2(door.X, door.Z))];

    /// <summary>Puts down what stands on land.</summary>
    /// <returns>The things, each of them free of everything else.</returns>
    public IReadOnlyList<Fixture> Scatter()
    {
        List<Fixture> placed = [];

        foreach (Fixture wish in new[] { Quayside(), Market(), Gardens(), Fields(), Orchard(), Shore(), Halt(), Milestones() }.SelectMany(group => group))
        {
            if (Settled(wish) is { } fixture)
            {
                placed.Add(fixture);
                taken.Add((fixture, [.. fixture.Solids()]));
            }
        }

        return placed;
    }

    /// <summary>Puts down what stands on boards or lies in the water, where every place is known to be free.</summary>
    /// <param name="pier">The Planks.</param>
    /// <returns>The things.</returns>
    public IEnumerable<Fixture> Afloat(PierPlan pier)
    {
        // Moored along the quay and the Planks, clear of the slip and of the way the ferry takes.
        (float X, float Z, float Yaw, int Paint)[] boats =
        [
            (3.4f, 15.6f, 1.4f, 1), (17.6f, 17.4f, 1.15f, 0), (24.4f, 21, 1, 2), (-64.6f, 46.4f, 0.33f, 3), (-50.4f, 44.6f, 1.76f, 1), (-36, 39.6f, 1.38f, 0), (-23.2f, 51.4f, 1.79f, 4), (-12, 42.4f, 0.13f, 2),
            (-39.4f, 57.6f, 1.24f, 3), (-65.4f, 67, 0.4f, 0), (-25.4f, 58.6f, 0.25f, 1), (56, 12.6f, 1.05f, 4), (80.6f, 6.6f, 0.72f, 2)
        ];

        foreach ((float x, float z, float yaw, int paint) in boats)
        {
            yield return new Fixture(FixtureKind.Punt, new Vector3(x, 0, z), yaw, 1, paint);
        }

        yield return new Fixture(FixtureKind.Creels, pier.At("west", -1.2f, 0.2f), 1.57f);
        yield return new Fixture(FixtureKind.Floats, pier.At("middle", 0, -1.5f));
        yield return new Fixture(FixtureKind.Tub, pier.At("high", -1.2f, -1.2f), 0, 0.9f, 1);
        yield return new Fixture(FixtureKind.Creels, pier.At("south", 1.1f, -1.25f), 0.05f);
        yield return new Fixture(FixtureKind.Flag, pier.At("end", 1.4f, -1.4f), 0.4f, 1, 2);
        yield return new Fixture(FixtureKind.Clutter, pier.At("end", -1.3f, 1.2f), 1.5f);
        yield return new Fixture(FixtureKind.FishRack, pier.At("south east", 0.1f, 1.25f), 0);
        yield return new Fixture(FixtureKind.Baskets, pier.At("south east", 1.15f, -0.1f), 0.6f, 1, 2);
        yield return new Fixture(FixtureKind.Creels, pier.At("far east", 0.9f, 1.15f), 0.1f);
        yield return new Fixture(FixtureKind.Floats, pier.At("low", -1.5f, 0), 1.57f);
        yield return new Fixture(FixtureKind.Tub, pier.At("corner", 1.2f, -1.2f), 0, 0.9f, 3);
        yield return new Fixture(FixtureKind.Baskets, pier.At("far west", -1.1f, 0.1f), 0.2f, 1, 1);
        yield return new Fixture(FixtureKind.Tub, pier.At("cross", 1.2f, -1.2f), 0, 0.9f, 0);

        // On the broad part of the Long Walk, where people stop to look at the mere.
        float level = 1.9f;
        yield return new Fixture(FixtureKind.Easel, new Vector3(72.4f, level, 3.4f), MathF.PI - 0.3f);
        yield return new Fixture(FixtureKind.Tub, new Vector3(65.4f, level, -2.6f), 0, 1, 0);
        yield return new Fixture(FixtureKind.Tub, new Vector3(71.6f, level, -3.6f), 0, 1, 2);
        yield return new Fixture(FixtureKind.Tub, new Vector3(65.6f, level, 4.9f), 0, 1, 3);
        yield return new Fixture(FixtureKind.Baskets, new Vector3(69.4f, level, 4.4f), 0.4f, 0.9f, 2);
    }

    private Fixture Wish(FixtureKind kind, float x, float z, float yaw = 0, float size = 1, int variant = 0)
        => new(kind, new Vector3(x, terrain.Height(x, z), z), yaw, size, variant);

    private IEnumerable<Fixture> Quayside()
        =>
        [
            Wish(FixtureKind.Flag, 41, 9.4f, 0.5f), Wish(FixtureKind.FishRack, 26.8f, 6.9f, 0.3f), Wish(FixtureKind.FishRack, 29.6f, 7.7f, 0.3f), Wish(FixtureKind.Creels, 34.8f, 9, 0.2f),
            Wish(FixtureKind.Creels, 36.7f, 9.4f, 0.32f), Wish(FixtureKind.Anchor, 38.9f, 9.3f, 0.6f), Wish(FixtureKind.Floats, 32.6f, 8.2f, 0.3f), Wish(FixtureKind.Baskets, 25.5f, 13.7f, 0.3f, 1, 2),
            Wish(FixtureKind.Baskets, 23.4f, 6.2f, 0.7f), Wish(FixtureKind.Barrow, 30.4f, 5.6f, 0.9f)
        ];

    private IEnumerable<Fixture> Market()
        =>
        [
            Wish(FixtureKind.Bunting, -32.6f, -24.4f, 0.31f, 10.6f), Wish(FixtureKind.Bunting, -40.6f, -33.7f, -0.35f, 6), Wish(FixtureKind.Parlor, -27.4f, -28.4f, 0.4f),
            Wish(FixtureKind.Baskets, -37.9f, -20.6f, 0.4f), Wish(FixtureKind.Baskets, -26.4f, -22.7f, 1.4f, 1, 1), Wish(FixtureKind.Crate, -30.6f, -20.7f, 0.2f, 0.7f), Wish(FixtureKind.Tub, -29.9f, -31.6f, 0, 1, 2),
            Wish(FixtureKind.Tub, -49.6f, -34.8f, 0, 1, 1), Wish(FixtureKind.Tub, -24.2f, -29.6f, 0, 1, 0), Wish(FixtureKind.Tub, -38.4f, -18.9f, 0, 1, 3), Wish(FixtureKind.Tub, -46.6f, -36, 0, 1, 2),
            Wish(FixtureKind.Clutter, -34, -20, 0.3f, 1, 3), Wish(FixtureKind.Milestone, -50.4f, -33, 1.2f, 1, 4), Wish(FixtureKind.Baskets, -7.6f, -31.7f, 0.1f, 1, 1),
            Wish(FixtureKind.Baskets, 0.4f, -31, 0.6f, 1, 1)
        ];

    private IEnumerable<Fixture> Gardens()
        =>
        [
            Wish(FixtureKind.Scarecrow, -60.4f, -3.4f, 0.4f), Wish(FixtureKind.Scarecrow, -96.6f, 3.6f, 0.2f), Wish(FixtureKind.Pump, -66.4f, -6, 0.5f), Wish(FixtureKind.Barrow, -57.2f, 3.4f, 1.2f), Wish(FixtureKind.Barrow, -73.4f, 3.2f, 2),
            Wish(FixtureKind.Frame, -57.6f, -11.1f, 0.2f), Wish(FixtureKind.Frame, -100.8f, 3.4f, 0.1f), Wish(FixtureKind.Frame, -71.6f, 11.6f, -0.1f), Wish(FixtureKind.Baskets, -64.4f, 2.6f, 0.5f), Wish(FixtureKind.Baskets, -92.4f, 9.4f, 0.5f),
            Wish(FixtureKind.Dovecote, -58.6f, -22, 0), Wish(FixtureKind.Hives, -74.4f, -46.4f, -0.5f), Wish(FixtureKind.Hives, -73.6f, -50.6f, 0.4f), Wish(FixtureKind.Tub, -62, 5.8f, 0, 1, 0), Wish(FixtureKind.Clutter, -67.2f, 3.2f, 0.8f, 1, 2),
            Wish(FixtureKind.Bunting, -48.6f, 0.6f, 1.2f, 6), Wish(FixtureKind.Stump, -76.4f, 5.4f, 0, 1, 1), Wish(FixtureKind.Haycock, -84.6f, 8.6f, 0, 0.8f), Wish(FixtureKind.Parlor, -42, -2.2f, 0.2f)
        ];

    // The grain of the Rise stands cut beside the mill, in rows.
    private IEnumerable<Fixture> Fields()
    {
        for (int index = 0; index < 20; index++)
        {
            float x = -65.6f + (index % 5 * 3.1f) + (index / 5 * 0.7f);
            float z = -94.6f + (index / 5 * 3.5f) - (index % 5 * 0.5f);
            yield return Wish(FixtureKind.Stook, x, z, index * 0.8f, 0.94f + (index * 7 % 5 * 0.04f));
        }

        yield return Wish(FixtureKind.Millstone, -72, -92.4f, 0.8f);
        yield return Wish(FixtureKind.Clutter, -73.6f, -93.4f, 0.4f, 1, 3);
        yield return Wish(FixtureKind.Cart, -69.4f, -89.4f, 1.1f);
        yield return Wish(FixtureKind.Log, -45.6f, -112.6f, 0.2f);
        yield return Wish(FixtureKind.Stump, -42.4f, -113.4f, 0.4f, 1, 1);
        yield return Wish(FixtureKind.Stump, -48.6f, -113.8f, 1.4f, 0.9f);
        yield return Wish(FixtureKind.Log, -114, -75.4f, 0.4f, 0.9f);
        yield return Wish(FixtureKind.Stump, -110.6f, -76.4f, 0.8f, 1, 1);
        yield return Wish(FixtureKind.Frame, -44, -67.6f, 0.3f);
        yield return Wish(FixtureKind.Barrow, -29.6f, -66.6f, 0.9f);

        foreach ((float x, float z, float size) in new[] { (-108f, -3f, 1f), (-113.4f, -7.6f, 1.1f), (-118.6f, -2.4f, 0.95f), (-124.6f, -7.4f, 1.05f), (-112.4f, 2.8f, 0.9f), (-98, -84, 1.1f), (-103.6f, -87.4f, 0.95f), (-90.6f, -52.4f, 1), (-96.8f, -55, 1.1f), (-87.4f, -57.6f, 0.9f) })
        {
            yield return Wish(FixtureKind.Haycock, x, z, x, size);
        }
    }

    private IEnumerable<Fixture> Orchard()
        =>
        [
            Wish(FixtureKind.Hives, 22, -87, -0.1f), Wish(FixtureKind.Scarecrow, 17.6f, -87.4f, 0.2f), Wish(FixtureKind.Barrow, 24.8f, -86.4f, 0.7f), Wish(FixtureKind.Frame, 17.4f, -96, 0.1f), Wish(FixtureKind.Baskets, 13.6f, -87.4f, 0.4f),
            Wish(FixtureKind.Baskets, 20, -71.4f, 0.4f), Wish(FixtureKind.Pump, 15.8f, -70.6f, -0.4f), Wish(FixtureKind.Stump, 16, -52.6f, 0, 1, 1), Wish(FixtureKind.Log, 19, -54, 0.3f, 0.8f), Wish(FixtureKind.Haycock, 24, -36, 0),
            Wish(FixtureKind.Haycock, 29.4f, -31.6f, 0, 1.1f), Wish(FixtureKind.Haycock, 26.6f, -25, 0, 0.9f), Wish(FixtureKind.Haycock, 33.6f, -20, 0), Wish(FixtureKind.Haycock, 27.6f, -15.4f, 0, 0.95f), Wish(FixtureKind.Trough, 21.4f, -27, 0.4f),
            Wish(FixtureKind.Barrel, 9, -34.6f), Wish(FixtureKind.Bunting, 22.6f, -56.6f, 0.7f, 6), Wish(FixtureKind.Parlor, 19.8f, -59.4f, 0.3f)
        ];

    // What washes up or dries on the sand: boats drawn up, reed in bundles, a fire that is lit in the evening.
    private IEnumerable<Fixture> Shore()
        =>
        [
            Wish(FixtureKind.Punt, -80.4f, 29.2f, 1.2f, 1, 1), Wish(FixtureKind.Punt, -88.4f, 30, 1.75f, 1, 0), Wish(FixtureKind.FishRack, -93.6f, 29.8f, 0.1f), Wish(FixtureKind.Creels, -91, 29.4f, 0.4f), Wish(FixtureKind.Castle, -76.6f, 28.2f, 0.3f),
            Wish(FixtureKind.Hearth, -72.6f, 27.8f), Wish(FixtureKind.Log, -72.6f, 29.7f, 0.1f, 0.7f), Wish(FixtureKind.Stump, -74.6f, 27.2f, 0, 0.9f), Wish(FixtureKind.Castle, -49.6f, 25.6f, 1.1f), Wish(FixtureKind.Creels, -39.6f, 24.8f, 0.2f),
            Wish(FixtureKind.Floats, -42.8f, 25, 0.05f), Wish(FixtureKind.Baskets, -14.6f, 18, 0.9f, 1, 2),
            Wish(FixtureKind.Stook, -132.6f, 17.4f, 0.4f, 1.05f, 1), Wish(FixtureKind.Stook, -130.8f, 18.2f, 1.4f, 1, 1), Wish(FixtureKind.Stook, -129, 18.9f, 2.4f, 1.05f, 1), Wish(FixtureKind.Stook, -127.2f, 19.6f, 0.9f, 0.95f, 1), Wish(FixtureKind.Barrow, -134.6f, 17.6f, 1),
            Wish(FixtureKind.Punt, -124, 21.6f, 1, 1, 3), Wish(FixtureKind.Stook, -137, 10.6f, 0.4f, 1, 1), Wish(FixtureKind.Creels, -150.6f, 14.6f, 0.3f)
        ];

    private IEnumerable<Fixture> Halt()
    {
        Vector3 west = new(92.5f, 2.95f, -10);
        float yaw = -0.224f;
        Vector3 along = new(MathF.Cos(yaw), 0, -MathF.Sin(yaw));
        Vector3 aside = new(-along.Z, 0, along.X);

        Fixture Beside(FixtureKind kind, float at, float side, float turn = 0, int variant = 0)
        {
            Vector3 place = west + (along * at) + (aside * side);
            return Wish(kind, place.X, place.Z, yaw + turn, 1, variant);
        }

        // On the platform, against the wall of the waiting room or clear of whoever gets off.
        foreach ((FixtureKind kind, float at, float side, float turn, int variant) in new[] { (FixtureKind.Trolley, 6.6f, 1.5f, 1.5f, 0), (FixtureKind.Churns, 33.6f, 1.7f, 0, 0), (FixtureKind.Tub, 12.4f, 1.7f, 0, 1), (FixtureKind.Tub, 21.8f, 1.7f, 0, 0), (FixtureKind.Baskets, 28.4f, 1.6f, 0.3f, 0) })
        {
            Fixture fixture = Beside(kind, at, side, turn, variant);
            yield return fixture with { Place = fixture.Place with { Y = west.Y } };
        }

        yield return Beside(FixtureKind.Signal, 43.6f, -6.6f, 0.1f);
        yield return Beside(FixtureKind.Coal, 39, -8.4f);
        yield return Beside(FixtureKind.Sleepers, 24, -8, 0.05f);
        yield return Beside(FixtureKind.Sleepers, 27.4f, -8.3f, -0.1f);
        yield return Beside(FixtureKind.Barrel, 36.4f, -8.8f);
        yield return Beside(FixtureKind.Signal, -4.6f, -6.4f, MathF.PI);
        yield return Wish(FixtureKind.Pump, 103, 5.6f, yaw);
        yield return Wish(FixtureKind.Tub, 120.6f, 2.6f, 0, 1, 3);
        yield return Wish(FixtureKind.Barrow, 134.4f, 3.8f, 1.2f);
        yield return Wish(FixtureKind.Stump, 92.6f, -25.4f, 0, 1, 1);
        yield return Wish(FixtureKind.Punt, 106.4f, 11.8f, 1.2f, 1, 1);
        yield return Wish(FixtureKind.Creels, 110, 10.6f, 0.3f);
    }

    private IEnumerable<Fixture> Milestones()
        =>
        [
            Wish(FixtureKind.Milestone, -55, -44.4f, 1.5f, 1, 2), Wish(FixtureKind.Milestone, -76.4f, -66.2f, 0.2f, 1, 3), Wish(FixtureKind.Milestone, 11.6f, -24, -1.5f, 1, 1), Wish(FixtureKind.Milestone, 5.4f, -84.6f, -1.5f, 1, 4),
            Wish(FixtureKind.Milestone, -121, 15, 0.1f, 1, 2), Wish(FixtureKind.Milestone, -85.4f, 16.6f, 1.5f, 1, 1), Wish(FixtureKind.Milestone, -12.4f, -37.6f, 0, 1, 3)
        ];

    // Finds the nearest free place within a few steps of where a thing is wanted.
    private Fixture? Settled(Fixture wish)
    {
        for (int step = 0; step < 90; step++)
        {
            float reach = 0.24f * MathF.Sqrt(step);
            (float x, float z) = (wish.Place.X + (MathF.Sin(step * 2.4f) * reach), wish.Place.Z + (MathF.Cos(step * 2.4f) * reach));

            // A boat on the sand rests on its keel, or the sand would show in it.
            Fixture moved = wish with { Place = new Vector3(x, terrain.Height(x, z) + (wish.Kind == FixtureKind.Punt ? 0.2f : 0), z) };
            bool isRaised = MathF.Abs(wish.Place.Y - terrain.Height(wish.Place.X, wish.Place.Z)) > 0.3f;

            if (IsFree(isRaised ? wish with { Place = new Vector3(x, wish.Place.Y, z) } : moved, isRaised))
            {
                return isRaised ? wish with { Place = new Vector3(x, wish.Place.Y, z) } : moved;
            }
        }

        return null;
    }

    private bool IsFree(Fixture fixture, bool isRaised)
    {
        Vector2[] marks = [.. Marks(fixture)];
        return marks.All(mark => (isRaised || (ways.All(way => way.Line.Nearest(mark).Distance > way.Half + 0.1f) && terrain.Height(mark.X, mark.Y) > 0.2f && stream.Nearest(mark).Distance > 3.9f && quay.Nearest(mark).Distance > 1.2f))
                && doors.All(door => door.DistanceTo(mark) > 1.35f)
                && blocks.All(solid => (isRaised && solid.Crest <= fixture.Place.Y + 0.05f) || !solid.Covers(solid.Local(mark.X, mark.Y), 0.25f))
                && taken.All(other => other.Fixture.Kind is FixtureKind.Bunting or FixtureKind.Washing
                    ? other.Solids.All(solid => !solid.Covers(solid.Local(mark.X, mark.Y), 0.5f))
                    : Vector2.Zero.DistanceTo(mark - new Vector2(other.Fixture.Place.X, other.Fixture.Place.Z)) > 0.5f && other.Solids.All(solid => !solid.Covers(solid.Local(mark.X, mark.Y), 0.35f))));
    }

    // The middle and the rim of everything solid about a thing, or a small ring where nothing is.
    private IEnumerable<Vector2> Marks(Fixture fixture)
    {
        Solid[] solids = [.. fixture.Solids()];

        if (solids.Length == 0)
        {
            solids = [new Solid { Middle = new Vector2(fixture.Place.X, fixture.Place.Z), Half = new Vector2(0.7f, 0.7f), Bottom = 0, Top = 0 }];
        }

        foreach (Solid solid in solids)
        {
            for (int index = 0; index < 9; index++)
            {
                yield return solid.Middle + solid.Turned(new Vector2(((index % 3) - 1) * solid.Half.X, ((index / 3) - 1) * solid.Half.Y));
            }
        }
    }
}
