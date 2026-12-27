namespace Markwardt.LingeringSky;

/// <summary>How a talk of the whole party is played: where everybody stands, what they do at which moment of which line, and what the camera shows of it.</summary>
/// <param name="Talk">What is said.</param>
/// <param name="Beat">The part of the story it belongs to.</param>
/// <param name="At">The middle of the stage, on its floor.</param>
/// <param name="Yaw">The way ahead there.</param>
internal sealed record Drama(TalkId Talk, StoryBeat Beat, Vector3 At, float Yaw)
{
    /// <summary>Where the heroes are when it begins, the one who has been in the party longest first.</summary>
    public required IReadOnlyList<Footmark> Heroes { get; init; }

    /// <summary>Where the people of the story are who have a part in it. Whoever is not named stays as they are.</summary>
    public required IReadOnlyList<Entrance> Cast { get; init; }

    /// <summary>What happens on the way.</summary>
    public IReadOnlyList<Blocking> Blocking { get; init; } = [];

    /// <summary>What the camera shows, in the order it does.</summary>
    public required IReadOnlyList<Take> Takes { get; init; }

    /// <summary>Whether another scene follows at once, so that the picture cuts instead of going dark.</summary>
    public bool IsLedOn { get; init; }

    /// <summary>Whether the heroes have their weapons in hand, who otherwise keep them out of the picture.</summary>
    public bool IsArmed { get; init; }

    /// <summary>Finds a place on the stage.</summary>
    /// <param name="place">How far it is to the right, up and ahead of the middle.</param>
    /// <returns>The place in the world.</returns>
    public Vector3 Place(Vector3 place)
        => At + (Heading.Right(Yaw) * place.X) + (Vector3.Up * place.Y) + (Heading.Forward(Yaw) * place.Z);

    /// <summary>Finds a mark.</summary>
    /// <param name="mark">The mark.</param>
    /// <returns>The place in the world.</returns>
    public Vector3 Place(Footmark mark)
        => Place(new Vector3(mark.X, mark.Y, mark.Z));

    /// <summary>Finds the way somebody looks.</summary>
    /// <param name="turn">The degrees to the right of the way ahead.</param>
    /// <returns>The yaw.</returns>
    public float Facing(float turn)
        => Heading.Wrap(Yaw - Mathf.DegToRad(turn));

    /// <summary>Finds where a hero stands at first. Where no mark is left, it is beside the last one.</summary>
    /// <param name="hero">Which hero, counted from zero.</param>
    /// <returns>The mark.</returns>
    public Footmark MarkOf(int hero)
        => hero < Heroes.Count ? Heroes[hero] : Heroes[^1] with { X = Heroes[^1].X + (0.9f * (hero - Heroes.Count + 1)) };

    /// <summary>Finds what the camera shows at one moment.</summary>
    /// <param name="line">The line.</param>
    /// <param name="seconds">The seconds since it has begun.</param>
    /// <returns>The place of the take in the list of them.</returns>
    public int TakeAt(int line, float seconds)
    {
        int found = 0;

        for (int index = 0; index < Takes.Count; index++)
        {
            found = Takes[index].Line < line || (Takes[index].Line == line && Takes[index].After <= seconds) ? index : found;
        }

        return found;
    }

    /// <summary>Finds what a hero does at one moment, which everybody's own game works out.</summary>
    /// <param name="hero">Which hero, counted from zero.</param>
    /// <param name="line">The line.</param>
    /// <param name="seconds">The seconds since it has begun.</param>
    /// <returns>What it does, and whom it looks at when that is not whoever speaks.</returns>
    public (FolkGesture Gesture, Actor? Look) PartOf(int hero, int line, float seconds)
    {
        FolkGesture gesture = FolkGesture.Stand;
        Actor? look = null;

        foreach (Blocking blocking in Blocking.Where(blocking => blocking.Who == new Actor(null, hero) && (blocking.Line < line || (blocking.Line == line && blocking.After <= seconds))))
        {
            bool isNow = blocking.Line == line;
            gesture = blocking.Gesture is { } made && (isNow || blocking.Lasts) ? made : gesture;
            look = isNow ? blocking.Look ?? look : look;
        }

        return (gesture, look);
    }
}
