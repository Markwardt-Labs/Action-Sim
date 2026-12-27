namespace Markwardt.LingeringSky;

/// <summary>The people of the story who can be met. The numbers are sent, so new ones go at the end.</summary>
internal enum Townsfolk
{
    /// <summary>The friend who takes things apart and keeps the pieces.</summary>
    Posy,

    /// <summary>The stationmaster.</summary>
    Orrin,

    /// <summary>The ferry keeper.</summary>
    Maud,

    /// <summary>The baker.</summary>
    Dot,

    /// <summary>The chandler at the end of the Planks.</summary>
    Chandler,

    /// <summary>Nell, who keeps the post.</summary>
    Nell,

    /// <summary>Wystan, who sits on the bench at the Landing.</summary>
    Wystan,

    /// <summary>Ida, who sits beside Wystan and disagrees.</summary>
    Ida,

    /// <summary>Jory, who gardens in the Backs.</summary>
    Jory,

    /// <summary>Merrin of the wash house.</summary>
    Merrin,

    /// <summary>Osk, who mends nets on the quay.</summary>
    Osk,

    /// <summary>Tace, who plays the fiddle in the evening.</summary>
    Tace,

    /// <summary>Hale, who lights the lamps.</summary>
    Hale,

    /// <summary>The masked outsider who takes the box and stops to hear it.</summary>
    Cas,

    /// <summary>The masked outsider who commands the others.</summary>
    Vell,

    /// <summary>One more of the outsiders.</summary>
    Outsider,

    /// <summary>Bess, who does other people's washing.</summary>
    Bess,

    /// <summary>Odo, who walks down the lane to walk up it again.</summary>
    Odo,

    /// <summary>Tilda, who sweeps Long Lane, one doorstep at a time.</summary>
    Tilda,

    /// <summary>Gil, who carries things up from the quay and down again.</summary>
    Gil,

    /// <summary>Hob, who mends roofs.</summary>
    Hob,

    /// <summary>Winnie, who has come out for something.</summary>
    Winnie,

    /// <summary>Avice, who keeps the tea room.</summary>
    Avice,

    /// <summary>Rafe, who is building a boat.</summary>
    Rafe,

    /// <summary>Linnet, a girl who is always on her way somewhere.</summary>
    Linnet,

    /// <summary>Pim, a boy who waits for the ducks.</summary>
    Pim,

    /// <summary>Sorrel, who grows beans in the Backs.</summary>
    Sorrel,

    /// <summary>Cuthbert, who leans on the rails of the Planks.</summary>
    Cuthbert,

    /// <summary>Greta, who dyes cloth on Threadside.</summary>
    Greta,

    /// <summary>Barnaby, who makes barrels.</summary>
    Barnaby,

    /// <summary>Perrin, who has been learning at the bakery for as long as anyone remembers.</summary>
    Perrin,

    /// <summary>Alwin, who makes rope below the rooms of the heroes.</summary>
    Alwin,

    /// <summary>Marnie, who keeps the town's records.</summary>
    Marnie,

    /// <summary>Fenner, who keeps the walls, the steps and the bridges.</summary>
    Fenner,

    /// <summary>Tobit, who winds the clocks and is Linnet's uncle.</summary>
    Tobit,

    /// <summary>Corwin, who used to pilot boats in through the shallows.</summary>
    Corwin,

    /// <summary>Hester, who keeps hens with Osgood.</summary>
    Hester,

    /// <summary>Osgood, who keeps hens with Hester.</summary>
    Osgood,

    /// <summary>Isolde, who smokes the fish that others catch.</summary>
    Isolde,

    /// <summary>Basil, who watches birds from the edge of the reeds.</summary>
    Basil,

    /// <summary>Edda, who makes most of what the town wears.</summary>
    Edda,

    /// <summary>Bettany, who sells lemonade and advice halfway up the Stair.</summary>
    Bettany,

    /// <summary>Aldous, who makes and mends pots.</summary>
    Aldous,

    /// <summary>Yara, who makes pots of clay.</summary>
    Yara,

    /// <summary>Ferris, who makes paper, and kites of what tears.</summary>
    Ferris,

    /// <summary>Orla, who keeps bees and makes candles.</summary>
    Orla,

    /// <summary>Silas, who lays hedges and knows where every gap is.</summary>
    Silas,

    /// <summary>Ronan, a carpenter, who shares a house with Elsbeth and has the blue door.</summary>
    Ronan,

    /// <summary>Elsbeth, who paints signs, shares a house with Ronan and has the green door.</summary>
    Elsbeth,

    /// <summary>Ingram, who weaves a cloth with the whole town on it.</summary>
    Ingram,

    /// <summary>Merle, who gathers herbs and makes remedies.</summary>
    Merle,

    /// <summary>Sunniva, who teaches whoever turns up.</summary>
    Sunniva,

    /// <summary>Thane, who looks after the lane where it goes into the mist.</summary>
    Thane,

    /// <summary>Mabel, who keeps the walks of the Planks.</summary>
    Mabel,

    /// <summary>Leopold, who draws maps of Lullmere.</summary>
    Leopold,

    /// <summary>Philippa, who lets rooms to travelers.</summary>
    Philippa,

    /// <summary>Coralie, who makes things of what the water brings.</summary>
    Coralie,

    /// <summary>Agnes, who knits for the Planks and is Pim's grandmother.</summary>
    Agnes,

    /// <summary>Barrow, the taller of two brothers who fish at night.</summary>
    Barrow,

    /// <summary>Tuck, the shorter of two brothers who fish at night.</summary>
    Tuck,

    /// <summary>Lucan, who builds and tunes instruments.</summary>
    Lucan,

    /// <summary>Mr. Pell, who cuts hair and pulls teeth.</summary>
    Pell,

    /// <summary>Isaura, who paints the mere from the same place every day.</summary>
    Isaura,

    /// <summary>Dunstan, who keeps the bell and the buoys.</summary>
    Dunstan
}

/// <summary>What is known of somebody by who they are.</summary>
internal static class TownsfolkExtensions
{
    extension(Townsfolk who)
    {
        /// <summary>Whether they only live in the town and have no part in the story.</summary>
        public bool IsResident => who is >= Townsfolk.Bess and <= Townsfolk.Dunstan;
    }
}
