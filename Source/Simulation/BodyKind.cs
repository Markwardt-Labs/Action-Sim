namespace Markwardt.LingeringSky;

/// <summary>What a body belongs to.</summary>
internal enum BodyKind
{
    /// <summary>A player.</summary>
    Player,

    /// <summary>A monster.</summary>
    Enemy,

    /// <summary>A thing of the story that can be struck.</summary>
    Prop,

    /// <summary>Somebody of the story, whom nobody strikes.</summary>
    Folk
}
