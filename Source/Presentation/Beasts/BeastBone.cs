namespace Markwardt.LingeringSky;

/// <summary>A joint of a creature that is no human. While the creature stands at rest no joint is turned, so each is told by its place alone.</summary>
/// <param name="Parent">The number of the joint it hangs on, or -1 for the first one.</param>
/// <param name="Place">Where it is while the creature stands at rest, seen from the ground between its feet.</param>
internal sealed record BeastBone(int Parent, Vector3 Place);
