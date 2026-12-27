namespace Markwardt.LingeringSky;

/// <summary>A plant that stands many times over, in three versions: for near the eye, for further away, and as a picture for far off.</summary>
/// <param name="Kind">What it is.</param>
/// <param name="Number">Its number, which is also the place of its picture among those of all of them.</param>
/// <param name="Leaves">Its leaves as they are seen from nearby.</param>
/// <param name="Wood">Its wood as it is seen from nearby, and whatever else is solid.</param>
/// <param name="Middle">All of it as it is seen from further away.</param>
/// <param name="Half">Half the width and height of its picture, in meters.</param>
internal sealed record PlantModel(PlantKind Kind, int Number, Facets Leaves, Facets Wood, Facets Middle, float Half);
