namespace Markwardt.LingeringSky;

/// <summary>The homes along Long Lane and around the Crook.</summary>
internal sealed class LaneHomes
{
    /// <summary>The homes, by their numbers.</summary>
    public IReadOnlyList<Homestead> All { get; } =
    [
        new(1, "The Ferry House")
        {
            Storey = 2.75f,
            Shape = RoofShape.HalfHip,
            Pitch = 2.3f,
            Overhang = 0.55f,
            Cover = RoofCover.Shingles,
            Roof = new Color(0.46f, 0.42f, 0.41f),
            Walls = WallKind.Boards,
            Wall = new Color(0.39f, 0.37f, 0.37f),
            Paint = new Color(0.33f, 0.47f, 0.54f),
            Shutter = new Color(0.83f, 0.8f, 0.7f),
            Beam = new Color(0.84f, 0.8f, 0.7f),
            Board = new Vector2(-2.7f, 2.25f),
            Chimney = new Chimney(ChimneyKind.Stack, -4.88f, -1.2f, 0.95f, 0.7f),
            Trinkets =
            [
                new(TrinketKind.Oars, 0, 0, 2.66f, 0.85f), new(TrinketKind.HandBell, 0, 1.95f, 1.95f), new(TrinketKind.Sign, 0, 2.6f, 2.5f, 1, 4), new(TrinketKind.Buoys, 1, -1.6f, 1.5f),
                new(TrinketKind.Coils, 3, 1.9f, 1.6f, 0.9f), new(TrinketKind.Window, 0, -3.2f, 1.35f, 0.95f, 9), new(TrinketKind.Window, 0, 3.6f, 1.35f, 0.95f, 9)
            ],
            Belongings =
            [
                new(FixtureKind.TarPot, -2.9f, 3.5f), new(FixtureKind.Pail, -3.4f, 3.45f, 0, 1, 2), new(FixtureKind.LongBench, 5.15f, -0.8f, 1.571f, 2.2f),
                new(FixtureKind.RopeStack, 5.35f, -2.7f), new(FixtureKind.Barrel, 5.25f, 1.1f), new(FixtureKind.Doormat, 0, 3.75f, 0, 1, 2), new(FixtureKind.Cat, 1.4f, 3.62f, 0.5f, 1, 2),
                new(FixtureKind.Tub, 2.05f, 3.55f, 0, 1, 4)
            ]
        },
        new(2, "Bridge End")
        {
            Storey = 2.8f,
            Door = -1.3f,
            Shape = RoofShape.Saltbox,
            Pitch = 2.5f,
            Drop = 0.7f,
            Cover = RoofCover.Slates,
            Roof = new Color(0.41f, 0.47f, 0.49f),
            Walls = WallKind.Stone,
            Wall = new Color(0.66f, 0.62f, 0.56f),
            Paint = new Color(0.68f, 0.51f, 0.3f),
            Shutter = new Color(0.56f, 0.61f, 0.52f),
            HasHood = true,
            Chimney = new Chimney(ChimneyKind.Square, 3.6f, 0.6f, 1.1f, 0.8f),
            Wings =
            [
                new(WingKind.Loft, new Vector2(-3.65f, -3.6f), new Vector2(1.75f, 0.92f)) { Quarter = 0, Tall = 1.95f, Roof = RoofShape.Shed, Pitch = 0.35f, Cover = RoofCover.Shingles }
            ],
            Trinkets =
            [
                new(TrinketKind.PotShelf, 0, 1.6f, 1.4f, 1, 2), new(TrinketKind.Lettering, 0, -3.6f, 1.95f, 1.5f, 10), new(TrinketKind.Ladder, 2, 3.6f, 1.2f),
                new(TrinketKind.Slats, 1, 0.9f, 1.7f, 0.9f)
            ],
            Belongings =
            [
                new(FixtureKind.BasketStack, -4.7f, -3.7f, 0, 1.35f), new(FixtureKind.BasketStack, -3.8f, -3.8f, 0, 0.9f), new(FixtureKind.BasketStack, -2.9f, -3.7f, 0, 1.15f, 1),
                new(FixtureKind.Yoke, 0.75f, 3.2f), new(FixtureKind.Barrow, 2.7f, 3.35f, -1.4f), new(FixtureKind.Crate, 1.75f, 3.2f, 0.2f, 0.6f), new(FixtureKind.WaterButt, -4.25f, 3.15f),
                new(FixtureKind.Doormat, -1.3f, 3.4f), new(FixtureKind.PotRow, -3.2f, 3.02f, 0, 1, 1)
            ]
        },
        new(3, "The Forgetful House")
        {
            Storey = 3.02f,
            Door = -0.4f,
            Pitch = 2.75f,
            Cover = RoofCover.Shingles,
            Roof = new Color(0.6f, 0.45f, 0.36f),
            Walls = WallKind.Plaster,
            Wall = new Color(0.86f, 0.75f, 0.65f),
            Paint = new Color(0.48f, 0.36f, 0.46f),
            Shutter = new Color(0.44f, 0.54f, 0.6f),
            Chimney = new Chimney(ChimneyKind.Square, 2.75f, 0, 1, 0.75f),
            Trinkets =
            [
                new(TrinketKind.KeyHooks, 0, -2.05f, 1.6f, 1.15f), new(TrinketKind.Notes, 0, 1.7f, 1.78f, 0.55f, 1), new(TrinketKind.Notes, 0, 3, 1.8f, 0.55f, 1),
                new(TrinketKind.Notes, 3, 1.2f, 1.6f, 0.9f), new(TrinketKind.HandBell, 0, -1.2f, 2.5f, 0.8f), new(TrinketKind.Window, 3, -0.9f, 1.6f, 1, 9)
            ],
            Belongings =
            [
                new(FixtureKind.Stand, 0.75f, 3.15f), new(FixtureKind.Planter, 2.4f, 3.05f, 0, 1.1f, 2), new(FixtureKind.Doormat, -0.4f, 3.35f, 0, 1, 3),
                new(FixtureKind.Chair, -2.7f, 3.2f, 0.3f), new(FixtureKind.Pot, -3.25f, 3.2f, 0, 0.9f), new(FixtureKind.SteppingStones, -0.4f, 3.75f, 0, 0.7f),
                new(FixtureKind.WateringCan, 1.55f, 3.3f, 0.8f, 1, 2), new(FixtureKind.Tub, -4, 1.6f, 0, 1, 1), new(FixtureKind.BirdTable, -5.3f, 0.2f),
                new(FixtureKind.FlowerBed, -4.7f, -1.1f, 1.571f, 2, 1)
            ]
        },
        new(4, "Swept Corner")
        {
            Storey = 2.6f,
            Door = 0.9f,
            Shape = RoofShape.Gable,
            Pitch = 3.4f,
            Cover = RoofCover.Tiles,
            Roof = new Color(0.7f, 0.38f, 0.31f),
            Walls = WallKind.Plaster,
            Wall = new Color(0.94f, 0.92f, 0.86f),
            Paint = new Color(0.58f, 0.33f, 0.3f),
            Shutter = new Color(0.58f, 0.33f, 0.3f),
            Curtain = new Color(0.96f, 0.93f, 0.86f),
            Chimney = new Chimney(ChimneyKind.Square, -2.7f, -0.4f, 0.85f, 0.9f),
            Wings =
            [
                new(WingKind.Dormer, new Vector2(-2, 1.6f), new Vector2(1.25f, 1.3f)) { Bottom = 2.55f, Tall = 1.1f, Roof = RoofShape.Cross, Pitch = 1.5f, Overhang = 0.3f, Quarter = 0 },
                new(WingKind.Room, new Vector2(-2.5f, -3.35f), new Vector2(1.5f, 1.05f)) { Tall = 2.1f, Roof = RoofShape.Shed, Pitch = 0.6f, Quarter = 2 }
            ],
            Trinkets =
            [
                new(TrinketKind.Brooms, 0, -2.6f, 1.35f, 1.1f), new(TrinketKind.Lettering, 0, -1.05f, 2.2f, 0.7f, 8), new(TrinketKind.Bunches, 1, 0.6f, 2, 1.6f)
            ],
            Belongings =
            [
                new(FixtureKind.PotRow, -1.4f, 2.97f, 0, 1.7f), new(FixtureKind.Doormat, 0.9f, 3), new(FixtureKind.PotRow, 3.75f, 1.2f, 1.571f, 1.5f), new(FixtureKind.Pail, 3.8f, 2.45f),
                new(FixtureKind.Bench, 4.35f, -1.2f, 1.571f), new(FixtureKind.WaterButt, 3.95f, -2.6f), new(FixtureKind.Tub, -4.05f, 1.9f, 0, 1.1f, 1),
                new(FixtureKind.Tub, -4.05f, 0.9f, 0, 0.9f, 1), new(FixtureKind.Planter, -4.1f, -0.6f, -1.571f, 1.4f, 1)
            ]
        },
        new(5, "The Lamp House")
        {
            Storey = 2.94f,
            Door = 0,
            Pitch = 2.48f,
            Cover = RoofCover.Slates,
            Roof = new Color(0.37f, 0.43f, 0.49f),
            Walls = WallKind.Stone,
            Wall = new Color(0.72f, 0.66f, 0.56f),
            Paint = new Color(0.82f, 0.62f, 0.34f),
            Shutter = new Color(0.37f, 0.43f, 0.48f),
            Chimney = new Chimney(ChimneyKind.Pipe, 2.4f, -0.9f, 1.4f, 0.3f),
            Trinkets =
            [
                new(TrinketKind.LampGlasses, 0, -2.2f, 1.95f, 1.05f), new(TrinketKind.Ladder, 1, 1.4f, 1.55f), new(TrinketKind.Ladder, 1, 0.8f, 1.45f, 0.9f),
                new(TrinketKind.Tally, 0, 2.55f, 1.7f), new(TrinketKind.LanternRow, 1, -1.3f, 2, 1.7f), new(TrinketKind.Window, 0, -2.2f, 1.15f, 0.8f, 4)
            ],
            Belongings =
            [
                new(FixtureKind.OilCans, 1.75f, 3.3f), new(FixtureKind.PoleLantern, -2.7f, 0) { IsOnRoof = true }, new(FixtureKind.LongBench, -2.3f, 3.3f, 0, 1.3f),
                new(FixtureKind.Barrel, 3.95f, 2.6f), new(FixtureKind.Doormat, 0, 3.5f, 0, 1, 1), new(FixtureKind.Crate, 4, 1.6f, 0.2f, 0.6f), new(FixtureKind.Pail, 1.08f, 3.35f, 0, 1, 2),
                new(FixtureKind.Tub, 2.95f, 3.4f, 0, 0.8f, 2), new(FixtureKind.SteppingStones, 0, 4.15f)
            ]
        },
        new(6, "The Bakery")
        {
            Storey = 2.7f,
            Pitch = 3.48f,
            Cover = RoofCover.Tiles,
            Roof = new Color(0.74f, 0.47f, 0.34f),
            Walls = WallKind.Timber,
            Wall = new Color(0.92f, 0.83f, 0.68f),
            Paint = new Color(0.65f, 0.36f, 0.3f),
            Shutter = new Color(0.65f, 0.36f, 0.3f),
            Board = new Vector2(-3.4f, 2.3f),
            Chimney = new Chimney(ChimneyKind.Round, 4, -1, 1.9f, 1.25f),
            Trinkets =
            [
                new(TrinketKind.Awning, 0, 3.15f, 2.48f, 3.3f), new(TrinketKind.Sign, 0, -1.75f, 2.5f), new(TrinketKind.ShopWindow, 0, 3.6f, 1.4f, 1.5f, 10),
                new(TrinketKind.ShopWindow, 0, -3.4f, 1.35f, 1.5f, 10), new(TrinketKind.Slate, 1, 1.3f, 1.5f), new(TrinketKind.Bunches, 2, -2, 2.2f, 1.6f)
            ],
            Belongings =
            [
                new(FixtureKind.Sacks, 1.65f, 3.62f), new(FixtureKind.BreadRack, 5.45f, 1.5f, 1.571f), new(FixtureKind.BreadRack, -2.3f, 3.6f), new(FixtureKind.Sacks, 5.75f, -0.3f, 1.4f),
                new(FixtureKind.Planter, -3.9f, 3.65f, 0, 1.4f, 2), new(FixtureKind.Wood, -5.6f, -1, 1.571f), new(FixtureKind.WaterButt, -5.6f, -2.7f),
                new(FixtureKind.SlateStand, -1.2f, 3.75f, -0.1f, 1, 12), new(FixtureKind.Cat, -2.95f, 3.65f, 0.4f, 1, 1)
            ]
        },
        new(8, "The Narrow House")
        {
            Half = new Vector2(2.6f, 2.38f),
            Floors = 3,
            Storey = 2.35f,
            Door = 0,
            Shape = RoofShape.Gable,
            Pitch = 2.7f,
            Cover = RoofCover.Shingles,
            Roof = new Color(0.46f, 0.5f, 0.43f),
            Walls = WallKind.Stone,
            Wall = new Color(0.7f, 0.65f, 0.59f),
            UpperWalls = WallKind.Timber,
            UpperWall = new Color(0.87f, 0.8f, 0.67f),
            Paint = new Color(0.32f, 0.43f, 0.5f),
            Shutter = new Color(0.52f, 0.37f, 0.32f),
            Chimney = new Chimney(ChimneyKind.Pipe, -1.7f, -1, 1.6f, 0.4f),
            Wings =
            [

                new(WingKind.Tower, new Vector2(2.95f, 1.05f), new Vector2(1.3f, 1.3f)) { Tall = 7.6f, Roof = RoofShape.Cone, Pitch = 2.3f, Cover = RoofCover.Slates, Walls = WallKind.Plaster, Overhang = 0.25f }
            ],
            Trinkets =
            [
                new(TrinketKind.Horn, 0, -1.95f, 1.75f, 1.2f), new(TrinketKind.RoundWindow, 3, 0, 1.6f, 0.9f)
            ],
            Belongings =
            [
                new(FixtureKind.Stand, -0.95f, 2.75f, 0, 1, 1), new(FixtureKind.Bench, -3.05f, 0.6f, -1.571f), new(FixtureKind.Tub, -3.05f, -0.8f),
                new(FixtureKind.Tub, 1.45f, 2.8f, 0, 0.8f, 2), new(FixtureKind.Doormat, 0, 2.9f, 0, 1, 2), new(FixtureKind.WaterButt, 3.2f, -0.85f),
                new(FixtureKind.PotRow, -3, 1.95f, -1.571f, 0.9f, 1), new(FixtureKind.Planter, -1.9f, 2.75f, 0, 1.1f), new(FixtureKind.BirdTable, -3.6f, -2.2f)
            ]
        },
        new(9, "The Post")
        {
            Floors = 2,
            Storey = 2.75f,
            Shape = RoofShape.Gable,
            Pitch = 3.4f,
            Cover = RoofCover.Slates,
            Roof = new Color(0.49f, 0.43f, 0.52f),
            Walls = WallKind.Brick,
            Wall = new Color(0.7f, 0.48f, 0.41f),
            Paint = new Color(0.71f, 0.31f, 0.28f),
            Shutter = new Color(0.31f, 0.38f, 0.47f),
            Board = new Vector2(-2.2f, 2.62f),
            Chimney = new Chimney(ChimneyKind.Square, -2.6f, -1.4f, 1, 0.6f),
            Wings =
            [

                new(WingKind.Dormer, new Vector2(0, 1.9f), new Vector2(1.6f, 1.45f)) { Bottom = 5.2f, Tall = 1.5f, Roof = RoofShape.Cross, Pitch = 2, Overhang = 0.3f, Walls = WallKind.Brick, HasWindows = false }
            ],
            Trinkets =
            [
                new(TrinketKind.ClockFace, 0, 0, 5, 1.25f), new(TrinketKind.Sign, 0, 1.75f, 2.5f, 1, 1), new(TrinketKind.Drawing, 0, -1.95f, 1.5f, 0.9f, 1),
                new(TrinketKind.PigeonHoles, 3, 0, 6.1f, 1.25f), new(TrinketKind.PigeonHoles, 1, 0, 6.1f, 1.25f), new(TrinketKind.Notes, 0, 2.75f, 1.45f, 0.9f)
            ],
            Belongings =
            [
                new(FixtureKind.PostBox, 1.75f, 3.6f), new(FixtureKind.Tub, -3.85f, 0.8f, 0, 1, 3), new(FixtureKind.Planter, -3.7f, -0.6f, -1.571f, 1.3f),
                new(FixtureKind.Crate, 3.75f, -1.2f, 0.1f, 0.65f), new(FixtureKind.Barrow, 4.1f, -2.6f, 0.2f), new(FixtureKind.Doormat, 0, 3.75f),
                new(FixtureKind.Ducks, -3.9f, 2.5f, 0.6f, 0.8f)
            ]
        },
        new(10, "Over the Ropewalk")
        {
            Floors = 2,
            Storey = 2.75f,
            Shape = RoofShape.Gambrel,
            Pitch = 2.7f,
            Cover = RoofCover.Shingles,
            Roof = new Color(0.53f, 0.39f, 0.32f),
            Walls = WallKind.Stone,
            Wall = new Color(0.68f, 0.63f, 0.57f),
            UpperWalls = WallKind.Timber,
            UpperWall = new Color(0.81f, 0.8f, 0.71f),
            Paint = new Color(0.46f, 0.52f, 0.37f),
            Shutter = new Color(0.46f, 0.52f, 0.37f),
            HasFlowers = true,
            Board = new Vector2(-2.6f, 2.42f),
            Chimney = new Chimney(ChimneyKind.Square, -3.3f, 0.8f, 1, 0.7f),
            Trinkets =
            [
                new(TrinketKind.Coils, 0, -1.95f, 1.7f, 0.9f), new(TrinketKind.Coils, 0, 2.7f, 2.1f, 1, 1), new(TrinketKind.Line, 0, 2.75f, 1.25f, 2.4f),
                new(TrinketKind.Coils, 1, -1.6f, 1.5f, 0.9f), new(TrinketKind.Sign, 0, 1.62f, 2.52f, 1, 14), new(TrinketKind.SecondDoor, 1, 1.5f, 3.85f, 1, 4)
            ],
            Belongings =
            [
                new(FixtureKind.SideStair, 4.85f, 0.75f, 1.571f, 3.3f, 27), new(FixtureKind.RopeStack, -3, 3.25f), new(FixtureKind.RopeStack, -3.9f, 3.15f, 0, 0.8f),
                new(FixtureKind.Winch, -4.85f, 1.6f, 0.2f), new(FixtureKind.Barrel, 3.75f, 3.15f), new(FixtureKind.Doormat, 0, 3.2f, 0, 1, 3), new(FixtureKind.Pot, 2.95f, 3.05f),
                new(FixtureKind.Tub, 5, -2.95f, 0, 1, 3)
            ]
        },
        new(11, "The Tea Room")
        {
            Floors = 2,
            Storey = 2.65f,
            Door = -1,
            Shape = RoofShape.Mansard,
            Pitch = 2.8f,
            Jetty = new Vector2(0, 0.3f),
            Cover = RoofCover.Tiles,
            Roof = new Color(0.63f, 0.43f, 0.41f),
            Walls = WallKind.Plaster,
            Wall = new Color(0.78f, 0.81f, 0.73f),
            UpperWalls = WallKind.Timber,
            UpperWall = new Color(0.92f, 0.88f, 0.79f),
            Paint = new Color(0.44f, 0.57f, 0.52f),
            Shutter = new Color(0.44f, 0.57f, 0.52f),
            HasFlowers = true,
            Chimney = new Chimney(ChimneyKind.Teapot, 2.1f, -0.8f, 1.15f, 0.95f),
            Wings =
            [
                new(WingKind.Bay, new Vector2(2.4f, 3.65f), new Vector2(1.05f, 0.5f)) { Bottom = 0.35f, Tall = 1.9f, Roof = RoofShape.Hip, Pitch = 0.45f, Overhang = 0.12f }
            ],
            Trinkets =
            [
                new(TrinketKind.Slate, 0, -2.35f, 1.4f, 1, 1), new(TrinketKind.Trellis, 0, -3.3f, 1.3f, 0.85f), new(TrinketKind.Trellis, 1, 1.8f, 1.3f, 1.1f),
                new(TrinketKind.Awning, 0, -1, 2.5f, 2.2f, 1)
            ],
            Belongings =
            [
                new(FixtureKind.Table, 6.2f, 4.1f, 0.3f), new(FixtureKind.Table, 4.6f, 4.4f, 1.1f), new(FixtureKind.SlateStand, 0.9f, 4.55f, 0.15f, 1, 5),
                new(FixtureKind.Tub, 0.12f, 3.75f, 0, 0.8f, 3), new(FixtureKind.Tub, -3.4f, 3.75f), new(FixtureKind.Planter, 4.35f, 1.6f, 1.571f, 1.8f, 3),
                new(FixtureKind.Chair, 3.9f, 3.75f, 0.5f), new(FixtureKind.Doormat, -1, 3.6f, 0, 1, 6), new(FixtureKind.Pot, 4.05f, 2.9f)
            ]
        },
        new(12, "Slater's")
        {
            Storey = 2.6f,
            Door = -1,
            Shape = RoofShape.Gable,
            Pitch = 2.75f,
            Cover = RoofCover.Patchwork,
            Roof = new Color(0.58f, 0.46f, 0.41f),
            Walls = WallKind.Stone,
            Wall = new Color(0.61f, 0.6f, 0.58f),
            Paint = new Color(0.49f, 0.41f, 0.51f),
            Shutter = new Color(0.68f, 0.51f, 0.3f),
            Chimney = new Chimney(ChimneyKind.Square, 2.4f, 0, 1, 0.7f),
            Wings =
            [
                new(WingKind.Room, new Vector2(2.45f, 2.8f), new Vector2(1.2f, 1.15f)) { Tall = 2, Roof = RoofShape.Shed, Pitch = 0.55f, Cover = RoofCover.Slates }
            ],
            Trinkets =
            [
                new(TrinketKind.Ladder, 0, -2.5f, 1.35f, 1, 1), new(TrinketKind.Ladder, 3, -1, 1.6f, 1.1f), new(TrinketKind.Tools, 3, 0.9f, 1.5f, 0.9f, 2)
            ],
            Belongings =
            [
                new(FixtureKind.SlateStack, 0.55f, 3.05f, 0, 1, 1), new(FixtureKind.SlateStack, 0.5f, 3.65f, 0.1f, 1, 4), new(FixtureKind.SlateStack, -4, 0.6f, 1.571f),
                new(FixtureKind.SlateStack, -4, -0.4f, 1.571f, 1, 6), new(FixtureKind.SlateStack, -4, -1.4f, 1.571f, 1, 3), new(FixtureKind.Chair, -0.6f, 0, 0.2f) { IsOnRoof = true },
                new(FixtureKind.Barrow, -2.7f, 3.75f, 1.2f, 1, 2), new(FixtureKind.SawHorse, 4.6f, 3.5f, 0.3f), new(FixtureKind.Doormat, -1, 3.05f, 0, 1, 4),
                new(FixtureKind.SteppingStones, -1, 3.95f, 0, 1.2f), new(FixtureKind.Cat, 2.4f, 2.9f, 2, 1, 4) { Up = 2.72f }
            ]
        },
        new(13, "The Turned House")
        {
            Storey = 2.7f,
            Door = 1.2f,
            Shape = RoofShape.Hip,
            Pitch = 2.5f,
            Cover = RoofCover.Slates,
            Roof = new Color(0.42f, 0.46f, 0.44f),
            Walls = WallKind.Stone,
            Wall = new Color(0.69f, 0.67f, 0.62f),
            Paint = new Color(0.37f, 0.42f, 0.4f),
            Shutter = new Color(0.52f, 0.34f, 0.32f),
            Chimney = new Chimney(ChimneyKind.Row, -1.4f, 0, 1, 0.6f),
            Trinkets =
            [
                new(TrinketKind.ShopWindow, 0, -2.6f, 1.45f, 1.7f, 3), new(TrinketKind.ShopWindow, 2, -3.1f, 1.45f, 1.6f, 3), new(TrinketKind.ShopWindow, 2, 0, 1.45f, 1.6f, 3),
                new(TrinketKind.ShopWindow, 2, 3.1f, 1.45f, 1.6f, 3), new(TrinketKind.ShopWindow, 1, 0, 1.45f, 1.5f, 3), new(TrinketKind.ShopWindow, 3, 0, 1.45f, 1.5f, 3),
                new(TrinketKind.Lamp, 2, 1.55f, 1.9f)
            ],
            Belongings =
            [
                new(FixtureKind.HungLine, -2.6f, 4.6f, 0.05f, 3.4f, 4), new(FixtureKind.Press, -4.5f, 3.5f, 0, 1, 1), new(FixtureKind.LongBench, -2.4f, 3.2f, 0, 1.7f),
                new(FixtureKind.Doormat, 1.2f, 3.3f, 0, 1, 6), new(FixtureKind.Planter, 3.9f, 3.1f, 0, 1.4f, 4), new(FixtureKind.Chair, -0.6f, 3.3f, -0.2f, 1, 2),
                new(FixtureKind.Crate, 5.5f, 1.2f, 0.3f, 0.6f), new(FixtureKind.Tub, 5.55f, -0.2f, 0, 1, 3), new(FixtureKind.PotRow, 0, -3.1f, 3.142f, 1.6f, 1),
                new(FixtureKind.Bench, 3.2f, -3.2f, 3.142f)
            ]
        },
        new(14, "The Lintel House")
        {
            Floors = 2,
            Storey = 2.7f,
            Door = 0,
            Shape = RoofShape.HalfHip,
            Pitch = 2.9f,
            Cover = RoofCover.Slates,
            Roof = new Color(0.47f, 0.49f, 0.53f),
            Walls = WallKind.Stone,
            Wall = new Color(0.74f, 0.7f, 0.64f),
            Paint = new Color(0.35f, 0.41f, 0.4f),
            Shutter = new Color(0.59f, 0.56f, 0.48f),
            Chimney = new Chimney(ChimneyKind.Stack, 5.36f, -0.9f, 1, 0.8f),
            Trinkets =
            [
                new(TrinketKind.Date, 0, 0, 2.52f), new(TrinketKind.Tools, 0, -3.7f, 1.45f, 0.95f, 2), new(TrinketKind.Niche, 0, 3.95f, 1.55f), new(TrinketKind.Ladder, 3, 1.4f, 1.4f)
            ],
            Belongings =
            [
                new(FixtureKind.Lion, 2.6f, 3.85f, -0.2f), new(FixtureKind.StoneBlocks, -2.15f, 3.85f, 0.1f), new(FixtureKind.StoneBlocks, -5.75f, 0.6f, 1.4f),
                new(FixtureKind.Barrow, 4.15f, 3.85f, 1.2f, 1, 2), new(FixtureKind.Grindstone, -3.75f, 3.75f, 0.2f), new(FixtureKind.Doormat, 0, 3.75f, 0, 1, 4),
                new(FixtureKind.Bench, -5.75f, -1.6f, -1.571f), new(FixtureKind.Tub, 1.45f, 3.55f, 0, 0.8f, 4), new(FixtureKind.Boulder, 5.9f, 1.6f, 0.3f, 0.5f)
            ]
        },
        new(23, "Stairhead")
        {
            Floors = 2,
            Storey = 2.75f,
            Door = -1.6f,
            Shape = RoofShape.Hip,
            Pitch = 2.4f,
            Cover = RoofCover.Tiles,
            Roof = new Color(0.66f, 0.36f, 0.32f),
            Walls = WallKind.Plaster,
            Wall = new Color(0.82f, 0.69f, 0.6f),
            Paint = new Color(0.35f, 0.49f, 0.51f),
            Shutter = new Color(0.35f, 0.49f, 0.51f),
            Chimney = new Chimney(ChimneyKind.Square, -2.4f, -0.6f, 0.9f, 0.7f),
            Wings =
            [
                new(WingKind.Balcony, new Vector2(1.4f, 2.98f), new Vector2(1.9f, 0.62f)) { Bottom = 2.8f }
            ],
            Trinkets =
            [
                new(TrinketKind.SecondDoor, 0, 1.4f, 3.88f), new(TrinketKind.Trellis, 0, 3.1f, 1.25f, 0.95f, 1), new(TrinketKind.Horn, 0, 0.65f, 1.8f, 0.9f),
                new(TrinketKind.Window, 0, 1.75f, 1.45f, 1, 9)
            ],
            Belongings =
            [
                new(FixtureKind.MusicStand, 0.4f, 3.05f) { Up = 2.8f }, new(FixtureKind.Chair, 2.5f, 2.95f, 0.2f) { Up = 2.8f }, new(FixtureKind.HungLine, -4.7f, -0.3f, 1.571f, 2.6f, 6),
                new(FixtureKind.MusicStand, 1.9f, 3.65f, 0.3f), new(FixtureKind.Bench, 4.5f, 0.2f, 1.571f), new(FixtureKind.Doormat, -1.6f, 2.95f, 0, 1, 2),
                new(FixtureKind.Tub, 0.7f, 2.85f, 0, 0.9f, 3), new(FixtureKind.Planter, 2.4f, 2.75f, 0, 1.1f), new(FixtureKind.WaterButt, 4.4f, -1.8f),
                new(FixtureKind.SteppingStones, -1.6f, 3.9f, 0, 1.4f)
            ]
        }
    ];
}
