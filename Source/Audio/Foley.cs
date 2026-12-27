namespace Markwardt.LingeringSky;

/// <summary>The bench at which single sounds are made. Each is made on whichever thread asks for it, so a bench is never shared.</summary>
/// <param name="seed">What its noise is drawn from, so that a sound is the same every time it is made.</param>
internal abstract class Foley(int seed)
{
    private readonly Random random = new(seed);

    /// <summary>Draws noise.</summary>
    /// <returns>A number from minus one to one.</returns>
    protected float Noise()
        => (random.NextSingle() * 2) - 1;

    /// <summary>Draws a number.</summary>
    /// <param name="least">The least it can be.</param>
    /// <param name="most">The most it can be.</param>
    /// <returns>The number.</returns>
    protected float Between(float least, float most)
        => least + (random.NextSingle() * (most - least));

    /// <summary>A pure tone that keeps its height.</summary>
    /// <param name="time">The moment, in seconds.</param>
    /// <param name="frequency">Its height in hertz.</param>
    /// <returns>The sample.</returns>
    protected float Tone(float time, float frequency)
        => MathF.Sin(MathF.Tau * frequency * time);

    /// <summary>What dies away.</summary>
    /// <param name="time">The moment, in seconds.</param>
    /// <param name="speed">How fast.</param>
    /// <returns>What is left of it.</returns>
    protected float Fade(float time, float speed)
        => MathF.Exp(-speed * MathF.Max(time, 0));

    /// <summary>What swells and ebbs once over a span, and is silent outside it.</summary>
    /// <param name="time">The moment, in seconds.</param>
    /// <param name="span">How long it lasts.</param>
    /// <returns>How much there is of it.</returns>
    protected float Hump(float time, float span)
        => time <= 0 || time >= span ? 0 : MathF.Sin(MathF.PI * time / span);

    /// <summary>What is there at once and then dies away, without the click of a sudden beginning.</summary>
    /// <param name="time">The moment, in seconds.</param>
    /// <param name="rise">How long it takes to be there.</param>
    /// <param name="speed">How fast it dies away.</param>
    /// <returns>How much there is of it.</returns>
    protected float Pluck(float time, float rise, float speed)
        => MathF.Min(1, time / rise) * MathF.Exp(-speed * time);

    /// <summary>Cuts a strip out of whatever a formula gives.</summary>
    /// <param name="seconds">How long it is.</param>
    /// <param name="wave">The sample of each moment.</param>
    /// <param name="brightness">What a dull filter leaves of it: one lets everything through, small values only a rumble.</param>
    /// <returns>The samples.</returns>
    protected float[] Shape(float seconds, Func<float, float> wave, float brightness = 1)
    {
        float[] strip = new float[(int)(seconds * Tape.Rate)];
        float smooth = 0;

        for (int index = 0; index < strip.Length; index++)
        {
            float edge = MathF.Min(1, (strip.Length - index) / (Tape.Rate * 0.008f));
            smooth += ((wave((float)index / Tape.Rate) * edge) - smooth) * brightness;
            strip[index] = smooth;
        }

        return strip;
    }

    /// <summary>Cuts a strip of noise that is heard only around one height, which may move.</summary>
    /// <param name="seconds">How long it is.</param>
    /// <param name="sharpness">How narrow it is: below one it is a rush, at ten it whistles.</param>
    /// <param name="frequency">The height at each moment, in hertz.</param>
    /// <param name="volume">How loud it is at each moment.</param>
    /// <param name="isSoft">Whether what lies further away is kept out twice, which leaves water and wind without their hiss.</param>
    /// <returns>The samples.</returns>
    protected float[] Hiss(float seconds, float sharpness, Func<float, float> frequency, Func<float, float> volume, bool isSoft = false)
    {
        Sieve sieve = new();
        Sieve second = new();
        float[] strip = new float[(int)(seconds * Tape.Rate)];
        float loudness = MathF.Sqrt(sharpness);

        for (int index = 0; index < strip.Length; index++)
        {
            float time = (float)index / Tape.Rate;

            if (index % 32 == 0)
            {
                sieve.Tune(frequency(time), sharpness);
                second.Tune(frequency(time), sharpness);
            }

            float sample = sieve.Pass(Noise());
            strip[index] = (isSoft ? second.Pass(sample) : sample) * volume(time) * loudness * Edge(index, strip.Length);
        }

        return strip;
    }

    /// <summary>Cuts a strip of a tone whose height moves.</summary>
    /// <param name="seconds">How long it is.</param>
    /// <param name="frequency">The height at each moment, in hertz.</param>
    /// <param name="volume">How loud it is at each moment.</param>
    /// <param name="edge">How rough it is: at zero it is pure, at one it creaks.</param>
    /// <returns>The samples.</returns>
    protected float[] Glide(float seconds, Func<float, float> frequency, Func<float, float> volume, float edge = 0)
    {
        float[] strip = new float[(int)(seconds * Tape.Rate)];
        float phase = 0;

        for (int index = 0; index < strip.Length; index++)
        {
            float time = (float)index / Tape.Rate;
            phase += frequency(time) / Tape.Rate;
            phase -= MathF.Floor(phase);
            float wave = MathF.Sin(MathF.Tau * phase);

            // Bending the sine with itself adds overtones without a corner that would fold back as a whistle.
            strip[index] = (edge > 0 ? MathF.Sin((wave * edge * 3) + (MathF.Tau * phase)) : wave) * volume(time) * Edge(index, strip.Length);
        }

        return strip;
    }

    /// <summary>Cuts a strip of something hard that is knocked and rings for a moment at a few heights.</summary>
    /// <param name="decay">How fast it dies away.</param>
    /// <param name="touch">How much of the blow itself is heard.</param>
    /// <param name="frequencies">The heights in hertz, the strongest first.</param>
    /// <returns>The samples.</returns>
    protected float[] Knock(float decay, float touch, params ReadOnlySpan<float> frequencies)
    {
        float lowest = frequencies[0];
        List<(float Ratio, float Level, float Decay)> partials = [];

        for (int index = 0; index < frequencies.Length; index++)
        {
            partials.Add((frequencies[index] / lowest, 1f / (1 + index), decay * (1 + (index * 0.35f))));
        }

        return Play(new Struck { Partials = partials, Attack = 0.0012f, Slope = 0, Touch = touch }, lowest, 6 / decay);
    }

    /// <summary>Cuts a strip of wood or rope that sticks and slips, over and over, and sets something hollow ringing each time.</summary>
    /// <param name="seconds">How long it is.</param>
    /// <param name="rate">How often in a second it slips, at each moment.</param>
    /// <param name="volume">How loud it is at each moment.</param>
    /// <param name="body">The heights in hertz at which the hollow thing rings, the strongest first.</param>
    /// <returns>The samples.</returns>
    protected float[] Creak(float seconds, Func<float, float> rate, Func<float, float> volume, params ReadOnlySpan<float> body)
    {
        float[] strip = new float[(int)(seconds * Tape.Rate)];
        float[] slips = new float[strip.Length];
        float phase = 0;

        for (int index = 0; index < strip.Length; index++)
        {
            float time = (float)index / Tape.Rate;
            phase += rate(time) * Between(0.6f, 1.4f) / Tape.Rate;

            if (phase >= 1)
            {
                phase -= 1;
                slips[index] = Between(8, 16) * volume(time);
            }
        }

        for (int number = 0; number < body.Length; number++)
        {
            Sieve sieve = new();
            sieve.Tune(body[number], 7);

            for (int index = 0; index < strip.Length; index++)
            {
                strip[index] += sieve.Pass(slips[index]) / (1 + (number * 0.6f));
            }
        }

        return strip;
    }

    /// <summary>Strews many small strips over a span, each a little differently loud.</summary>
    /// <param name="seconds">How long the span is, within which they all begin.</param>
    /// <param name="count">How many there are.</param>
    /// <param name="make">Makes one that begins at a moment.</param>
    /// <param name="volume">How loud those are that begin at a moment.</param>
    /// <returns>The samples.</returns>
    protected float[] Scatter(float seconds, int count, Func<float, float[]> make, Func<float, float> volume)
    {
        float[] strip = new float[(int)((seconds + 0.4f) * Tape.Rate)];

        for (int number = 0; number < count; number++)
        {
            float at = (number + Between(0, 1)) * seconds / count;
            float[] small = make(at);
            int start = (int)(at * Tape.Rate);
            float loud = volume(at) * Between(0.35f, 1);

            for (int index = 0; index < Math.Min(small.Length, strip.Length - start); index++)
            {
                strip[start + index] += small[index] * loud;
            }
        }

        return strip;
    }

    /// <summary>Plays one note of a struck tone.</summary>
    /// <param name="tone">The tone.</param>
    /// <param name="frequency">Its height in hertz.</param>
    /// <param name="seconds">How long it is held.</param>
    /// <returns>The samples.</returns>
    protected float[] Play(Struck tone, float frequency, float seconds)
        => tone.Play(frequency, seconds, random);

    /// <summary>Plays one note of a held tone.</summary>
    /// <param name="tone">The tone.</param>
    /// <param name="frequency">Its height in hertz.</param>
    /// <param name="seconds">How long it is held.</param>
    /// <returns>The samples.</returns>
    protected float[] Play(Held tone, float frequency, float seconds)
        => tone.Play(frequency, seconds, random);

    /// <summary>Turns a strip around, so that what died away swells up instead.</summary>
    /// <param name="strip">The samples.</param>
    /// <returns>The samples from the last to the first.</returns>
    protected float[] Backward(float[] strip)
        => [.. strip.Reverse()];

    /// <summary>Gets the frequency of a note.</summary>
    /// <param name="pitch">The note in half steps, sixty being the middle C.</param>
    /// <returns>The frequency in hertz.</returns>
    protected float Hertz(float pitch)
        => 440 * MathF.Pow(2, (pitch - 69) / 12);

    // Whatever is not quite silent at the end of a strip would click there.
    private float Edge(int index, int length)
        => MathF.Min(1, (length - index) / MathF.Min(Tape.Rate * 0.008f, length * 0.25f));
}
