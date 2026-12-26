namespace Markwardt.ActionSim;

/// <summary>Follows the light of the story: it changes over a few seconds, or at once when the party has come to another place.</summary>
/// <param name="book">Knows the light of every moment.</param>
internal sealed class DayTrack(DayBook book)
{
    private readonly float pace = 0.9f;
    private readonly float snap = 5;
    private int? scene;

    /// <summary>The light as it is.</summary>
    public DayLight Light { get; private set; } = new();

    /// <summary>Follows the story for a moment.</summary>
    /// <param name="state">How far the story is.</param>
    /// <param name="step">The seconds since the last time.</param>
    /// <returns>The light as it is now.</returns>
    public DayLight Follow(StoryState state, float step)
    {
        DayLight wanted = book.Of(state);
        Light = scene == state.SceneStart ? Light.Toward(wanted, 1 - MathF.Exp(-step * pace), 1 - MathF.Exp(-step * snap)) : wanted.Toward(wanted, 1);
        scene = state.SceneStart;
        return Light;
    }
}
