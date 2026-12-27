namespace Markwardt.LingeringSky;

/// <summary>How far a connection to a host has come.</summary>
internal enum ClientStatus
{
    /// <summary>The host has not let the player in yet.</summary>
    Connecting,

    /// <summary>The player is in the match.</summary>
    Playing,

    /// <summary>The connection is over.</summary>
    Closed
}
