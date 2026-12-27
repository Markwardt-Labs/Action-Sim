namespace Markwardt.LingeringSky;

/// <summary>How a humanoid monster holds a weapon that takes both hands in everything that is not an attack.</summary>
/// <param name="Length">How far its point is from the right hand.</param>
/// <param name="Girth">How thick it is at its point, which keeps it that far off the ground.</param>
/// <param name="Stand">Standing.</param>
/// <param name="Walk">Walking and running.</param>
/// <param name="Struck">Struck by a blow.</param>
/// <param name="Ward">Turning a blow aside.</param>
internal sealed record FoeHold(float Length, float Girth, Grasp Stand, Grasp Walk, Grasp Struck, Grasp Ward);
