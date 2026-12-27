namespace Markwardt.LingeringSky;

/// <summary>What a part of a place is painted with.</summary>
/// <param name="Coating">The picture that covers it.</param>
/// <param name="Tint">Its color in plain light.</param>
/// <param name="Trait">How strongly it shines once the lamps are lit, or with a minus how far the wind moves it, in meters.</param>
/// <param name="Light">How much light is painted on all of it, from minus one for full shade to one.</param>
/// <param name="IsTurned">Whether the picture lies on its side.</param>
internal readonly record struct Brush(Coating Coating, Color Tint, float Trait = 0, float Light = 0, bool IsTurned = false)
{
    /// <summary>Whether its picture runs along the longest side of whatever it covers.</summary>
    public bool IsGrained => Coating is Coating.Wood or Coating.Bark or Coating.Thatch;

    /// <summary>Gets the same brush with more or less light.</summary>
    /// <param name="light">How much more.</param>
    /// <returns>The brush.</returns>
    public Brush Lit(float light)
        => this with { Light = Light + light };

    /// <summary>Gets the same brush in a color that strays from its own, as one stone or board does from the next.</summary>
    /// <param name="random">What chance is taken from.</param>
    /// <param name="spread">How far it strays.</param>
    /// <returns>The brush.</returns>
    public Brush Varied(Random random, float spread = 0.1f)
    {
        float tone = 1 + ((random.NextSingle() - 0.5f) * 2 * spread);
        float warmth = (random.NextSingle() - 0.5f) * spread;
        return this with { Tint = new Color(Math.Clamp(Tint.R * (tone + warmth), 0, 1), Math.Clamp(Tint.G * tone, 0, 1), Math.Clamp(Tint.B * (tone - warmth), 0, 1)) };
    }
}
