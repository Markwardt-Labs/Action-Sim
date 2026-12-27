namespace Markwardt.LingeringSky;

/// <summary>The body of a thing in the story that is used, carried, struck or watched. The view of the world puts it in its place and turns it.</summary>
internal abstract partial class PropView : Node3D
{
    /// <summary>Shows it as it is now.</summary>
    /// <param name="state">What the network says about it.</param>
    /// <param name="story">How far the story is.</param>
    /// <param name="tick">The tick that is shown, with its fraction.</param>
    /// <param name="step">The seconds since it was last shown.</param>
    public abstract void Show(PropState state, StoryState story, float tick, float step);
}
