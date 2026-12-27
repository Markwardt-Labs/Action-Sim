namespace Markwardt.LingeringSky;

/// <summary>What a surface of a place is covered with. Each has a tiling picture, and the numbers are the places of those in the stack of them.</summary>
internal enum Coating
{
    /// <summary>Paint and nothing else, with the strokes of a broad brush.</summary>
    Plain,

    /// <summary>Old limewash that has come off in places.</summary>
    Plaster,

    /// <summary>A wall of stones as they were found.</summary>
    Rubble,

    /// <summary>The face of a single stone.</summary>
    Stone,

    /// <summary>Boards side by side, six to a picture, which run along it.</summary>
    Boards,

    /// <summary>The grain of a single piece of wood, along the picture.</summary>
    Wood,

    /// <summary>Clay tiles with round ends in eight courses of eight.</summary>
    Tiles,

    /// <summary>Wooden shingles in eight courses.</summary>
    Shingles,

    /// <summary>Slates in eight courses.</summary>
    Slates,

    /// <summary>Straw or reed, along the picture.</summary>
    Thatch,

    /// <summary>Bark, which cracks along the picture.</summary>
    Bark,

    /// <summary>Worn cobbles.</summary>
    Cobbles,

    /// <summary>Grass.</summary>
    Grass,

    /// <summary>Trodden earth with small stones in it.</summary>
    Earth,

    /// <summary>Fallen leaves, close together.</summary>
    Leaves,

    /// <summary>Sand in ripples.</summary>
    Sand,

    /// <summary>Wet mud.</summary>
    Mud,

    /// <summary>Broken rock.</summary>
    Rock,

    /// <summary>The pictures on the signs of the town, four by four.</summary>
    Emblems,

    /// <summary>The numbers beside the doors and other small drawings, four by four.</summary>
    Numerals,

    /// <summary>Cloth in stripes, four to a picture.</summary>
    Stripes,

    /// <summary>Coarse cloth.</summary>
    Canvas,

    /// <summary>A window of small panes, two by three, with its bars.</summary>
    Panes,

    /// <summary>Nets.</summary>
    Netting,

    /// <summary>The letters on the boards beside the doors, six by six, on a ground of whatever color they are laid on.</summary>
    Letters
}
