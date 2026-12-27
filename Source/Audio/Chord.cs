namespace Markwardt.LingeringSky;

/// <summary>Notes that sound together, whichever octave each of them is played in.</summary>
internal sealed record Chord
{
    /// <summary>Reads chords by their usual names, such as <c>F#m7</c> or <c>D/F#</c>, with spaces between them.</summary>
    /// <param name="names">The names.</param>
    /// <returns>The chords.</returns>
    public static IReadOnlyList<Chord> Read(string names)
        => [.. names.Split(' ', StringSplitOptions.RemoveEmptyEntries).Select(ReadOne)];

    private static Chord ReadOne(string name)
    {
        string[] parts = name.Split('/');
        int letters = parts[0].Length > 1 && parts[0][1] is '#' or 'b' ? 2 : 1;
        int root = Note(parts[0][..letters]);

        int[] heights = parts[0][letters..] switch
        {
            "" => [0, 4, 7],
            "6" => [0, 4, 7, 9],
            "7" => [0, 4, 7, 10],
            "maj7" => [0, 4, 7, 11],
            "add9" => [0, 2, 4, 7],
            "7sus4" => [0, 5, 7, 10],
            "5" => [0, 7],
            "m" => [0, 3, 7],
            "m6" => [0, 3, 7, 9],
            "m7" => [0, 3, 7, 10],
            "madd9" => [0, 2, 3, 7],
            "m7b5" => [0, 3, 6, 10],
            _ => throw new ArgumentException($"There is no chord named {name}.", nameof(name))
        };

        return new Chord { Bass = parts.Length > 1 ? Note(parts[1]) : root, Tones = [.. heights.Select(height => (root + height) % 12)] };
    }

    private static int Note(string name)
        => (name[0] switch { 'C' => 0, 'D' => 2, 'E' => 4, 'F' => 5, 'G' => 7, 'A' => 9, _ => 11 } + (name.Length > 1 ? name[1] == '#' ? 1 : 11 : 0)) % 12;

    /// <summary>The note below all others, as half steps above a C.</summary>
    public required int Bass { get; init; }

    /// <summary>The notes, as half steps above a C.</summary>
    public required IReadOnlyList<int> Tones { get; init; }

    /// <summary>Gets a note of the chord, counted upward from a height. Staying near one height is what lets one chord flow into the next.</summary>
    /// <param name="lowest">The lowest note that may be taken.</param>
    /// <param name="number">Which one, the first at or above that height being zero.</param>
    /// <returns>The note, counted in half steps.</returns>
    public int Above(int lowest, int number)
    {
        int[] order = [.. Tones.Select(tone => lowest + ((tone - (lowest % 12) + 12) % 12)).Order()];
        return order[number % order.Length] + (number / order.Length * 12);
    }

    /// <summary>Gets the lowest note of the chord in the octave above a height.</summary>
    /// <param name="lowest">The lowest note that may be taken.</param>
    /// <returns>The note, counted in half steps.</returns>
    public int Low(int lowest)
        => lowest + ((Bass - (lowest % 12) + 12) % 12);
}
