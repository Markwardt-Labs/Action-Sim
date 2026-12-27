#if DEBUG
namespace Markwardt.LingeringSky;

/// <summary>Tests the homes of the town: that somebody lives behind every door, that no two are alike, and that nothing at them stands in anybody's way.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class HomeTests(Node testScene) : TestClass(testScene)
{
    private readonly ScenePlan plan = TestWorld.Content.Places.Plan(SceneId.Town)!;
    private readonly HouseBook homes = new();
    private readonly TownMap map = new();
    private readonly FixtureKind[] flat = [FixtureKind.SteppingStones, FixtureKind.Doormat, FixtureKind.FlowerBed, FixtureKind.Hopscotch, FixtureKind.WhiteStones, FixtureKind.Kite];

    // Where the story puts people and things down, as X and Z, beyond the places it knows by name.
    private readonly Vector2[] stands =
    [
        new(-34.8f, -23.4f), new(-27.6f, -34.2f), new(14.4f, 6.8f), new(-22, -13), new(9.5f, 0), new(-14, -6.6f), new(-29, -26.2f), new(-24.5f, -21.2f), new(-22.4f, -15), new(17, 8), new(-15.7f, -7.5f),
        new(-6, -2.5f), new(4, -1.5f), new(12, 3.4f), new(-31.8f, -28.6f), new(-31, -25.2f), new(-32.6f, -22), new(-28.4f, -31.4f), new(-35.2f, -29.4f), new(-42, -28.6f), new(-41, -30.2f), new(-25.6f, -24.6f),
        new(-12, -6.4f), new(8.6f, 1.6f), new(23, 11), new(-30.6f, -23.4f), new(-58.6f, 1.4f), new(-26.8f, -29.8f), new(-44.4f, -29.4f), new(20.8f, 8.8f), new(8.6f, 5.2f), new(-60.4f, -11.2f), new(-34, -16.4f),
        new(-37, -18.4f), new(-15.4f, 18.4f), new(16, 5.6f), new(-36.6f, -24.2f), new(-30.4f, 9.6f)
    ];

    private IEnumerable<Building> Houses => plan.Buildings.Where(house => house.Home is not null);

    /// <summary>Every number but seven has a home with a name, a word about it, and enough around it to tell who lives there.</summary>
    [Test]
    public void SomebodyLivesBehindEveryDoor()
    {
        DoorWords words = new();
        homes.All.Select(home => home.Number).ShouldBe(Enumerable.Range(1, 54).Where(number => number != 7));
        homes.Find(7).ShouldBeNull();
        homes.All.Select(home => home.Name).Distinct().Count().ShouldBe(53);
        Houses.Select(house => house.Number).ShouldBe(homes.All.Select(home => home.Number));
        words.All.Keys.Order().ShouldBe(homes.All.Select(home => home.Number));

        foreach (Homestead home in homes.All)
        {
            home.Name.ShouldNotBeNullOrWhiteSpace();
            words[home.Number].Length.ShouldBeInRange(20, 170, home.Name);
            words[home.Number].ShouldNotContain((char)0x2014);
            (home.Trinkets.Count + home.Belongings.Count + home.Wings.Count).ShouldBeGreaterThan(7, home.Name);
        }
    }

    /// <summary>No two homes look alike: not in their shape with what is built onto it, not in their colors, and not in what is around them.</summary>
    [Test]
    public void NoTwoHomesLookAlike()
    {
        Alike(home => (home.Shape, home.Cover, home.Walls, home.UpperWalls, home.Floors, home.Chimney.Kind, string.Join(',', home.Wings.Select(wing => (wing.Kind, wing.Roof))))).ShouldBeEmpty();
        Alike(home => (home.Wall, home.Roof)).ShouldBeEmpty();
        Alike(home => string.Join(',', home.Trinkets.Select(trinket => trinket.Kind).Distinct().Order()) + string.Join(',', home.Belongings.Select(thing => thing.Kind).Distinct().Order())).ShouldBeEmpty();
        homes.All.Select(home => home.Shape).Distinct().Count().ShouldBeGreaterThan(8);

        IEnumerable<string> Alike<TLook>(Func<Homestead, TLook> look)
            => homes.All.GroupBy(look).Where(group => group.Count() > 1).Select(group => string.Join(" and ", group.Select(home => home.Name)));
    }

    /// <summary>Nothing hangs over a door, over something else, behind a wing or beyond its wall.</summary>
    [Test]
    public void EverythingOnAWallHasItsPlace()
    {
        List<string> wrong = [];

        foreach (Building house in Houses)
        {
            Homestead home = house.Home!;
            List<(string Name, int Side, Rect2 Room)> taken = [("the door", 0, new Rect2((house.Door * house.Front) - (house.IsHollow ? 0.95f : 0.72f), 0, house.IsHollow ? 1.9f : 1.44f, house.IsHollow ? 2.42f : 2.2f))];

            if (!house.IsOpenFronted)
            {
                taken.Add(("the number", 0, new Rect2(house.Plate - new Vector2(0.17f, 0.12f), 0.34f, 0.24f)));
                Vector2 board = home.Board ?? new Vector2(house.Aside, 1.56f);
                float wide = home.Board is null ? 0.4f : 0.06f + (home.Name.Length * 0.047f);
                taken.Add(("the board", 0, new Rect2(board - new Vector2(wide, home.Board is null ? 0.17f : 0.1f), wide * 2, home.Board is null ? 0.34f : 0.2f)));
                taken.Add(("the lamp", 0, new Rect2((house.Door * house.Front) - (house.IsHollow ? 1.24f : 1.04f), 1.55f, 0.24f, 0.5f)));
            }

            foreach (Trinket trinket in home.Trinkets.Where(trinket => !trinket.IsPinned))
            {
                Vector2 half = trinket.Y > house.Storey ? house.Upper : house.Half;
                float reach = trinket.Side % 2 == 0 ? half.X : half.Y;
                string name = $"{home.Name}: {trinket.Kind} at {trinket.Side} {trinket.X} {trinket.Y}";
                Rect2 room = trinket.Room.Grow(-0.03f);
                bool isAbove = trinket.Kind is TrinketKind.Hoist or TrinketKind.Cloths && trinket.Y > house.Storey;
                Vector3 one = house.Upon(trinket.Side, room.Position.X, trinket.Y);
                Vector3 other = house.Upon(trinket.Side, room.End.X, trinket.Y);

                if (MathF.Max(-room.Position.X, room.End.X) > reach + 0.02f || room.Position.Y < -0.1f || (!isAbove && MathF.Min(house.RoofAt(one.X, one.Z), house.RoofAt(other.X, other.Z)) < room.End.Y - 0.12f && !IsBefore(house, trinket)))
                {
                    wrong.Add($"{name} is beyond its wall");
                }

                if (house.IsHidden(trinket.Side, room) && !IsBefore(house, trinket) && !isAbove)
                {
                    wrong.Add($"{name} is behind a wing");
                }

                foreach ((string own, _, Rect2 there) in taken.Where(there => there.Side == trinket.Side && there.Room.Intersects(room)))
                {
                    wrong.Add($"{name} hangs over {own}");
                }

                taken.Add((trinket.Kind.ToString(), trinket.Side, room));
            }
        }

        wrong.ShouldBeEmpty();
    }

    /// <summary>
    /// Nothing at a home stands on a lane, the Stair, a walk or a bridge, before a door, in a wall or in something else, in the stream, where the story puts somebody, or before the eye of the camera.
    /// </summary>
    [Test]
    public void NothingStandsInTheWay()
    {
        HomePlan placing = new(plan.Terrain!);
        Outline[] lanes = [.. plan.Lanes.Select(lane => new Outline(lane.Points, false))];
        Outline stream = new(plan.Stream, false);
        Deck[] walks = [.. new PierPlan(map, plan.Terrain!).Walks()];
        Deck[] others = [.. plan.Decks.Where(deck => deck.Kind is not (DeckKind.Loose or DeckKind.Boards or DeckKind.Flight))];
        Solid[] walls = [.. plan.Buildings.SelectMany(house => house.Solids())];
        Solid[] around = [.. plan.Runs.Where(run => run.Kind != RunKind.Rail).SelectMany(run => run.Solids()), .. plan.Trees.SelectMany(tree => tree.Solids())];
        TownGuide town = new(plan, TestWorld.Content.Places.Ground(SceneId.Town));
        Vector2[] people = [.. stands, .. new[] { town.Home, town.Slip, town.Crook, town.Landing, town.Chandlery, town.Boards, town.Mill }.Select(place => new Vector2(place.X, place.Z))];
        Vector3[] eyes = [.. new ShotBook().All.Where(shot => shot.Value.Follows == PropKind.None && shot.Key is not (ShotId.EndOfPlanks or ShotId.Boathouse or ShotId.MillTop)).SelectMany(shot => shot.Value.Keys.Zip(shot.Value.Keys.Skip(1))).SelectMany(keys => Enumerable.Range(0, 41).Select(step => keys.First.Eye.Lerp(keys.Second.Eye, step / 40f)))];
        List<string> wrong = [];

        foreach (Building house in Houses)
        {
            foreach (Belonging thing in house.Home!.Belongings)
            {
                Fixture fixture = placing.Put(house, thing);
                Solid[] solids = [.. fixture.Solids()];
                string name = $"{house.Number} {thing.Kind} {thing.X} {thing.Z}";

                // What has no solid still takes up room.
                solids = solids.Length > 0 ? solids : [new Solid { Middle = new Vector2(fixture.Place.X, fixture.Place.Z), Half = new Vector2(0.18f, 0.18f), Bottom = fixture.Place.Y, Top = fixture.Place.Y + 0.2f, IsRound = true }];
                bool isFlat = flat.Contains(thing.Kind);
                bool isAbove = thing.IsOnRoof || thing.Up > 0.5f;

                foreach (Vector2 spot in solids.SelectMany(Spots))
                {
                    if (isAbove)
                    {
                        continue;
                    }

                    for (int lane = 0; lane < lanes.Length; lane++)
                    {
                        Add(lanes[lane].Nearest(spot).Distance < (plan.Lanes[lane].Width * 0.5f) + 0.1f, $"{name} stands on {plan.Lanes[lane].Name}");
                    }

                    Add(others.Any(deck => deck.Solids().Any(solid => solid.Covers(solid.Local(spot.X, spot.Y), 0.05f))), $"{name} stands on steps");
                    Add(stream.Nearest(spot).Distance < 2.1f && thing.Kind != FixtureKind.DuckHouse, $"{name} stands in the stream");
                    Add(walks.Any(deck => MathF.Abs(deck.From.Y - fixture.Place.Y) < 1 && deck.Solids().First() is { } solid && solid.Covers(solid.Local(spot.X, spot.Y), -0.02f)), $"{name} stands on a walk");
                    Add(people.Any(place => place.DistanceTo(spot) < 0.5f) && !isFlat, $"{name} stands where somebody is");

                    foreach (Building other in plan.Buildings.Where(other => !other.IsDistant && MathF.Abs(other.Place.Y - fixture.Place.Y) < 2))
                    {
                        Vector2 seen = Seen(other, spot);
                        float[] doors = [other.Door * other.Front, .. (other.Home?.Trinkets ?? []).Where(trinket => trinket is { Kind: TrinketKind.SecondDoor, Side: 0, Y: < 2 }).Select(trinket => trinket.X)];
                        Add(!isFlat && doors.Any(door => MathF.Abs(seen.X - door) < 0.62f && seen.Y > other.Half.Y && seen.Y < other.Half.Y + 1.5f), $"{name} stands before the door of {other.Number}");
                    }
                }

                if (isFlat)
                {
                    continue;
                }

                foreach (Solid solid in solids)
                {
                    Add(!isAbove && walls.Any(wall => Overlap(wall, solid)), $"{name} stands in a wall");
                    Add(around.Any(other => Overlap(other, solid)), $"{name} stands in a fence or a tree");

                    foreach (Fixture other in plan.Fixtures.Where(other => other != fixture && !flat.Contains(other.Kind) && Heading.FlatDistance(other.Place, fixture.Place) < 8))
                    {
                        Add(other.Solids().Any(there => Overlap(there, solid)), $"{name} stands in {other.Kind} at {other.Place}");
                    }

                    Add(eyes.Any(eye => eye.Y > solid.Bottom - 0.4f && eye.Y < solid.Top + 0.4f && solid.Covers(solid.Local(eye.X, eye.Z), 0.6f)), $"{name} stands before the camera");
                }

                if (house.IsOnStilts && !isAbove && thing.Kind != FixtureKind.DuckHouse)
                {
                    bool isLand = plan.Terrain!.Height(fixture.Place.X, fixture.Place.Z) > 0.15f && fixture.Place.Y < house.Place.Y - 0.25f;
                    Add(!isLand && plan.Terrain.Height(fixture.Place.X, fixture.Place.Z) < fixture.Place.Y - 0.3f && !solids.SelectMany(Spots).All(spot => plan.Decks.Any(deck => MathF.Abs(MathF.Max(deck.From.Y, deck.To.Y) - fixture.Place.Y) < 0.2f && deck.Solids().First() is { } solid && solid.Covers(solid.Local(spot.X, spot.Y), 0.06f))), $"{name} hangs over the water");
                }
            }
        }

        wrong.Distinct().ShouldBeEmpty();

        void Add(bool isWrong, string what)
        {
            if (isWrong)
            {
                wrong.Add(what);
            }
        }
    }

    /// <summary>Whoever comes out of a door has nothing of a house before them, neither a post of its own porch nor a wing of the next.</summary>
    [Test]
    public void EveryDoorCanBeReached()
    {
        Solid[] walls = [.. plan.Buildings.SelectMany(house => house.Solids())];

        foreach (Building house in Houses)
        {
            for (float forth = 0.35f; forth < 1.7f; forth += 0.15f)
            {
                foreach (float aside in new[] { -0.45f, 0, 0.45f })
                {
                    Vector3 place = house.Doorstep(forth, aside);
                    walls.ShouldNotContain(wall => wall.Bottom < house.Place.Y + 1.6f && wall.Crest > house.Place.Y + 0.4f && wall.Covers(wall.Local(place.X, place.Z)), $"{house.Home!.Name}, {forth} before the door");
                }
            }
        }
    }

    /// <summary>The roofs the lantern is chased over are plain ones, and boards lead from each to the next.</summary>
    [Test]
    public void TheWayOverTheRoofsIsOpen()
    {
        foreach (int index in new[] { 5, 4, 2, 13 })
        {
            Building house = plan.Buildings[index];
            house.Shape.ShouldBe(RoofShape.Gable, house.Home!.Name);
            house.Wings.ShouldBeEmpty(house.Home.Name);
            (house.Eaves + house.Pitch).ShouldBeInRange(5.2f, 6.4f, house.Home.Name);
        }

        plan.Decks.Count(deck => deck.Kind == DeckKind.Loose && deck.From.Y > 4).ShouldBeGreaterThan(3);
    }

    /// <summary>A roof of any shape is as high in its slopes as in its solid, covers the walls below it, and is closed.</summary>
    [Test]
    public void RoofsAreClosed()
    {
        RoofFramer framer = new();

        foreach (RoofShape shape in Enum.GetValues<RoofShape>())
        {
            Vector2 half = new(4.4f + (shape == RoofShape.Hull ? 1.6f : 0), 3.2f);
            RoofForm form = framer.Frame(shape, half, 2.8f, shape == RoofShape.Saltbox ? 0.6f : 0);
            RoofFace[] faces = [.. form.Faces()];
            faces.ShouldNotBeEmpty(shape.ToString());
            form.Rise.ShouldBeInRange(0.02f, 2.85f, shape.ToString());

            for (int step = 0; step < 400; step++)
            {
                Vector2 place = new(((step % 20 / 19f * 2) - 1) * 3.9f, ((step / 20 / 19f * 2) - 1) * 2.7f);

                if (shape == RoofShape.Cone && new Vector2(place.X / half.X, place.Y / half.Y).Length() > 0.94f)
                {
                    continue;
                }

                form.At(place).ShouldBeGreaterThan(0, $"{shape} at {place}");
                faces.Min(face => face.At(place)).ShouldBe(form.At(place), 0.001f, $"{shape} at {place}");
            }
        }
    }

    // A wing that stands before the front may carry what hangs there.
    private bool IsBefore(Building house, Trinket trinket)
        => trinket.Kind == TrinketKind.ClockFace && house.Wings.Any(wing => wing.Kind == WingKind.Dormer);

    private Vector2 Seen(Building house, Vector2 place)
    {
        Vector3 off = new Vector3(place.X, 0, place.Y) - Heading.Flat(house.Place);
        Vector3 across = house.Set(1, 0, 0) - house.Place;
        Vector3 forth = house.Set(0, 0, 1) - house.Place;
        return new Vector2(off.Dot(across), off.Dot(forth));
    }

    private bool Overlap(Solid one, Solid other)
        => one.Bottom < other.Crest - 0.04f && other.Bottom < one.Crest - 0.04f && (Meets(one, other) || Meets(other, one));

    private bool Meets(Solid one, Solid other)
        => Spots(one).Any(spot =>
        {
            Vector2 local = other.Local(spot.X, spot.Y);
            return other.Covers(local, -0.03f) && other.TopAt(local) > one.Bottom + 0.04f && other.Bottom < one.TopAt(one.Local(spot.X, spot.Y)) - 0.04f;
        });

    private IEnumerable<Vector2> Spots(Solid solid)
    {
        for (int x = -3; x <= 3; x++)
        {
            for (int z = -3; z <= 3; z++)
            {
                Vector2 share = new(x / 3f, z / 3f);

                if (!solid.IsRound || share.Length() <= 1.01f)
                {
                    yield return solid.Middle + solid.Turned(share * (solid.IsRound ? new Vector2(solid.Half.X, solid.Half.X) : solid.Half));
                }
            }
        }
    }
}
#endif
