namespace Markwardt.LingeringSky;

/// <summary>An outfit a player can pick.</summary>
/// <param name="Name">What it is called.</param>
/// <param name="Fashion">Which body it is made for. It is cut to fit either.</param>
/// <param name="Parts">The parts a player gives colors to. The first one is the color the player is known by.</param>
/// <param name="Accent">The number of the part that lights up when the hero takes a form.</param>
/// <param name="Cut">Cuts the outfit onto a body.</param>
internal sealed record OutfitStyle(string Name, Fashion Fashion, IReadOnlyList<GarmentPart> Parts, int Accent, Action<Tailor> Cut)
{
    /// <summary>Whether players are offered it, rather than it being kept for people of the story.</summary>
    public bool IsOffered { get; init; } = true;

    /// <summary>Whether a hero can begin a journey in it. The others are come by later.</summary>
    public bool IsBasic { get; init; }
}
