namespace Markwardt.LingeringSky;

/// <summary>Works out how the mist opens at the end of the rails once the camera is on it, so that everybody sees where they stop.</summary>
/// <param name="rails">The course of the rails, as X and Z.</param>
internal sealed class Clearing(IReadOnlyList<Vector2> rails)
{
    private readonly ShotCourse course = new ShotBook()[ShotId.Leaving];
    private readonly float seconds = 3.6f;
    private readonly float reach = 185;

    /// <summary>Tells where and how far the mist has opened.</summary>
    /// <param name="story">How far the story is.</param>
    /// <param name="tick">The tick that is shown, with its fraction.</param>
    /// <returns>The place as X and Z, how many meters around it are to be seen in the end, and how far that has come, from nothing at zero to one.</returns>
    public Vector4 At(StoryState story, float tick)
    {
        float share = story.Shot switch
        {
            ShotId.Leaving => Math.Clamp((tick - story.ShotStart - course.Reveal) * SimTime.Delta / seconds, 0, 1),
            ShotId.RailsEnd or ShotId.ThinAir or ShotId.Away => 1,
            _ => 0
        };
        Vector2 end = rails.Count == 0 ? Vector2.Zero : rails[^1];
        return new Vector4(end.X, end.Y, reach, share * share * (3 - (2 * share)));
    }
}
