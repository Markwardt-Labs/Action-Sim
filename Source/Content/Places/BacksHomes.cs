namespace Markwardt.LingeringSky;

/// <summary>The homes of the Backs and of Over Lane.</summary>
internal sealed class BacksHomes
{
    /// <summary>The homes, by their numbers.</summary>
    public IReadOnlyList<Homestead> All { get; } =
    [
        new(33, "The Beehive")
        {
            Storey = 2.2f,
            Door = 0.4f,
            Shape = RoofShape.Mansard,
            Pitch = 3.4f,
            Overhang = 0.55f,
            Cover = RoofCover.Thatch,
            Roof = new Color(0.83f, 0.68f, 0.43f),
            Walls = WallKind.Plaster,
            Wall = new Color(0.93f, 0.86f, 0.66f),
            Paint = new Color(0.75f, 0.53f, 0.3f),
            Shutter = new Color(0.75f, 0.53f, 0.3f),
            HasRoundDoor = true,
            Chimney = new Chimney(ChimneyKind.Round, -2.6f, -0.6f, 0.95f, 0.2f),
            Trinkets =
            [
                new(TrinketKind.Candles, 0, -2.6f, 1.75f, 2.4f), new(TrinketKind.Candles, 1, 0.2f, 1.75f, 2.2f), new(TrinketKind.RoundWindow, 0, 2.9f, 1.45f, 0.85f),
                new(TrinketKind.RoundWindow, 3, 0, 1.45f, 0.9f)
            ],
            Belongings =
            [
                new(FixtureKind.Hive, -4.1f, 4.5f, 0, 1, 1), new(FixtureKind.Hive, -3.3f, 4.6f, 0, 1, 2), new(FixtureKind.Hive, -2.5f, 4.65f), new(FixtureKind.Hive, -1.7f, 4.65f, 0, 1, 5),
                new(FixtureKind.Hive, 3, 4.75f, 0, 1, 3), new(FixtureKind.Hive, 3.8f, 4.7f, 0, 1, 4), new(FixtureKind.FlowerBed, -2.5f, 3.55f, 0, 2.2f),
                new(FixtureKind.Skeps, 5.1f, 0.9f, 1.571f), new(FixtureKind.SteppingStones, 0.4f, 4.5f, 0, 1.7f), new(FixtureKind.Doormat, 0.4f, 3.55f, 0, 1, 1),
                new(FixtureKind.FlowerBed, 2.7f, 3.7f, 0, 1.8f, 1), new(FixtureKind.Chair, -4.2f, 3.55f, 0.4f), new(FixtureKind.Pail, 1.4f, 3.5f, 0, 1, 3)
            ]
        },
        new(34, "Hedge End")
        {
            Storey = 2.35f,
            Door = 1,
            Shape = RoofShape.Gable,
            Pitch = 1.9f,
            Overhang = 0.5f,
            Cover = RoofCover.Turf,
            Roof = new Color(0.55f, 0.6f, 0.35f),
            Walls = WallKind.Stone,
            Wall = new Color(0.65f, 0.63f, 0.55f),
            Paint = new Color(0.5f, 0.42f, 0.34f),
            Shutter = new Color(0.5f, 0.42f, 0.34f),
            Chimney = new Chimney(ChimneyKind.Square, -3, -0.3f, 1, 0.8f),
            Wings =
            [

                new(WingKind.Room, new Vector2(-3.2f, -3.2f), new Vector2(1.5f, 0.95f)) { Tall = 1.85f, Roof = RoofShape.Shed, Pitch = 0.4f, Quarter = 2, Walls = WallKind.Planks, Tint = new Color(0.56f, 0.48f, 0.38f) }
            ],
            Trinkets =
            [
                new(TrinketKind.Tools, 0, -1.4f, 1.35f, 1.05f), new(TrinketKind.Tools, 1, 0.5f, 1.35f, 0.95f), new(TrinketKind.Ladder, 3, 0.9f, 1.35f, 0.95f)
            ],
            Belongings =
            [
                new(FixtureKind.Goat, 1.7f, 0.6f, 0.9f) { IsOnRoof = true }, new(FixtureKind.GardenGate, 1, 5.1f, 0.05f, 1, 1), new(FixtureKind.SteppingStones, 1, 3.9f, 0, 2),
                new(FixtureKind.Barrow, -3.6f, 3.6f, 1.1f, 1, 1), new(FixtureKind.Grindstone, 3.3f, 3.15f, 0.1f), new(FixtureKind.ChoppingBlock, -4.75f, 1.2f),
                new(FixtureKind.Wood, 5.15f, -0.4f, 1.571f), new(FixtureKind.Sheaves, 4.9f, 2.2f), new(FixtureKind.Doormat, 1, 3, 0, 1, 4), new(FixtureKind.BirdTable, -1.9f, 4.3f),
                new(FixtureKind.LongBench, -1.2f, 3, 0, 1.3f)
            ]
        },
        new(35, "The Two Doors")
        {
            Storey = 2.6f,
            Door = -0.85f,
            Shape = RoofShape.Gable,
            Pitch = 2.7f,
            Cover = RoofCover.Tiles,
            Roof = new Color(0.67f, 0.47f, 0.4f),
            Walls = WallKind.Boards,
            Wall = new Color(0.91f, 0.88f, 0.79f),
            Paint = new Color(0.31f, 0.46f, 0.63f),
            Shutter = new Color(0.44f, 0.55f, 0.45f),
            Beam = new Color(0.5f, 0.4f, 0.34f),
            Board = new Vector2(-2.6f, 1.9f),
            Chimney = new Chimney(ChimneyKind.Square, 0, -0.6f, 1, 0.9f),
            Wings =
            [
                new(WingKind.Dormer, new Vector2(-1.85f, 2.15f), new Vector2(1.05f, 1.2f)) { Bottom = 2.7f, Tall = 1, Roof = RoofShape.Cross, Pitch = 1.2f, Overhang = 0.25f },
                new(WingKind.Dormer, new Vector2(1.85f, 2.15f), new Vector2(1.05f, 1.2f)) { Bottom = 2.7f, Tall = 1, Roof = RoofShape.Cross, Pitch = 1.2f, Overhang = 0.25f }
            ],
            Trinkets =
            [
                new(TrinketKind.SecondDoor, 0, 0.85f, 1.06f, 1, 3), new(TrinketKind.Tools, 1, 0.6f, 1.45f, 1, 1), new(TrinketKind.Window, 0, 2.75f, 1.35f, 0.85f, 9),
                new(TrinketKind.Window, 0, -2.75f, 0.96f, 0.7f, 3)
            ],
            Belongings =
            [
                new(FixtureKind.SawHorse, 4.95f, 1.4f, 1.571f), new(FixtureKind.SawHorse, 4.95f, -0.6f, 1.571f, 1, 1), new(FixtureKind.PlankStack, -4.6f, -0.4f, 1.571f),
                new(FixtureKind.Staves, 5, -2.4f, 1.571f, 1.2f), new(FixtureKind.Doormat, -0.85f, 3.5f, 0, 1, 2), new(FixtureKind.Doormat, 0.85f, 3.5f, 0, 1, 3),
                new(FixtureKind.Tub, 2.3f, 3.6f, 0, 0.9f, 1), new(FixtureKind.Tub, -2.2f, 3.6f, 0, 0.9f, 1), new(FixtureKind.Chair, 3, 3.75f, -0.1f),
                new(FixtureKind.Chair, 4.35f, 3.2f, -0.4f), new(FixtureKind.Pail, 4.3f, 2.4f, 0, 1, 1)
            ]
        },
        new(36, "Beanpole")
        {
            Storey = 2.5f,
            Door = 1.2f,
            Shape = RoofShape.Gable,
            Pitch = 2.5f,
            Cover = RoofCover.Shingles,
            Roof = new Color(0.5f, 0.54f, 0.38f),
            Walls = WallKind.Timber,
            Wall = new Color(0.88f, 0.85f, 0.68f),
            Paint = new Color(0.68f, 0.51f, 0.3f),
            Shutter = new Color(0.51f, 0.59f, 0.39f),
            Chimney = new Chimney(ChimneyKind.Square, 3.2f, 0.6f, 1, 1.1f),
            Wings =
            [
                new(WingKind.Room, new Vector2(-1.7f, 1.6f), new Vector2(1.35f, 1.75f)) { Tall = 4.6f, Roof = RoofShape.Cross, Pitch = 2.4f, Overhang = 0.32f, Walls = WallKind.Timber }
            ],
            Trinkets =
            [
                new(TrinketKind.PrizeShelf, 1, 1.5f, 1.35f), new(TrinketKind.Vines, 1, -1.5f, 1.5f, 1.9f, 2), new(TrinketKind.Vines, 0, 3.75f, 1.5f, 1, 2)
            ],
            Belongings =
            [
                new(FixtureKind.BeanPoles, 3.8f, 4.5f, 0, 1.8f), new(FixtureKind.Scarecrow, -3.8f, 5.1f, 0.3f), new(FixtureKind.FlowerBed, -3.2f, 4.1f, 0, 2.2f, 4),
                new(FixtureKind.BeanPoles, 5.6f, 1.6f, 1.571f, 2), new(FixtureKind.Barrow, 5.3f, 3.7f, 0.3f, 1, 1), new(FixtureKind.SteppingStones, 1.2f, 4.6f, 0, 1.8f),
                new(FixtureKind.Doormat, 1.2f, 3.55f, 0, 1, 1), new(FixtureKind.WateringCan, 2.45f, 3.6f, 0.4f, 1, 3), new(FixtureKind.ColdFrame, -5.2f, 2.9f, 0.1f),
                new(FixtureKind.PotRow, -5, 1.5f, -1.571f, 1.4f, 1)
            ]
        },
        new(37, "The Weaver's")
        {
            Floors = 2,
            Storey = 2.65f,
            Door = 2.6f,
            Shape = RoofShape.HalfHip,
            Pitch = 3,
            Jetty = new Vector2(0, 0.35f),
            Cover = RoofCover.Tiles,
            Roof = new Color(0.54f, 0.41f, 0.44f),
            Walls = WallKind.Stone,
            Wall = new Color(0.69f, 0.64f, 0.6f),
            UpperWalls = WallKind.Timber,
            UpperWall = new Color(0.92f, 0.88f, 0.78f),
            Paint = new Color(0.48f, 0.35f, 0.4f),
            Shutter = new Color(0.73f, 0.57f, 0.41f),
            Chimney = new Chimney(ChimneyKind.Square, 3.6f, -0.6f, 1, 0.8f),
            Trinkets =
            [
                new(TrinketKind.ShopWindow, 0, -1.4f, 1.45f, 3.2f, 1), new(TrinketKind.Wool, 1, 0, 1.95f, 3.6f), new(TrinketKind.Wool, 0, 0, 3.4f, 2.4f)
            ],
            Belongings =
            [
                new(FixtureKind.SpinningWheel, 0.95f, 3.85f, 0.2f), new(FixtureKind.HungLine, 6.5f, 0.6f, 1.571f, 2.8f), new(FixtureKind.BasketStack, 0.05f, 3.75f, 0, 0.7f, 1),
                new(FixtureKind.Sacks, 5.4f, 1.6f, 1.4f, 1, 1), new(FixtureKind.Doormat, 2.6f, 3.75f, 0, 1, 6), new(FixtureKind.Bench, 5.3f, -0.2f, 1.571f),
                new(FixtureKind.Tub, 4.4f, 3.65f, 0, 0.9f, 3), new(FixtureKind.Pail, 5.25f, 2.7f, 0, 1, 2), new(FixtureKind.PotRow, 5.2f, -2, 1.571f, 1.3f, 1)
            ]
        },
        new(40, "The Last Wall")
        {
            Storey = 2.35f,
            Door = 0.2f,
            Shape = RoofShape.Gable,
            Pitch = 2.4f,
            Overhang = 0.3f,
            Cover = RoofCover.Slates,
            Roof = new Color(0.47f, 0.49f, 0.44f),
            Walls = WallKind.Stone,
            Wall = new Color(0.57f, 0.56f, 0.53f),
            Paint = new Color(0.37f, 0.43f, 0.42f),
            Shutter = new Color(0.44f, 0.42f, 0.39f),
            HasShutters = false,
            Chimney = new Chimney(ChimneyKind.Stack, 5.18f, 0, 1.1f, 0.7f),
            Wings =
            [
                new(WingKind.Loft, new Vector2(-6.2f, 0.2f), new Vector2(1.5f, 1.25f)) { Tall = 1.75f, Roof = RoofShape.Shed, Pitch = 0.55f, Quarter = 3 }
            ],
            Trinkets =
            [
                new(TrinketKind.Niche, 0, -1.5f, 1.5f), new(TrinketKind.HandBell, 0, 2.35f, 1.75f), new(TrinketKind.Tools, 0, -3.2f, 1.35f, 0.9f, 2)
            ],
            Belongings =
            [
                new(FixtureKind.Sheep, -6.2f, 0.8f, -0.6f), new(FixtureKind.Sheep, -6.3f, -0.5f, 0.7f), new(FixtureKind.Peat, 2.2f, 3.35f), new(FixtureKind.Chair, 3.6f, 3.5f, 0.3f, 1, 2),
                new(FixtureKind.Chair, 4.4f, 3.4f, -0.1f, 1, 2), new(FixtureKind.PoleLantern, -2.6f, 4.1f), new(FixtureKind.Doormat, 0.2f, 3.35f, 0, 1, 4),
                new(FixtureKind.Boulder, 5.7f, 2, 0.4f, 0.55f), new(FixtureKind.WaterButt, -3.9f, 3.35f), new(FixtureKind.Pickets, -7.75f, 0.2f, 1.571f, 2.4f, 1),
                new(FixtureKind.Trough, -4.5f, 4.4f, 0.1f)
            ]
        }
    ];
}
