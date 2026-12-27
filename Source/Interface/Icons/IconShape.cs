namespace Markwardt.LingeringSky;

/// <summary>A shape on an icon, which reaches from minus one to one both across and down.</summary>
/// <param name="Depth">Gets how deep inside the shape a place is, less than zero outside of it.</param>
/// <param name="Reach">A box around the whole shape.</param>
internal sealed record IconShape(Func<Vector2, float> Depth, Rect2 Reach)
{
    /// <summary>Joins two shapes.</summary>
    /// <param name="other">The other one.</param>
    /// <returns>Whatever is in either.</returns>
    public IconShape Or(IconShape other)
        => new(place => MathF.Max(Depth(place), other.Depth(place)), Reach.Merge(other.Reach));

    /// <summary>Takes a shape out of this one.</summary>
    /// <param name="other">The other one.</param>
    /// <returns>What is left.</returns>
    public IconShape Cut(IconShape other)
        => new(place => MathF.Min(Depth(place), -other.Depth(place)), Reach);

    /// <summary>Keeps to what lies within another shape.</summary>
    /// <param name="other">The other one.</param>
    /// <returns>Whatever is in both.</returns>
    public IconShape Within(IconShape other)
        => new(place => MathF.Min(Depth(place), other.Depth(place)), Reach);

    /// <summary>Makes the shape larger all around, or smaller.</summary>
    /// <param name="by">How far its edge moves out.</param>
    /// <returns>The shape.</returns>
    public IconShape Grow(float by)
        => new(place => Depth(place) + by, Reach.Grow(MathF.Max(by, 0)));
}
