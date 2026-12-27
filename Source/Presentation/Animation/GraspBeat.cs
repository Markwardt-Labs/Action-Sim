namespace Markwardt.LingeringSky;

/// <summary>How a long thing is held at a tick of an action.</summary>
/// <param name="Tick">The tick.</param>
/// <param name="Hold">How it is held.</param>
internal readonly record struct GraspBeat(int Tick, Grasp Hold);
