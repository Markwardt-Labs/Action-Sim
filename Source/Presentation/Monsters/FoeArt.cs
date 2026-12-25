namespace Markwardt.ActionSim;

/// <summary>How a kind of humanoid monster is shown.</summary>
/// <param name="Scale">How large it is against the skeleton.</param>
/// <param name="Stance">The animation it stands in.</param>
/// <param name="Carry">How it holds the arm with the weapon while it walks and runs.</param>
/// <param name="Descent">How far above the ground it starts when it enters.</param>
/// <param name="Attacks">How its attacks are shown, in the order its kind lists them.</param>
internal sealed record FoeArt(float Scale, string Stance, ArmPose Carry, float Descent, AttackArt[] Attacks);
