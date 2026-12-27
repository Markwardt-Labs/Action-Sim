namespace Markwardt.LingeringSky;

/// <summary>How the game sits on the screen.</summary>
internal enum ScreenMode
{
    /// <summary>In a window of its own.</summary>
    Windowed,

    /// <summary>Over the whole screen, so that other windows can still come in front quickly.</summary>
    Borderless,

    /// <summary>With the screen to itself.</summary>
    Exclusive
}
