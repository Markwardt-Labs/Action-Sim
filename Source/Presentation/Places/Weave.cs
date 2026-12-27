namespace Markwardt.LingeringSky;

/// <summary>Chance spread over a plane that repeats itself, so that what is painted with it can be laid side by side without a seam.</summary>
/// <param name="seed">What tells one from another.</param>
internal sealed class Weave(int seed)
{
    private readonly ConcurrentDictionary<(int Columns, int Rows, float Stray), Vector2[]> nets = new();

    /// <summary>Gets the number of a place, which changes gently from one place to the next.</summary>
    /// <param name="x">Where it is across. The number changes about once per unit.</param>
    /// <param name="y">Where it is along.</param>
    /// <param name="wide">After how many units it repeats across.</param>
    /// <param name="tall">After how many units it repeats along.</param>
    /// <returns>The number, from minus one to one.</returns>
    public float At(float x, float y, int wide, int tall)
    {
        int left = (int)MathF.Floor(x);
        int top = (int)MathF.Floor(y);
        float across = x - left;
        float along = y - top;
        across = across * across * (3 - (2 * across));
        along = along * along * (3 - (2 * along));
        int right = Wrap(left + 1, wide);
        int below = Wrap(top + 1, tall);
        left = Wrap(left, wide);
        top = Wrap(top, tall);
        float upper = Roll(left, top) + ((Roll(right, top) - Roll(left, top)) * across);
        float lower = Roll(left, below) + ((Roll(right, below) - Roll(left, below)) * across);
        return ((upper + ((lower - upper) * along)) * 2) - 1;
    }

    /// <summary>Gets the number of a place from several layers of chance, each twice as fine as the last.</summary>
    /// <param name="x">Where it is across.</param>
    /// <param name="y">Where it is along.</param>
    /// <param name="wide">After how many units it repeats across.</param>
    /// <param name="tall">After how many units it repeats along.</param>
    /// <param name="layers">How many layers there are.</param>
    /// <returns>The number, which is seldom beyond minus one and one.</returns>
    public float Deep(float x, float y, int wide, int tall, int layers = 3)
    {
        float sum = 0;
        float share = 0.6f;

        for (int layer = 0; layer < layers; layer++)
        {
            sum += share * At(x, y, wide, tall);
            (x, y, wide, tall, share) = (x * 2, y * 2, wide * 2, tall * 2, share * 0.55f);
        }

        return sum;
    }

    /// <summary>Rolls a die for a pair of whole numbers.</summary>
    /// <param name="x">The first number.</param>
    /// <param name="y">The second number.</param>
    /// <returns>What it shows, from zero to one.</returns>
    public float Roll(int x, int y)
    {
        unchecked
        {
            uint mixed = ((uint)x * 374761393) + ((uint)y * 668265263) + ((uint)seed * 2246822519);
            mixed = (mixed ^ (mixed >> 13)) * 1274126177;
            return (mixed ^ (mixed >> 16)) / (float)uint.MaxValue;
        }
    }

    /// <summary>Finds the stone a place lies on, among stones that lie close together.</summary>
    /// <param name="x">Where the place is across, from zero to one.</param>
    /// <param name="y">Where it is along, from zero to one.</param>
    /// <param name="columns">How many stones lie side by side.</param>
    /// <param name="rows">How many courses there are, which is an even number.</param>
    /// <param name="stray">How far the stones stray from their places, from zero to one.</param>
    /// <returns>The stone, its number, where the place is seen from its middle and how far from its edge, both with the height of a course as the unit.</returns>
    public (int Number, Vector2 Off, float Edge) Cell(float x, float y, int columns, int rows, float stray)
    {
        // Reckoned in plain numbers, since this is what most of the time goes into when the pictures are painted.
        float wide = rows / (float)columns;
        (float atX, float atY) = (x * columns, y * rows);
        (int column, int row) = ((int)MathF.Floor(atX), (int)MathF.Floor(atY));
        Vector2[] strays = nets.GetOrAdd((columns, rows, stray), Spread);
        Span<float> asides = stackalloc float[25];
        Span<float> downs = stackalloc float[25];
        int nearest = 0;
        int number = 0;
        float least = float.MaxValue;

        for (int line = 0; line < 5; line++)
        {
            int down = row + line - 2;
            int first = Wrap(down, rows) * columns;
            float stagger = (down & 1) * 0.5f;

            for (int place = 0; place < 5; place++)
            {
                int index = (line * 5) + place;
                int over = column + place - 2;
                int own = first + Wrap(over, columns);
                Vector2 middle = strays[own];
                float aside = (atX - over - stagger - middle.X) * wide;
                float below = atY - down - middle.Y;
                float away = (aside * aside) + (below * below);
                asides[index] = aside;
                downs[index] = below;

                if (away < least)
                {
                    (least, nearest, number) = (away, index, own);
                }
            }
        }

        float edge = float.MaxValue;
        (float nearX, float nearY) = (asides[nearest], downs[nearest]);

        for (int index = 0; index < 25; index++)
        {
            float wayX = nearX - asides[index];
            float wayY = nearY - downs[index];
            float length = (wayX * wayX) + (wayY * wayY);

            if (index != nearest && length > 0.0001f)
            {
                float reach = (((nearX + asides[index]) * wayX) + ((nearY + downs[index]) * wayY)) * -0.5f / MathF.Sqrt(length);
                edge = reach < edge ? reach : edge;
            }
        }

        return (number, new Vector2(nearX, nearY), edge);
    }

    // How far the middle of each cell is from the corner of its place.
    private Vector2[] Spread((int Columns, int Rows, float Stray) net)
        => [.. Enumerable.Range(0, net.Columns * net.Rows).Select(number => new Vector2(0.25f + ((Roll(number, 11) - 0.5f) * net.Stray), 0.5f + ((Roll(number, 23) - 0.5f) * net.Stray * 0.8f)))];

    private int Wrap(int value, int period)
    {
        int rest = value % period;
        return rest < 0 ? rest + period : rest;
    }
}
