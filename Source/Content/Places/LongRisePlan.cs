namespace Markwardt.LingeringSky;

/// <summary>The Rise after the theft: a lane that climbs for longer than there is hill, and pieces of the town drifting apart above it.</summary>
internal sealed class LongRisePlan
{
    /// <summary>Draws the plan.</summary>
    /// <returns>The place with everything in it.</returns>
    public ScenePlan Draw()
        => new()
        {
            Id = SceneId.LongRise,
            Name = "The Rise",
            Bounds = new Rect2(-46, -146, 92, 170),
            Sink = -9,
            Buildings = [.. Beside(), .. Adrift()],
            Decks = [.. Lane()],
            Fixtures = [.. Things(), .. Drifting()],
            Trees = [.. Trees()],
            Fences = [new("Wall", new Vector2(8, -57), new Vector2(8, 7), 0), new("Mill", new Vector2(0, -115), new Vector2(11.5f, 10), 0)],
            Folds = [new("lane", new Vector3(5.4f, 6, -40), 3, new Vector3(0, 0.1f, 5), MathF.PI)],
            Spots = new Dictionary<string, Vector3>
            {
                ["dot"] = new(1.6f, 3.05f, -18.4f),
                ["bend"] = new(5.4f, 6, -38),
                ["wall"] = new(8, 6.6f, -56),
                ["steps"] = new(-6, 9.1f, -76),
                ["mill"] = new(0, 14, -113),
                ["key"] = new(0, 15, -128),
                ["corner"] = new(-17.6f, 10.6f, -73),
                ["ledge"] = new(16, 5.4f, -45)
            },
            Arrival = new Vector3(0, 0.1f, 6),
            ArrivalYaw = MathF.PI
        };

    private IEnumerable<Deck> Lane()
    {
        // From piece to piece there is never more than a jump, and never less than a doubt.
        foreach ((Vector3 from, Vector3 to, float width) in new[]
        {
            (new Vector3(0, 0, 14), new Vector3(0, 0.4f, -2), 5.4f), (new(0, 0.4f, -2), new(1, 3, -18), 5.2f), (new(1, 3, -18), new(5.4f, 6, -38), 5), (new(5.4f, 6, -38), new(6, 6, -45), 5.4f),
            (new(8, 6.6f, -48.6f), new(8, 6.6f, -65), 17), (new(3.6f, 7.7f, -67.2f), new(1.6f, 7.7f, -72.8f), 5), (new(-3.2f, 8.8f, -73), new(-8, 9.1f, -78), 5.2f), (new(-9, 10, -80), new(-7, 12.4f, -93), 5),
            (new(-5.8f, 13.1f, -95.2f), new(-1, 14, -103.4f), 5.4f), (new(0, 14, -102.6f), new(0, 14, -136), 25), (new(-12.2f, 9.9f, -73.4f), new(-20, 10.4f, -73.4f), 4.4f), (new(14, 5.4f, -45), new(18, 5.4f, -45), 4)
        })
        {
            yield return new Deck(from, to, width, DeckKind.Torn) { Depth = 1.2f };
        }
    }

    private IEnumerable<Building> Beside()
    {
        int seed = 200;

        foreach ((float x, float y, float z, float yaw, float halfX, float halfZ, int floors, int roof) in new[] { (-6.6f, 0.1f, 4f, 1.57f, 4f, 2.7f, 1, 2), (6.8f, 0.4f, -4, -1.57f, 3.6f, 2.6f, 2, 0), (-5.8f, 2.4f, -19, 1.7f, 3.8f, 2.6f, 1, 4) })
        {
            yield return new Building { Use = HouseUse.Home, Place = new Vector3(x, y, z), Yaw = yaw, Half = new Vector2(halfX, halfZ), Floors = floors, Storey = 2.8f, Pitch = 2.5f, Roof = roof, Walls = floors == 2 ? WallKind.Timber : WallKind.Stone, Number = 6, Seed = seed++ };
        }
    }

    // Every house here bears the same number as the last one.
    private IEnumerable<Building> Adrift()
    {
        Random random = new(31);

        for (int index = 0; index < 26; index++)
        {
            float turn = index * 2.13f;
            float far = 30 + (random.NextSingle() * 44);
            yield return new Building
            {
                Use = HouseUse.Home,
                Place = new Vector3(MathF.Sin(turn) * far, -12 + (random.NextSingle() * 50), -60 + (MathF.Cos(turn) * far * 1.6f)),
                Yaw = random.NextSingle() * MathF.Tau,
                Half = new Vector2(3.4f + random.NextSingle(), 2.5f + (random.NextSingle() * 0.6f)),
                Floors = random.Next(1, 3),
                Pitch = 2.5f,
                Roof = random.Next(7),
                Walls = (WallKind)random.Next(2),
                Number = 6,
                IsDistant = true,
                Lean = new Vector2((random.NextSingle() - 0.5f) * 1.5f, (random.NextSingle() - 0.5f) * 1.5f),
                Seed = 230 + index
            };
        }
    }

    private IEnumerable<Fixture> Things()
    {
        yield return new Fixture(FixtureKind.Lamp, new Vector3(2.4f, 0.1f, 8));
        yield return new Fixture(FixtureKind.Lamp, new Vector3(-1.4f, 1.9f, -11));
        yield return new Fixture(FixtureKind.Lamp, new Vector3(3, 6, -40.6f));
        yield return new Fixture(FixtureKind.Lamp, new Vector3(0.6f, 6.6f, -50));
        yield return new Fixture(FixtureKind.Lamp, new Vector3(-9.6f, 14, -105.6f));
        yield return new Fixture(FixtureKind.Lamp, new Vector3(9.6f, 14, -105.6f));
        yield return new Fixture(FixtureKind.Sign, new Vector3(2.2f, 0.4f, -1), 0, 1, 2);
        yield return new Fixture(FixtureKind.Boulder, new Vector3(14.6f, 6.6f, -63), 0.4f, 1);
        yield return new Fixture(FixtureKind.Cart, new Vector3(1.6f, 6.6f, -62.4f), 0.7f);
        yield return new Fixture(FixtureKind.Wood, new Vector3(13.6f, 6.6f, -50.4f), 0.2f);
        yield return new Fixture(FixtureKind.Bench, new Vector3(-10, 14, -119), 1.57f);
        yield return new Fixture(FixtureKind.Windmill, new Vector3(0, 14, -129), 0);
        yield return new Fixture(FixtureKind.Gears, new Vector3(0, 14, -129), 0);
        yield return new Fixture(FixtureKind.Clutter, new Vector3(-18.6f, 10.4f, -74.4f), 0.2f, 1, 1);
    }

    private IEnumerable<Fixture> Drifting()
    {
        Random random = new(43);

        foreach ((float x, float y, float z, float yaw) in new[] { (-16f, 17f, -112f, 0.4f), (17, 22, -120, 1.9f), (-12, 27, -136, 2.8f), (21, 12, -92, 1.1f) })
        {
            yield return new Fixture(FixtureKind.Sail, new Vector3(x, y, z), yaw, 1) { IsDistant = true, Lean = new Vector2(0.5f, yaw - 1) };
        }

        for (int index = 0; index < 40; index++)
        {
            float turn = index * 1.37f;
            float far = 13 + (random.NextSingle() * 40);
            FixtureKind kind = (index % 5) switch { 0 => FixtureKind.Lamp, 1 => FixtureKind.Boulder, 2 => FixtureKind.Bench, 3 => FixtureKind.Wood, _ => FixtureKind.Barrel };
            yield return new Fixture(kind, new Vector3(MathF.Sin(turn) * far, -8 + (random.NextSingle() * 34), -58 + (MathF.Cos(turn) * far * 1.7f)), random.NextSingle() * MathF.Tau, 0.8f + random.NextSingle())
            {
                IsDistant = true,
                Lean = new Vector2((random.NextSingle() - 0.5f) * 3, (random.NextSingle() - 0.5f) * 3)
            };
        }
    }

    private IEnumerable<TreePlan> Trees()
    {
        int seed = 300;

        foreach ((float x, float y, float z, float size, int tint) in new[] { (-2f, 0.1f, 11f, 1.9f, 1), (15.2f, 6.6f, -53, 2.1f, 3), (0.8f, 6.6f, -54.6f, 1.7f, 0), (-18.6f, 10.4f, -72.4f, 1.6f, 2), (10.6f, 14, -124, 2.4f, 1), (-10.6f, 14, -126, 2.6f, 3), (16.8f, 5.4f, -46, 1.4f, 4) })
        {
            yield return new TreePlan(new Vector3(x, y, z), size, tint, seed++);
        }
    }
}
