namespace Markwardt.LingeringSky;

/// <summary>
/// A few threads that work off beside the game what they are given: first what somebody waits for, then what is only made ahead of time,
/// which is told by <see cref="TaskCreationOptions.PreferFairness" />. Whoever waits for a piece of work that nobody has begun does it
/// alone, so that a thread that waits never needs another one to be free.
/// </summary>
/// <param name="size">How many threads there are.</param>
internal sealed class Crew(int size) : TaskScheduler
{
    private readonly Queue<Task> urgent = new();
    private readonly Queue<Task> later = new();
    private readonly Lock door = new();
    private int busy;
    private int given;
    private int finished;

    /// <summary>How many pieces of work have been handed over so far.</summary>
    public int Given => Volatile.Read(ref given);

    /// <summary>How many of those the threads have done with.</summary>
    public int Finished => Volatile.Read(ref finished);

    /// <summary>Whether nothing is being made and nothing waits to be.</summary>
    public bool IsIdle
    {
        get
        {
            lock (door)
            {
                return busy == 0 && urgent.Count == 0 && later.Count == 0;
            }
        }
    }

    /// <inheritdoc />
    public override int MaximumConcurrencyLevel => size;

    /// <inheritdoc />
    protected override IEnumerable<Task> GetScheduledTasks()
    {
        lock (door)
        {
            return [.. urgent, .. later];
        }
    }

    /// <inheritdoc />
    protected override void QueueTask(Task task)
    {
        lock (door)
        {
            (task.CreationOptions.HasFlag(TaskCreationOptions.PreferFairness) ? later : urgent).Enqueue(task);
            given++;

            if (busy == size)
            {
                return;
            }

            busy++;
        }

        ThreadPool.UnsafeQueueUserWorkItem(_ => Work(), null);
    }

    /// <inheritdoc />
    protected override bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued)
        => TryExecuteTask(task);

    private void Work()
    {
        while (Next() is { } task)
        {
            TryExecuteTask(task);
            Interlocked.Increment(ref finished);
        }
    }

    private Task? Next()
    {
        lock (door)
        {
            if (urgent.TryDequeue(out Task? task) || later.TryDequeue(out task))
            {
                return task;
            }

            busy--;
            return null;
        }
    }
}
