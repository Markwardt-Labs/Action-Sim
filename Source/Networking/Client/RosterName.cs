namespace Markwardt.LingeringSky;

/// <summary>What is known of a player besides the state of the fight.</summary>
/// <param name="Name">The player's name.</param>
/// <param name="Look">What the player's hero looks like.</param>
internal readonly record struct RosterName(string Name, Appearance Look);
