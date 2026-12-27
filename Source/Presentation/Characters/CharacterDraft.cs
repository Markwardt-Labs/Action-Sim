namespace Markwardt.LingeringSky;

/// <summary>What a body consists of once it is built, before the engine has seen any of it.</summary>
internal sealed record CharacterDraft
{
    /// <summary>Its surface, once for each way to hold something.</summary>
    public required IReadOnlyDictionary<Grip, Lazy<ArrayMesh>> Meshes { get; init; }

    /// <summary>The picture its surface is painted with.</summary>
    public required Picture Picture { get; init; }

    /// <summary>The picture of its face.</summary>
    public required Picture Face { get; init; }

    /// <summary>The picture of its face with the eyes shut.</summary>
    public required Picture Blink { get; init; }

    /// <summary>The tails that swing on it.</summary>
    public required IReadOnlyList<SpringChain> Chains { get; init; }

    /// <summary>Where the joint of each bone is while the body stands at rest.</summary>
    public required IReadOnlyList<Vector3> Joints { get; init; }

    /// <summary>How many triangles its surface has.</summary>
    public required int Triangles { get; init; }
}
