namespace Markwardt.LingeringSky;

/// <summary>
/// The body of a hero, ready to be shown on a skeleton, which takes a while to build. It is built beside the game when it is prepared
/// ahead of time; whoever needs something of it before it is ready waits.
/// </summary>
/// <param name="build">Builds it, on whichever thread it is needed or prepared on.</param>
internal sealed class CharacterModel(Func<CharacterDraft> build)
{
    private readonly Order<CharacterDraft> work = new(build);

    /// <summary>Whether nobody would have to wait for it.</summary>
    public bool IsReady => work.IsReady;

    /// <summary>The picture its surface is painted with, whose alpha tells how far each place takes on the color of a form.</summary>
    public Texture2D Picture => work.Value.Picture.Texture;

    /// <summary>The picture of its face, which lies over the other one.</summary>
    public Texture2D Face => work.Value.Face.Texture;

    /// <summary>The picture of its face with the eyes shut.</summary>
    public Texture2D Blink => work.Value.Blink.Texture;

    /// <summary>The tails of hair and cloth that swing on it, whose bones follow those of the skeleton in this order.</summary>
    public IReadOnlyList<SpringChain> Chains => work.Value.Chains;

    /// <summary>Where the joint of each bone of the skeleton is while this body stands at rest.</summary>
    public IReadOnlyList<Vector3> Joints => work.Value.Joints;

    /// <summary>How many triangles its surface has.</summary>
    public int Triangles => work.Value.Triangles;

    /// <summary>Has it built beside the game.</summary>
    public void Prepare()
        => work.Start();

    /// <summary>Gets its surface, which follows the bones of the skeleton and those of its tails.</summary>
    /// <param name="grip">Which hands are closed around something.</param>
    /// <returns>The mesh.</returns>
    public ArrayMesh Mesh(Grip grip = Grip.Right)
        => work.Value.Meshes[grip].Value;
}
