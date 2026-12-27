namespace Markwardt.LingeringSky;

/// <summary>A room that sound rings in: eight echoes of different lengths that feed each other, so that single ones cannot be told apart.</summary>
internal sealed class Room
{
    /// <summary>Builds an empty room.</summary>
    /// <param name="ring">How many seconds it takes to fall silent.</param>
    /// <param name="warmth">How quickly the high tones are lost in it, from zero to one.</param>
    public Room(float ring, float warmth)
    {
        this.warmth = warmth;

        for (int line = 0; line < lengths.Length; line++)
        {
            lines[line] = new float[lengths[line]];
            keeps[line] = MathF.Pow(10, -3f * lengths[line] / (ring * Tape.Rate));
        }

        for (int blur = 0; blur < blurs.Length; blur++)
        {
            blurs[blur] = new float[blurLengths[blur]];
        }
    }

    private readonly int[] lengths = [677, 787, 907, 1031, 1163, 1301, 1447, 1613];
    private readonly int[] blurLengths = [113, 167, 241];
    private readonly float[][] lines = new float[8][];
    private readonly float[][] blurs = new float[3][];
    private readonly int[] places = new int[8];
    private readonly int[] blurPlaces = new int[3];
    private readonly float[] keeps = new float[8];
    private readonly float[] dull = new float[8];
    private readonly float warmth;

    /// <summary>Lets one sample into the room.</summary>
    /// <param name="sample">The sample.</param>
    /// <returns>What is heard of the room at that moment, at the left and at the right.</returns>
    public (float Left, float Right) Pass(float sample)
    {
        for (int blur = 0; blur < blurs.Length; blur++)
        {
            float[] line = blurs[blur];
            int place = blurPlaces[blur];
            float old = line[place];
            float into = sample + (old * 0.6f);
            line[place] = into;
            sample = old - (into * 0.6f);
            blurPlaces[blur] = place + 1 == line.Length ? 0 : place + 1;
        }

        float sum = 0;

        for (int line = 0; line < lines.Length; line++)
        {
            float old = lines[line][places[line]];
            dull[line] = old + ((dull[line] - old) * warmth);
            sum += dull[line];
        }

        // Each line hears itself less a quarter of all of them together, which spreads the sound without making it louder.
        sum *= 0.25f;
        float left = 0;
        float right = 0;

        for (int line = 0; line < lines.Length; line++)
        {
            float own = dull[line];
            lines[line][places[line]] = sample + ((own - sum) * keeps[line]);
            places[line] = places[line] + 1 == lines[line].Length ? 0 : places[line] + 1;
            float heard = line % 4 < 2 ? own : -own;

            if (line % 2 == 0)
            {
                left += heard;
            }
            else
            {
                right += heard;
            }
        }

        return (left * 0.5f, right * 0.5f);
    }
}
