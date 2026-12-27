namespace Markwardt.LingeringSky;

/// <summary>How a bubble is drawn, which tells how its words are meant before they are read.</summary>
internal enum BubbleShape
{
    /// <summary>Round and calm, for what somebody says.</summary>
    Speech,

    /// <summary>With points all around, for what somebody shouts.</summary>
    Shout,

    /// <summary>A dark cloud with smaller ones below it, for what nobody says aloud.</summary>
    Thought,

    /// <summary>A small round one, for an answer.</summary>
    Reply
}
