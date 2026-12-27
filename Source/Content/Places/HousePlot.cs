namespace Markwardt.LingeringSky;

/// <summary>A house as it is drawn on the map of the town.</summary>
/// <param name="Middle">Its middle.</param>
/// <param name="Yaw">Which way it is turned. The ridge runs along its own X.</param>
/// <param name="Half">Half its length and half its depth.</param>
/// <param name="Roof">Which of the seven tints its roof has.</param>
/// <param name="Front">Which of its long sides has the door: one for its own positive Z, minus one for the other.</param>
/// <param name="Use">What it is for.</param>
/// <param name="Annex">A lean-to built onto it, in its own X and Z, or null.</param>
internal sealed record HousePlot(Vector2 Middle, float Yaw, Vector2 Half, int Roof, int Front, HouseUse Use, Rect2? Annex);
