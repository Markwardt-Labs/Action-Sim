namespace Markwardt.LingeringSky;

/// <summary>The rules of the battles in which everybody comes back after a fall: how they are set up, who harms whom, and how they end.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class BattleTests(Node testScene) : TestClass(testScene)
{
    private readonly IGameContent content = TestWorld.Content;
    private readonly Shortcut shortcut = new();

    /// <summary>The leader sets up the battle, whatever anybody else asks for, and no rule takes a value it does not offer.</summary>
    [Test]
    public void TheLeaderSetsTheRules()
    {
        TestWorld test = new(false);
        Player leader = test.Join("Leader");
        Player other = test.Join("Other");
        MatchState match = test.World.Match;
        match.Kind.ShouldBe(BattleKind.Rounds);
        test.World.Director.Obey(other, RequestKind.Battle, (int)BattleKind.FreeForAll);
        match.Kind.ShouldBe(BattleKind.Rounds);

        foreach (BattleDefinition battle in content.Battles.All)
        {
            test.World.Director.Obey(leader, RequestKind.Battle, (int)battle.Kind);
            match.Kind.ShouldBe(battle.Kind);
            match.Time.ShouldBe(battle.Times.FirstOrDefault());
            match.Goal.ShouldBe(battle.Goals.FirstOrDefault());
            match.HasMonsters.ShouldBeFalse();

            foreach (int time in battle.Times)
            {
                test.World.Director.Obey(leader, RequestKind.Time, time);
                match.Time.ShouldBe(time);
            }

            foreach (int goal in battle.Goals)
            {
                test.World.Director.Obey(leader, RequestKind.Goal, goal);
                match.Goal.ShouldBe(goal);
            }

            test.World.Director.Obey(leader, RequestKind.Monsters, 1);
            match.HasMonsters.ShouldBe(battle.OffersMonsters);
        }

        foreach ((RequestKind rule, int value) in new[] { (RequestKind.Teams, 4), (RequestKind.Partners, 2), (RequestKind.Open, 1), (RequestKind.Arena, 2) })
        {
            test.World.Director.Obey(leader, rule, value);
        }

        int[] set = StateCodec<MatchState>.Write(match);
        (match.Teams, match.Partners, match.IsOpen, match.Arena).ShouldBe((4, 2, true, 2));

        foreach ((RequestKind rule, int value) in new[] { (RequestKind.Battle, 99), (RequestKind.Battle, -1), (RequestKind.Time, 7), (RequestKind.Goal, 5), (RequestKind.Teams, 1), (RequestKind.Teams, 5), (RequestKind.Partners, 0), (RequestKind.Partners, 3), (RequestKind.Arena, -1), (RequestKind.Arena, 9), ((RequestKind)77, 1), (RequestKind.None, 1), (RequestKind.Stop, 1) })
        {
            test.World.Director.Obey(leader, rule, value);
            test.World.Director.Obey(other, rule, value);
        }

        StateCodec<MatchState>.Write(match).ShouldBe(set);

        // Nothing is changed once the battle is under way.
        test.World.Director.Start(leader.Id).ShouldBeTrue();
        test.World.Director.Obey(leader, RequestKind.Battle, (int)BattleKind.Rounds);
        match.Kind.ShouldBe(BattleKind.Tournament);
    }

    /// <summary>Before players fight each other everybody stands on their mark, whatever they press, and is free to move with the first tick of the fight. A press shortly before it counts, as it does at the end of any other action.</summary>
    [Test]
    public void NobodyGetsAheadOfTheStart()
    {
        foreach (BattleKind kind in new[] { BattleKind.FreeForAll, BattleKind.Teams, BattleKind.Tournament })
        {
            TestWorld test = new(false);
            IReadOnlyList<Player> players = test.Begin(kind, 2);
            Player hero = players[0];
            test.RunUntil(() => hero.State.Action == PlayerAction.Poise, SimTime.Ticks(10)).ShouldBeTrue($"{kind}");
            Vector3 mark = hero.State.Position;
            float facing = hero.State.Yaw;
            int start = hero.State.ActionEnd;

            while (test.World.Tick < start - 1)
            {
                test.Hold(hero, 1, test.World.Tick % 9 < 4 && start - test.World.Tick > 30 ? InputButtons.Attack | InputButtons.Jump | InputButtons.Guard : InputButtons.None, Vector3.Right);
                hero.State.Action.ShouldBe(PlayerAction.Poise, $"{kind}");
            }

            hero.State.Position.ShouldBe(mark, $"{kind}");
            hero.State.Yaw.ShouldBe(facing, $"{kind}");
            test.Hold(hero, 30, InputButtons.None, Vector3.Right);
            Heading.FlatDistance(hero.State.Position, mark).ShouldBeGreaterThan(1, $"{kind}");
            Side.Of(hero.State.Side).Ring.ShouldBeGreaterThan(0, $"{kind}");
        }

        TestWorld early = new(false);
        Player eager = early.Begin(BattleKind.FreeForAll, 2)[0];
        early.Run(eager.State.ActionEnd - early.World.Tick - 8);
        early.Tap(eager, InputButtons.Attack);
        eager.State.Action.ShouldBe(PlayerAction.Poise);
        early.Run(10);
        eager.State.Action.ShouldBe(PlayerAction.Move);
    }

    /// <summary>A battle against each other is not begun alone, nor one between teams with everybody on the same.</summary>
    [Test]
    public void ABattleNeedsAnOpponent()
    {
        foreach (BattleDefinition battle in content.Battles.All)
        {
            TestWorld test = new(false);
            Player leader = test.Join("Leader");
            test.World.Director.Prepare(battle.Kind);
            test.World.Director.Start(leader.Id).ShouldBe(!battle.IsVersus, battle.Name);

            if (battle.IsVersus)
            {
                test.Join("Other");
                test.World.Director.Start(leader.Id).ShouldBeTrue(battle.Name);
            }
        }

        TestWorld teams = new(false);
        Player first = teams.Join("First");
        Player second = teams.Join("Second");
        teams.World.Director.Prepare(BattleKind.Teams);
        teams.World.Director.Obey(second, RequestKind.Team, 1);
        Side.Of(first.State.Side).ShouldBe(new Side(0, 1));
        Side.Of(second.State.Side).ShouldBe(new Side(0, 1));
        teams.World.Director.Start(first.Id).ShouldBeFalse();
        teams.World.Director.Obey(first, RequestKind.Team, 2);
        teams.World.Director.Start(first.Id).ShouldBeTrue();
    }

    /// <summary>Nobody can be harmed by a friend in the lobby or in the rounds against monsters: blows, spells and shots go through them, and nobody aims at them.</summary>
    [Test]
    public void FriendsHarmNobody()
    {
        foreach (bool isFight in new[] { false, true })
        {
            TestWorld test = new(false);
            Player striker = test.Join("Striker");
            Player friend = test.Join("Friend");

            if (isFight)
            {
                test.World.Director.Start(striker.Id);
                test.RunToFight();
            }

            test.World.Clear();
            test.Place(striker, new Vector3(0, 0, -15));
            test.Place(friend, new Vector3(0, 0, -13.4f));
            test.Tap(striker, InputButtons.Attack);
            striker.State.Target.ShouldNotBe(friend.Id);
            test.Run(30);
            striker.State.Magic = Tuning.MaxMagic;
            test.Order(striker, CommandCode.Flare);
            test.Run(40);
            test.World.SpawnProjectiles(new ShotDefinition(0, ProjectileKind.FrostShard), striker.State.Center, friend.State.Center - striker.State.Center, striker.Id, false, 0);
            test.Run(20);
            friend.State.Health.ShouldBe(Tuning.MaxHealth);
            striker.State.Damage.ShouldBe(0);
            test.Events.ShouldNotContain(happened => happened.Kind == GameEventKind.Hit && happened.Target == friend.Id);
        }
    }

    /// <summary>A hero brings the tools, the skill and the clothes from the story, but is no tougher for it, and gets nothing it has not found unless the leader opens everything to everyone.</summary>
    [Test]
    public void HeroesBringWhatTheyFound()
    {
        TestWorld test = new(false);
        HeroRecord found = shortcut.To(StoryBeat.End, WeaponId.Mallet).Hero with { Skill = SkillId.Roll, Energy = 100 };
        Player veteran = test.World.Add("Veteran", Appearance.Plain, found).ShouldNotBeNull();
        Player novice = test.Join("Novice");
        veteran.State.Weapon.ShouldBe(WeaponId.Mallet);
        veteran.State.Skill.ShouldBe(SkillId.Roll);
        veteran.State.Dress.ShouldBe(found.Dress);
        veteran.State.Charms.ShouldBe(0);
        veteran.State.MaxHealth.ShouldBe(novice.State.MaxHealth);
        novice.State.Weapon.ShouldBe(WeaponId.Blade);
        novice.State.Skill.ShouldBe(SkillId.None);

        foreach ((RequestKind kind, int value) in new[] { (RequestKind.Hold, (int)WeaponId.Knife), (RequestKind.Hold, (int)WeaponId.Bare), (RequestKind.Hold, 400), (RequestKind.Learn, (int)SkillId.Riposte), (RequestKind.Learn, 50), (RequestKind.Dress, (int)found.Dress == 0 ? 1 : (int)found.Dress), (RequestKind.Dress, 44), (RequestKind.Wear, (int)CharmId.GlassChip) })
        {
            test.World.Director.Obey(novice, kind, value);
        }

        (novice.State.Weapon, novice.State.Skill, novice.State.Dress, novice.State.Charms).ShouldBe((WeaponId.Blade, SkillId.None, Dress.Own, 0));

        test.World.Director.Obey(veteran, RequestKind.Open, 1);
        test.World.Director.Obey(novice, RequestKind.Hold, (int)WeaponId.Knife);
        test.World.Director.Obey(novice, RequestKind.Learn, (int)SkillId.Riposte);
        novice.State.Weapon.ShouldBe(WeaponId.Knife);
        novice.State.Skill.ShouldBe(SkillId.Riposte);
        novice.State.Talents.HasFlag(Talents.Riposte).ShouldBeTrue();
        test.World.Director.Obey(novice, RequestKind.Hold, (int)WeaponId.Bare);
        novice.State.Weapon.ShouldBe(WeaponId.Knife);

        // What was only lent is taken back.
        test.World.Director.Obey(veteran, RequestKind.Open, 0);
        novice.State.Weapon.ShouldBe(WeaponId.Blade);
        novice.State.Skill.ShouldBe(SkillId.None);
        novice.State.Talents.HasFlag(Talents.Riposte).ShouldBeFalse();
        veteran.State.Weapon.ShouldBe(WeaponId.Mallet);

        test.World.Director.Obey(veteran, RequestKind.Hold, (int)WeaponId.Blade);
        veteran.State.Weapon.ShouldBe(WeaponId.Blade);
        test.World.Director.Start(veteran.Id).ShouldBeTrue();
        test.World.Director.Obey(veteran, RequestKind.Hold, (int)WeaponId.Mallet);
        veteran.State.Weapon.ShouldBe(WeaponId.Blade, "not in the middle of a battle");
    }

    /// <summary>No weapon is worth more than another: over a full combo every one of them does about the damage of the blade in the same time.</summary>
    [Test]
    public void WeaponsAreWorthTheSame()
    {
        Dictionary<WeaponId, float> worth = [];

        foreach (WeaponId weapon in new[] { WeaponId.Blade, WeaponId.Knife, WeaponId.Pole, WeaponId.Mallet })
        {
            TestWorld test = new(false);
            IReadOnlyList<Player> players = test.Begin(BattleKind.FreeForAll, 2, (RequestKind.Open, 1));
            test.RunToFight();
            Player striker = players[0];
            Player victim = players[1];
            striker.State.Weapon = weapon;
            int until = test.World.Tick + SimTime.Ticks(12);

            while (test.World.Tick < until)
            {
                test.Place(striker, new Vector3(0, 0, -1.5f));
                victim.State.Position = Vector3.Zero;
                victim.State.SafeUntil = 0;
                victim.State.Health = victim.State.MaxHealth;
                striker.Input = PlayerInput.From(test.World.Tick % 6 < 3 ? InputButtons.Attack : InputButtons.None, default, victim.Id);
                test.Run();
            }

            worth[weapon] = striker.State.Damage;
        }

        foreach ((WeaponId weapon, float damage) in worth)
        {
            (damage / worth[WeaponId.Blade]).ShouldBeInRange(0.7f, 1.4f, string.Join(", ", worth));
            damage.ShouldBeGreaterThan(0, weapon.ToString());
        }
    }

    /// <summary>In a free for all everyone stands on their own: nobody is harmed before it begins, a knockout scores, whoever fell comes back with their bag filled, and the best score when time is up wins.</summary>
    [Test]
    public void EveryoneFightsForThemselves()
    {
        TestWorld test = new(false);
        IReadOnlyList<Player> players = test.Begin(BattleKind.FreeForAll, 4, (RequestKind.Time, 180));
        MatchState match = test.World.Match;
        match.Phase.ShouldBe(MatchPhase.Intro);
        players.ShouldAllBe(player => Side.Of(player.State.Side).Ring == 0);

        foreach ((Player player, Player other) in players.SelectMany(player => players.Where(other => other != player), (player, other) => (player, other)))
        {
            player.State.Position.DistanceTo(other.State.Position).ShouldBeGreaterThan(3);
            test.World.AreRivals(player, other).ShouldBeFalse();
        }

        test.RunToFight();
        players.ShouldAllBe(player => players.All(other => other == player || test.World.AreRivals(player, other)));
        test.World.AreRivals(players[0], players[0]).ShouldBeFalse();
        match.PhaseEnd.ShouldBeInRange(test.World.Tick + SimTime.Ticks(180) - 2, test.World.Tick + SimTime.Ticks(180));

        test.Place(players[0], new Vector3(0, 0, -15));
        test.Place(players[1], new Vector3(0, 0, -13.4f));
        players[1].State.Health = 1;
        players[1].State.Tonics = 0;
        test.Tap(players[0], InputButtons.Attack);
        players[0].State.Target.ShouldBe(players[1].Id);
        test.RunUntil(() => !players[1].State.IsAlive, 60).ShouldBeTrue();
        players[0].State.Score.ShouldBe(Tuning.KnockoutScore);
        players[1].State.Tonics.ShouldBe(content.Battles[BattleKind.FreeForAll].Tonics);
        test.World.Orbs.ShouldNotBeEmpty();
        test.RunUntil(() => players[1].State.IsAlive, Tuning.RespawnTicks + 2).ShouldBeTrue();
        test.World.AreRivals(players[0], players[1]).ShouldBeTrue();

        // A fall that nobody caused is worth nothing to anyone.
        test.Fell(players[2]);
        players.Sum(player => player.State.Score).ShouldBe(Tuning.KnockoutScore);

        match.PhaseEnd = test.World.Tick + 5;
        test.Run(6);
        match.Phase.ShouldBe(MatchPhase.Cleared);
        players.ShouldAllBe(player => !players.Any(other => test.World.AreRivals(player, other)));
        test.RunUntil(() => match.Phase == MatchPhase.Results, SimTime.Ticks(5)).ShouldBeTrue();
        match.Winner.ShouldBe(players[0].Id);
        match.Elapsed.ShouldBeGreaterThan(0);
    }

    /// <summary>Whoever reaches the goal wins at once.</summary>
    [Test]
    public void AGoalEndsTheBattle()
    {
        TestWorld test = new(false);
        IReadOnlyList<Player> players = test.Begin(BattleKind.FreeForAll, 3, (RequestKind.Goal, 1000));
        test.RunToFight();
        players[2].State.Score = 1000 - Tuning.KnockoutScore;
        test.Run(2);
        test.World.Match.Phase.ShouldBe(MatchPhase.Fight);
        test.Fell(players[0], players[2]);
        test.Run(1);
        test.World.Match.Phase.ShouldBe(MatchPhase.Cleared);
        test.RunUntil(() => test.World.Match.Phase == MatchPhase.Results, SimTime.Ticks(5)).ShouldBeTrue();
        test.World.Match.Winner.ShouldBe(players[2].Id);
    }

    /// <summary>Two who reach the goal in the same moment fight on until one of them is ahead, instead of the one on top of the list being named the winner.</summary>
    [Test]
    public void TwoAtTheGoalFightOn()
    {
        TestWorld test = new(false);
        IReadOnlyList<Player> players = test.Begin(BattleKind.FreeForAll, 3, (RequestKind.Goal, 1000));
        test.RunToFight();
        players[1].State.Score = 1000;
        players[2].State.Score = 1000;
        test.Run(30);
        test.World.Match.Phase.ShouldBe(MatchPhase.Fight);
        test.Fell(players[0], players[2]);
        test.Run(1);
        test.World.Match.Phase.ShouldBe(MatchPhase.Cleared);
        test.RunUntil(() => test.World.Match.Phase == MatchPhase.Results, SimTime.Ticks(5)).ShouldBeTrue();
        test.World.Match.Winner.ShouldBe(players[2].Id);
    }

    /// <summary>With the best level when time is up it goes on until one of them pulls ahead, but not forever: after a minute it is a draw.</summary>
    [Test]
    public void ALevelBattleGoesIntoOvertime()
    {
        foreach (bool isBroken in new[] { true, false })
        {
            TestWorld test = new(false);
            IReadOnlyList<Player> players = test.Begin(BattleKind.FreeForAll, 3);
            MatchState match = test.World.Match;
            test.RunToFight();
            players[0].State.Score = 200;
            players[1].State.Score = 200;
            match.PhaseEnd = test.World.Tick + 10;
            match.IsOvertime(test.World.Tick).ShouldBeFalse();
            test.Run(200);
            match.Phase.ShouldBe(MatchPhase.Fight);
            match.IsOvertime(test.World.Tick).ShouldBeTrue();

            if (isBroken)
            {
                test.Fell(players[2], players[1]);
                test.Run(1);
                match.Phase.ShouldBe(MatchPhase.Cleared);
            }

            test.RunUntil(() => match.Phase == MatchPhase.Results, SimTime.Ticks(66)).ShouldBeTrue();
            match.Winner.ShouldBe(isBroken ? players[1].Id : 0);
        }
    }

    /// <summary>Whoever comes while a battle is under way looks on until the next one, out of everybody's reach and out of their way. When only one is left the battle is over.</summary>
    [Test]
    public void WhoeverComesLateLooksOn()
    {
        TestWorld test = new(false);
        IReadOnlyList<Player> players = test.Begin(BattleKind.FreeForAll, 2);
        test.RunToFight();
        Player late = test.Join("Late");
        late.State.IsWatching.ShouldBeTrue();
        late.State.IsAlive.ShouldBeFalse();
        late.State.Health.ShouldBe(late.State.MaxHealth);
        test.World.CenterOf(late.Id).ShouldBeNull();
        test.World.Standing.ShouldNotContain(late);
        test.World.AreRivals(players[0], late).ShouldBeFalse();
        Vector3 place = late.State.Position;
        test.Hold(late, 60, InputButtons.Attack | InputButtons.Jump, Vector3.Right);
        late.State.IsWatching.ShouldBeTrue();
        late.State.Position.ShouldBe(place);

        // A hero runs right through somebody who only looks on.
        test.Place(players[0], new Vector3(0, 0, -6));
        test.Place(players[1], new Vector3(0, 0, 14));
        late.State.Position = new Vector3(0, 0, -4);
        test.Hold(players[0], 60, InputButtons.None, Vector3.Back);
        MathF.Abs(players[0].State.Position.X).ShouldBeLessThan(0.01f);
        players[0].State.Position.Z.ShouldBeGreaterThan(-3);
        test.World.Combat.StrikePlayer(late, test.Deathblow, test.Deathblow.Power, 0, Vector3.Zero, late.State.Center).ShouldBe(StrikeOutcome.Missed);

        test.World.Remove(players[1].Id);
        test.Run(1);
        test.World.Match.Phase.ShouldBe(MatchPhase.Cleared);
        test.RunUntil(() => test.World.Match.Phase == MatchPhase.Results, SimTime.Ticks(5)).ShouldBeTrue();
        test.World.Match.Winner.ShouldBe(players[0].Id);
        Player later = test.Join("Later");
        later.State.IsWatching.ShouldBeTrue();
        test.RunUntil(() => test.World.Match.Phase == MatchPhase.Lobby, SimTime.Ticks(31)).ShouldBeTrue();
        test.World.Players.ShouldAllBe(player => player.State.IsAlive);
    }

    /// <summary>Monsters that roam a battle keep coming, but never too many, go for everyone, and score for whoever fells them.</summary>
    [Test]
    public void MonstersRoamABattle()
    {
        TestWorld test = new(false);
        IReadOnlyList<Player> players = test.Begin(BattleKind.FreeForAll, 3, (RequestKind.Monsters, 1));
        test.RunToFight();
        int most = 0;

        for (int tick = 0; tick < SimTime.Ticks(40); tick++)
        {
            foreach (Player player in players)
            {
                player.State.Health = player.State.MaxHealth;
            }

            test.Run();
            most = Math.Max(most, test.World.Enemies.Count);
        }

        most.ShouldBeInRange(3, 14);
        test.World.Match.Remaining.ShouldBe(test.World.Enemies.Count(enemy => enemy.State.Action != EnemyAction.Dying));
        players.Sum(player => player.State.Falls).ShouldBe(0);
        test.Events.ShouldContain(happened => happened.Kind == GameEventKind.Hit && players.Any(player => player.Id == happened.Target));
        int before = players[1].State.Score;
        test.RunUntil(() => test.World.Enemies.Any(enemy => enemy.State.IsTargetable), 600).ShouldBeTrue();
        test.Slay(players[1]);
        players[1].State.Score.ShouldBeGreaterThan(before);
        test.World.Match.PhaseEnd = test.World.Tick + 1;
        test.Run(2);
        test.World.Match.Phase.ShouldBe(MatchPhase.Cleared);
        test.World.Enemies.ShouldBeEmpty();
    }

    /// <summary>Teams are filled evenly, line up apart from each other, cannot harm their own, and win by what they score together, whether whoever scored it is still there or not.</summary>
    [Test]
    public void TeamsFightEachOther()
    {
        foreach (int teams in new[] { 2, 3, 4 })
        {
            TestWorld test = new(false);

            for (int index = 0; index < 13; index++)
            {
                test.Join($"Player {index}");
            }

            test.World.Director.Prepare(BattleKind.Teams);
            test.World.Director.Obey(test.World.Players[0], RequestKind.Teams, teams);
            Player joined = test.Join("Last");
            int[] sizes = [.. test.World.Players.GroupBy(player => Side.Of(player.State.Side).Team).OrderBy(team => team.Key).Select(team => team.Count())];
            sizes.Length.ShouldBe(teams);
            (sizes.Max() - sizes.Min()).ShouldBeLessThanOrEqualTo(1);
            Side.Of(joined.State.Side).Team.ShouldBeInRange(1, teams);
            test.World.Director.Obey(joined, RequestKind.Team, teams + 1);
            Side.Of(joined.State.Side).Team.ShouldBeInRange(1, teams);

            IReadOnlyList<Player> players = test.Begin(BattleKind.Teams, 14);
            test.World.Players.ShouldAllBe(player => Heading.Flat(player.State.Position).Length() < test.World.Ground.Radius);
            test.RunToFight();

            foreach ((Player player, Player other) in players.SelectMany(player => players.Where(other => other != player), (player, other) => (player, other)))
            {
                bool isFriend = Side.Of(player.State.Side).Team == Side.Of(other.State.Side).Team;
                test.World.AreRivals(player, other).ShouldBe(!isFriend);

                if (!isFriend)
                {
                    player.State.Position.DistanceTo(other.State.Position).ShouldBeGreaterThan(5);
                }
            }

            Player[] first = [.. players.Where(player => Side.Of(player.State.Side).Team == 1)];
            Player[] second = [.. players.Where(player => Side.Of(player.State.Side).Team == 2)];
            test.Fell(second[0], first[0]);
            test.Fell(second[1], first[1]);
            test.Fell(first[2], second[2]);
            test.Run(1);
            test.World.Match.TeamScores.Take(2).ShouldBe([Tuning.KnockoutScore * 2, Tuning.KnockoutScore]);
            test.World.Remove(first[0].Id);
            test.Run(1);
            test.World.Match.TeamScores[0].ShouldBe(Tuning.KnockoutScore * 2);
            test.World.Match.PhaseEnd = test.World.Tick + 1;
            test.RunUntil(() => test.World.Match.Phase == MatchPhase.Results, SimTime.Ticks(5)).ShouldBeTrue();
            test.World.Match.Winner.ShouldBe(1);
            test.RunUntil(() => test.World.Match.Phase == MatchPhase.Lobby, SimTime.Ticks(31)).ShouldBeTrue();
            Side.Of(second[0].State.Side).ShouldBe(new Side(0, 2), "a team stays together for the next battle");
        }
    }

    /// <summary>Whoever comes while a round of monsters is fought joins in with the next one, and whoever comes between two rounds at once.</summary>
    [Test]
    public void LateComersJoinTheNextRound()
    {
        TestWorld test = new(false);
        Player player = test.Join();
        test.World.Director.Start(player.Id);
        Player early = test.Join("Early");
        early.State.IsAlive.ShouldBeTrue();
        test.RunToFight();
        Player late = test.Join("Late");
        late.State.IsWatching.ShouldBeTrue();
        test.RunUntil(() => test.World.Match.Phase == MatchPhase.Cleared, 4000, () => test.Slay(player)).ShouldBeTrue();
        late.State.IsWatching.ShouldBeTrue();
        test.RunUntil(() => test.World.Match.Phase == MatchPhase.Intro, 600).ShouldBeTrue();
        test.World.Match.Round.ShouldBe(2);
        late.State.IsAlive.ShouldBeTrue();
        late.State.Health.ShouldBe(late.State.MaxHealth);
    }

    /// <summary>When everybody leaves whom a round was fought by, it begins anew with those who have been looking on, rather than going on without anyone.</summary>
    [Test]
    public void WhoeverIsLeftFightsTheRound()
    {
        TestWorld test = new(false);
        Player player = test.Join();
        test.World.Director.Start(player.Id);
        test.RunToFight();
        Player late = test.Join("Late");
        late.State.IsWatching.ShouldBeTrue();
        test.World.Remove(player.Id);
        test.Run(2);
        late.State.IsAlive.ShouldBeTrue();
        (test.World.Match.Phase, test.World.Match.Round).ShouldBe((MatchPhase.Intro, 1));
        test.RunToFight();
        test.RunUntil(() => test.World.Match.Phase == MatchPhase.Cleared, 4000, () => test.Slay(late)).ShouldBeTrue();
    }

    /// <summary>With more players come more monsters, up to what the arena has room for, and beyond that tougher ones. For every eight players there is a boss.</summary>
    [Test]
    public void ACrowdMeetsMoreMonsters()
    {
        MonsterWaves waves = new(new TestWorld(false).World);
        RoundDefinition round = content.Rounds.All[3];
        int before = 0;

        foreach (int players in new[] { 1, 4, 8, 16, 32 })
        {
            (IReadOnlyList<EnemyKind> kinds, float strength) = waves.Draw(round, false, players, 1000);
            kinds.Count.ShouldBeGreaterThan(before);
            strength.ShouldBeInRange(1, 2.6f);
            before = kinds.Count;
            (IReadOnlyList<EnemyKind> few, float tough) = waves.Draw(round, true, players, 12);
            few.Count.ShouldBeLessThanOrEqualTo(12);
            few[0].ShouldBe(round.Pool[^1]);
            tough.ShouldBeGreaterThanOrEqualTo(few.Count < kinds.Count - 3 ? strength : 1);
        }

        waves.Bosses(1).ShouldBe((1, 1));
        waves.Bosses(8).Count.ShouldBe(1);
        waves.Bosses(9).Count.ShouldBe(2);
        waves.Bosses(32).Count.ShouldBe(4);
        waves.Bosses(8).Strength.ShouldBeGreaterThan(waves.Bosses(3).Strength);

        TestWorld test = new(false);
        test.Begin(BattleKind.Rounds, 32);
        test.World.Scene.ShouldBe(SceneId.GreatCourt);
        test.World.Match.Round = content.Rounds.All.Count - 1;
        test.World.Match.Phase = MatchPhase.Cleared;
        test.World.Match.PhaseEnd = test.World.Tick;
        test.RunUntil(() => test.World.Match is { Phase: MatchPhase.Fight }, 600).ShouldBeTrue();
        test.World.Enemies.Count(enemy => enemy.Definition.Weight == EnemyWeight.Boss).ShouldBe(4);
        test.World.Enemies.Select(enemy => enemy.State.Position).ShouldBeUnique();
    }

    /// <summary>The leader can end a battle for everyone at any time, and nobody else can.</summary>
    [Test]
    public void TheLeaderEndsABattle()
    {
        foreach (BattleDefinition battle in content.Battles.All)
        {
            TestWorld test = new(false);
            IReadOnlyList<Player> players = test.Begin(battle.Kind, 5);
            test.RunToFight();
            test.Run(30);
            test.World.Director.Obey(players[1], RequestKind.Stop, 0);
            test.World.Match.Phase.ShouldBe(MatchPhase.Fight, battle.Name);
            test.World.Director.Obey(players[0], RequestKind.Stop, 0);
            test.World.Match.Phase.ShouldBe(MatchPhase.Lobby, battle.Name);
            players.ShouldAllBe(player => player.State.IsAlive && player.State.Fence == 0 && player.State.MaxHealth == Tuning.MaxHealth && Side.Of(player.State.Side).Ring == 0, battle.Name);
            test.World.Capture().Entities.Values.ShouldNotContain(entity => entity.Type == EntityType.Bout, battle.Name);
            test.Run(2);
            test.World.Enemies.ShouldAllBe(enemy => !enemy.Definition.IsFoe, battle.Name);
            test.World.Director.Start(players[0].Id).ShouldBeTrue(battle.Name);
        }
    }

    /// <summary>The leader can take the tools away again while somebody holds a swing of one back: they stand there with the blade, and nothing else happens.</summary>
    [Test]
    public void AHeldSwingEndsWithItsTool()
    {
        TestWorld test = new(false);
        Player leader = test.Join();
        Player other = test.Join("Other");
        test.World.Director.Obey(leader, RequestKind.Open, 1);
        test.World.Director.Obey(other, RequestKind.Hold, (int)WeaponId.Mallet);
        other.State.Weapon.ShouldBe(WeaponId.Mallet);
        other.Input = PlayerInput.From(InputButtons.Attack, Vector3.Zero);
        test.RunUntil(() => other.State.Action == PlayerAction.Charge, 60).ShouldBeTrue();
        test.Run(5);
        test.World.Director.Obey(leader, RequestKind.Open, 0);
        other.State.Weapon.ShouldBe(WeaponId.Blade);
        other.Input = default;
        test.Run(2);
        other.State.Action.ShouldBe(PlayerAction.Idle);
        test.Tap(other, InputButtons.Attack);
        other.State.Action.ShouldBe(PlayerAction.Move);
    }

    /// <summary>Every kind of battle goes on without trouble while players mash their buttons, come and go, up to the full number of them, and nothing leaves the arena.</summary>
    [Test]
    public void AnythingGoes()
    {
        foreach (BattleDefinition battle in content.Battles.All)
        {
            Random random = new(5 + (int)battle.Kind);
            TestWorld test = new(false, 11);
            test.Begin(battle.Kind, 32, (RequestKind.Monsters, 1), (RequestKind.Open, 1), (RequestKind.Partners, 2), (RequestKind.Teams, 4));

            for (int tick = 0; tick < 1500; tick++)
            {
                foreach (Player player in test.World.Players)
                {
                    if ((tick + player.Id) % 8 == 0)
                    {
                        CommandCode command = random.Next(14) == 0 ? (CommandCode)random.Next(1, 12) : CommandCode.None;
                        player.Input = PlayerInput.From((InputButtons)random.Next(32), new Vector3(random.NextSingle() - 0.5f, 0, random.NextSingle() - 0.5f) * 3, random.Next(60), command);
                    }

                    Heading.Flat(player.State.Position).Length().ShouldBeLessThanOrEqualTo(test.World.Ground.Radius, battle.Name);
                }

                if (tick % 90 == 0 && test.World.Players.Count > 6)
                {
                    test.World.Remove(test.World.Players[random.Next(test.World.Players.Count)].Id);
                }
                else if (tick % 70 == 0)
                {
                    test.World.Add("New", Appearance.Plain);
                }

                test.Run();
            }

            test.World.Players.Count.ShouldBeGreaterThan(5, battle.Name);
            test.World.Capture().Entities.Count.ShouldBeGreaterThan(6, battle.Name);
        }
    }
}
