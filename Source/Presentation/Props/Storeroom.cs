namespace Markwardt.LingeringSky;

/// <summary>Knows every painted model of the set pieces and the props by name, so that one that is needed in two places is built only once.</summary>
/// <param name="kit">Builds and keeps the models.</param>
internal sealed class Storeroom(IModelKit kit)
{
    private readonly Millwright mill = new();
    private readonly Trainwright train = new();
    private readonly Shipwright ships = new();
    private readonly Skywright sky = new();
    private readonly Haltwright halt = new();
    private readonly Clockmaker clocks = new();
    private readonly Handyman handyman = new();
    private readonly Dreamer dreams = new();

    /// <summary>The windmill: its tower, and as part one its sails.</summary>
    public PaintedModel Windmill => kit.Painted("piece/windmill", mill.Windmill, 2048);

    /// <summary>The works of the mill: the frame, the great shaft and the small wheel beside it.</summary>
    public PaintedModel Gears => kit.Painted("piece/gears", mill.Gears, 1024);

    /// <summary>A loose sail of the mill.</summary>
    public PaintedModel Sail => kit.Painted("piece/sail", mill.Sail, 1024);

    /// <summary>The engine of the train without its wheels, and as part one the lid over its core.</summary>
    public PaintedModel Engine => kit.Painted("piece/engine", train.Engine, 2048);

    /// <summary>The car of the train for passengers, without its wheels.</summary>
    public PaintedModel Coach => kit.Painted("piece/coach", train.Coach, 2048);

    /// <summary>The car of the train whose one half is for goods, without its wheels.</summary>
    public PaintedModel Van => kit.Painted("piece/van", train.Van, 2048);

    /// <summary>A small wheel of the train.</summary>
    public PaintedModel Wheel => kit.Painted("piece/wheel", train.Wheel, 256);

    /// <summary>A great wheel of the engine.</summary>
    public PaintedModel Driver => kit.Painted("piece/driver", train.Driver, 256);

    /// <summary>The rods of the engine: the one between the great wheels, and as part one the one to the piston.</summary>
    public PaintedModel Rods => kit.Painted("piece/rods", train.Rods, 256);

    /// <summary>Gets the board with the name of the train, without its letters.</summary>
    /// <param name="name">The name, as a place in the list of them.</param>
    /// <returns>The board.</returns>
    public PaintedModel Board(int name)
        => kit.Painted($"piece/board{name}", sculpt => train.Board(sculpt, name), 512);

    /// <summary>The hulk in the reeds.</summary>
    public PaintedModel Hulk => kit.Painted("piece/hulk", ships.Hulk, 2048);

    /// <summary>A punt.</summary>
    public PaintedModel Punt => kit.Painted("piece/punt", ships.Punt, 512);

    /// <summary>Two punts lashed together.</summary>
    public PaintedModel Raft => kit.Painted("piece/raft", ships.Raft, 1024);

    /// <summary>A half finished boat on trestles.</summary>
    public PaintedModel Boat => kit.Painted("piece/boat", ships.Boat, 1024);

    /// <summary>The wreck of a small boat.</summary>
    public PaintedModel Wreck => kit.Painted("piece/wreck", ships.Wreck, 1024);

    /// <summary>The airship, and as parts of their own its vanes, its tail and its screw.</summary>
    public PaintedModel Airship => kit.Painted("piece/airship", sky.Airship, 2048);

    /// <summary>The hook at the end of a line of the airship.</summary>
    public PaintedModel Hook => kit.Painted("piece/hook", sky.Hook, 128);

    /// <summary>The water tower with the workshop below it.</summary>
    public PaintedModel WaterTower => kit.Painted("piece/watertower", halt.WaterTower, 2048);

    /// <summary>The inside of a car of the train, and as parts of their own a lamp and a strap.</summary>
    public PaintedModel Cabin => kit.Painted("piece/cabin", halt.Cabin, 2048);

    /// <summary>The clock of the platform, and as parts of their own its hands.</summary>
    public PaintedModel Clock => kit.Painted("piece/clock", clocks.Clock, 1024);

    /// <summary>The music box, and as parts of their own its lid, its figure, its barrel and its key.</summary>
    public PaintedModel MusicBox => kit.Painted("prop/musicbox", clocks.MusicBox, 1024);

    /// <summary>A paper lantern, and as part one the end of its string.</summary>
    public PaintedModel Lantern => kit.Painted("prop/lantern", clocks.Lantern, 512);

    /// <summary>The core of the engine in all the parts it is mended with.</summary>
    public PaintedModel Core => kit.Painted("prop/core", clocks.Core, 512);

    /// <summary>A light by the way, and as part one the lamp that hangs from it.</summary>
    public PaintedModel Lamp => kit.Painted("prop/lamp", clocks.Lamp, 512);

    /// <summary>A charm that somebody lost.</summary>
    public PaintedModel Charm => kit.Painted("prop/charm", clocks.Charm, 256);

    /// <summary>A basket of bread.</summary>
    public PaintedModel Basket => kit.Painted("prop/basket", handyman.Basket, 512);

    /// <summary>A loaf wrapped in paper.</summary>
    public PaintedModel Loaf => kit.Painted("prop/loaf", handyman.Loaf, 256);

    /// <summary>A parcel, or rather two of them.</summary>
    public PaintedModel Parcel => kit.Painted("prop/parcel", handyman.Parcel, 512);

    /// <summary>A tray of food.</summary>
    public PaintedModel Tray => kit.Painted("prop/tray", handyman.Tray, 512);

    /// <summary>A reed knife.</summary>
    public PaintedModel Knife => kit.Painted("prop/knife", handyman.Knife, 256);

    /// <summary>A punt pole.</summary>
    public PaintedModel Pole => kit.Painted("prop/pole", handyman.Pole, 256);

    /// <summary>A boat mallet.</summary>
    public PaintedModel Mallet => kit.Painted("prop/mallet", handyman.Mallet, 256);

    /// <summary>The barrel that a tool is offered on.</summary>
    public PaintedModel Barrel => kit.Painted("prop/barrel", handyman.Barrel, 512);

    /// <summary>The spinning top.</summary>
    public PaintedModel Top => kit.Painted("prop/top", handyman.Top, 256);

    /// <summary>The split oar blade.</summary>
    public PaintedModel OarBlade => kit.Painted("prop/oarblade", handyman.OarBlade, 256);

    /// <summary>The tumbling doll.</summary>
    public PaintedModel Doll => kit.Painted("prop/doll", handyman.Doll, 512);

    /// <summary>The bag of tools.</summary>
    public PaintedModel ToolBag => kit.Painted("prop/toolbag", handyman.ToolBag, 512);

    /// <summary>The lamp glass in its straw.</summary>
    public PaintedModel LampGlass => kit.Painted("prop/lampglass", handyman.LampGlass, 512);

    /// <summary>The key of the mill.</summary>
    public PaintedModel Key => kit.Painted("prop/key", handyman.Key, 256);

    /// <summary>Bread and jam.</summary>
    public PaintedModel Food => kit.Painted("prop/food", handyman.Food, 512);

    /// <summary>A drop of water, and as part one the oar it hangs from.</summary>
    public PaintedModel Drop => kit.Painted("prop/drop", handyman.Drop, 512);

    /// <summary>A peg.</summary>
    public PaintedModel Peg => kit.Painted("prop/peg", handyman.Peg, 256);

    /// <summary>A post, and as part one the float that hangs on it.</summary>
    public PaintedModel Float => kit.Painted("prop/float", handyman.Float, 512);

    /// <summary>A meter of rope.</summary>
    public PaintedModel Line => kit.Painted("prop/line", handyman.Line, 128);

    /// <summary>A door in a piece of wall, and as part one its leaf.</summary>
    public PaintedModel Door => kit.Painted("prop/door", handyman.Door, 1024);

    /// <summary>Gets a slate.</summary>
    /// <param name="variant">One for the plate with the number of a house, and anything else for the one with the chores.</param>
    /// <returns>The slate.</returns>
    public PaintedModel Slate(int variant)
        => variant == 1 ? kit.Painted("prop/slate1", sculpt => handyman.Slate(sculpt, 1), 256) : kit.Painted("prop/slate0", sculpt => handyman.Slate(sculpt, 0), 512);

    /// <summary>Gets pots of paint.</summary>
    /// <param name="variant">One for what a name is painted with, and anything else for the colors of the train.</param>
    /// <returns>The pots.</returns>
    public PaintedModel Paints(int variant)
        => variant == 1 ? kit.Painted("prop/paint1", sculpt => handyman.Paints(sculpt, 1), 512) : kit.Painted("prop/paint0", sculpt => handyman.Paints(sculpt, 0), 512);

    /// <summary>Gets a stand of reeds, and as part one its stumps.</summary>
    /// <param name="variant">A number that tells one stand from another. There are three.</param>
    /// <returns>The reeds.</returns>
    public PaintedModel Reeds(int variant)
    {
        int look = Mathf.PosMod(variant, 3);
        return kit.Painted($"prop/reeds{look}", sculpt => handyman.Reeds(sculpt, look), 512);
    }

    /// <summary>Gets what one sees through a passage.</summary>
    /// <param name="variant">Where it leads. There are three places.</param>
    /// <returns>The picture on an upright panel.</returns>
    public PaintedModel Vista(int variant)
    {
        int place = Mathf.PosMod(variant, 3);
        return kit.Painted($"prop/vista{place}", sculpt => dreams.Vista(sculpt, place), 512);
    }

    /// <summary>Gets the figure of somebody in a memory.</summary>
    /// <param name="variant">Who, and what they do. There are four.</param>
    /// <returns>The figure.</returns>
    public PaintedModel Figure(int variant)
    {
        int who = Mathf.PosMod(variant, 4);
        return kit.Painted($"prop/figure{who}", sculpt => dreams.Figure(sculpt, who), 128);
    }

    /// <summary>Has everything built beside the game that stands about in a place.</summary>
    public void PreparePieces()
    {
        foreach (PaintedModel model in new[] { Windmill, Gears, Key, Sail, Engine, Coach, Van, Wheel, Driver, Rods, Board(0), Hulk, Raft, Boat, Wreck, WaterTower, Clock, Cabin })
        {
            model.Prepare();
        }
    }

    /// <summary>Has everything built beside the game that is used, carried, struck or watched.</summary>
    public void PrepareProps()
    {
        foreach (PaintedModel model in new[] { MusicBox, Punt, Basket, Loaf, Parcel, Reeds(0), Reeds(1), Reeds(2), Peg, Lantern, Drop, Tray, Knife, Pole, Mallet, Barrel, Top, OarBlade, Doll, ToolBag, LampGlass, Key, Charm, Food, Slate(0), Slate(1), Line, Vista(0), Vista(1), Vista(2), Figure(0), Figure(1), Figure(2), Figure(3), Core, Paints(0), Paints(1), Lamp, Door, Float, Airship, Hook })
        {
            model.Prepare();
        }
    }
}
