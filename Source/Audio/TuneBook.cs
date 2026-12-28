namespace Markwardt.LingeringSky;

/// <summary>The music of the game, which is written as notes and synthesized when first asked for.</summary>
internal interface ITuneBook : ILoopBook<MusicTrack>;

/// <inheritdoc cref="ITuneBook" />
internal sealed class TuneBook : LoopBook<MusicTrack>, ITuneBook
{
    private readonly Composer composer = new(new Songbook());
    private readonly Orchestra orchestra = new();

    /// <inheritdoc />
    protected override Recording? Make(MusicTrack track)
        => track switch
        {
            MusicTrack.None => null,
            MusicTrack.Calm => new ArenaBand().Calm(),
            MusicTrack.Battle => new ArenaBand().Battle(),
            MusicTrack.Muster => new ArenaBand().Muster(),
            _ => orchestra.Play(composer.Write(track))
        };
}
