namespace Markwardt.LingeringSky;

/// <summary>A piece of music as it is written down, before anybody plays it.</summary>
/// <param name="tempo">How many beats a minute has.</param>
/// <param name="bars">How many bars it has before it begins again.</param>
/// <param name="beatsPerBar">How many beats a bar has.</param>
internal sealed class Score(float tempo, int bars, int beatsPerBar)
{
    private readonly List<ScoreNote> notes = [];

    /// <summary>How many seconds a beat lasts.</summary>
    public float Beat { get; } = 60 / tempo;

    /// <summary>How many beats a bar has.</summary>
    public int BeatsPerBar { get; } = beatsPerBar;

    /// <summary>How many beats it has before it begins again.</summary>
    public int Beats { get; } = bars * beatsPerBar;

    /// <summary>How far the players stray from the beat, in seconds.</summary>
    public float Looseness { get; init; } = 0.006f;

    /// <summary>How long the room it is played in rings, in seconds.</summary>
    public float Ring { get; init; } = 2;

    /// <summary>How loud it is on the whole.</summary>
    public float Loudness { get; init; } = 0.15f;

    /// <summary>The notes, in no order.</summary>
    public IReadOnlyList<ScoreNote> Notes => notes;

    /// <summary>Writes a note down.</summary>
    /// <param name="note">The note.</param>
    public void Add(ScoreNote note)
        => notes.Add(note);

    /// <summary>Writes a note down.</summary>
    /// <param name="instrument">What it is played on.</param>
    /// <param name="beat">When it begins.</param>
    /// <param name="length">How many beats it is held.</param>
    /// <param name="pitch">Its height in half steps.</param>
    /// <param name="volume">How loud it is.</param>
    public void Add(Instrument instrument, float beat, float length, float pitch, float volume = 1)
        => notes.Add(new ScoreNote(instrument, beat, length, pitch, volume));

    /// <summary>Writes strokes of a drum down.</summary>
    /// <param name="instrument">The drum.</param>
    /// <param name="bar">The bar they are in.</param>
    /// <param name="volume">How loud they are.</param>
    /// <param name="beats">On which beats of the bar they fall.</param>
    public void Drum(Instrument instrument, int bar, float volume, params ReadOnlySpan<float> beats)
    {
        foreach (float beat in beats)
        {
            notes.Add(new ScoreNote(instrument, (bar * BeatsPerBar) + beat, 0.25f, 60, volume));
        }
    }

    /// <summary>Writes a tune down.</summary>
    /// <param name="instrument">What it is played on.</param>
    /// <param name="bar">The bar it begins in.</param>
    /// <param name="tune">The tune.</param>
    /// <param name="scale">What its steps are measured on.</param>
    /// <param name="volume">How loud it is.</param>
    /// <param name="hold">How much of its length each note is held for.</param>
    public void Sing(Instrument instrument, float bar, Melody tune, Scale scale, float volume = 1, float hold = 0.96f)
    {
        foreach (MelodyNote note in tune.Notes)
        {
            notes.Add(new ScoreNote(instrument, (bar * BeatsPerBar) + note.Beat, note.Length * hold, scale[note.Step] + note.Shift, volume));
        }
    }
}
