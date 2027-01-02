namespace Markwardt.LingeringSky;

/// <summary>The numbers both ends of a connection agree on.</summary>
internal static class NetConfig
{
    /// <summary>The version of the protocol and of the simulation. Hosts and players of different versions do not play together.</summary>
    public static readonly uint Version = 17;

    /// <summary>The UDP port a host listens on unless told otherwise.</summary>
    public static readonly int DefaultPort = 27972;

    /// <summary>The ports a story is told on when the one it was meant for is taken. Whoever looks for matches asks on these as well.</summary>
    public static readonly IReadOnlyList<int> SparePorts = [27973, 27974, 27975];

    /// <summary>How many ticks pass between snapshots.</summary>
    public static readonly int SnapshotInterval = 2;

    /// <summary>How many ticks pass between input packets.</summary>
    public static readonly int InputInterval = 1;

    /// <summary>The most inputs one packet repeats.</summary>
    public static readonly int MaxInputs = 16;

    /// <summary>The most commands one packet carries.</summary>
    public static readonly int MaxCommands = 8;

    /// <summary>The longest datagram sent in one piece, which fits every common path without being split by the network.</summary>
    public static readonly int MaxDatagram = 1200;

    /// <summary>How long either end waits for the other before it gives up.</summary>
    public static readonly int TimeoutSeconds = 12;

    /// <summary>The longest name a player may have.</summary>
    public static readonly int MaxName = 16;

    /// <summary>The longest name a match may have.</summary>
    public static readonly int MaxTitle = 32;

    /// <summary>Makes text from the network safe to show.</summary>
    /// <param name="text">The text.</param>
    /// <param name="length">The most letters to keep.</param>
    /// <returns>The text without control characters, trimmed and cut to length.</returns>
    public static string Clean(string text, int length)
    {
        string clean = string.Concat(text.Where(letter => !char.IsControl(letter))).Trim();

        if (clean.Length <= length)
        {
            return clean;
        }

        // Half of a letter that takes two places is none.
        return clean[..(char.IsHighSurrogate(clean[length - 1]) ? length - 1 : length)].TrimEnd();
    }
}
