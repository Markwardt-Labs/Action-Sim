namespace Markwardt.LingeringSky;

/// <summary>Sound that goes round and round without a seam, made in code when it is first asked for.</summary>
/// <typeparam name="T">What tells one from the other.</typeparam>
internal interface ILoopBook<T>
    where T : struct, Enum
{
    /// <summary>Has one made beside the game, unless that was asked for already, so that nobody has to wait for it later.</summary>
    /// <param name="kind">Which.</param>
    void Prepare(T kind);

    /// <summary>Tells whether one can be had without waiting.</summary>
    /// <param name="kind">Which.</param>
    /// <returns>Whether it is made.</returns>
    bool IsReady(T kind);

    /// <summary>Gets one, waiting for it if it is not made yet. Only the main thread may ask.</summary>
    /// <param name="kind">Which.</param>
    /// <returns>The sound, or null for silence.</returns>
    AudioStreamWav? Get(T kind);
}

/// <inheritdoc cref="ILoopBook{T}" />
internal abstract class LoopBook<T> : ILoopBook<T>
    where T : struct, Enum
{
    /// <summary>Opens the book, in which nothing is made yet.</summary>
    protected LoopBook()
        => orders = Enum.GetValues<T>().ToDictionary(kind => kind, kind => new Order<Recording?>(() => Make(kind)));

    private readonly Dictionary<T, Order<Recording?>> orders;
    private readonly Dictionary<T, AudioStreamWav?> pressed = [];

    /// <inheritdoc />
    public void Prepare(T kind)
    {
        if (orders.TryGetValue(kind, out Order<Recording?>? order))
        {
            order.Start();
        }
    }

    /// <inheritdoc />
    public bool IsReady(T kind)
        => pressed.ContainsKey(kind) || orders[kind].IsReady;

    /// <inheritdoc />
    public AudioStreamWav? Get(T kind)
    {
        if (!pressed.TryGetValue(kind, out AudioStreamWav? sound))
        {
            sound = orders[kind].Value?.Press();
            pressed.Add(kind, sound);

            // The engine has a copy of its own now, and the longest pieces are some megabytes large.
            orders.Remove(kind);
        }

        return sound;
    }

    /// <summary>Makes one, on any thread.</summary>
    /// <param name="kind">Which.</param>
    /// <returns>The sound, or null for silence.</returns>
    protected abstract Recording? Make(T kind);
}
