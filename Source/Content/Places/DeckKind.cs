namespace Markwardt.LingeringSky;

/// <summary>What a deck is made of.</summary>
internal enum DeckKind
{
    /// <summary>Boards on posts over the water.</summary>
    Boards,

    /// <summary>Loose boards on short pegs, as the path to the hulk is laid.</summary>
    Loose,

    /// <summary>Stone steps.</summary>
    Steps,

    /// <summary>A level of worn stone.</summary>
    Stone,

    /// <summary>A stone bridge with low walls.</summary>
    Bridge,

    /// <summary>The bed of the rails on its trestle.</summary>
    Trestle,

    /// <summary>A piece of lane with grass at its sides, torn out of the ground.</summary>
    Torn,

    /// <summary>Wooden steps between two walks of different heights.</summary>
    Flight,

    /// <summary>A round landing of stone, where a stair turns: as long as it is wide.</summary>
    Landing
}
