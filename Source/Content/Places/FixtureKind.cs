namespace Markwardt.LingeringSky;

/// <summary>The things that stand about in a place and never change, from a bollard to the windmill.</summary>
internal enum FixtureKind
{
    /// <summary>The well in the Crook, with its little roof.</summary>
    Well,

    /// <summary>A bench.</summary>
    Bench,

    /// <summary>A lamp post. Those with a variant stand in a row, along which the lanterns of the fair are strung.</summary>
    Lamp,

    /// <summary>A crate.</summary>
    Crate,

    /// <summary>A stack of crates of two heights, to climb.</summary>
    Stack,

    /// <summary>A barrel.</summary>
    Barrel,

    /// <summary>A handcart.</summary>
    Cart,

    /// <summary>A boat lying keel up.</summary>
    Hull,

    /// <summary>Nets hung to dry on a rack.</summary>
    Nets,

    /// <summary>Washing on a line between two posts.</summary>
    Washing,

    /// <summary>The board where the fair is announced.</summary>
    Board,

    /// <summary>A signpost.</summary>
    Sign,

    /// <summary>A stack of firewood.</summary>
    Wood,

    /// <summary>A trough.</summary>
    Trough,

    /// <summary>An iron bollard on the quay.</summary>
    Bollard,

    /// <summary>A stall of the fair with a striped awning.</summary>
    Stall,

    /// <summary>Two punts lashed together and moored off the slip, for tipping.</summary>
    Raft,

    /// <summary>A bed of the Backs, with rows of cabbages and beans.</summary>
    Bed,

    /// <summary>The windmill on the Rise.</summary>
    Windmill,

    /// <summary>The hulk aground in the reeds.</summary>
    Hulk,

    /// <summary>The engine of the train.</summary>
    Engine,

    /// <summary>A car of the train.</summary>
    Car,

    /// <summary>The water tower at the Halt, with Posy's workbench below.</summary>
    WaterTower,

    /// <summary>The platform clock.</summary>
    Clock,

    /// <summary>A stool, a table and whatever lies on it, in Posy's workshop.</summary>
    Workbench,

    /// <summary>The counter of a shop, with shelves behind it.</summary>
    Counter,

    /// <summary>The oven of the bakery.</summary>
    Oven,

    /// <summary>A shelf on a wall.</summary>
    Shelf,

    /// <summary>A bed to sleep in.</summary>
    Cot,

    /// <summary>A table with two chairs.</summary>
    Table,

    /// <summary>An iron stove.</summary>
    Stove,

    /// <summary>A half finished boat on trestles.</summary>
    Boat,

    /// <summary>The shaft and gears inside the mill, which hold the key.</summary>
    Gears,

    /// <summary>A stand of reeds that cannot be cut.</summary>
    Reeds,

    /// <summary>A boulder.</summary>
    Boulder,

    /// <summary>A door in a wall with only wall behind it.</summary>
    BlindDoor,

    /// <summary>A sack, a coil of rope or a basket: whatever lies in corners.</summary>
    Clutter,

    /// <summary>A flight of narrow steps up the side of a house to the eaves.</summary>
    SideStair,

    /// <summary>A plank laid from roof to roof.</summary>
    Plank,

    /// <summary>A globe of water that hangs in the air.</summary>
    Globe,

    /// <summary>The wreck of a small boat on the bed of the mere.</summary>
    Wreck,

    /// <summary>A sail of the mill that has come loose and drifts.</summary>
    Sail,

    /// <summary>Seats, luggage nets and lamps along both sides of the train's car.</summary>
    Cabin,

    /// <summary>A small pier post.</summary>
    Post,

    /// <summary>A pumpkin, a pot of flowers or a bucket on a doorstep.</summary>
    Pot,

    /// <summary>A rowing boat, afloat at its moorings or drawn up on the sand.</summary>
    Punt,

    /// <summary>Wicker traps for eels in a heap.</summary>
    Creels,

    /// <summary>A frame on which fish dry in the wind.</summary>
    FishRack,

    /// <summary>A bar between two posts from which painted floats hang.</summary>
    Floats,

    /// <summary>An old anchor that leans on its stock.</summary>
    Anchor,

    /// <summary>A pole with a long pennant, which tells the ferry about the wind.</summary>
    Flag,

    /// <summary>A table out of doors with three stools and a game somebody has not finished.</summary>
    Parlor,

    /// <summary>Three hives of straw on a stand.</summary>
    Hives,

    /// <summary>Sheaves of grain or bundles of reed, leaned together to dry.</summary>
    Stook,

    /// <summary>A heap of hay around a pole.</summary>
    Haycock,

    /// <summary>A worn millstone that leans on another.</summary>
    Millstone,

    /// <summary>The stump of a tree, with or without an axe in it.</summary>
    Stump,

    /// <summary>A felled trunk that is waiting to be cut up.</summary>
    Log,

    /// <summary>A ring of stones with ashes in it.</summary>
    Hearth,

    /// <summary>A luggage trolley with trunks and bags.</summary>
    Trolley,

    /// <summary>Three milk churns that wait for the train.</summary>
    Churns,

    /// <summary>The signal beside the rails.</summary>
    Signal,

    /// <summary>A bunker of coal.</summary>
    Coal,

    /// <summary>A stack of sleepers for the rails.</summary>
    Sleepers,

    /// <summary>A small stone that says how far it is, though not to where.</summary>
    Milestone,

    /// <summary>A hand pump over a stone basin.</summary>
    Pump,

    /// <summary>Small flags on a line between two poles.</summary>
    Bunting,

    /// <summary>Baskets of apples, linen or fish, by its variant.</summary>
    Baskets,

    /// <summary>A dovecote on a pole.</summary>
    Dovecote,

    /// <summary>A castle of sand with a feather for a flag.</summary>
    Castle,

    /// <summary>A cold frame with seedlings under glass.</summary>
    Frame,

    /// <summary>A long box with flowers in it. Its size is its length.</summary>
    Planter,

    /// <summary>Half a barrel with a small bush in it.</summary>
    Tub,

    /// <summary>A barrel that catches the rain.</summary>
    WaterButt,

    /// <summary>A table for birds on a post.</summary>
    BirdTable,

    /// <summary>A low fence before a garden. Its size is its length.</summary>
    Pickets,

    /// <summary>A garden gate that stands open, or one that is shut and has no fence.</summary>
    GardenGate,

    /// <summary>Flat stones to a door. Its size is the length of the way.</summary>
    SteppingStones,

    /// <summary>A mat before a door.</summary>
    Doormat,

    /// <summary>A watering can.</summary>
    WateringCan,

    /// <summary>A bed of flowers or herbs with stones around it. Its size is its length.</summary>
    FlowerBed,

    /// <summary>A block with an ax in it.</summary>
    ChoppingBlock,

    /// <summary>A barrow with whatever is wheeled about in it.</summary>
    Barrow,

    /// <summary>A chair: a plain one, a rocking chair, or the big one of a barber.</summary>
    Chair,

    /// <summary>A pot of tar on three legs.</summary>
    TarPot,

    /// <summary>A stack of baskets. Its size is how tall it is, where one is a meter.</summary>
    BasketStack,

    /// <summary>A stand with umbrellas or walking sticks.</summary>
    Stand,

    /// <summary>Pots of lavender or of clay in a row by height. Its size is the length of the row.</summary>
    PotRow,

    /// <summary>Cans of oil and a funnel.</summary>
    OilCans,

    /// <summary>Sacks of flour or of wool.</summary>
    Sacks,

    /// <summary>A rack of loaves that cool down.</summary>
    BreadRack,

    /// <summary>The red box of the post.</summary>
    PostBox,

    /// <summary>Coils of new rope, one on top of the other.</summary>
    RopeStack,

    /// <summary>Slates or tiles, stacked by color.</summary>
    SlateStack,

    /// <summary>Blocks for a mason, one of them begun.</summary>
    StoneBlocks,

    /// <summary>A lion of stone, half carved.</summary>
    Lion,

    /// <summary>A house for hens with a run before it.</summary>
    HenHouse,

    /// <summary>Fish that hang on a rack.</summary>
    SmokeRack,

    /// <summary>A mast with a flag for the weather.</summary>
    Mast,

    /// <summary>White stones in a line. Its size is the length of the line.</summary>
    WhiteStones,

    /// <summary>Reeds in bundles that lean together.</summary>
    Sheaves,

    /// <summary>A music stand that lives outdoors.</summary>
    MusicStand,

    /// <summary>A kettle as big as a barrel.</summary>
    Kettle,

    /// <summary>Sheets of copper that lean on each other.</summary>
    CopperSheets,

    /// <summary>A mangle for wet washing.</summary>
    Mangle,

    /// <summary>A basket of odd socks with a sign.</summary>
    SockBasket,

    /// <summary>A vat of dye.</summary>
    Vat,

    /// <summary>Staves or planks stacked crosswise like a fence. Its size is its length.</summary>
    Staves,

    /// <summary>A barrel on its side, big enough to sit in, with a cushion.</summary>
    BarrelSeat,

    /// <summary>Shelves with jugs that dry.</summary>
    PotRack,

    /// <summary>A press for cider or for paper.</summary>
    Press,

    /// <summary>Bee skeps on a bench.</summary>
    Skeps,

    /// <summary>A painted hive.</summary>
    Hive,

    /// <summary>A goat.</summary>
    Goat,

    /// <summary>A saw horse with a plank on it, or with a sign that dries.</summary>
    SawHorse,

    /// <summary>A scarecrow in a good coat.</summary>
    Scarecrow,

    /// <summary>Beans on poles. Its size is the length of the row.</summary>
    BeanPoles,

    /// <summary>A spinning wheel with its stool.</summary>
    SpinningWheel,

    /// <summary>A line between two posts with what somebody here makes: wool, sheets, jerseys, dyed cloth or paintings. Its size is its length.</summary>
    HungLine,

    /// <summary>A frame of glass over seedlings.</summary>
    ColdFrame,

    /// <summary>A long bench for many. Its size is its length.</summary>
    LongBench,

    /// <summary>A game chalked on flagstones.</summary>
    Hopscotch,

    /// <summary>A stack of peat, or of alder wood.</summary>
    Peat,

    /// <summary>Planks stacked by length.</summary>
    PlankStack,

    /// <summary>A pail with nails, mussels or sponges in it.</summary>
    Pail,

    /// <summary>A wheel to haul things up by.</summary>
    Winch,

    /// <summary>A telescope on three legs.</summary>
    Telescope,

    /// <summary>The ribs of a boat on trestles.</summary>
    BoatRibs,

    /// <summary>A house for ducks that floats.</summary>
    DuckHouse,

    /// <summary>Ducks that have sat down.</summary>
    Ducks,

    /// <summary>Pipes of every length in a row. Its size is the length of the row.</summary>
    OrganPipes,

    /// <summary>An easel with a painting that is never the last one.</summary>
    Easel,

    /// <summary>A buoy in stripes, ashore.</summary>
    Buoy,

    /// <summary>A great bell in a frame.</summary>
    GreatBell,

    /// <summary>Eel traps of willow in a heap.</summary>
    EelTraps,

    /// <summary>A cat that waits, or one that has given up waiting.</summary>
    Cat,

    /// <summary>A bowl of water for dogs.</summary>
    DogBowl,

    /// <summary>Crates of pears.</summary>
    FruitCrates,

    /// <summary>A lantern on a tall pole.</summary>
    PoleLantern,

    /// <summary>A slate on two legs that says what there is today.</summary>
    SlateStand,

    /// <summary>A sheep.</summary>
    Sheep,

    /// <summary>A waterwheel no bigger than that of a cart, with its chute.</summary>
    MillWheel,

    /// <summary>A kite that came down.</summary>
    Kite,

    /// <summary>A yoke with two pails.</summary>
    Yoke,

    /// <summary>A stone to whet blades on.</summary>
    Grindstone,

    /// <summary>Jars of sorted glass on a bench.</summary>
    Glassware,

    /// <summary>A table with rolls of paper and a map that is being drawn.</summary>
    MapTable,

    /// <summary>A rug on the floor.</summary>
    Rug,

    /// <summary>A bench with a tall panelled back, as long as its size.</summary>
    Settle,

    /// <summary>A low chest with a cushion below a window, as long as its size.</summary>
    WindowSeat,

    /// <summary>The booth where tickets are sold.</summary>
    TicketBooth,

    /// <summary>Trunks, bags and boxes that wait for somebody.</summary>
    Luggage,

    /// <summary>A dresser with plates and cups.</summary>
    Dresser,

    /// <summary>A tall case with books, files, or things nobody has asked for.</summary>
    Bookcase,

    /// <summary>A tall cupboard whose door stands ajar.</summary>
    Cupboard,

    /// <summary>A low cupboard with a tea urn or a basin on it.</summary>
    Sideboard,

    /// <summary>A small table beside a bed.</summary>
    Nightstand,

    /// <summary>A plant that lives indoors.</summary>
    LeafyPot,

    /// <summary>Pigeonholes full of letters, with sacks below.</summary>
    SortingRack,

    /// <summary>Sacks of mail.</summary>
    MailSacks,

    /// <summary>A table with dough and flour on it.</summary>
    KneadingTable,

    /// <summary>A tub with a washboard and suds.</summary>
    WashTub,

    /// <summary>A table with irons and folded linen.</summary>
    IroningTable,

    /// <summary>A desk with papers and a lamp.</summary>
    Desk,

    /// <summary>A coal scuttle with a poker.</summary>
    Scuttle,

    /// <summary>A stool.</summary>
    Stool,

    /// <summary>A chimneypiece with embers in it, as tall as its size.</summary>
    Fireplace,

    /// <summary>A rack with papers.</summary>
    NewsRack,

    /// <summary>A scale for luggage.</summary>
    LuggageScale,

    /// <summary>A hand truck.</summary>
    HandTruck,

    /// <summary>Something that hangs from the ceiling.</summary>
    Overhead,

    /// <summary>Reels of rope on a stand.</summary>
    RopeReels,

    /// <summary>A chest.</summary>
    Chest,

    /// <summary>A tall wall clock with a pendulum.</summary>
    Regulator
}
