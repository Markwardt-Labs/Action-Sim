namespace Markwardt.LingeringSky;

/// <summary>What a look leaves behind for the one who animates it.</summary>
/// <param name="Blade">The blade in the right hand, which runs along its own Y axis, or null when the hand is empty.</param>
/// <param name="OffBlade">The blade in the left hand, or null.</param>
/// <param name="BladeLength">How far the point is from the hand.</param>
/// <param name="Edge">The color the blades leave in the air.</param>
/// <param name="Halo">A part that turns slowly by itself, or null.</param>
/// <param name="Face">The picture of the face, or null for a body without one.</param>
/// <param name="Blink">The picture of the face with the eyes shut, or null.</param>
internal sealed record PuppetGear(Node3D? Blade, Node3D? OffBlade, float BladeLength, Color Edge, Node3D? Halo = null, Texture2D? Face = null, Texture2D? Blink = null)
{
    private readonly Transform3D rest = Blade?.Transform ?? Transform3D.Identity;

    /// <summary>How far from the hand the streak of a blade begins.</summary>
    public float BladeFoot { get; init; } = 0.25f;

    /// <summary>How far what the right hand holds reaches below it.</summary>
    public float Butt { get; init; }

    /// <summary>Pushes what the right hand holds through it.</summary>
    /// <param name="far">How far toward its point, or back when negative.</param>
    /// <param name="isTurned">Whether it is held the other way around, with the point on the side of the little finger.</param>
    public void Slide(float far, bool isTurned = false)
    {
        if (Blade is { } blade)
        {
            blade.Transform = rest * new Transform3D(isTurned ? new Basis(Vector3.Right, MathF.PI) : Basis.Identity, new Vector3(0, far, 0));
        }
    }
}
