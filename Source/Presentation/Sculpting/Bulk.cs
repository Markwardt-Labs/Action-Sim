namespace Markwardt.LingeringSky;

/// <summary>A part of a body that hair and cloth cannot get into: a stretch of a limb that is as good as round.</summary>
/// <param name="Bone">The bone it goes with.</param>
/// <param name="From">Where it starts while the body stands at rest.</param>
/// <param name="To">Where it ends.</param>
/// <param name="Start">How thick it is from its middle where it starts.</param>
/// <param name="End">How thick it is where it ends.</param>
internal sealed record Bulk(BodyBone Bone, Vector3 From, Vector3 To, float Start, float End)
{
    /// <summary>How far on its wrong side a cloth is still brought back to the one it lies on, as a multiple of how thick it is. A skirt always belongs outside of the thighs, while a cape does not follow an arm that is lifted over the head.</summary>
    public float Reach { get; init; } = 1.6f;
}
