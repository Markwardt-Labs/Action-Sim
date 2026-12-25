namespace Markwardt.ActionSim;

/// <summary>The state of the match that the network carries.</summary>
internal sealed class MatchState : IEntityState
{
    /// <summary>The stage.</summary>
    public MatchPhase Phase { get; set; }

    /// <summary>The round, counted from one, or zero in the lobby.</summary>
    public int Round { get; set; }

    /// <summary>When the stage began.</summary>
    public int PhaseStart { get; set; }

    /// <summary>When the stage ends by itself, or zero when it does not.</summary>
    public int PhaseEnd { get; set; }

    /// <summary>The monsters still to defeat in the round.</summary>
    public int Remaining { get; set; }

    /// <summary>The ticks fought so far in the match.</summary>
    public int Elapsed { get; set; }

    /// <summary>The player who may start the match, or zero.</summary>
    public int Leader { get; set; }

    /// <inheritdoc />
    public void Pass(FieldStream stream)
    {
        Phase = (MatchPhase)stream.Whole((int)Phase);
        Round = stream.Whole(Round);
        PhaseStart = stream.Whole(PhaseStart);
        PhaseEnd = stream.Whole(PhaseEnd);
        Remaining = stream.Whole(Remaining);
        Elapsed = stream.Whole(Elapsed);
        Leader = stream.Whole(Leader);
    }

    /// <summary>Copies the state.</summary>
    /// <returns>A copy that shares nothing with this one.</returns>
    public MatchState Clone()
        => (MatchState)MemberwiseClone();
}
