namespace Markwardt.LingeringSky;

/// <summary>The stages of a match. The numbers are sent.</summary>
internal enum MatchPhase
{
    /// <summary>Waiting for the host to begin, with a training post to try things on.</summary>
    Lobby,

    /// <summary>A round is announced.</summary>
    Intro,

    /// <summary>A round is being fought.</summary>
    Fight,

    /// <summary>A round is cleared.</summary>
    Cleared,

    /// <summary>The match is over and the scores are shown.</summary>
    Results
}
