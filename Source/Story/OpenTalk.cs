namespace Markwardt.LingeringSky;

/// <summary>A talk that is going on.</summary>
/// <param name="id">Which one.</param>
/// <param name="definition">What is said in it.</param>
/// <param name="player">The player it is with, or zero for the whole party.</param>
/// <param name="partner">Whom the listeners look at while nobody in particular speaks, or zero.</param>
internal sealed class OpenTalk(TalkId id, TalkDefinition definition, int player, int partner)
{
    /// <summary>Which talk it is.</summary>
    public TalkId Id => id;

    /// <summary>What is said in it.</summary>
    public TalkDefinition Definition => definition;

    /// <summary>The player it is with, or zero for the whole party.</summary>
    public int Player => player;

    /// <summary>Whom the listeners look at while nobody in particular speaks, or zero.</summary>
    public int Partner => partner;

    /// <summary>The line being said.</summary>
    public int Line { get; private set; }

    /// <summary>When it began.</summary>
    public int Since { get; private set; }

    /// <summary>Which answer was given, or a negative number for none.</summary>
    public int Choice { get; private set; } = -1;

    /// <summary>Whether everything has been said.</summary>
    public bool IsOver { get; private set; }

    /// <summary>Whether it is played as a drama, which says itself who turns where and does what.</summary>
    public bool IsStaged { get; init; }

    /// <summary>What happens once it is over, given the answer.</summary>
    public Action<int>? Done { get; init; }

    /// <summary>Whether it waits for an answer.</summary>
    public bool IsAsking => definition.HasChoice && Choice < 0 && Line == definition.Lines.Count - 1;

    /// <summary>Begins it.</summary>
    /// <param name="tick">The tick.</param>
    public void Begin(int tick)
        => Since = tick;

    /// <summary>Goes on to the next line.</summary>
    /// <param name="tick">The tick.</param>
    public void Advance(int tick)
    {
        if (IsAsking)
        {
            return;
        }

        Since = tick;

        if (Line + 1 < definition.Lines.Count)
        {
            Line++;
        }
        else
        {
            IsOver = true;
        }
    }

    /// <summary>Leaves out everything up to the question it ends with, or up to its end when it asks nothing.</summary>
    /// <param name="tick">The tick.</param>
    public void Skip(int tick)
    {
        if (IsAsking)
        {
            return;
        }

        Since = tick;
        IsOver = !definition.HasChoice || Choice >= 0;
        Line = IsOver ? Line : definition.Lines.Count - 1;
    }

    /// <summary>Answers it.</summary>
    /// <param name="choice">Which answer.</param>
    /// <param name="tick">The tick.</param>
    /// <returns>Whether it was waiting for an answer and there is one of that number.</returns>
    public bool Answer(int choice, int tick)
    {
        if (!IsAsking || choice < 0 || choice >= definition.Choices.Count)
        {
            return false;
        }

        Choice = choice;
        Since = tick;
        IsOver = definition.Choices[choice].Reply is null;
        Line = definition.Lines.Count + choice;
        return true;
    }
}
