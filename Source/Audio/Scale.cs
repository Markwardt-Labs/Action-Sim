namespace Markwardt.LingeringSky;

/// <summary>What the steps of a tune are measured on.</summary>
/// <param name="First">Its first note, counted in half steps, sixty being the middle C.</param>
/// <param name="IsMinor">Whether it is the dark one of the two.</param>
internal readonly record struct Scale(int First, bool IsMinor = false)
{
    /// <summary>Gets the note of a step.</summary>
    /// <param name="step">The step, the first being one.</param>
    /// <returns>The note, counted in half steps.</returns>
    public int this[int step]
    {
        get
        {
            int octave = (int)MathF.Floor((step - 1) / 7f);
            int within = step - 1 - (octave * 7);
            int height = IsMinor ? within switch { 0 => 0, 1 => 2, 2 => 3, 3 => 5, 4 => 7, 5 => 8, _ => 10 } : within switch { 0 => 0, 1 => 2, 2 => 4, 3 => 5, 4 => 7, 5 => 9, _ => 11 };
            return First + (octave * 12) + height;
        }
    }
}
