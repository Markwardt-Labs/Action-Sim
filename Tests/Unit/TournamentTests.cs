namespace Markwardt.LingeringSky;

/// <summary>How a tournament is drawn, fought and won.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class TournamentTests(Node testScene) : TestClass(testScene)
{
    /// <summary>
    /// Whatever the number of players, everybody is drawn into the first stage once, whoever has nobody to fight there goes on without
    /// one, and it all comes down to a single champion. On the way nobody is in two bouts, no two bouts share a court, and the final has the arena to itself.
    /// </summary>
    [Test]
    public void OneIsLeftInTheEnd()
    {
        foreach (int count in new[] { 2, 3, 4, 5, 6, 7, 9, 12, 16, 21, 32 })
        {
            TestWorld test = new(false, (uint)count);
            IReadOnlyList<Player> players = test.Begin(BattleKind.Tournament, count);
            IReadOnlyList<BoutState> drawn = Bouts(test);
            int size = drawn.Count + 1;
            string name = $"{count} players";
            ((size & (size - 1)) == 0 && size >= count && size < count * 2).ShouldBeTrue(name);
            drawn.Where(bout => bout.Stage == 1).SelectMany(Fighters).Order().ShouldBe(players.Select(player => player.Id).Order(), name);
            drawn.Where(bout => bout.Stage == 1).ShouldAllBe(bout => Fighters(bout).Any(), name);
            players.ShouldAllBe(player => player.State.IsWatching, name);
            test.World.Match.Remaining.ShouldBe(count - 1, name);
            int together = 0;
            int last = drawn[^1].Stage;
            int courts = test.World.Content.Arenas.Find(test.World.Scene).ShouldNotBeNull().Courts.Count - 1;

            bool isOver = test.RunUntil(() => test.World.Match.Phase == MatchPhase.Results, SimTime.Ticks(200), () =>
            {
                BoutState[] on = [.. Bouts(test).Where(bout => bout.IsOn)];
                together = Math.Max(together, on.Length);
                on.SelectMany(Fighters).ShouldBeUnique(name);
                on.Select(bout => bout.Court).ShouldBeUnique(name);
                on.ShouldAllBe(bout => (bout.Court == 1) == (bout.Stage == last), name);
                players.Count(player => player.State.IsAlive).ShouldBeLessThanOrEqualTo(on.Length * 2, name);

                foreach (BoutState bout in on.Where(bout => bout.Phase == BoutPhase.Fight && test.World.Tick - bout.PhaseStart > 5))
                {
                    Player first = Of(test, bout.First);
                    Player second = Of(test, bout.Second);
                    players.Where(player => test.World.AreRivals(first, player)).ShouldBe([second], name);
                    test.Fell(second, first);
                }
            });
            isOver.ShouldBeTrue(name);
            BoutState final = Bouts(test)[^1];
            final.Winner.ShouldBe(1, name);
            test.World.Match.Winner.ShouldBe(final.First, name);
            together.ShouldBeInRange(Math.Min(count - (size / 2), courts), courts, name);
            Player champion = Of(test, final.First);
            champion.State.Falls.ShouldBe(0, name);
            champion.State.Score.ShouldBe(final.Stage, name);
            players.ShouldAllBe(player => player == champion || player.State.Score < champion.State.Score, name);
            Bouts(test).Count(bout => bout.IsFree).ShouldBe(size - count, name);
            Bouts(test).ShouldAllBe(bout => bout.Phase == BoutPhase.Done && bout.Winner != 0, name);
            players.Sum(player => player.State.Falls).ShouldBe(count - 1, name);
        }
    }

    /// <summary>A bout is fought face to face on its own court, with double health and nobody harmed before it begins. Nobody can leave the court or strike whoever is outside of it.</summary>
    [Test]
    public void ABoutKeepsToItsCourt()
    {
        TestWorld test = new(false);
        IReadOnlyList<Player> players = test.Begin(BattleKind.Tournament, 4);
        test.RunUntil(() => Bouts(test).Count(bout => bout.IsOn) == 2, 600).ShouldBeTrue();
        BoutState bout = Bouts(test)[0];
        Player first = Of(test, bout.First);
        Player second = Of(test, bout.Second);
        Court court = test.World.Content.Arenas.Find(test.World.Scene).ShouldNotBeNull().Courts[bout.Court - 1];
        bout.Phase.ShouldBe(BoutPhase.Ready);
        first.State.MaxHealth.ShouldBe(Tuning.MaxHealth * 2);
        first.State.Health.ShouldBe(first.State.MaxHealth);
        test.World.AreRivals(first, second).ShouldBeFalse();
        Heading.Forward(first.State.Yaw).Dot((second.State.Position - first.State.Position).Normalized()).ShouldBeGreaterThan(0.99f);
        Heading.Forward(second.State.Yaw).Dot((first.State.Position - second.State.Position).Normalized()).ShouldBeGreaterThan(0.99f);
        test.RunUntil(() => Bouts(test)[0].Phase == BoutPhase.Fight, 400).ShouldBeTrue();
        test.World.AreRivals(first, second).ShouldBeTrue();

        // Straight on toward the other court, all the way.
        Player outside = players.First(player => player != first && player != second);
        Vector3 wish = Heading.Flat(outside.State.Position - court.Center).Normalized();

        for (int tick = 0; tick < 200; tick++)
        {
            first.Input = PlayerInput.From(tick % 40 < 3 ? InputButtons.Guard : InputButtons.Jump, wish);
            test.Run();
            Heading.FlatDistance(first.State.Position, court.Center).ShouldBeLessThanOrEqualTo(court.Radius);
        }

        Heading.FlatDistance(first.State.Position, court.Center).ShouldBeGreaterThan(court.Radius - 1);
        test.World.AreRivals(first, outside).ShouldBeFalse();
        first.Input = default;

        // Whoever loses looks on from then on, and whoever wins too until the next bout, with nothing of the last one left behind.
        test.Order(first, CommandCode.Flare);
        test.Run(20);
        test.World.Zones.ShouldNotBeEmpty();
        test.Fell(second, first);
        test.Run(1);
        Bouts(test)[0].Phase.ShouldBe(BoutPhase.Over);
        Bouts(test)[0].Winner.ShouldBe(1);
        test.RunUntil(() => Bouts(test)[0].Phase == BoutPhase.Done, 400).ShouldBeTrue();
        test.World.Zones.ShouldNotContain(zone => zone.State.Owner == first.Id);
        first.State.IsWatching.ShouldBeTrue();
        second.State.IsWatching.ShouldBeTrue();
        first.State.MaxHealth.ShouldBe(Tuning.MaxHealth);
        Fighters(Bouts(test)[^1]).ShouldBe([first.Id]);
    }

    /// <summary>With more than one fight to win a bout goes on until one side has them, everyone whole again before each.</summary>
    [Test]
    public void ABoutCanTakeSeveralFights()
    {
        TestWorld test = new(false);
        test.Begin(BattleKind.Tournament, 2, (RequestKind.Goal, 2));
        int[] winners = [1, 2, 2];

        for (int fight = 0; fight < winners.Length; fight++)
        {
            test.RunUntil(() => Bouts(test)[0].Phase == BoutPhase.Fight, 900).ShouldBeTrue();
            BoutState bout = Bouts(test)[0];
            Player first = Of(test, bout.First);
            Player second = Of(test, bout.Second);
            first.State.Health.ShouldBe(Tuning.MaxHealth * 2);
            second.State.Health.ShouldBe(Tuning.MaxHealth * 2);
            first.State.Position.DistanceTo(second.State.Position).ShouldBeGreaterThan(5);
            (Player winner, Player loser) = winners[fight] == 1 ? (first, second) : (second, first);
            winner.State.Health = 30;
            test.Fell(loser, winner);
            test.Run(1);
            Bouts(test)[0].Phase.ShouldBe(BoutPhase.Over);
            Bouts(test)[0].Winner.ShouldBe(fight == 2 ? 2 : 0);
        }

        (Bouts(test)[0].FirstWins, Bouts(test)[0].SecondWins).ShouldBe((1, 2));
        test.RunUntil(() => test.World.Match.Phase == MatchPhase.Results, 400).ShouldBeTrue();
        test.World.Match.Winner.ShouldBe(Bouts(test)[0].Second);
    }

    /// <summary>When the time for a fight is over, or both fall at once, whoever has more health left wins, and with that level too whoever dealt more. In the end the lot decides, so that there always is somebody who goes on.</summary>
    [Test]
    public void TimeDecidesAFight()
    {
        foreach ((int firstHealth, int secondHealth, int firstDealt, int secondDealt, int winner) in new[] { (100, 90, 0, 80, 1), (90, 100, 80, 0, 2), (100, 100, 30, 20, 1), (100, 100, 20, 30, 2), (0, 0, 10, 20, 2), (100, 100, 0, 0, 0) })
        {
            TestWorld test = new(false);
            test.Begin(BattleKind.Tournament, 2, (RequestKind.Time, 60));
            test.RunUntil(() => Bouts(test)[0].Phase == BoutPhase.Fight, 900).ShouldBeTrue();
            BoutState bout = Bouts(test)[0];
            (bout.PhaseEnd - bout.PhaseStart).ShouldBe(SimTime.Ticks(60));
            Player first = Of(test, bout.First);
            Player second = Of(test, bout.Second);

            foreach ((Player player, int health, int dealt) in new[] { (first, firstHealth, firstDealt), (second, secondHealth, secondDealt) })
            {
                player.State.Damage = dealt;

                if (health == 0)
                {
                    test.Fell(player);
                }
                else
                {
                    player.State.Health = health;
                }
            }

            if (firstHealth > 0)
            {
                test.RunUntil(() => Bouts(test)[0].Phase != BoutPhase.Fight, SimTime.Ticks(61)).ShouldBeTrue();
                test.World.Tick.ShouldBe(bout.PhaseEnd);
            }
            else
            {
                test.Run(1);
            }

            int won = Bouts(test)[0].Winner;
            won.ShouldBeInRange(1, 2);
            (winner == 0 || won == winner).ShouldBeTrue($"{firstHealth} : {secondHealth}, {firstDealt} : {secondDealt}");
        }
    }

    /// <summary>Two can fight side by side. Whoever is left without a partner has the health of two, and a side is out when both are down.</summary>
    [Test]
    public void PairsFightSideBySide()
    {
        TestWorld test = new(false);
        IReadOnlyList<Player> players = test.Begin(BattleKind.Tournament, 7, (RequestKind.Partners, 2));
        BoutState[] first = [.. Bouts(test).Where(bout => bout.Stage == 1)];
        first.Length.ShouldBe(2);
        first.SelectMany(Fighters).Order().ShouldBe(players.Select(player => player.Id).Order());
        test.RunUntil(() => Bouts(test).Take(2).All(bout => bout.Phase == BoutPhase.Fight), 900).ShouldBeTrue();
        BoutState uneven = Bouts(test).Take(2).Single(bout => bout.FirstPartner == 0 || bout.SecondPartner == 0);
        bool isFirstAlone = uneven.FirstPartner == 0;
        Player alone = Of(test, isFirstAlone ? uneven.First : uneven.Second);
        Player left = Of(test, isFirstAlone ? uneven.Second : uneven.First);
        Player right = Of(test, isFirstAlone ? uneven.SecondPartner : uneven.FirstPartner);
        alone.State.MaxHealth.ShouldBe(left.State.MaxHealth * 2);
        left.State.MaxHealth.ShouldBe(Tuning.MaxHealth * 2);
        test.World.AreRivals(left, right).ShouldBeFalse();
        test.World.AreRivals(left, alone).ShouldBeTrue();
        test.World.AreRivals(alone, right).ShouldBeTrue();
        left.State.Position.DistanceTo(right.State.Position).ShouldBeInRange(2, 3);

        test.Fell(left, alone);
        test.Run(Tuning.RespawnTicks * 2);
        left.State.IsAlive.ShouldBeFalse("nobody comes back in a bout");
        Again().Phase.ShouldBe(BoutPhase.Fight);
        test.Fell(alone, right);
        test.Run(1);
        Again().Phase.ShouldBe(BoutPhase.Over);
        Again().Winner.ShouldBe(isFirstAlone ? 2 : 1);
        test.RunUntil(() => Again().Phase == BoutPhase.Done, 600).ShouldBeTrue();
        Fighters(Bouts(test)[^1]).ShouldBe([left.Id, right.Id], ignoreOrder: true);

        BoutState Again()
            => Bouts(test).Single(bout => bout.Stage == 1 && bout.Number == uneven.Number);
    }

    /// <summary>A partner who leaves takes along what health they had, so that time does not decide for the side that lost one of its two.</summary>
    [Test]
    public void APartnerWhoLeavesIsMissed()
    {
        TestWorld test = new(false);
        test.Begin(BattleKind.Tournament, 4, (RequestKind.Partners, 2), (RequestKind.Time, 60));
        test.RunUntil(() => Bouts(test)[0].Phase == BoutPhase.Fight, 900).ShouldBeTrue();
        BoutState bout = Bouts(test)[0];
        Of(test, bout.Second).State.Health -= 20;
        test.World.Remove(bout.FirstPartner);
        test.RunUntil(() => Bouts(test)[0].Phase != BoutPhase.Fight, SimTime.Ticks(61)).ShouldBeTrue();
        Bouts(test)[0].Winner.ShouldBe(2);
    }

    /// <summary>Two alone who chose to fight in pairs are drawn against each other, since as partners they would have nobody to fight.</summary>
    [Test]
    public void TwoAloneAreOpponents()
    {
        TestWorld test = new(false);
        IReadOnlyList<Player> players = test.Begin(BattleKind.Tournament, 2, (RequestKind.Partners, 2));
        BoutState bout = Bouts(test).ShouldHaveSingleItem();
        new[] { bout.First, bout.Second }.ShouldBe(players.Select(player => player.Id), ignoreOrder: true);
        (bout.FirstPartner, bout.SecondPartner).ShouldBe((0, 0));
        test.RunUntil(() => Bouts(test)[0].Phase == BoutPhase.Fight, 900).ShouldBeTrue();
        test.World.AreRivals(players[0], players[1]).ShouldBeTrue();
    }

    /// <summary>Whoever leaves hands their bout to the other side, at whatever moment, and a bout that both sides have left does not hold up the rest.</summary>
    [Test]
    public void LeavingForfeits()
    {
        TestWorld test = new(false);
        test.Begin(BattleKind.Tournament, 8);
        BoutState[] drawn = [.. Bouts(test).Take(4)];

        // One leaves before the first bouts are called, and both of another.
        test.World.Remove(drawn[0].First);
        test.World.Remove(drawn[1].First);
        test.World.Remove(drawn[1].Second);
        test.RunUntil(() => Bouts(test).Any(bout => bout.Phase == BoutPhase.Fight), 900).ShouldBeTrue();
        Bouts(test)[0].ShouldSatisfyAllConditions(bout => bout.IsFree.ShouldBeTrue(), bout => bout.Winner.ShouldBe(2), bout => bout.Phase.ShouldBe(BoutPhase.Done));
        Bouts(test)[1].Phase.ShouldBe(BoutPhase.Done);
        Bouts(test)[4].Phase.ShouldBe(BoutPhase.Done, "nobody is left to meet the first winner");
        Bouts(test)[4].Winner.ShouldBe(1);
        Bouts(test)[^1].First.ShouldBe(drawn[0].Second);

        // One leaves in the middle of a fight, and one while everybody gets ready.
        test.World.Remove(drawn[2].Second);
        test.Run(1);
        Bouts(test)[2].ShouldSatisfyAllConditions(bout => bout.Phase.ShouldBe(BoutPhase.Over), bout => bout.Winner.ShouldBe(1));
        test.Fell(Of(test, drawn[3].First), Of(test, drawn[3].Second));
        test.RunUntil(() => Bouts(test)[5].Phase == BoutPhase.Ready, 900).ShouldBeTrue();
        test.World.Remove(drawn[2].First);
        test.RunUntil(() => Bouts(test)[5].Phase == BoutPhase.Done, 900).ShouldBeTrue();
        Bouts(test)[5].Winner.ShouldBe(2);
        test.RunUntil(() => Bouts(test)[^1].Phase == BoutPhase.Fight, 900).ShouldBeTrue();
        Fighters(Bouts(test)[^1]).ShouldBe([drawn[0].Second, drawn[3].Second]);

        // And in the final itself.
        test.World.Remove(drawn[3].Second);
        test.RunUntil(() => test.World.Match.Phase == MatchPhase.Results, 900).ShouldBeTrue();
        test.World.Match.Winner.ShouldBe(drawn[0].Second);

        TestWorld empty = new(false);
        IReadOnlyList<Player> two = empty.Begin(BattleKind.Tournament, 2);
        Player late = empty.Join("Late");
        late.State.IsWatching.ShouldBeTrue();
        Bouts(empty).SelectMany(Fighters).ShouldNotContain(late.Id);
        empty.World.Remove(two[0].Id);
        empty.World.Remove(two[1].Id);
        empty.RunUntil(() => empty.World.Match.Phase == MatchPhase.Results, 900).ShouldBeTrue();
        empty.World.Match.Winner.ShouldBe(0);
        empty.World.Director.Start(late.Id).ShouldBeTrue();
        late.State.IsAlive.ShouldBeTrue();
    }

    // The bouts as everybody is told of them, in their order.
    private IReadOnlyList<BoutState> Bouts(TestWorld test)
        => [.. test.World.Capture().Entities.Where(entity => entity.Value.Type == EntityType.Bout).OrderBy(entity => entity.Key).Select(entity => StateCodec<BoutState>.Read(entity.Value.Values))];

    private IEnumerable<int> Fighters(BoutState bout)
        => new[] { bout.First, bout.FirstPartner, bout.Second, bout.SecondPartner }.Where(id => id != 0);

    private Player Of(TestWorld test, int id)
        => test.World.FindPlayer(id) ?? throw new InvalidOperationException("The player has left.");
}
