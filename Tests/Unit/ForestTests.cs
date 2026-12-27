#if DEBUG
namespace Markwardt.LingeringSky;

/// <summary>Tests the woods around the town: that nobody gets through them, and that nothing anybody needs lies within them.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class ForestTests(Node testScene) : TestClass(testScene)
{
    private readonly PlaceBook places = TestWorld.Content.Places;
    private readonly float leap = 4.5f;

    private ScenePlan Plan => places.Plan(SceneId.Town)!;

    private Forest Forest => Plan.Forest!;

    /// <summary>Whoever walks or jumps out of the town in any direction, on either side of the inlet, is stopped at the edge of the woods.</summary>
    [Test]
    public void NobodyGetsBehindTheEdge()
    {
        Ground ground = places.Ground(SceneId.Town);
        ConcurrentBag<string> escapes = [];
        List<Vector3> starts = [.. Starts(ground)];
        starts.Count.ShouldBeGreaterThan(120);
        Parallel.ForEach(starts, start =>
        {
            for (int turn = 0; turn < 24; turn++)
            {
                foreach (bool isJumping in new[] { false, true })
                {
                    Vector3 way = Heading.Forward(turn * MathF.Tau / 24) * 0.45f;
                    Vector3 place = start;

                    for (int step = 0; step < 220; step++)
                    {
                        Vector3 wanted = place + way + new Vector3(0, isJumping ? leap : 0, 0);
                        Vector3 next = ground.Move(place, wanted, Tuning.PlayerRadius, Tuning.PlayerHeight, 0.5f, !isJumping, 0, true);
                        next = ground.Settle(next with { Y = next.Y - (isJumping ? leap : 0) + 0.5f });

                        if (Forest.Depth(new Vector2(next.X, next.Z)) > 0.9f)
                        {
                            escapes.Add($"from {start} by {turn} {(isJumping ? "jumping" : "walking")} to {next}");
                            break;
                        }

                        if (Heading.FlatDistance(next, place) < 0.01f)
                        {
                            break;
                        }

                        place = next;
                    }
                }
            }
        });
        escapes.Take(12).ShouldBeEmpty();
    }

    /// <summary>What stops a body leaves no gap to slip through, wherever one can stand at all.</summary>
    [Test]
    public void TheEdgeIsClosed()
    {
        Ground ground = places.Ground(SceneId.Town);

        foreach (Vector2 point in Forest.Line(1.6f, 0.2f).Where(point => ground.Terrain!.Height(point.X, point.Y) > -0.7f))
        {
            Forest.Posts.Min(post => new Vector2(post.X, post.Z).DistanceTo(point)).ShouldBeLessThan(1.3f, point.ToString());
        }
    }

    /// <summary>Along the edge there is something to be seen wherever one is stopped.</summary>
    [Test]
    public void TheEdgeIsPlanted()
    {
        Vector2[] plants = [.. Forest.Plants.Where(plant => plant.Depth < 5).Select(plant => new Vector2(plant.Place.X, plant.Place.Z))];

        foreach (Vector3 post in Forest.Posts.Where(post => post.Y > 0.3f))
        {
            plants.Min(plant => plant.DistanceTo(new Vector2(post.X, post.Z))).ShouldBeLessThan(1.6f, post.ToString());
        }
    }

    /// <summary>The lanes lead into the woods only where the ground folds, and whoever folds comes out where the next fold does not take them at once.</summary>
    [Test]
    public void LanesLeadToFolds()
    {
        ScenePlan plan = Plan;
        plan.Folds.Select(fold => fold.Name).ShouldBe(["over", "trestle", "stream", "shore"], true);

        foreach (Fold fold in plan.Folds)
        {
            plan.Folds.ShouldAllBe(other => Heading.FlatDistance(fold.To, other.Middle) > other.Radius + 5);
            IsFree(fold.Middle).ShouldBeTrue(fold.Name);
            IsFree(fold.To).ShouldBeTrue(fold.Name);
        }

        foreach (LanePlan lane in plan.Lanes)
        {
            Outline course = new(lane.Points, false);

            for (float along = 0; along < course.Length; along += 0.5f)
            {
                Vector2 place = course.At(along).Place;

                if (plan.Folds.Any(fold => new Vector2(fold.Middle.X, fold.Middle.Z).DistanceTo(place) < fold.Radius) || plan.Folds.Any(fold => new Vector2(fold.Middle.X, fold.Middle.Z).DistanceTo(lane.Points[0]) < fold.Radius))
                {
                    break;
                }

                Forest.Depth(place).ShouldBeLessThan(0, $"{lane.Name} at {place}");
            }
        }
    }

    /// <summary>No house, walk, tree or thing of the town, no place of the story and no camera of it stands within the woods.</summary>
    [Test]
    public void NothingOfTheTownLiesWithin()
    {
        ScenePlan plan = Plan;
        TownGuide guide = new(plan, places.Ground(SceneId.Town));
        IsFree(plan.Arrival).ShouldBeTrue();

        foreach (Building house in plan.Buildings)
        {
            Forest.Depth(new Vector2(house.Place.X, house.Place.Z)).ShouldBeLessThan(-house.Half.Length(), house.Use.ToString());
        }

        foreach (Deck deck in plan.Decks)
        {
            (IsFree(deck.From) && IsFree(deck.To)).ShouldBeTrue($"{deck.Kind} at {deck.From}");
        }

        foreach (Fixture fixture in plan.Fixtures.Where(fixture => fixture.Kind != FixtureKind.Reeds))
        {
            IsFree(fixture.Place).ShouldBeTrue($"{fixture.Kind} at {fixture.Place}");
        }

        foreach (TreePlan tree in plan.Trees)
        {
            IsFree(tree.Place).ShouldBeTrue($"tree at {tree.Place}");
        }

        foreach (Vector2 corner in plan.Fences.SelectMany(fence => new[] { fence.At(1, 1), fence.At(1, -1), fence.At(-1, 1), fence.At(-1, -1) }))
        {
            Forest.Depth(corner).ShouldBeLessThan(0, corner.ToString());
        }

        foreach (System.Reflection.PropertyInfo spot in typeof(TownGuide).GetProperties())
        {
            IEnumerable<Vector3> found = spot.GetValue(guide) switch
            {
                Vector3 place => [place],
                IReadOnlyList<Vector3> several => several,
                _ => []
            };

            foreach (Vector3 place in found)
            {
                IsFree(place).ShouldBeTrue($"{spot.Name} at {place}");
            }
        }

        foreach ((ShotId id, ShotCourse course) in new ShotBook().All)
        {
            foreach (ShotKey key in course.Keys.Where(_ => id is not (ShotId.EndOfPlanks or ShotId.Boathouse or ShotId.MillTop)))
            {
                (Forest.Depth(new Vector2(key.Eye.X, key.Eye.Z)) < -4).ShouldBeTrue($"{id} at {key.Eye}");
            }
        }
    }

    private bool IsFree(Vector3 place)
        => Forest.Depth(new Vector2(place.X, place.Z)) < 0;

    // Places all over the land in front of the woods where somebody can stand, nearer to each other the nearer the edge is.
    private IEnumerable<Vector3> Starts(Ground ground)
    {
        for (float x = ground.Bounds.Position.X; x < ground.Bounds.End.X; x += 7)
        {
            for (float z = ground.Bounds.Position.Y; z < ground.Bounds.End.Y; z += 7)
            {
                float before = -Forest.Depth(new Vector2(x, z));
                float height = ground.Terrain!.Height(x, z);
                bool isChosen = before is > 1 and < 14 || (before > 14 && (int)(x + z) % 5 == 0);

                if (!isChosen || height < 0.2f)
                {
                    continue;
                }

                Vector3 place = ground.Settle(new Vector3(x, height + 0.2f, z));

                if (Heading.FlatDistance(ground.Move(place, place, Tuning.PlayerRadius, Tuning.PlayerHeight, 0.5f, false), place) < 0.05f)
                {
                    yield return place;
                }
            }
        }
    }
}
#endif
