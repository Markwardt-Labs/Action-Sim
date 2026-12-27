namespace Markwardt.LingeringSky;

/// <summary>Everything about the picture that costs the graphics card something, and can be had cheaper or finer.</summary>
internal sealed record GraphicsLevels
{
    /// <summary>How large the world is drawn, in percent of the window. Above a hundred it is drawn larger and shrunk, which smooths everything.</summary>
    public required int RenderScale { get; init; }

    /// <summary>How edges are smoothed.</summary>
    public required Smoothing Smoothing { get; init; }

    /// <summary>How sharp the shadows are and how far they reach.</summary>
    public required Detail Shadows { get; init; }

    /// <summary>The shade where things meet.</summary>
    public required ContactShading Contact { get; init; }

    /// <summary>How far grass and fine shapes are seen, and how much drifts in the air.</summary>
    public required Detail Scenery { get; init; }

    /// <summary>Whether shadows of clouds pass, wind runs over the grass and the sun glitters on water.</summary>
    public required bool HasWeather { get; init; }

    /// <summary>Whether what shines glows.</summary>
    public required bool HasBloom { get; init; }

    /// <summary>How many samples keep slanting surfaces sharp: 2, 4, 8 or 16.</summary>
    public required int Filtering { get; init; }

    /// <summary>Whether what lies behind a talk is softened.</summary>
    public required bool HasSoftFocus { get; init; }
}
