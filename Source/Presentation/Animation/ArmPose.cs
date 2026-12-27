namespace Markwardt.LingeringSky;

/// <summary>Where an arm and the blade in its hand point, seen from the chest and given for the right arm. The left one is held as its mirror image.</summary>
/// <param name="Upper">Where the upper arm points.</param>
/// <param name="Lower">Where the forearm points.</param>
/// <param name="Blade">Where the blade points, which the wrist bends for.</param>
/// <param name="Follow">How far the arm turns with the chest: half of the way keeps it calm on a body that runs, all the way keeps it clear of one that rolls or twists far around.</param>
internal readonly record struct ArmPose(Vector3 Upper, Vector3 Lower, Vector3 Blade, float Follow = 0.5f)
{
    /// <summary>Gets an arm between this one and another.</summary>
    /// <param name="other">The other one.</param>
    /// <param name="share">How far to go: nothing at zero, all the way at one.</param>
    /// <returns>The arm.</returns>
    public ArmPose Toward(ArmPose other, float share)
        => new(Upper.Lerp(other.Upper, share), Lower.Lerp(other.Lower, share), Blade.Lerp(other.Blade, share), Mathf.Lerp(Follow, other.Follow, share));
}
