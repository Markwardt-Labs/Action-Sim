namespace Markwardt.ActionSim;

/// <summary>A tail of hair or cloth that hangs on a bone and swings behind it: a chain of bones of its own, one from each joint to the next.</summary>
/// <param name="Root">The bone it hangs on.</param>
/// <param name="Joints">Where its joints are while the body stands at rest, from the one it hangs by to its end.</param>
/// <param name="Stiffness">How strongly it returns to the way it hangs at rest.</param>
/// <param name="Drag">How much of its swing it loses with every step, from zero to one.</param>
/// <param name="Weight">How strongly it is pulled down.</param>
/// <param name="Over">The upper leg it lies on, for cloth in front of the legs that is lifted by them instead of swinging, or null for one that swings.</param>
internal sealed record SpringChain(BodyBone Root, IReadOnlyList<Vector3> Joints, float Stiffness, float Drag, float Weight, BodyBone? Over = null);
