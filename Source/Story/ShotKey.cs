namespace Markwardt.LingeringSky;

/// <summary>Where the camera is at one moment of its course.</summary>
/// <param name="Tick">The moment, from the beginning.</param>
/// <param name="Eye">Where it is.</param>
/// <param name="Look">What it looks at.</param>
/// <param name="Angle">How wide it sees, in degrees.</param>
internal sealed record ShotKey(int Tick, Vector3 Eye, Vector3 Look, float Angle = 48);
