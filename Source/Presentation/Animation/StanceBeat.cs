namespace Markwardt.LingeringSky;

/// <summary>How a body stands at a tick of an action.</summary>
/// <param name="Tick">The tick.</param>
/// <param name="Stance">How it stands.</param>
/// <param name="IsSliding">Whether the feet stay on the ground on their way to it, as they do beneath a body that still moves along.</param>
internal readonly record struct StanceBeat(int Tick, Stance Stance, bool IsSliding = false);
