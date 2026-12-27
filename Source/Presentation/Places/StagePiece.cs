namespace Markwardt.LingeringSky;

/// <summary>A piece of scenery that changes with the story, such as the mill, whose sails stop.</summary>
internal interface IStagePiece
{
    /// <summary>Shows it as it is now.</summary>
    /// <param name="state">How far the story is.</param>
    /// <param name="tick">The tick that is shown, with its fraction.</param>
    void Show(StoryState state, float tick);
}
