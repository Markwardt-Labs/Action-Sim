namespace Markwardt.LingeringSky;

/// <summary>Projectiles an action lets fly at one of its ticks.</summary>
/// <param name="Tick">The tick, counted from the start of the action.</param>
/// <param name="Kind">What flies.</param>
/// <param name="Count">How many.</param>
/// <param name="Spread">The angle between neighbors in radians.</param>
internal sealed record ShotDefinition(int Tick, ProjectileKind Kind, int Count = 1, float Spread = 0);
