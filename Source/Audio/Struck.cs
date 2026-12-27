namespace Markwardt.LingeringSky;

/// <summary>A kind of tone that is struck or plucked and then dies away, made up of partials that each die in their own time.</summary>
internal sealed record Struck
{
    /// <summary>The partials of a string that is plucked.</summary>
    /// <param name="count">How many there are.</param>
    /// <param name="place">Where along the string it is plucked, as a share of its length.</param>
    /// <param name="tilt">How much weaker the higher ones are.</param>
    /// <param name="decay">How fast the lowest one dies away.</param>
    /// <param name="rise">How much faster each further one dies away.</param>
    /// <returns>The partials.</returns>
    public static IReadOnlyList<(float Ratio, float Level, float Decay)> String(int count, float place, float tilt, float decay, float rise)
        => [.. Enumerable.Range(1, count).Select(number => (
            number * MathF.Sqrt(1 + (0.00012f * number * number)),
            MathF.Abs(MathF.Sin(MathF.PI * number * place)) / MathF.Pow(number, tilt),
            decay * (1 + (rise * (number - 1)))))];

    /// <summary>What it rings with: how many times higher than the note, how loud, and how fast it dies away.</summary>
    public required IReadOnlyList<(float Ratio, float Level, float Decay)> Partials { get; init; }

    /// <summary>How long it takes to sound in full, in seconds.</summary>
    public float Attack { get; init; } = 0.002f;

    /// <summary>How long it rings on after its note is over, in seconds.</summary>
    public float Release { get; init; } = 0.12f;

    /// <summary>How much faster high notes die away than low ones, from zero to one.</summary>
    public float Slope { get; init; } = 0.6f;

    /// <summary>How much is heard of whatever strikes it.</summary>
    public float Touch { get; init; }

    /// <summary>Plays one note.</summary>
    /// <param name="frequency">Its height in hertz.</param>
    /// <param name="seconds">How long it is held.</param>
    /// <param name="random">What the noise of the touch is drawn from.</param>
    /// <returns>The samples.</returns>
    public float[] Play(float frequency, float seconds, Random random)
    {
        float haste = 1 - Slope + (Slope * MathF.Sqrt(frequency / 440));
        float slowest = Partials.Min(partial => partial.Decay) * haste;
        float ring = MathF.Min(seconds + Release, 7 / slowest);
        float[] strip = new float[(int)(ring * Tape.Rate)];
        float whole = Partials.Sum(partial => partial.Level);

        foreach ((float ratio, float level, float decay) in Partials)
        {
            if (frequency * ratio < Tape.Rate * 0.46f)
            {
                Add(strip, frequency * ratio, level / whole, decay * haste);
            }
        }

        int attack = Math.Max((int)(Attack * Tape.Rate), 1);
        int held = (int)(seconds * Tape.Rate);

        for (int index = 0; index < strip.Length; index++)
        {
            float edge = MathF.Min(1, (float)index / attack) * MathF.Min(1, (strip.Length - index) / 120f);
            strip[index] *= index > held ? edge * MathF.Exp(-5f * (index - held) / (Release * Tape.Rate)) : edge;
        }

        float last = 0;

        for (int index = 0; Touch > 0 && index < Math.Min(strip.Length, Tape.Rate / 40); index++)
        {
            last += (((random.NextSingle() * 2) - 1) - last) * 0.5f;
            strip[index] += last * Touch * MathF.Exp(-index * 220f / Tape.Rate);
        }

        return strip;
    }

    // Turning a pointer a little further for every sample is many times cheaper than asking for a sine.
    private void Add(float[] strip, float frequency, float level, float decay)
    {
        (double sine, double cosine) = Math.SinCos(Math.Tau * frequency / Tape.Rate);
        double shrink = Math.Exp(-decay / Tape.Rate);
        float turnX = (float)(cosine * shrink);
        float turnY = (float)(sine * shrink);
        float x = level;
        float y = 0;
        int count = Math.Min(strip.Length, (int)(MathF.Log(MathF.Max(level, 0.0002f) / 0.0001f) / decay * Tape.Rate) + 1);

        for (int index = 0; index < count; index++)
        {
            strip[index] += y;
            float next = (x * turnX) - (y * turnY);
            y = (x * turnY) + (y * turnX);
            x = next;
        }
    }
}
