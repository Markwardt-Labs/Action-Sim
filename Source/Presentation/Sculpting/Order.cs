namespace Markwardt.LingeringSky;

/// <summary>Something that takes long to make. It is made beside the game once somebody orders it ahead of time, or else on the spot when it is needed.</summary>
/// <typeparam name="T">What is made.</typeparam>
/// <param name="make">Makes it, on whichever thread comes first. It must not touch anything of the engine.</param>
internal sealed class Order<T>(Func<T> make)
{
    private readonly Lazy<T> result = new(make);
    private int asked;
    private int begun;
    private volatile bool isBroken;

    /// <summary>Whether nobody would have to wait for it.</summary>
    public bool IsReady => result.IsValueCreated || isBroken;

    /// <summary>What was made. Whoever asks before it is ready waits for it.</summary>
    public T Value => result.Value;

    /// <summary>Has it made beside the game. Whoever asks a second time is waiting for it, so it is then made before everything that was only ordered ahead of time.</summary>
    public void Start()
    {
        if (asked < 2 && !IsReady)
        {
            asked++;
            Task.Factory.StartNew(Make, CancellationToken.None, asked == 1 ? TaskCreationOptions.PreferFairness : TaskCreationOptions.None, Workshop.Scheduler);
        }
    }

    private void Make()
    {
        if (Interlocked.Exchange(ref begun, 1) == 0)
        {
            try
            {
                _ = result.Value;
            }
            catch (Exception)
            {
                // It is kept and thrown again for whoever asks for the value.
                isBroken = true;
            }
        }
    }
}
