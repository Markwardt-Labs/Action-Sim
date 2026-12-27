namespace Markwardt.LingeringSky;

/// <summary>What a picture shows at one place.</summary>
/// <param name="Red">What the red of whatever is painted with it is multiplied with, where a half leaves it as it is.</param>
/// <param name="Green">The same for its green.</param>
/// <param name="Blue">The same for its blue.</param>
/// <param name="Light">How much light falls on it: zero for none beyond that of the surface, minus one for full shade, one for a bright light.</param>
internal readonly record struct Touch(float Red, float Green, float Blue, float Light)
{
    /// <summary>A place that is warmer or colder and lighter or darker than the rest.</summary>
    /// <param name="warmth">How much warmer, from minus one to one.</param>
    /// <param name="light">How much lighter.</param>
    /// <param name="tone">What the whole color is multiplied with.</param>
    /// <returns>The place.</returns>
    public static Touch Of(float warmth, float light, float tone = 1)
        => new(0.5f * tone * (1 + (0.16f * warmth)), 0.5f * tone * (1 + (0.02f * warmth)), 0.5f * tone * (1 - (0.2f * warmth)), light);

    /// <summary>A place in a color of its own, for a picture that brings its colors with it and is laid on white.</summary>
    /// <param name="color">The color.</param>
    /// <param name="light">How much light falls on it.</param>
    /// <returns>The place.</returns>
    public static Touch In(Color color, float light)
        => new(color.R * 0.5f, color.G * 0.5f, color.B * 0.5f, light);

    /// <summary>Goes over to another touch.</summary>
    /// <param name="other">The other one.</param>
    /// <param name="share">How much of it there is, from zero to one.</param>
    /// <returns>Both together.</returns>
    public Touch Mix(Touch other, float share)
        => new(Mathf.Lerp(Red, other.Red, share), Mathf.Lerp(Green, other.Green, share), Mathf.Lerp(Blue, other.Blue, share), Mathf.Lerp(Light, other.Light, share));
}
