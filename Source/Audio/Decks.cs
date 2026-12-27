namespace Markwardt.LingeringSky;

/// <summary>Two players that take turns, so that one loop fades out while the next one fades in.</summary>
/// <typeparam name="T">What tells one loop from the other. Its first value is silence.</typeparam>
internal sealed class Decks<T>
    where T : struct, Enum
{
    /// <summary>Builds the players.</summary>
    /// <param name="stage">What the players are put into, and which frees them.</param>
    /// <param name="book">Where the loops come from.</param>
    /// <param name="bus">The bus they are heard on.</param>
    /// <param name="fadeSeconds">How long a change takes.</param>
    public Decks(Node stage, ILoopBook<T> book, StringName bus, float fadeSeconds)
    {
        this.book = book;
        this.fadeSeconds = fadeSeconds;

        for (int index = 0; index < players.Length; index++)
        {
            players[index] = new AudioStreamPlayer { Bus = bus, VolumeDb = silent };
            stage.AddChild(players[index]);
        }
    }

    private readonly ILoopBook<T> book;
    private readonly float fadeSeconds;
    private readonly float silent = -60;
    private readonly AudioStreamPlayer[] players = new AudioStreamPlayer[2];
    private T playing;
    private int current;
    private bool isAwaited;

    private bool IsSilent => EqualityComparer<T>.Default.Equals(playing, default);

    /// <summary>Changes what is played. What is not made yet is made beside the game and begins as soon as it is.</summary>
    /// <param name="kind">What to play.</param>
    public void Turn(T kind)
    {
        if (EqualityComparer<T>.Default.Equals(kind, playing))
        {
            return;
        }

        playing = kind;
        current = 1 - current;
        players[current].Stop();
        players[current].Stream = null;
        isAwaited = !IsSilent;
        Begin();
    }

    /// <summary>Goes on with the change.</summary>
    /// <param name="seconds">How long it has been since the last time.</param>
    public void Pass(float seconds)
    {
        Begin();
        float step = seconds * -silent / fadeSeconds;

        for (int index = 0; index < players.Length; index++)
        {
            AudioStreamPlayer player = players[index];
            bool isOn = index == current && !IsSilent && !isAwaited;
            player.VolumeDb = Mathf.MoveToward(player.VolumeDb, isOn ? 0 : silent, step);

            if (!isOn && player.Playing && player.VolumeDb <= silent + 0.5f)
            {
                player.Stop();
            }
        }
    }

    /// <summary>Stops at once and lets go of what was played.</summary>
    public void Hush()
    {
        playing = default;
        isAwaited = false;

        foreach (AudioStreamPlayer player in players)
        {
            player.Stop();
            player.Stream = null;
        }
    }

    private void Begin()
    {
        if (!isAwaited)
        {
            return;
        }

        book.Prepare(playing);

        if (book.IsReady(playing))
        {
            isAwaited = false;
            players[current].Stream = book.Get(playing);
            players[current].VolumeDb = silent;
            players[current].Play();
        }
    }
}
