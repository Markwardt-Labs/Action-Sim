namespace Markwardt.LingeringSky;

/// <summary>Something somebody does at one moment of a drama.</summary>
/// <param name="Line">The line of the talk it belongs to. The one after the last is whatever is answered to a choice.</param>
/// <param name="After">The seconds after the line has begun.</param>
/// <param name="Who">Who does it.</param>
internal sealed record Blocking(int Line, float After, Actor Who)
{
    /// <summary>The places they walk to, one after the other. The last one says which way they look once they are there.</summary>
    public IReadOnlyList<Footmark> Way { get; init; } = [];

    /// <summary>How fast they walk, in meters a second.</summary>
    public float Speed { get; init; } = 1.5f;

    /// <summary>Which way they turn, in degrees to the right of the way ahead, or null when they stay turned as they are.</summary>
    public float? Turn { get; init; }

    /// <summary>Whom they turn to, or null for nobody.</summary>
    public Actor? Toward { get; init; }

    /// <summary>What they do until the line is over, or null for what they do anyway.</summary>
    public FolkGesture? Gesture { get; init; }

    /// <summary>Whether they go on with that for the rest of the drama.</summary>
    public bool Lasts { get; init; }

    /// <summary>Whom they look at until the line is over, or null for whoever speaks.</summary>
    public Actor? Look { get; init; }

    /// <summary>What they hold in both arms from then on, or null for no change.</summary>
    public PropKind? Holds { get; init; }

    /// <summary>What is to be heard from where they are, or null for nothing.</summary>
    public SoundKind? Sound { get; init; }
}
