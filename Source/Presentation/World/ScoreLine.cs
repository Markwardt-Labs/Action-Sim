namespace Markwardt.LingeringSky;

/// <summary>A player as the scoreboard lists it.</summary>
/// <param name="Id">The entity.</param>
/// <param name="Name">The player's name.</param>
/// <param name="Look">What the player's hero looks like.</param>
/// <param name="State">The newest state known of the player.</param>
internal sealed record ScoreLine(int Id, string Name, Appearance Look, PlayerState State);
