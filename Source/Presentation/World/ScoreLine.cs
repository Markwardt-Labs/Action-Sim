namespace Markwardt.ActionSim;

/// <summary>A player as the scoreboard lists it.</summary>
/// <param name="Id">The entity.</param>
/// <param name="Name">The player's name.</param>
/// <param name="Style">Which colors the player wears.</param>
/// <param name="State">The newest state known of the player.</param>
internal sealed record ScoreLine(int Id, string Name, int Style, PlayerState State);
