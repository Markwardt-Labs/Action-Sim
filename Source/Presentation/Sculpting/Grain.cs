namespace Markwardt.LingeringSky;

/// <summary>Chance spread smoothly over a plane: a number for every place, which changes gently from one place to the next and is the same whenever it is asked for.</summary>
internal sealed class Grain
{
    /// <summary>Gets the number of a place.</summary>
    /// <param name="x">Where the place is across the plane. The number changes about once per unit.</param>
    /// <param name="y">Where the place is along the plane.</param>
    /// <returns>The number, from minus one to one.</returns>
    public float At(float x, float y)
    {
        int left = (int)MathF.Floor(x);
        int top = (int)MathF.Floor(y);
        float across = Round(x - left);
        float along = Round(y - top);
        float above = Mathf.Lerp(Corner(left, top), Corner(left + 1, top), across);
        float below = Mathf.Lerp(Corner(left, top + 1), Corner(left + 1, top + 1), across);
        return (Mathf.Lerp(above, below, along) * 2) - 1;
    }

    /// <summary>Rolls a die that always falls the same way for the same throw.</summary>
    /// <param name="number">The number of the throw.</param>
    /// <returns>What it shows, from zero to one.</returns>
    public float Roll(int number)
        => Corner(number, 7919);

    private float Round(float share)
        => share * share * (3 - (2 * share));

    private float Corner(int x, int y)
    {
        unchecked
        {
            uint mixed = ((uint)x * 374761393) + ((uint)y * 668265263);
            mixed = (mixed ^ (mixed >> 13)) * 1274126177;
            return (mixed ^ (mixed >> 16)) / (float)uint.MaxValue;
        }
    }
}
