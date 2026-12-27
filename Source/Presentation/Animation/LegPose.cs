namespace Markwardt.LingeringSky;

/// <summary>How a leg is held, in degrees against hanging straight down from the hips.</summary>
/// <param name="Lift">How far the thigh is raised to the front, or trails behind when it is below zero.</param>
/// <param name="Knee">How far the knee is bent.</param>
/// <param name="Toes">How far the foot is stretched.</param>
/// <param name="Spread">How far the thigh is out to its side.</param>
internal readonly record struct LegPose(float Lift, float Knee, float Toes = 30, float Spread = 5);
