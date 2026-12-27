namespace Markwardt.LingeringSky;

/// <summary>The two tunes that the town knows.</summary>
internal sealed class Songbook
{
    /// <summary>
    /// The phrase of the music box, eight bars in three. Its last note is the second step of the scale, which waits for the first one, and
    /// the box goes back to the beginning instead.
    /// </summary>
    public Melody Phrase { get; } = Melody.Read("3:1.5 2:0.5 5 | 4:2 1 | 2:1.5 3:0.5 6 | 5:3 | 9:1.5 8:0.5 6 | 7 3:2 | 4 5 6 | 2:3");

    /// <summary>
    /// How the phrase would end if it were ever carried through: the last note is taken up instead of down, and the first bar comes back
    /// and finds its way home.
    /// </summary>
    public Melody Homecoming { get; } = Melody.Read("4 5 6 | 9:3 | 10:1.5 9:0.5 8 | 8:6");

    /// <summary>Half a ferry song, in the sway of an oar, two beats to a pull and one to rest. It breaks off in the middle of a word.</summary>
    public Melody Ferry { get; } = Melody.Read("-2 | 3:2 5 4:2 2 | 3:2 1 -1:2 -2 | 1:2 3 2:2 4 | 5:3 6:2 5 | 8:2 6 5:0.8");
}
