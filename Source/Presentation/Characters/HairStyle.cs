namespace Markwardt.LingeringSky;

/// <summary>A way to wear the hair that a player can pick, with or without a hat or a helmet on it.</summary>
/// <param name="Name">What it is called.</param>
/// <param name="Fashion">Which body it is made for. It sits on the head of either.</param>
/// <param name="Parts">The parts of what is worn on the head that a player gives colors to; none for hair alone.</param>
/// <param name="Cut">Builds the hair, and what is worn on it, onto a head.</param>
internal sealed record HairStyle(string Name, Fashion Fashion, IReadOnlyList<GarmentPart> Parts, Action<Hairdresser> Cut)
{
    /// <summary>Whether players are offered it, rather than it being kept for people of the story.</summary>
    public bool IsOffered { get; init; } = true;

    /// <summary>The name of the outfit it comes with, or null for hair and simple headwear that a hero can begin a journey with.</summary>
    public string? Outfit { get; init; }
}
