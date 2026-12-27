namespace Markwardt.LingeringSky;

/// <summary>Where one of the people of the story is when a drama begins.</summary>
/// <param name="Who">Who.</param>
/// <param name="Mark">Where.</param>
/// <param name="Habit">What they do while nothing else is asked of them.</param>
internal sealed record Entrance(Townsfolk Who, Footmark Mark, FolkGesture Habit = FolkGesture.Stand)
{
    /// <summary>What they hold in both arms.</summary>
    public PropKind Holds { get; init; }

    /// <summary>Whether they stay where the drama leaves them. Everybody else is back where they were before it, since the picture is dark or cuts then.</summary>
    public bool Stays { get; init; }
}
