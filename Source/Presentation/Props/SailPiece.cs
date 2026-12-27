namespace Markwardt.LingeringSky;

/// <summary>A sail of the mill that came loose and drifts where nothing falls.</summary>
internal sealed partial class SailPiece : Node3D, IStagePiece
{
    /// <summary>Puts the sail together.</summary>
    /// <param name="fitter">Puts models on nodes.</param>
    /// <param name="model">The sail.</param>
    /// <param name="fixture">Where it drifts, which keeps one sail from moving like the next.</param>
    public SailPiece(Fitter fitter, PaintedModel model, Fixture fixture)
    {
        sail = fitter.Fit(this, model);
        phase = (fixture.Place.X * 0.31f) + (fixture.Place.Z * 0.17f);
    }

    private readonly MeshInstance3D sail;
    private readonly float phase;

    /// <inheritdoc />
    public void Show(StoryState state, float tick)
    {
        float time = (tick * SimTime.Delta) + phase;
        sail.Position = new Vector3(0.5f * MathF.Sin(time * 0.17f), 0.7f * MathF.Sin(time * 0.23f), 0.4f * MathF.Cos(time * 0.13f));
        sail.Basis = new Basis(Vector3.Back, (time * 0.045f) + (0.1f * MathF.Sin(time * 0.31f))) * new Basis(Vector3.Up, 0.22f * MathF.Sin(time * 0.21f)) * new Basis(Vector3.Right, 0.16f * MathF.Cos(time * 0.27f));
    }
}
