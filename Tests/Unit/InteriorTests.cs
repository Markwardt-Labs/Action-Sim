#if DEBUG
namespace Markwardt.LingeringSky;

/// <summary>Tests the rooms one can go into: that everything in them stands or hangs somewhere, and nothing in something else.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class InteriorTests(Node testScene) : TestClass(testScene)
{
    private readonly RoomPlan rooms = new();
    private readonly HangingBook hangings = new();
    private readonly FurnitureBook furniture = new();
    private readonly ChattelBook chattels = new();

    private IEnumerable<(ScenePlan Plan, Building House)> Houses
        => new[] { SceneId.Town, SceneId.FoldedPlanks, SceneId.DryMere }.Select(id => TestWorld.Content.Places.Plan(id)!).SelectMany(plan => plan.Buildings.Where(house => house.IsHollow), (plan, house) => (plan, house));

    /// <summary>Every room has enough in it to look lived in, and light to see it by.</summary>
    [Test]
    public void EveryRoomIsLivedIn()
    {
        Houses.Count().ShouldBe(10);

        foreach ((_, Building house) in Houses)
        {
            Interior room = house.Interior.ShouldNotBeNull();
            room.Things.Count.ShouldBeGreaterThan(8, house.Use.ToString());
            room.Hangings.Count.ShouldBeGreaterThan(3, house.Use.ToString());
            room.Windows.Count.ShouldBeGreaterThan(1, house.Use.ToString());
            room.Lamps.Count.ShouldBeGreaterThan(1, house.Use.ToString());
        }
    }

    /// <summary>Nothing stands in a wall, in something else, before the door or where its leaf is folded back.</summary>
    [Test]
    public void NothingStandsInAnythingElse()
    {
        List<string> wrong = [];

        foreach ((_, Building house) in Houses)
        {
            Vector2 half = house.Half - new Vector2(house.Thickness, house.Thickness);
            float door = house.Door * house.Front;
            (string Name, Solid Solid)[] solids = [.. Things(house).SelectMany(thing => thing.Fixture.Solids(), (thing, solid) => (thing.Name, solid))];

            foreach ((string name, Solid solid) in solids)
            {
                foreach (Vector2 corner in Spots(solid))
                {
                    Vector2 seen = Seen(house, corner);
                    Add(wrong, MathF.Abs(seen.X) > half.X + 0.02f || MathF.Abs(seen.Y) > half.Y + 0.02f, $"{name} stands in a wall");

                    if (!house.IsOpenFronted)
                    {
                        Add(wrong, MathF.Abs(seen.X - door) < house.Doorway && seen.Y > half.Y - 1, $"{name} stands before the door");
                        Add(wrong, seen.X < door - house.Doorway && seen.X > door - house.Doorway - 1.45f && seen.Y > half.Y - 0.14f, $"{name} stands in the leaf of the door");
                    }
                }

                foreach ((string other, Solid there) in solids.Where(other => other.Name != name))
                {
                    bool isApart = there.Bottom > solid.Top - 0.03f || solid.Bottom > there.Top - 0.03f;
                    Add(wrong, !isApart && Spots(solid).Any(spot => there.Covers(there.Local(spot.X, spot.Y), -0.02f)), $"{name} stands in {other}");
                }
            }
        }

        wrong.Distinct().ShouldBeEmpty();
    }

    /// <summary>What is not on the floor lies on something or is fastened to a wall or the ceiling.</summary>
    [Test]
    public void NothingFloats()
    {
        List<string> wrong = [];

        foreach ((_, Building house) in Houses)
        {
            Solid[] solids = [.. Things(house).SelectMany(thing => thing.Fixture.Solids())];

            foreach ((string name, Furnishing thing, Fixture fixture) in Things(house).Where(thing => thing.Thing is { Up: > 0, IsHung: false } && thing.Thing.Off > 0.1f))
            {
                bool rests = solids.Any(solid => MathF.Abs(solid.Top - fixture.Place.Y) < 0.06f && solid.Covers(solid.Local(fixture.Place.X, fixture.Place.Z)));
                Add(wrong, !rests, $"{name} rests on nothing at {thing.Up}");
            }
        }

        wrong.ShouldBeEmpty();
    }

    /// <summary>Whatever hangs on a wall keeps clear of the windows, the door and its leaf, its neighbors and what stands before it.</summary>
    [Test]
    public void EverythingOnAWallCanBeSeen()
    {
        List<string> wrong = [];

        foreach ((_, Building house) in Houses)
        {
            Interior room = house.Interior!;
            Vector2 half = house.Half - new Vector2(house.Thickness, house.Thickness);

            for (int wall = 0; wall < 4; wall++)
            {
                int side = wall;
                float reach = side % 2 == 0 ? half.X : half.Y;
                List<(string Name, Rect2 Room)> taken = [];

                if (side == 0 && !house.IsOpenFronted)
                {
                    float door = -house.Door * house.Front;
                    taken.Add(("the door", new Rect2(door - house.Doorway - 0.08f, 0, (house.Doorway * 2) + 1.53f, house.Lintel + 0.1f)));
                }

                foreach ((string name, Rect2 place) in room.Windows.Where(window => window.Side == side).Select(window => ($"a window at {window.X}", window.Room))
                    .Concat(room.Hangings.Where(hanging => hanging.Side == side).Select(hanging => ($"{hanging.Kind} at {hanging.X}", hanging.Room.Grow(-0.02f)))))
                {
                    string where = $"{house.Use} {side}: {name}";
                    Add(wrong, side == 0 && house.IsOpenFronted, $"{where} has no wall");
                    Add(wrong, MathF.Max(-place.Position.X, place.End.X) > reach || place.End.Y > house.Ceiling || place.Position.Y < 0.3f, $"{where} is beyond its wall");
                    taken.Where(other => other.Room.Intersects(place)).ToList().ForEach(other => wrong.Add($"{where} hangs over {other.Name}"));
                    taken.Add((name, place));

                    foreach ((string thing, Furnishing own, Fixture fixture) in Things(house).Where(thing => !thing.Thing.IsHung))
                    {
                        foreach (Solid solid in fixture.Solids().Where(solid => solid.Top - house.Place.Y > place.Position.Y + 0.16f && solid.Bottom - house.Place.Y < place.End.Y))
                        {
                            Vector2[] spots = [.. Spots(solid).Select(spot => On(house, side, Seen(house, spot)))];
                            Add(wrong, spots.Min(spot => spot.Y) < 0.5f && spots.Min(spot => spot.X) < place.End.X - 0.05f && spots.Max(spot => spot.X) > place.Position.X + 0.05f, $"{where} is behind {thing}");
                        }
                    }
                }
            }
        }

        wrong.Distinct().ShouldBeEmpty();
    }

    /// <summary>A window seen from inside is one that can be there outside: not behind a wing, and not where something else hangs. Those that a home has already are really there.</summary>
    [Test]
    public void WindowsAreTheSameOnBothSides()
    {
        List<string> wrong = [];

        foreach ((_, Building house) in Houses)
        {
            foreach (Opening window in house.Interior!.Windows)
            {
                Rect2 outside = new(-window.X - (window.Wide * 0.5f), window.Y - (window.Tall * 0.5f), window.Wide, window.Tall);
                string name = $"{house.Use}: the window at {window.Side} {window.X}";
                Trinket[] there = [.. (house.Home?.Trinkets ?? []).Where(trinket => trinket.Side == window.Side && !trinket.IsPinned && trinket.Room.Intersects(outside))];
                Add(wrong, house.IsHidden(window.Side, outside), $"{name} is behind a wing");
                Add(wrong, window.IsSet && !there.Any(trinket => trinket.Kind is TrinketKind.Window or TrinketKind.ShopWindow && MathF.Abs(trinket.X + window.X) < 0.06f), $"{name} is not there outside");
                there.Where(trinket => !window.IsSet || trinket.Kind is not (TrinketKind.Window or TrinketKind.ShopWindow)).ToList().ForEach(trinket => wrong.Add($"{name} is behind {trinket.Kind}"));
            }
        }

        wrong.ShouldBeEmpty();
    }

    /// <summary>Neither the land nor anything that stands outside comes through a wall.</summary>
    [Test]
    public void NothingComesThroughTheWalls()
    {
        List<string> wrong = [];

        foreach ((ScenePlan plan, Building house) in Houses)
        {
            Vector2 half = house.Half - new Vector2(house.Thickness + 0.05f, house.Thickness + 0.05f);
            Fixture[] near = [.. plan.Fixtures.Where(fixture => !fixture.IsIndoors && Heading.FlatDistance(fixture.Place, house.Place) < 14)];

            for (float x = -half.X; x < half.X; x += 0.2f)
            {
                for (float z = -half.Y; z < half.Y; z += 0.2f)
                {
                    Vector3 place = house.Set(x, 0, z);
                    Add(wrong, plan.Terrain is { } terrain && terrain.Height(place.X, place.Z) > place.Y - 0.01f, $"{house.Use}: the land comes up through the floor");
                    near.Where(fixture => fixture.Solids().Any(solid => solid.Top > place.Y + 0.02f && solid.Bottom < place.Y + house.Room && solid.Covers(solid.Local(place.X, place.Z)))).ToList().ForEach(fixture => wrong.Add($"{house.Use}: {fixture.Kind} at {fixture.Place} stands in the room"));
                }
            }
        }

        wrong.Distinct().ShouldBeEmpty();
    }

    /// <summary>Where the story puts people in rooms, and where it leaves its things, there is room for them.</summary>
    [Test]
    public void TheStoryHasRoom()
    {
        ScenePlan plan = TestWorld.Content.Places.Plan(SceneId.Town)!;
        TownGuide town = new(plan, TestWorld.Content.Places.Ground(SceneId.Town));

        foreach (Vector3 place in new[] { town.Bakery, town.Post, town.WashHouse, town.BoxFront })
        {
            plan.Fixtures.Where(fixture => fixture.IsIndoors && fixture.Solids().Any(solid => solid.Top > place.Y + 0.1f && solid.Bottom < place.Y + 1.7f && solid.Covers(solid.Local(place.X, place.Z), 0.3f))).Select(fixture => (fixture.Kind, place)).ShouldBeEmpty();
        }

        Fixture shelf = plan.Fixtures.First(fixture => fixture is { Kind: FixtureKind.Shelf, Variant: 4 });
        (town.Box.Y - shelf.Place.Y).ShouldBeInRange(0, 0.005f);
        Heading.FlatDistance(town.Box, shelf.Place).ShouldBeLessThan(0.12f);
    }

    /// <summary>Everything that rooms are furnished with is drawn, stays within the wall it takes up and has no place that cannot be reckoned.</summary>
    [Test]
    public void EverythingIsDrawn()
    {
        IReadOnlyList<Vector2> extents = [.. Enum.GetValues<Coating>().Select(_ => Vector2.One)];

        foreach (Interior room in Houses.Select(house => house.House.Interior!))
        {
            foreach (Trinket hanging in room.Hangings)
            {
                Site site = Fresh();

                if (hangings.Build(site, hanging, new Random(3)))
                {
                    Rect2 own = new(hanging.Room.Position - new Vector2(hanging.X, hanging.Y), hanging.Room.Size);
                    Aabb box = Check(site, hanging.Kind.ToString());
                    own.Grow(0.12f).Encloses(new Rect2(box.Position.X, box.Position.Y, box.Size.X, box.Size.Y)).ShouldBeTrue($"{hanging.Kind} takes up {box} instead of {own}");
                    box.Position.Z.ShouldBeGreaterThan(-0.02f, hanging.Kind.ToString());
                }
            }

            foreach (Furnishing thing in room.Things)
            {
                Site site = Fresh();
                Fixture fixture = new(thing.Kind, Vector3.Zero, 0, thing.Size, thing.Variant);

                if (furniture.Build(site, fixture, new Random(3)) || chattels.Build(site, fixture, new Random(3)))
                {
                    Check(site, $"{thing.Kind} {thing.Variant}");
                }
            }
        }

        Site Fresh()
            => new(new Carver(Transform3D.Identity, extents), new Carver(Transform3D.Identity, extents), new Facets());
    }

    private Aabb Check(Site site, string name)
    {
        (site.Main.Solid.Triangles + site.Fine.Solid.Triangles).ShouldBeGreaterThan(20, name);
        Vector3[] places = [.. site.Main.Solid.Places, .. site.Fine.Solid.Places];
        places.All(place => place.IsFinite()).ShouldBeTrue($"{name} has a corner nowhere");
        return places.Skip(1).Aggregate(new Aabb(places[0], Vector3.Zero), (box, place) => box.Expand(place));
    }

    private IEnumerable<(string Name, Furnishing Thing, Fixture Fixture)> Things(Building house)
        => house.Interior!.Things.Select(thing => ($"{house.Use}: {thing.Kind} at {thing.Side} {thing.X}", thing, rooms.Put(house, thing)));

    // A place in the world as it is seen from before the front, with X to the right and Y toward whoever stands there.
    private Vector2 Seen(Building house, Vector2 place)
    {
        Vector2 off = place - new Vector2(house.Place.X, house.Place.Z);
        return new Vector2((off.X * MathF.Cos(house.Yaw)) - (off.Y * MathF.Sin(house.Yaw)), (off.X * MathF.Sin(house.Yaw)) + (off.Y * MathF.Cos(house.Yaw))) * house.Front;
    }

    // The same place measured along a wall, seen from inside, and away from it.
    private Vector2 On(Building house, int side, Vector2 seen)
    {
        Vector2 half = house.Half - new Vector2(house.Thickness, house.Thickness);
        return side switch
        {
            0 => new Vector2(-seen.X, half.Y - seen.Y),
            1 => new Vector2(seen.Y, half.X - seen.X),
            2 => new Vector2(seen.X, half.Y + seen.Y),
            _ => new Vector2(-seen.Y, half.X + seen.X)
        };
    }

    private IEnumerable<Vector2> Spots(Solid solid)
    {
        for (int x = -4; x <= 4; x++)
        {
            for (int z = -4; z <= 4; z++)
            {
                Vector2 share = new Vector2(x, z) / 4;
                yield return solid.Middle + solid.Turned((solid.IsRound && share.Length() > 1 ? share.Normalized() : share) * solid.Half);
            }
        }
    }

    private void Add(List<string> wrong, bool isWrong, string what)
    {
        if (isWrong)
        {
            wrong.Add(what);
        }
    }
}
#endif
