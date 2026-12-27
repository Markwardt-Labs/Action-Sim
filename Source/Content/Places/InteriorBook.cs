namespace Markwardt.LingeringSky;

/// <summary>Knows how every room is furnished whose door stands open.</summary>
internal sealed class InteriorBook
{
    /// <summary>Furnishes the rooms.</summary>
    public InteriorBook()
        => rooms = new()
        {
            [HouseUse.WaitingRoom] = Waiting,
            [HouseUse.GoodsShed] = Goods,
            [HouseUse.Ferry] = Ferry,
            [HouseUse.Bakery] = Bakery,
            [HouseUse.Post] = Post,
            [HouseUse.Lodging] = Lodging,
            [HouseUse.WashHouse] = Wash,
            [HouseUse.Chandlery] = Chandlery
        };

    private readonly Dictionary<HouseUse, Interior> rooms;
    private readonly float right = MathF.PI * 0.5f;
    private readonly float left = -MathF.PI * 0.5f;
    private readonly Color cream = new(0.93f, 0.86f, 0.71f);
    private readonly Color oak = new(0.62f, 0.45f, 0.31f);
    private readonly Color walnut = new(0.47f, 0.34f, 0.27f);

    /// <summary>The chandlery as it is remembered at the end of the folded walks. It is larger than the one in town.</summary>
    public Interior Folded => new()
    {
        Lining = Lining.Boards,
        Wall = new(0.63f, 0.56f, 0.46f),
        Trim = walnut,
        Floor = new(0.58f, 0.46f, 0.36f),
        Ceiling = new(0.5f, 0.39f, 0.31f),
        Lamps = [new(-2, 1.4f), new(2.2f, -0.6f)],
        Windows = [new(0, 3.3f, 1.55f), new(0, -3.3f, 1.55f), new(1, -1.2f, 1.6f), new(3, 1.2f, 1.6f)],
        Hangings =
        [
            new(TrinketKind.Tools, 2, -2.3f, 1.65f, 0.9f), new(TrinketKind.Coils, 2, 2.2f, 1.9f), new(TrinketKind.Oars, 1, 1.4f, 2.1f), new(TrinketKind.Floats, 3, -1.2f, 1.6f, 1.1f), new(TrinketKind.Barometer, 2, 3.5f, 1.65f)
        ],
        Things =
        [
            new(FixtureKind.Counter, 2, 0, 3.56f, 1, 2), new(FixtureKind.Shelf, 2, 0, 0.06f, 2.4f, 3) { Up = 1.5f }, new(FixtureKind.Clutter, 1, 1.8f, 1.1f) { Turn = -1.2f }, new(FixtureKind.Barrel, 3, -1.8f, 0.9f),
            new(FixtureKind.RopeReels, 2, 2.3f, 0.3f), new(FixtureKind.Anchor, 2, -3.7f, 0.5f), new(FixtureKind.OilCans, 2, 3.8f, 0.3f), new(FixtureKind.RopeStack, 3, 0.1f, 0.5f), new(FixtureKind.Chest, 2, -1, 0.3f),
            new(FixtureKind.Overhead, 2, -2.6f, 1.5f, 1, 1) { IsHung = true }, new(FixtureKind.Overhead, 2, 2.6f, 1.9f, 1, 3) { IsHung = true }, new(FixtureKind.Stool, 2, 0.9f, 2.4f)
        ]
    };

    /// <summary>The boathouse on the bed of the mere.</summary>
    public Interior Boathouse => new()
    {
        Lining = Lining.Boards,
        Wall = new(0.58f, 0.52f, 0.43f),
        Trim = walnut,
        Floor = new(0.55f, 0.46f, 0.37f),
        Ceiling = new(0.46f, 0.37f, 0.3f),
        Lamps = [new(-3.4f, 1), new(3.6f, 1)],
        Windows = [new(2, -5.6f, 1.8f), new(2, 5.6f, 1.8f), new(1, 0, 1.8f), new(3, 0, 1.8f)],
        Hangings =
        [
            new(TrinketKind.Tools, 2, -2.9f, 1.7f), new(TrinketKind.Tools, 2, 2.9f, 1.7f, 1, 1), new(TrinketKind.Coils, 2, 0, 2.3f, 1.2f), new(TrinketKind.Oars, 3, 2.7f, 2.2f, 1.3f), new(TrinketKind.Oars, 1, -2.7f, 2.2f, 1.3f),
            new(TrinketKind.NetDrape, 3, -2.6f, 1.9f, 2), new(TrinketKind.Floats, 1, 2.2f, 1.8f, 1.2f), new(TrinketKind.LanternRow, 2, 0, 1.6f, 1.3f)
        ],
        Things =
        [
            new(FixtureKind.Workbench, 2, 0, 1.76f), new(FixtureKind.Boat, 2, -4.8f, 3.56f), new(FixtureKind.Clutter, 2, 5.6f, 1.56f) { Turn = 0.4f }, new(FixtureKind.Barrel, 2, 4.2f, 1.16f), new(FixtureKind.Barrel, 2, 3.4f, 0.7f),
            new(FixtureKind.RopeReels, 2, 1.65f, 0.32f), new(FixtureKind.PlankStack, 1, 2.6f, 0.5f), new(FixtureKind.SawHorse, 1, -0.2f, 1), new(FixtureKind.OilCans, 2, -1.9f, 0.32f), new(FixtureKind.Chest, 2, -3.1f, 0.32f),
            new(FixtureKind.RopeStack, 3, 1.4f, 0.55f), new(FixtureKind.EelTraps, 2, 6.8f, 0.5f), new(FixtureKind.Stool, 2, 0.9f, 2.6f), new(FixtureKind.Overhead, 2, 2.4f, 2.4f, 1, 1) { IsHung = true },
            new(FixtureKind.Overhead, 2, -1.6f, 3, 1.4f, 3) { IsHung = true }, new(FixtureKind.Overhead, 2, 5.4f, 3, 1.2f, 1) { IsHung = true }
        ]
    };

    // Whoever waits for a train that comes tomorrow has long made themselves at home: the booth on the left, the fire at the back, things nobody has asked for on the right.
    private Interior Waiting => new()
    {
        Lining = Lining.Paper,
        Wall = new(0.86f, 0.78f, 0.58f),
        Panel = new(0.36f, 0.47f, 0.43f),
        Trim = new(0.45f, 0.31f, 0.24f),
        Floor = new(0.66f, 0.48f, 0.34f),
        Ceiling = new(0.76f, 0.69f, 0.56f),
        Curtain = new(0.68f, 0.3f, 0.26f),
        HasShades = true,
        Lamps = [new(-4.3f, 0.3f), new(0.1f, 0.3f), new(5.9f, 0.7f)],
        Windows = [new(0, -5.95f, 1.65f, 2.1f, 1.5f) { IsBare = true }, new(0, -3, 1.77f, 0.86f, 1.1f), new(0, 4.6f, 1.77f, 0.86f, 1.1f), new(2, -4.95f, 1.78f, 0.9f, 1.05f), new(2, 2.7f, 1.78f, 0.8f, 1.05f), new(1, -0.4f, 1.78f, 0.95f, 1.1f)],
        Hangings =
        [
            new(TrinketKind.Placard, 2, 4.4f, 2.08f, 1.5f, 1), new(TrinketKind.RouteMap, 2, -2.35f, 1.86f), new(TrinketKind.Poster, 2, 1.05f, 1.86f), new(TrinketKind.Poster, 2, 1.85f, 1.86f, 1, 1), new(TrinketKind.Sconce, 2, 0.4f, 1.9f),
            new(TrinketKind.Sconce, 2, -1.38f, 1.9f), new(TrinketKind.Sconce, 2, 5.5f, 2.05f), new(TrinketKind.Timetable, 0, -1.6f, 1.86f), new(TrinketKind.Poster, 0, -4.15f, 1.86f, 1, 2), new(TrinketKind.CoatPegs, 3, -2.15f, 1.7f, 1),
            new(TrinketKind.Print, 1, -2.2f, 1.75f), new(TrinketKind.Barometer, 1, 0.65f, 1.75f), new(TrinketKind.Print, 1, 1.35f, 1.8f, 1, 1), new(TrinketKind.Notes, 0, 6.2f, 1.75f)
        ],
        Things =
        [
            new(FixtureKind.TicketBooth, 3, 0, 0.77f), new(FixtureKind.Bookcase, 2, -6.65f, 0.18f, 1, 1), new(FixtureKind.Desk, 2, -4.95f, 0.36f), new(FixtureKind.Chair, 2, -4.85f, 1.02f, 1, 2) { Turn = MathF.PI + 0.3f },
            new(FixtureKind.Regulator, 2, -3.7f, 0) { Up = 1.05f }, new(FixtureKind.Settle, 2, -2.35f, 0.28f, 1.9f), new(FixtureKind.Stove, 2, -0.5f, 0.42f), new(FixtureKind.Scuttle, 2, 0.12f, 0.3f), new(FixtureKind.Rug, 2, -0.5f, 1.75f, 1.35f),
            new(FixtureKind.Settle, 2, 1.45f, 0.28f, 1.9f), new(FixtureKind.LeafyPot, 2, 2.85f, 0.32f), new(FixtureKind.Shelf, 2, 4.4f, 0.06f, 1.8f, 4) { Up = 1.35f }, new(FixtureKind.Luggage, 2, 4.05f, 0.24f, 1, 2),
            new(FixtureKind.Stand, 2, 5, 0.26f), new(FixtureKind.Bookcase, 2, 6.3f, 0.18f, 1, 2), new(FixtureKind.Sideboard, 1, -0.4f, 0.25f), new(FixtureKind.LeafyPot, 1, 1.25f, 0.4f, 1.2f, 1),
            new(FixtureKind.WindowSeat, 0, -5.95f, 0.26f, 2.3f), new(FixtureKind.Cat, 0, -6.55f, 0.27f, 1, 1) { Up = 0.52f, Turn = 0.6f }, new(FixtureKind.NewsRack, 0, -4.15f, 0.22f), new(FixtureKind.Settle, 0, -2.25f, 0.28f, 2.2f),
            new(FixtureKind.Luggage, 0, -1.45f, 0.85f, 0.8f, 2) { Turn = 0.3f }, new(FixtureKind.Luggage, 0, 4.7f, 0.36f), new(FixtureKind.LuggageScale, 0, 5.75f, 0.38f), new(FixtureKind.HandTruck, 0, 6.6f, 0.28f),
            new(FixtureKind.Rug, 0, -5, 1.95f, 1.35f, 1), new(FixtureKind.Rug, 0, 1.5f, 0.75f, 0.9f, 2)
        ]
    };

    private Interior Goods => new()
    {
        Lining = Lining.Boards,
        Wall = new(0.66f, 0.56f, 0.44f),
        Trim = walnut,
        Floor = new(0.56f, 0.46f, 0.37f),
        Ceiling = new(0.5f, 0.4f, 0.32f),
        Lamps = [new(-2, 0.2f), new(2.3f, 0.2f)],
        Windows = [new(1, 0, 1.65f, 0.8f, 0.9f), new(3, 1, 1.65f, 0.8f, 0.9f)],
        Hangings =
        [
            new(TrinketKind.Placard, 2, 0, 2.15f, 1.9f, 2), new(TrinketKind.Tally, 1, -1.35f, 1.65f), new(TrinketKind.Tools, 3, -1.2f, 1.6f, 0.9f), new(TrinketKind.LanternRow, 0, -3.2f, 1.7f, 1.3f), new(TrinketKind.Brooms, 0, 3.1f, 1.4f, 0.9f),
            new(TrinketKind.Coils, 2, -2.9f, 2, 1)
        ],
        Things =
        [
            new(FixtureKind.Stack, 2, 2.6f, 0.62f), new(FixtureKind.Luggage, 2, 1.25f, 0.34f, 1, 3), new(FixtureKind.Churns, 2, 0, 0.36f), new(FixtureKind.Sacks, 2, -1.3f, 0.4f), new(FixtureKind.Crate, 2, -2.6f, 0.5f), new(FixtureKind.Crate, 2, -3.7f, 0.6f, 1.1f) { Turn = 0.12f },
            new(FixtureKind.Crate, 2, -2.65f, 0.48f, 0.6f) { Up = 0.9f, Turn = 0.4f }, new(FixtureKind.Trolley, 3, -1.1f, 1) { Turn = left }, new(FixtureKind.Desk, 1, 0, 0.36f, 1, 1), new(FixtureKind.Stool, 1, 0.1f, 0.98f), new(FixtureKind.Barrel, 1, 1.75f, 0.45f),
            new(FixtureKind.LuggageScale, 0, -1.6f, 0.4f), new(FixtureKind.HandTruck, 0, -2.4f, 0.28f), new(FixtureKind.Luggage, 0, -3.5f, 0.36f), new(FixtureKind.Overhead, 2, -3.4f, 1.6f, 1, 1) { IsHung = true }, new(FixtureKind.Pail, 0, 3.9f, 0.4f)
        ]
    };

    private Interior Ferry => new()
    {
        Wall = new(0.8f, 0.82f, 0.74f),
        Panel = new(0.4f, 0.55f, 0.6f),
        Trim = walnut,
        Floor = oak,
        Ceiling = new(0.62f, 0.5f, 0.39f),
        Curtain = new(0.86f, 0.62f, 0.36f),
        Lamps = [new(-2.2f, 1), new(2, 0.4f)],
        Windows = [new(0, 3.2f, 1.35f, 0.8f, 0.99f) { IsSet = true }, new(0, -3.6f, 1.35f, 0.8f, 0.99f) { IsSet = true }, new(1, -0.9f, 1.5f), new(2, 1.2f, 1.5f), new(2, -2.5f, 1.55f)],
        Hangings =
        [
            new(TrinketKind.Oars, 3, -1.5f, 1.95f), new(TrinketKind.Print, 2, 3.2f, 1.75f, 0.9f, 1), new(TrinketKind.CoatPegs, 1, 1.35f, 1.6f, 1), new(TrinketKind.Barometer, 3, -0.15f, 1.6f), new(TrinketKind.Placard, 0, -1.8f, 1.95f, 1.1f, 3),
            new(TrinketKind.MugHooks, 2, -1.62f, 1.55f, 0.48f)
        ],
        Things =
        [
            new(FixtureKind.Fireplace, 3, 1.2f, 0.25f, 2.5f), new(FixtureKind.Scuttle, 3, 0.1f, 0.35f), new(FixtureKind.Chair, 3, 0.05f, 1.15f, 1, 1) { Turn = MathF.PI - 0.75f }, new(FixtureKind.Rug, 3, 1.15f, 1.3f, 1.05f, 1), new(FixtureKind.Chest, 3, -1.55f, 0.3f),
            new(FixtureKind.Table, 0, 2.3f, 1.2f), new(FixtureKind.Chair, 0, 1.45f, 1.25f) { Turn = right }, new(FixtureKind.Chair, 0, 3.15f, 1.15f) { Turn = left }, new(FixtureKind.Sideboard, 2, -2.5f, 0.25f, 1, 1), new(FixtureKind.Dresser, 2, -0.55f, 0.24f),
            new(FixtureKind.Cot, 2, 3.2f, 1.08f), new(FixtureKind.Nightstand, 2, 2.4f, 0.22f), new(FixtureKind.RopeStack, 0, -3.6f, 0.55f), new(FixtureKind.LeafyPot, 0, -2.5f, 0.35f), new(FixtureKind.Rug, 2, 1.7f, 1.6f, 0.9f, 2),
            new(FixtureKind.Cat, 3, 1.75f, 1.2f, 1, 3) { Turn = 0.5f }, new(FixtureKind.Overhead, 0, -3.4f, 0.8f, 0.9f, 1) { IsHung = true }
        ]
    };

    private Interior Bakery => new()
    {
        Wall = new(0.95f, 0.84f, 0.64f),
        Panel = new(0.78f, 0.48f, 0.34f),
        Trim = new(0.52f, 0.36f, 0.27f),
        Floor = new(0.74f, 0.66f, 0.56f),
        IsFlagged = true,
        Ceiling = new(0.66f, 0.52f, 0.39f),
        Curtain = new(0.92f, 0.88f, 0.76f),
        HasShades = true,
        Lamps = [new(-2.7f, 0.9f), new(1.9f, 0.6f)],
        Windows = [new(0, -3.6f, 1.4f, 1.5f, 1.15f) { IsSet = true }, new(0, 3.4f, 1.35f, 1.5f, 1.15f) { IsSet = true }, new(1, 1.7f, 1.6f), new(3, -0.9f, 1.6f)],
        Hangings =
        [
            new(TrinketKind.Utensils, 2, 1.4f, 1.7f, 0.8f), new(TrinketKind.Placard, 2, -3.7f, 2, 1.4f, 4), new(TrinketKind.PlateRail, 3, 1.2f, 1.75f, 1.6f), new(TrinketKind.Pans, 1, -0.4f, 1.8f, 1.4f), new(TrinketKind.Print, 3, -2.2f, 1.7f, 0.75f, 2),
            new(TrinketKind.Notes, 0, -1.7f, 1.65f, 0.9f)
        ],
        Things =
        [
            new(FixtureKind.Oven, 2, 3.2f, 0.74f), new(FixtureKind.Counter, 2, -0.6f, 2.81f, 1.1f), new(FixtureKind.Shelf, 2, -1.7f, 0.06f, 2, 0) { Up = 1.45f }, new(FixtureKind.KneadingTable, 2, -1.7f, 0.4f), new(FixtureKind.Clutter, 2, -4, 0.55f, 1, 3),
            new(FixtureKind.BreadRack, 3, 1, 0.28f), new(FixtureKind.Cupboard, 2, 0.4f, 0.27f, 1, 1), new(FixtureKind.Wood, 1, 0.1f, 0.4f), new(FixtureKind.Table, 0, 3.6f, 1.15f), new(FixtureKind.Stool, 0, 2.7f, 1), new(FixtureKind.Stool, 0, 4.45f, 1.1f),
            new(FixtureKind.Baskets, 0, -3, 0.5f), new(FixtureKind.WindowSeat, 0, -4.1f, 0.26f, 1.3f), new(FixtureKind.SlateStand, 0, -1.6f, 0.35f, 1, 12), new(FixtureKind.Overhead, 2, -1.7f, 1) { IsHung = true }, new(FixtureKind.Overhead, 2, 0.6f, 1, 1, 4) { IsHung = true },
            new(FixtureKind.Pail, 2, 1.45f, 0.45f, 1, 3), new(FixtureKind.Cat, 3, -2, 0.4f, 1, 2) { Turn = 0.3f }, new(FixtureKind.Rug, 0, 0, 1.15f, 1, 3)
        ]
    };

    private Interior Post => new()
    {
        Lining = Lining.Paper,
        Wall = new(0.74f, 0.79f, 0.72f),
        Panel = new(0.53f, 0.31f, 0.27f),
        Trim = walnut,
        Floor = oak,
        Ceiling = new(0.76f, 0.7f, 0.58f),
        Curtain = new(0.36f, 0.45f, 0.56f),
        HasShades = true,
        Lamps = [new(0, 0.8f), new(0, -1.7f)],
        Windows = [new(1, 1.35f, 1.8f, 0.8f, 1), new(3, -1.35f, 1.8f, 0.8f, 1)],
        Hangings =
        [
            new(TrinketKind.RouteMap, 1, -1.5f, 1.8f, 1), new(TrinketKind.Notes, 0, 2.66f, 1.65f, 0.9f), new(TrinketKind.Poster, 0, -2.5f, 1.8f, 1, 3), new(TrinketKind.Poster, 0, -1.65f, 1.8f, 0.9f, 1), new(TrinketKind.Print, 3, 1.55f, 1.8f, 0.9f),
            new(TrinketKind.Placard, 2, 0, 2.35f, 1.3f, 5)
        ],
        Things =
        [
            new(FixtureKind.Counter, 2, 0, 2.18f, 1, 1), new(FixtureKind.SortingRack, 2, 0, 0.19f), new(FixtureKind.MailSacks, 2, 2.1f, 0.33f), new(FixtureKind.MailSacks, 2, -2.2f, 0.33f, 1, 1), new(FixtureKind.Desk, 3, 1.55f, 0.36f, 1, 1),
            new(FixtureKind.Regulator, 3, 0.35f, 0) { Up = 1.1f }, new(FixtureKind.Settle, 1, 1.3f, 0.28f, 1.5f), new(FixtureKind.NewsRack, 3, -0.75f, 0.23f), new(FixtureKind.LeafyPot, 3, -1.7f, 0.35f, 1, 1), new(FixtureKind.LuggageScale, 1, -0.15f, 0.4f),
            new(FixtureKind.Luggage, 0, -1.9f, 0.4f, 1, 3), new(FixtureKind.Rug, 0, 0, 1, 1), new(FixtureKind.Stool, 3, 1.3f, 0.98f)
        ]
    };

    // The heroes live here, above the ropes.
    private Interior Lodging => new()
    {
        Wall = cream,
        Panel = new(0.5f, 0.56f, 0.43f),
        Trim = new(0.5f, 0.36f, 0.27f),
        Floor = oak,
        Ceiling = new(0.66f, 0.54f, 0.42f),
        Curtain = new(0.5f, 0.6f, 0.66f),
        Lamps = [new(-1.9f, 0.9f), new(2, 0.7f)],
        Windows = [new(2, 2.55f, 1.7f), new(2, -2.6f, 1.7f), new(3, 0.55f, 1.7f)],
        Hangings =
        [
            new(TrinketKind.Quilt, 2, 0.35f, 1.75f, 1), new(TrinketKind.CoatPegs, 0, -1.75f, 1.65f, 1.05f), new(TrinketKind.Mirror, 0, -3, 1.65f), new(TrinketKind.Print, 1, -0.9f, 1.8f, 1, 2), new(TrinketKind.Drawing, 0, 3, 1.75f, 0.9f),
            new(TrinketKind.Print, 1, 0.2f, 1.75f, 0.8f, 1), new(TrinketKind.PlateRail, 3, -1.7f, 1.7f, 0.9f)
        ],
        Things =
        [
            new(FixtureKind.Cot, 2, 3.4f, 1.08f), new(FixtureKind.Nightstand, 2, 2.55f, 0.22f), new(FixtureKind.Cot, 2, 1.7f, 1.08f), new(FixtureKind.Cot, 2, -3.4f, 1.08f), new(FixtureKind.Nightstand, 2, -2.6f, 0.22f), new(FixtureKind.Cupboard, 2, -1.45f, 0.27f),
            new(FixtureKind.Chest, 2, 0.35f, 0.3f), new(FixtureKind.Stove, 3, -0.7f, 0.42f), new(FixtureKind.Scuttle, 3, -1.3f, 0.3f), new(FixtureKind.Table, 0, 2.55f, 0.95f), new(FixtureKind.Stool, 0, 1.85f, 1.35f), new(FixtureKind.Stool, 0, 3.05f, 1.5f),
            new(FixtureKind.Bookcase, 1, 1.35f, 0.18f), new(FixtureKind.Sideboard, 0, -3, 0.25f, 1, 1), new(FixtureKind.Rug, 2, 0, 2.05f, 1.2f, 3), new(FixtureKind.LeafyPot, 0, -1.9f, 0.33f, 0.9f), new(FixtureKind.Overhead, 3, -0.6f, 1.25f, 1, 2) { IsHung = true }
        ]
    };

    private Interior Wash => new()
    {
        Wall = new(0.88f, 0.86f, 0.77f),
        Panel = new(0.55f, 0.68f, 0.7f),
        Trim = walnut,
        Floor = new(0.68f, 0.64f, 0.58f),
        IsFlagged = true,
        Ceiling = new(0.6f, 0.5f, 0.4f),
        Lamps = [new(-2.6f, -0.2f), new(2.8f, -0.2f)],
        Windows = [new(2, -2.7f, 1.65f), new(2, 0.1f, 1.65f), new(2, 2.9f, 1.65f), new(1, 1.35f, 1.6f), new(3, 0.05f, 1.6f)],
        Hangings = [new(TrinketKind.Brooms, 3, -1.2f, 1.45f, 0.85f), new(TrinketKind.Placard, 2, 1.5f, 2, 1.3f, 6), new(TrinketKind.Pans, 2, -1.3f, 1.7f, 1), new(TrinketKind.Cloths, 1, 0, 1.75f, 1.2f)],
        Things =
        [
            new(FixtureKind.Kettle, 2, -4.1f, 0.85f), new(FixtureKind.Trough, 2, -2.2f, 0.45f), new(FixtureKind.Trough, 2, -0.2f, 0.45f), new(FixtureKind.WashTub, 2, 1.45f, 0.55f), new(FixtureKind.WashTub, 2, 2.5f, 0.6f, 1, 1), new(FixtureKind.SockBasket, 2, 3.4f, 0.45f),
            new(FixtureKind.Mangle, 1, -1.15f, 0.36f), new(FixtureKind.IroningTable, 1, 0.45f, 0.34f), new(FixtureKind.BasketStack, 3, -0.4f, 0.45f, 0.8f, 1), new(FixtureKind.Stool, 2, 0.85f, 1.1f), new(FixtureKind.Pail, 2, -3.05f, 0.75f, 1, 2), new(FixtureKind.Pail, 2, 0.75f, 0.35f, 1, 3),
            new(FixtureKind.Overhead, 2, -1.4f, 0.95f, 1.5f, 2) { IsHung = true }, new(FixtureKind.Overhead, 2, 2.2f, 1.15f, 1.5f, 2) { IsHung = true }
        ]
    };

    private Interior Chandlery => new()
    {
        Lining = Lining.Boards,
        Wall = new(0.66f, 0.58f, 0.46f),
        Trim = walnut,
        Floor = new(0.6f, 0.47f, 0.36f),
        Ceiling = new(0.52f, 0.41f, 0.32f),
        Lamps = [new(-1.4f, 0.7f), new(1.5f, -0.2f)],
        Windows = [new(2, 2.15f, 1.6f, 0.7f, 0.95f), new(2, -2.15f, 1.6f, 0.7f, 0.95f), new(1, 1.65f, 1.6f, 0.7f, 0.95f), new(3, -1.5f, 1.6f, 0.7f, 0.95f)],
        Hangings = [new(TrinketKind.Tools, 1, -1.3f, 1.6f, 0.9f), new(TrinketKind.Floats, 3, 0.3f, 1.65f, 1.1f), new(TrinketKind.Oars, 0, -2, 2.15f), new(TrinketKind.Tally, 0, -2.1f, 1.45f, 0.8f), new(TrinketKind.Barometer, 3, 1.1f, 1.65f)],
        Things =
        [
            new(FixtureKind.Counter, 2, 0, 1.78f, 1, 2), new(FixtureKind.Shelf, 2, 0, 0.06f, 2.4f, 3) { Up = 1.5f }, new(FixtureKind.RopeReels, 1, 0.1f, 0.3f), new(FixtureKind.OilCans, 1, -1.5f, 0.32f), new(FixtureKind.Chest, 2, -0.6f, 0.3f),
            new(FixtureKind.Stool, 2, 0.6f, 0.7f), new(FixtureKind.Barrel, 0, -2.5f, 0.45f), new(FixtureKind.Overhead, 2, 1.6f, 0.7f, 0.9f, 1) { IsHung = true }, new(FixtureKind.Overhead, 0, -1.7f, 0.6f, 0.9f, 3) { IsHung = true }
        ]
    };

    /// <summary>Finds the room behind the door of a house.</summary>
    /// <param name="use">What the house is used for.</param>
    /// <returns>The room, or null when its door stays shut.</returns>
    public Interior? Find(HouseUse use)
        => rooms.GetValueOrDefault(use);
}
