namespace Markwardt.LingeringSky;

/// <summary>A tree.</summary>
/// <param name="Place">Where it stands.</param>
/// <param name="Crown">The radius of its crown.</param>
/// <param name="Tint">Which of five tints it has: orange, ocher, green, amber or gold.</param>
/// <param name="Seed">A number that everything left to chance about its looks comes from.</param>
internal sealed record TreePlan(Vector3 Place, float Crown, int Tint, int Seed)
{
    /// <summary>How far it leans, in radians, once it has come loose from the ground.</summary>
    public Vector2 Lean { get; init; }

    /// <summary>Whether it is only seen.</summary>
    public bool IsDistant { get; init; }

    /// <summary>Its height.</summary>
    public float Height => 2.2f + (Crown * 1.55f);

    /// <summary>Gets everything about it that stands in the way.</summary>
    /// <returns>The solids.</returns>
    public IEnumerable<Solid> Solids()
        => IsDistant ? [] : [new Solid { Middle = new Vector2(Place.X, Place.Z), Half = new Vector2(0.16f + (Crown * 0.05f), 0), IsRound = true, Bottom = Place.Y - 1, Top = Place.Y + 2.2f, Surface = Surface.Wood, IsLow = true }];
}
