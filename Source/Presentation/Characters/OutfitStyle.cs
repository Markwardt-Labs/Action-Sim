namespace Markwardt.ActionSim;

/// <summary>An outfit a player can pick.</summary>
/// <param name="Name">What it is called.</param>
/// <param name="Parts">The parts a player gives colors to. The first one is the color the player is known by.</param>
/// <param name="Accent">The number of the part that lights up when the hero takes a form.</param>
/// <param name="Cut">Cuts the outfit onto a body.</param>
internal sealed record OutfitStyle(string Name, IReadOnlyList<GarmentPart> Parts, int Accent, Action<Tailor> Cut)
{
    /// <summary>Whether players are offered it, rather than it being kept for people of the story.</summary>
    public bool IsOffered { get; init; } = true;
}
