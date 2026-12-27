namespace Markwardt.LingeringSky;

/// <summary>A part of an outfit, or of what is worn on the head, that a player gives a color of their own.</summary>
/// <param name="Name">What the part is called.</param>
/// <param name="Dye">The dye it has until the player picks another one.</param>
internal sealed record GarmentPart(string Name, Dye Dye);
