namespace Markwardt.LingeringSky;

/// <summary>A broad lock of combed hair, which lies side by side with others and runs out into a point.</summary>
/// <param name="Turn">Where around the head its point is.</param>
/// <param name="Low">How high its point is, where zero is the chin and less than zero below it.</param>
/// <param name="Split">How high the gap between it and the locks beside it reaches.</param>
/// <param name="Lean">How far around the head it has come on its way from the parting to its point.</param>
/// <param name="Lift">How far it stands off, beyond the hair beside it.</param>
/// <param name="Flick">How far its point bends away from the head, less than zero for toward it.</param>
internal readonly record struct Tress(float Turn, float Low, float Split, float Lean = 0, float Lift = 0, float Flick = 0);
