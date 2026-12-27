namespace Markwardt.LingeringSky;

/// <summary>A sound that belongs to a moment of what a monster does.</summary>
/// <param name="Action">What it does.</param>
/// <param name="Attack">The name of the attack it does it with, or null for whatever attack there is.</param>
/// <param name="Tick">How many ticks after the action began it is heard.</param>
/// <param name="Sound">The sound.</param>
/// <param name="Volume">Its loudness in decibels.</param>
/// <param name="Pitch">How much higher or lower than usual it sounds.</param>
internal sealed record FoeCue(EnemyAction Action, string? Attack, int Tick, SoundKind Sound, float Volume = 0, float Pitch = 1);
