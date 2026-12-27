namespace Markwardt.LingeringSky;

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

    /// <summary>Whether it stands in a room, where only somebody nearby sees it.</summary>
    public bool IsIndoors { get; init; }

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
            FixtureKind.Reeds => [Drum(0, 0, 0.9f * Size, -1, 6) with { IsLow = true, Surface = Surface.Wet }],
            FixtureKind.Boulder => [Drum(0, 0, 0.8f * Size, -1, 0.75f * Size)],
            FixtureKind.SideStair => Flight(),
            FixtureKind.Plank => [Box(0, 0, 0.32f, Size * 0.5f, -0.14f, 0, Surface.Wood)],
            FixtureKind.Wreck => [Box(0, 0, 0.7f, 2.2f, -0.4f, 0.7f, Surface.Wood)],
            FixtureKind.Cabin => Seats(),
            FixtureKind.Punt => [Box(0, 0, 0.68f, 1.9f, -0.2f, 0.5f, Surface.Wood)],
            FixtureKind.Creels => [Box(0, 0, 0.7f, 0.5f, 0, 0.75f, Surface.Wood)],
            FixtureKind.FishRack => [Box(0, 0, 1.15f, 0.35f, 0, 1.75f, Surface.Wood) with { IsLow = true }],
            FixtureKind.Floats => [Box(0, 0, 1.05f, 0.1f, 0, 1.4f, Surface.Wood) with { IsLow = true }],
            FixtureKind.Anchor => [Box(0, 0, 0.6f, 0.3f, 0, 1.1f, Surface.Stone) with { IsLow = true }],
            FixtureKind.Flag => [Drum(0, 0, 0.12f, 0, 6) with { IsLow = true, Surface = Surface.Wood }],
            FixtureKind.Parlor => [Drum(0, 0, 0.52f, 0, 0.74f) with { Surface = Surface.Wood }, .. Enumerable.Range(0, 3).Select(index => Drum(MathF.Sin(index * 2.094f) * 0.95f, MathF.Cos(index * 2.094f) * 0.95f, 0.2f, 0, 0.45f) with { Surface = Surface.Wood })],
            FixtureKind.Hives => [Box(0, 0, 1.15f, 0.32f, 0, 1, Surface.Wood)],
            FixtureKind.Scarecrow => [Drum(0, 0, 0.15f, 0, 1.9f) with { IsLow = true, Surface = Surface.Wood }],
            FixtureKind.Stook => [Drum(0, 0, 0.5f * Size, 0, 1.3f * Size) with { IsLow = true, Surface = Surface.Grass }],
            FixtureKind.Haycock => [Drum(0, 0, 1.15f * Size, 0, 1.3f * Size) with { Surface = Surface.Grass }],
            FixtureKind.Millstone => [Box(0, 0, 0.75f, 0.5f, 0, 0.9f, Surface.Stone)],
            FixtureKind.Stump => [Drum(0, 0, 0.36f * Size, 0, 0.45f * Size) with { Surface = Surface.Wood }],
            FixtureKind.Log => [Box(0, 0, 1.6f * Size, 0.28f, 0, 0.5f, Surface.Wood)],
            FixtureKind.Trolley => [Box(0, 0, 0.55f, 0.95f, 0, 0.95f, Surface.Wood)],
            FixtureKind.Churns => [Box(0, 0, 0.6f, 0.3f, 0, 0.7f, Surface.Stone)],
            FixtureKind.Signal => [Drum(0, 0, 0.14f, 0, 5) with { IsLow = true }],
            FixtureKind.Coal => [Box(0, 0, 1.3f, 0.85f, 0, 0.8f, Surface.Wood)],
            FixtureKind.Sleepers => [Box(0, 0, 1.25f, 0.62f, 0, 0.62f, Surface.Wood)],
            FixtureKind.Milestone => [Box(0, 0, 0.2f, 0.12f, -0.3f, 0.62f, Surface.Stone)],
            FixtureKind.Pump => [Box(0, 0.15f, 0.42f, 0.55f, 0, 0.45f, Surface.Stone)],
            FixtureKind.Bunting => [Drum(-Size * 0.5f, 0, 0.09f, 0, 3) with { IsLow = true, Surface = Surface.Wood }, Drum(Size * 0.5f, 0, 0.09f, 0, 3) with { IsLow = true, Surface = Surface.Wood }],
            FixtureKind.Baskets => [Drum(0, 0, 0.45f, 0, 0.35f) with { Surface = Surface.Wood }],
            FixtureKind.Dovecote => [Drum(0, 0, 0.13f, 0, 3.4f) with { IsLow = true, Surface = Surface.Wood }],
            FixtureKind.Frame => [Box(0, 0, 0.85f, 0.55f, 0, 0.42f, Surface.Wood)],
            FixtureKind.Planter => [Box(0, 0, Size * 0.5f, 0.22f, 0, 0.42f, Surface.Wood)],
            FixtureKind.Tub => [Drum(0, 0, 0.34f, 0, 0.45f) with { Surface = Surface.Wood }],
            FixtureKind.WaterButt => [Drum(0, 0, 0.36f, 0, 1.1f) with { Surface = Surface.Wood }],
            FixtureKind.BirdTable => [Drum(0, 0, 0.16f, 0, 1.4f) with { IsLow = true, Surface = Surface.Wood }],
            FixtureKind.Pickets => [Box(0, 0, Size * 0.5f, 0.07f, -0.3f, 0.75f, Surface.Wood) with { IsLow = true }],
            FixtureKind.GardenGate => Variant == 1 ? [Box(0, 0, 0.62f, 0.1f, 0, 1.15f, Surface.Wood) with { IsLow = true }] : [Drum(-0.68f, 0, 0.09f, 0, 1.2f) with { IsLow = true }, Drum(0.68f, 0, 0.09f, 0, 1.2f) with { IsLow = true }],
            FixtureKind.ChoppingBlock => [Drum(0, 0, 0.28f, 0, 0.5f) with { Surface = Surface.Wood }],
            FixtureKind.Barrow => [Box(0, 0, 0.34f, 0.6f, 0, 0.62f, Surface.Wood)],
            FixtureKind.Chair => [Box(0, 0, 0.27f, 0.27f, 0, 0.47f, Surface.Wood)],
            FixtureKind.TarPot => [Drum(0, 0, 0.3f, 0, 0.65f)],
            FixtureKind.BasketStack => [Drum(0, 0, 0.36f, 0, Size) with { Surface = Surface.Wood }],
            FixtureKind.Stand => [Drum(0, 0, 0.2f, 0, 0.6f) with { Surface = Surface.Wood }],
            FixtureKind.PotRow => [Box(0, 0, Size * 0.5f, 0.17f, 0, 0.4f, Surface.Stone)],
            FixtureKind.OilCans => [Box(0, 0, 0.42f, 0.24f, 0, 0.45f, Surface.Stone)],
            FixtureKind.Sacks => [Box(0, 0, 0.52f, 0.36f, 0, 0.6f, Surface.Wood)],
            FixtureKind.BreadRack => [Box(0, 0, 0.48f, 0.24f, 0, 1.5f, Surface.Wood)],
            FixtureKind.PostBox => [Drum(0, 0, 0.27f, 0, 1.35f)],
            FixtureKind.RopeStack => [Drum(0, 0, 0.46f, 0, 0.62f) with { Surface = Surface.Wood }],
            FixtureKind.SlateStack => [Box(0, 0, 0.36f, 0.24f, 0, 0.55f, Surface.Stone)],
            FixtureKind.StoneBlocks => [Box(0, 0, 0.75f, 0.42f, 0, 0.5f, Surface.Stone), Box(-0.2f, 0, 0.4f, 0.34f, 0.5f, 0.92f, Surface.Stone)],
            FixtureKind.Lion => [Box(0, 0, 0.36f, 0.62f, 0, 1.1f, Surface.Stone)],
            FixtureKind.HenHouse => [Box(0, -0.7f, 0.65f, 0.5f, 0, 1.35f, Surface.Wood), Box(0, 0.75f, 0.7f, 0.9f, 0, 0.8f, Surface.Wood) with { IsLow = true }],
            FixtureKind.SmokeRack => [Box(0, 0, 0.95f, 0.14f, 0, 1.6f, Surface.Wood) with { IsLow = true }],
            FixtureKind.Mast => [Drum(0, 0, 0.13f, 0, 6.4f) with { IsLow = true, Surface = Surface.Wood }],
            FixtureKind.Sheaves => [Drum(0, 0, 0.48f, 0, 1.5f) with { Surface = Surface.Wood }],
            FixtureKind.MusicStand => [Drum(0, 0, 0.15f, 0, 1.15f) with { IsLow = true }],
            FixtureKind.Kettle => [Drum(0, 0, 0.68f, 0, 1.25f)],
            FixtureKind.CopperSheets => [Box(0, 0, 0.6f, 0.2f, 0, 1.1f, Surface.Stone)],
            FixtureKind.Mangle => [Box(0, 0, 0.55f, 0.3f, 0, 1.2f, Surface.Wood)],
            FixtureKind.SockBasket => [Drum(0, 0, 0.32f, 0, 0.45f) with { Surface = Surface.Wood }],
            FixtureKind.Vat => [Drum(0, 0, 0.62f, 0, 0.95f) with { Surface = Surface.Wood }],
            FixtureKind.Staves => [Box(0, 0, Size * 0.5f, 0.28f, 0, 1.15f, Surface.Wood)],
            FixtureKind.BarrelSeat => [Box(0, 0, 0.62f, 0.6f, 0, 1.25f, Surface.Wood)],
            FixtureKind.PotRack => [Box(0, 0, 0.8f, 0.24f, 0, 1.45f, Surface.Wood)],
            FixtureKind.Press => [Box(0, 0, 0.55f, 0.45f, 0, 1.75f, Surface.Wood)],
            FixtureKind.Skeps => [Box(0, 0, 0.95f, 0.26f, 0, 0.9f, Surface.Wood)],
            FixtureKind.Hive => [Box(0, 0, 0.3f, 0.3f, 0, 1.05f, Surface.Wood)],
            FixtureKind.Goat => [Box(0, 0, 0.18f, 0.45f, 0, 0.85f, Surface.Grass)],
            FixtureKind.SawHorse => [Box(0, 0, 0.75f, 0.24f, 0, 0.72f, Surface.Wood)],
            FixtureKind.BeanPoles => [Box(0, 0, Size * 0.5f, 0.2f, 0, 1.7f, Surface.Grass) with { IsLow = true }],
            FixtureKind.SpinningWheel => [Box(0, 0, 0.5f, 0.24f, 0, 0.9f, Surface.Wood)],
            FixtureKind.HungLine => [Drum(-Size * 0.5f, 0, 0.08f, 0, 1.95f) with { IsLow = true }, Drum(Size * 0.5f, 0, 0.08f, 0, 1.95f) with { IsLow = true }],
            FixtureKind.ColdFrame => [Box(0, 0, 0.62f, 0.42f, 0, 0.42f, Surface.Wood)],
            FixtureKind.LongBench => [Box(0, 0, Size * 0.5f, 0.17f, 0, 0.44f, Surface.Wood)],
            FixtureKind.Peat => [Box(0, 0, 0.85f, 0.38f, 0, 0.9f, Surface.Grass)],
            FixtureKind.PlankStack => [Box(0, 0, 1.05f, 0.28f, 0, 0.55f, Surface.Wood)],
            FixtureKind.Winch => [Box(0, 0, 0.3f, 0.3f, 0, 1.15f, Surface.Wood)],
            FixtureKind.Telescope => [Drum(0, 0, 0.24f, 0, 1.3f) with { IsLow = true }],
            FixtureKind.BoatRibs => [Box(0, 0, 0.72f, 1.6f, 0, 1.25f, Surface.Wood)],
            FixtureKind.DuckHouse => [Box(0, 0, 0.7f, 0.7f, -0.4f, 0.9f, Surface.Wood)],
            FixtureKind.OrganPipes => [Box(0, 0, Size * 0.5f, 0.17f, 0, 1.7f, Surface.Stone)],
            FixtureKind.Easel => [Box(0, 0, 0.32f, 0.28f, 0, 1.4f, Surface.Wood) with { IsLow = true }],
            FixtureKind.Buoy => [Drum(0, 0, 0.36f, 0, 1.3f)],
            FixtureKind.GreatBell => [Box(0, 0, 0.62f, 0.32f, 0, 2.05f, Surface.Wood)],
            FixtureKind.EelTraps => [Box(0, 0, 0.55f, 0.32f, 0, 0.55f, Surface.Wood)],
            FixtureKind.FruitCrates => [Box(0, 0, 0.5f, 0.34f, 0, 0.72f, Surface.Wood)],
            FixtureKind.PoleLantern => [Drum(0, 0, 0.1f, -0.3f, 2.9f) with { IsLow = true, Surface = Surface.Wood }],
            FixtureKind.SlateStand => [Box(0, 0, 0.32f, 0.22f, 0, 0.95f, Surface.Wood)],
            FixtureKind.Sheep => [Box(0, 0, 0.26f, 0.48f, 0, 0.85f, Surface.Grass)],
            FixtureKind.MillWheel => [Box(0, 0, 0.75f, 0.24f, 0, 1.45f, Surface.Wood)],
            FixtureKind.Grindstone => [Box(0, 0, 0.42f, 0.24f, 0, 0.95f, Surface.Wood)],
            FixtureKind.Glassware => [Box(0, 0, 0.6f, 0.2f, 0, 0.75f, Surface.Wood)],
            FixtureKind.MapTable => [Box(0, 0, 0.6f, 0.36f, 0, 0.8f, Surface.Wood)],
            FixtureKind.Settle => [Box(0, 0.02f, Size * 0.5f, 0.24f, 0, 0.46f, Surface.Wood), Box(0, -0.21f, Size * 0.5f, 0.05f, 0, 1.2f, Surface.Wood)],
            FixtureKind.WindowSeat => [Box(0, 0, Size * 0.5f, 0.25f, 0, 0.47f, Surface.Wood)],
            FixtureKind.TicketBooth => [Box(0, 0, 1.3f, 0.75f, 0, 2.4f, Surface.Wood)],
            FixtureKind.Luggage => Variant switch
            {
                0 => [Box(0, 0, 0.55f, 0.3f, 0, 0.9f, Surface.Wood)],
                1 => [Box(0, 0, 0.5f, 0.28f, 0, 0.55f, Surface.Wood)],
                2 => [Box(0, 0, 0.46f, 0.2f, 0, 0.52f, Surface.Wood)],
                _ => [Box(0, 0, 0.42f, 0.3f, 0, 0.72f, Surface.Wood)]
            },
            FixtureKind.Dresser => [Box(0, 0, 0.66f, 0.23f, 0, 0.9f, Surface.Wood), Box(0, -0.12f, 0.66f, 0.11f, 0.9f, 2, Surface.Wood)],
            FixtureKind.Bookcase => [Box(0, 0, 0.55f, 0.17f, 0, 2, Surface.Wood)],
            FixtureKind.Cupboard => [Box(0, 0, 0.55f, 0.25f, 0, 2.02f, Surface.Wood)],
            FixtureKind.Sideboard => [Box(0, 0, 0.75f, 0.24f, 0, 0.88f, Surface.Wood)],
            FixtureKind.Nightstand => [Box(0, 0, 0.22f, 0.2f, 0, 0.6f, Surface.Wood)],
            FixtureKind.LeafyPot => [Drum(0, 0, 0.22f * Size, 0, 0.45f * Size)],
            FixtureKind.SortingRack => [Box(0, 0, 0.9f, 0.18f, 0, 2.05f, Surface.Wood)],
            FixtureKind.MailSacks => [Box(0, 0, 0.5f, 0.28f, 0, 0.75f, Surface.Wood)],
            FixtureKind.KneadingTable => [Box(0, 0, 0.8f, 0.36f, 0, 0.84f, Surface.Wood)],
            FixtureKind.WashTub => [Drum(0, 0, 0.44f, 0, 0.72f) with { Surface = Surface.Wood }],
            FixtureKind.IroningTable => [Box(0, 0, 0.75f, 0.26f, 0, 0.84f, Surface.Wood)],
            FixtureKind.Desk => [Box(0, 0, 0.68f, 0.34f, 0, 0.78f, Surface.Wood)],
            FixtureKind.Scuttle => [Drum(0, 0, 0.17f, 0, 0.36f)],
            FixtureKind.Stool => [Drum(0, 0, 0.18f, 0, 0.47f) with { Surface = Surface.Wood }],
            FixtureKind.Fireplace => [Box(0, 0, 0.82f, 0.24f, 0, 1.24f, Surface.Stone), Box(0, -0.06f, 0.56f, 0.18f, 1.24f, Size, Surface.Stone)],
            FixtureKind.NewsRack => [Box(0, 0, 0.4f, 0.2f, 0, 1.3f, Surface.Wood)],
            FixtureKind.LuggageScale => [Box(0, 0, 0.3f, 0.34f, 0, 0.2f, Surface.Stone), Box(0, -0.26f, 0.16f, 0.08f, 0.2f, 1.42f, Surface.Stone)],
            FixtureKind.HandTruck => [Box(0, 0, 0.26f, 0.24f, 0, 1.2f, Surface.Wood) with { IsLow = true }],
            FixtureKind.RopeReels => [Box(0, 0, 0.62f, 0.26f, 0, 1.15f, Surface.Wood)],
            FixtureKind.Chest => [Box(0, 0, 0.45f, 0.25f, 0, 0.5f, Surface.Wood)],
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
