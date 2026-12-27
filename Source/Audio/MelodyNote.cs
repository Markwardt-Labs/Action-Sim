namespace Markwardt.LingeringSky;

/// <summary>One note of a tune.</summary>
/// <param name="Beat">When it begins, in beats from the beginning of the tune.</param>
/// <param name="Step">Which step of the scale it is, the first being one.</param>
/// <param name="Shift">How many half steps it is raised or lowered.</param>
/// <param name="Length">How many beats it lasts.</param>
internal readonly record struct MelodyNote(float Beat, int Step, int Shift, float Length);
