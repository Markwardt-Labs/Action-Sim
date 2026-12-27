namespace Markwardt.LingeringSky;

/// <summary>How an arm is held at a tick of an action.</summary>
/// <param name="Tick">The tick.</param>
/// <param name="Pose">How it is held.</param>
internal readonly record struct ArmBeat(int Tick, ArmPose Pose);
