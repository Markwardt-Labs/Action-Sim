namespace Markwardt.ActionSim;

/// <summary>How an attack of a humanoid monster is shown. Ticks count from the start of each of its three parts.</summary>
/// <param name="Windup">The animations of the warning.</param>
/// <param name="Strike">The animations of the strike.</param>
/// <param name="Recover">The animations of the recovery.</param>
/// <param name="Twirls">The turns of the whole body laid over the strike.</param>
/// <param name="IsRunning">Whether the legs run during the strike while the rest of the body strikes.</param>
/// <param name="Rise">How far the body floats up while it warns and strikes.</param>
internal sealed record AttackArt(ClipStep[] Windup, ClipStep[] Strike, ClipStep[] Recover, Twirl[] Twirls, bool IsRunning = false, float Rise = 0);
