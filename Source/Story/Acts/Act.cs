namespace Markwardt.LingeringSky;

/// <summary>A stretch of the story, as scripts for the parts in it.</summary>
/// <param name="stage">What the scripts set scenes with.</param>
internal abstract class Act(Stage stage)
{
    /// <summary>What the scripts set scenes with.</summary>
    protected Stage Stage => stage;

    /// <summary>Plays a part.</summary>
    /// <param name="beat">Which part.</param>
    /// <param name="mark">The place in it to begin at, which is past zero when the party has fallen further on.</param>
    /// <returns>Its script, or null when the part is not in this stretch.</returns>
    public abstract IEnumerable<Cue>? Play(StoryBeat beat, int mark);
}
