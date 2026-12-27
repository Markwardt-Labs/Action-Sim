namespace Markwardt.LingeringSky;

/// <summary>What the camera shows of a drama from one cut to the next. It always moves a little, and comes to rest the longer it lasts.</summary>
/// <param name="Line">The line it cuts in at.</param>
/// <param name="After">The seconds after that line has begun.</param>
/// <param name="Framing">What it is measured from.</param>
internal sealed record Take(int Line, float After, Framing Framing)
{
    /// <summary>Whom it is about.</summary>
    public Actor Subject { get; init; }

    /// <summary>The one whose shoulder it looks over, or the other one of a pair.</summary>
    public Actor Other { get; init; }

    /// <summary>From where it looks at them, in degrees to the right of the way ahead: from ahead at zero. Over a shoulder only its sign counts, right when it is not less than zero.</summary>
    public float Around { get; init; }

    /// <summary>How far away it is, in meters. Over a shoulder, how far behind it.</summary>
    public float Distance { get; init; } = 2;

    /// <summary>How far above their heads it is.</summary>
    public float Rise { get; init; }

    /// <summary>How wide it sees, in degrees from top to bottom.</summary>
    public float Angle { get; init; } = 34;

    /// <summary>How far right of the middle they are shown, as a share of the width of the picture, which leaves room for what they say.</summary>
    public float Aside { get; init; }

    /// <summary>How much nearer it comes in the end, as a share of the distance.</summary>
    public float Push { get; init; } = 0.12f;

    /// <summary>How far it goes around them in the end, in degrees to the right.</summary>
    public float Swing { get; init; }

    /// <summary>The seconds in which a take of the stage goes from its first place to its last. Any other has gone half of its way by then.</summary>
    public float Span { get; init; } = 6;

    /// <summary>Where a take of the stage begins and what it looks at, right, up and ahead of the middle.</summary>
    public (Vector3 Eye, Vector3 Look) From { get; init; }

    /// <summary>Where it ends and what it looks at then.</summary>
    public (Vector3 Eye, Vector3 Look) To { get; init; }
}
