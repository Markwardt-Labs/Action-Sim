namespace Markwardt.LingeringSky;

/// <summary>What a part of a body is painted with.</summary>
/// <param name="Color">The color in plain light.</param>
/// <param name="Gloss">How strong the highlight is, from zero to one.</param>
/// <param name="Glow">How much it shines in its own color, from zero to one.</param>
/// <param name="Shelter">How little it shows of the shadows other things cast on it, from zero to one. Half of it keeps the shadows a body casts on itself soft, and a face is kept clear of those of its own hair.</param>
/// <param name="Flare">How far it takes on the color of a form its wearer is in, from zero for skin and hair to one for what shines in it.</param>
internal readonly record struct Paint(Color Color, float Gloss = 0, float Glow = 0, float Shelter = 0.5f, float Flare = 0)
{
    /// <summary>Gets the same paint, darker or lighter.</summary>
    /// <param name="tone">What the color is multiplied with.</param>
    /// <returns>The paint.</returns>
    public Paint Toned(float tone)
        => this with { Color = new Color(MathF.Min(Color.R * tone, 1), MathF.Min(Color.G * tone, 1), MathF.Min(Color.B * tone, 1)) };

    /// <summary>
    /// Gets the same paint as it is painted in more or less light. Shade deepens a color instead of graying it, as in a picture
    /// painted by hand: cream goes to olive and pink to red. The shader of the bodies shades by the same rule.
    /// </summary>
    /// <param name="light">How much light falls on it: zero for the color as it is, minus one for full shade, one for a bright light.</param>
    /// <returns>The paint.</returns>
    public Paint Lit(float light)
    {
        float shade = Math.Clamp(-light, 0, 1);
        float power = light < 0 ? 1 + (1.2f * shade) : 1 / (1 + (0.9f * light));
        float scale = light < 0 ? 1 - (0.25f * shade) : 1;
        float lift = light < 0 ? 0 : 0.04f * light;
        return this with { Color = new Color(Lit(Color.R, power, scale, lift), Lit(Color.G, power, scale, lift), Lit(Color.B, power, scale, lift)) };
    }

    private float Lit(float channel, float power, float scale, float lift)
        => Math.Clamp((MathF.Pow(MathF.Max(channel, 0.004f), power) * scale) + lift, 0, 1);
}
