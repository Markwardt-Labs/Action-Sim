namespace Markwardt.LingeringSky;

/// <summary>The homes on the Planks.</summary>
internal sealed class PlanksHomes
{
    /// <summary>The homes, by their numbers.</summary>
    public IReadOnlyList<Homestead> All { get; } =
    [
        new(41, "First Step")
        {
            Storey = 2.5f,
            Door = 1.1f,
            Shape = RoofShape.Gable,
            Pitch = 2.2f,
            Cover = RoofCover.Shingles,
            Roof = new Color(0.58f, 0.46f, 0.38f),
            Walls = WallKind.Boards,
            Wall = new Color(0.68f, 0.57f, 0.45f),
            Paint = new Color(0.77f, 0.62f, 0.41f),
            Shutter = new Color(0.36f, 0.49f, 0.51f),
            Chimney = new Chimney(ChimneyKind.Pipe, -2.8f, 0.5f, 1.5f, 0.5f),
            Trinkets =
            [
                new(TrinketKind.Tools, 0, -1.35f, 1.5f, 1, 1), new(TrinketKind.Ladder, 3, 0, 1.4f), new(TrinketKind.Coils, 1, 0, 1.6f, 0.8f)
            ],
            Belongings =
            [
                new(FixtureKind.PlankStack, -2.7f, 2.85f), new(FixtureKind.Pail, -1.3f, 2.8f, 0, 1, 1), new(FixtureKind.Winch, 3.6f, 2.95f, 0.1f),
                new(FixtureKind.Doormat, 1.1f, 2.95f, 0, 1, 9), new(FixtureKind.Tub, 2.75f, 2.85f, 0, 0.8f, 2), new(FixtureKind.Chair, -0.6f, 2.8f, 0.2f),
                new(FixtureKind.Cat, -3.9f, 2.8f, 0.5f)
            ]
        },
        new(42, "The Heron's Leg")
        {
            Storey = 2.6f,
            Raise = 1.15f,
            Door = -0.3f,
            Shape = RoofShape.Hip,
            Pitch = 2.3f,
            Cover = RoofCover.Slates,
            Roof = new Color(0.51f, 0.56f, 0.59f),
            Walls = WallKind.Planks,
            Wall = new Color(0.61f, 0.66f, 0.67f),
            Paint = new Color(0.83f, 0.78f, 0.63f),
            Shutter = new Color(0.89f, 0.88f, 0.81f),
            Beam = new Color(0.9f, 0.88f, 0.8f),
            Chimney = new Chimney(ChimneyKind.Pipe, 2.4f, -0.4f, 1.5f, 0.6f),
            Trinkets =
            [
                new(TrinketKind.FieldGlasses, 0, 2.2f, 1.5f), new(TrinketKind.FieldGlasses, 0, 2.75f, 1.5f), new(TrinketKind.NestBoxes, 1, 0, 2, 1.6f),
                new(TrinketKind.Drawing, 0, -2.7f, 1.5f, 0.8f)
            ],
            Belongings =
            [
                new(FixtureKind.Chair, 2, 2.75f, 0.1f, 1, 2), new(FixtureKind.Chair, 2.9f, 2.75f, -0.1f, 1, 2), new(FixtureKind.Telescope, -2, 3.3f, -0.2f),
                new(FixtureKind.Doormat, -0.3f, 2.85f, 0, 1, 2), new(FixtureKind.Tub, -3, 2.75f, 0, 0.8f, 4), new(FixtureKind.Pail, -1.4f, 2.65f)
            ]
        },
        new(43, "The Chart House")
        {
            Floors = 2,
            Storey = 2.55f,
            Door = 1,
            Shape = RoofShape.Hip,
            Pitch = 1.9f,
            Cover = RoofCover.Tiles,
            Roof = new Color(0.43f, 0.5f, 0.51f),
            Walls = WallKind.Boards,
            Wall = new Color(0.84f, 0.8f, 0.67f),
            Paint = new Color(0.36f, 0.44f, 0.48f),
            Shutter = new Color(0.36f, 0.44f, 0.48f),
            Beam = new Color(0.34f, 0.44f, 0.5f),
            Chimney = new Chimney(ChimneyKind.Square, -3, -0.4f, 0.85f, 0.5f),
            Wings =
            [

                new(WingKind.Bay, new Vector2(0.2f, 0), new Vector2(1.25f, 1.05f)) { Bottom = 6.1f, Tall = 1.75f, Roof = RoofShape.Hip, Pitch = 0.8f, Cover = RoofCover.Copper, Overhang = 0.25f }
            ],
            Trinkets =
            [
                new(TrinketKind.ShopWindow, 0, -1.6f, 1.4f, 2.2f, 7), new(TrinketKind.ShopWindow, 3, 0, 1.4f, 1.8f, 7), new(TrinketKind.Drawing, 0, -3.45f, 1.5f, 0.85f),
                new(TrinketKind.Drawing, 1, 0, 1.6f, 1.1f), new(TrinketKind.Sundial, 0, 0.7f, 4, 0.9f)
            ],
            Belongings =
            [
                new(FixtureKind.MapTable, -2.4f, 2.85f), new(FixtureKind.Stand, 2.35f, 2.65f, 0, 1, 1), new(FixtureKind.Doormat, 1, 2.85f, 0, 1, 1),
                new(FixtureKind.Crate, 3.65f, 2.8f, 0.1f, 0.55f), new(FixtureKind.Tub, -3.6f, 2.75f, 0, 0.8f), new(FixtureKind.Telescope, 3, 3.35f, 0.5f)
            ]
        },
        new(44, "Rafe's")
        {
            Storey = 2.55f,
            Door = 0.6f,
            Shape = RoofShape.Gambrel,
            Pitch = 2.4f,
            Cover = RoofCover.Planks,
            Roof = new Color(0.42f, 0.44f, 0.44f),
            Walls = WallKind.Planks,
            Wall = new Color(0.72f, 0.61f, 0.48f),
            Paint = new Color(0.36f, 0.49f, 0.54f),
            Shutter = new Color(0.36f, 0.49f, 0.54f),
            Chimney = new Chimney(ChimneyKind.Pipe, 2.8f, 0.4f, 1.5f, 0.5f),
            Trinkets =
            [
                new(TrinketKind.Drawing, 0, -1.35f, 1.55f, 1.15f), new(TrinketKind.Tools, 0, -2.75f, 1.45f, 0.95f, 1), new(TrinketKind.Oars, 1, 0, 1.8f),
                new(TrinketKind.GreatDoors, 3, 0, 1.14f, 2.4f, 1)
            ],
            Belongings =
            [
                new(FixtureKind.BoatRibs, -5.7f, 0, 0.05f), new(FixtureKind.PlankStack, -2.5f, 3), new(FixtureKind.SawHorse, -5.6f, -2.6f, 0.2f), new(FixtureKind.TarPot, -4.3f, 2.2f),
                new(FixtureKind.Doormat, 0.6f, 3.05f), new(FixtureKind.Pail, 2.5f, 2.95f, 0, 1, 1), new(FixtureKind.Barrel, 3.2f, 3.05f), new(FixtureKind.Crate, -4.5f, -2.1f, 0.3f, 0.6f)
            ],
            Stages = [new Rect2(-7.3f, -3.1f, 3.5f, 6.9f)]
        },
        new(45, "The Lodging House")
        {
            Storey = 2.7f,
            Door = -2.6f,
            Shape = RoofShape.Gable,
            Pitch = 2.6f,
            Cover = RoofCover.Tiles,
            Roof = new Color(0.64f, 0.39f, 0.34f),
            Walls = WallKind.Timber,
            Wall = new Color(0.91f, 0.84f, 0.74f),
            Paint = new Color(0.67f, 0.36f, 0.33f),
            Shutter = new Color(0.42f, 0.5f, 0.58f),
            HasFlowers = false,
            Board = new Vector2(1.3f, 2.3f),
            Chimney = new Chimney(ChimneyKind.Row, 0, -0.5f, 0.9f, 0.6f),
            Wings =
            [
                new(WingKind.Dormer, new Vector2(-2.6f, 1.85f), new Vector2(1, 1.05f)) { Bottom = 2.8f, Tall = 1, Roof = RoofShape.Cross, Pitch = 1.15f, Overhang = 0.22f },
                new(WingKind.Dormer, new Vector2(0, 1.85f), new Vector2(1, 1.05f)) { Bottom = 2.8f, Tall = 1, Roof = RoofShape.Cross, Pitch = 1.15f, Overhang = 0.22f },
                new(WingKind.Dormer, new Vector2(2.6f, 1.85f), new Vector2(1, 1.05f)) { Bottom = 2.8f, Tall = 1, Roof = RoofShape.Cross, Pitch = 1.15f, Overhang = 0.22f }
            ],
            Trinkets =
            [
                new(TrinketKind.SecondDoor, 0, 0.15f, 1.1f, 1, 2), new(TrinketKind.SecondDoor, 0, 2.85f, 1.1f, 1, 1), new(TrinketKind.KeyBoard, 1, 1.6f, 1.5f),
                new(TrinketKind.HandBell, 0, 1.5f, 1.5f, 0.8f)
            ],
            Belongings =
            [
                new(FixtureKind.Pot, -1.75f, 3.05f, 0, 0.9f), new(FixtureKind.Pot, 0.95f, 3.05f, 0, 0.9f), new(FixtureKind.Pot, 3.7f, 3.05f, 0, 0.9f),
                new(FixtureKind.Doormat, -2.6f, 3.1f), new(FixtureKind.Doormat, 0.15f, 3.1f, 0, 1, 2), new(FixtureKind.Doormat, 2.85f, 3.1f, 0, 1, 1),
                new(FixtureKind.SlateStand, -1.25f, 3.6f, 0.2f, 0.9f, 3), new(FixtureKind.LongBench, 1.55f, 3, 0, 0.7f)
            ]
        },
        new(46, "Shell House")
        {
            Storey = 2.45f,
            Door = -0.9f,
            Shape = RoofShape.Hip,
            Pitch = 2.2f,
            Cover = RoofCover.Tiles,
            Roof = new Color(0.81f, 0.63f, 0.58f),
            Walls = WallKind.Plaster,
            Wall = new Color(0.76f, 0.83f, 0.83f),
            Paint = new Color(0.86f, 0.63f, 0.55f),
            Shutter = new Color(0.94f, 0.9f, 0.82f),
            Chimney = new Chimney(ChimneyKind.Pipe, 2.2f, -0.6f, 1.4f, 0.5f),
            Trinkets =
            [
                new(TrinketKind.Shells, 0, 2, 0.75f, 2), new(TrinketKind.Shells, 0, -2.6f, 0.8f, 1.3f), new(TrinketKind.Shells, 0, -2.6f, 1.35f, 1.3f),
                new(TrinketKind.Shells, 1, 0, 0.8f, 4.6f), new(TrinketKind.Shells, 1, 0, 1.35f, 4.6f), new(TrinketKind.Shells, 3, 0, 0.8f, 4.6f),
                new(TrinketKind.Shells, 3, 0, 1.35f, 4.6f), new(TrinketKind.Chime, 0, 2.2f, 1.95f), new(TrinketKind.Chime, 0, 2.75f, 1.9f, 0.8f), new(TrinketKind.Chime, 1, 2, 2)
            ],
            Belongings =
            [
                new(FixtureKind.Glassware, 2.4f, 3.05f), new(FixtureKind.Pail, 1.4f, 3, 0, 1, 2), new(FixtureKind.Pail, -2.6f, 3), new(FixtureKind.Doormat, -0.9f, 3.05f, 0, 1, 5),
                new(FixtureKind.Tub, -3.16f, 3.16f, 0, 0.8f, 4), new(FixtureKind.Chair, 0.7f, 3.12f, -0.2f)
            ]
        },
        new(47, "Duck House")
        {
            Half = new Vector2(3.1f, 2.4f),
            Storey = 2.3f,
            Door = -1.2f,
            Shape = RoofShape.Saltbox,
            Pitch = 2.1f,
            Drop = 0.55f,
            Cover = RoofCover.Shingles,
            Roof = new Color(0.64f, 0.51f, 0.44f),
            Walls = WallKind.Boards,
            Wall = new Color(0.54f, 0.65f, 0.6f),
            Paint = new Color(0.84f, 0.7f, 0.43f),
            Shutter = new Color(0.84f, 0.7f, 0.43f),
            Beam = new Color(0.95f, 0.9f, 0.76f),
            Chimney = new Chimney(ChimneyKind.Square, 2, 0.3f, 0.8f, 0.5f),
            Trinkets =
            [
                new(TrinketKind.Cloths, 1, 0, 1.8f, 3, 1), new(TrinketKind.Window, 0, 1.6f, 1.35f, 0.9f, 9)
            ],
            Belongings =
            [
                new(FixtureKind.HungLine, 2.05f, 3.55f, 0, 1.9f, 2), new(FixtureKind.Chair, 0.55f, 2.8f, 0.2f, 1, 1), new(FixtureKind.DuckHouse, 5.4f, 0.6f, -0.4f),
                new(FixtureKind.BasketStack, 2.75f, 2.75f, 0, 0.5f, 1), new(FixtureKind.Doormat, -1.2f, 2.85f, 0, 1, 3), new(FixtureKind.Tub, -2.7f, 2.75f, 0, 0.8f, 3),
                new(FixtureKind.Pail, 1.35f, 2.75f), new(FixtureKind.WateringCan, -2.05f, 2.7f, 0, 1, 1)
            ]
        },
        new(48, "The Tall House")
        {
            Half = new Vector2(2.6f, 2.55f),
            Floors = 3,
            Storey = 2.4f,
            Door = -0.6f,
            Shape = RoofShape.Gable,
            Pitch = 3.3f,
            Cover = RoofCover.Slates,
            Roof = new Color(0.31f, 0.33f, 0.39f),
            Walls = WallKind.Boards,
            Wall = new Color(0.35f, 0.38f, 0.41f),
            Paint = new Color(0.29f, 0.32f, 0.37f),
            Shutter = new Color(0.25f, 0.28f, 0.33f),
            Beam = new Color(0.5f, 0.52f, 0.52f),
            IsShut = true,
            Chimney = new Chimney(ChimneyKind.Pipe, 1.7f, -0.5f, 1.5f, 0.5f),
            Trinkets =
            [
                new(TrinketKind.LanternRow, 0, 1.65f, 2.15f, 1.6f), new(TrinketKind.Rods, 1, 0, 1.4f, 1.05f), new(TrinketKind.Traps, 3, 0.8f, 1.6f), new(TrinketKind.Traps, 3, -0.8f, 1.6f)
            ],
            Belongings =
            [
                new(FixtureKind.EelTraps, 1.75f, 3), new(FixtureKind.Ducks, 0.35f, 3.35f, 0.3f), new(FixtureKind.Ducks, -2.35f, 3.1f, -0.4f), new(FixtureKind.Pail, 2.55f, 3),
                new(FixtureKind.Doormat, -0.6f, 2.95f, 0, 1, 2), new(FixtureKind.Stand, 0.75f, 2.85f, 0, 1, 1)
            ]
        },
        new(49, "The Organ Pipes")
        {
            Storey = 2.6f,
            Door = 0,
            Shape = RoofShape.Barrel,
            Pitch = 2.1f,
            Cover = RoofCover.Copper,
            Roof = new Color(0.59f, 0.64f, 0.63f),
            Walls = WallKind.Planks,
            Wall = new Color(0.58f, 0.43f, 0.38f),
            Paint = new Color(0.83f, 0.7f, 0.48f),
            Shutter = new Color(0.38f, 0.29f, 0.29f),
            Beam = new Color(0.86f, 0.7f, 0.42f),
            Chimney = new Chimney(ChimneyKind.None, 0),
            Trinkets =
            [
                new(TrinketKind.Horn, 3, 1, 1.7f, 1.4f), new(TrinketKind.RoundWindow, 1, 0, 1.6f, 1.2f), new(TrinketKind.RoundWindow, 3, -0.8f, 1.6f),
                new(TrinketKind.Tools, 1, -1.75f, 1.4f, 0.8f, 1)
            ],
            Belongings =
            [
                new(FixtureKind.OrganPipes, -2.15f, 3.1f, 0, 1.9f), new(FixtureKind.OrganPipes, 2.2f, 3.08f, 0, 1.1f, 1), new(FixtureKind.MusicStand, -0.95f, 3.3f, 0.2f),
                new(FixtureKind.Doormat, 0, 3.15f, 0, 1, 6), new(FixtureKind.Crate, -3.1f, 3.7f, 0.1f, 0.5f)
            ]
        },
        new(50, "Middle House")
        {
            Storey = 2.6f,
            Door = 0,
            Shape = RoofShape.HalfHip,
            Pitch = 2.1f,
            Cover = RoofCover.Slates,
            Roof = new Color(0.45f, 0.54f, 0.59f),
            Walls = WallKind.Boards,
            Wall = new Color(0.93f, 0.92f, 0.88f),
            Paint = new Color(0.7f, 0.33f, 0.31f),
            Shutter = new Color(0.35f, 0.46f, 0.58f),
            Beam = new Color(0.76f, 0.3f, 0.28f),
            HasFlowers = true,
            Chimney = new Chimney(ChimneyKind.Square, -2.4f, 0, 0.85f, 0.6f),
            Trinkets =
            [
                new(TrinketKind.StripedPole, 0, -1.35f, 1.55f, 1.2f), new(TrinketKind.Mirror, 0, -2.2f, 1.6f, 1.1f), new(TrinketKind.Lettering, 0, -2.4f, 2.2f, 1.2f, 2)
            ],
            Belongings =
            [
                new(FixtureKind.Chair, -2.2f, 2.95f, 0, 1, 3), new(FixtureKind.Planter, 2.5f, 2.65f, 0, 1.4f), new(FixtureKind.Pot, 1.35f, 2.7f, 0, 0.9f),
                new(FixtureKind.Pot, -3.1f, 2.75f, 0, 0.9f), new(FixtureKind.Doormat, 0, 2.85f), new(FixtureKind.Stand, -1.35f, 2.7f), new(FixtureKind.Pail, 3.3f, 3.25f, 0, 1, 3)
            ]
        },
        new(51, "Far Corner")
        {
            Storey = 2.5f,
            Door = -0.2f,
            Shape = RoofShape.Shed,
            Pitch = 2,
            Overhang = 0.35f,
            Cover = RoofCover.Shingles,
            Roof = new Color(0.63f, 0.58f, 0.57f),
            Walls = WallKind.Boards,
            Wall = new Color(0.84f, 0.67f, 0.45f),
            Sides = [new Color(0.87f, 0.71f, 0.49f), new Color(0.46f, 0.59f, 0.63f), new Color(0.71f, 0.45f, 0.43f), new Color(0.57f, 0.62f, 0.47f)],
            Paint = new Color(0.4f, 0.39f, 0.53f),
            Shutter = new Color(0.94f, 0.92f, 0.86f),
            Beam = new Color(0.95f, 0.92f, 0.84f),
            HasShutters = false,
            Chimney = new Chimney(ChimneyKind.Pipe, 2.2f, -1.8f, 1.5f, 0.4f),
            Trinkets =
            [
                new(TrinketKind.Canvas, 0, -1.7f, 1.55f, 1.05f, 1), new(TrinketKind.Canvas, 1, 1.2f, 1.6f, 1.1f, 2), new(TrinketKind.Canvas, 1, -0.4f, 1.6f, 1.1f, 3),
                new(TrinketKind.Canvas, 3, 0.8f, 1.6f, 1.1f, 4)
            ],
            Belongings =
            [
                new(FixtureKind.HungLine, -1.95f, 3.75f, 0, 1.8f, 5), new(FixtureKind.Easel, 1.75f, 3.5f, -0.3f, 1, 5), new(FixtureKind.Chair, 2.65f, 2.93f, 0, 1, 2),
                new(FixtureKind.Pail, 1.4f, 2.9f, 0, 1, 2), new(FixtureKind.Doormat, -0.2f, 3, 0, 1, 3), new(FixtureKind.Tub, -2.6f, 3.05f, 0, 0.8f, 1),
                new(FixtureKind.Pot, -1.3f, 2.9f, 0, 0.8f)
            ]
        },
        new(52, "The Bell Buoy")
        {
            Storey = 2.55f,
            Door = -0.9f,
            Shape = RoofShape.Hip,
            Pitch = 3.1f,
            Cover = RoofCover.Shingles,
            Roof = new Color(0.71f, 0.38f, 0.33f),
            Walls = WallKind.Boards,
            Wall = new Color(0.93f, 0.91f, 0.84f),
            Paint = new Color(0.66f, 0.34f, 0.31f),
            Shutter = new Color(0.66f, 0.34f, 0.31f),
            Beam = new Color(0.72f, 0.32f, 0.28f),
            Chimney = new Chimney(ChimneyKind.Pipe, 2, 0.8f, 1.4f, -0.9f),
            Trinkets =
            [
                new(TrinketKind.Buoys, 1, 0, 1.6f, 1.4f), new(TrinketKind.Buoys, 3, 0.4f, 1.6f, 1.3f, 2), new(TrinketKind.LanternRow, 0, -2.4f, 1.95f, 0.8f),
                new(TrinketKind.Coils, 3, -1.3f, 1.6f, 0.7f)
            ],
            Belongings =
            [
                new(FixtureKind.GreatBell, 2.2f, 3.15f), new(FixtureKind.Buoy, -2.75f, 3.1f, 0, 0.9f), new(FixtureKind.Buoy, -2.05f, 3, 0.6f, 0.75f, 2),
                new(FixtureKind.Pail, 1.05f, 2.95f, 0, 1, 1), new(FixtureKind.Doormat, -0.9f, 3), new(FixtureKind.Cat, 0.65f, 3, 0.3f, 1, 1)
            ]
        },
        new(53, "Rail End")
        {
            Half = new Vector2(2.1f, 1.65f),
            Storey = 3,
            Door = -0.42f,
            Shape = RoofShape.Hip,
            Pitch = 1.5f,
            Overhang = 0.3f,
            Cover = RoofCover.Shingles,
            Roof = new Color(0.55f, 0.5f, 0.43f),
            Walls = WallKind.Planks,
            Wall = new Color(0.8f, 0.74f, 0.64f),
            Paint = new Color(0.43f, 0.49f, 0.45f),
            Shutter = new Color(0.43f, 0.49f, 0.45f),
            HasShutters = false,
            Chimney = new Chimney(ChimneyKind.Pipe, 1.2f, -0.5f, 1.4f, 0.5f),
            Wings =
            [
                new(WingKind.Porch, new Vector2(0, 0.35f), new Vector2(3.2f, 2.75f)) { Tall = 2.1f, Roof = RoofShape.Hip, Pitch = 0.95f, Overhang = 0.2f }
            ],
            Trinkets =
            [
                new(TrinketKind.Tools, 1, 0, 1.35f, 0.9f, 1), new(TrinketKind.HandBell, 3, 0, 1.7f, 0.8f)
            ],
            Belongings =
            [
                new(FixtureKind.Staves, 2.7f, 0.2f, 1.571f, 1.6f), new(FixtureKind.Doormat, -0.42f, 2.1f, 0, 1, 4), new(FixtureKind.Tub, 2.3f, 2.05f, 0, 0.8f, 1),
                new(FixtureKind.Pail, 1.55f, 2, 0, 1, 1), new(FixtureKind.Cat, -1.7f, 2.15f, 0.4f, 1, 2), new(FixtureKind.Planter, -2.75f, -0.2f, -1.571f, 1.2f, 2)
            ]
        },
        new(54, "The Chandlery")
        {
            Storey = 3.02f,
            Shape = RoofShape.Gambrel,
            Pitch = 2.6f,
            Cover = RoofCover.Slates,
            Roof = new Color(0.35f, 0.44f, 0.49f),
            Walls = WallKind.Boards,
            Wall = new Color(0.57f, 0.38f, 0.32f),
            Paint = new Color(0.32f, 0.45f, 0.45f),
            Shutter = new Color(0.32f, 0.45f, 0.45f),
            Beam = new Color(0.86f, 0.8f, 0.66f),
            Board = new Vector2(-2.2f, 2.6f),
            Chimney = new Chimney(ChimneyKind.Pipe, 2.4f, -0.6f, 1.6f, 0.5f),
            Trinkets =
            [
                new(TrinketKind.Sign, 0, 1.75f, 2.5f, 0.95f, 3), new(TrinketKind.LanternRow, 0, -2.3f, 2.15f, 1.5f), new(TrinketKind.Coils, 1, 1.2f, 1.6f, 0.9f),
                new(TrinketKind.Coils, 1, -0.4f, 1.6f, 0.9f, 1), new(TrinketKind.Buoys, 3, 0, 1.6f, 1.2f, 1), new(TrinketKind.Floats, 0, 2.95f, 1.6f, 0.8f),
                new(TrinketKind.NetDrape, 2, 0, 1.7f, 2.4f)
            ],
            Belongings =
            [
                new(FixtureKind.RopeStack, 2, 3.15f, 0, 0.8f), new(FixtureKind.Barrel, 2.85f, 3.1f), new(FixtureKind.Crate, -2.85f, 3.05f, 0.1f, 0.55f),
                new(FixtureKind.Doormat, 0, 3.15f, 0, 1, 3), new(FixtureKind.Pail, 1.35f, 2.95f, 0, 1, 2)
            ]
        }
    ];
}
