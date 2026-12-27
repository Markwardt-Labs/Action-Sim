namespace Markwardt.LingeringSky;

/// <summary>How a move is shown.</summary>
/// <param name="Steps">The animations it plays, in order, or none for one whose body goes its own way.</param>
/// <param name="Twirls">The turns of the whole body laid over them.</param>
/// <param name="Flight">What the legs and the lean of the body do while it is in the air, or null for what they do in any action there.</param>
internal sealed record MoveArt(ClipStep[] Steps, Twirl[] Twirls, Flight? Flight = null)
{
    /// <summary>The way of a tool that leads both arms, or null for a weapon the animations lead.</summary>
    public Wield? Wield { get; init; }

    /// <summary>The way of the body, or null for a move the animations lead.</summary>
    public Footwork? Body { get; init; }

    /// <summary>The way of the right arm and what it holds, or null to leave it to the animations.</summary>
    public ArmPath? Right { get; init; }

    /// <summary>The way of the left arm, or null to leave it to the animations.</summary>
    public ArmPath? Left { get; init; }

    /// <summary>The tick in which the tool falls onto the ground, or null for one that never does.</summary>
    public int? Lands { get; init; }

    /// <summary>Looks up which step plays at a tick of the move.</summary>
    /// <param name="tick">The tick, which may lie between two whole ticks.</param>
    /// <returns>The place of the step among the steps.</returns>
    public int StepAt(float tick)
    {
        int index = 0;

        while (index + 1 < Steps.Length && Steps[index + 1].Tick <= tick)
        {
            index++;
        }

        return index;
    }
}
