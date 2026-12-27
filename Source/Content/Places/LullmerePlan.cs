namespace Markwardt.ActionSim;

/// <summary>
/// Lullmere as it stands: takes the map of the town and gives it heights, buildings and everything that stands about. Every
/// number here is in meters, with X to the east, Z to the south and the mere at a height of zero.
/// </summary>
internal sealed class LullmerePlan
{
    /// <summary>Takes out the map.</summary>
    public LullmerePlan()
    {
        map = new TownMap();
        brook = new BrookPlan(map);
        stair = new StairPlan(map);
    }

    private readonly TownMap map;
    private readonly BrookPlan brook;
    private readonly StairPlan stair;
    private readonly LandShaper land = new(new Vector2(-230, -200), new Vector2(460, 330), 1);
    private readonly float quayLevel = 1.25f;
    private readonly float crookLevel = 4.7f;
    private readonly float haltLevel = 2;
    private readonly float platformLevel = 2.95f;
    private readonly float haltYaw = -0.224f;
    private readonly float walkLevel = 1.9f;
    private readonly float walkWidth = 5;
    private readonly Vector2[] walk = [new(46.1f, 13.17f), new(50.5f, 11.8f), new(57, 8), new(63.4f, 1.6f), new(74.2f, 0.2f), new(81, -3.4f), new(87.4f, -7.4f)];
    private readonly HouseBook homes = new();

    /// <summary>Draws the plan.</summary>
    /// <returns>The town with everything in it.</returns>
    public ScenePlan Draw()
    {
        Shape();
        Terrain terrain = land.Finish();
        PierPlan pier = new(map, terrain);
        List<Deck> planks = [.. pier.Walks()];
        List<Building> houses = [.. Houses(terrain, pier, planks)];
        List<Building> stilted = [.. houses.Where(house => house.IsOnStilts)];
        List<Building> buildings = [.. houses, .. Station()];
        List<Deck> bridges = [.. brook.Bridges(terrain)];
        List<Deck> railed = [.. planks, .. pier.Porches(stilted, planks), .. LongWalk()];
        List<Deck> decks = [.. railed, .. bridges, .. stair.Lay(terrain), .. Landings(terrain), .. Halt(), .. RoofBoards(buildings)];
        List<Fixture> fixtures = [.. Landmarks(terrain), .. Lamps(terrain, pier, buildings, bridges), .. Landing(terrain), .. Crook(terrain), .. Backs(terrain), .. Interiors(buildings), .. new HomePlan(terrain).Furnish(houses), .. Platform(), .. ReedStands(terrain)];
        List<Run> runs = [.. Walls(terrain), brook.Headwall(terrain), .. pier.Rails(railed, stilted)];
        ClutterPlan clutter = new(map, terrain, Lanes, buildings, decks, runs, fixtures);
        fixtures.AddRange([.. clutter.Scatter(), .. clutter.Afloat(pier)]);
        ForestPlan forest = new(terrain, Lanes);
        return new ScenePlan
        {
            Id = SceneId.Town,
            Name = "Lullmere",
            Terrain = terrain,
            Bounds = new Rect2(-206, -180, 412, 282),
            Water = 0,
            Sink = -0.55f,
            Buildings = buildings,
            Decks = decks,
            Runs = runs,
            Fixtures = fixtures,
            Trees = [.. forest.Thin(Trees(terrain, buildings, decks, fixtures)).Where(tree => !fixtures.Any(fixture => Heading.FlatDistance(fixture.Place, tree.Place) < 2))],
            Forest = forest.Grow(),
            Haze = forest.Haze,
            Lanes = Lanes,
            Stream = Stream,
            Rails = Rails,
            Fences = Fences(),
            Extras = [.. brook.Banks(terrain, bridges, buildings)],
            Folds =
            [
                new("trestle", new Vector3(204, 2, 90), 6, new Vector3(130, 3.4f, -7), -1.35f),
                .. forest.Folds
            ],
            Arrival = new Vector3(-37, crookLevel, -22),
            ArrivalYaw = 0.4f
        };
    }

    /// <summary>The lanes of the town, from the widest to the narrowest.</summary>
    public IReadOnlyList<LanePlan> Lanes =>
    [
        new("Long Lane", map.LongLane, 3.9f, 0.85f),
        new("Low Street", map.LowStreet, 3.6f, 0.6f),
        new("Threadside", map.Threadside, 2.5f, 0.15f),
        new("Over Lane", map.OverLane, 2.5f, 0.1f),
        new("Back Lane", map.BackLane, 2.5f, 0.2f),
        new("Mill Lane", map.MillLane, 2.5f, 0.15f),
        new("Orchard Lane", map.OrchardLane, 2.5f, 0.05f),
        new("Wash Lane", map.WashLane, 2.6f, 0.4f),
        new("Reed Path", map.ReedPath, 2.4f, 0)
    ];

    /// <summary>The outline of the Crook.</summary>
    public IReadOnlyList<Vector2> Square => map.Crook;

    /// <summary>The course of the stream.</summary>
    public IReadOnlyList<Vector2> Stream => map.Stream;

    /// <summary>The course of the rails.</summary>
    public IReadOnlyList<Vector2> Rails => map.Rails;

    /// <summary>The way the train takes when it leaves.</summary>
    public TrainRun Departure => new(map.Rails, Track(29.6f));

    private Vector3 HaltAlong => new(MathF.Cos(haltYaw), 0, -MathF.Sin(haltYaw));

    private float TrainYaw => Heading.Of(HaltAlong);

    private void Shape()
    {
        Outline shore = new(map.Shore, true);
        Outline far = new(map.FarShore, true);
        Outline islet = new(map.Islet, true);
        Profile bank = new((-40, -3.8f), (-14, -2.8f), (-5, -1.5f), (-1.5f, -0.5f), (0, 0.05f), (3, 0.42f), (6, 0.8f), (10, 1.36f), (20, 1.9f), (50, 2.6f), (120, 3.4f));
        land.Shape((place, _) =>
        {
            float height = bank[MathF.Max(shore.Depth(place), MathF.Max(MathF.Min(far.Depth(place), 14), islet.Depth(place)))];

            // Among the reeds the mere is hardly deeper than a person's knees.
            float reeds = land.Ease((-84 - place.X) / 14) * land.Ease((96 - place.Y) / 14);
            return height < 0 ? Mathf.Lerp(height, MathF.Max(height, -0.95f), reeds) : height;
        });
        Raise();
        land.Smooth(3);
        Outline crook = new(map.Crook, true);
        land.Shape((place, height) => Mathf.Lerp(crookLevel, height, land.Ease(-crook.Depth(place) / 7)));

        foreach (HousePlot plot in map.Houses.Where(plot => plot.Middle.Y < 30))
        {
            land.Level(plot.Middle, plot.Half + new Vector2(0.8f, 0.8f), plot.Yaw, land.Height(Before(plot, 1.4f)), 3);
        }

        foreach (LanePlan lane in Lanes.Reverse())
        {
            land.Grade(new Outline(lane.Points, false), lane.Width * 0.5f, lane.Width * 0.9f, 7);
        }


        // The square is level but for its rim, which meets whatever lies lower beside it in a slope instead of a bank.
        land.Shape((place, height) => Mathf.Lerp(height, crookLevel, land.Ease((crook.Depth(place) + 0.5f) / 3.4f)));
        stair.Grade(land);
        land.Level(new Vector2(112, -6), new Vector2(27, 13), haltYaw, haltLevel, 6);
        Bed();
        land.Level(new Vector2(-76.5f, -98.5f), new Vector2(5.5f, 5.5f), 0, land.Height(new Vector2(-79, -94)), 5);
        Quay();
        brook.Carve(land);
        Sink();
        Cover(crook);
    }

    // The Rise, between the contours of the map.
    private void Raise()
    {
        Outline[] contours = [new(map.FirstContour, true), new(map.SecondContour, true), new(map.ThirdContour, true), new(map.FourthContour, true), new(map.FifthContour, true)];
        float[] levels = [1.8f, 5.2f, 9.4f, 13.8f, 17.8f, 19.6f];
        land.Shape((place, height) =>
        {
            float depth = contours[0].Depth(place);

            if (depth <= 0)
            {
                return height + (levels[0] * MathF.Pow(land.Ease(1 + (depth / 38)), 1.4f));
            }

            for (int index = 0; index < contours.Length; index++)
            {
                float next = index + 1 < contours.Length ? contours[index + 1].Depth(place) : 0;

                if (index + 1 == contours.Length)
                {
                    return height + Mathf.Lerp(levels[index], levels[index + 1], land.Ease(depth / 13));
                }

                if (next <= 0)
                {
                    return height + Mathf.Lerp(levels[index], levels[index + 1], depth / MathF.Max(depth - next, 0.001f));
                }

                depth = next;
            }

            return height;
        });
    }

    // The quay is level up to its edge and drops into deep water there.
    private void Quay()
    {
        Outline quay = new(map.Quay, false);
        land.Shape((place, height) =>
        {
            (float distance, float along) = quay.Nearest(place);

            if (distance > 13 || along <= 0 || along >= quay.Length)
            {
                return height;
            }

            (Vector2 near, _) = quay.At(along);
            return place.Y < near.Y ? Mathf.Lerp(quayLevel, height, land.Ease((distance - 8) / 5)) : Mathf.Lerp(-2, height, land.Ease((distance - 6) / 6));
        });
    }

    // The Long Walk ends on land, which lies a little lower below it than around it.
    private void Bed()
    {
        Outline end = new([walk[4], walk[5], walk[5].Lerp(walk[6], 0.85f)], false);
        land.Shape((place, height) => MathF.Min(height, Mathf.Lerp(walkLevel - 0.08f, height, land.Ease((end.Nearest(place).Distance - 2.8f) / 1.6f))));
    }

    // Under the floor of a house that can be gone into, and under steps and bridges, the land gives way.
    private void Sink()
    {
        foreach (HousePlot plot in map.Houses.Where(plot => IsHollow(plot.Use) && plot.Middle.Y < 30))
        {
            land.Level(plot.Middle, plot.Half - new Vector2(0.3f, 0.3f), plot.Yaw, land.Height(Before(plot, 1)) - 0.35f, 0.8f);
        }
    }

    private void Cover(Outline crook)
    {
        Outline[] paved = [new(map.LongLane, false), new(map.LowStreet, false)];
        Outline quay = new(map.Quay, false);
        land.Pave(Surface.Wet, (_, height) => height < 0.12f);
        land.Pave(Surface.Stone, (place, height) => height > 0.12f && (crook.Depth(place) > -0.5f || paved.Any(line => line.Nearest(place).Distance < 1.8f) || quay.Nearest(place).Distance < 8));
    }

    private bool IsHollow(HouseUse use)
        => use is HouseUse.Bakery or HouseUse.Post or HouseUse.Lodging or HouseUse.WashHouse or HouseUse.Chandlery or HouseUse.Ferry;

    private int FrontOf(HousePlot plot)
        => plot.Use == HouseUse.Lodging ? 1 : plot.Front;

    private Vector2 Before(HousePlot plot, float distance)
        => plot.Middle + (new Vector2(MathF.Sin(plot.Yaw), MathF.Cos(plot.Yaw)) * FrontOf(plot) * (plot.Half.Y + distance));

    private Vector3 On(Terrain terrain, float x, float z)
        => new(x, terrain.Height(x, z), z);

    // What a house is like is decided by whoever lives in it.
    private IEnumerable<Building> Houses(Terrain terrain, PierPlan pier, List<Deck> planks)
    {
        for (int index = 0; index < map.Houses.Count; index++)
        {
            HousePlot plot = map.Houses[index];
            Homestead home = homes.Find(homes.NumberOf(index)) ?? throw new InvalidOperationException($"Nobody lives in house {index}.");
            bool isOnStilts = plot.Middle.Y > 30;
            Vector2 before = Before(plot, 0.6f);
            float level = isOnStilts ? pier.Nearest(planks, before).Y + 0.02f : terrain.Height(before.X, before.Y) + 0.12f;
            yield return new Building
            {
                Use = plot.Use,
                Place = new Vector3(plot.Middle.X, level + home.Raise, plot.Middle.Y),
                Yaw = plot.Yaw,
                Half = home.Half ?? plot.Half,
                Apron = plot.Half - (home.Half ?? plot.Half),
                Front = FrontOf(plot),
                Door = home.Door * FrontOf(plot),
                Floors = home.Floors,
                Storey = home.Storey,
                Pitch = home.Pitch,
                Shape = home.Shape,
                Drop = home.Drop,
                Overhang = home.Overhang,
                Jetty = home.Jetty,
                Roof = plot.Roof,
                Walls = home.Walls,
                Wings = home.Wings,
                Chimney = home.Chimney,
                Home = home,
                IsHollow = IsHollow(plot.Use),
                IsOpenFronted = plot.Use == HouseUse.WashHouse,
                IsOnStilts = isOnStilts,
                Number = home.Number,
                Seed = index + 1
            };
        }
    }

    // Boards laid from roof to roof by whoever is up to something. In the middle there is nothing, and one has to jump.
    private IEnumerable<Deck> RoofBoards(List<Building> buildings)
    {
        foreach ((int from, int to) in new[] { (5, 4), (4, 2), (2, 13) })
        {
            (Vector3 near, Vector3 far) = Nearest(buildings[from], buildings[to]);
            Vector3 way = Heading.Flat(far - near);
            float reach = MathF.Max((way.Length() - 3) * 0.5f, 0);

            if (reach > 0.3f)
            {
                Vector3 along = way.Normalized();
                yield return new Deck(near - (along * 0.7f), near + (along * reach), 1.1f, DeckKind.Loose) { Depth = 0.12f };
                yield return new Deck(far + (along * 0.7f), far - (along * reach), 1.1f, DeckKind.Loose) { Depth = 0.12f };
            }
        }
    }

    // Where the edges of two roofs come close at about the same height, since nobody jumps up a gable.
    private (Vector3 Near, Vector3 Far) Nearest(Building house, Building other)
    {
        float[] turns = [.. Enumerable.Range(-7, 15).Select(index => index * 0.15f)];
        Vector3 way = Heading.Flat(other.Place - house.Place).Normalized();
        Vector3[] ends = [.. turns.Select(turn => Eave(house, way.Rotated(Vector3.Up, turn)))];
        Vector3[] others = [.. turns.Select(turn => Eave(other, -way.Rotated(Vector3.Up, turn)))];
        return ends.SelectMany(_ => others, (near, far) => (Near: near, Far: far)).MinBy(pair => Heading.FlatDistance(pair.Near, pair.Far) + (6 * MathF.Max(0, MathF.Abs(pair.Near.Y - pair.Far.Y) - 0.5f)));
    }

    // The edge of a roof in a direction.
    private Vector3 Eave(Building house, Vector3 way)
    {
        Solid roof = house.Solids().First(solid => solid.Shape == SolidTop.Gable);
        Vector3 edge = house.Place;

        for (float distance = 0; distance < 12; distance += 0.05f)
        {
            Vector3 place = house.Place + (way * distance);
            Vector2 local = roof.Local(place.X, place.Z);

            if (!roof.Covers(local))
            {
                break;
            }

            edge = place with { Y = roof.TopAt(local) + 0.1f };
        }

        return edge;
    }

    // From the kerb of the quay over the inlet to the Halt, all of it level but for the few steps up from the quay.
    private IEnumerable<Deck> LongWalk()
    {
        float low = 1.33f;
        yield return new Deck(new Vector3(42.9f, low, 14.2f), new Vector3(44.9f, low, 13.55f), walkWidth) { Depth = 0.45f };
        yield return new Deck(new Vector3(44.9f, low, 13.55f), new Vector3(46.1f, walkLevel, 13.17f), walkWidth, DeckKind.Flight) { Depth = 0.45f };
        Vector3[] points = [.. walk.Select(point => new Vector3(point.X, walkLevel, point.Y))];

        for (int index = 0; index + 1 < points.Length; index++)
        {
            yield return new Deck(points[index], points[index + 1], index == 3 ? 9.5f : walkWidth) { Depth = 0.45f };
        }

        for (int joint = 1; joint + 1 < points.Length; joint++)
        {
            Vector3 before = (points[joint] - points[joint - 1]).Normalized();
            Vector3 after = (points[joint + 1] - points[joint]).Normalized();
            float turn = before.AngleTo(after) * 0.5f;
            Vector3 way = (before + after).Normalized() * ((walkWidth * 0.5f * MathF.Tan(turn)) + 0.05f);
            Vector3 above = new(0, 0.01f, 0);
            yield return new Deck(points[joint] - way + above, points[joint] + way + above, walkWidth / MathF.Cos(turn)) { Depth = 0.45f };
        }
    }

    // What lies lower than the walks: the slip where the punts are, the dock on the far shore and the boards to the hulk.
    private IEnumerable<Deck> Landings(Terrain terrain)
    {
        yield return new Deck(new Vector3(37.1f, 1.33f, 18.2f), new Vector3(38.4f, 1.33f, 19.95f), 2.4f);
        yield return new Deck(new Vector3(38.4f, 1.33f, 19.95f), new Vector3(40.9f, 0.74f, 23.3f), 2.4f);
        yield return new Deck(new Vector3(40.9f, 0.74f, 23.3f), new Vector3(43.5f, 0.74f, 26.8f), 2.4f);
        yield return Laid(terrain, new Vector3(91.5f, 0, -1.2f), new Vector3(84.2f, 0.7f, 7.2f), 2.2f);
        Fixture hulk = Hulk;
        Vector3 gangway = hulk.At(3.5f, 1.5f, -2.7f);
        Vector3[] boards = [new(-147, 1.05f, 14.5f), new(-147.8f, 0.7f, 26), new(-143.6f, 0.7f, 35.5f), new(-147.5f, 0.75f, 45.5f), gangway];

        for (int index = 0; index + 1 < boards.Length; index++)
        {
            yield return new Deck(boards[index], boards[index + 1], 1.5f, DeckKind.Loose) { Depth = 0.12f };
        }

        yield return new Deck(gangway, hulk.At(2.4f, 1.5f, -2.7f), 1.7f, DeckKind.Loose) { Depth = 0.12f };
    }

    // A deck that leads down from the land, begun where the land falls away below it.
    private Deck Laid(Terrain terrain, Vector3 from, Vector3 to, float width)
    {
        for (float share = 0; share < 0.9f; share += 0.02f)
        {
            Vector3 start = from.Lerp(to, share);
            Vector3 near = On(terrain, start.X, start.Z) + new Vector3(0, 0.05f, 0);

            if (Enumerable.Range(1, 40).Select(step => near.Lerp(to, step / 40f)).All(point => point.Y > terrain.Height(point.X, point.Z) + 0.03f))
            {
                return new Deck(near, to, width);
            }
        }

        return new Deck(from, to, width);
    }

    private IEnumerable<Deck> Halt()
    {
        Vector3 west = new(92.5f, platformLevel, -10);
        Vector3 east = west + (HaltAlong * 40.5f);
        yield return new Deck(west, east, 4.4f, DeckKind.Stone) { Depth = 1.4f };
        yield return new Deck((west - (HaltAlong * 3.6f)) with { Y = haltLevel }, west, 3, DeckKind.Steps) { Depth = 1, HasKerb = true };
        yield return new Deck((east + (HaltAlong * 3)) with { Y = haltLevel }, east, 3, DeckKind.Steps) { Depth = 1, HasKerb = true };
        IReadOnlyList<Vector2> rails = map.Rails;

        for (int index = 3; index + 1 < rails.Count; index++)
        {
            yield return new Deck(new Vector3(rails[index].X, haltLevel + 0.12f, rails[index].Y), new Vector3(rails[index + 1].X, haltLevel + 0.12f, rails[index + 1].Y), 3.2f, DeckKind.Trestle) { Depth = 0.5f, BreaksOff = index + 2 == rails.Count };
        }
    }

    private IEnumerable<Building> Station()
    {
        yield return new Building { Use = HouseUse.WaitingRoom, Place = new Vector3(107, platformLevel, -1.05f), Yaw = haltYaw, Half = new Vector2(7.6f, 3.2f), Front = -1, Door = 1.5f, Storey = 3.4f, Pitch = 2.7f, Roof = 1, Walls = WallKind.Timber, IsHollow = true, Seed = 60 };
        yield return new Building { Use = HouseUse.GoodsShed, Place = new Vector3(127, haltLevel + 0.1f, 6.2f), Yaw = haltYaw, Half = new Vector2(5, 2.9f), Front = -1, Storey = 3.1f, Pitch = 2.3f, Roof = 5, Walls = WallKind.Boards, IsHollow = true, Seed = 61 };
        yield return new Building { Use = HouseUse.Shed, Place = new Vector3(97, haltLevel + 0.05f, -22), Yaw = haltYaw, Half = new Vector2(2.6f, 2), Front = 1, Storey = 2.4f, Pitch = 1.5f, Roof = 4, Walls = WallKind.Boards, Seed = 62 };
    }

    private Fixture Hulk => new(FixtureKind.Hulk, new Vector3(-141, 0, 58), 1.99f);

    private IEnumerable<Fixture> Landmarks(Terrain terrain)
    {
        yield return new Fixture(FixtureKind.Windmill, On(terrain, -76.5f, -98.5f) + new Vector3(0, 0.12f, 0), -0.547f);
        yield return new Fixture(FixtureKind.Gears, On(terrain, -76.5f, -98.5f) + new Vector3(0, 0.12f, 0), -0.547f);
        yield return Hulk;
        yield return new Fixture(FixtureKind.Shelf, Hulk.At(0, 2.75f, -8.9f), Hulk.Yaw, 1.6f, 1);
        yield return new Fixture(FixtureKind.Table, Hulk.At(-1.6f, 1.5f, -6.6f), Hulk.Yaw + 0.5f);
        yield return new Fixture(FixtureKind.Crate, Hulk.At(-0.9f, 1.5f, -6.63f), Hulk.Yaw, 0.5f);
        yield return new Fixture(FixtureKind.Clutter, Hulk.At(2.3f, 1.5f, -8.2f), Hulk.Yaw, 1, 2);
        yield return new Fixture(FixtureKind.Clutter, Hulk.At(-2.3f, 1.5f, 5.6f), Hulk.Yaw, 1, 1);
        yield return new Fixture(FixtureKind.Crate, Hulk.At(1.6f, 1.5f, 0.6f), Hulk.Yaw + 0.3f, 0.6f);
        yield return new Fixture(FixtureKind.Crate, Hulk.At(-1.5f, 1.5f, 0.4f), Hulk.Yaw - 0.4f, 0.6f);
        yield return new Fixture(FixtureKind.WaterTower, On(terrain, 139.5f, -15), haltYaw);
        yield return new Fixture(FixtureKind.Workbench, On(terrain, 139.5f, -15) + new Vector3(0, 0, -0.9f), haltYaw);
        yield return new Fixture(FixtureKind.Clutter, On(terrain, 141, -13.4f), 0.8f, 1, 0);
        yield return new Fixture(FixtureKind.Raft, new Vector3(46.4f, 0.35f, 30.6f), 0.64f);
        yield return new Fixture(FixtureKind.Engine, Track(29.6f), TrainYaw);
        yield return new Fixture(FixtureKind.Car, Track(19.6f), TrainYaw, 1, 0);
        yield return new Fixture(FixtureKind.Car, Track(9.6f), TrainYaw, 1, 1);
    }

    // A place on the rails beside the platform, at the height of the wheels' lower edge.
    private Vector3 Track(float along)
        => new Vector3(93.4f, haltLevel + 0.3f, -13.7f) + (HaltAlong * along);

    // The lamps along Long Lane from the Crook to the Landing are numbered, and the lanterns of the fair hang between them.
    private IEnumerable<Fixture> Lamps(Terrain terrain, PierPlan pier, List<Building> buildings, List<Deck> bridges)
    {
        Outline lane = new([.. map.LongLane.Reverse()], false);
        Outline stream = new(map.Stream, false);
        (Outline Line, float Half)[] others = [.. Lanes.Skip(1).Select(other => (new Outline(other.Points, false), other.Width * 0.5f))];
        float start = lane.Nearest(new Vector2(-46, -35)).Along;
        int number = 0;

        for (float along = start; along < lane.Length; along += 9.2f)
        {
            int side = number % 2 == 0 ? 1 : -1;
            Vector2 aside = new[] { 0, 0.9f, -0.9f, 1.8f, -1.8f, 2.7f, -2.7f, 3.6f, -3.6f, -4.5f }.SelectMany(_ => new[] { side, -side }, (shift, hand) => Beside(lane, along + shift, hand)).FirstOrDefault(IsFree);

            // Where nothing is free, as at the end of the bridge, the lamps to both sides have to do.
            if (aside == default)
            {
                continue;
            }

            number++;
            yield return new Fixture(FixtureKind.Lamp, On(terrain, aside.X, aside.Y), 0, 1, number);
        }

        Vector2 Beside(Outline line, float at, int hand)
        {
            (Vector2 place, Vector2 way) = line.At(at);
            return place + (new Vector2(-way.Y, way.X) * hand * 2.35f);
        }

        // Nobody puts a lamp before a door, on a bridge or into the stream.
        bool IsFree(Vector2 place)
            => stream.Nearest(place).Distance > 4
                && lane.Nearest(place).Distance > 2.2f
                && others.All(other => other.Line.Nearest(place).Distance > other.Half + 0.1f)
                && bridges.All(bridge => Heading.FlatDistance(bridge.At(0.5f), new Vector3(place.X, 0, place.Y)) > (bridge.Length * 0.5f) + 1)
                && buildings.All(building => building.Solids().All(solid => solid.Bottom > terrain.Height(place.X, place.Y) + 3.4f || !solid.Covers(solid.Local(place.X, place.Y), 0.2f)) && new Vector2(building.Doorstep(1).X, building.Doorstep(1).Z).DistanceTo(place) > 2);

        foreach ((float x, float z) in new[] { (26f, 13.6f), (34f, 15.6f), (41.6f, 11.6f) })
        {
            number++;
            yield return new Fixture(FixtureKind.Lamp, On(terrain, x, z), 0, 1, number);
        }

        foreach ((float x, float z) in new[] { (-60.5f, 21.5f), (-31, 20.8f), (-88, 20.5f), (-120, 17), (-146, 8.6f), (-51.1f, -62.8f), (-73, -72) })
        {
            yield return new Fixture(FixtureKind.Lamp, On(terrain, x, z));
        }

        foreach (Vector3 place in new[] { new Vector3(63.4f, 1.9f, -2.6f), new(74.4f, 1.9f, 4.4f), pier.At("high", 1.3f, -1.3f), pier.At("cross", 1.3f, 1.3f), pier.At("south", -1.3f, 1.3f), pier.At("corner", 1.3f, 1.3f) })
        {
            yield return new Fixture(FixtureKind.Lamp, place);
        }
    }

    private IEnumerable<Fixture> Landing(Terrain terrain)
    {
        foreach ((float x, float z, float yaw) in new[] { (14.2f, 10.2f, 0.12f), (20.2f, 12, 0.4f), (27, 15, 0.45f) })
        {
            yield return new Fixture(FixtureKind.Bench, On(terrain, x, z), yaw);
        }

        yield return new Fixture(FixtureKind.Bench, new Vector3(68.3f, walkLevel, -3.1f), 0.13f);

        foreach ((float x, float z) in new[] { (13.5f, 11.3f), (19.6f, 13.2f), (25.6f, 16.6f), (31.6f, 19.2f), (40, 16.6f) })
        {
            yield return new Fixture(FixtureKind.Bollard, new Vector3(x, quayLevel + 0.06f, z));
        }

        yield return new Fixture(FixtureKind.Nets, On(terrain, 32, 10.3f), 0.26f);
        yield return new Fixture(FixtureKind.Hull, On(terrain, 31, 16.4f), 1.2f);
        yield return new Fixture(FixtureKind.Hull, On(terrain, 25, -3.7f), 1.42f);
        yield return new Fixture(FixtureKind.Barrel, On(terrain, 39.6f, 12));
        yield return new Fixture(FixtureKind.Barrel, On(terrain, 40.4f, 11.7f));
        yield return new Fixture(FixtureKind.Crate, On(terrain, 38.4f, 11.5f), 0.3f);
        yield return new Fixture(FixtureKind.Clutter, On(terrain, 36.9f, 11.2f), 0.2f, 1, 0);
        yield return new Fixture(FixtureKind.Stall, On(terrain, 21.6f, 5.6f), 0.733f, 1, 0);
        yield return new Fixture(FixtureKind.Stall, On(terrain, 23.2f, 13.7f), MathF.PI + 0.26f, 1, 1);
        yield return new Fixture(FixtureKind.Cart, On(terrain, -26.4f, 19.3f), 0.8f);
        yield return new Fixture(FixtureKind.Sign, On(terrain, 11.6f, 5.3f), 0, 1, 1);
        yield return new Fixture(FixtureKind.Trough, On(terrain, 17.6f, 4.8f), 1);
    }

    private IEnumerable<Fixture> Crook(Terrain terrain)
    {
        yield return new Fixture(FixtureKind.Well, On(terrain, -34.5f, -26.5f), 0.3f);
        yield return new Fixture(FixtureKind.Board, On(terrain, -47.6f, -31.6f), 2.36f);
        yield return new Fixture(FixtureKind.Bench, On(terrain, -36.9f, -34.3f), -0.25f);
        yield return new Fixture(FixtureKind.Bench, On(terrain, -26, -31.6f), -0.7f);
        yield return new Fixture(FixtureKind.Stall, On(terrain, -35.7f, -20.4f), MathF.PI + 0.2f, 1, 2);
        yield return new Fixture(FixtureKind.Stall, On(terrain, -32.2f, -21.3f), MathF.PI + 0.31f, 1, 3);
        yield return new Fixture(FixtureKind.Stall, On(terrain, -28.7f, -22.4f), MathF.PI + 0.31f, 1, 4);
        yield return new Fixture(FixtureKind.Sign, On(terrain, -48, -40.6f), 0, 1, 0);
        yield return new Fixture(FixtureKind.Barrel, On(terrain, -34.6f, -32.6f));
        yield return new Fixture(FixtureKind.Pot, On(terrain, -29.2f, -32.7f), 0, 1, 0);

        foreach ((float x, float z, float yaw) in new[] { (-34.9f, -13, 0.3f), (-26, 11, -2.3f) })
        {
            yield return new Fixture(FixtureKind.Stack, On(terrain, x, z), yaw);
        }
    }

    private IEnumerable<Fixture> Backs(Terrain terrain)
    {
        for (int index = 0; index < map.Gardens.Count; index++)
        {
            Vector3 bed = map.Gardens[index];
            yield return new Fixture(FixtureKind.Bed, On(terrain, bed.X, bed.Y), bed.Z, 1, index % 3);
        }

        foreach ((float x, float z, float yaw, float length) in new[] { (-55f, -7f, 0.5f, 5f), (-58.6f, 9.4f, 0.1f, 5), (-106.4f, 8.4f, 0.5f, 6), (-46.6f, 11.6f, 1.9f, 4), (24, -9.6f, 0.9f, 5), (-92, 6, 0.3f, 6) })
        {
            yield return new Fixture(FixtureKind.Washing, On(terrain, x, z), yaw, length);
        }

        foreach ((float x, float z, float yaw) in new[] { (-79.6f, 1.6f, 1.2f), (-60.6f, -36, 0.4f), (-24.6f, -63.6f, 0.3f), (8.6f, -58.6f, 1.5f), (-107.6f, -70, 0.6f), (-47.7f, 14.8f, 1.75f) })
        {
            yield return new Fixture(FixtureKind.Wood, On(terrain, x, z), yaw);
        }

        foreach ((float x, float z) in new[] { (-72.6f, -42), (-1.6f, -45), (4.6f, -78.6f), (-133.6f, 8), (-101, 12.4f) })
        {
            yield return new Fixture(FixtureKind.Barrel, On(terrain, x, z));
        }

        yield return new Fixture(FixtureKind.Sign, On(terrain, -79.4f, -66.6f), 0, 1, 2);
        yield return new Fixture(FixtureKind.Sign, On(terrain, -143.6f, 15), 0, 1, 3);
        yield return new Fixture(FixtureKind.Boulder, On(terrain, -95, -98), 0.4f, 1.3f);
        yield return new Fixture(FixtureKind.Boulder, On(terrain, -60, -106), 1.4f, 0.9f);
    }

    private IEnumerable<Fixture> Interiors(List<Building> buildings)
    {
        Building Of(HouseUse use)
            => buildings.First(building => building.Use == use);

        Building bakery = Of(HouseUse.Bakery);
        float back = -bakery.Front * (bakery.Half.Y - 0.95f);
        yield return new Fixture(FixtureKind.Oven, bakery.At(3, 0, back), Inward(bakery));
        yield return new Fixture(FixtureKind.Counter, bakery.At(-0.6f, 0, -bakery.Front * 0.2f), Inward(bakery), 1.1f, 0);
        yield return new Fixture(FixtureKind.Shelf, bakery.At(-1.6f, 1.5f, -bakery.Front * (bakery.Half.Y - 0.3f)), Inward(bakery), 2, 0);
        yield return new Fixture(FixtureKind.Clutter, bakery.At(-4, 0, back), Inward(bakery), 1, 3);
        Building post = Of(HouseUse.Post);
        yield return new Fixture(FixtureKind.Counter, post.At(0, 0, -post.Front * 0.7f), Inward(post), 1, 1);
        yield return new Fixture(FixtureKind.Shelf, post.At(0, 1.5f, -post.Front * (post.Half.Y - 0.3f)), Inward(post), 2.4f, 2);
        Building lodging = Of(HouseUse.Lodging);
        yield return new Fixture(FixtureKind.Cot, lodging.At(3, 0, -lodging.Front * 1.2f), lodging.Yaw);
        yield return new Fixture(FixtureKind.Cot, lodging.At(1.4f, 0, -lodging.Front * 1.2f), lodging.Yaw);
        yield return new Fixture(FixtureKind.Cot, lodging.At(-3, 0, -lodging.Front * 1.2f), lodging.Yaw);
        yield return new Fixture(FixtureKind.Table, lodging.At(-1.2f, 0, -lodging.Front * 1.4f), lodging.Yaw);
        Building chandlery = Of(HouseUse.Chandlery);
        yield return new Fixture(FixtureKind.Counter, chandlery.At(0, 0, -chandlery.Front * 0.6f), Inward(chandlery), 1, 2);
        yield return new Fixture(FixtureKind.Shelf, chandlery.At(0, 1.5f, -chandlery.Front * (chandlery.Half.Y - 0.3f)), Inward(chandlery), 2.4f, 3);
        yield return new Fixture(FixtureKind.Clutter, chandlery.At(2.5f, 0, chandlery.Front * 1.4f), chandlery.Yaw, 1, 0);
        Building ferry = Of(HouseUse.Ferry);
        yield return new Fixture(FixtureKind.Table, ferry.At(-2.4f, 0, 0), ferry.Yaw);
        yield return new Fixture(FixtureKind.Stove, ferry.At(3.6f, 0, -ferry.Front * 2.2f), Inward(ferry));
        yield return new Fixture(FixtureKind.Cot, ferry.At(1.4f, 0, -ferry.Front * 1.7f), ferry.Yaw);
        Building wash = Of(HouseUse.WashHouse);
        yield return new Fixture(FixtureKind.Trough, wash.At(-2.2f, 0, -wash.Front * 0.8f), wash.Yaw);
        yield return new Fixture(FixtureKind.Trough, wash.At(1.6f, 0, -wash.Front * 0.8f), wash.Yaw);
        Building waiting = Of(HouseUse.WaitingRoom);
        yield return new Fixture(FixtureKind.Shelf, waiting.At(-4.4f, 1.35f, 2.7f), waiting.Yaw + MathF.PI, 1.8f, 4);
        yield return new Fixture(FixtureKind.Bench, waiting.At(0.4f, 0, 2.5f), waiting.Yaw + MathF.PI);
        yield return new Fixture(FixtureKind.Bench, waiting.At(3, 0, 2.5f), waiting.Yaw + MathF.PI);
        yield return new Fixture(FixtureKind.Stove, waiting.At(6.6f, 0, 2.2f), waiting.Yaw + MathF.PI);
        Building goods = Of(HouseUse.GoodsShed);
        yield return new Fixture(FixtureKind.Stack, goods.At(-3.4f, 0, 1.6f), goods.Yaw);
        yield return new Fixture(FixtureKind.Crate, goods.At(3.8f, 0, 1.7f), goods.Yaw + 0.2f);
        yield return new Fixture(FixtureKind.Clutter, goods.At(1.6f, 0, 2), goods.Yaw, 1, 2);
    }

    private float Inward(Building building)
        => building.FacingYaw;

    private IEnumerable<Fixture> Platform()
    {
        Vector3 west = new(92.5f, platformLevel, -10);

        foreach (float along in new[] { 4f, 26f, 36f })
        {
            yield return new Fixture(FixtureKind.Lamp, west + (HaltAlong * along) + (HaltAlong.Rotated(Vector3.Up, -MathF.PI * 0.5f) * (along < 20 ? 1.7f : 1.6f)));
        }

        yield return new Fixture(FixtureKind.Clock, west + (HaltAlong * 24.4f) + (HaltAlong.Rotated(Vector3.Up, -MathF.PI * 0.5f) * 1.5f), haltYaw + MathF.PI);
        yield return new Fixture(FixtureKind.Bench, west + (HaltAlong * 30.5f) + (HaltAlong.Rotated(Vector3.Up, -MathF.PI * 0.5f) * 1.6f), haltYaw + MathF.PI);
    }

    // The beds of reeds leave open water around the hulk, along the boards and where a punt is poled through.
    private IEnumerable<Fixture> ReedStands(Terrain terrain)
    {
        Outline boards = new([new(-147, 14.5f), new(-147.8f, 26), new(-143.6f, 35.5f), new(-147.5f, 45.5f), new(-145, 56)], false);
        Outline channel = new([new(-96, 50), new(-112, 44), new(-124, 50), new(-128, 66), new(-146, 72), new(-164, 66), new(-172, 50), new(-164, 40), new(-154, 38)], false);
        Random random = new(7);

        for (float x = -200; x < -92; x += 2.9f)
        {
            for (float z = 18; z < 92; z += 2.9f)
            {
                Vector2 place = new(x + (random.NextSingle() * 2.4f), z + (random.NextSingle() * 2.4f));
                float patch = MathF.Sin((place.X * 0.17f) + 1.3f) + MathF.Sin((place.Y * 0.21f) + (place.X * 0.06f)) + (random.NextSingle() * 0.9f);
                float edge = MathF.Max(land.Ease((place.X + 112) / 20), land.Ease((place.Y - 74) / 20)) * 2.2f;
                float size = 0.75f + (random.NextSingle() * 0.55f);
                bool isOpen = boards.Nearest(place).Distance < 2.6f || channel.Nearest(place).Distance < 3.2f || place.DistanceTo(new Vector2(-141, 58)) < 11.5f;

                if (!isOpen && patch - edge > -0.2f && terrain.Height(place.X, place.Y) < -0.25f)
                {
                    yield return new Fixture(FixtureKind.Reeds, new Vector3(place.X, terrain.Height(place.X, place.Y), place.Y), random.NextSingle() * MathF.Tau, size, random.Next(3));
                }
            }
        }
    }

    private IEnumerable<Run> Walls(Terrain terrain)
    {
        // The kerb is broad enough to lie over the last meter of land, which falls away toward the edge.
        yield return new Run(RunKind.Quay, [.. map.Quay.Select(point => new Vector3(point.X, quayLevel + 0.06f, point.Y - 0.4f))], 4, 1.7f);

        foreach ((RunKind kind, float height, float[] points) in new[]
        {
            (RunKind.Garden, 0.95f, new[] { -66, -10.5f, -54.5f, -12.6f }),
            (RunKind.Garden, 0.95f, [-53.4f, -3.6f, -54.6f, 6.4f, -66, 4.6f]),
            (RunKind.Garden, 0.9f, [-76, -3.9f, -70.4f, -4.4f, -70, 4.4f]),
            (RunKind.Garden, 0.95f, [-104, -6, -90.6f, -7.4f, -89.4f, 13.6f]),
            (RunKind.Hedge, 1.5f, [-73.4f, 8.6f, -60.6f, 7.4f]),
            (RunKind.Hedge, 1.5f, [-104.6f, 13.6f, -91.4f, 13.1f]),
            (RunKind.Fence, 1.1f, [14.6f, -98, 27, -96.6f, 28, -76]),
            (RunKind.Fence, 1.1f, [20.4f, -5.6f, 30.6f, -5.4f, 31, 4]),
            (RunKind.Hedge, 1.6f, [-16.9f, -43, -18.8f, -36.4f]),
            (RunKind.Fence, 1.1f, [-30, -108, -14, -117]),
            (RunKind.Garden, 1.1f, [-65, -52.6f, -71.4f, -49.2f, -78, -50])
        })
        {
            List<Vector3> corners = [];

            for (int index = 0; index + 3 < points.Length; index += 2)
            {
                Vector2 from = new(points[index], points[index + 1]);
                Vector2 to = new(points[index + 2], points[index + 3]);
                int parts = Math.Max((int)(from.DistanceTo(to) / 3), 1);

                for (int part = 0; part < parts + (index + 5 > points.Length ? 1 : 0); part++)
                {
                    Vector2 point = from.Lerp(to, part / (float)parts);
                    corners.Add(On(terrain, point.X, point.Y) + new Vector3(0, height, 0));
                }
            }

            yield return new Run(kind, corners, height + 0.9f, kind == RunKind.Fence ? 0.12f : 0.4f);
        }
    }

    private IEnumerable<TreePlan> Trees(Terrain terrain, List<Building> buildings, List<Deck> decks, List<Fixture> fixtures)
    {
        Outline[] lanes = [.. Lanes.Select(lane => new Outline(lane.Points, false)), new(map.Stair, false), new(map.Rails, false)];
        Outline crook = new(map.Crook, true);
        int seed = 0;

        foreach (Vector4 tree in map.Trees)
        {
            Vector2 place = new(tree.X, tree.Y);
            seed++;
            bool isInTheWay = lanes.Any(lane => lane.Nearest(place).Distance < 2.2f)
                || crook.Depth(place) > -1.5f
                || buildings.Any(building => new Vector2(building.Place.X, building.Place.Z).DistanceTo(place) < building.Half.Length() + 1.2f)
                || decks.Any(deck => Heading.FlatDistance(deck.At(0.5f), new Vector3(place.X, 0, place.Y)) < (deck.Length * 0.5f) + 1)
                || fixtures.Any(fixture => Heading.FlatDistance(fixture.Place, new Vector3(place.X, 0, place.Y)) < 2)
                || terrain.Height(place.X, place.Y) < 0.3f;

            if (!isInTheWay)
            {
                yield return new TreePlan(On(terrain, place.X, place.Y), Math.Clamp(tree.Z, 1.5f, 3.6f), (int)tree.W, seed);
            }
        }
    }

    private IReadOnlyList<Fence> Fences()
        =>
        [
            new("Crook", new Vector2(-36, -27), new Vector2(15, 11.5f), -0.3f),
            new("Lane", new Vector2(-14, -7), new Vector2(17, 9), -0.45f),
            new("Landing", new Vector2(26, 9.5f), new Vector2(19, 9), -0.2f),
            new("Walk", new Vector2(66, 3), new Vector2(23, 9), 0.45f),
            new("Halt", new Vector2(112, -7), new Vector2(26, 9), haltYaw)
        ];
}
