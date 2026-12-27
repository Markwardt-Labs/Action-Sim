namespace Markwardt.LingeringSky;

/// <summary>How an attack of a humanoid monster is shown. Ticks count from the start of each of its three parts.</summary>
/// <param name="Windup">The animations of the warning.</param>
/// <param name="Strike">The animations of the strike.</param>
/// <param name="Recover">The animations of the recovery.</param>
/// <param name="Twirls">The turns of the whole body laid over the strike.</param>
/// <param name="Charge">How the arm with the weapon is held in a strike that runs at the target, or null when the animation moves the legs as well.</param>
/// <param name="Rise">How far the body floats up while it warns and strikes.</param>
/// <param name="Gather">How the arm with the weapon is held in the warning, or null when the animation leads it.</param>
internal sealed record AttackArt(ClipStep[] Windup, ClipStep[] Strike, ClipStep[] Recover, Twirl[] Twirls, ArmPose? Charge = null, float Rise = 0, ArmPose? Gather = null)
{
    /// <summary>The path of a weapon that takes both hands, with ticks counted from the start of the whole attack, or null for any other.</summary>
    public Wield? Wield { get; init; }
}
