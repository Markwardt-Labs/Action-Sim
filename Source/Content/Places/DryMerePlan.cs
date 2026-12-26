namespace Markwardt.ActionSim;

/// <summary>The mere without its water, which hangs overhead in slow globes: a way on foot across the bed, past the hulk to the winter boathouse.</summary>
internal sealed class DryMerePlan
{
    private readonly LandShaper land = new(new Vector2(-52, -150), new Vector2(104, 180), 1);
    private readonly Outline way = new([new(0, 24), new(2, 4), new(-4, -14), new(5, -34), new(8, -46), new(-2, -62), new(2, -80), new(-1, -98), new(0, -112), new(0, -130)], false);

    /// <summary>Draws the plan.</summary>
    /// <returns>The place with everything in it.</returns>
    public ScenePlan Draw()
    {
        Shape();
        Terrain terrain = land.Finish();
        Fixture hulk = new(FixtureKind.Hulk, On(terrain, -15, -63), 1.2f);
        Vector3 deck = hulk.At(3.4f, 1.5f, -2.7f);
        Vector3 foot = On(terrain, -4.6f, -60);
        Building boathouse = new() { Use = HouseUse.Boathouse, Place = On(terrain, 0, -122) + new Vector3(0, 0.1f, 0), Yaw = 0, Half = new Vector2(8, 5), Front = 1, Storey = 4.2f, Pitch = 3.6f, Roof = 5, Walls = WallKind.Boards, IsHollow = true, IsOpenFronted = true, Seed = 160 };
        return new ScenePlan
        {
            Id = SceneId.DryMere,
            Name = "The mere",
            Terrain = terrain,
            Bounds = new Rect2(-46, -140, 92, 166),
            Buildings = [boathouse],
            Decks = [new Deck(foot + new Vector3(0, 0.02f, 0), deck, 1.6f, DeckKind.Loose) { Depth = 0.14f }, new Deck(deck, hulk.At(2.3f, 1.5f, -2.7f), 1.7f, DeckKind.Loose) { Depth = 0.12f }],
            Fixtures = [hulk, .. Aboard(hulk), .. Wrecks(terrain), .. Stands(terrain), .. Globes(terrain), .. Inside(boathouse)],
            Fences = [new("Shallows", new Vector2(-3, -14), new Vector2(13, 10), 0), new("Deep", new Vector2(2, -84), new Vector2(13, 9), 0), new("Lair", new Vector2(0, -106), new Vector2(14, 11), 0)],
            Spots = new Dictionary<string, Vector3>
            {
                ["shallows"] = On(terrain, -3, -13),
                ["maud"] = On(terrain, 11.4f, -40),
                ["hulk"] = hulk.At(-0.4f, 1.52f, -5.4f),
                ["shelf"] = hulk.At(0, 2.8f, -8.8f),
                ["deep"] = On(terrain, 2, -82),
                ["lair"] = On(terrain, 0, -104),
                ["glass"] = boathouse.At(0, 0.95f, -3),
                ["corner"] = On(terrain, -27, -92),
                ["wreck"] = On(terrain, 24, -22)
            },
            Arrival = On(terrain, 1, 12),
            ArrivalYaw = MathF.PI + 0.1f
        };
    }

    // A long basin with rippled sand on its floor, a deeper channel along the way and banks no one gets up.
    private void Shape()
    {
        land.Shape((place, _) =>
        {
            float side = MathF.Max(MathF.Abs(place.X) - 26 + (MathF.Sin(place.Y * 0.09f) * 4), 0);
            float end = MathF.Max(MathF.Max(place.Y - 16, -130 - place.Y), 0);
            float bank = MathF.Max(side, end) / 9;
            float ripple = (MathF.Sin((place.X * 0.9f) + (MathF.Sin(place.Y * 0.31f) * 1.6f)) * 0.05f) + (MathF.Sin((place.Y * 0.23f) + (place.X * 0.11f)) * 0.35f) + (MathF.Sin(place.X * 0.17f) * 0.3f);
            return ripple + (MathF.Pow(MathF.Min(bank, 2.2f), 1.6f) * 4.2f);
        });
        land.Smooth(2);
        land.Grade(way, 3.4f, 5, 9);
        land.Level(new Vector2(0, -106), new Vector2(13, 10), 0, 0, 4);
        land.Level(new Vector2(0, -122), new Vector2(8.4f, 5.4f), 0, 0, 3);
        land.Level(new Vector2(-15, -63), new Vector2(4, 9), 1.2f, 0, 4);
        land.Pave(Surface.Wet, (place, _) => way.Nearest(place).Distance < 2.4f + MathF.Sin(place.Y * 0.4f));
        land.Pave(Surface.Sand, (place, height) => height < 1.6f && way.Nearest(place).Distance >= 2.4f + MathF.Sin(place.Y * 0.4f));
    }

    private Vector3 On(Terrain terrain, float x, float z)
        => new(x, terrain.Height(x, z), z);

    private IEnumerable<Fixture> Aboard(Fixture hulk)
    {
        yield return new Fixture(FixtureKind.Shelf, hulk.At(0, 2.75f, -8.9f), hulk.Yaw, 1.6f, 1);
        yield return new Fixture(FixtureKind.Table, hulk.At(-1.6f, 1.5f, -6.6f), hulk.Yaw + 0.5f);
        yield return new Fixture(FixtureKind.Clutter, hulk.At(2.3f, 1.5f, -8.2f), hulk.Yaw, 1, 2);
    }

    private IEnumerable<Fixture> Wrecks(Terrain terrain)
    {
        foreach ((float x, float z, float yaw) in new[] { (13f, 2f, 0.7f), (-17, -8, 2.2f), (20, -24, 1.1f), (-22, -36, 0.3f), (18, -58, 2.6f), (22, -78, 0.9f), (-23, -90, 1.7f), (17, -98, 2.9f) })
        {
            yield return new Fixture(FixtureKind.Wreck, On(terrain, x, z), yaw);
        }

        yield return new Fixture(FixtureKind.Boat, On(terrain, 13.4f, -41), 0.5f);
        yield return new Fixture(FixtureKind.Barrel, On(terrain, 9.6f, -43));

        foreach ((float x, float z, float size) in new[] { (-10f, -26f, 1.3f), (15, -12, 0.9f), (-8, -46, 0.8f), (11, -70, 1.4f), (-12, -84, 1), (-9.6f, -117, 1.2f), (11, -115, 1) })
        {
            yield return new Fixture(FixtureKind.Boulder, On(terrain, x, z), x, size);
        }

        // The posts of the walks stand in the dry bed, with nothing on them.
        for (int index = 0; index < 14; index++)
        {
            yield return new Fixture(FixtureKind.Post, On(terrain, -20 + (index * 3.1f), -52 + (MathF.Sin(index * 0.7f) * 2)), 0, 1.6f);
        }
    }

    private IEnumerable<Fixture> Stands(Terrain terrain)
    {
        Random random = new(5);

        for (float z = 16; z > -100; z -= 2.6f)
        {
            foreach (int side in new[] { -1, 1 })
            {
                for (int row = 0; row < 3; row++)
                {
                    float edge = 13.4f + (MathF.Sin((z * 0.13f) + side) * 3.4f) + (row * 2.9f) + (random.NextSingle() * 1.6f);
                    Vector2 middle = way.At(way.Nearest(new Vector2(0, z)).Along).Place;
                    Vector2 place = new(middle.X + (side * edge), z + (random.NextSingle() * 1.8f));
                    bool isOpen = place.DistanceTo(new Vector2(-15, -63)) < 12.5f || place.DistanceTo(new Vector2(12, -41)) < 6.5f || place.DistanceTo(new Vector2(-27, -92)) < 4 || place.DistanceTo(new Vector2(24, -22)) < 3.6f || z < -74;

                    if (!isOpen && random.NextSingle() < 0.86f && MathF.Abs(place.X) < 32)
                    {
                        yield return new Fixture(FixtureKind.Reeds, On(terrain, place.X, place.Y), random.NextSingle() * MathF.Tau, 0.9f + (random.NextSingle() * 0.5f), random.Next(3));
                    }
                }
            }
        }
    }

    private IEnumerable<Fixture> Globes(Terrain terrain)
    {
        Random random = new(23);

        for (int index = 0; index < 46; index++)
        {
            float x = (random.NextSingle() - 0.5f) * 84;
            float z = 20 - (random.NextSingle() * 150);
            float size = 0.5f + (MathF.Pow(random.NextSingle(), 2.4f) * 5.6f);
            yield return new Fixture(FixtureKind.Globe, On(terrain, x, z) with { Y = 6.5f + size + (random.NextSingle() * 17) }, random.NextSingle() * MathF.Tau, size, index % 5);
        }
    }

    private IEnumerable<Fixture> Inside(Building house)
    {
        yield return new Fixture(FixtureKind.Workbench, house.At(0, 0, -3), 0);
        yield return new Fixture(FixtureKind.Boat, house.At(-4.8f, 0, -1.2f), 0);
        yield return new Fixture(FixtureKind.Clutter, house.At(5.6f, 0, -3.2f), 0.4f, 1, 0);
        yield return new Fixture(FixtureKind.Barrel, house.At(4.2f, 0, -3.6f));
    }
}
