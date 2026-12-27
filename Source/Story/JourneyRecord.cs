namespace Markwardt.LingeringSky;

/// <summary>How far a story has come: what is kept between two evenings of play.</summary>
internal sealed record JourneyRecord
{
    private static readonly char mark = '/';

    /// <summary>The part of the story it stands at.</summary>
    public StoryBeat Beat { get; init; }

    /// <summary>The errands of the changed town that are done.</summary>
    public Errands Errands { get; init; }

    /// <summary>The color of the train, as a place in the list of paints. Zero is what it came with.</summary>
    public int TrainColor { get; init; }

    /// <summary>The name of the train, as a place in the list of names. Zero is none.</summary>
    public int TrainName { get; init; }

    /// <summary>The player's own hero.</summary>
    public HeroRecord Hero { get; init; } = new();

    /// <summary>What the player's own hero looks like, or null while nobody has designed it. A journey from before heroes were designed on theirs has none either.</summary>
    public Appearance? Look { get; init; }

    /// <summary>Whether the journey is under way: its hero is designed, or something of it was played already.</summary>
    public bool IsBegun => Look is not null || Beat > StoryBeat.BreadRound || Hero.Kit != Kit.None;

    /// <summary>The record as the text it is saved as.</summary>
    public string Code => string.Join(mark, (int)Beat, (int)Errands, TrainColor, TrainName, Convert.ToHexString(Hero.Bytes.Span)) + (Look is null ? "" : mark + Look.Code);

    /// <summary>Reads a record from text, and makes good whatever could not be.</summary>
    /// <param name="code">The text.</param>
    /// <returns>The record, or a new one when the text is none.</returns>
    public static JourneyRecord Parse(string code)
    {
        string[] parts = code.Split(mark);

        if (parts.Length is not (5 or 6) || !parts.Take(4).All(part => int.TryParse(part, NumberStyles.None, CultureInfo.InvariantCulture, out _)) || !parts.Skip(4).All(part => part.Length % 2 == 0 && part.All(char.IsAsciiHexDigit)))
        {
            return new JourneyRecord();
        }

        int[] numbers = [.. parts.Take(4).Select(part => int.Parse(part, CultureInfo.InvariantCulture))];
        return new JourneyRecord { Beat = (StoryBeat)numbers[0], Errands = (Errands)numbers[1], TrainColor = numbers[2], TrainName = numbers[3], Hero = HeroRecord.Read(Convert.FromHexString(parts[4])), Look = parts.Length > 5 ? Appearance.Parse(parts[5]) : null }.Sanitize();
    }

    /// <summary>Makes good whatever could not be.</summary>
    /// <returns>A record that can be.</returns>
    public JourneyRecord Sanitize()
        => this with { Beat = Enum.IsDefined(Beat) ? Beat : StoryBeat.BreadRound, Errands = Errands & Errands.All, TrainColor = Math.Clamp(TrainColor, 0, 6), TrainName = Math.Clamp(TrainName, 0, 6), Hero = Hero.Sanitize() };
}
