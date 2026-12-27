namespace Markwardt.LingeringSky;

/// <summary>
/// How a body stands at one moment, for what no animation holds: where its hips are, how hips and chest are turned, and where its
/// feet are set down. The legs reach for the feet and the head keeps looking ahead. Turns are given in degrees as how far to the left, how
/// far bent forward and how far leaned to the right.
/// </summary>
/// <param name="Place">Where the hips are, seen from where they are while the body stands upright.</param>
/// <param name="Hips">How the hips are turned.</param>
/// <param name="Chest">How the chest is turned, seen from the ground and not from the hips.</param>
/// <param name="Left">Where the left foot is on the ground, with how far it is lifted off as the height.</param>
/// <param name="Right">Where the right foot is.</param>
/// <param name="LeftOut">How far the toes of the left foot point outward.</param>
/// <param name="RightOut">How far the toes of the right foot point outward.</param>
/// <param name="Nod">How far the head is bent down.</param>
internal readonly record struct Stance(Vector3 Place, Vector3 Hips, Vector3 Chest, Vector3 Left, Vector3 Right, float LeftOut = 8, float RightOut = 30, float Nod = 0);
