namespace Markwardt.LingeringSky;

/// <summary>The works inside the mill, which turn with its sails.</summary>
internal sealed partial class GearsPiece : Node3D, IStagePiece
{
    /// <summary>Puts the works together.</summary>
    /// <param name="fitter">Puts models on nodes.</param>
    /// <param name="model">The frame, the shaft and the small wheel.</param>
    /// <param name="keys">The key that sits in the lock.</param>
    public GearsPiece(Fitter fitter, PaintedModel model, PaintedModel keys)
    {
        fitter.Fit(this, model);
        shaft = fitter.Fit(this, model, 1);
        pinion = fitter.Fit(this, model, 2, new Vector3(1.8f, 4.35f, 0));
        key = fitter.Fit(this, keys, 0, new Vector3(0, 1, 1));
    }

    private readonly MeshInstance3D shaft;
    private readonly MeshInstance3D pinion;
    private readonly MeshInstance3D key;
    private readonly MillDrive drive = new();
    private readonly float great = 30;
    private readonly float small = 11;

    /// <inheritdoc />
    public void Show(StoryState state, float tick)
    {
        drive.Turn(state.Signs, tick);

        shaft.Rotation = new Vector3(0, drive.Angle * 4, 0);
        pinion.Rotation = new Vector3(0, (drive.Angle * -4 * great / small) + (MathF.PI / small), 0);

        // At the Long Rise the key is a thing of its own, which somebody comes to take.
        key.Visible = state.Scene != SceneId.LongRise && !state.Signs.HasFlag(Signs.KeyBack);
    }
}
