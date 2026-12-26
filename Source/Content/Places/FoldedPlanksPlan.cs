namespace Markwardt.ActionSim;

/// <summary>The Planks as they are after the theft: three storeys of walks over still water that lead into themselves, and a way through that goes up.</summary>
internal sealed class FoldedPlanksPlan
{
    private readonly float low = 1.4f;
    private readonly float middle = 6.4f;
    private readonly float high = 11;

    /// <summary>Draws the plan.</summary>
    /// <returns>The place with everything in it.</returns>
    public ScenePlan Draw()
        => new()
        {
            Id = SceneId.FoldedPlanks,
            Name = "The Planks",
            Bounds = new Rect2(-46, -122, 92, 140),
            Water = 0,
            Sink = -0.55f,
            Buildings = [.. Houses(), .. Tilted()],
            Decks = [.. Walks(), .. Platforms()],
            Fixtures = [.. Lamps(), .. Shop()],
            Fences = [new("Middle", new Vector2(0, -62), new Vector2(7.6f, 7.6f), 0), new("Shop", new Vector2(0, -91.5f), new Vector2(9.6f, 9.2f), 0)],
            Folds =
            [
                new("ahead", new Vector3(0, low, -53), 2.4f, new Vector3(0, low, 6), MathF.PI),
                new("west", new Vector3(-31, low, -14), 2.4f, new Vector3(27, low, -34), -MathF.PI * 0.5f),
                new("east", new Vector3(31, low, -34), 2.4f, new Vector3(-27, low, -14), MathF.PI * 0.5f),
                new("corner", new Vector3(22, 3.4f, -86.5f), 2.2f, new Vector3(6, middle, -62), -MathF.PI * 0.5f)
            ],
            Spots = new Dictionary<string, Vector3>
            {
                ["chandler"] = new(-1.8f, low, -35.4f),
                ["stairs"] = new(16, low, -36),
                ["middle"] = new(0, middle, -62),
                ["shop"] = new(0, high, -91),
                ["tools"] = new(0, high + 1.02f, -104.6f),
                ["corner"] = new(22, 3.42f, -82),
                ["west"] = new(-18, low, -14),
                ["ledge"] = new(-16, middle, -64)
            },
            Arrival = new Vector3(0, low, 7),
            ArrivalYaw = MathF.PI
        };

    private IEnumerable<Deck> Walks()
    {
        foreach ((Vector3 from, Vector3 to, float width, DeckKind kind) in new[]
        {
            (new Vector3(0, low, 12), new Vector3(0, low, -14), 2.8f, DeckKind.Boards),
            (new(0, low, -14), new(-18, low, -14), 2.6f, DeckKind.Boards),
            (new(-18, low, -14), new(-34, low, -14), 2.6f, DeckKind.Boards),
            (new(0, low, -14), new(0, low, -34), 2.8f, DeckKind.Boards),
            (new(0, low, -34), new(0, low, -56), 2.6f, DeckKind.Boards),
            (new(0, low, -34), new(16, low, -34), 2.6f, DeckKind.Boards),
            (new(16, low, -34), new(34, low, -34), 2.6f, DeckKind.Boards),
            (new(16, low, -36), new(16, middle, -47), 2.6f, DeckKind.Steps),
            (new(16, middle, -49), new(6, middle, -58), 2.6f, DeckKind.Boards),
            (new(-6, middle, -63), new(-16, middle, -64), 2.6f, DeckKind.Boards),
            (new(-16, middle, -66), new(-16, high, -78), 2.6f, DeckKind.Steps),
            (new(-16, high, -80), new(-8, high, -87), 2.6f, DeckKind.Boards),
            (new(7, middle, -64), new(21.5f, middle, -69), 2.2f, DeckKind.Boards),
            (new(22, middle, -70), new(22, 3.4f, -78.5f), 2.2f, DeckKind.Loose),
            (new(22, 3.4f, -82), new(22, 3.4f, -88), 2.4f, DeckKind.Loose)
        })
        {
            yield return new Deck(from, to, width, kind) { HasLeftRail = kind == DeckKind.Boards && from.Y > 4 && width > 2.3f };
        }
    }

    private IEnumerable<Deck> Platforms()
    {
        foreach ((float x, float y, float z, float half) in new[] { (0f, low, -14f, 2.6f), (-18, low, -14, 2.2f), (0, low, -34, 3.2f), (16, low, -34, 2.4f), (16, middle, -48.6f, 2.4f), (0, middle, -62, 7.6f), (-16, middle, -64.4f, 2.4f), (-16, high, -79.4f, 2.4f), (0, high, -91.5f, 9.6f), (22, middle, -69.4f, 2), (22, 3.4f, -81, 2.6f) })
        {
            Vector3 way = new(0, 0, half);
            Vector3 place = new(x, y + 0.01f, z);
            yield return new Deck(place + way, place - way, half * 2);
        }

        yield return new Deck(new Vector3(0, high + 0.01f, -100.6f), new Vector3(0, high + 0.01f, -109.4f), 12);
    }

    // Houses that still stand the right way up, beside the walks and on the stilts they always had.
    private IEnumerable<Building> Houses()
    {
        int seed = 80;

        foreach ((float x, float y, float z, float yaw, float halfX, float halfZ, int floors, int roof) in new[]
        {
            (-6.4f, low, -5f, 1.62f, 3.4f, 2.5f, 1, 0), (6.6f, low, -21, -1.52f, 3.6f, 2.6f, 1, 3), (-7, low, -24.5f, 1.5f, 3.4f, 2.6f, 2, 5), (-23.6f, low, -19.4f, 0, 3.6f, 2.6f, 1, 1), (9, low, -40, -3.1f, 3, 2.5f, 1, 2),
            (22.6f, middle, -52.6f, -1.6f, 3.2f, 2.6f, 1, 4), (-11, middle, -55, 1.2f, 3.2f, 2.5f, 1, 0), (-22.4f, high, -84, 1.3f, 3.2f, 2.5f, 1, 3), (14.4f, high, -97, -1.6f, 3.4f, 2.6f, 1, 1)
        })
        {
            yield return new Building { Use = HouseUse.Home, Place = new Vector3(x, y + 0.02f, z), Yaw = yaw, Half = new Vector2(halfX, halfZ), Floors = floors, Storey = 2.8f, Pitch = 2.3f, Roof = roof, Walls = WallKind.Boards, IsOnStilts = true, Number = 0, Seed = seed++ };
        }

        yield return new Building { Use = HouseUse.Chandlery, Place = new Vector3(0, high + 0.03f, -105), Yaw = 0, Half = new Vector2(5, 3.4f), Front = 1, Storey = 3, Pitch = 2.8f, Roof = 6, Walls = WallKind.Boards, IsHollow = true, IsOnStilts = true, Seed = 79 };
    }

    // The rest of the Planks, folded up into the mist around them: houses on their sides, over each other and upside down.
    private IEnumerable<Building> Tilted()
    {
        Random random = new(11);

        for (int index = 0; index < 34; index++)
        {
            float turn = index * 2.4f;
            float far = 34 + (random.NextSingle() * 34);
            Vector3 place = new((MathF.Sin(turn) * far) + ((random.NextSingle() - 0.5f) * 8), -4 + (random.NextSingle() * 46), -50 + (MathF.Cos(turn) * far * 1.5f));
            yield return new Building
            {
                Use = HouseUse.Home,
                Place = place,
                Yaw = random.NextSingle() * MathF.Tau,
                Half = new Vector2(3 + random.NextSingle(), 2.4f + (random.NextSingle() * 0.5f)),
                Floors = random.Next(1, 3),
                Pitch = 2.3f,
                Roof = random.Next(7),
                Walls = WallKind.Boards,
                IsOnStilts = true,
                IsDistant = true,
                Lean = new Vector2((random.NextSingle() - 0.5f) * 4.6f, (random.NextSingle() - 0.5f) * 4.6f),
                Seed = 100 + index
            };
        }
    }

    private IEnumerable<Fixture> Lamps()
    {
        foreach (Vector3 place in new Vector3[] { new(2, low, -12), new(-2, low, -32), new(18, low, -32.4f), new(18, middle, -50.4f), new(-6.8f, middle, -55.2f), new(6.8f, middle, -68.6f), new(-18, high, -81), new(-8.8f, high, -83.4f), new(8.8f, high, -83.4f), new(8.8f, high, -99.6f), new(23.6f, 3.4f, -79) })
        {
            yield return new Fixture(FixtureKind.Lamp, place + new Vector3(0, 0.02f, 0));
        }

        foreach ((Vector3 place, float yaw) in new (Vector3, float)[] { (new(-3.6f, middle, -57.4f), 0.4f), (new(5.8f, middle, -58), 1.1f), (new(-7.4f, high, -96), 0.2f), (new(7, high, -86), 0.9f) })
        {
            yield return new Fixture(FixtureKind.Crate, place + new Vector3(0, 0.02f, 0), yaw);
        }

        yield return new Fixture(FixtureKind.Barrel, new Vector3(-4.6f, middle + 0.02f, -56.6f));
        yield return new Fixture(FixtureKind.Clutter, new Vector3(20.6f, 3.42f, -82.6f), 0.3f, 1, 0);
        yield return new Fixture(FixtureKind.Nets, new Vector3(-19.4f, low + 0.02f, -15.6f), 0.1f);
    }

    private IEnumerable<Fixture> Shop()
    {
        yield return new Fixture(FixtureKind.Counter, new Vector3(0, high + 0.05f, -104.6f), 0, 1, 2);
        yield return new Fixture(FixtureKind.Shelf, new Vector3(0, high + 1.5f, -108), 0, 2.4f, 3);
        yield return new Fixture(FixtureKind.Clutter, new Vector3(3.6f, high + 0.05f, -103), 0.4f, 1, 0);
        yield return new Fixture(FixtureKind.Barrel, new Vector3(-3.8f, high + 0.05f, -103.4f));
    }
}
