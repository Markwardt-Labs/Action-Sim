namespace Markwardt.LingeringSky;

/// <summary>A tune, written as steps of a scale rather than as notes, so that it can be played in any key and turned from bright to dark.</summary>
internal sealed record Melody
{
    /// <summary>
    /// Reads a tune from its steps, the first being the note the scale is named after and the eighth the same one an octave higher. Below
    /// the first come zero, minus one and so on. A step may be raised or lowered by half a one with a # or a b behind it, and how many
    /// beats it lasts follows after a colon unless it is one. A dash is a rest, and a bar line only helps the eye.
    /// </summary>
    /// <param name="text">The steps.</param>
    /// <returns>The tune.</returns>
    public static Melody Read(string text)
    {
        List<MelodyNote> notes = [];
        float beat = 0;

        foreach (string word in text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Where(word => word != "|"))
        {
            string[] parts = word.Split(':');
            float length = parts.Length > 1 ? float.Parse(parts[1], CultureInfo.InvariantCulture) : 1;

            if (parts[0] != "-")
            {
                int shift = parts[0][^1] switch { '#' => 1, 'b' => -1, _ => 0 };
                notes.Add(new MelodyNote(beat, int.Parse(parts[0].TrimEnd('#', 'b'), CultureInfo.InvariantCulture), shift, length));
            }

            beat += length;
        }

        return new Melody { Notes = notes, Beats = beat };
    }

    /// <summary>The notes in the order in which they are played.</summary>
    public required IReadOnlyList<MelodyNote> Notes { get; init; }

    /// <summary>How many beats it lasts.</summary>
    public required float Beats { get; init; }

    /// <summary>Its beginning.</summary>
    /// <param name="notes">How many notes of it.</param>
    /// <returns>A shorter tune.</returns>
    public Melody Until(int notes)
        => new() { Notes = [.. Notes.Take(notes)], Beats = Notes[notes - 1].Beat + Notes[notes - 1].Length };

    /// <summary>What is left of it after its beginning.</summary>
    /// <param name="beat">The beat from which on it is kept, and which becomes the first.</param>
    /// <returns>A shorter tune.</returns>
    public Melody From(float beat)
        => new() { Notes = [.. Notes.Where(note => note.Beat >= beat).Select(note => note with { Beat = note.Beat - beat })], Beats = Beats - beat };

    /// <summary>The same tune faster or slower.</summary>
    /// <param name="times">How many times as long it lasts.</param>
    /// <returns>The other tune.</returns>
    public Melody Stretched(float times)
        => new() { Notes = [.. Notes.Select(note => note with { Beat = note.Beat * times, Length = note.Length * times })], Beats = Beats * times };

    /// <summary>
    /// A tune in three put into bars of four: what fell on the three beats now falls on the first, on the half after the second and on
    /// the fourth, which drives where the other one swayed.
    /// </summary>
    /// <returns>The other tune.</returns>
    public Melody Driven()
        => new() { Notes = [.. Notes.Select(note => note with { Beat = Drive(note.Beat), Length = Drive(note.Beat + note.Length) - Drive(note.Beat) })], Beats = Beats / 3 * 4 };

    // The half beat before the third note of a bar is taken for the second one, so that a dotted bar falls into place as well.
    private float Drive(float beat)
    {
        float bar = MathF.Floor((beat + 0.001f) / 3);
        float within = beat - (bar * 3);
        return (bar * 4) + (within < 1 ? within * 1.5f : within < 2 ? 1.5f : within + 1);
    }
}
