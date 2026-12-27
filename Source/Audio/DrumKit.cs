namespace Markwardt.LingeringSky;

/// <summary>The drums of the orchestra, and everything else in it that has no notes.</summary>
/// <param name="seed">What its noise is drawn from.</param>
internal sealed class DrumKit(int seed) : Foley(seed)
{
    /// <summary>Strikes a drum once.</summary>
    /// <param name="drum">The drum.</param>
    /// <param name="pitch">Its height in half steps, if it is one whose height is heard.</param>
    /// <returns>The samples.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The instrument is not a drum.</exception>
    public float[] Strike(Instrument drum, float pitch)
        => drum switch
        {
            Instrument.Boom => Join(
                Glide(1.5f, time => 43 + (52 * Fade(time, 16)), time => Pluck(time, 0.004f, 4)),
                Glide(0.8f, time => 71 + (60 * Fade(time, 20)), time => Pluck(time, 0.004f, 7) * 0.4f),
                Hiss(0.12f, 0.7f, _ => 320, time => Fade(time, 40) * 0.8f)),
            Instrument.Kick => Join(
                Glide(0.3f, time => 47 + (110 * Fade(time, 30)), time => Pluck(time, 0.002f, 13)),
                Hiss(0.03f, 0.7f, _ => 1800, time => Fade(time, 160) * 0.35f)),
            Instrument.Tom => Join(
                Glide(0.5f, time => Hertz(pitch) * (1 + (0.4f * Fade(time, 24))), time => Pluck(time, 0.003f, 9)),
                Hiss(0.09f, 0.7f, _ => 700, time => Fade(time, 50) * 0.5f)),
            Instrument.Snare => Join(
                Glide(0.16f, time => 188 + (60 * Fade(time, 60)), time => Pluck(time, 0.002f, 26) * 0.6f),
                Hiss(0.22f, 0.6f, _ => 3200, time => Pluck(time, 0.002f, 22) * 1.1f)),
            Instrument.Hat => Hiss(0.07f, 0.9f, _ => 8200, time => Pluck(time, 0.002f, 65)),
            Instrument.Crash => Join(
                Hiss(2.2f, 0.7f, time => 5200 + (2200 * Fade(time, 3)), time => Pluck(time, 0.012f, 2.6f)),
                Hiss(0.5f, 0.8f, _ => 2400, time => Pluck(time, 0.004f, 9) * 0.4f)),
            Instrument.Shaker => Hiss(0.09f, 1, _ => 6400, time => Hump(time, 0.09f)),
            Instrument.Clap => Hiss(0.2f, 1.3f, _ => 1500, time => Pluck(time, 0.001f, 24) * (time < 0.024f ? 0.35f + (0.65f * Fade(time % 0.012f, 260)) : 1)),
            Instrument.Rim => Knock(70, 0.3f, 830, 1690, 2540),
            Instrument.Tick => Knock(130, 0.2f, 2350, 3900),
            Instrument.Chuff => Hiss(0.22f, 0.8f, time => 520 + (900 * Fade(time, 18)), time => Pluck(time, 0.012f, 17)),
            Instrument.Wheel => Join(
                Glide(0.16f, time => 78 + (46 * Fade(time, 50)), time => Pluck(time, 0.002f, 28)),
                Knock(60, 0.1f, 410, 1130)),
            _ => throw new ArgumentOutOfRangeException(nameof(drum), drum, "This is not a drum.")
        };

    private float[] Join(params ReadOnlySpan<float[]> strips)
    {
        float[] whole = new float[strips[0].Length];

        foreach (float[] strip in strips)
        {
            for (int index = 0; index < Math.Min(strip.Length, whole.Length); index++)
            {
                whole[index] += strip[index];
            }
        }

        return whole;
    }
}
