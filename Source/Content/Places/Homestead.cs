namespace Markwardt.LingeringSky;

/// <summary>
/// A house of the town as the home of somebody: its name, its shape and colors, and everything on and around it that shows who lives
/// there. All places are seen with the front of the house toward positive Z, X to the right and the floor behind the door at zero.
/// </summary>
/// <param name="Number">The number beside its door.</param>
/// <param name="Name">What the town calls it.</param>
internal sealed record Homestead(int Number, string Name)
{
    /// <summary>Half its length and half its depth where they differ from those on the map, or null.</summary>
    public Vector2? Half { get; init; }

    /// <summary>How many floors it has below the roof.</summary>
    public int Floors { get; init; } = 1;

    /// <summary>The height of a floor.</summary>
    public float Storey { get; init; } = 2.7f;

    /// <summary>How far above the ground or the walk before it its floor lies, beyond what every floor does.</summary>
    public float Raise { get; init; }

    /// <summary>How far to the right of the middle its door is.</summary>
    public float Door { get; init; }

    /// <summary>The shape of its roof.</summary>
    public RoofShape Shape { get; init; }

    /// <summary>How far the ridge is above the eaves.</summary>
    public float Pitch { get; init; } = 2.6f;

    /// <summary>How much further the roof comes down behind than in front.</summary>
    public float Drop { get; init; }

    /// <summary>How far the roof reaches beyond the walls.</summary>
    public float Overhang { get; init; } = 0.45f;

    /// <summary>How far everything above the first floor stands out over it, along X and Z.</summary>
    public Vector2 Jetty { get; init; }

    /// <summary>What its roof is covered with.</summary>
    public RoofCover Cover { get; init; }

    /// <summary>The color of its roof.</summary>
    public required Color Roof { get; init; }

    /// <summary>What its walls are made of.</summary>
    public WallKind Walls { get; init; }

    /// <summary>The color of its walls.</summary>
    public required Color Wall { get; init; }

    /// <summary>What the walls above the first floor are made of, or null for the same as below.</summary>
    public WallKind? UpperWalls { get; init; }

    /// <summary>The color of the walls above the first floor, or null for the same as below.</summary>
    public Color? UpperWall { get; init; }

    /// <summary>The colors of its four walls from the front to the right around it, where no two are alike, or nothing.</summary>
    public IReadOnlyList<Color> Sides { get; init; } = [];

    /// <summary>The color of its door.</summary>
    public required Color Paint { get; init; }

    /// <summary>The color of its shutters.</summary>
    public required Color Shutter { get; init; }

    /// <summary>The color of its beams, or null for dark wood.</summary>
    public Color? Beam { get; init; }

    /// <summary>Whether its windows have shutters.</summary>
    public bool HasShutters { get; init; } = true;

    /// <summary>Whether its shutters are closed all day.</summary>
    public bool IsShut { get; init; }

    /// <summary>The color of its curtains, or null where none can be seen.</summary>
    public Color? Curtain { get; init; }

    /// <summary>Whether flowers stand before its windows.</summary>
    public bool HasFlowers { get; init; }

    /// <summary>Whether a little roof covers its door.</summary>
    public bool HasHood { get; init; }

    /// <summary>Whether its door is round at the top.</summary>
    public bool HasRoundDoor { get; init; }

    /// <summary>Whether ivy grows on its right side.</summary>
    public bool HasIvy { get; init; }

    /// <summary>The middle of the board with its name on the front, or null for beside the door under the number.</summary>
    public Vector2? Board { get; init; }

    /// <summary>Its chimney.</summary>
    public required Chimney Chimney { get; init; }

    /// <summary>What is built onto it.</summary>
    public IReadOnlyList<Wing> Wings { get; init; } = [];

    /// <summary>What hangs on its walls or is set into them.</summary>
    public IReadOnlyList<Trinket> Trinkets { get; init; } = [];

    /// <summary>What stands around it.</summary>
    public IReadOnlyList<Belonging> Belongings { get; init; } = [];

    /// <summary>Boards laid beside it where it stands over water, as X and Z.</summary>
    public IReadOnlyList<Rect2> Stages { get; init; } = [];
}
