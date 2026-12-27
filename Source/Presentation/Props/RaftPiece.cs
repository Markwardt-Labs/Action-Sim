namespace Markwardt.LingeringSky;

/// <summary>Two punts lashed together, which give a little on the water but stay level, since heroes stand and fight on them.</summary>
internal sealed partial class RaftPiece : Node3D, IStagePiece
{
    /// <summary>Puts the raft on the water.</summary>
    /// <param name="fitter">Puts models on nodes.</param>
    /// <param name="model">The raft.</param>
    public RaftPiece(Fitter fitter, PaintedModel model)
        => raft = fitter.Fit(this, model);

    private readonly MeshInstance3D raft;

    /// <inheritdoc />
    public void Show(StoryState state, float tick)
    {
        float time = tick * SimTime.Delta;
        raft.Position = new Vector3(0, 0.012f * MathF.Sin(time * 1.1f), 0);
        raft.Rotation = new Vector3(0.005f * MathF.Sin(time * 0.9f), 0, 0.007f * MathF.Sin(time * 1.23f));
    }
}
