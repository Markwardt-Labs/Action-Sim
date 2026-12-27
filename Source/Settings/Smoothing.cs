namespace Markwardt.LingeringSky;

/// <summary>How the jagged edges of the picture are smoothed.</summary>
internal enum Smoothing
{
    /// <summary>Not at all.</summary>
    Off,

    /// <summary>By a filter over the finished picture.</summary>
    Smaa,

    /// <summary>By two samples at every edge.</summary>
    Msaa2,

    /// <summary>By four samples at every edge.</summary>
    Msaa4,

    /// <summary>By eight samples at every edge.</summary>
    Msaa8
}
