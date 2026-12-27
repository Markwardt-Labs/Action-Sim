namespace Markwardt.LingeringSky;

/// <summary>How a match runs from the lobby to its end.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class MatchTests(Node testScene) : TestClass(testScene)
{
    /// <summary>The lobby has a post to practice on and gives back what is spent.</summary>
    [Test]
    public void TheLobbyIsForPractice()
    {
        TestWorld test = new(false);
        Player player = test.Join();
        test.Run(40);
        test.World.Match.Phase.ShouldBe(MatchPhase.Lobby);
        test.Post.State.IsTargetable.ShouldBeTrue();
        player.State.Surge = 0;
        player.State.Health = 1;
        test.Run(1200);
        player.State.Surge.ShouldBe(Tuning.MaxSurge);
        player.State.Health.ShouldBe(Tuning.MaxHealth);
        test.World.Combat.StrikeEnemy(test.Post, test.Deathblow, test.Deathblow.Power, player, player.State.Position, test.Post.Center);
        test.Post.State.Health.ShouldBe(1);
        test.Run(200);
        test.Post.State.Health.ShouldBe(test.Post.State.MaxHealth);
    }

    /// <summary>Only the leader starts the match, and the leader is whoever has been there longest.</summary>
    [Test]
    public void OnlyTheLeaderStarts()
    {
        TestWorld test = new(false);
        Player first = test.Join("First");
        Player second = test.Join("Second");
        test.World.Match.Leader.ShouldBe(first.Id);
        test.World.Director.Start(second.Id).ShouldBeFalse();
        test.World.Remove(first.Id);
        test.World.Match.Leader.ShouldBe(second.Id);
        test.World.Director.Start(second.Id).ShouldBeTrue();
        test.World.Match.Phase.ShouldBe(MatchPhase.Intro);
        test.World.Match.Round.ShouldBe(1);
        test.World.Enemies.ShouldBeEmpty();
        test.World.Director.Start(second.Id).ShouldBeFalse();
    }

    /// <summary>A match holds 32 players and no more, and a place that is left can be taken again.</summary>
    [Test]
    public void AMatchHoldsThirtyTwo()
    {
        TestWorld test = new(false);
        List<Player> players = [.. Enumerable.Range(0, Tuning.MaxPlayers).Select(index => test.Join($"Player {index}"))];
        players.Select(player => player.Id).Distinct().Count().ShouldBe(32);
        test.World.Add("One more", Appearance.Plain).ShouldBeNull();
        test.World.Remove(players[1].Id);
        test.World.Add("One more", Appearance.Plain).ShouldNotBeNull().Id.ShouldBe(players[1].Id);
    }

    /// <summary>A round sends its waves one after another and is cleared when the last monster is gone.</summary>
    [Test]
    public void ARoundIsClearedWaveByWave()
    {
        TestWorld test = new(false);
        Player player = test.Join();
        test.World.Director.Start(player.Id);
        test.RunUntil(() => test.World.Match.Phase == MatchPhase.Fight, 400).ShouldBeTrue();
        RoundDefinition round = TestWorld.Content.Rounds.All[0];
        int perWave = (int)(round.Threat / TestWorld.Content.Enemies[EnemyKind.Mote].Threat);
        test.World.Enemies.Count.ShouldBe(perWave);
        test.World.Enemies.ShouldAllBe(enemy => enemy.Definition.Kind == EnemyKind.Mote);
        test.World.Match.Remaining.ShouldBe(perWave * round.Waves);
        test.RunUntil(() => test.World.Match.Phase == MatchPhase.Cleared, 2000, () => test.Slay(player)).ShouldBeTrue();
        player.State.Defeats.ShouldBe(perWave * round.Waves);
        player.State.Score.ShouldBe(perWave * round.Waves * TestWorld.Content.Enemies[EnemyKind.Mote].Score);
        test.World.Match.Remaining.ShouldBe(0);
        test.RunUntil(() => test.World.Match.Phase == MatchPhase.Intro, 600).ShouldBeTrue();
        test.World.Match.Round.ShouldBe(2);
    }

    /// <summary>More players mean more monsters, and tougher ones.</summary>
    [Test]
    public void MonstersScaleWithPlayers()
    {
        TestWorld alone = new(false);
        Player solo = alone.Join();
        alone.World.Director.Start(solo.Id);
        alone.RunUntil(() => alone.World.Match.Phase == MatchPhase.Fight, 400);
        TestWorld crowd = new(false);
        Player leader = crowd.Join();
        crowd.Join("Second");
        crowd.Join("Third");
        crowd.World.Director.Start(leader.Id);
        crowd.RunUntil(() => crowd.World.Match.Phase == MatchPhase.Fight, 400);
        crowd.World.Enemies.Count.ShouldBeGreaterThan(alone.World.Enemies.Count);
        crowd.World.Enemies[0].State.MaxHealth.ShouldBeGreaterThan(alone.World.Enemies[0].State.MaxHealth);
    }

    /// <summary>Which monsters come is drawn at random, within what the round allows.</summary>
    [Test]
    public void MonstersAreDrawnAtRandom()
    {
        int roundNumber = 4;
        RoundDefinition round = TestWorld.Content.Rounds.All[roundNumber - 1];
        HashSet<string> seen = [];

        for (uint seed = 1; seed <= 6; seed++)
        {
            TestWorld test = new(false, seed);
            Player player = test.Join();
            test.World.Director.Start(player.Id);
            test.RunUntil(() => test.World.Match.Round == roundNumber && test.World.Match.Phase == MatchPhase.Fight, 20000, () => test.Slay(player)).ShouldBeTrue();
            EnemyKind[] kinds = [.. test.World.Enemies.Select(enemy => enemy.Definition.Kind)];
            kinds.ShouldAllBe(kind => round.Pool.Contains(kind));
            kinds.ShouldContain(round.Pool[^1]);
            kinds.Sum(kind => TestWorld.Content.Enemies[kind].Threat).ShouldBeLessThanOrEqualTo(round.Threat);
            seen.Add(string.Join(',', kinds.Order()));
            test.World.Enemies.Select(enemy => Heading.Flat(enemy.State.Position).Length()).ShouldAllBe(distance => distance <= Tuning.ArenaRadius);
        }

        seen.Count.ShouldBeGreaterThan(1);
    }

    /// <summary>Falling does not end a round: the monsters wait and the player comes back.</summary>
    [Test]
    public void ARoundOutlastsAFall()
    {
        TestWorld test = new(false);
        Player player = test.Join();
        test.World.Director.Start(player.Id);
        test.RunUntil(() => test.World.Match.Phase == MatchPhase.Fight, 400);
        int monsters = test.World.Enemies.Count;
        test.World.Combat.StrikePlayer(player, test.Deathblow, test.Deathblow.Power, 0, Vector3.Zero, player.State.Center);
        test.Run(Tuning.RespawnTicks + 2);
        test.World.Match.Phase.ShouldBe(MatchPhase.Fight);
        test.World.Match.Round.ShouldBe(1);
        test.World.Enemies.Count.ShouldBe(monsters);
        player.State.IsAlive.ShouldBeTrue();
    }

    /// <summary>The last round has a boss that calls for help when it is half beaten, and beating it ends the match with the scores.</summary>
    [Test]
    public void TheMatchEndsWithTheBoss()
    {
        TestWorld test = new(false);
        Player player = test.Join();
        Player other = test.Join("Other");
        test.World.Director.Start(player.Id);
        int rounds = TestWorld.Content.Rounds.All.Count;
        test.RunUntil(() => test.World.Match.Round == rounds && test.World.Match.Phase == MatchPhase.Fight, 30000, () => test.Slay(player)).ShouldBeTrue();
        int before = player.State.Score;
        Enemy regent = test.World.Enemies.Single();
        regent.Definition.Kind.ShouldBe(EnemyKind.Regent);
        test.RunUntil(() => regent.State.IsTargetable, 200).ShouldBeTrue();
        HitDefinition quarter = test.Deathblow with { Power = regent.State.MaxHealth / 4 };
        test.World.Combat.StrikeEnemy(regent, quarter, quarter.Power, other, other.State.Position, regent.Center);
        test.Run(2);
        test.World.Enemies.Count.ShouldBe(1);
        test.World.Combat.StrikeEnemy(regent, quarter, quarter.Power, player, player.State.Position, regent.Center);
        test.World.Combat.StrikeEnemy(regent, quarter, quarter.Power, player, player.State.Position, regent.Center);
        test.Run(2);
        test.World.Enemies.Count.ShouldBeGreaterThan(1);
        test.World.Combat.StrikeEnemy(regent, test.Deathblow, test.Deathblow.Power, player, player.State.Position, regent.Center);
        test.World.Enemies.ShouldAllBe(enemy => enemy.State.Action == EnemyAction.Dying);
        (player.State.Score - before).ShouldBeInRange((regent.Definition.Score * 3 / 4) - 2, (regent.Definition.Score * 3 / 4) + 2);
        other.State.Score.ShouldBeInRange((regent.Definition.Score / 4) - 2, (regent.Definition.Score / 4) + 2);
        test.RunUntil(() => test.World.Match.Phase == MatchPhase.Results, 2000).ShouldBeTrue();
        test.World.Director.Start(other.Id).ShouldBeFalse();
        test.World.Director.Start(player.Id).ShouldBeTrue();
        test.World.Match.Phase.ShouldBe(MatchPhase.Lobby);
        test.World.Match.Round.ShouldBe(0);
    }

    /// <summary>The results give way to the lobby by themselves when their time is over. There everyone is back on their feet and mended, and the next match begins with the scores at nothing.</summary>
    [Test]
    public void AMatchBeginsAnew()
    {
        TestWorld test = new(false);
        Player player = test.Join();
        Player other = test.Join("Other");
        MatchState match = test.World.Match;
        test.World.Director.Start(player.Id).ShouldBeTrue();
        test.RunUntil(() => match.Phase == MatchPhase.Fight, 400).ShouldBeTrue();
        player.State.Score = 70;
        other.State.SafeUntil = 0;
        test.World.Combat.StrikePlayer(other, test.Deathblow, test.Deathblow.Power, 0, other.State.Position + Vector3.Back, other.State.Position).ShouldBe(StrikeOutcome.Landed);
        other.State.IsAlive.ShouldBeFalse();
        other.State.Falls.ShouldBe(1);
        match.Phase = MatchPhase.Results;
        match.PhaseEnd = test.World.Tick + 20;
        test.Run(18);
        match.Phase.ShouldBe(MatchPhase.Results);
        test.Run(4);
        match.Phase.ShouldBe(MatchPhase.Lobby);
        test.World.Enemies.ShouldAllBe(enemy => !enemy.Definition.IsFoe);
        other.State.IsAlive.ShouldBeTrue();
        other.State.Health.ShouldBe(Tuning.MaxHealth);
        player.State.Score.ShouldBe(70);
        player.State.Health = 50;
        test.Run(40);
        player.State.Health.ShouldBeGreaterThan(50);

        test.World.Director.Start(player.Id).ShouldBeTrue();
        match.Phase.ShouldBe(MatchPhase.Intro);
        other.State.IsAlive.ShouldBeTrue();
        other.State.Health.ShouldBe(Tuning.MaxHealth);
        other.State.Falls.ShouldBe(0);
        player.State.Health.ShouldBe(Tuning.MaxHealth);
        player.State.Score.ShouldBe(0);
    }

    /// <summary>A match that everyone has left goes back to the lobby.</summary>
    [Test]
    public void AnEmptyMatchEnds()
    {
        TestWorld test = new(false);
        Player player = test.Join();
        test.World.Director.Start(player.Id);
        test.RunUntil(() => test.World.Match.Phase == MatchPhase.Fight, 400);
        test.World.Remove(player.Id);
        test.Run(2);
        test.World.Match.Phase.ShouldBe(MatchPhase.Lobby);
        test.World.Match.Leader.ShouldBe(0);
        test.World.Enemies.ShouldAllBe(enemy => !enemy.Definition.IsFoe);
    }

    /// <summary>Everything in the world fits into the frame that travels, and nothing in the arena ever leaves it.</summary>
    [Test]
    public void AFightStaysInBounds()
    {
        TestWorld test = new(false);
        Player player = test.Join();
        test.World.Director.Start(player.Id);
        Random random = new(3);

        for (int tick = 0; tick < 5000; tick++)
        {
            if (tick % 6 == 0)
            {
                Vector3 wish = new(random.NextSingle() - 0.5f, 0, random.NextSingle() - 0.5f);
                CommandCode command = random.Next(30) == 0 ? (CommandCode)random.Next(1, 7) : CommandCode.None;
                player.Input = PlayerInput.From((InputButtons)random.Next(16), wish * 3, 0, command);
            }

            test.Run();
            Heading.Flat(player.State.Position).Length().ShouldBeLessThanOrEqualTo(Tuning.ArenaRadius);
            player.State.Position.Y.ShouldBeInRange(0, 30);

            foreach (Enemy enemy in test.World.Enemies)
            {
                Heading.Flat(enemy.State.Position).Length().ShouldBeLessThanOrEqualTo(Tuning.ArenaRadius);
                enemy.State.Position.Y.ShouldBeInRange(0, 30);
            }
        }

        WorldFrame frame = test.World.Capture();
        frame.Tick.ShouldBe(test.World.Tick);
        frame.Entities[World.MatchId].Type.ShouldBe(EntityType.Match);
        frame.Entities[player.Id].Values.Length.ShouldBe(StateCodec<PlayerState>.FieldCount);
        test.Events.ShouldContain(happened => happened.Kind == GameEventKind.Hit);
    }
}
