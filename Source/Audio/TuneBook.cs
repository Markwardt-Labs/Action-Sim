namespace Markwardt.ActionSim;

/// <summary>The music of the game, which is written as notes here and synthesized when first asked for.</summary>
internal interface ITuneBook
{
    /// <summary>Gets a piece of music that loops without a seam.</summary>
    /// <param name="track">Which piece.</param>
    /// <returns>The piece, or null for silence.</returns>
    AudioStreamWav? Get(MusicTrack track);
}

/// <inheritdoc cref="ITuneBook" />
internal sealed class TuneBook : ITuneBook
{
    private readonly int rate = 22050;
    private readonly Random random = new(41);
    private readonly Dictionary<MusicTrack, AudioStreamWav> tunes = [];
    private float[] tape = [];
    private float beat;

    /// <inheritdoc />
    public AudioStreamWav? Get(MusicTrack track)
    {
        if (track == MusicTrack.None)
        {
            return null;
        }

        if (!tunes.TryGetValue(track, out AudioStreamWav? tune))
        {
            tune = track == MusicTrack.Battle ? Battle() : Calm();
            tunes.Add(track, tune);
        }

        return tune;
    }

    // Eight slow bars over chords that never quite come to rest, with a harp figure and a few bell notes.
    private AudioStreamWav Calm()
    {
        Start(84, 8);
        int[][] chords = [[53, 57, 60, 64], [55, 59, 62, 64], [52, 55, 59, 62], [57, 60, 64, 71], [53, 57, 60, 64], [55, 59, 62, 67], [57, 60, 64, 67], [57, 59, 64, 69]];
        (float Beat, int Note, float Length)[] bells = [(0, 76, 2), (2, 79, 1), (3, 76, 1), (4, 74, 3), (8, 71, 2), (10, 74, 1), (11, 76, 1), (12, 72, 3), (16, 76, 1.5f), (17.5f, 77, 0.5f), (18, 79, 2), (20, 83, 3), (24, 81, 2), (26, 79, 1), (27, 76, 1), (28, 76, 3)];

        for (int bar = 0; bar < chords.Length; bar++)
        {
            int[] chord = chords[bar];
            Voice(bar * 4, 4.2f, chord[0] - 12, 0.2f, 0.25f, 3, 0.3f);

            foreach (int note in chord)
            {
                Voice(bar * 4, 4.4f, note, 0.055f, 0.6f, 0.4f, 0.2f);
            }

            for (int step = 0; step < 8; step++)
            {
                int note = chord[(step * 3) % chord.Length] + (step is 3 or 6 ? 12 : 0);
                Voice((bar * 4) + (step * 0.5f), 1.4f, note + 12, 0.075f, 0.004f, 3.2f, 0.5f);
            }
        }

        foreach ((float at, int note, float length) in bells)
        {
            Voice(at, length + 1.2f, note, 0.085f, 0.006f, 1.7f, 0.25f);
        }

        return Finish();
    }

    // Sixteen fast bars in a minor key: a driving bass, stabs off the beat, drums and a tune that climbs and falls.
    private AudioStreamWav Battle()
    {
        Start(132, 16);
        int[][] chords = [[57, 60, 64], [57, 60, 64], [53, 57, 60], [55, 59, 62], [57, 60, 64], [57, 60, 64], [53, 57, 60], [52, 56, 59], [50, 53, 57], [50, 53, 57], [57, 60, 64], [57, 60, 64], [53, 57, 60], [55, 59, 62], [52, 56, 59], [52, 56, 59]];
        (float Beat, int Note, float Length)[] tune =
        [
            (0, 76, 1), (1, 81, 1), (2, 79, 0.5f), (2.5f, 76, 0.5f), (3, 74, 1), (4, 72, 1.5f), (5.5f, 74, 0.5f), (6, 76, 2),
            (8, 77, 1), (9, 81, 1), (10, 84, 1.5f), (11.5f, 81, 0.5f), (12, 79, 1), (13, 83, 1), (14, 86, 2),
            (16, 88, 1), (17, 84, 1), (18, 81, 0.5f), (18.5f, 84, 0.5f), (19, 88, 1), (20, 86, 1.5f), (21.5f, 84, 0.5f), (22, 81, 2),
            (24, 81, 1), (25, 84, 1), (26, 81, 1), (27, 77, 1), (28, 80, 1), (29, 83, 1), (30, 88, 2),
            (32, 74, 0.5f), (32.5f, 77, 0.5f), (33, 81, 1), (34, 77, 0.5f), (34.5f, 81, 0.5f), (35, 86, 1), (36, 84, 1), (37, 81, 1), (38, 77, 2),
            (40, 76, 0.5f), (40.5f, 81, 0.5f), (41, 84, 1), (42, 81, 0.5f), (42.5f, 84, 0.5f), (43, 88, 1), (44, 86, 1), (45, 84, 1), (46, 81, 2),
            (48, 84, 1), (49, 81, 1), (50, 84, 1), (51, 89, 1), (52, 86, 1), (53, 83, 1), (54, 86, 1), (55, 91, 1),
            (56, 88, 1.5f), (57.5f, 86, 0.5f), (58, 83, 1), (59, 80, 1), (60, 83, 1), (61, 86, 1), (62, 88, 2)
        ];

        for (int bar = 0; bar < chords.Length; bar++)
        {
            int[] chord = chords[bar];

            for (int step = 0; step < 8; step++)
            {
                Voice((bar * 4) + (step * 0.5f), 0.46f, chord[0] - (step % 4 == 3 ? 12 : 24), 0.2f, 0.004f, 5, 0.35f);
                Hat((bar * 4) + (step * 0.5f), step % 2 == 0 ? 0.05f : 0.085f);
            }

            foreach (float off in new[] { 0.5f, 1.5f, 2.5f, 3.25f })
            {
                foreach (int note in chord)
                {
                    Voice((bar * 4) + off, 0.4f, note + 12, 0.04f, 0.004f, 7, 0.75f);
                }
            }

            Kick(bar * 4);
            Kick((bar * 4) + 2);
            Kick((bar * 4) + 2.75f);
            Snare((bar * 4) + 1);
            Snare((bar * 4) + 3);

            if (bar % 4 == 3)
            {
                Snare((bar * 4) + 3.5f);
                Snare((bar * 4) + 3.75f);
            }
        }

        foreach ((float at, int note, float length) in tune)
        {
            Voice(at, length + 0.25f, note, 0.1f, 0.012f, 2.2f, 0.62f);
            Voice(at, length + 0.25f, note - 12, 0.04f, 0.012f, 2.2f, 0.4f);
        }

        return Finish();
    }

    private void Start(float tempo, int bars)
    {
        beat = 60 / tempo;
        tape = new float[(int)(beat * 4 * bars * rate)];
    }

    // A note whose overtones are as strong as its color says. What rings past the end is written to the beginning, which is what makes the loop seamless.
    private void Voice(float at, float beats, int note, float volume, float attack, float decay, float color)
    {
        float frequency = 440 * MathF.Pow(2, (note - 69) / 12f);
        int start = (int)(at * beat * rate);
        int count = (int)(beats * beat * rate);
        float release = MathF.Min(0.08f, count / (float)rate * 0.3f);

        for (int index = 0; index < count; index++)
        {
            float time = (float)index / rate;
            float left = (count - index) / (float)rate;
            float envelope = MathF.Min(1, time / attack) * MathF.Exp(-decay * time) * MathF.Min(1, left / release);
            float phase = MathF.Tau * frequency * time;
            float wave = MathF.Sin(phase) + (color * 0.5f * MathF.Sin(phase * 2)) + (color * color * 0.33f * MathF.Sin(phase * 3)) + (color * color * 0.2f * MathF.Sin(phase * 5));
            tape[(start + index) % tape.Length] += wave * envelope * volume;
        }
    }

    private void Kick(float at)
    {
        int start = (int)(at * beat * rate);
        int count = (int)(0.22f * rate);
        float phase = 0;

        for (int index = 0; index < count; index++)
        {
            float time = (float)index / rate;
            phase += MathF.Tau * (48 + (110 * MathF.Exp(-time * 28))) / rate;
            tape[(start + index) % tape.Length] += MathF.Sin(phase) * MathF.Exp(-time * 13) * 0.5f;
        }
    }

    private void Snare(float at)
    {
        int start = (int)(at * beat * rate);
        int count = (int)(0.16f * rate);

        for (int index = 0; index < count; index++)
        {
            float time = (float)index / rate;
            float noise = (random.NextSingle() * 2) - 1;
            tape[(start + index) % tape.Length] += ((noise * 0.6f) + (MathF.Sin(MathF.Tau * 196 * time) * 0.4f)) * MathF.Exp(-time * 26) * 0.26f;
        }
    }

    private void Hat(float at, float volume)
    {
        int start = (int)(at * beat * rate);
        int count = (int)(0.05f * rate);
        float last = 0;

        for (int index = 0; index < count; index++)
        {
            float time = (float)index / rate;
            float noise = (random.NextSingle() * 2) - 1;
            tape[(start + index) % tape.Length] += (noise - last) * MathF.Exp(-time * 70) * volume;
            last = noise;
        }
    }

    private AudioStreamWav Finish()
    {
        byte[] data = new byte[tape.Length * 2];

        for (int index = 0; index < tape.Length; index++)
        {
            short sample = (short)(MathF.Tanh(tape[index] * 1.5f) * 0.8f * short.MaxValue);
            data[index * 2] = (byte)(sample & 0xff);
            data[(index * 2) + 1] = (byte)((sample >> 8) & 0xff);
        }

        return new AudioStreamWav
        {
            Data = data,
            Format = AudioStreamWav.FormatEnum.Format16Bits,
            MixRate = rate,
            LoopMode = AudioStreamWav.LoopModeEnum.Forward,
            LoopBegin = 0,
            LoopEnd = tape.Length
        };
    }
}
