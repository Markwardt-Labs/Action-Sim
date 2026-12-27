namespace Markwardt.LingeringSky;

/// <summary>
/// Plays a client's own player ahead of the host, so that the player answers the buttons at once, and puts it right when the host
/// saw it differently.
/// </summary>
internal sealed class ClientPrediction(PlayerMotor motor)
{
    private readonly SortedDictionary<int, PlayerInput> inputs = [];
    private readonly Dictionary<int, int[]> predicted = [];
    private readonly List<BodyInfo> reckoned = [];
    private readonly int longestReckoning = 15;
    private IReadOnlyList<BodyInfo> others = [];
    private int othersTick;

    /// <summary>The player as predicted for the newest tick.</summary>
    public PlayerState State { get; private set; } = new();

    /// <summary>The player as predicted for the tick before.</summary>
    public PlayerState Previous { get; private set; } = new();

    /// <summary>The newest tick predicted.</summary>
    public int Tick { get; private set; }

    /// <summary>How far the player is still shown from where it is predicted, while a correction fades.</summary>
    public Vector3 Error { get; private set; }

    /// <summary>How often the host saw the player somewhere else than predicted.</summary>
    public int Corrections { get; private set; }

    /// <summary>How far the host has moved the player from where it was predicted, all corrections taken together, in meters.</summary>
    public float Drift { get; private set; }

    /// <summary>The input of the newest tick.</summary>
    public PlayerInput Last { get; private set; }

    /// <summary>Whether the player is in a fight, by the rule that decides whether they can sprint.</summary>
    public bool IsFighting => motor.IsFighting(State, Last, Tick, Others(Tick));

    /// <summary>Predicts the next tick.</summary>
    /// <param name="input">The input for it.</param>
    public void Step(PlayerInput input)
    {
        Previous = State.Clone();
        Tick++;
        Last = input;
        inputs[Tick] = input;
        motor.Step(State, input, Tick, Others(Tick));
        predicted[Tick] = StateCodec<PlayerState>.Write(State);
    }

    /// <summary>Takes the host's word for a tick and plays the inputs since then again if it differs from what was predicted.</summary>
    /// <param name="tick">The tick.</param>
    /// <param name="values">The player's state at that tick.</param>
    /// <param name="bodies">Everything else that has a body, as of that tick.</param>
    public void Reconcile(int tick, int[] values, IReadOnlyList<BodyInfo> bodies)
    {
        others = bodies;
        othersTick = tick;

        if (tick > Tick)
        {
            // Nothing is predicted that far: this is the host's first word, or a frame took so long that the host got ahead.
            State = StateCodec<PlayerState>.Read(values);
            Previous = State.Clone();
            Tick = tick;
            inputs.Clear();
            predicted.Clear();
            return;
        }

        foreach (int old in inputs.Keys.TakeWhile(old => old <= tick).ToArray())
        {
            inputs.Remove(old);
            predicted.Remove(old, out int[]? guess);

            if (old == tick && guess is not null && guess.AsSpan().SequenceEqual(values))
            {
                return;
            }
        }

        Vector3 guessed = State.Position;
        Vector3 shown = guessed + Error;
        State = StateCodec<PlayerState>.Read(values);
        Previous = State.Clone();

        foreach ((int repeated, PlayerInput input) in inputs)
        {
            Previous = State.Clone();
            motor.Step(State, input, repeated, Others(repeated));
            predicted[repeated] = StateCodec<PlayerState>.Write(State);
        }

        Vector3 error = shown - State.Position;

        // What is left of an earlier correction is still fading and is not a new one.
        if (guessed.DistanceTo(State.Position) > 0.02f)
        {
            Corrections++;
            Drift += guessed.DistanceTo(State.Position);
        }

        // Small corrections are blended away; a large one is a blow that threw the player and should look like it.
        Error = error.Length() < 4 ? error : Vector3.Zero;
    }

    /// <summary>Lets what is left of a correction fade.</summary>
    /// <param name="delta">The seconds that passed.</param>
    public void Settle(float delta)
        => Error = Error.Length() < 0.005f ? Vector3.Zero : Error * MathF.Exp(-14 * delta);

    /// <summary>Gives the newest inputs, which the host may not have yet.</summary>
    /// <param name="count">The most inputs to give.</param>
    /// <returns>The tick of the first input and the inputs.</returns>
    public (int FirstTick, IReadOnlyList<PlayerInput> Inputs) Unconfirmed(int count)
    {
        PlayerInput[] recent = [.. inputs.Values.TakeLast(count)];
        return (Tick - recent.Length + 1, recent);
    }

    // The others are known as the host last told them, some ticks before the one predicted. They are taken to have gone on as they went: whoever closes in on an enemy that walks would otherwise aim at where it no longer is, and be put right every time. The host shows its motors the bodies as the tick before left them, so the tick after the one it told of needs no reckoning at all.
    private List<BodyInfo> Others(int tick)
    {
        float seconds = Math.Clamp(tick - 1 - othersTick, 0, longestReckoning) * SimTime.Delta;
        reckoned.Clear();

        foreach (BodyInfo other in others)
        {
            reckoned.Add(other.After(seconds));
        }

        return reckoned;
    }
}
