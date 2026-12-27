namespace Markwardt.LingeringSky;

/// <summary>The sounds of the game, all of which are synthesized beside it while it starts rather than read from files.</summary>
internal interface ISoundBank
{
    /// <summary>What can be heard all the time in a place.</summary>
    ILoopBook<AmbienceKind> Ambiences { get; }

    /// <summary>Gets a sound, waiting for it if it is not made yet. Only the main thread may ask.</summary>
    /// <param name="kind">Which.</param>
    /// <returns>The sound.</returns>
    AudioStreamWav Get(SoundKind kind);
}

/// <inheritdoc cref="ISoundBank" />
internal sealed class SoundBank : ISoundBank
{
    /// <summary>Has every sound made beside the game.</summary>
    public SoundBank()
    {
        foreach (SoundKind kind in Enum.GetValues<SoundKind>())
        {
            Order<Recording> order = new(() => Make(kind));
            order.Start();
            orders.Add(kind, order);
        }
    }

    private readonly Dictionary<SoundKind, Order<Recording>> orders = [];
    private readonly Dictionary<SoundKind, AudioStreamWav> sounds = [];

    /// <inheritdoc />
    public ILoopBook<AmbienceKind> Ambiences { get; } = new AmbienceBook();

    /// <inheritdoc />
    public AudioStreamWav Get(SoundKind kind)
    {
        if (!sounds.TryGetValue(kind, out AudioStreamWav? sound))
        {
            sound = orders[kind].Value.Press();
            sounds.Add(kind, sound);
            orders.Remove(kind);
        }

        return sound;
    }

    private Recording Make(SoundKind kind)
        => new FightFoley(23 + (int)kind).Make(kind) ?? new StoryFoley(23 + (int)kind).Make(kind);
}
