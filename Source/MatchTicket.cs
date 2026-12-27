namespace Markwardt.LingeringSky;

/// <summary>What it takes to enter a match: where its host is, who enters, and the host itself when it runs in this game.</summary>
/// <param name="Host">Where the host is reached.</param>
/// <param name="Name">The player's name.</param>
/// <param name="Look">What the player's hero looks like.</param>
/// <param name="Runner">The host, when this game runs it, or null.</param>
/// <param name="Hero">What the player's hero brings, or null for a new one.</param>
/// <param name="IsStory">Whether the story is expected there rather than a battle.</param>
/// <param name="Designs">Whether the player still has to make that hero, when the story there is under way already.</param>
internal sealed record MatchTicket(IPEndPoint Host, string Name, Appearance Look, ServerRunner? Runner, HeroRecord? Hero = null, bool IsStory = false, bool Designs = false);
