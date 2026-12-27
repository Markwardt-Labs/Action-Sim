namespace Markwardt.LingeringSky;

/// <summary>A part of the train as it stands at the platform, until it leaves.</summary>
internal sealed partial class TrainPiece : Node3D, IStagePiece
{
    /// <summary>Puts it on the rails.</summary>
    /// <param name="body">The part of the train.</param>
    public TrainPiece(TrainBody body)
    {
        this.body = body;
        AddChild(body);
    }

    private readonly TrainBody body;

    /// <inheritdoc />
    public void Show(StoryState state, float tick)
    {
        Visible = !state.Signs.HasFlag(Signs.TrainAway);

        if (!Visible)
        {
            return;
        }

        body.Dress(state.TrainColor, state.TrainName);
        body.Shine(state.Signs.HasFlag(Signs.EngineLit) ? 1 : 0, tick);
        body.HasLid = state.Beat is < StoryBeat.Halt or >= StoryBeat.Departure;
    }
}
