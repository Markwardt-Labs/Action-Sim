namespace Markwardt.LingeringSky;

/// <summary>The stages of a bout. The numbers are sent.</summary>
internal enum BoutPhase
{
    /// <summary>Waiting for those who are to fight it, or for a court.</summary>
    Waiting,

    /// <summary>The fighters stand on their court and a fight is about to begin.</summary>
    Ready,

    /// <summary>They fight.</summary>
    Fight,

    /// <summary>A fight has just been decided.</summary>
    Over,

    /// <summary>The bout is decided.</summary>
    Done
}
