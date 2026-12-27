namespace Markwardt.LingeringSky;

/// <summary>One thing painted onto a sheet.</summary>
/// <param name="Anchor">Where around the surface distances across are counted from.</param>
/// <param name="Across">From where to where across it reaches at most.</param>
/// <param name="Along">From where to where along it reaches at most.</param>
/// <param name="Measure">Gets how deep inside it a place is, or how much light falls there.</param>
/// <param name="Paint">The paint, or null for light and shade.</param>
/// <param name="Soft">How soft its edge is, in meters.</param>
internal readonly record struct Mark(float Anchor, (float From, float To) Across, (float From, float To) Along, Func<float, float, float, float> Measure, Paint? Paint, float Soft);
