#if DEBUG
namespace Markwardt.LingeringSky;

/// <summary>That Lullmere is laid out so that one can walk it: nothing stands on a lane or before a door, and nobody falls into the stream.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class TownTests(Node testScene) : TestClass(testScene)
{
    private readonly ScenePlan plan = TestWorld.Content.Places.Plan(SceneId.Town)!;

    /// <summary>Lanes are free over their whole length, but for the bridges on them.</summary>
    [Test]
    public void NothingStandsOnALane()
    {
        (string Name, Outline Line, float Half)[] lanes = [.. plan.Lanes.Select(lane => (lane.Name, new Outline(lane.Points, false), lane.Width * 0.5f))];
        List<string> found = [];

        // The lane goes around the well.
        foreach (Fixture fixture in Standing().Where(fixture => fixture.Kind != FixtureKind.Well))
        {
            foreach ((string name, Outline line, float half) in lanes)
            {
                (float Distance, float Along)[] marks = [.. fixture.Solids().SelectMany(Marks).Select(line.Nearest)];

                if (marks.Any(mark => mark.Along > 0.5f && mark.Along < line.Length - 0.5f && mark.Distance < half - 0.45f))
                {
                    found.Add($"{fixture.Kind} at {fixture.Place} on {name}");
                }
            }
        }

        found.ShouldBeEmpty();
    }

    /// <summary>Whoever steps out of a house walks into nothing.</summary>
    [Test]
    public void NothingStandsBeforeADoor()
    {
        foreach (Building building in plan.Buildings.Where(building => building.Use != HouseUse.GoodsShed))
        {
            foreach (float distance in new[] { 0.4f, 0.8f, 1.1f })
            {
                Vector3 step = building.Doorstep(distance);

                foreach (Fixture fixture in Standing())
                {
                    fixture.Solids().Any(solid => solid.Top > step.Y + 0.1f && solid.Bottom < step.Y + 1.5f && solid.Covers(solid.Local(step.X, step.Z), 0.3f)).ShouldBeFalse($"{fixture.Kind} at {fixture.Place} before number {building.Number}");
                }
            }
        }
    }

    /// <summary>Nothing stands in a house it does not belong to, or in something else.</summary>
    [Test]
    public void NothingStandsInSomethingElse()
    {
        Fixture[] standing = [.. Standing()];
        Building[] closed = [.. plan.Buildings.Where(building => !building.IsHollow)];

        for (int index = 0; index < standing.Length; index++)
        {
            Fixture fixture = standing[index];
            Vector3 place = fixture.Place;
            closed.Any(building => building.Solids().Any(solid => solid.Shape == SolidTop.Flat && solid.Bottom < place.Y + 0.5f && solid.Top > place.Y + 0.5f && solid.Covers(solid.Local(place.X, place.Z)))).ShouldBeFalse($"{fixture.Kind} at {place} in a house");

            foreach (Fixture other in standing[(index + 1)..].Where(other => MathF.Abs(other.Place.Y - place.Y) < 0.5f))
            {
                other.Solids().Any(solid => solid.Covers(solid.Local(place.X, place.Z))).ShouldBeFalse($"{fixture.Kind} at {place} in {other.Kind}");
            }
        }
    }

    /// <summary>No tree grows through anything that was put up, and nothing was left lying in the woods.</summary>
    [Test]
    public void NoTreeGrowsThroughAnything()
    {
        List<string> found = [];

        foreach (Fixture fixture in Standing())
        {
            Solid[] solids = [.. fixture.Solids()];

            if (plan.Forest!.Depth(new Vector2(fixture.Place.X, fixture.Place.Z)) > -0.5f)
            {
                found.Add($"{fixture.Kind} at {fixture.Place} in the woods");
            }

            found.AddRange(plan.Trees.Where(tree => Heading.FlatDistance(tree.Place, fixture.Place) < 0.8f || solids.Any(solid => solid.Covers(solid.Local(tree.Place.X, tree.Place.Z), 0.3f))).Select(tree => $"{fixture.Kind} at {fixture.Place} in the tree at {tree.Place}"));
        }

        found.ShouldBeEmpty();
    }

    /// <summary>From wherever one stands beside the stream, walking or in the middle of a jump, the way into it is shut, and over the bridges it is open.</summary>
    [Test]
    public void NobodyFallsIntoTheStream()
    {
        Ground ground = plan.Lay();
        Outline stream = new(plan.Stream, false);
        int tried = 0;

        for (float along = 3; along < stream.Length - 3; along += 1.1f)
        {
            (Vector2 middle, Vector2 way) = stream.At(along);

            foreach (int side in new[] { -1, 1 })
            {
                foreach (float lift in new[] { 0f, 1.6f })
                {
                    Vector2 beside = middle + (new Vector2(-way.Y, way.X) * side * 5.6f);
                    Vector3 place = new(beside.X, ground.Floor(new Vector3(beside.X, 30, beside.Y)), beside.Y);

                    if (MathF.Abs(place.Y - plan.Terrain!.Height(beside.X, beside.Y)) > 0.3f || beside.Y > 3 || middle.Y > 3)
                    {
                        continue;
                    }

                    tried++;
                    place.Y += lift;

                    for (int step = 0; step < 60; step++)
                    {
                        place = ground.Move(place, place + (new Vector3(middle.X - place.X, 0, middle.Y - place.Z).Normalized() * 0.15f), 0.4f, 1.7f, 0.5f, false);
                    }

                    bool isOnBridge = plan.Decks.Any(deck => deck.Solids().Any(solid => solid.Covers(solid.Local(place.X, place.Z))));
                    (isOnBridge || stream.Nearest(new Vector2(place.X, place.Z)).Distance > 2.6f).ShouldBeTrue($"from {beside} into the stream at {place}");
                }
            }
        }

        tried.ShouldBeGreaterThan(200);

        foreach (Deck bridge in plan.Decks.Where(deck => stream.Nearest(new Vector2(deck.At(0.5f).X, deck.At(0.5f).Z)).Distance < 2 && deck.Kind is DeckKind.Boards or DeckKind.Bridge))
        {
            Vector3 way = Heading.Flat(bridge.To - bridge.From).Normalized();
            Vector3 place = bridge.At(0.5f);
            Vector3 goal = place + (way * ((bridge.Length * 0.5f) + 2));

            for (int step = 0; step < 200 && Heading.FlatDistance(place, goal) > 0.2f; step++)
            {
                place = ground.Move(place, place + ((goal - place) with { Y = 0 }).Normalized() * 0.1f, 0.4f, 1.7f, 0.5f, false);
            }

            Heading.FlatDistance(place, goal).ShouldBeLessThan(0.5f, $"the bridge at {bridge.At(0.5f)}");
        }
    }

    private IEnumerable<Fixture> Standing()
        => plan.Fixtures.Where(fixture => fixture.Kind is not (FixtureKind.Reeds or FixtureKind.Hulk or FixtureKind.Gears or FixtureKind.Windmill or FixtureKind.WaterTower or FixtureKind.Workbench) && fixture.Place.DistanceTo(new Vector3(-141, 0, 58)) > 13);

    private IEnumerable<Vector2> Marks(Solid solid)
        => Enumerable.Range(0, 9).Select(index => solid.Middle + solid.Turned(new Vector2(((index % 3) - 1) * solid.Half.X, ((index / 3) - 1) * solid.Half.Y)));
}
#endif
