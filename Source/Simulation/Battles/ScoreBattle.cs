namespace Markwardt.LingeringSky;

/// <summary>Everyone or every team against all others, for the best score when time is up. Whoever falls comes back.</summary>
internal sealed class ScoreBattle(World world) : Battle(world)
{
    private readonly int introTicks = SimTime.Ticks(4);
    private readonly int overTicks = SimTime.Ticks(3);
    private readonly int overtimeTicks = SimTime.Ticks(60);
    private readonly int monsterTicks = SimTime.Ticks(2.5f);
    private readonly float hazard = 3;
    private readonly float hazardPerPlayer = 0.9f;
    private readonly int row = 6;
    private readonly float gap = 1.7f;
    private readonly MonsterWaves monsters = new(world);
    private readonly int[] left = new int[MatchState.MostTeams];

    private bool HasTeams => Match.Kind == BattleKind.Teams;

    /// <inheritdoc />
    public override void Begin()
    {
        if (HasTeams)
        {
            foreach (IGrouping<int, Player> team in World.Players.GroupBy(player => TeamOf(player)))
            {
                Muster(team.Key, [.. team]);
            }
        }
        else
        {
            Player[] drawn = [.. World.Players];
            World.Random.Shuffle(drawn);

            for (int index = 0; index < drawn.Length; index++)
            {
                float yaw = MathF.Tau * index / drawn.Length;
                Director.Field(drawn[index], Heading.Forward(yaw) * -World.Ground.Radius * (index % 2 == 0 ? 0.72f : 0.52f), yaw, new Side(0, drawn[index].Id), wait: introTicks);
            }
        }

        Director.Enter(MatchPhase.Intro, introTicks);
    }

    /// <inheritdoc />
    public override void Step()
    {
        switch (Match.Phase)
        {
            case MatchPhase.Intro when World.Tick >= Match.PhaseEnd:
                SetRing(1);
                Director.Enter(MatchPhase.Fight, SimTime.Ticks(Match.Time));
                break;

            case MatchPhase.Fight:
                Match.Elapsed++;
                Reckon();

                if (Match.HasMonsters && Match.Elapsed % monsterTicks == 0)
                {
                    Roam();
                }

                if (IsDecided())
                {
                    SetRing(0);
                    World.Clear();
                    Director.Enter(MatchPhase.Cleared, overTicks);
                }

                break;

            case MatchPhase.Cleared when World.Tick >= Match.PhaseEnd:
                Director.Finish(Best() is { Count: 1 } best ? best[0].Side : 0);
                break;
        }

        Match.Remaining = World.Enemies.Count(enemy => enemy.Definition.IsFoe && enemy.State.Action != EnemyAction.Dying);
    }

    /// <inheritdoc />
    public override void Release(Player player)
    {
        if (HasTeams && TeamOf(player) is > 0 and int team)
        {
            left[team - 1] += player.State.Score;
        }
    }

    /// <inheritdoc />
    public override int Fell(Player player, Player? rival)
    {
        Await(player);
        player.State.Tonics = Director.Kind.Tonics;
        player.State.Ethers = Director.Kind.Ethers;

        if (rival is null)
        {
            return 0;
        }

        rival.State.Score += Tuning.KnockoutScore;
        return Tuning.KnockoutScore;
    }

    private int TeamOf(Player player)
        => Side.Of(player.State.Side).Team;

    // A team lines up on its own part of the edge, in rows that face the middle.
    private void Muster(int team, IReadOnlyList<Player> members)
    {
        float yaw = MathF.Tau * (team - 1) / Match.Teams;
        Vector3 forward = Heading.Forward(yaw);

        for (int index = 0; index < members.Count; index++)
        {
            int wide = Math.Min(members.Count - (index / row * row), row);
            float aside = ((index % row) - ((wide - 1) * 0.5f)) * gap;
            Director.Field(members[index], (forward * ((index / row * -gap) - (World.Ground.Radius * 0.6f))) + (Heading.Right(yaw) * aside), yaw, new Side(0, team), wait: introTicks);
        }
    }

    private void SetRing(int ring)
    {
        foreach (Player player in World.Players.Where(player => !player.State.IsWatching))
        {
            player.State.Side = new Side(ring, TeamOf(player)).Code;
        }
    }

    private void Reckon()
    {
        if (!HasTeams)
        {
            return;
        }

        for (int team = 1; team <= Match.Teams; team++)
        {
            Match.Credit(team, left[team - 1] + World.Players.Where(player => TeamOf(player) == team).Sum(player => player.State.Score));
        }
    }

    // The sides with the best score.
    private IReadOnlyList<(int Side, int Score)> Best()
    {
        (int Side, int Score)[] all = HasTeams
            ? [.. Enumerable.Range(1, Match.Teams).Select(team => (team, Match.TeamScores[team - 1]))]
            : [.. World.Players.Where(player => !player.State.IsWatching).Select(player => (player.Id, player.State.Score))];
        int most = all.Select(entry => entry.Score).DefaultIfEmpty(0).Max();
        return [.. all.Where(entry => entry.Score == most)];
    }

    private bool IsDecided()
    {
        IReadOnlyList<(int Side, int Score)> best = Best();
        bool isAlone = World.Players.Where(player => !player.State.IsWatching).Select(TeamOf).Distinct().Count() < 2;
        return isAlone
            || (Match.Goal > 0 && best.Count == 1 && best[0].Score >= Match.Goal)
            || (World.Tick >= Match.PhaseEnd && (best.Count == 1 || World.Tick >= Match.PhaseEnd + overtimeTicks));
    }

    // Monsters keep coming in ones and twos, more of them the more players there are.
    private void Roam()
    {
        float threat = hazard + (hazardPerPlayer * World.Players.Count) - World.Enemies.Sum(enemy => enemy.Definition.Threat);

        if (threat > 0 && World.Enemies.Count < Arena.Monsters)
        {
            RoundDefinition round = new("", MathF.Min(threat, 5), World.Content.Rounds.All[3].Pool);
            monsters.Release(monsters.Draw(round, false, 1, 2).Kinds, 1);
        }
    }
}
