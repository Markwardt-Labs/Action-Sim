namespace Markwardt.LingeringSky;

/// <summary>A window of a room, which is seen in the same place from outside.</summary>
/// <param name="Side">Which wall: zero for the front, one for the right, two for the back, three for the left.</param>
/// <param name="X">How far its middle is to the right of the middle of the wall, seen from inside.</param>
/// <param name="Y">How far its middle is above the floor.</param>
/// <param name="Wide">How wide its glass is.</param>
/// <param name="Tall">How tall its glass is.</param>
internal sealed record Opening(int Side, float X, float Y, float Wide = 0.8f, float Tall = 1)
{
    /// <summary>Whether the home has it among what is set into its walls already, so that nobody has to put it there from outside.</summary>
    public bool IsSet { get; init; }

    /// <summary>Whether it is a hole in the wall, through which one sees what is really there.</summary>
    public bool IsBare { get; init; }

    /// <summary>How much of the wall it takes up with its frame, seen from inside.</summary>
    public Rect2 Room => new Rect2(X - (Wide * 0.5f), Y - (Tall * 0.5f), Wide, Tall).Grow(0.14f);
}
