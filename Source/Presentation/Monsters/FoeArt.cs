namespace Markwardt.LingeringSky;

/// <summary>How a kind of humanoid monster is shown.</summary>
/// <param name="Scale">How large it is against the skeleton.</param>
/// <param name="Stance">The animation it stands in.</param>
/// <param name="Carry">How it holds the arm with the weapon while it walks and runs.</param>
/// <param name="Descent">How far above the ground it starts when it enters.</param>
/// <param name="Attacks">How its attacks are shown, in the order its kind lists them.</param>
internal sealed record FoeArt(float Scale, string Stance, ArmPose Carry, float Descent, AttackArt[] Attacks)
{
    /// <summary>The animation it walks with.</summary>
    public string Walk { get; init; } = "UAL1/Walk";

    /// <summary>How it holds the arm with the weapon while it stands, or null for as its stance has it.</summary>
    public ArmPose? Rest { get; init; }

    /// <summary>How it holds the left arm, given like the right one, when there is a blade in that hand as well, or null when there is none.</summary>
    public ArmPose? OffHand { get; init; }

    /// <summary>How it holds a weapon that takes both hands, or null for any other.</summary>
    public FoeHold? Hold { get; init; }

    /// <summary>How far the cloth it wears goes along with the body over the ground instead of trailing behind, from zero to one.</summary>
    public float Stillness { get; init; }
}
