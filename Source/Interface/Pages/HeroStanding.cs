namespace Markwardt.LingeringSky;

/// <summary>How the hero, the party and the story stand at a moment.</summary>
internal sealed record HeroStanding
{
    /// <summary>The hero.</summary>
    public required PlayerState Self { get; init; }

    /// <summary>The story.</summary>
    public required StoryState Story { get; init; }

    /// <summary>Everyone in the party, the hero included.</summary>
    public required IReadOnlyList<ScoreLine> Party { get; init; }

    /// <summary>The entity of the hero.</summary>
    public required int Own { get; init; }

    /// <summary>The tick that is shown, with its fraction.</summary>
    public double Tick { get; init; }

    /// <summary>Whether something is after the party.</summary>
    public bool IsHunted { get; init; }

    /// <summary>The port friends join on, when the story is told in this game.</summary>
    public int? Port { get; init; }

    /// <summary>Whether things have become serious. Before, there is nothing to measure and no tool to pick.</summary>
    public bool IsSerious => Story.Signs.HasFlag(Signs.Gauges);

    /// <summary>Whether the host is likely to let tools and charms be changed.</summary>
    public bool CanChange => IsSerious && !IsHunted;

    /// <summary>Why tools and charms cannot be changed, or nothing when they can.</summary>
    public string Obstacle => IsHunted ? "Something is after you. Tools and charms stay where they are." : !IsSerious ? "Nobody needs more than their clothes today. Tools come with the chores." : "";
}
