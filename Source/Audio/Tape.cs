namespace Markwardt.LingeringSky;

/// <summary>
/// What sounds are laid onto to be mixed. On a loop, whatever rings past the end goes on at the beginning, which is what makes it seamless.
/// </summary>
/// <param name="seconds">How long it is.</param>
/// <param name="isLoop">Whether it goes round and round.</param>
/// <param name="isStereo">Whether it has a left and a right side.</param>
internal sealed class Tape(float seconds, bool isLoop = false, bool isStereo = false)
{
    /// <summary>How many samples a second has on every tape and strip.</summary>
    public static readonly int Rate = 22050;

    private readonly float[] left = new float[(int)(seconds * Rate)];
    private readonly float[] right = new float[isStereo ? (int)(seconds * Rate) : 0];
    private readonly float[] sent = new float[(int)(seconds * Rate)];
    private readonly float ceiling = 0.8f;

    /// <summary>Lays a strip of sound onto the tape.</summary>
    /// <param name="strip">The samples.</param>
    /// <param name="at">When it begins, in seconds.</param>
    /// <param name="volume">How loud it is.</param>
    /// <param name="pan">Where it comes from, from minus one at the left to one at the right.</param>
    /// <param name="space">How much of it goes into the room as well.</param>
    public void Lay(ReadOnlySpan<float> strip, float at, float volume = 1, float pan = 0, float space = 0)
    {
        int place = (int)MathF.Floor(at * Rate);

        if (isLoop)
        {
            place = ((place % left.Length) + left.Length) % left.Length;
        }
        else if (place < 0)
        {
            strip = strip[Math.Min(-place, strip.Length)..];
            place = 0;
        }

        float angle = (pan + 1) * MathF.PI / 4;
        float leftVolume = isStereo ? volume * MathF.Cos(angle) * MathF.Sqrt(2) : volume;
        float rightVolume = volume * MathF.Sin(angle) * MathF.Sqrt(2);

        while (strip.Length > 0 && place < left.Length)
        {
            int count = Math.Min(strip.Length, left.Length - place);
            ReadOnlySpan<float> piece = strip[..count];
            Add(piece, left.AsSpan(place, count), leftVolume);

            if (isStereo)
            {
                Add(piece, right.AsSpan(place, count), rightVolume);
            }

            if (space > 0)
            {
                Add(piece, sent.AsSpan(place, count), volume * space);
            }

            strip = strip[count..];
            place = isLoop ? 0 : left.Length;
        }
    }

    /// <summary>Lets everything that was sent into the room ring there and adds what comes back.</summary>
    /// <param name="ring">How many seconds the room takes to fall silent.</param>
    /// <param name="warmth">How quickly the high tones are lost in it, from zero to one.</param>
    public void Ring(float ring, float warmth)
    {
        Room room = new(ring, warmth);

        // A loop is entered as if it had been playing before, so the room has to be full already when it begins.
        for (int index = isLoop ? Math.Max(0, left.Length - (int)(ring * Rate)) : left.Length; index < left.Length; index++)
        {
            room.Pass(sent[index]);
        }

        for (int index = 0; index < left.Length; index++)
        {
            (float near, float far) = room.Pass(sent[index]);
            left[index] += isStereo ? near : (near + far) * 0.5f;

            if (isStereo)
            {
                right[index] += far;
            }
        }
    }

    /// <summary>Makes the finished sound as loud as asked for on the whole, however much was laid onto the tape, and presses its peaks down softly.</summary>
    /// <param name="loudness">The root of the mean square it is meant to have, about.</param>
    /// <returns>The sound.</returns>
    public Recording Level(float loudness)
    {
        double sum = 0;

        foreach (float sample in left)
        {
            sum += sample * sample;
        }

        foreach (float sample in right)
        {
            sum += sample * sample;
        }

        return Finish(loudness / MathF.Max(MathF.Sqrt((float)(sum / (left.Length + right.Length))), 0.00001f) / ceiling);
    }

    /// <summary>Makes the finished sound with its loudest moment at a height, its last hundredth of a second fading out.</summary>
    /// <param name="peak">The height of the loudest moment.</param>
    /// <returns>The sound.</returns>
    public Recording Peak(float peak)
    {
        int fade = Math.Min(Rate / 100, left.Length);

        for (int index = 0; index < fade; index++)
        {
            left[left.Length - 1 - index] *= (float)index / fade;
        }

        float highest = MathF.Max(left.Max(MathF.Abs), 0.00001f);
        return Finish(MathF.Atanh(peak / ceiling) / highest);
    }

    /// <summary>Makes the finished sound, pressing its peaks down softly.</summary>
    /// <param name="gain">How much louder it gets first.</param>
    /// <returns>The sound.</returns>
    public Recording Finish(float gain)
    {
        int sides = isStereo ? 2 : 1;
        byte[] data = new byte[left.Length * sides * 2];

        for (int index = 0; index < left.Length; index++)
        {
            Write(data, index * sides, left[index] * gain);

            if (isStereo)
            {
                Write(data, (index * 2) + 1, right[index] * gain);
            }
        }

        return new Recording { Data = data, Rate = Rate, IsStereo = isStereo, IsLoop = isLoop };
    }

    private void Write(byte[] data, int place, float sample)
    {
        short value = (short)(MathF.Tanh(sample) * ceiling * short.MaxValue);
        data[place * 2] = (byte)(value & 0xff);
        data[(place * 2) + 1] = (byte)((value >> 8) & 0xff);
    }

    private void Add(ReadOnlySpan<float> piece, Span<float> track, float volume)
    {
        int index = 0;
        int width = Vector<float>.Count;

        for (; index <= piece.Length - width; index += width)
        {
            (new Vector<float>(track[index..]) + (new Vector<float>(piece[index..]) * volume)).CopyTo(track[index..]);
        }

        for (; index < piece.Length; index++)
        {
            track[index] += piece[index] * volume;
        }
    }
}
