namespace Markwardt.LingeringSky;

/// <summary>Makes some of the things that stand about in a place.</summary>
internal interface IPieceMaker
{
    /// <summary>Makes a thing, with its foot at the origin and its front along its own Z. Whoever asked for it puts it in its place.</summary>
    /// <param name="fixture">What it is.</param>
    /// <returns>The thing, which is an <see cref="IStagePiece" /> when the story changes it, or null when it is not one of those made here.</returns>
    Node3D? Make(Fixture fixture);
}
