namespace Markwardt.LingeringSky;

/// <summary>How a hero carries itself through the air at one moment of an action: what its legs do and how its whole body leans, in degrees.</summary>
/// <param name="Tick">The tick of the action.</param>
/// <param name="Left">The left leg.</param>
/// <param name="Right">The right leg.</param>
/// <param name="Pitch">How far the body leans forward.</param>
/// <param name="Roll">How far the body leans to its right.</param>
/// <param name="Yaw">How far the body is turned to its left.</param>
internal readonly record struct FlightBeat(int Tick, LegPose Left, LegPose Right, float Pitch = 0, float Roll = 0, float Yaw = 0);
