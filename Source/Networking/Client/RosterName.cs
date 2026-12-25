namespace Markwardt.ActionSim;

/// <summary>What is known of a player besides the state of the fight.</summary>
/// <param name="Name">The player's name.</param>
/// <param name="Style">Which colors the player wears.</param>
internal readonly record struct RosterName(string Name, int Style);
