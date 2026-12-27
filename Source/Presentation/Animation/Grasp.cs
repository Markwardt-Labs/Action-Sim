namespace Markwardt.LingeringSky;

/// <summary>How a long thing is held at one moment, seen from the chest: it leads, and the arms reach for it.</summary>
/// <param name="Grip">Where the right hand holds it, seen from the middle of the chest.</param>
/// <param name="Way">Where its point is, seen from the right hand.</param>
/// <param name="Face">Where the knuckles of the right hand point, which is the side it strikes with.</param>
/// <param name="Apart">How far toward its point the left hand holds it, or toward its butt when negative.</param>
/// <param name="Both">How much the left hand holds it as well: at zero it is free, at one it holds on.</param>
/// <param name="Slide">How far it is pushed through the hands toward its point, or drawn back when negative.</param>
/// <param name="Follow">How far the hands go along when the chest turns. Which way the thing points follows less than that, so that a thrust stays level on a body that bends.</param>
/// <param name="Around">How far it goes along all the way with a body that spins, whose chest shows its back for a moment: not at all at zero, wholly at one.</param>
internal readonly record struct Grasp(Vector3 Grip, Vector3 Way, Vector3 Face, float Apart = 0.4f, float Both = 1, float Slide = 0, float Follow = 0.5f, float Around = 0)
{
    /// <summary>Gets a hold between this one and another.</summary>
    /// <param name="other">The other one.</param>
    /// <param name="share">How far to go: nothing at zero, all the way at one.</param>
    /// <returns>The hold.</returns>
    public Grasp Toward(Grasp other, float share)
        => new(Grip.Lerp(other.Grip, share), Way.Normalized().Lerp(other.Way.Normalized(), share), Face.Normalized().Lerp(other.Face.Normalized(), share), Mathf.Lerp(Apart, other.Apart, share), Mathf.Lerp(Both, other.Both, share), Mathf.Lerp(Slide, other.Slide, share), Mathf.Lerp(Follow, other.Follow, share), Mathf.Lerp(Around, other.Around, share));
}
