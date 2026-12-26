namespace Markwardt.ActionSim;

/// <summary>A match found on the local network.</summary>
/// <param name="Address">Where its host is reached.</param>
/// <param name="Name">Its name.</param>
/// <param name="Players">How many players are in it.</param>
/// <param name="Capacity">How many players it holds.</param>
/// <param name="Round">The round being played, or zero in the lobby.</param>
/// <param name="IsCompatible">Whether its host runs the same version of the game.</param>
/// <param name="Beat">The part of the story it tells, or null for a match.</param>
internal sealed record FoundGame(IPEndPoint Address, string Name, int Players, int Capacity, int Round, bool IsCompatible, StoryBeat? Beat = null);
