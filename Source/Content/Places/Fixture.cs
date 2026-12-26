namespace Markwardt.ActionSim;

/// <summary>Something that stands about in a place.</summary>
/// <param name="Kind">What it is.</param>
/// <param name="Place">Where it stands.</param>
/// <param name="Yaw">Which way it is turned: its front looks along its own Z.</param>
/// <param name="Size">A factor on its size, or its length where the kind says so.</param>
/// <param name="Variant">A number that tells one of its kind from another.</param>
internal sealed record Fixture(FixtureKind Kind, Vector3 Place, float Yaw = 0, float Size = 1, int Variant = 0)
{
    /// <summary>How far it leans, in radians, once it has come loose from the ground.</summary>
    public Vector2 Lean { get; init; }

    /// <summary>Whether it is only seen.</summary>
    public bool IsDistant { get; init; }

    /// <summary>Gets the place in the world of a point in its own X, Y and Z.</summary>
    /// <param name="x">To its left.</param>
    /// <param name="y">Above its foot.</param>
    /// <param name="z">In front of it.</param>
    /// <returns>The place.</returns>
    public Vector3 At(float x, float y, float z)
        => Place + new Vector3((x * MathF.Cos(Yaw)) + (z * MathF.Sin(Yaw)), y, (z * MathF.Cos(Yaw)) - (x * MathF.Sin(Yaw)));

    /// <summary>Gets everything about it that stands in the way.</summary>
    /// <returns>The solids.</returns>
    public IEnumerable<Solid> Solids()
        => IsDistant ? [] : Kind switch
        {
            FixtureKind.Well => [Drum(0, 0, 1.15f, -1, 0.85f)],
            FixtureKind.Bench => [Box(0, 0, 0.9f, 0.24f, 0, 0.45f, Surface.Wood)],
            FixtureKind.Lamp => [Drum(0, 0, 0.14f, -1, 3.2f) with { IsLow = true }],
            FixtureKind.Post => [Drum(0, 0, 0.13f, -3, 0.9f) with { IsLow = true, Surface = Surface.Wood }],
            FixtureKind.Crate => [Box(0, 0, 0.45f * Size, 0.45f * Size, 0, 0.9f * Size, Surface.Wood)],
            FixtureKind.Stack => [Box(0, 0, 0.55f, 0.55f, 0, 1.7f, Surface.Wood), Box(1.1f, 0.1f, 0.5f, 0.5f, 0, 0.9f, Surface.Wood)],
            FixtureKind.Barrel => [Drum(0, 0, 0.38f, 0, 0.95f) with { Surface = Surface.Wood }],
            FixtureKind.Cart => [Box(0, 0, 0.6f, 1, 0, 0.75f, Surface.Wood)],
            FixtureKind.Hull => [Box(0, 0, 0.75f, 2, 0, 0.75f, Surface.Wood)],
            FixtureKind.Nets => [Box(0, 0, 1.5f, 0.12f, 0, 1.7f, Surface.Wood) with { IsLow = true }],
            FixtureKind.Washing => [Drum(-Size * 0.5f, 0, 0.09f, 0, 2.1f) with { IsLow = true }, Drum(Size * 0.5f, 0, 0.09f, 0, 2.1f) with { IsLow = true }],
            FixtureKind.Board => [Box(0, 0, 0.95f, 0.12f, 0, 2.1f, Surface.Wood)],
            FixtureKind.Sign => [Drum(0, 0, 0.12f, 0, 2.2f) with { IsLow = true }],
            FixtureKind.Wood => [Box(0, 0, 1.1f, 0.35f, 0, 1, Surface.Wood)],
            FixtureKind.Trough => [Box(0, 0, 0.9f, 0.35f, 0, 0.6f, Surface.Stone)],
            FixtureKind.Raft => [Box(0, 0, 1.75f, 2.7f, -0.5f, 0, Surface.Wood)],
            FixtureKind.Bollard => [Drum(0, 0, 0.2f, 0, 0.6f)],
            FixtureKind.Stall => [Box(0, 0.25f, 1.3f, 0.45f, 0, 0.95f, Surface.Wood)],
            FixtureKind.Bed => [Box(0, 0, 3.6f * Size, 0.95f * Size, -0.4f, 0.22f, Surface.Grass)],
            FixtureKind.Windmill => Tower(),
            FixtureKind.Hulk => Wreckage(),
            FixtureKind.Engine => [Box(0, 0, 1.35f, 4.6f, -0.2f, 1.1f, Surface.Wood), Box(0, 1.3f, 0.95f, 3.1f, 1.1f, 2.9f, Surface.Stone), Box(0, -4.5f, 1.35f, 0.1f, 1.1f, 3.7f, Surface.Wood), Box(0, -3.1f, 1.45f, 1.7f, 3.5f, 3.75f, Surface.Wood)],
            FixtureKind.Car => [Box(0, 0.2f, 1.4f, 4.9f, -0.2f, 3.5f, Surface.Wood)],
            FixtureKind.WaterTower => [.. new[] { -1, 1 }.SelectMany(x => new[] { -1, 1 }.Select(z => Box(x * 1.7f, z * 1.7f, 0.16f, 0.16f, 0, 4.2f, Surface.Wood))), Drum(0, 0, 2.6f, 4.2f, 7.4f) with { Surface = Surface.Wood }],
            FixtureKind.Clock => [Drum(0, 0, 0.12f, 0, 3) with { IsLow = true }],
            FixtureKind.Workbench => [Box(0, 0, 1.1f, 0.4f, 0, 0.9f, Surface.Wood)],
            FixtureKind.Counter => [Box(0, 0, 1.5f * Size, 0.35f, 0, 1, Surface.Wood)],
            FixtureKind.Oven => [Box(0, 0, 1.3f, 0.7f, 0, 1.9f, Surface.Stone)],
            FixtureKind.Cot => [Box(0, 0, 0.5f, 1.05f, 0, 0.5f, Surface.Wood)],
            FixtureKind.Table => [Drum(0, 0, 0.55f, 0, 0.75f) with { Surface = Surface.Wood }],
            FixtureKind.Stove => [Box(0, 0, 0.35f, 0.35f, 0, 1.1f, Surface.Stone)],
            FixtureKind.Boat => [Box(0, 0, 0.8f, 2.6f, 0, 1.3f, Surface.Wood)],
            FixtureKind.Gears => [Drum(0, 0, 0.55f, 0, 5) with { Surface = Surface.Wood }],
            FixtureKind.Reeds => [Drum(0, 0, 0.9f * Size, -1, 2.2f) with { IsLow = true, Surface = Surface.Wet }],
            FixtureKind.Boulder => [Drum(0, 0, 0.8f * Size, -1, 0.75f * Size)],
            FixtureKind.SideStair => Flight(),
            FixtureKind.Plank => [Box(0, 0, 0.32f, Size * 0.5f, -0.14f, 0, Surface.Wood)],
            FixtureKind.Wreck => [Box(0, 0, 0.7f, 2.2f, -0.4f, 0.7f, Surface.Wood)],
            FixtureKind.Cabin => Seats(),
            _ => []
        };

    // The hulk lies along its own Z with its bow in front: a hull one can walk around, a deck to stand on, and a cabin at the stern that stands open.
    private IEnumerable<Solid> Wreckage()
        =>
        [
            Box(0, 0.8f, 3.1f, 6.4f, -2.5f, 1.5f, Surface.Wood),
            Box(0, 8.1f, 1.9f, 1.4f, -2.5f, 1.7f, Surface.Wood),
            Box(-3.05f, 0.8f, 0.12f, 6.4f, 1.5f, 2.2f, Surface.Wood) with { IsLow = true },
            Box(3.05f, 2.7f, 0.12f, 4.5f, 1.5f, 2.2f, Surface.Wood) with { IsLow = true },
            Box(3.05f, -4.6f, 0.12f, 1, 1.5f, 2.2f, Surface.Wood) with { IsLow = true },
            Box(0, -7.4f, 3.1f, 1.8f, -2.5f, 1.5f, Surface.Wood),
            Box(0, -9.1f, 3.1f, 0.12f, 1.5f, 4.1f, Surface.Wood),
            Box(-3, -7.4f, 0.12f, 1.8f, 1.5f, 4.1f, Surface.Wood),
            Box(3, -7.4f, 0.12f, 1.8f, 1.5f, 4.1f, Surface.Wood),
            Box(0, -7.2f, 3.2f, 2.1f, 4.1f, 4.35f, Surface.Wood),
            Drum(0, 3.2f, 0.24f, 1.5f, 8) with { Surface = Surface.Wood }
        ];

    // The mill is a round tower of twelve walls, of which the one in front is left out for the door.
    private IEnumerable<Solid> Tower()
    {
        float radius = 4;
        int sides = 12;

        for (int side = 0; side < sides; side++)
        {
            float angle = MathF.Tau * side / sides;
            Vector3 middle = At(MathF.Sin(angle) * radius, 0, MathF.Cos(angle) * radius);
            Solid wall = new() { Middle = new Vector2(middle.X, middle.Z), Half = new Vector2(1.12f, 0.2f), Yaw = Yaw + angle, Bottom = Place.Y - 2, Top = Place.Y + 11 };
            yield return side == 0 ? wall with { Bottom = Place.Y + 2.3f } : wall;
        }

        yield return Drum(0, 0, 4.1f, -2, 0) with { Surface = Surface.Wood };
        yield return Drum(0, 0, 4.1f, 5, 11.4f);
    }

    private IEnumerable<Solid> Flight()
    {
        Solid steps = Box(0, 0, Size * 0.5f, 0.5f, 0, 0, Surface.Wood);
        yield return steps with { Shape = SolidTop.Ramp, Peak = Variant * 0.1f, Bottom = Place.Y - 0.3f };
        yield return Box((Size * 0.5f) + 0.6f, 0, 0.6f, 0.5f, 0, Variant * 0.1f, Surface.Wood) with { Bottom = Place.Y + (Variant * 0.1f) - 0.3f };
    }

    private IEnumerable<Solid> Seats()
    {
        foreach (int side in new[] { -1, 1 })
        {
            foreach (float along in new[] { -5.2f, -3.4f, 3.4f, 5.2f })
            {
                yield return Box(side * 1.75f, along, 0.55f, 0.35f, 0, 0.5f, Surface.Wood);
            }
        }
    }

    private Solid Box(float x, float z, float halfX, float halfZ, float bottom, float top, Surface surface)
    {
        Vector3 middle = At(x, 0, z);
        return new Solid { Middle = new Vector2(middle.X, middle.Z), Half = new Vector2(halfX, halfZ), Yaw = Yaw, Bottom = Place.Y + bottom, Top = Place.Y + top, Surface = surface };
    }

    private Solid Drum(float x, float z, float radius, float bottom, float top)
        => Box(x, z, radius, radius, bottom, top, Surface.Stone) with { IsRound = true };
}
