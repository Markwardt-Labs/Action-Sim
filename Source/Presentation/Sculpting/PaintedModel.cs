namespace Markwardt.LingeringSky;

/// <summary>
/// A model that is sculpted and painted in code, which takes a while. It is made beside the game when it is prepared ahead of time;
/// whoever needs something of it before it is ready waits.
/// </summary>
internal sealed class PaintedModel
{
    /// <summary>Takes note of a model without building it.</summary>
    /// <param name="build">Builds it.</param>
    /// <param name="size">How many pixels wide and tall its picture is.</param>
    /// <param name="show">Makes the material that shows its picture.</param>
    public PaintedModel(Action<Sculpt> build, int size, Func<Texture2D, Material> show)
    {
        work = new(() =>
        {
            Sculpt sculpt = new(new Canvas(size));
            build(sculpt);
            IReadOnlyList<int> bones = sculpt.Parts;
            Dictionary<int, Lazy<ArrayMesh>> parts = bones.Count > 0 ? bones.ToDictionary(bone => bone, bone => sculpt.Commit(bone)) : new() { [0] = sculpt.Commit() };
            return (sculpt.Canvas.Develop(), parts, sculpt.Chains);
        });
        material = new(() => show(Picture));
    }

    private readonly Order<(Picture Picture, Dictionary<int, Lazy<ArrayMesh>> Parts, IReadOnlyList<SpringChain> Chains)> work;
    private readonly Lazy<Material> material;

    /// <summary>Whether nobody would have to wait for it.</summary>
    public bool IsReady => work.IsReady;

    /// <summary>The picture its surface is painted with.</summary>
    public Texture2D Picture => work.Value.Picture.Texture;

    /// <summary>The material that shows the picture.</summary>
    public Material Material => material.Value;

    /// <summary>The tails that swing on it.</summary>
    public IReadOnlyList<SpringChain> Chains => work.Value.Chains;

    /// <summary>Gets a part of its surface.</summary>
    /// <param name="number">The number of the bone the part was bound to, for a model whose parts are rigid and moved one by one. One that bends has a single part with the number zero, which follows the bones it was bound to.</param>
    /// <returns>The mesh.</returns>
    public Mesh Part(int number = 0)
        => work.Value.Parts[number].Value;

    /// <summary>Has it built beside the game.</summary>
    public void Prepare()
        => work.Start();
}
