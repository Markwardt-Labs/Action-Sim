namespace Markwardt.LingeringSky;

/// <summary>A place where the ground folds: whoever walks into it comes out somewhere else and may not even notice.</summary>
/// <param name="Name">What it is called, to close it by.</param>
/// <param name="Middle">Its middle.</param>
/// <param name="Radius">How near one has to come.</param>
/// <param name="To">Where one comes out.</param>
/// <param name="Yaw">Which way one looks there.</param>
internal sealed record Fold(string Name, Vector3 Middle, float Radius, Vector3 To, float Yaw);
