namespace Markwardt.ActionSim;

/// <summary>How a move is shown.</summary>
/// <param name="Steps">The animations it plays, in order.</param>
/// <param name="Twirls">The turns of the whole body laid over them.</param>
internal sealed record MoveArt(ClipStep[] Steps, Twirl[] Twirls);
