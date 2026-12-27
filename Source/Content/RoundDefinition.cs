namespace Markwardt.LingeringSky;

/// <summary>A round of a match. Which monsters come is drawn anew every time from what the round allows.</summary>
/// <param name="Name">The name shown when it begins.</param>
/// <param name="Threat">How much each wave may hold against a single player, as the sum of what its monsters take up.</param>
/// <param name="Pool">The kinds of monster that may come. The last one is what the round is about, and comes at least once.</param>
/// <param name="Waves">How many waves come, one after another.</param>
/// <param name="Boss">The boss that comes first and alone, or null. The waves of such a round come when the boss is half beaten.</param>
internal sealed record RoundDefinition(string Name, float Threat, IReadOnlyList<EnemyKind> Pool, int Waves = 2, EnemyKind? Boss = null);
