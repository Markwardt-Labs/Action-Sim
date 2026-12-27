namespace Markwardt.LingeringSky;

/// <summary>The homes along Threadside, Wash Lane and Mill Lane.</summary>
internal sealed class ThreadHomes
{
    /// <summary>The homes, by their numbers.</summary>
    public IReadOnlyList<Homestead> All { get; } =
    [
        new(24, "The Copper")
        {
            Storey = 2.65f,
            Door = -0.9f,
            Shape = RoofShape.Gable,
            Pitch = 2.2f,
            Cover = RoofCover.Copper,
            Roof = new Color(0.51f, 0.62f, 0.57f),
            Walls = WallKind.Plaster,
            Wall = new Color(0.82f, 0.64f, 0.52f),
            Paint = new Color(0.37f, 0.32f, 0.32f),
            Shutter = new Color(0.38f, 0.51f, 0.48f),
            Chimney = new Chimney(ChimneyKind.Round, 2.7f, 0.4f, 1.7f, 1.3f),
            Trinkets =
            [
                new(TrinketKind.Pans, 0, 2.3f, 2.05f, 2.6f), new(TrinketKind.Pans, 1, 0, 2.05f, 3.2f), new(TrinketKind.Tools, 0, -2.9f, 1.4f, 0.9f, 2)
            ],
            Belongings =
            [
                new(FixtureKind.Kettle, 3, 3.25f, -0.4f), new(FixtureKind.CopperSheets, 1.05f, 3), new(FixtureKind.CopperSheets, 4.75f, 1.2f, 1.571f),
                new(FixtureKind.Barrel, 4.65f, -0.4f), new(FixtureKind.ChoppingBlock, 4.8f, -1.7f), new(FixtureKind.LongBench, 4.75f, 2.55f, 1.571f),
                new(FixtureKind.Doormat, -0.9f, 3, 0, 1, 4), new(FixtureKind.Tub, -3.6f, 3.05f, 0, 1, 2), new(FixtureKind.SteppingStones, -0.9f, 4.15f, 0, 2),
                new(FixtureKind.Pail, -2.3f, 2.95f, 0, 1, 2)
            ]
        },
        new(25, "Opposite")
        {
            Storey = 2.35f,
            Door = 0.9f,
            Shape = RoofShape.HalfHip,
            Pitch = 2,
            Cover = RoofCover.Slates,
            Roof = new Color(0.53f, 0.58f, 0.61f),
            Walls = WallKind.Plaster,
            Wall = new Color(0.81f, 0.86f, 0.87f),
            Paint = new Color(0.4f, 0.5f, 0.63f),
            Shutter = new Color(0.94f, 0.93f, 0.91f),
            Curtain = new Color(1, 0.99f, 0.96f),
            Chimney = new Chimney(ChimneyKind.Square, -1.2f, 0, 0.9f, 0.6f),
            Wings =
            [

                new(WingKind.Room, new Vector2(-4, -3.35f), new Vector2(1.85f, 1)) { Tall = 1.9f, Roof = RoofShape.Shed, Pitch = 0.5f, Quarter = 2, Walls = WallKind.Planks, Tint = new Color(0.86f, 0.88f, 0.85f) }
            ],
            Trinkets =
            [
                new(TrinketKind.Pages, 1, 0, 1.8f, 2), new(TrinketKind.Cloths, 0, -4.05f, 1.75f, 1, 1)
            ],
            Belongings =
            [
                new(FixtureKind.BasketStack, -1, 3.05f, 0, 1.9f, 1), new(FixtureKind.HungLine, 1.9f, -4.2f, 0, 4.4f, 1), new(FixtureKind.HungLine, 2.2f, -5.6f, 0.05f, 4.6f, 1),
                new(FixtureKind.HungLine, 6, 0, 1.571f, 3, 1), new(FixtureKind.Pail, -1.75f, 3.05f, 0, 1, 3), new(FixtureKind.Pail, -2.15f, 3.2f), new(FixtureKind.Mangle, -3, 3.05f),
                new(FixtureKind.Doormat, 0.9f, 3.1f, 0, 1, 2), new(FixtureKind.Planter, 3.6f, 3, 0, 1.2f, 4), new(FixtureKind.WaterButt, 5.35f, 2.2f)
            ]
        },
        new(26, "The Dye House")
        {
            Half = new Vector2(2.35f, 2.45f),
            Floors = 2,
            Storey = 2.55f,
            Door = 0.35f,
            Shape = RoofShape.Flat,
            Pitch = 0,
            Overhang = 0.12f,
            Cover = RoofCover.Planks,
            Roof = new Color(0.59f, 0.52f, 0.45f),
            Walls = WallKind.Plaster,
            Wall = new Color(0.92f, 0.88f, 0.81f),
            UpperWalls = WallKind.Planks,
            UpperWall = new Color(0.6f, 0.55f, 0.49f),
            Paint = new Color(0.56f, 0.42f, 0.54f),
            Shutter = new Color(0.39f, 0.52f, 0.59f),
            Chimney = new Chimney(ChimneyKind.Pipe, -1.9f, -1.9f, 1.5f, 3.6f),
            Wings =
            [

                new(WingKind.Loft, new Vector2(0, 0), new Vector2(2.38f, 2.45f)) { Bottom = 5, Tall = 1.75f, Roof = RoofShape.Gable, Pitch = 2, Cover = RoofCover.Shingles, Overhang = 0.4f }
            ],
            Trinkets =
            [
                new(TrinketKind.Cloths, 0, 0, 6.45f, 4.4f), new(TrinketKind.Cloths, 1, 0, 6.45f, 4.4f, 2), new(TrinketKind.Cloths, 3, 0, 6.45f, 4.4f, 5),
                new(TrinketKind.Splashes, 0, -1.35f, 1, 1.7f), new(TrinketKind.Splashes, 1, 0, 1, 3.6f), new(TrinketKind.Splashes, 3, 0, 1, 3.6f)
            ],
            Belongings =
            [
                new(FixtureKind.Vat, 3.35f, 1.5f), new(FixtureKind.Vat, 3.4f, 0.05f, 0, 1, 2), new(FixtureKind.Vat, 3.3f, -1.4f, 0, 1, 1), new(FixtureKind.Vat, -3.3f, 1.2f, 0, 1, 4),
                new(FixtureKind.HungLine, -3.4f, -1.6f, 1.571f, 3, 3), new(FixtureKind.Pail, 2.55f, 3, 0, 1, 2), new(FixtureKind.Sacks, -1.5f, 3, 0.1f, 0.9f, 1),
                new(FixtureKind.Doormat, 0.35f, 2.95f, 0, 1, 1), new(FixtureKind.BasketStack, -3.15f, 2.6f, 0, 0.6f, 1), new(FixtureKind.SteppingStones, 0.35f, 4.2f, 0, 2)
            ]
        },
        new(27, "The Cooperage")
        {
            Storey = 2.55f,
            Door = 2.3f,
            Shape = RoofShape.Gambrel,
            Pitch = 2.9f,
            Cover = RoofCover.Tiles,
            Roof = new Color(0.68f, 0.43f, 0.35f),
            Walls = WallKind.Planks,
            Wall = new Color(0.64f, 0.53f, 0.43f),
            Paint = new Color(0.41f, 0.36f, 0.33f),
            Shutter = new Color(0.67f, 0.51f, 0.35f),
            Chimney = new Chimney(ChimneyKind.Square, -3.2f, -0.4f, 1, 0.7f),
            Trinkets =
            [
                new(TrinketKind.GreatDoors, 0, -1.3f, 1.14f, 2.6f), new(TrinketKind.Hoops, 1, -1.3f, 1.6f), new(TrinketKind.Tools, 1, 1.4f, 1.45f, 1, 1)
            ],
            Belongings =
            [
                new(FixtureKind.BarrelSeat, -4.2f, 4.6f, 0.5f), new(FixtureKind.Staves, 5, -1.6f, 1.571f, 2), new(FixtureKind.Staves, 5.1f, 2.8f, 1.2f, 1.3f),
                new(FixtureKind.Barrel, -3.4f, 3.25f), new(FixtureKind.Barrel, -4.3f, 3.2f), new(FixtureKind.Barrel, 0.75f, 3.2f), new(FixtureKind.SawHorse, 2.4f, 5, 0.1f),
                new(FixtureKind.Grindstone, 4.2f, 4.4f, 0.4f), new(FixtureKind.Pail, 3.2f, 3.2f, 0, 1, 1), new(FixtureKind.Doormat, 2.3f, 3.2f, 0, 1, 3),
                new(FixtureKind.ChoppingBlock, -5.3f, 1.2f)
            ]
        },
        new(28, "The Kiln")
        {
            Half = new Vector2(3.05f, 2.9f),
            Storey = 2.55f,
            Door = -0.6f,
            Shape = RoofShape.Hip,
            Pitch = 2.4f,
            Cover = RoofCover.Tiles,
            Roof = new Color(0.78f, 0.55f, 0.4f),
            Walls = WallKind.Brick,
            Wall = new Color(0.79f, 0.61f, 0.51f),
            Paint = new Color(0.36f, 0.47f, 0.49f),
            Shutter = new Color(0.36f, 0.47f, 0.49f),
            Chimney = new Chimney(ChimneyKind.None, 0),
            Wings =
            [
                new(WingKind.Kiln, new Vector2(4.35f, 0.2f), new Vector2(1.4f, 1.4f)) { Tall = 5.6f }
            ],
            Trinkets =
            [
                new(TrinketKind.PotShelf, 0, 1.95f, 1.3f, 1.05f, 2), new(TrinketKind.PotShelf, 3, 0, 1.6f, 1.3f)
            ],
            Belongings =
            [
                new(FixtureKind.PotRack, -4.1f, 1.6f, -1.571f), new(FixtureKind.PotRack, -4.1f, -0.3f, -1.571f, 1, 1), new(FixtureKind.PotRow, -2.1f, 3.2f, 0, 1.6f, 2),
                new(FixtureKind.PotRow, 1.6f, 3.25f, 0, 1.8f, 2), new(FixtureKind.Sacks, 3.15f, 3.5f, 0, 1, 2), new(FixtureKind.Wood, 4.4f, -2.4f),
                new(FixtureKind.Doormat, -0.6f, 3.4f, 0, 1, 2), new(FixtureKind.Tub, -3.4f, 3.2f, 0, 1, 1), new(FixtureKind.WaterButt, -3.55f, -2.3f),
                new(FixtureKind.Cat, 0.3f, 3.2f, 0.2f, 1, 4)
            ]
        },
        new(29, "Paper House")
        {
            Storey = 2.6f,
            Door = -1.7f,
            Shape = RoofShape.Saltbox,
            Pitch = 2.3f,
            Drop = 0.8f,
            Cover = RoofCover.Shingles,
            Roof = new Color(0.71f, 0.66f, 0.56f),
            Walls = WallKind.Planks,
            Wall = new Color(0.84f, 0.8f, 0.7f),
            Paint = new Color(0.71f, 0.44f, 0.36f),
            Shutter = new Color(0.71f, 0.44f, 0.36f),
            Beam = new Color(0.62f, 0.5f, 0.38f),
            Chimney = new Chimney(ChimneyKind.Pipe, 3, -0.4f, 1.5f, 0.6f),
            Trinkets =
            [
                new(TrinketKind.Slats, 0, 1.35f, 1.3f, 1.7f), new(TrinketKind.Slats, 0, 3.1f, 1.3f, 1.3f), new(TrinketKind.Slats, 3, -0.6f, 1.4f, 1.9f),
                new(TrinketKind.Pages, 0, 1.4f, 2.3f, 2.2f), new(TrinketKind.Pages, 0, -3.35f, 2.1f, 1.1f)
            ],
            Belongings =
            [
                new(FixtureKind.MillWheel, 4.75f, 1.2f, 1.571f), new(FixtureKind.Press, 5.2f, -1, 1.571f, 1, 1), new(FixtureKind.Sacks, 0.9f, 3, 0.1f, 1, 1),
                new(FixtureKind.Sheaves, -4.7f, 1.9f), new(FixtureKind.Sheaves, -4.75f, 0.6f), new(FixtureKind.Kite, 1.4f, 1.7f, -0.5f) { IsOnRoof = true },
                new(FixtureKind.Tub, 2.2f, 3, 0, 0.9f, 4), new(FixtureKind.Pail, 2.9f, 2.95f, 0, 1, 3), new(FixtureKind.Doormat, -1.7f, 3),
                new(FixtureKind.HungLine, 1.4f, -4.4f, 0.05f, 3.4f, 4), new(FixtureKind.PotRow, -3.2f, 2.85f, 0, 1.2f, 1)
            ]
        },
        new(30, "Orchard Gate")
        {
            Floors = 2,
            Storey = 2.6f,
            Door = -0.8f,
            Shape = RoofShape.Gable,
            Pitch = 2.9f,
            Cover = RoofCover.Shingles,
            Roof = new Color(0.49f, 0.46f, 0.38f),
            Walls = WallKind.Stone,
            Wall = new Color(0.71f, 0.68f, 0.61f),
            Paint = new Color(0.43f, 0.53f, 0.37f),
            Shutter = new Color(0.43f, 0.53f, 0.37f),
            HasFlowers = true,
            HasIvy = true,
            Chimney = new Chimney(ChimneyKind.Stack, -4.45f, 0.2f, 0.95f, 0.7f),
            Trinkets =
            [
                new(TrinketKind.Tools, 3, -1.4f, 1.4f, 0.9f), new(TrinketKind.Ladder, 0, -3.3f, 1.45f, 1.05f, 1)
            ],
            Belongings =
            [
                new(FixtureKind.Skeps, -2.9f, 4.6f), new(FixtureKind.Press, 2.6f, 4.1f, -0.1f), new(FixtureKind.FruitCrates, 1.3f, 3), new(FixtureKind.FruitCrates, 4, 3.4f, 0.3f),
                new(FixtureKind.BasketStack, 4.75f, 1.6f, 0, 0.6f, 1), new(FixtureKind.Pickets, -3, 6, 0, 2.8f, 2), new(FixtureKind.GardenGate, -0.8f, 6),
                new(FixtureKind.Pickets, 1.7f, 6, 0, 3.2f, 2), new(FixtureKind.SteppingStones, -0.8f, 4.6f, 0, 2.6f), new(FixtureKind.Doormat, -0.8f, 3.05f, 0, 1, 3),
                new(FixtureKind.Barrow, 5, -0.6f, 0.2f, 1, 1), new(FixtureKind.FlowerBed, -3, 3.1f, 0, 1.6f, 1), new(FixtureKind.ColdFrame, 5.2f, 2.9f)
            ]
        },
        new(31, "Bess's")
        {
            Storey = 2.55f,
            Door = -0.3f,
            Shape = RoofShape.Hip,
            Pitch = 2.9f,
            Cover = RoofCover.Tiles,
            Roof = new Color(0.76f, 0.51f, 0.39f),
            Walls = WallKind.Plaster,
            Wall = new Color(0.89f, 0.77f, 0.71f),
            Paint = new Color(0.38f, 0.5f, 0.59f),
            Shutter = new Color(0.89f, 0.86f, 0.78f),
            Chimney = new Chimney(ChimneyKind.Square, 0, -1.6f, 0.95f, -0.5f),
            Trinkets =
            [
                new(TrinketKind.Pages, 0, -2.2f, 1.95f, 1.6f, 1), new(TrinketKind.Cloths, 3, -1.2f, 1.8f, 1.6f, 1)
            ],
            Belongings =
            [
                new(FixtureKind.Mangle, 1.75f, 3.55f, -0.1f), new(FixtureKind.SockBasket, -1.7f, 3.6f, 0.1f), new(FixtureKind.HungLine, -2, 4.7f, 0.05f, 2.4f, 2),
                new(FixtureKind.BasketStack, 2.8f, 3.45f, 0, 0.9f, 1), new(FixtureKind.Pail, 2.55f, 4.1f, 0, 1, 3), new(FixtureKind.Doormat, -0.3f, 3.45f, 0, 1, 1),
                new(FixtureKind.Planter, -3.75f, -1.4f, -1.571f, 1.6f, 3), new(FixtureKind.Tub, -3, 3.45f, 0, 0.8f), new(FixtureKind.Trough, 3.85f, 1.4f, 1.571f),
                new(FixtureKind.Chair, 0.85f, 3.45f, 0.1f)
            ]
        },
        new(32, "The Wash House")
        {
            Storey = 2.7f,
            Shape = RoofShape.Gable,
            Pitch = 2.5f,
            Cover = RoofCover.Tiles,
            Roof = new Color(0.49f, 0.43f, 0.52f),
            Walls = WallKind.Stone,
            Wall = new Color(0.67f, 0.63f, 0.6f),
            Paint = new Color(0.38f, 0.49f, 0.56f),
            Shutter = new Color(0.38f, 0.49f, 0.56f),
            Chimney = new Chimney(ChimneyKind.None, 0),
            Trinkets =
            [
                new(TrinketKind.Coils, 1, 0, 1.6f, 0.8f)
            ],
            Belongings =
            [
                new(FixtureKind.BasketStack, 5.75f, 1.8f), new(FixtureKind.LongBench, 4.2f, 3.3f, 0, 1.8f), new(FixtureKind.SlateStand, 2.6f, 3.6f, 0.1f, 1, 13),
                new(FixtureKind.Pail, 3, 3.1f, 0, 1, 3), new(FixtureKind.Pail, 5.6f, 0.9f), new(FixtureKind.Tub, 5.75f, -0.5f, 0, 1, 3), new(FixtureKind.Mangle, 5.85f, -1.7f, 1.571f)
            ]
        },
        new(38, "The Bottle House")
        {
            Storey = 2.5f,
            Door = -0.4f,
            Shape = RoofShape.Gable,
            Pitch = 2.6f,
            Cover = RoofCover.Slates,
            Roof = new Color(0.39f, 0.47f, 0.46f),
            Walls = WallKind.Timber,
            Wall = new Color(0.82f, 0.85f, 0.75f),
            Paint = new Color(0.47f, 0.59f, 0.44f),
            Shutter = new Color(0.47f, 0.59f, 0.44f),
            Chimney = new Chimney(ChimneyKind.Round, 4.2f, -0.3f, 1.1f, 0.7f),
            Wings =
            [
                new(WingKind.Glasshouse, new Vector2(-5.95f, -0.4f), new Vector2(1.8f, 1)) { Tall = 1.8f, Roof = RoofShape.Shed, Pitch = 0.75f, Quarter = 3, Overhang = 0.05f },
                new(WingKind.Dormer, new Vector2(-1.9f, 1.35f), new Vector2(0.62f, 0.75f)) { Bottom = 3.1f, Tall = 0.95f, Roof = RoofShape.Barrel, Pitch = 0.4f, Overhang = 0.12f },
                new(WingKind.Dormer, new Vector2(1.9f, 1.35f), new Vector2(0.62f, 0.75f)) { Bottom = 3.1f, Tall = 0.95f, Roof = RoofShape.Barrel, Pitch = 0.4f, Overhang = 0.12f }
            ],
            Trinkets =
            [
                new(TrinketKind.Bunches, 0, -3.2f, 2.1f, 2.8f), new(TrinketKind.Bunches, 0, 2.5f, 2.1f, 2.6f), new(TrinketKind.ShopWindow, 0, -3, 1.04f, 1.4f, 4),
                new(TrinketKind.ShopWindow, 0, 2.75f, 1.04f, 1.4f, 4), new(TrinketKind.Bunches, 1, 0, 2, 2.4f)
            ],
            Belongings =
            [
                new(FixtureKind.FlowerBed, -2.6f, 3.15f, 0, 2, 2), new(FixtureKind.FlowerBed, 2.4f, 3.05f, 0, 2.2f, 2), new(FixtureKind.PotRow, 4.45f, 2.75f, 0, 1, 1),
                new(FixtureKind.Glassware, 5.55f, 0.4f, 1.571f), new(FixtureKind.WateringCan, 0.7f, 3.05f, 0.4f), new(FixtureKind.Doormat, -0.4f, 2.9f, 0, 1, 3),
                new(FixtureKind.ColdFrame, 5.8f, -1.5f), new(FixtureKind.Tub, 5.45f, 1.9f, 0, 0.9f, 4)
            ]
        },
        new(39, "The Schoolhouse")
        {
            Storey = 2.8f,
            Door = -0.2f,
            Shape = RoofShape.Gable,
            Pitch = 2.4f,
            Cover = RoofCover.Slates,
            Roof = new Color(0.46f, 0.44f, 0.51f),
            Walls = WallKind.Boards,
            Wall = new Color(0.65f, 0.39f, 0.34f),
            Paint = new Color(0.32f, 0.41f, 0.46f),
            Shutter = new Color(0.92f, 0.9f, 0.82f),
            Beam = new Color(0.93f, 0.9f, 0.8f),
            Chimney = new Chimney(ChimneyKind.Square, 2.6f, -0.8f, 0.85f, 0.8f),
            Wings =
            [
                new(WingKind.Belfry, new Vector2(-1.6f, 0), new Vector2(0.5f, 0.5f)) { Bottom = 4.85f, Tall = 1.65f, Roof = RoofShape.Hip, Pitch = 0.85f, Overhang = 0.18f },
                new(WingKind.Room, new Vector2(-2.6f, -3.6f), new Vector2(1.4f, 1.1f)) { Tall = 2, Roof = RoofShape.Shed, Pitch = 0.55f, Quarter = 2 }
            ],
            Trinkets =
            [
                new(TrinketKind.Window, 0, -2.2f, 1.45f, 1.05f, 5), new(TrinketKind.Slate, 0, 2.6f, 1.5f, 1.05f), new(TrinketKind.Drawing, 1, 0.4f, 1.6f),
                new(TrinketKind.ChalkMarks, 3, -1.6f, 1)
            ],
            Belongings =
            [
                new(FixtureKind.LongBench, -2.3f, 3.45f, 0, 2), new(FixtureKind.SlateStack, 1.4f, 3.35f, 0, 0.9f, 1), new(FixtureKind.Hopscotch, 2.6f, 3.75f, 1.571f),
                new(FixtureKind.Pail, 0.85f, 3.25f), new(FixtureKind.Doormat, -0.2f, 3.4f, 0, 1, 2), new(FixtureKind.LongBench, 4.15f, -0.4f, 1.571f, 1.8f),
                new(FixtureKind.Planter, -4.2f, 1.6f, -1.571f, 1.4f, 2), new(FixtureKind.Barrel, 4, -2.3f), new(FixtureKind.BirdTable, 4.9f, 1.4f)
            ]
        }
    ];
}
