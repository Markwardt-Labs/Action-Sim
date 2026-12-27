namespace Markwardt.LingeringSky;

/// <summary>What grows, as it is painted on a card that is cut out along it. The numbers are the places in the picture of all of them, in rows of four.</summary>
internal enum Spray
{
    /// <summary>A bunch of broad leaves.</summary>
    Bunch,

    /// <summary>Another bunch of broad leaves.</summary>
    Bough,

    /// <summary>A loose bunch, for the rim of a crown.</summary>
    Wisp,

    /// <summary>Small leaves, as on a pear tree.</summary>
    Small,

    /// <summary>Hanging twigs of a willow.</summary>
    Willow,

    /// <summary>Hanging twigs with fewer leaves.</summary>
    Trail,

    /// <summary>The dense leaves of a hedge.</summary>
    Hedge,

    /// <summary>Leaves that climb a wall.</summary>
    Ivy,

    /// <summary>A tuft of grass.</summary>
    Tuft,

    /// <summary>Tall grass that has gone to seed.</summary>
    Seeds,

    /// <summary>Weeds.</summary>
    Weed,

    /// <summary>Small flowers among leaves.</summary>
    Flowers,

    /// <summary>Reeds with their brown heads.</summary>
    Reed,

    /// <summary>What grows on the bed of the mere.</summary>
    Waterweed,

    /// <summary>Fallen leaves, seen from above.</summary>
    Litter,

    /// <summary>Cabbage leaves, seen from the side.</summary>
    Cabbage,

    /// <summary>Leaves close together, with nothing to be seen between them.</summary>
    Mass,

    /// <summary>Needles close together, with nothing to be seen between them.</summary>
    Pelt,

    /// <summary>Bark, for trunks that are only seen from afar.</summary>
    Bark,

    /// <summary>A bough of a conifer, which hangs down from its stem at the top.</summary>
    Needle,

    /// <summary>A dense curtain of willow twigs that ends unevenly.</summary>
    Veil,

    /// <summary>Short, dense grass.</summary>
    Turf,

    /// <summary>Tall grass that bends over.</summary>
    Meadow,

    /// <summary>Broad blades, as they grow where it is damp.</summary>
    Blades,

    /// <summary>Clover in bloom.</summary>
    Clover,

    /// <summary>Daisies.</summary>
    Daisy,

    /// <summary>Bellflowers.</summary>
    Bell,

    /// <summary>Heather in bloom.</summary>
    Heather,

    /// <summary>A frond of fern.</summary>
    Fern,

    /// <summary>Feathery seed heads.</summary>
    Plume,

    /// <summary>Canes of bramble with berries.</summary>
    Bramble,

    /// <summary>Leaves with blossoms among them.</summary>
    Blossom
}

/// <summary>Finds a spray in the picture of all of them.</summary>
internal static class SprayExtensions
{
    extension(Spray spray)
    {
        /// <summary>How many sprays lie side by side and one below the other.</summary>
        public static Vector2I Grid => new(4, 8);

        /// <summary>How large a spray is, as shares of the picture.</summary>
        public static Vector2 Extent => Vector2.One / (Vector2)Spray.Grid;

        /// <summary>The upper left corner of the spray, as shares of the picture.</summary>
        public Vector2 Corner => new Vector2((int)spray % Spray.Grid.X, (int)spray / Spray.Grid.X) * Spray.Extent;
    }
}
