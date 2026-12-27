namespace Markwardt.LingeringSky;

/// <summary>What a hero does while somebody speaks, besides standing there.</summary>
/// <param name="Look">The place it looks at, in the world, or null for straight ahead.</param>
/// <param name="Gesture">What it does with its hands and its head.</param>
/// <param name="IsUnarmed">Whether its weapon is out of the picture.</param>
internal readonly record struct HeroPart(Vector3? Look, FolkGesture Gesture, bool IsUnarmed);
