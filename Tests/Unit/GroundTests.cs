#if DEBUG
namespace Markwardt.LingeringSky;

/// <summary>What bodies stand on and run into: slopes, boxes, roofs, water and edges, and that every place of the story can be walked.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class GroundTests(Node testScene) : TestClass(testScene)
{
    private readonly PlaceBook places = TestWorld.Content.Places;
    private readonly Rect2 bounds = new(-30, -30, 60, 60);

    /// <summary>A body stands on the highest thing below it, and steps up only as high as it can climb.</summary>
    [Test]
    public void BodiesStandOnWhatIsBelowThem()
    {
        Ground ground = Make(Box(0, 0, 2, 2, 0, 1), Box(0, 0, 2, 2, 4, 4.5f), Box(10, 0, 2, 3, 0, 2) with { Shape = SolidTop.Gable, Peak = 2 });
        ground.Floor(new Vector3(0, 1.2f, 0)).ShouldBe(1);
        ground.Floor(new Vector3(0, 0.2f, 0)).ShouldBe(0);
        ground.Floor(new Vector3(0, 0.6f, 0), 0.5f).ShouldBe(1);
        ground.Floor(new Vector3(0, 9, 0)).ShouldBe(4.5f);
        ground.Floor(new Vector3(9, 1, 0)).ShouldBe(0);
        ground.Settle(new Vector3(0, 3, 0)).ShouldBe(new Vector3(0, 1, 0));

        // A roof is highest along its ridge.
        float[] heights = [ground.Floor(new Vector3(8.2f, 9, 0)), ground.Floor(new Vector3(9, 9, 0)), ground.Floor(new Vector3(10, 9, 0)), ground.Floor(new Vector3(11, 9, 0))];
        heights.Max().ShouldBe(4, 0.01f);
        heights.Min().ShouldBeGreaterThanOrEqualTo(2);
        ground.Ceiling(new Vector3(0, 1, 0), 1.7f).ShouldBe(4 - 1.7f, 0.01f);
        float.IsInfinity(new Ground(null, [], bounds, null, false, []).Floor(Vector3.Zero)).ShouldBeTrue();
    }

    /// <summary>A body slides along a wall, does not pass through it however fast it is, and goes under what is higher than its head.</summary>
    [Test]
    public void BodiesGoAroundWhatIsInTheWay()
    {
        Ground ground = Make(Box(0, 0, 4, 0.2f, 0, 3), Box(0, 8, 4, 0.2f, 2.5f, 3), Box(10, 10, 1, 1, 0, 0.4f));
        Vector3 stopped = ground.Move(new Vector3(0, 0, -2), new Vector3(0, 0, 2), 0.4f, 1.7f, 0.5f, false);
        stopped.Z.ShouldBe(-0.6f, 0.02f);
        Vector3 slid = ground.Move(new Vector3(0, 0, -0.6f), new Vector3(1, 0, 0), 0.4f, 1.7f, 0.5f, false);
        slid.X.ShouldBe(1, 0.05f);
        slid.Z.ShouldBe(-0.6f, 0.02f);
        ground.Move(new Vector3(0, 0, 6), new Vector3(0, 0, 10), 0.4f, 1.7f, 0.5f, false).Z.ShouldBe(10, 0.01f);
        ground.Move(new Vector3(10, 0, 7), new Vector3(10, 0, 10), 0.4f, 1.7f, 0.5f, false).Z.ShouldBe(10, 0.01f);
        ground.Move(Vector3.Zero with { Z = 20 }, new Vector3(90, 0, 20), 0.4f, 1.7f, 0.5f, false).X.ShouldBe(29.6f, 0.01f);
        ground.Holds(new Vector3(0, 1, 0)).ShouldBeTrue();
        ground.Holds(new Vector3(0, 1, 2)).ShouldBeFalse();
        ground.Sight(new Vector3(0, 1, -4), new Vector3(0, 1, 4)).ShouldBeLessThan(1);
        ground.Sight(new Vector3(9, 1, -4), new Vector3(9, 1, 4)).ShouldBe(1);
    }

    /// <summary>Whoever takes care stops short of an edge above water and slides along it, on a narrow board as well, and whoever does not goes over.</summary>
    [Test]
    public void TheCarefulStopAtAnEdge()
    {
        Ground ground = new(null, [Box(0, 0, 3, 12, 1, 2), Box(0, 20, 0.3f, 8, 1, 2), Box(0, 0, 29, 29, -6, -4)], bounds, -1, true, []);
        Vector3 place = new(0, 2, 0);

        for (int step = 0; step < 200; step++)
        {
            place = ground.Move(place, place + new Vector3(0.1f, 0, 0.05f), 0.4f, 1.7f, 0.5f, true);
        }

        place.X.ShouldBeInRange(2.4f, 2.9f);
        place.Z.ShouldBeGreaterThan(8);
        place.Z.ShouldBeLessThan(12);
        ground.IsDeep(place).ShouldBeFalse();
        ground.IsDeep(ground.Move(new Vector3(0, 2, 0), new Vector3(4, 2, 0), 0.4f, 1.7f, 0.5f, false)).ShouldBeTrue();
        Vector3 board = new(0, 2, 14);

        for (int step = 0; step < 60; step++)
        {
            board = ground.Move(board, board + new Vector3(0, 0, 0.1f), 0.4f, 1.7f, 0.5f, true);
        }

        board.Z.ShouldBe(20, 0.2f);
        ground.IsDeep(board).ShouldBeFalse();
    }

    /// <summary>A shore that slopes into the water has no edge, yet a step that leads further down past the depth one sinks at is told from one that leads out again.</summary>
    [Test]
    public void AShoreDrowns()
    {
        Ground ground = new(null, [.. Enumerable.Range(0, 20).Select(step => Box(step * 0.5f, 0, 0.25f, 4, -9, -0.1f * step))], bounds, -0.5f, true, []);
        ground.Drowns(new Vector3(1, 0, 0), new Vector3(1.5f, 0, 0)).ShouldBeFalse();
        ground.Drowns(new Vector3(2.5f, 0, 0), new Vector3(3, 0, 0)).ShouldBeTrue();
        ground.Drowns(new Vector3(3, 0, 0), new Vector3(2.5f, 0, 0)).ShouldBeFalse();
        Make(Box(0, 0, 2, 2, 0, 1)).Drowns(Vector3.Zero, new Vector3(9, 0, 0)).ShouldBeFalse();
    }

    /// <summary>The train at the platform is one long body: nobody slips down between its parts and is stuck there.</summary>
    [Test]
    public void NobodySlipsBetweenTheCars()
    {
        TownGuide town = new(places.Plan(SceneId.Town)!, places.Ground(SceneId.Town));
        Ground ground = places.Ground(SceneId.Town);
        float platform = town.Platform.Y;

        for (float along = 6; along < 32; along += 0.1f)
        {
            Vector3 place = town.Along(along, -2.9f) with { Y = platform };
            ground.Holds(place + new Vector3(0, 0.6f, 0), 0.25f).ShouldBeTrue($"{along}: {place}");
        }
    }

    /// <summary>A fence keeps bodies in, turned as it may be, and tells who is inside.</summary>
    [Test]
    public void FencesKeepBodiesIn()
    {
        Fence fence = new("Yard", new Vector2(4, 4), new Vector2(3, 6), 0.7f);
        Ground ground = new(null, [Box(0, 0, 29, 29, -1, 0)], bounds, null, false, [fence]);
        fence.Holds(new Vector3(4, 0, 4)).ShouldBeTrue();
        fence.Holds(new Vector3(-9, 0, 4)).ShouldBeFalse();
        Vector3 kept = ground.Move(new Vector3(4, 0, 4), new Vector3(28, 0, 4), 0.4f, 1.7f, 0.5f, false, 1);
        kept.DistanceTo(new Vector3(4, 0, 4)).ShouldBeLessThan(6.8f);
        ground.Move(new Vector3(4, 0, 4), new Vector3(6, 0, 4), 0.4f, 1.7f, 0.5f, false).X.ShouldBe(6, 0.01f);
        Vector2 corner = fence.At(1, 1);
        fence.Holds(new Vector3(corner.X, 0, corner.Y) * 0.999f + (new Vector3(4, 0, 4) * 0.001f)).ShouldBeTrue();
    }

    /// <summary>A punt keeps to the water and to where it is deep enough.</summary>
    [Test]
    public void PuntsKeepToTheWater()
    {
        Ground town = places.Ground(SceneId.Town);
        Vector3 place = new(10, 0, 60);
        town.IsWater.ShouldBeTrue();

        for (int step = 0; step < 1500; step++)
        {
            place = town.Float(place, place + new Vector3(0, 0, -0.1f), 0.8f, 0.5f);
        }

        place.Z.ShouldBeLessThan(60);
        town.IsDeep(place).ShouldBeTrue();
        town.Terrain!.Height(place.X, place.Z).ShouldBeLessThan(-0.4f);
    }

    /// <summary>In every place of the story the party arrives on firm ground, everything named in it lies within it, and there is a way from the arrival to wherever a hero can stand.</summary>
    [Test]
    public void EveryPlaceCanBeWalked()
    {
        ArenaBook arenas = new();
        places.All.ShouldBe(Enum.GetValues<SceneId>().Where(scene => arenas.Find(scene) is null), true);

        foreach (SceneId scene in places.All)
        {
            ScenePlan plan = places.Plan(scene).ShouldNotBeNull();
            Ground ground = places.Ground(scene);
            string name = plan.Name;
            name.ShouldNotBeNullOrEmpty();
            ground.Bounds.HasPoint(new Vector2(plan.Arrival.X, plan.Arrival.Z)).ShouldBeTrue(name);
            Vector3 arrival = ground.Settle(plan.Arrival + new Vector3(0, 1, 0));
            ground.IsDeep(arrival).ShouldBeFalse(name);
            Heading.FlatDistance(ground.Move(arrival, arrival, Tuning.PlayerRadius, Tuning.PlayerHeight, 0.5f, false), arrival).ShouldBeLessThan(0.1f, name);
            PathFinder finder = new(ground);

            foreach ((string spot, Vector3 at) in plan.Spots)
            {
                ground.Bounds.HasPoint(new Vector2(at.X, at.Z)).ShouldBeTrue($"{name} {spot}");
            }

            foreach (Fence fence in plan.Fences)
            {
                plan.FenceOf(fence.Name).ShouldBe(plan.Fences.ToList().IndexOf(fence) + 1);
            }

            finder.Find(arrival, arrival + new Vector3(0, 0, 0.1f)).ShouldNotBeNull();
        }


        foreach (ArenaDefinition arena in arenas.All)
        {
            places.Plan(arena.Scene).ShouldBeNull(arena.Name);
            places.Ground(arena.Scene).Radius.ShouldBe(arena.Radius, arena.Name);
        }
    }

    /// <summary>In the town there is a way from the heroes' own door to every quarter, over the Long Walk to the Halt included.</summary>
    [Test]
    public void TheTownHangsTogether()
    {
        ScenePlan plan = places.Plan(SceneId.Town)!;
        Ground ground = places.Ground(SceneId.Town);
        TownGuide guide = new(plan, ground);
        PathFinder finder = new(ground);

        foreach (Vector3 goal in new[] { guide.SlipEnd, guide.Along(12, 0), guide.On(-77, -91), guide.On(30, 12) })
        {
            IReadOnlyList<(Vector3 Place, bool IsJump)> way = finder.Find(guide.Home, goal);
            way.ShouldNotBeEmpty();
            Heading.FlatDistance(way[^1].Place, goal).ShouldBeLessThan(1.6f, goal.ToString());
        }

        plan.Buildings.Count.ShouldBeGreaterThan(40);
        plan.Trees.ShouldNotBeEmpty();
    }

    private Ground Make(params Solid[] solids)
        => new(null, [Box(0, 0, 29, 29, -1, 0), .. solids], bounds, null, false, []);

    private Solid Box(float x, float z, float halfX, float halfZ, float bottom, float top)
        => new() { Middle = new Vector2(x, z), Half = new Vector2(halfX, halfZ), Yaw = 0, Bottom = bottom, Top = top, Surface = Surface.Wood };
}
#endif
