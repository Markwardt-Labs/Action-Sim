namespace Markwardt.LingeringSky;

/// <summary>The levels of graphics that can be picked as a whole.</summary>
internal sealed class PictureBook
{
    /// <summary>The levels, from the cheapest to the finest.</summary>
    public IReadOnlyDictionary<Detail, GraphicsLevels> All { get; } = new Dictionary<Detail, GraphicsLevels>
    {
        [Detail.Low] = new() { RenderScale = 75, Smoothing = Smoothing.Smaa, Shadows = Detail.Low, Contact = ContactShading.Off, Scenery = Detail.Low, HasWeather = false, HasBloom = true, Filtering = 4, HasSoftFocus = false },
        [Detail.Medium] = new() { RenderScale = 100, Smoothing = Smoothing.Msaa2, Shadows = Detail.Medium, Contact = ContactShading.Standard, Scenery = Detail.Medium, HasWeather = true, HasBloom = true, Filtering = 8, HasSoftFocus = false },
        [Detail.High] = new() { RenderScale = 100, Smoothing = Smoothing.Msaa4, Shadows = Detail.High, Contact = ContactShading.Standard, Scenery = Detail.High, HasWeather = true, HasBloom = true, Filtering = 16, HasSoftFocus = true },
        [Detail.Ultra] = new() { RenderScale = 150, Smoothing = Smoothing.Msaa4, Shadows = Detail.Ultra, Contact = ContactShading.Fine, Scenery = Detail.Ultra, HasWeather = true, HasBloom = true, Filtering = 16, HasSoftFocus = true }
    };

    /// <summary>Finds which of the levels these are.</summary>
    /// <param name="levels">The levels.</param>
    /// <returns>Their name, or null when they were mixed by hand.</returns>
    public Detail? Name(GraphicsLevels levels)
        => All.Where(preset => preset.Value == levels).Select(preset => (Detail?)preset.Key).FirstOrDefault();
}
