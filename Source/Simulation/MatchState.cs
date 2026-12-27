namespace Markwardt.LingeringSky;

/// <summary>The state of the match that the network carries: what kind of battle it is, how it is set up and how far it has come.</summary>
internal sealed class MatchState : IEntityState
{
    /// <summary>The most teams there can be.</summary>
    public static readonly int MostTeams = 4;

    private readonly int[] teamScores = new int[MostTeams];

    /// <summary>The stage.</summary>
    public MatchPhase Phase { get; set; }

    /// <summary>The round of monsters or the stage of a tournament, counted from one, or zero in the lobby.</summary>
    public int Round { get; set; }

    /// <summary>When the stage began.</summary>
    public int PhaseStart { get; set; }

    /// <summary>When the stage ends by itself, or zero when it does not.</summary>
    public int PhaseEnd { get; set; }

    /// <summary>The monsters still to defeat in the round, or the bouts still to be fought.</summary>
    public int Remaining { get; set; }

    /// <summary>The ticks fought so far in the match.</summary>
    public int Elapsed { get; set; }

    /// <summary>The player who may set up and start the match, or zero.</summary>
    public int Leader { get; set; }

    /// <summary>The kind of battle.</summary>
    public BattleKind Kind { get; set; }

    /// <summary>The time limit in seconds, or zero for a battle without one.</summary>
    public int Time { get; set; }

    /// <summary>The score that wins at once, or the fights to win a bout, or zero for no goal.</summary>
    public int Goal { get; set; }

    /// <summary>Whether monsters roam a battle between players.</summary>
    public bool HasMonsters { get; set; }

    /// <summary>How many teams there are.</summary>
    public int Teams { get; set; } = 2;

    /// <summary>How many fight side by side in a tournament.</summary>
    public int Partners { get; set; } = 1;

    /// <summary>Whether everyone may use every weapon and skill, instead of only those their hero has.</summary>
    public bool IsOpen { get; set; }

    /// <summary>The arena the leader wants, counted from the smallest. A larger one is taken when there are too many players.</summary>
    public int Arena { get; set; }

    /// <summary>Who won, once the match is over: a team, or a player otherwise. Zero for nobody.</summary>
    public int Winner { get; set; }

    /// <summary>The score of each team.</summary>
    public IReadOnlyList<int> TeamScores => teamScores;

    /// <summary>Tells whether there are enough players for a battle, and enough sides for one between teams.</summary>
    /// <param name="battle">The kind of battle that is set up.</param>
    /// <param name="players">The players.</param>
    /// <returns>Whether it can be begun.</returns>
    public bool CanStart(BattleDefinition battle, IReadOnlyList<PlayerState> players)
        => players.Count >= battle.LeastPlayers && (battle.Kind != BattleKind.Teams || players.Select(player => Side.Of(player.Side).Team).Distinct().Count() > 1);

    /// <summary>Whether a fight goes on beyond its time, because the best are level.</summary>
    /// <param name="tick">The tick.</param>
    /// <returns>Whether it does.</returns>
    public bool IsOvertime(double tick)
        => Phase == MatchPhase.Fight && PhaseEnd != 0 && tick >= PhaseEnd;

    /// <summary>Sets the score of a team.</summary>
    /// <param name="team">The team, counted from one.</param>
    /// <param name="score">The score.</param>
    public void Credit(int team, int score)
        => teamScores[team - 1] = score;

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
        Kind = (BattleKind)stream.Whole((int)Kind);
        Time = stream.Whole(Time);
        Goal = stream.Whole(Goal);
        HasMonsters = stream.Truth(HasMonsters);
        Teams = stream.Whole(Teams);
        Partners = stream.Whole(Partners);
        IsOpen = stream.Truth(IsOpen);
        Arena = stream.Whole(Arena);
        Winner = stream.Whole(Winner);

        for (int team = 0; team < teamScores.Length; team++)
        {
            teamScores[team] = stream.Whole(teamScores[team]);
        }
    }
}
