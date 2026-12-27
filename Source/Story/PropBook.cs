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
        [PropKind.Slate] = new(1.8f),
        [PropKind.Knife] = new(1.9f) { Tool = WeaponId.Knife },
        [PropKind.Pole] = new(1.9f) { Tool = WeaponId.Pole },
        [PropKind.Mallet] = new(1.9f) { Tool = WeaponId.Mallet }
    };

    /// <summary>The stage of a tool that stands on a barrel and is offered. At any later one the barrel is still there.</summary>
    public int Offered { get; } = 1;

    /// <summary>The stage of a tool that somebody took off its barrel.</summary>
    public int Taken { get; } = 2;

    /// <summary>The stage of a tool that was left standing on its barrel.</summary>
    public int Left { get; } = 3;

    /// <summary>How wide the barrel under a tool is.</summary>
    public float BarrelRadius { get; } = 0.4f;

    /// <summary>How tall the barrel under a tool is.</summary>
    public float BarrelHeight { get; } = 0.95f;

    /// <summary>Gets what a kind of prop is.</summary>
    /// <param name="kind">The kind.</param>
    /// <returns>Its definition.</returns>
    public PropDefinition this[PropKind kind] => props.GetValueOrDefault(kind, other);

    /// <summary>Tells whether a prop is a tool on a barrel that heroes are to choose from.</summary>
    /// <param name="state">The prop.</param>
    /// <returns>Whether it is.</returns>
    public bool IsOffered(PropState state)
        => state.Shown && state.Stage == Offered && this[state.Kind].Tool != WeaponId.Bare;

    /// <summary>Tells how a prop stands in the way and offers itself to a blow.</summary>
    /// <param name="id">The entity.</param>
    /// <param name="state">The prop.</param>
    /// <returns>Its body, or null when it has none.</returns>
    public BodyInfo? BodyOf(int id, PropState state)
        => (state, this[state.Kind]) switch
        {
            ({ Shown: false }, _) => null,
            ({ Health: > 0 }, { Radius: > 0 } prop) => new BodyInfo(id, BodyKind.Prop, state.Position, prop.Radius, prop.Height, true, prop.IsSolid, default, state.Position.Y),
            ({ Stage: > 0 }, { Tool: not WeaponId.Bare }) => new BodyInfo(id, BodyKind.Prop, state.Position, BarrelRadius, BarrelHeight, false, true, default, state.Position.Y),
            _ => null
        };
}
