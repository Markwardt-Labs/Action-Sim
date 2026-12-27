namespace Markwardt.LingeringSky;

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
    PosyHalt,

    /// <summary>Bess by day.</summary>
    BessDay,

    /// <summary>Odo by day.</summary>
    OdoDay,

    /// <summary>Tilda by day.</summary>
    TildaDay,

    /// <summary>Gil by day.</summary>
    GilDay,

    /// <summary>Hob by day.</summary>
    HobDay,

    /// <summary>Winnie by day.</summary>
    WinnieDay,

    /// <summary>Avice by day.</summary>
    AviceDay,

    /// <summary>Rafe by day.</summary>
    RafeDay,

    /// <summary>Linnet by day.</summary>
    LinnetDay,

    /// <summary>Pim by day.</summary>
    PimDay,

    /// <summary>Sorrel by day.</summary>
    SorrelDay,

    /// <summary>Cuthbert by day.</summary>
    CuthbertDay,

    /// <summary>Greta by day.</summary>
    GretaDay,

    /// <summary>Barnaby by day.</summary>
    BarnabyDay,

    /// <summary>Bess at the fair.</summary>
    BessFair,

    /// <summary>Odo at the fair.</summary>
    OdoFair,

    /// <summary>Tilda at the fair.</summary>
    TildaFair,

    /// <summary>Gil at the fair.</summary>
    GilFair,

    /// <summary>Hob at the fair.</summary>
    HobFair,

    /// <summary>Winnie at the fair.</summary>
    WinnieFair,

    /// <summary>Avice at the fair.</summary>
    AviceFair,

    /// <summary>Rafe at the fair.</summary>
    RafeFair,

    /// <summary>Linnet at the fair.</summary>
    LinnetFair,

    /// <summary>Pim at the fair.</summary>
    PimFair,

    /// <summary>Sorrel at the fair.</summary>
    SorrelFair,

    /// <summary>Cuthbert at the fair.</summary>
    CuthbertFair,

    /// <summary>Greta at the fair.</summary>
    GretaFair,

    /// <summary>Barnaby at the fair.</summary>
    BarnabyFair,

    /// <summary>Perrin by day.</summary>
    PerrinDay,

    /// <summary>Alwin by day.</summary>
    AlwinDay,

    /// <summary>Marnie by day.</summary>
    MarnieDay,

    /// <summary>Fenner by day.</summary>
    FennerDay,

    /// <summary>Tobit by day.</summary>
    TobitDay,

    /// <summary>Corwin by day.</summary>
    CorwinDay,

    /// <summary>Hester by day.</summary>
    HesterDay,

    /// <summary>Osgood by day.</summary>
    OsgoodDay,

    /// <summary>Isolde by day.</summary>
    IsoldeDay,

    /// <summary>Basil by day.</summary>
    BasilDay,

    /// <summary>Edda by day.</summary>
    EddaDay,

    /// <summary>Bettany by day.</summary>
    BettanyDay,

    /// <summary>Aldous by day.</summary>
    AldousDay,

    /// <summary>Yara by day.</summary>
    YaraDay,

    /// <summary>Ferris by day.</summary>
    FerrisDay,

    /// <summary>Orla by day.</summary>
    OrlaDay,

    /// <summary>Silas by day.</summary>
    SilasDay,

    /// <summary>Ronan by day.</summary>
    RonanDay,

    /// <summary>Elsbeth by day.</summary>
    ElsbethDay,

    /// <summary>Ingram by day.</summary>
    IngramDay,

    /// <summary>Merle by day.</summary>
    MerleDay,

    /// <summary>Sunniva by day.</summary>
    SunnivaDay,

    /// <summary>Thane by day.</summary>
    ThaneDay,

    /// <summary>Mabel by day.</summary>
    MabelDay,

    /// <summary>Leopold by day.</summary>
    LeopoldDay,

    /// <summary>Philippa by day.</summary>
    PhilippaDay,

    /// <summary>Coralie by day.</summary>
    CoralieDay,

    /// <summary>Agnes by day.</summary>
    AgnesDay,

    /// <summary>Barrow by day.</summary>
    BarrowDay,

    /// <summary>Tuck by day.</summary>
    TuckDay,

    /// <summary>Lucan by day.</summary>
    LucanDay,

    /// <summary>Mr. Pell by day.</summary>
    PellDay,

    /// <summary>Isaura by day.</summary>
    IsauraDay,

    /// <summary>Dunstan by day.</summary>
    DunstanDay,

    /// <summary>Perrin at the fair.</summary>
    PerrinFair,

    /// <summary>Alwin at the fair.</summary>
    AlwinFair,

    /// <summary>Marnie at the fair.</summary>
    MarnieFair,

    /// <summary>Fenner at the fair.</summary>
    FennerFair,

    /// <summary>Tobit at the fair.</summary>
    TobitFair,

    /// <summary>Corwin at the fair.</summary>
    CorwinFair,

    /// <summary>Hester at the fair.</summary>
    HesterFair,

    /// <summary>Osgood at the fair.</summary>
    OsgoodFair,

    /// <summary>Isolde at the fair.</summary>
    IsoldeFair,

    /// <summary>Basil at the fair.</summary>
    BasilFair,

    /// <summary>Edda at the fair.</summary>
    EddaFair,

    /// <summary>Bettany at the fair.</summary>
    BettanyFair,

    /// <summary>Aldous at the fair.</summary>
    AldousFair,

    /// <summary>Yara at the fair.</summary>
    YaraFair,

    /// <summary>Ferris at the fair.</summary>
    FerrisFair,

    /// <summary>Orla at the fair.</summary>
    OrlaFair,

    /// <summary>Silas at the fair.</summary>
    SilasFair,

    /// <summary>Ronan at the fair.</summary>
    RonanFair,

    /// <summary>Elsbeth at the fair.</summary>
    ElsbethFair,

    /// <summary>Ingram at the fair.</summary>
    IngramFair,

    /// <summary>Merle at the fair.</summary>
    MerleFair,

    /// <summary>Sunniva at the fair.</summary>
    SunnivaFair,

    /// <summary>Thane at the fair.</summary>
    ThaneFair,

    /// <summary>Mabel at the fair.</summary>
    MabelFair,

    /// <summary>Leopold at the fair.</summary>
    LeopoldFair,

    /// <summary>Philippa at the fair.</summary>
    PhilippaFair,

    /// <summary>Coralie at the fair.</summary>
    CoralieFair,

    /// <summary>Agnes at the fair.</summary>
    AgnesFair,

    /// <summary>Barrow at the fair.</summary>
    BarrowFair,

    /// <summary>Tuck at the fair.</summary>
    TuckFair,

    /// <summary>Lucan at the fair.</summary>
    LucanFair,

    /// <summary>Mr. Pell at the fair.</summary>
    PellFair,

    /// <summary>Isaura at the fair.</summary>
    IsauraFair,

    /// <summary>Dunstan at the fair.</summary>
    DunstanFair,

    /// <summary>Posy sends everybody to the tools on the barrels.</summary>
    PickTool,

    /// <summary>Another name for the train, asked of whoever goes back to it.</summary>
    RenameTrain
}
