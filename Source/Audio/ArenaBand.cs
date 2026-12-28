namespace Markwardt.LingeringSky;

/// <summary>Plays the pieces of the arena, which know nothing of the story and have an instrument of their own.</summary>
internal sealed class ArenaBand() : Foley(41)
{
    private Tape tape = new(0);
    private float beat;

    /// <summary>Plays the quiet piece: eight slow bars over chords that never quite come to rest, with a harp figure and a few bell notes.</summary>
    /// <returns>The piece.</returns>
    public Recording Calm()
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

        return tape.Finish(1.5f);
    }

    /// <summary>Plays the piece of a fight: sixteen fast bars in a minor key, with a driving bass, stabs off the beat, drums and a tune that climbs and falls.</summary>
    /// <returns>The piece.</returns>
    public Recording Battle()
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

        return tape.Finish(1.5f);
    }

    /// <summary>Plays the piece of the title screen: the tune of the fight at half its pace, on horns over chords that swell, a bass that walks on the spot and drums that hold back.</summary>
    /// <returns>The piece.</returns>
    public Recording Muster()
    {
        Start(92, 16);
        int[][] chords = [[57, 60, 64], [57, 60, 64], [53, 57, 60], [55, 59, 62], [57, 60, 64], [55, 59, 62], [53, 57, 60], [52, 56, 59], [53, 57, 60], [55, 59, 62], [57, 60, 64], [52, 55, 59], [53, 57, 60], [50, 53, 57], [52, 57, 59], [52, 56, 59]];
        (float Beat, int Note, float Length)[] tune =
        [
            (8, 64, 1.5f), (9.5f, 69, 0.5f), (10, 67, 1), (11, 64, 1), (12, 62, 3), (15, 64, 1),
            (16, 60, 2), (18, 62, 1), (19, 64, 1), (20, 67, 3), (23, 69, 1), (24, 72, 2), (26, 69, 2), (28, 68, 3),
            (32, 69, 1.5f), (33.5f, 72, 0.5f), (34, 77, 2), (36, 76, 1), (37, 74, 1), (38, 71, 2), (40, 72, 1.5f), (41.5f, 74, 0.5f), (42, 76, 2), (44, 74, 1), (45, 71, 1), (46, 67, 2),
            (48, 69, 2), (50, 72, 1), (51, 77, 1), (52, 74, 3), (55, 76, 1), (56, 76, 3), (59, 74, 1), (60, 71, 3)
        ];

        for (int bar = 0; bar < chords.Length; bar++)
        {
            int[] chord = chords[bar];
            Voice(bar * 4, 4.4f, chord[0] - 24, 0.16f, 0.12f, 0.5f, 0.5f);

            foreach (int note in chord)
            {
                Voice(bar * 4, 4.5f, note, 0.05f, 0.9f, 0.25f, 0.45f);
            }

            for (int step = 0; step < 8; step++)
            {
                Voice((bar * 4) + (step * 0.5f), 0.42f, chord[0] - 12, step % 4 == 0 ? 0.12f : 0.075f, 0.006f, 6, 0.4f);

                // Above the second half a harp runs along, as in the piece of the lobby.
                if (bar >= 8)
                {
                    Voice((bar * 4) + (step * 0.5f), 1.2f, chord[step * 2 % 3] + (step is 2 or 3 or 6 ? 24 : 12), 0.045f, 0.004f, 3.4f, 0.5f);
                }
            }

            Kick(bar * 4);
            Kick((bar * 4) + 2.5f);

            if (bar >= 4)
            {
                Kick((bar * 4) + 3.5f);
                Hat((bar * 4) + 1, 0.05f);
                Hat((bar * 4) + 3, 0.05f);
            }

            for (int roll = 0; roll < 6 && bar % 8 == 7; roll++)
            {
                Snare((bar * 4) + 2.5f + (roll * 0.25f));
            }
        }

        foreach ((float at, int note, float length) in tune)
        {
            Voice(at, length + 0.3f, note, 0.12f, 0.05f, 0.9f, 0.7f);
            Voice(at, length + 0.3f, note - 12, 0.06f, 0.07f, 0.9f, 0.5f);
        }

        return tape.Finish(1.35f);
    }

    private void Start(float tempo, int bars)
    {
        beat = 60 / tempo;
        tape = new Tape(beat * 4 * bars, true);
    }

    // A note whose overtones are as strong as its color says.
    private void Voice(float at, float beats, int note, float volume, float attack, float decay, float color)
    {
        float frequency = Hertz(note);
        float[] strip = new float[(int)(beats * beat * Tape.Rate)];
        float release = MathF.Min(0.08f, strip.Length / (float)Tape.Rate * 0.3f);

        for (int index = 0; index < strip.Length; index++)
        {
            float time = (float)index / Tape.Rate;
            float left = (strip.Length - index) / (float)Tape.Rate;
            float envelope = MathF.Min(1, time / attack) * MathF.Exp(-decay * time) * MathF.Min(1, left / release);
            float phase = MathF.Tau * frequency * time;
            strip[index] = (MathF.Sin(phase) + (color * 0.5f * MathF.Sin(phase * 2)) + (color * color * 0.33f * MathF.Sin(phase * 3)) + (color * color * 0.2f * MathF.Sin(phase * 5))) * envelope;
        }

        tape.Lay(strip, at * beat, volume);
    }

    private void Kick(float at)
        => tape.Lay(Glide(0.22f, time => 48 + (110 * Fade(time, 28)), time => Fade(time, 13)), at * beat, 0.5f);

    private void Snare(float at)
    {
        float[] strip = new float[(int)(0.16f * Tape.Rate)];

        for (int index = 0; index < strip.Length; index++)
        {
            float time = (float)index / Tape.Rate;
            strip[index] = ((Noise() * 0.6f) + (Tone(time, 196) * 0.4f)) * Fade(time, 26);
        }

        tape.Lay(strip, at * beat, 0.26f);
    }

    private void Hat(float at, float volume)
    {
        float[] strip = new float[(int)(0.05f * Tape.Rate)];
        float last = 0;

        for (int index = 0; index < strip.Length; index++)
        {
            float noise = Noise();
            strip[index] = (noise - last) * Fade((float)index / Tape.Rate, 70);
            last = noise;
        }

        tape.Lay(strip, at * beat, volume);
    }
}
