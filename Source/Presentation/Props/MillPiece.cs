namespace Markwardt.LingeringSky;

/// <summary>The windmill, whose sails turn without wind until they falter and stand.</summary>
internal sealed partial class MillPiece : Node3D, IStagePiece
{
    /// <summary>Puts the windmill together.</summary>
    /// <param name="fitter">Puts models on nodes.</param>
    /// <param name="model">The tower and the sails.</param>
    /// <param name="builder">Knows where the sails belong.</param>
    public MillPiece(Fitter fitter, PaintedModel model, Millwright builder)
    {
        fitter.Fit(this, model);
        Node3D axis = new() { Position = builder.Hub, Rotation = new Vector3(-builder.Rise, 0, 0) };
        AddChild(axis);
        sails = fitter.Fit(axis, model, 1);
    }

    private readonly MeshInstance3D sails;
    private readonly MillDrive drive = new();

    /// <inheritdoc />
    public void Show(StoryState state, float tick)
    {
        drive.Turn(state.Signs, tick);
        sails.Rotation = new Vector3(0, 0, drive.Angle);
    }
}
