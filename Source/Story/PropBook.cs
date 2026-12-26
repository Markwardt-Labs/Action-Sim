namespace Markwardt.ActionSim;

/// <summary>What the kinds of props are to the hands and feet of a hero. The host and the players' own machines both go by it.</summary>
internal sealed class PropBook
{
    private readonly PropDefinition other = new(1.7f);
    private readonly Dictionary<PropKind, PropDefinition> props = new()
    {
        [PropKind.Reeds] = new(2, 0.75f, 1.9f, true),
        [PropKind.Peg] = new(1.6f, 0.4f, 0.5f, Stages: 3),
        [PropKind.Float] = new(2, 0.4f, 2.1f, true),
        [PropKind.Punt] = new(3.4f),
        [PropKind.Lantern] = new(1.9f),
        [PropKind.MusicBox] = new(2),
        [PropKind.Passage] = new(2.4f),
        [PropKind.Glint] = new(1.6f),
        [PropKind.Core] = new(2.4f),
        [PropKind.Paint] = new(2.2f),
        [PropKind.ToolBag] = new(2.4f),
        [PropKind.Door] = new(1.9f),
        [PropKind.Slate] = new(1.8f)
    };

    /// <summary>Gets what a kind of prop is.</summary>
    /// <param name="kind">The kind.</param>
    /// <returns>Its definition.</returns>
    public PropDefinition this[PropKind kind] => props.GetValueOrDefault(kind, other);

    /// <summary>Tells how a prop stands in the way and offers itself to a blow.</summary>
    /// <param name="id">The entity.</param>
    /// <param name="state">The prop.</param>
    /// <returns>Its body, or null when it has none.</returns>
    public BodyInfo? BodyOf(int id, PropState state)
        => state.Shown && state.Health > 0 && this[state.Kind] is { Radius: > 0 } prop ? new BodyInfo(id, BodyKind.Prop, state.Position, prop.Radius, prop.Height, true, prop.IsSolid, default, state.Position.Y) : null;
}
