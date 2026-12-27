namespace Markwardt.LingeringSky;

/// <summary>A talk: its lines, and what can be answered at its end.</summary>
/// <param name="Lines">The lines, in order.</param>
/// <param name="Choices">The answers a hero can choose from after the last line, or none.</param>
internal sealed record TalkDefinition(IReadOnlyList<TalkLine> Lines, IReadOnlyList<TalkChoice> Choices)
{
    /// <summary>Whether it ends in a choice.</summary>
    public bool HasChoice => Choices.Count > 0;

    /// <summary>Finds what is shown at a place of the talk. The replies to the choices follow the lines.</summary>
    /// <param name="index">The place.</param>
    /// <returns>The line, or null when there is nothing there.</returns>
    public TalkLine? At(int index)
        => index < 0 ? null : index < Lines.Count ? Lines[index] : index - Lines.Count < Choices.Count ? Choices[index - Lines.Count].Reply : null;
}
