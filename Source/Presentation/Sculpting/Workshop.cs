namespace Markwardt.LingeringSky;

/// <summary>
/// The threads on which everything that takes long to make is made beside the game. There are never more at work than leave half of the
/// processor to the game itself, however much is asked for at once.
/// </summary>
internal static class Workshop
{
    /// <summary>The threads themselves, which can tell how far they are.</summary>
    public static Crew Crew { get; } = new(Math.Max(Environment.ProcessorCount / 2, 1));

    /// <summary>What hands out the work.</summary>
    public static TaskScheduler Scheduler => Crew;

    /// <summary>How work that falls into many small pieces is spread over the threads.</summary>
    public static ParallelOptions Spread { get; } = new() { TaskScheduler = Scheduler };
}
