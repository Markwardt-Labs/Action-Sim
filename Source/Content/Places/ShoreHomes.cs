namespace Markwardt.LingeringSky;

/// <summary>The homes along Low Street and on the Stair.</summary>
internal sealed class ShoreHomes
{
    /// <summary>The homes, by their numbers.</summary>
    public IReadOnlyList<Homestead> All { get; } =
    [
        new(15, "The Net Loft")
        {
            Storey = 2.78f,
            Door = -2.9f,
            Pitch = 3.48f,
            Cover = RoofCover.Tiles,
            Roof = new Color(0.55f, 0.37f, 0.34f),
            Walls = WallKind.Boards,
            Wall = new Color(0.51f, 0.55f, 0.55f),
            Paint = new Color(0.28f, 0.41f, 0.48f),
            Shutter = new Color(0.85f, 0.83f, 0.76f),
            Beam = new Color(0.86f, 0.83f, 0.74f),
            Chimney = new Chimney(ChimneyKind.Pipe, 3.7f, 1, 1.5f, 0.6f),
            Trinkets =
            [
                new(TrinketKind.GreatDoors, 0, 0.9f, 1.14f, 2.7f), new(TrinketKind.Hoist, 1, 0, 5.1f), new(TrinketKind.Floats, 0, 3.4f, 1.7f, 1.1f),
                new(TrinketKind.Floats, 0, 3.95f, 1.6f, 1.1f, 1), new(TrinketKind.NetDrape, 1, 0, 1.75f, 3), new(TrinketKind.NetDrape, 3, 0, 1.75f, 2.6f),
                new(TrinketKind.Sign, 0, 2.6f, 2.3f, 0.9f, 5), new(TrinketKind.RoundWindow, 2, -3, 1.6f, 0.9f)
            ],
            Belongings =
            [
                new(FixtureKind.Barrel, 3.1f, 3.75f), new(FixtureKind.Pail, 5.15f, 1.4f, 0, 1, 1), new(FixtureKind.Sacks, 5.2f, 2.2f, 1.3f),
                new(FixtureKind.Crate, -5.2f, 1.9f, 0.2f, 0.7f), new(FixtureKind.Crate, -5.3f, 1.05f, 0.4f, 0.55f), new(FixtureKind.RopeStack, -5.35f, -0.1f),
                new(FixtureKind.Buoy, 5.3f, 0.6f, 0, 0.9f), new(FixtureKind.Stand, -5, 2.75f, 0, 1, 1)
            ]
        },
        new(16, "Linnet's")
        {
            Storey = 2.35f,
            Door = -0.6f,
            Shape = RoofShape.Hip,
            Pitch = 2.7f,
            Cover = RoofCover.Shingles,
            Roof = new Color(0.63f, 0.47f, 0.33f),
            Walls = WallKind.Plaster,
            Wall = new Color(0.89f, 0.8f, 0.62f),
            Paint = new Color(0.36f, 0.46f, 0.59f),
            Shutter = new Color(0.36f, 0.46f, 0.59f),
            HasRoundDoor = true,
            Chimney = new Chimney(ChimneyKind.Round, 1.9f, -0.6f, 1, 0.4f),
            Wings =
            [
                new(WingKind.Room, new Vector2(-2.6f, -3), new Vector2(1.5f, 0.95f)) { Tall = 1.95f, Roof = RoofShape.Shed, Pitch = 0.5f, Quarter = 2 }
            ],
            Trinkets =
            [
                new(TrinketKind.Sundial, 0, 2.45f, 1.75f, 0.95f), new(TrinketKind.ClockFace, 3, 0.9f, 1.55f, 0.9f, 1), new(TrinketKind.ClockFace, 3, -0.4f, 1.8f, 0.62f),
                new(TrinketKind.ChalkMarks, 0, -2.55f, 1), new(TrinketKind.ClockFace, 0, -2.2f, 1.95f, 0.5f, 1), new(TrinketKind.Bunches, 1, 0, 1.85f, 1.8f)
            ],
            Belongings =
            [
                new(FixtureKind.Pickets, -3, 5, 0, 3.2f), new(FixtureKind.GardenGate, -0.6f, 5), new(FixtureKind.Pickets, 1.9f, 5, 0, 3.4f),
                new(FixtureKind.SteppingStones, -0.6f, 3.9f, 0, 2), new(FixtureKind.FlowerBed, 2.2f, 3.35f, 0, 2.4f, 1), new(FixtureKind.FlowerBed, -3.1f, 3.9f, 0, 1.8f, 4),
                new(FixtureKind.Chair, -3.2f, 2.95f, 0.4f), new(FixtureKind.Tub, -4.1f, 1.2f, 0, 0.9f, 2), new(FixtureKind.WateringCan, 0.9f, 3, 1, 1, 3),
                new(FixtureKind.Doormat, -0.6f, 3, 0, 1, 1), new(FixtureKind.Cat, 3.4f, 2.95f, 0.4f), new(FixtureKind.BirdTable, 3.1f, 4.4f)
            ]
        },
        new(17, "Half Boat")
        {
            Storey = 2.5f,
            Door = 0,
            Shape = RoofShape.Hull,
            Pitch = 2.7f,
            Cover = RoofCover.Planks,
            Roof = new Color(0.45f, 0.4f, 0.38f),
            Walls = WallKind.Boards,
            Wall = new Color(0.85f, 0.84f, 0.78f),
            Paint = new Color(0.32f, 0.4f, 0.48f),
            Shutter = new Color(0.32f, 0.4f, 0.48f),
            Beam = new Color(0.33f, 0.42f, 0.5f),
            Chimney = new Chimney(ChimneyKind.Pipe, -1.6f, 0.4f, 1.7f, 0.4f),
            Trinkets =
            [
                new(TrinketKind.RoundWindow, 0, -2.4f, 1.6f), new(TrinketKind.RoundWindow, 0, 3.1f, 1.6f), new(TrinketKind.RoundWindow, 1, 0, 1.6f, 1.1f),
                new(TrinketKind.Oars, 3, 0, 1.75f, 1.1f, 2), new(TrinketKind.Coils, 1, -1.9f, 1.6f, 0.8f), new(TrinketKind.Buoys, 0, -3.6f, 1.6f, 0.7f, 2),
                new(TrinketKind.HandBell, 0, -1.45f, 1.9f)
            ],
            Belongings =
            [
                new(FixtureKind.Mast, -3.4f, 4.35f), new(FixtureKind.WhiteStones, -1.6f, 4.05f, -0.6f, 1.4f), new(FixtureKind.WhiteStones, 1.9f, 4.2f, 0.7f, 1.6f),
                new(FixtureKind.LongBench, 2.6f, 3.75f, 0, 1.5f), new(FixtureKind.Telescope, 4.6f, 3.9f, 0.4f), new(FixtureKind.Doormat, 0, 3.7f, 0, 1, 2),
                new(FixtureKind.Tub, -4.9f, 1, 0, 1, 4), new(FixtureKind.Hull, -6.2f, -1.4f, 0.1f), new(FixtureKind.RopeStack, 4.95f, 0.4f),
                new(FixtureKind.Pickets, -5.4f, 3.5f, 0.1f, 1.4f), new(FixtureKind.Barrel, 4.95f, -1)
            ]
        },
        new(18, "The Long House")
        {
            Storey = 2.25f,
            Door = -0.8f,
            Shape = RoofShape.HalfHip,
            Pitch = 3.1f,
            Overhang = 0.6f,
            Cover = RoofCover.Thatch,
            Roof = new Color(0.78f, 0.66f, 0.44f),
            Walls = WallKind.Plaster,
            Wall = new Color(0.94f, 0.9f, 0.81f),
            Paint = new Color(0.53f, 0.59f, 0.43f),
            Shutter = new Color(0.53f, 0.59f, 0.43f),
            HasFlowers = true,
            Chimney = new Chimney(ChimneyKind.Square, 3.6f, 0, 1.1f, 0.7f),
            Trinkets =
            [
                new(TrinketKind.EggBox, 0, -2.6f, 1.3f, 1.1f), new(TrinketKind.Tools, 1, 0, 1.35f, 0.9f), new(TrinketKind.Bunches, 3, 0, 1.8f, 2)
            ],
            Belongings =
            [
                new(FixtureKind.HenHouse, 4.3f, 4.2f, -0.1f), new(FixtureKind.Cart, -4.5f, 4.6f, 1.35f), new(FixtureKind.Pickets, 1.4f, 5.6f, 0, 2.6f, 1),
                new(FixtureKind.GardenGate, -0.8f, 5.6f), new(FixtureKind.Pickets, -3.2f, 5.6f, 0, 3, 1), new(FixtureKind.SteppingStones, -0.8f, 4.3f, 0, 2.4f),
                new(FixtureKind.BasketStack, -3.2f, 3.5f, 0, 0.6f, 1), new(FixtureKind.Barrow, 5.9f, 1, 0.1f, 1, 1), new(FixtureKind.LongBench, 1.35f, 3.45f, 0, 1.6f),
                new(FixtureKind.Doormat, -0.8f, 3.4f, 0, 1, 3), new(FixtureKind.WaterButt, -5.75f, 1.9f), new(FixtureKind.FlowerBed, -5.9f, -0.4f, 1.571f, 2.4f, 3),
                new(FixtureKind.ChoppingBlock, 6, 2.6f)
            ]
        },
        new(19, "Smokers' Row")
        {
            Storey = 2.4f,
            Door = -0.9f,
            Shape = RoofShape.Hip,
            Pitch = 2,
            Cover = RoofCover.Tiles,
            Roof = new Color(0.49f, 0.31f, 0.29f),
            Walls = WallKind.Stone,
            Wall = new Color(0.55f, 0.52f, 0.51f),
            Paint = new Color(0.58f, 0.37f, 0.29f),
            Shutter = new Color(0.4f, 0.38f, 0.41f),
            Chimney = new Chimney(ChimneyKind.Square, -2.6f, 0.3f, 0.9f, 0.5f),
            Wings =
            [

                new(WingKind.Room, new Vector2(3.3f, -0.4f), new Vector2(1.25f, 1.3f)) { Tall = 5.2f, Roof = RoofShape.Hip, Pitch = 1.1f, Walls = WallKind.Brick, Tint = new Color(0.64f, 0.38f, 0.31f), Overhang = 0.18f, HasWindows = false }
            ],
            Trinkets =
            [
                new(TrinketKind.Lamp, 0, 2.1f, 1.7f), new(TrinketKind.Tools, 3, 1, 1.4f, 0.8f), new(TrinketKind.Window, 0, -2.95f, 1.35f, 0.9f, 9)
            ],
            Belongings =
            [
                new(FixtureKind.SmokeRack, 1.6f, 4.35f, 0.05f), new(FixtureKind.SmokeRack, 5.8f, 1.1f, 1.4f), new(FixtureKind.Peat, -4.75f, 0.6f, 1.571f, 1, 1),
                new(FixtureKind.Peat, -4.75f, -1.4f, 1.571f, 1, 1), new(FixtureKind.Cat, 0.3f, 3.2f, 0.2f), new(FixtureKind.Cat, -2.4f, 3.3f, 0.4f, 1, 1),
                new(FixtureKind.Cat, 2.7f, 3.5f, -0.5f, 1, 2), new(FixtureKind.Cat, 0.9f, 3.15f, 0.9f, 1, 3), new(FixtureKind.Cat, 2, -0.2f, 1, 1, 4) { IsOnRoof = true },
                new(FixtureKind.Barrel, 4.4f, 1.6f), new(FixtureKind.Doormat, -0.9f, 3.25f), new(FixtureKind.ChoppingBlock, -4.7f, 2.5f), new(FixtureKind.Pail, 3.3f, 3.1f, 0, 1, 3)
            ]
        },
        new(20, "Last House")
        {
            Storey = 2.45f,
            Door = 1.9f,
            Shape = RoofShape.Gambrel,
            Pitch = 2.5f,
            Overhang = 0.55f,
            Cover = RoofCover.Thatch,
            Roof = new Color(0.73f, 0.66f, 0.49f),
            Walls = WallKind.Planks,
            Wall = new Color(0.59f, 0.56f, 0.49f),
            Paint = new Color(0.43f, 0.49f, 0.43f),
            Shutter = new Color(0.43f, 0.49f, 0.43f),
            Beam = new Color(0.78f, 0.72f, 0.6f),
            Chimney = new Chimney(ChimneyKind.Pipe, 4, -0.6f, 1.6f, 0.9f),
            Wings =
            [

                new(WingKind.Loft, new Vector2(-1.5f, 0), new Vector2(1, 1)) { Bottom = 4.75f, Tall = 1.75f, Roof = RoofShape.Hip, Pitch = 0.7f, Cover = RoofCover.Shingles, Overhang = 0.25f }
            ],
            Trinkets =
            [
                new(TrinketKind.NestBoxes, 0, -2.6f, 2.05f, 3.2f), new(TrinketKind.NestBoxes, 1, 0, 2, 2), new(TrinketKind.Rods, 3, 1.7f, 1.3f, 0.95f),
                new(TrinketKind.Drawing, 3, -1.2f, 1.5f, 0.9f)
            ],
            Belongings =
            [
                new(FixtureKind.Sheaves, -3.6f, 3.75f), new(FixtureKind.Sheaves, -5.75f, 1.3f), new(FixtureKind.Sheaves, -5.8f, -0.2f),
                new(FixtureKind.Telescope, -1.5f, 0, -0.4f) { Up = 4.8f }, new(FixtureKind.Stand, 0.85f, 3.4f, 0, 1, 1), new(FixtureKind.LongBench, -2.35f, 3.45f, 0, 1.5f),
                new(FixtureKind.BirdTable, 4.3f, 4.2f), new(FixtureKind.BirdTable, 5.9f, 2.6f), new(FixtureKind.Doormat, 1.9f, 3.55f, 0, 1, 4), new(FixtureKind.Ducks, -4.6f, 4.4f, 0.5f),
                new(FixtureKind.Tub, 5.6f, 0.4f, 0, 1, 5)
            ]
        },
        new(21, "The Doorless House")
        {
            Floors = 2,
            Storey = 2.7f,
            Door = 0,
            Shape = RoofShape.Gable,
            Pitch = 3.1f,
            Jetty = new Vector2(0, 0.38f),
            Cover = RoofCover.Tiles,
            Roof = new Color(0.63f, 0.38f, 0.43f),
            Walls = WallKind.Plaster,
            Wall = new Color(0.85f, 0.73f, 0.69f),
            UpperWalls = WallKind.Timber,
            UpperWall = new Color(0.92f, 0.86f, 0.78f),
            Paint = new Color(0.57f, 0.38f, 0.46f),
            Shutter = new Color(0.49f, 0.43f, 0.54f),
            Chimney = new Chimney(ChimneyKind.Square, -3.7f, 0, 1, 0.8f),
            Trinkets =
            [
                new(TrinketKind.ShopWindow, 0, -3.1f, 1.4f, 1.7f, 2), new(TrinketKind.ShopWindow, 0, 3.35f, 1.4f, 1.6f, 2), new(TrinketKind.Wool, 1, 0, 2, 1.8f),
                new(TrinketKind.Pages, 0, -1.5f, 3.7f, 1.3f, 1), new(TrinketKind.Pages, 0, 2, 3.7f, 1.3f, 1), new(TrinketKind.Lamp, 0, 2.15f, 2)
            ],
            Belongings =
            [
                new(FixtureKind.Chair, -1.5f, 3.45f, -0.2f), new(FixtureKind.BasketStack, 4.4f, 3.5f, 0, 0.7f, 1), new(FixtureKind.Planter, -3.3f, 3.3f, 0, 1.6f, 3),
                new(FixtureKind.HungLine, -2.4f, 4.95f, 0.05f, 2.6f, 3), new(FixtureKind.SteppingStones, 0, 4.1f, 0, 2), new(FixtureKind.Tub, 1.4f, 3.5f, 0, 0.9f, 1),
                new(FixtureKind.Bench, 2.8f, 3.6f), new(FixtureKind.WaterButt, 5.35f, 1.6f), new(FixtureKind.FlowerBed, 5.6f, 3.6f, 1.571f, 1.4f, 1)
            ]
        },
        new(22, "Halfway")
        {
            Storey = 2.45f,
            Door = 0.95f,
            Shape = RoofShape.Hip,
            Pitch = 2.1f,
            Cover = RoofCover.Shingles,
            Roof = new Color(0.7f, 0.56f, 0.38f),
            Walls = WallKind.Boards,
            Wall = new Color(0.87f, 0.82f, 0.63f),
            Paint = new Color(0.42f, 0.57f, 0.5f),
            Shutter = new Color(0.42f, 0.57f, 0.5f),
            Beam = new Color(0.96f, 0.93f, 0.84f),
            Chimney = new Chimney(ChimneyKind.Pipe, -2.9f, -0.6f, 1.5f, 0.5f),
            Wings =
            [
                new(WingKind.Porch, new Vector2(0, 3.4f), new Vector2(3.7f, 0.9f)) { Tall = 2.02f, Roof = RoofShape.Shed, Pitch = 0.28f, Overhang = 0.25f }
            ],
            Trinkets =
            [
                new(TrinketKind.Hatch, 0, -1.5f, 1.35f, 1.7f, 8), new(TrinketKind.Lettering, 0, -3.05f, 1.62f, 1.1f, 1), new(TrinketKind.Trellis, 1, 0.4f, 1.2f, 0.9f, 1)
            ],
            Belongings =
            [
                new(FixtureKind.LongBench, -3, 3.75f, 1.571f), new(FixtureKind.DogBowl, -1.1f, 4.6f), new(FixtureKind.SlateStand, -0.35f, 4.65f, 0.1f),
                new(FixtureKind.Chair, 2.9f, 2.95f, -0.3f), new(FixtureKind.Tub, 3.25f, 3.9f, 0, 0.9f, 2) { Up = 0 }, new(FixtureKind.Pail, -2.5f, 3),
                new(FixtureKind.Planter, 4.35f, 0.4f, 1.571f, 1.6f, 2), new(FixtureKind.Barrel, 4.35f, 1.9f), new(FixtureKind.Doormat, 0.95f, 2.95f, 0, 1, 5),
                new(FixtureKind.FlowerBed, 3.7f, 4.9f, 0, 1.2f, 1), new(FixtureKind.Cat, -3.2f, 2.85f, 1, 1, 3)
            ]
        }
    ];
}
