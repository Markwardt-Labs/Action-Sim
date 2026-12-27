namespace Markwardt.LingeringSky;

/// <summary>What the ground is made of, which decides how a step on it sounds.</summary>
internal enum Surface
{
    /// <summary>Cobbles, slabs and walls.</summary>
    Stone,

    /// <summary>Boards.</summary>
    Wood,

    /// <summary>Grass and earth.</summary>
    Grass,

    /// <summary>Mud and shallow water.</summary>
    Wet,

    /// <summary>Roof tiles.</summary>
    Tile,

    /// <summary>The sand on the bed of the mere.</summary>
    Sand
}
