namespace Markwardt.LingeringSky;

/// <summary>Knows where everything of the story is in Lullmere, by the plan of the town.</summary>
/// <param name="plan">The plan.</param>
/// <param name="ground">The ground.</param>
internal sealed class TownGuide(ScenePlan plan, Ground ground)
{
    private readonly float haltYaw = -0.224f;
    private readonly float seatEdge = 0.23f;
    private readonly float shelfTop = 0.002f;

    /// <summary>In front of the lodging where the heroes live, on the Crook.</summary>
    public Vector3 Home => House(HouseUse.Lodging).Doorstep(1.6f);

    /// <summary>Which way one looks coming out of there.</summary>
    public float HomeYaw => House(HouseUse.Lodging).FacingYaw;

    /// <summary>Beside the counter of the bakery.</summary>
    public Vector3 Bakery => House(HouseUse.Bakery) is { } house ? house.At(-0.6f, 0, -house.Front * 1.2f) : default;

    /// <summary>Behind the counter of the post.</summary>
    public Vector3 Post => House(HouseUse.Post) is { } house ? house.At(0, 0, -house.Front * 1.7f) : default;

    /// <summary>In the wash house, by the troughs.</summary>
    public Vector3 WashHouse => House(HouseUse.WashHouse) is { } house ? house.At(-0.3f, 0, house.Front * 0.5f) : default;

    /// <summary>By the nets on the quay.</summary>
    public Vector3 Nets => On(32.3f, 11.6f);

    /// <summary>In front of the windmill.</summary>
    public Vector3 Mill => Of(FixtureKind.Windmill).At(1.7f, 0, 5.6f);

    /// <summary>At the head of the ferry slip.</summary>
    public Vector3 Slip => On(37, 15.4f);

    /// <summary>At the foot of the ferry slip, where the raft lies.</summary>
    public Vector3 SlipEnd => new(42.4f, 0.75f, 25.4f);

    /// <summary>The middle of the raft.</summary>
    public Fixture Raft => Of(FixtureKind.Raft);

    /// <summary>Where punts lie beside the slip.</summary>
    public IReadOnlyList<Vector3> Punts => [new(43.2f, 0, 20.4f), new(37.4f, 0, 23.8f), new(39.8f, 0, 28)];

    /// <summary>In front of the chandlery, at the end of the Planks.</summary>
    public Vector3 Chandlery => House(HouseUse.Chandlery).Doorstep(0.8f, 1.6f);

    /// <summary>The stage below the chandlery, where a punt can land.</summary>
    public Vector3 Stage => new(-31.6f, 0.75f, 82);

    /// <summary>The posts with floats on them at the end of the Planks, the first three for a hero alone.</summary>
    public IReadOnlyList<Vector3> Floats => [new(-45, 3.6f, 71.05f), new(-41, 3.6f, 72.5f), new(-36.6f, 3.62f, 69.8f), new(-42.6f, 3.6f, 70.75f), new(-46.8f, 3.6f, 73.4f)];

    /// <summary>Where the loose boards to the hulk begin.</summary>
    public Vector3 Boards => On(-145.4f, 12.8f);

    /// <summary>Where reeds have grown over the boards, the first five for a hero alone.</summary>
    public IReadOnlyList<Vector3> Reeds => [new(-147.2f, 0.95f, 18), new(-147.7f, 0.72f, 25), new(-145.6f, 0.7f, 30.8f), new(-144, 0.7f, 36.6f), new(-145.8f, 0.72f, 41.2f), new(-147.4f, 0.85f, 21.4f), new(-144.4f, 0.7f, 33.6f)];

    /// <summary>The pegs that have come up between the boards, the first three for a hero alone.</summary>
    public IReadOnlyList<Vector3> Pegs => [new(-146.4f, 0.74f, 28.6f), new(-144.4f, 0.72f, 37.9f), new(-147, 0.74f, 44.6f), new(-147.9f, 0.86f, 23), new(-145, 0.72f, 32.4f)];

    /// <summary>The hulk.</summary>
    public Fixture Hulk => Of(FixtureKind.Hulk);

    /// <summary>The place of the box on its shelf.</summary>
    public Vector3 Box => plan.Fixtures.First(fixture => fixture is { Kind: FixtureKind.Shelf, Variant: 4 }).At(0, shelfTop, 0.09f);

    /// <summary>The middle of the shelf in the hulk.</summary>
    public Vector3 Keepsakes => plan.Fixtures.First(fixture => fixture is { Kind: FixtureKind.Shelf, Variant: 5 }).At(0, shelfTop, 0.1f);

    /// <summary>Before the shelf with the box.</summary>
    public Vector3 BoxFront => House(HouseUse.WaitingRoom).At(-4.4f, 0, 1.5f);

    /// <summary>The waiting room.</summary>
    public Building WaitingRoom => House(HouseUse.WaitingRoom);

    /// <summary>The middle of the platform.</summary>
    public Vector3 Platform => Along(20, 0.4f);

    /// <summary>Which way one looks from the platform to the water.</summary>
    public float PlatformYaw => haltYaw + MathF.PI;

    /// <summary>The engine, beside the platform.</summary>
    public Fixture Engine => Of(FixtureKind.Engine);

    /// <summary>In the Crook, by the well.</summary>
    public Vector3 Crook => On(-37.4f, -25.6f);

    /// <summary>On the quay, where the fair ends.</summary>
    public Vector3 Landing => On(26.5f, 11.8f);

    /// <summary>The end of the Long Walk on the side of the town.</summary>
    public Vector3 WalkWest => new(47.6f, 1.9f, 12.8f);

    /// <summary>The middle of the Long Walk, where it widens.</summary>
    public Vector3 WalkMiddle => new(68.8f, 1.95f, 0.9f);

    /// <summary>The bench on the quay where the old couple sit by day.</summary>
    public Fixture LandingBench => Near(FixtureKind.Bench, 20.2f, 12);

    /// <summary>The bench on the Crook they take on the night of the fair.</summary>
    public Fixture FairBench => Near(FixtureKind.Bench, -36.9f, -34.3f);

    /// <summary>The bench on the Long Walk.</summary>
    public Fixture WalkBench => Near(FixtureKind.Bench, 68.3f, -3.1f);

    /// <summary>The stall at the Landing that Dot sells bread from.</summary>
    public Fixture BreadStall => Near(FixtureKind.Stall, 21.6f, 5.6f);

    /// <summary>The house whose door is missing on the second day.</summary>
    public Building DoorlessHouse => plan.Buildings[19];

    /// <summary>Finds a place along the platform.</summary>
    /// <param name="along">How far from its western end.</param>
    /// <param name="aside">How far toward the waiting room.</param>
    /// <returns>The place.</returns>
    public Vector3 Along(float along, float aside)
        => new Vector3(92.5f, 2.96f, -10) + (new Vector3(MathF.Cos(haltYaw), 0, -MathF.Sin(haltYaw)) * along) + (new Vector3(MathF.Sin(haltYaw), 0, MathF.Cos(haltYaw)) * aside);

    /// <summary>Finds a building.</summary>
    /// <param name="use">What it is used for.</param>
    /// <returns>The first of its use.</returns>
    public Building House(HouseUse use)
        => plan.Buildings.First(building => building.Use == use);

    /// <summary>Finds a house by the number beside its door.</summary>
    /// <param name="number">The number.</param>
    /// <returns>The house, or null when no house has it.</returns>
    public Building? House(int number)
        => plan.Buildings.FirstOrDefault(building => building.Number == number);

    /// <summary>Finds a fixture.</summary>
    /// <param name="kind">Its kind.</param>
    /// <returns>The first of its kind.</returns>
    public Fixture Of(FixtureKind kind)
        => plan.Fixtures.First(fixture => fixture.Kind == kind);

    /// <summary>Finds where somebody sits on a bench: on the floor before the front edge of its seat, facing as the bench does.</summary>
    /// <param name="bench">The bench.</param>
    /// <param name="along">How far from its middle toward its left end, as seen by whoever sits.</param>
    /// <returns>The place.</returns>
    public Vector3 SeatOn(Fixture bench, float along)
        => bench.At(along, 0, seatEdge);

    /// <summary>Finds the fixture of a kind that stands nearest to a place.</summary>
    /// <param name="kind">Its kind.</param>
    /// <param name="x">The place to the east.</param>
    /// <param name="z">The place to the south.</param>
    /// <returns>The nearest one.</returns>
    public Fixture Near(FixtureKind kind, float x, float z)
        => plan.Fixtures.Where(fixture => fixture.Kind == kind).MinBy(fixture => new Vector2(fixture.Place.X - x, fixture.Place.Z - z).LengthSquared()) ?? throw new InvalidOperationException($"There is no {kind}.");

    /// <summary>Finds a place on the ground, under any roof there is.</summary>
    /// <param name="x">Its place to the east.</param>
    /// <param name="z">Its place to the south.</param>
    /// <returns>The place on the land.</returns>
    public Vector3 On(float x, float z)
        => ground.Settle(new Vector3(x, (plan.Terrain?.Height(x, z) ?? 0) + 0.3f, z));

    /// <summary>Finds a place on the walks over the water, below the eaves of the houses there, or on a low bridge.</summary>
    /// <param name="x">Its place to the east.</param>
    /// <param name="z">Its place to the south.</param>
    /// <returns>The place on the boards.</returns>
    public Vector3 OnPlanks(float x, float z)
        => ground.Settle(new Vector3(x, 5, z));

    /// <summary>Finds the way from one place to look at another.</summary>
    /// <param name="from">Where one stands.</param>
    /// <param name="to">What one looks at.</param>
    /// <returns>The yaw.</returns>
    public float Look(Vector3 from, Vector3 to)
        => Heading.Of(to - from);
}
