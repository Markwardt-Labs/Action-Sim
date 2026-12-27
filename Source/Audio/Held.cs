namespace Markwardt.LingeringSky;

/// <summary>A kind of tone that is held for as long as it is blown or bowed, or sung.</summary>
internal sealed record Held
{
    /// <summary>How much weaker each higher overtone is.</summary>
    public float Tilt { get; init; } = 1.4f;

    /// <summary>How strong the even overtones are beside the odd ones.</summary>
    public float Even { get; init; } = 1;

    /// <summary>How many overtones there are at most.</summary>
    public int Overtones { get; init; } = 28;

    /// <summary>What the body of the instrument or the mouth of the singer brings out: where, how wide and how much, in hertz.</summary>
    public IReadOnlyList<(float Frequency, float Width, float Gain)> Body { get; init; } = [];

    /// <summary>How much of the overtones is left where the body brings out nothing.</summary>
    public float Rest { get; init; } = 1;

    /// <summary>The voices it is made of, each by how many hundredths of a half step it is out of tune.</summary>
    public IReadOnlyList<float> Voices { get; init; } = [0];

    /// <summary>How long it takes to sound in full, in seconds.</summary>
    public float Attack { get; init; } = 0.05f;

    /// <summary>How long it takes to fall silent, in seconds.</summary>
    public float Release { get; init; } = 0.1f;

    /// <summary>How fast it sinks while it is held.</summary>
    public float Fade { get; init; }

    /// <summary>How far it trembles up and down, in hundredths of a half step.</summary>
    public float Vibrato { get; init; }

    /// <summary>How often it trembles in a second.</summary>
    public float VibratoRate { get; init; } = 5.2f;

    /// <summary>How much it trembles in loudness.</summary>
    public float Tremble { get; init; }

    /// <summary>How far below the note it begins, in hundredths of a half step.</summary>
    public float Scoop { get; init; }

    /// <summary>How far it sinks from its beginning to its end, in hundredths of a half step.</summary>
    public float Droop { get; init; }

    /// <summary>How much breath or bow is heard in it.</summary>
    public float Breath { get; init; }

    /// <summary>Plays one note.</summary>
    /// <param name="frequency">Its height in hertz.</param>
    /// <param name="seconds">How long it is held, before it falls silent.</param>
    /// <param name="random">What its breath is drawn from.</param>
    /// <returns>The samples.</returns>
    public float[] Play(float frequency, float seconds, Random random)
    {
        float[] bright = Wave(frequency, 0);
        float[] dark = Wave(frequency, 1);
        float[] strip = new float[(int)((seconds + Release) * Tape.Rate)];
        float[] phases = [.. Voices.Select(_ => random.NextSingle())];
        float[] steps = [.. Voices.Select(cents => frequency * MathF.Pow(2, cents / 1200) / Tape.Rate)];
        float share = 1 / MathF.Sqrt(Voices.Count);
        Sieve breath = new();
        breath.Tune(MathF.Min(frequency * 2.2f, 7000), 1.2f);

        // What moves slowly is worked out only once for every few samples, and drawn as a straight line between them.
        int stride = 16;
        (float Bend, float Fullness, float Volume, float Wind) here = At(0, seconds);

        for (int start = 0; start < strip.Length; start += stride)
        {
            (float Bend, float Fullness, float Volume, float Wind) there = At((float)(start + stride) / Tape.Rate, seconds);

            for (int index = start; index < Math.Min(start + stride, strip.Length); index++)
            {
                float way = (index - start) / (float)stride;
                float bend = here.Bend + ((there.Bend - here.Bend) * way);
                float fullness = here.Fullness + ((there.Fullness - here.Fullness) * way);
                float sample = 0;

                for (int voice = 0; voice < phases.Length; voice++)
                {
                    float phase = phases[voice] + (steps[voice] * bend);
                    phase -= (int)phase;
                    phases[voice] = phase;
                    float place = phase * (bright.Length - 1);
                    int before = (int)place;
                    float between = place - before;
                    float full = bright[before] + ((bright[before + 1] - bright[before]) * between);
                    float soft = dark[before] + ((dark[before + 1] - dark[before]) * between);
                    sample += soft + ((full - soft) * fullness);
                }

                float wind = Breath > 0 ? breath.Pass((random.NextSingle() * 2) - 1) * (here.Wind + ((there.Wind - here.Wind) * way)) : 0;
                strip[index] = ((sample * share) + wind) * (here.Volume + ((there.Volume - here.Volume) * way));
            }

            here = there;
        }

        return strip;
    }

    // How much higher, fuller, louder and windier it is than usual at a moment.
    private (float Bend, float Fullness, float Volume, float Wind) At(float time, float seconds)
    {
        float swing = MathF.Sin(MathF.Tau * VibratoRate * time) * MathF.Min(1, time * time * 6);
        float cents = (Vibrato * swing) - (Scoop * MathF.Exp(-time * 22)) - (Droop * time / (seconds + Release));
        float envelope = Envelope(time, seconds);
        return (MathF.Pow(2, cents / 1200), envelope, envelope * (1 + (Tremble * swing)), Breath * (1 + (3 * MathF.Exp(-time * 30))));
    }

    private float Envelope(float time, float seconds)
    {
        float rise = MathF.Min(1, time / Attack);
        float left = Math.Clamp((seconds + Release - time) / Release, 0, 1);
        return rise * rise * (3 - (2 * rise)) * left * left * (3 - (2 * left)) * MathF.Exp(-Fade * time);
    }

    // One turn of the tone. A dark one is what it sounds like when it is played softly.
    private float[] Wave(float frequency, float darkness)
    {
        float[] wave = new float[1025];
        double power = 0;

        for (int number = 1; number <= Overtones && frequency * number < Tape.Rate * 0.46f; number++)
        {
            float level = MathF.Pow(number, -Tilt - darkness) * (number % 2 == 0 ? Even : 1) * Resonance(frequency * number);
            power += level * level;

            for (int index = 0; index < wave.Length; index++)
            {
                wave[index] += level * MathF.Sin(MathF.Tau * (((long)number * index) % 1024) / 1024);
            }
        }

        float scale = 0.7f / MathF.Sqrt(MathF.Max((float)power, 0.0000001f));

        for (int index = 0; index < wave.Length; index++)
        {
            wave[index] *= scale;
        }

        return wave;
    }

    private float Resonance(float frequency)
    {
        float gain = Rest;

        foreach ((float center, float width, float height) in Body)
        {
            float away = (frequency - center) / width;
            gain += height / (1 + (away * away));
        }

        return gain;
    }
}
