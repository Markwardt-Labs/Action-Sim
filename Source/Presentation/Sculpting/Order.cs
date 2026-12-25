namespace Markwardt.ActionSim;

/// <summary>Something that takes long to make. It is made beside the game once somebody orders it ahead of time, or else on the spot when it is needed.</summary>
/// <typeparam name="T">What is made.</typeparam>
/// <param name="make">Makes it, on whichever thread comes first. It must not touch anything of the engine.</param>
internal sealed class Order<T>(Func<T> make)
{
    private readonly Lazy<T> result = new(make);
    private Task? work;

    /// <summary>Whether nobody would have to wait for it.</summary>
    public bool IsReady => result.IsValueCreated || work is { IsCompleted: true };

    /// <summary>What was made. Whoever asks before it is ready waits for it.</summary>
    public T Value => result.Value;

    /// <summary>Has it made beside the game, unless that was asked for already.</summary>
    public void Start()
        => work ??= Task.Factory.StartNew(() => result.Value, CancellationToken.None, TaskCreationOptions.None, Workshop.Scheduler);
}
