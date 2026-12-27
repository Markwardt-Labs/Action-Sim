namespace Markwardt.LingeringSky;

/// <summary>The effects that stay in a place for a while. The numbers are sent.</summary>
internal enum ZoneKind
{
    /// <summary>Fire circling a caster.</summary>
    FlareRing,

    /// <summary>Lightning falling on a place.</summary>
    VoltStorm,

    /// <summary>Healing light around a caster.</summary>
    MendBloom,

    /// <summary>A vortex that draws enemies in.</summary>
    PullVortex,

    /// <summary>A barrier around a caster.</summary>
    MirrorDome,

    /// <summary>The burst a barrier answers blows with.</summary>
    MirrorBurst,

    /// <summary>A wave that runs outward over the ground and can be jumped.</summary>
    Shockwave,

    /// <summary>The burst of a change of form.</summary>
    SurgeBurst,

    /// <summary>The burst a boss breaks free with.</summary>
    RevengeBurst,

    /// <summary>The crash of a toppled bulwark.</summary>
    Crash,

    /// <summary>The slow wave of a toller's bell coming down, which can be jumped.</summary>
    TollWave,

    /// <summary>The wave of light the Magpie comes down with, which can be jumped.</summary>
    ShineWave,

    /// <summary>The beat of wings the Magpie breaks free with.</summary>
    WingBurst
}
