namespace Markwardt.ActionSim;

/// <summary>
/// The threads on which everything that takes long to make is made beside the game. There are never more at work than leave half of the
/// processor to the game itself, however much is asked for at once.
/// </summary>
internal static class Workshop
{
    /// <summary>What hands out the work.</summary>
    public static TaskScheduler Scheduler { get; } = new ConcurrentExclusiveSchedulerPair(TaskScheduler.Default, Math.Max(Environment.ProcessorCount / 2, 1)).ConcurrentScheduler;

    /// <summary>How work that falls into many small pieces is spread over the threads.</summary>
    public static ParallelOptions Spread { get; } = new() { TaskScheduler = Scheduler };
}
