namespace Markwardt.LingeringSky;

/// <summary>Makes what can be heard all the time in a place. Everything in it is laid around a loop, so that it never begins or ends.</summary>
/// <param name="seed">What its noise is drawn from.</param>
internal sealed class PlaceFoley(int seed) : Foley(seed)
{
    /// <summary>Makes the sound of a place.</summary>
    /// <param name="kind">Which.</param>
    /// <returns>The sound.</returns>
    /// <exception cref="ArgumentOutOfRangeException">Nothing is heard there.</exception>
    public Recording Make(AmbienceKind kind)
        => kind switch
        {
            AmbienceKind.Shore => Shore(),
            AmbienceKind.Evening => Evening(),
            AmbienceKind.Hollow => Hollow(),
            AmbienceKind.Train => Train(),
            AmbienceKind.Airship => Airship(),
            AmbienceKind.Heights => Heights(),
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Nothing is heard there.")
        };

    private Recording Shore()
    {
        float seconds = 14;
        Tape tape = new(seconds, true, true);
        Bed(tape, seconds, 0.2f, 0.6f, _ => 300, time => 0.8f + (0.2f * Tone(time, 0.13f)));
        Bed(tape, seconds, 0.13f, 1.3f, time => 520 + (170 * Tone(time, 0.09f)), time => 0.6f + (0.4f * Tone(time, 0.11f)));
        Lap(tape, 0.34f, 0.4f, -0.5f, 3, 5.4f, 8.1f, 10.3f, 12.7f);
        Sing(tape, 2.3f, 0.6f, 3300, 3700, 3150, 3150);
        Sing(tape, 3.4f, 0.55f, 3350, 3800, 3150);
        Sing(tape, 9.1f, -0.7f, 2700, 2500, 2700, 2500, 2850);
        tape.Ring(1.6f, 0.4f);
        return tape.Level(0.045f);
    }

    private Recording Evening()
    {
        float seconds = 12;
        Tape tape = new(seconds, true, true);
        Bed(tape, seconds, 0.17f, 0.6f, _ => 260, time => 0.8f + (0.2f * Tone(time, 0.12f)));
        Lap(tape, 0.26f, 0.9f, 0.5f, 4.2f, 7.3f, 10.4f);

        for (int chirp = 0; chirp < 16; chirp++)
        {
            Cricket(tape, chirp * 0.75f, -0.55f, 4050, chirp % 8 == 6 ? 0.5f : 1);

            if (chirp % 8 < 5)
            {
                Cricket(tape, (chirp * 0.75f) + 0.31f, 0.7f, 4480, 0.45f);
            }
        }

        tape.Ring(1.2f, 0.4f);
        return tape.Level(0.034f);
    }

    // The drops are heard backward: first what is left of them, then the drop itself, as if it had been pulled up.
    private Recording Hollow()
    {
        float seconds = 14;
        Tape tape = new(seconds, true, true);
        Bed(tape, seconds, 0.5f, 9, time => 300 + (75 * Tone(time, 0.1f)) + (30 * Tone(time, 0.27f)), time => 0.6f + (0.4f * Tone(time, 0.12f)));
        Bed(tape, seconds, 0.2f, 13, time => 610 + (140 * Tone(time, 0.08f)), time => 0.5f - (0.5f * Tone(time, 0.14f)));
        Bed(tape, seconds, 0.4f, 0.8f, _ => 85, _ => 1);

        foreach ((float at, float height, float pan) in new[] { (1.9f, 820f, -0.5f), (3.1f, 1130f, 0.4f), (3.5f, 940f, 0.6f), (6.8f, 760f, 0), (8.4f, 1240f, -0.7f), (10.9f, 890f, 0.5f), (11.2f, 1060f, 0.3f), (13.6f, 700f, -0.3f) })
        {
            float[] drop = Glide(0.9f, time => height * (1 - (0.35f * Fade(time, 45))), time => Pluck(time, 0.002f, 6.5f));
            tape.Lay(Backward(drop), at - 0.9f, 0.16f, pan, 0.7f);
        }

        tape.Ring(4, 0.3f);
        return tape.Level(0.05f);
    }

    // The joints of the rails are only felt here, since the music of the cars has its own.
    private Recording Train()
    {
        float seconds = 11.25f;
        Tape tape = new(seconds, true, true);
        Bed(tape, seconds, 0.75f, 1, _ => 72, time => 0.85f + (0.15f * Tone(time, 0.8f)));
        Bed(tape, seconds, 0.3f, 0.8f, _ => 215, time => 0.8f + (0.2f * Tone(time, 0.35f)));
        Bed(tape, seconds, 0.06f, 0.8f, _ => 1300, _ => 1);
        Bed(tape, seconds, 0.35f, 22, _ => 98, _ => 1);

        for (int joint = 0; joint < 10; joint++)
        {
            foreach (float at in new[] { 0, 0.17f })
            {
                tape.Lay(Glide(0.2f, time => 62 + (40 * Fade(time, 40)), time => Pluck(time, 0.006f, 20)), (joint * 1.125f) + at, 0.3f, at > 0 ? 0.3f : -0.3f, 0.1f);
            }
        }

        foreach (float at in new[] { 1.3f, 4.9f, 5.1f, 8.6f })
        {
            tape.Lay(Knock(90, 0.1f, Between(1500, 2100), Between(2700, 3500)), at, 0.035f, Between(-0.7f, 0.7f), 0.2f);
        }

        tape.Lay(Creak(0.7f, time => 24 + (22 * Hump(time, 0.7f)), time => Hump(time, 0.7f), 380, 760), 3, 0.05f, 0.5f, 0.2f);
        tape.Lay(Creak(0.9f, time => 30 - (14 * time), time => Hump(time, 0.9f), 330, 690), 9.4f, 0.05f, -0.5f, 0.2f);
        tape.Ring(0.7f, 0.5f);
        return tape.Level(0.055f);
    }

    // It has no engine: what is heard is its size, the wind on its canvas and the ropes that hold it together.
    private Recording Airship()
    {
        float seconds = 14;
        Tape tape = new(seconds, true, true);
        Bed(tape, seconds, 0.6f, 5, time => 57 + (6 * Tone(time, 0.15f)), time => 0.7f + (0.3f * Tone(time, 0.2f)));
        Bed(tape, seconds, 0.4f, 0.7f, time => 210 + (60 * Tone(time, 0.1f)), time => 0.7f + (0.3f * Tone(time, 0.16f)));
        Bed(tape, seconds, 0.035f, 16, time => 1150 + (130 * Tone(time, 0.13f)), time => 0.5f + (0.5f * Tone(time, 0.09f)));

        foreach ((float at, float length, float pan) in new[] { (1.4f, 1.5f, -0.6f), (5.7f, 1.1f, 0.5f), (10.6f, 1.8f, 0.1f) })
        {
            tape.Lay(Creak(length, time => 15 + (16 * Hump(time, length)), time => Hump(time, length), 190, 430, 790), at, 0.32f, pan, 0.4f);
        }

        foreach ((float at, float pan) in new[] { (3.7f, 0.6f), (4.15f, 0.7f), (8.8f, -0.7f), (12.9f, -0.2f), (13.3f, -0.1f) })
        {
            tape.Lay(Hiss(0.4f, 0.8f, time => 260 + (420 * Fade(time, 12)), time => Pluck(time, 0.025f, 11), true), at, 0.5f, pan, 0.4f);
        }

        tape.Ring(2.2f, 0.5f);
        return tape.Level(0.055f);
    }

    // The crystals ring at heights that fit the music of the arenas, which lies above them.
    private Recording Heights()
    {
        float seconds = 14;
        Tape tape = new(seconds, true, true);
        Bed(tape, seconds, 0.5f, 0.7f, time => 230 + (80 * Tone(time, 0.09f)), time => 0.7f + (0.3f * Tone(time, 0.14f)));
        Bed(tape, seconds, 0.1f, 5, time => 640 + (190 * Tone(time, 0.11f)), time => 0.5f + (0.5f * Tone(time, 0.08f)));

        foreach ((float at, float pan) in new[] { (1.8f, 0.7f), (2.15f, 0.7f), (2.6f, 0.6f), (7.9f, -0.6f), (8.3f, -0.7f), (11.7f, 0.2f) })
        {
            tape.Lay(Hiss(0.35f, 0.8f, time => 340 + (520 * Fade(time, 14)), time => Pluck(time, 0.02f, 13), true), at, 0.42f, pan, 0.5f);
        }

        foreach ((float at, int note, float pan) in new[] { (0.6f, 88, -0.6f), (4.2f, 93, 0.5f), (4.9f, 84, 0.3f), (9.6f, 91, -0.3f), (12.8f, 81, 0.6f) })
        {
            float height = Hertz(note);
            tape.Lay(Glide(2.4f, _ => height, time => Pluck(time, 0.01f, 2.2f)), at, 0.02f, pan, 1);
            tape.Lay(Glide(1.6f, _ => height * 2.76f, time => Pluck(time, 0.004f, 4)), at, 0.007f, pan, 1);
        }

        tape.Ring(3.2f, 0.4f);
        return tape.Level(0.042f);
    }

    // Noise that never ends: what is too long at the end fades out while the beginning fades in, once for each side.
    private void Bed(Tape tape, float seconds, float volume, float sharpness, Func<float, float> frequency, Func<float, float> loudness)
    {
        float overlap = 1.5f;

        foreach (float pan in new[] { -0.8f, 0.8f })
        {
            float[] strip = Hiss(seconds + overlap, sharpness, frequency, time => loudness(time)
                * MathF.Sin(MathF.PI / 2 * MathF.Min(1, MathF.Min(time / overlap, (seconds + overlap - time) / overlap))), true);
            tape.Lay(strip, 0, volume, pan);
        }
    }

    private void Lap(Tape tape, float volume, params ReadOnlySpan<float> times)
    {
        for (int number = 0; number < times.Length; number++)
        {
            float length = Between(1.4f, 2.1f);
            float side = number % 2 == 0 ? 0.45f : -0.4f;
            tape.Lay(Hiss(length, 0.7f, time => 260 + (430 * Hump(time, length)), time => MathF.Pow(Hump(time, length), 2), true), times[number], volume, side, 0.1f);

            for (int bubble = 0; bubble < 4; bubble++)
            {
                float height = Between(420, 1000);
                tape.Lay(Glide(0.06f, time => height * (1 + (7 * time)), time => Hump(time, 0.06f)), times[number] + Between(0.5f, length), Between(0.02f, 0.06f), side, 0.2f);
            }
        }
    }

    // A bird somewhere behind the houses.
    private void Sing(Tape tape, float at, float pan, params ReadOnlySpan<float> heights)
    {
        foreach (float height in heights)
        {
            tape.Lay(Glide(0.1f, time => height * (1 + (0.12f * Hump(time, 0.1f)) - (0.6f * time)), time => Hump(time, 0.1f)), at, 0.035f, pan, 1);
            at += 0.15f;
        }
    }

    private void Cricket(Tape tape, float at, float pan, float height, float volume)
    {
        for (int pulse = 0; pulse < 3; pulse++)
        {
            tape.Lay(Glide(0.024f, _ => height, time => Hump(time, 0.024f)), at + (pulse * 0.042f), 0.05f * volume, pan, 0.3f);
        }
    }
}
