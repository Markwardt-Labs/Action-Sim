namespace Markwardt.LingeringSky;

/// <summary>Something that grows in a forest, where nobody gets to.</summary>
/// <param name="Kind">What it is.</param>
/// <param name="Place">Where it stands.</param>
/// <param name="Size">How large it is, with one for the usual size of its kind.</param>
/// <param name="Seed">A number that everything left to chance about its looks comes from.</param>
/// <param name="Depth">How far behind the edge of the forest it stands, in meters.</param>
internal sealed record PlantPlan(PlantKind Kind, Vector3 Place, float Size, int Seed, float Depth);
