namespace Markwardt.LingeringSky;

/// <summary>How a host is set up.</summary>
internal sealed record ServerOptions
{
    /// <summary>The name the match is found under.</summary>
    public string Name { get; init; } = "Lingering Sky";

    /// <summary>The seed of everything the match leaves to chance.</summary>
    public uint Seed { get; init; } = 1;

    /// <summary>The kind of battle the match is set up for until its leader picks another.</summary>
    public BattleKind Battle { get; init; }

    /// <summary>How far the story has come that is told, or null for a match.</summary>
    public JourneyRecord? Journey { get; init; }

    /// <summary>Whether the story waits until everyone who has come has made a hero.</summary>
    public bool Gathers { get; init; }

    /// <summary>Whether somebody plays in the match on the machine that hosts it. They are let in before anybody from elsewhere, so that the match is theirs to lead.</summary>
    public bool IsPlayedHere { get; init; }
}
