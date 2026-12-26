namespace Markwardt.ActionSim;

/// <summary>The talks of the story. The numbers are sent.</summary>
internal enum TalkId
{
    /// <summary>No talk.</summary>
    None,

    /// <summary>Dot hands out the bread of the first morning.</summary>
    DotMorning,

    /// <summary>Nell gets a loaf.</summary>
    NellBread,

    /// <summary>Merrin gets a loaf.</summary>
    MerrinBread,

    /// <summary>Osk gets a loaf.</summary>
    OskBread,

    /// <summary>Orrin gets a loaf, up at the mill.</summary>
    OrrinBread,

    /// <summary>The bread is carried round.</summary>
    DotDone,

    /// <summary>Maud lends out punts.</summary>
    MaudParcels,

    /// <summary>A drop hangs under an oar.</summary>
    OarDrop,

    /// <summary>The chandler gets the parcels.</summary>
    ChandlerParcels,

    /// <summary>The floats are down.</summary>
    ChandlerDone,

    /// <summary>Posy waits where the boards begin.</summary>
    PosyReeds,

    /// <summary>The reeds are cut.</summary>
    PosyPegs,

    /// <summary>The pegs are in.</summary>
    PosyPath,

    /// <summary>Orrin sweeps the platform.</summary>
    OrrinDusk,

    /// <summary>The box plays.</summary>
    BoxWound,

    /// <summary>Posy has something new for the shelf.</summary>
    PosyShelf,

    /// <summary>The spinning top.</summary>
    LookTop,

    /// <summary>The split oar blade.</summary>
    LookOar,

    /// <summary>The tumbling doll.</summary>
    LookDoll,

    /// <summary>The end of the first day.</summary>
    PosyNight,

    /// <summary>A lantern gets loose.</summary>
    HaleLantern,

    /// <summary>The lantern is caught.</summary>
    LanternCaught,

    /// <summary>The rules of tipping.</summary>
    MaudTipping,

    /// <summary>Posy is in the water for the third time.</summary>
    TippingDone,

    /// <summary>Dot hands out food for the fair.</summary>
    DotSharing,

    /// <summary>Ida and Wystan get a taste.</summary>
    IdaFood,

    /// <summary>Jory gets a taste.</summary>
    JoryFood,

    /// <summary>Tace gets a taste.</summary>
    TaceFood,

    /// <summary>Posy has heard it too.</summary>
    PosyKnock,

    /// <summary>Posy looks at the water.</summary>
    PosyReflections,

    /// <summary>Posy at the fair.</summary>
    PosyFair,

    /// <summary>Orrin forgets a word.</summary>
    OrrinForgets,

    /// <summary>Back at the fair, while the box plays.</summary>
    FairReturn,

    /// <summary>Something comes out of the sky.</summary>
    SkyBroken,

    /// <summary>A tool strikes what a spade went through.</summary>
    PosyTools,

    /// <summary>A masked figure stops to listen.</summary>
    Thieves,

    /// <summary>The outsiders on the platform.</summary>
    OutsidersMeet,

    /// <summary>The outsiders brush it all aside.</summary>
    OutsidersLeave,

    /// <summary>The town begins to fold.</summary>
    PosyTook,

    /// <summary>The heroes wake.</summary>
    WakePlatform,

    /// <summary>What the engine lacks.</summary>
    EngineLook,

    /// <summary>The first errand is done.</summary>
    PosyFirstBack,

    /// <summary>The second errand is done.</summary>
    PosySecondBack,

    /// <summary>Posy is busy.</summary>
    PosyWaits,

    /// <summary>Orrin waits for the train.</summary>
    OrrinWaits,

    /// <summary>The chandler still unwraps the parcel.</summary>
    ChandlerHolds,

    /// <summary>The parcel is open.</summary>
    ChandlerFree,

    /// <summary>Maud tars a boat on the bed of the mere.</summary>
    MaudHolds,

    /// <summary>Maud goes on tarring.</summary>
    MaudFree,

    /// <summary>The shelf in the hulk is emptied.</summary>
    ShelfTaken,

    /// <summary>Dot climbs a lane that does not end.</summary>
    DotHolds,

    /// <summary>Dot can see the top.</summary>
    DotFree,

    /// <summary>The key of the mill.</summary>
    KeyFound,

    /// <summary>The engine is mended.</summary>
    PosyMends,

    /// <summary>The engine catches, and something looks at it.</summary>
    EngineCatches,

    /// <summary>The Magpie sheds its light and flees.</summary>
    MagpieFlees,

    /// <summary>Posy hands out coats.</summary>
    Coats,

    /// <summary>Orrin looks at the whistle.</summary>
    OrrinWhistle,

    /// <summary>The rails come to an end.</summary>
    RailsEnd,

    /// <summary>There is no sky.</summary>
    Outside,

    /// <summary>Posy has saved what was on the shelf.</summary>
    PosyCars,

    /// <summary>What the top remembers.</summary>
    MemoryTop,

    /// <summary>What the oar blade remembers.</summary>
    MemoryOar,

    /// <summary>What the doll remembers.</summary>
    MemoryDoll,

    /// <summary>A hero keeps hold of one of them.</summary>
    ChooseMemory,

    /// <summary>Something to try it on.</summary>
    PosySack,

    /// <summary>The end of the chapter.</summary>
    PosyTomorrow,

    /// <summary>Ida by day.</summary>
    IdaDay,

    /// <summary>Wystan by day.</summary>
    WystanDay,

    /// <summary>Jory by day.</summary>
    JoryDay,

    /// <summary>Tace by day.</summary>
    TaceDay,

    /// <summary>Hale by day.</summary>
    HaleDay,

    /// <summary>Nell by day.</summary>
    NellDay,

    /// <summary>Merrin by day.</summary>
    MerrinDay,

    /// <summary>Osk by day.</summary>
    OskDay,

    /// <summary>Maud by day.</summary>
    MaudDay,

    /// <summary>Dot by day.</summary>
    DotDay,

    /// <summary>Orrin by day.</summary>
    OrrinDay,

    /// <summary>The chandler by day.</summary>
    ChandlerDay,

    /// <summary>Posy by day.</summary>
    PosyDay,

    /// <summary>Dot at the fair.</summary>
    DotFair,

    /// <summary>Ida and Wystan at the fair.</summary>
    IdaFair,

    /// <summary>Tace at the fair.</summary>
    TaceFair,

    /// <summary>Jory at the fair.</summary>
    JoryFair,

    /// <summary>Maud at the fair.</summary>
    MaudFair,

    /// <summary>Nell at the fair.</summary>
    NellFair,

    /// <summary>The chandler at the fair.</summary>
    ChandlerFair,

    /// <summary>Hale at the fair.</summary>
    HaleFair,

    /// <summary>Merrin at the fair.</summary>
    MerrinFair,

    /// <summary>Osk at the fair.</summary>
    OskFair,

    /// <summary>Ida, grown faint.</summary>
    IdaFaint,

    /// <summary>Wystan, grown faint.</summary>
    WystanFaint,

    /// <summary>Tace, grown faint.</summary>
    TaceFaint,

    /// <summary>Nell, grown faint.</summary>
    NellFaint,

    /// <summary>Hale, grown faint.</summary>
    HaleFaint,

    /// <summary>A door with wall behind it.</summary>
    BlindDoor,

    /// <summary>A house without a door.</summary>
    NoDoor,

    /// <summary>A slate beside a door.</summary>
    Slate,

    /// <summary>The color of the train.</summary>
    PaintTrain,

    /// <summary>The name of the train.</summary>
    NameTrain,

    /// <summary>Two doors whose numbers do not follow.</summary>
    MissingNumber,

    /// <summary>A date over a door.</summary>
    Lintel,

    /// <summary>The box by day.</summary>
    BoxDay,

    /// <summary>The box, just before it is wound for the last time.</summary>
    BoxLid,

    /// <summary>Dot when a hero has nothing left to give away.</summary>
    DotEmpty,

    /// <summary>Halfway down Long Lane.</summary>
    PosyHalf,

    /// <summary>Posy on the platform, between errands.</summary>
    PosyHalt
}
