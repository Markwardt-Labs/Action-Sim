namespace Markwardt.LingeringSky;

/// <summary>
/// The battles as a player meets them on the real screen: the page of the lobby, what the display says about each kind of battle, and
/// how somebody who only looks on follows the others.
/// </summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class BattleDisplayTests(Node testScene) : TestClass(testScene)
{
    private readonly Playhouse house = new(testScene);
    private readonly IGameContent content = TestWorld.Content;
    private readonly Shortcut shortcut = new();
    private readonly HitDefinition deathblow = new() { Start = 0, End = 1, Power = 100000, Flags = HitFlags.Finisher };

    private SceneDriver Driver => house.Driver;

    private TestGame Game => house.Game;

    private World Hosted => house.Hosted;

    private MatchState Match => house.Hosted.Match;

    /// <summary>Builds what makes the screens, as the game does when it starts.</summary>
    [SetupAll]
    public void Build()
        => house.Build();

    /// <summary>Takes down what plays the sounds, a moment after they have stopped, as the game does when it ends.</summary>
    /// <returns>A task that ends once everything is taken down.</returns>
    [CleanupAll]
    public async Task Clear()
        => await house.Clear();

    /// <summary>Lets go of every key and takes down whatever a test that failed has left standing.</summary>
    /// <returns>A task that ends once the scene is empty again.</returns>
    [Cleanup]
    public async Task Strike()
        => await house.Strike();

    /// <summary>
    /// The leader opens the page of the lobby with a key, turns every line of it with the keys and has the host follow, reads who is
    /// there and what is still missing, and begins the battle from it, which closes the page.
    /// </summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task TheLeaderSetsUpABattle()
    {
        house.Matchmaker.Game = new TestGame();
        GameScreen screen = await house.Enter();
        LobbyScreen page = house.Find<LobbyScreen>(screen);
        page.Visible.ShouldBeFalse();
        await Driver.Tap(Key.Tab);
        page.Visible.ShouldBeTrue();
        screen.Controls.IsEnabled.ShouldBeFalse();
        Line(page, "Battle").HasFocus().ShouldBeTrue();
        Texts(page).ShouldContain("Ada (leader)");
        Texts(page).ShouldContain("Everything is ready.");

        await Driver.Tap(Key.Right);
        (await Driver.Until(() => Match.Kind == BattleKind.FreeForAll && Labels(page).Contains("First to"))).ShouldBeTrue();
        Line(page, "Battle").HasFocus().ShouldBeTrue("the line that is turned keeps the focus");
        Line(page, "Battle").Named.ShouldBe("Free for All");
        Labels(page).ShouldBe(["Battle", "Time", "First to", "Monsters", "Weapons and skills", "Arena", "Weapon", "Skill"]);
        Texts(page).ShouldContain("Free for All needs at least 2 players");
        Start(page).Disabled.ShouldBeTrue();
        GameClient bo = Game.Join("Bo");
        (await Driver.Until(() => Texts(page).Contains("Bo") && !Start(page).Disabled)).ShouldBeTrue();
        Texts(page).ShouldContain("2 of 32 players");

        // Every line reaches the host, and comes to what the host makes of it.
        foreach ((string label, Func<int> value) in new (string, Func<int>)[] { ("Time", () => Match.Time), ("First to", () => Match.Goal), ("Monsters", () => Match.HasMonsters ? 1 : 0), ("Weapons and skills", () => Match.IsOpen ? 1 : 0), ("Arena", () => Match.Arena) })
        {
            int before = value();
            Line(page, label).GrabFocus();
            await Driver.Tap(Key.Right);
            (await Driver.Until(() => value() != before)).ShouldBeTrue(label);
        }

        (await Driver.Until(() => !Line(page, "Weapon").IsLocked && Texts(page).Contains("For this battle everyone can use everything."))).ShouldBeTrue();
        Line(page, "Weapon").GrabFocus();
        await Driver.Tap(Key.Right);
        (await Driver.Until(() => Game.PlayerOf(screen.Client).State.Weapon != WeaponId.Blade && screen.World.Self?.Weapon == Game.PlayerOf(screen.Client).State.Weapon)).ShouldBeTrue();
        (await Driver.Until(() => Texts(page).Contains(content.Weapons[Game.PlayerOf(screen.Client).State.Weapon].Text))).ShouldBeTrue();
        Line(page, "Skill").GrabFocus();
        await Driver.Tap(Key.Right);
        (await Driver.Until(() => Game.PlayerOf(screen.Client).State.Skill != SkillId.None)).ShouldBeTrue();

        // The other kinds of battle have lines of their own.
        Line(page, "Battle").GrabFocus();
        await Driver.Tap(Key.Right);
        (await Driver.Until(() => Match.Kind == BattleKind.Teams && Labels(page).Contains("Team"))).ShouldBeTrue();
        int team = Side.Of(Game.PlayerOf(screen.Client).State.Side).Team;
        Line(page, "Teams").Step(2);
        (await Driver.Until(() => Match.Teams == 4)).ShouldBeTrue();
        (await Driver.Until(() => Labels(page).Contains("Team"))).ShouldBeTrue();
        Line(page, "Team").GrabFocus();
        await Driver.Tap(Key.Right);
        (await Driver.Until(() => Side.Of(Game.PlayerOf(screen.Client).State.Side).Team != team)).ShouldBeTrue();
        Line(page, "Battle").GrabFocus();
        await Driver.Tap(Key.Right);
        (await Driver.Until(() => Match.Kind == BattleKind.Tournament && Labels(page).Contains("Each side"))).ShouldBeTrue();
        Line(page, "Each side").Step(1);
        (await Driver.Until(() => Match.Partners == 2)).ShouldBeTrue();
        Line(page, "Fights to win").Step(1);
        (await Driver.Until(() => Match.Goal == 2)).ShouldBeTrue();

        await Driver.Tap(Key.Tab);
        page.Visible.ShouldBeFalse();
        screen.Controls.IsEnabled.ShouldBeTrue();
        (await house.Reads("Two against two, first to win 2 fights, 90 seconds each, every weapon and skill for all")).ShouldBeTrue();
        await Driver.Tap(Key.Tab);
        await Driver.Tap(Key.Escape);
        page.Visible.ShouldBeFalse();
        house.Find<PauseMenu>(screen).Visible.ShouldBeFalse();
        await Driver.Tap(Key.Tab);
        Driver.Press(page, "Back to the lobby");
        page.Visible.ShouldBeFalse();
        await Driver.Tap(Key.Tab);
        Driver.Press(page, "Start the battle");
        (await Driver.Until(() => Match.Phase == MatchPhase.Intro)).ShouldBeTrue();
        (await Driver.Until(() => !page.Visible && screen.Controls.IsEnabled)).ShouldBeTrue();
        bo.Status.ShouldBe(ClientStatus.Playing);
        await house.Leave(screen);
    }

    /// <summary>Whoever does not lead can read the rules on the page but not turn them, and still chooses for their own hero, who brings what it has found.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task OthersOnlyReadTheRules()
    {
        house.Matchmaker.Game = new TestGame(battle: BattleKind.Teams);
        GameClient bo = Game.Join("Bo");
        Game.RunUntil(() => bo.Status == ClientStatus.Playing).ShouldBeTrue();
        HeroRecord hero = shortcut.To(StoryBeat.End, WeaponId.Pole).Hero;
        GameScreen screen = await house.Enter(hero);
        Player own = Game.PlayerOf(screen.Client);
        own.State.Weapon.ShouldBe(WeaponId.Pole);
        LobbyScreen page = house.Find<LobbyScreen>(screen);
        await Driver.Tap(Key.Tab);
        Texts(page).ShouldContain("Bo (leader)");
        Texts(page).ShouldContain("The leader begins the battle.");
        Driver.Below(page).OfType<Button>().Select(button => button.Text).ShouldBe(["Back to the lobby"]);

        foreach (LookPicker line in Driver.Below(page).OfType<LookPicker>())
        {
            line.IsLocked.ShouldBe(line.Label is not ("Weapon" or "Skill" or "Clothes" or "Team"), line.Label);
        }

        LookPicker locked = Line(page, "Battle");
        await Driver.Click(locked, new Vector2(locked.Size.X - 60, 15));
        locked.Named.ShouldBe("Team Battle");
        Line(page, "Clothes").GrabFocus();
        Dress worn = own.State.Dress;
        await Driver.Tap(Key.Right);
        (await Driver.Until(() => own.State.Dress != worn)).ShouldBeTrue();
        Line(page, "Weapon").GrabFocus();
        await Driver.Tap(Key.Left);
        (await Driver.Until(() => own.State.Weapon != WeaponId.Pole)).ShouldBeTrue();

        // What the host does not obey goes back to what is so.
        own.State.Action = PlayerAction.Fallen;
        WeaponId kept = own.State.Weapon;
        Line(page, "Weapon").Step(1);
        Line(page, "Weapon").Named.ShouldNotBe(content.Weapons[kept].Name);
        (await Driver.Until(() => Line(page, "Weapon").Named == content.Weapons[kept].Name)).ShouldBeTrue();
        own.State.Weapon.ShouldBe(kept);
        own.State.Action = PlayerAction.Idle;

        // The leader's changes show at once.
        Hosted.Director.Obey(Game.PlayerOf(bo), RequestKind.Battle, (int)BattleKind.Tournament);
        (await Driver.Until(() => Line(page, "Battle").Named == "Tournament")).ShouldBeTrue();
        Labels(page).ShouldNotContain("Team");
        await house.Leave(screen);
    }

    /// <summary>
    /// A free for all from the first count to the scores: the rules, the countdown, the clock, the last seconds, a draw that goes
    /// into overtime, the winner in the middle of the picture and then the board with everybody's figures.
    /// </summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task AFreeForAllIsShown()
    {
        house.Matchmaker.Game = new TestGame(battle: BattleKind.FreeForAll);
        GameScreen screen = await house.Enter();
        GameClient bo = Game.Join("Bo");
        Player hero = Game.PlayerOf(screen.Client);
        (await house.Reads("Free for All")).ShouldBeTrue();
        (await house.Reads("Press Enter to start the battle")).ShouldBeTrue();
        Player rival = Game.PlayerOf(bo);
        await Driver.Tap(Key.Enter);
        (await house.Reads("FREE FOR ALL")).ShouldBeTrue();
        (await house.Reads("5:00")).ShouldBeTrue();
        (await Driver.Until(() => MathF.Abs(Heading.Wrap(screen.Camera.Yaw - hero.State.Yaw)) < 0.3f)).ShouldBeTrue("the camera stands behind the hero");
        (await house.Reads("3")).ShouldBeTrue();
        (await house.Reads("FIGHT")).ShouldBeTrue();
        (await house.Reads("4:5")).ShouldBeTrue();
        (await Driver.Until(() => screen.World.Targets.Any(target => target.Id == rival.Id && target.IsPlayer))).ShouldBeTrue();

        Fell(rival, hero);
        (await house.Reads("Ada felled Bo")).ShouldBeTrue();
        (await house.Reads($"{Tuning.KnockoutScore}")).ShouldBeTrue();
        Fell(hero, rival);
        (await house.Reads("YOU FELL")).ShouldBeTrue();
        await Driver.Tap(Key.Tab);
        (await house.Reads("SCORES")).ShouldBeTrue();
        house.Ui.Written.ShouldContain("Press Tab to close this");
        house.Ui.Written.ShouldContain("KOs");
        house.Ui.Written.ShouldNotContain("Foes");
        await Driver.Tap(Key.Tab);
        (await house.Shown()).ShouldNotContain("SCORES");

        Match.PhaseEnd = Hosted.Tick + 100;
        (await house.Reads("0:01")).ShouldBeTrue();
        (await house.Reads("OVERTIME")).ShouldBeTrue();
        house.Ui.Written.ShouldContain("The next to pull ahead wins");
        (await Driver.Until(() => rival.State.IsAlive, 8)).ShouldBeTrue();
        Fell(rival, hero);
        (await house.Reads("BATTLE OVER")).ShouldBeTrue();
        (await house.Reads("ADA WINS")).ShouldBeTrue();
        house.Ui.Written.ShouldNotContain("Damage", "whoever has won is seen first");
        (await house.Reads("Damage", 8)).ShouldBeTrue();
        house.Ui.Written.ShouldContain("ADA WINS");
        house.Ui.Written.ShouldContain(written => written.StartsWith("Press Enter to return to the lobby", StringComparison.Ordinal));
        await Driver.Tap(Key.Enter);
        (await Driver.Until(() => Match.Phase == MatchPhase.Lobby)).ShouldBeTrue();
        await house.Leave(screen);
    }

    /// <summary>Teams have names, colors and totals of their own, on the heroes as well as in the scores, and nobody aims at a teammate.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task TeamsAreToldApart()
    {
        house.Matchmaker.Game = new TestGame(battle: BattleKind.Teams);
        GameScreen screen = await house.Enter();
        GameClient[] others = [Game.Join("Bo"), Game.Join("Cy"), Game.Join("Di")];
        TeamPalette palette = new();
        Player hero = Game.PlayerOf(screen.Client);
        (await Driver.Until(() => screen.World.Scores.Count == 4)).ShouldBeTrue();
        Side.Of(hero.State.Side).Team.ShouldBe(1);
        await Driver.Tap(Key.Enter);
        (await house.Reads("You fight for Coral")).ShouldBeTrue();
        (await house.Reads("FIGHT")).ShouldBeTrue();
        house.Ui.Written.ShouldContain("CORAL");
        house.Ui.Written.ShouldContain("AZURE");
        Player friend = others.Select(Game.PlayerOf).Single(player => Side.Of(player.State.Side).Team == 1);
        Player[] foes = [.. others.Select(Game.PlayerOf).Where(player => player != friend)];
        (await Driver.Until(() => screen.World.Targets.Count(target => target.IsPlayer) == 2)).ShouldBeTrue();
        screen.World.Targets.ShouldNotContain(target => target.Id == friend.Id);
        screen.World.Player(friend.Id).ShouldNotBeNull().Badge.ShouldBe(palette.Color(1));
        screen.World.Player(foes[0].Id).ShouldNotBeNull().Badge.ShouldBe(palette.Color(2));
        Fell(foes[0], friend);
        (await Driver.Until(() => screen.World.Match.TeamScores[0] == Tuning.KnockoutScore)).ShouldBeTrue();
        await Driver.Tap(Key.Tab);
        (await house.Reads("SCORES")).ShouldBeTrue();
        house.Ui.Written.ShouldContain("Coral");
        house.Ui.Written.ShouldContain("Azure");
        Match.PhaseEnd = Hosted.Tick + 2;
        (await house.Reads("CORAL WINS")).ShouldBeTrue();
        EffectLayer effects = house.Find<EffectLayer>(screen);
        MultiMesh sparks = effects.GetChildren().OfType<MultiMeshInstance3D>().Single().Multimesh;
        (await Driver.Until(() => sparks.VisibleInstanceCount > 10)).ShouldBeTrue("the winners stand in falling paper");
        await house.Leave(screen);
    }

    /// <summary>
    /// A tournament as one of its fighters meets it: the bracket, the own bout with both sides at the top, the fence around the court,
    /// and after a defeat the others, whom the keys go through, down to the champion.
    /// </summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task ATournamentIsFoughtAndWatched()
    {
        house.Matchmaker.Game = new TestGame(battle: BattleKind.Tournament);
        GameScreen screen = await house.Enter();
        GameClient[] others = [.. Enumerable.Range(0, 7).Select(index => Game.Join($"Rival {index + 1}"))];
        Player hero = Game.PlayerOf(screen.Client);
        (await Driver.Until(() => screen.World.Scores.Count == 8)).ShouldBeTrue();
        Hosted.Director.Obey(hero, RequestKind.Goal, 2);
        await Driver.Tap(Key.Enter);
        (await house.Reads("TOURNAMENT")).ShouldBeTrue();
        (await house.Reads("Semifinal")).ShouldBeTrue("the draw is shown to everyone");
        house.Ui.Written.Count(written => written.StartsWith("Rival ", StringComparison.Ordinal)).ShouldBeGreaterThanOrEqualTo(7);
        (await Driver.Until(() => screen.World.Bout?.Phase == BoutPhase.Ready || screen.World.Bouts.Any(bout => bout.IsOn), 10)).ShouldBeTrue();

        // The plaza has two courts, so the own bout may have to wait for one of the first. Those are decided at once.
        (await Driver.Until(() =>
        {
            Decide(bout => bout.SideOf(hero.Id) == 0);
            return screen.World.Bout is { Phase: BoutPhase.Ready } own && own.SideOf(hero.Id) != 0;
        }, 40)).ShouldBeTrue();
        BoutState bout = screen.World.Bout.ShouldNotBeNull();
        Player opponent = Hosted.FindPlayer(bout.First == hero.Id ? bout.Second : bout.First).ShouldNotBeNull();
        (await house.Reads("QUARTERFINAL")).ShouldBeTrue();
        house.Ui.Written.ShouldContain(opponent.Name);
        (await Driver.Until(() => Driver.Below(screen).OfType<CourtFence>().Any(fence => fence.IsLit))).ShouldBeTrue();
        (await house.Reads("FIGHT")).ShouldBeTrue();
        house.Ui.Written.ShouldContain("Quarterfinal");
        (await Driver.Until(() => screen.World.Targets.Any(target => target.Id == opponent.Id))).ShouldBeTrue();
        screen.World.Targets.Count.ShouldBe(1);
        Fell(hero, opponent);
        (await house.Reads("FIGHT OVER")).ShouldBeTrue();
        (await house.Reads("FIGHT 2")).ShouldBeTrue();
        (await Driver.Until(() => screen.World.Bout?.Phase == BoutPhase.Fight)).ShouldBeTrue();
        Fell(hero, opponent);
        (await house.Reads("DECIDED")).ShouldBeTrue();
        (await house.Reads("You are out of the tournament", 10)).ShouldBeTrue();
        (await Driver.Until(() => screen.World.Self is { IsWatching: true } && screen.World.Watched != 0, 20)).ShouldBeTrue();
        int watched = screen.World.Watched;
        watched.ShouldNotBe(hero.Id);
        screen.World.Bout.ShouldNotBeNull().SideOf(watched).ShouldNotBe(0);
        (await house.Shown()).ShouldContain(screen.World.NameOf(watched));
        await Driver.Tap(Key.J);
        (await Driver.Until(() => screen.World.Watched != watched)).ShouldBeTrue();
        await Driver.Tap(Key.Shift);
        (await Driver.Until(() => screen.World.Watched == watched)).ShouldBeTrue();
        await Driver.Tap(Key.Tab);
        (await house.Reads("Press Tab to close this")).ShouldBeTrue();
        house.Ui.Written.ShouldContain("Final");
        await Driver.Tap(Key.Tab);

        (await Driver.Until(() =>
        {
            Decide(_ => true);
            return Match.Phase == MatchPhase.Results;
        }, 90)).ShouldBeTrue();
        Player champion = Hosted.FindPlayer(Match.Winner).ShouldNotBeNull();
        (await house.Reads($"{champion.Name} is champion".ToUpperInvariant())).ShouldBeTrue();
        (await Driver.Until(() => screen.World.Watched == champion.Id)).ShouldBeTrue();
        (await house.Reads("Quarterfinal", 8)).ShouldBeTrue("the bracket comes up after a while");
        others.ShouldAllBe(other => other.Status == ClientStatus.Playing);
        await house.Leave(screen);
    }

    /// <summary>Whoever joins while a battle is under way is told that they look on and until when, follows whom they choose, and cannot do anything else.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task ALateComerFollowsTheFight()
    {
        foreach ((BattleKind kind, string prospect) in new[] { (BattleKind.FreeForAll, "You join in with the next battle"), (BattleKind.Rounds, "You join in with the next round"), (BattleKind.Tournament, "You join in with the next battle") })
        {
            house.Matchmaker.Game = new TestGame(battle: kind);
            GameClient bo = Game.Join("Bo");
            GameClient cy = Game.Join("Cy");
            Game.RunUntil(() => cy.Status == ClientStatus.Playing).ShouldBeTrue();
            bo.Start();
            Game.RunUntil(() => Match.Phase == MatchPhase.Fight).ShouldBeTrue();
            GameScreen screen = await house.Enter();
            Player hero = Game.PlayerOf(screen.Client);
            screen.World.Self.ShouldNotBeNull().IsWatching.ShouldBeTrue();
            (await house.Reads(prospect)).ShouldBeTrue();
            (await Driver.Until(() => screen.World.Watched != 0)).ShouldBeTrue();
            (await house.Shown()).ShouldContain("You watch");
            house.Ui.Written.ShouldNotContain("ACTIONS");
            screen.World.Viewed.ShouldBe(screen.World.Watched);
            int first = screen.World.Watched;
            await Driver.Tap(Key.Q);
            screen.World.Watched.ShouldNotBe(first);
            await Driver.Tap(Key.Up);
            screen.World.Watched.ShouldBe(first);
            Player followed = Hosted.FindPlayer(first).ShouldNotBeNull();
            (await Driver.Until(() => hero.Input.Target == first)).ShouldBeTrue("the host is told whom they follow");
            (await Driver.Until(() => screen.World.Focus.DistanceTo(followed.State.Position) < 1.5f)).ShouldBeTrue();
            screen.World.Player(hero.Id).ShouldNotBeNull().Visible.ShouldBeFalse();
            hero.State.IsWatching.ShouldBeTrue();
            await house.Leave(screen);
        }
    }

    /// <summary>The menu over a battle lets the leader end it for everyone, and nobody else.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task TheLeaderEndsABattleFromTheMenu()
    {
        house.Matchmaker.Game = new TestGame(battle: BattleKind.FreeForAll);
        GameScreen screen = await house.Enter();
        GameClient bo = Game.Join("Bo");
        PauseMenu menu = house.Find<PauseMenu>(screen);
        (await Driver.Until(() => screen.World.Scores.Count == 2)).ShouldBeTrue();
        await Driver.Tap(Key.Escape);
        Stop().Visible.ShouldBeFalse("there is no battle in the lobby");
        await Driver.Tap(Key.Escape);
        await Driver.Tap(Key.Enter);
        (await Driver.Until(() => screen.World.Match.Phase == MatchPhase.Intro)).ShouldBeTrue();
        await Driver.Tap(Key.Escape);
        Stop().Visible.ShouldBeTrue();
        Driver.Press(menu, "End the battle");
        menu.Visible.ShouldBeFalse();
        (await Driver.Until(() => screen.World.Match.Phase == MatchPhase.Lobby)).ShouldBeTrue();
        Match.Leader = Game.PlayerOf(bo).Id;
        bo.Start();
        (await Driver.Until(() => screen.World.Match.Phase == MatchPhase.Intro)).ShouldBeTrue();
        await Driver.Tap(Key.Escape);
        Stop().Visible.ShouldBeFalse();
        await house.Leave(screen);

        Button Stop()
            => Driver.Below(menu).OfType<Button>().Single(button => button.Text == "End the battle");
    }

    /// <summary>In a crowd the picture keeps to what matters to the player: blows far off only leave a few sparks and no line, names fade with distance, and the scores show the best and always oneself.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task ACrowdStaysReadable()
    {
        house.Matchmaker.Game = new TestGame(battle: BattleKind.FreeForAll);
        GameScreen screen = await house.Enter();
        GameClient[] others = [.. Enumerable.Range(0, 11).Select(index => Game.Join($"Rival {index + 1}"))];
        Player hero = Game.PlayerOf(screen.Client);
        (await Driver.Until(() => screen.World.Scores.Count == 12)).ShouldBeTrue();
        screen.World.IsCrowded.ShouldBeTrue();
        (await house.Shown()).ShouldContain("12 players");
        Hosted.Scene.ShouldBe(SceneId.Forecourt);
        Match.Phase = MatchPhase.Intro;
        Match.PhaseEnd = int.MaxValue;
        Player near = Game.PlayerOf(others[0]);
        Player far = Game.PlayerOf(others[1]);
        hero.State.Position = new Vector3(0, 0, -20);
        near.State.Position = new Vector3(3, 0, -20);
        far.State.Position = new Vector3(0, 0, 24);
        (await Driver.Until(() => screen.World.SelfPosition.DistanceTo(hero.State.Position) < 0.5f && screen.World.Player(far.Id) is { } shown && shown.Position.DistanceTo(far.State.Position) < 0.5f)).ShouldBeTrue();
        screen.World.Player(far.Id).ShouldNotBeNull().Closeness.ShouldBe(0);
        screen.World.Player(near.Id).ShouldNotBeNull().Closeness.ShouldBe(1);
        EffectLayer effects = house.Find<EffectLayer>(screen);
        MultiMesh sparks = effects.GetChildren().OfType<MultiMeshInstance3D>().Single().Multimesh;
        (await Driver.Until(() => sparks.VisibleInstanceCount == 0)).ShouldBeTrue();
        Vector3 aside = new(0, 1, -4);
        int faint = await Sparks(aside);
        int bright = await Sparks(near.State.Center);
        faint.ShouldBeInRange(1, 6);
        bright.ShouldBeGreaterThan(faint * 2);
        Hosted.Emit(GameEventKind.Downed, others[2].PlayerId, others[3].PlayerId, 0, 0, aside);
        Hosted.Emit(GameEventKind.Downed, others[4].PlayerId, near.Id, 0, 0, near.State.Center);
        (await house.Reads("felled Rival 1")).ShouldBeTrue();
        house.Ui.Written.ShouldNotContain(written => written.Contains("felled Rival 4", StringComparison.Ordinal));
        others[5].Status.ShouldBe(ClientStatus.Playing);
        await house.Leave(screen);

        async Task<int> Sparks(Vector3 place)
        {
            (await Driver.Until(() => sparks.VisibleInstanceCount == 0)).ShouldBeTrue();
            Hosted.Emit(GameEventKind.Hit, others[2].PlayerId, others[3].PlayerId, 20, 0, place);
            (await Driver.Until(() => sparks.VisibleInstanceCount > 0)).ShouldBeTrue();
            return sparks.VisibleInstanceCount;
        }
    }

    /// <summary>There is room for the best few in the scores. Whoever is not among them takes the last place, with the rank they really have.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task TheScoresAlwaysShowOneself()
    {
        house.Matchmaker.Game = new TestGame();
        GameScreen screen = await house.Enter();
        ScorePanel panel = house.Find<ScorePanel>(screen);
        ScoreLine[] lines = [.. Enumerable.Range(1, 9).Select(id => new ScoreLine(id, $"{id}", Appearance.Plain, new PlayerState()))];
        panel.Pick(lines, 2, 5).ShouldBe([0, 1, 2, 3, 4]);
        panel.Pick(lines, 5, 5).ShouldBe([0, 1, 2, 3, 4]);
        panel.Pick(lines, 6, 5).ShouldBe([0, 1, 2, 3, 5]);
        panel.Pick(lines, 9, 1).ShouldBe([8]);
        panel.Pick(lines, 77, 3).ShouldBe([0, 1, 2]);
        panel.Pick(lines[..2], 2, 5).ShouldBe([0, 1]);
        panel.Pick([], 2, 5).ShouldBeEmpty();
        await house.Leave(screen);
    }

    /// <summary>A fence rises around a court that is fought on, with light on the ground below it, and goes out again afterward.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task AFenceRisesAroundACourt()
    {
        foreach (ArenaDefinition arena in content.Arenas.All)
        {
            house.Watch.Found.Clear();
            ArenaView view = house.Show(new ArenaView(house.Backstage.Kit, arena));
            CourtFence[] fences = [.. Driver.Below(view).OfType<CourtFence>()];
            fences.Select(fence => fence.Position).ShouldBe(arena.Courts.Select(court => court.Center));
            BoutState bout = new() { Phase = BoutPhase.Fight, Court = 2 };
            view.Follow(MatchPhase.Fight, [bout]);
            fences.Select(fence => fence.IsLit).ShouldBe(arena.Courts.Select((_, index) => index == 1));
            (await Driver.Until(() => Wall(fences[1]).Visible)).ShouldBeTrue();
            Wall(fences[0]).Visible.ShouldBeFalse();
            bout.Phase = BoutPhase.Done;
            view.Follow(MatchPhase.Fight, [bout]);
            (await Driver.Until(() => !Wall(fences[1]).Visible)).ShouldBeTrue();
            await house.Leave(view);
        }

        MeshInstance3D Wall(CourtFence fence)
            => fence.GetChildren().OfType<MeshInstance3D>().Single(part => part is not GroundRing);
    }

    /// <summary>What battle mode says of times, goals and stages reads well.</summary>
    [Test]
    public void TheRulesReadWell()
    {
        BattleWords words = new();
        words.Clock(0).ShouldBe("0:00");
        words.Clock(-50).ShouldBe("0:00");
        words.Clock(1).ShouldBe("0:01");
        words.Clock(SimTime.Ticks(61)).ShouldBe("1:01");
        words.Clock(SimTime.Ticks(300)).ShouldBe("5:00");
        words.Span(90).ShouldBe("90 seconds");
        words.Span(300).ShouldBe("5 minutes");
        words.Stage(1, 1).ShouldBe("Final");
        words.Stage(1, 5).ShouldBe("Round 1");
        words.Stage(3, 5).ShouldBe("Quarterfinal");
        words.Goal(content.Battles[BattleKind.FreeForAll], 0).ShouldBe("None");
        words.Goal(content.Battles[BattleKind.FreeForAll], 1000).ShouldBe("1000 points");
        words.Goal(content.Battles[BattleKind.Tournament], 2).ShouldBe("2");
        words.Rules(content.Battles[BattleKind.Rounds], new MatchState()).ShouldBeEmpty();
        words.Rules(content.Battles[BattleKind.Teams], new MatchState { Kind = BattleKind.Teams, Time = 300, Goal = 2000, Teams = 3, HasMonsters = true, IsOpen = true }).ShouldBe("3 teams, 5 minutes, first to 2000 points, monsters roam, every weapon and skill for all");
        words.Rules(content.Battles[BattleKind.Tournament], new MatchState { Kind = BattleKind.Tournament, Time = 90, Goal = 1 }).ShouldBe("one against one, a single fight decides, 90 seconds each");
        words.Obstacle(content.Battles[BattleKind.Rounds], new MatchState(), [new PlayerState()]).ShouldBeNull();
        words.Obstacle(content.Battles[BattleKind.Teams], new MatchState { Kind = BattleKind.Teams }, [new PlayerState { Side = 1 }]).ShouldBe("Team Battle needs at least 2 players");
        words.Obstacle(content.Battles[BattleKind.Teams], new MatchState { Kind = BattleKind.Teams }, [new PlayerState { Side = 1 }, new PlayerState { Side = 1 }]).ShouldBe("Everyone is on the same team");
        words.Obstacle(content.Battles[BattleKind.Teams], new MatchState { Kind = BattleKind.Teams }, [new PlayerState { Side = 1 }, new PlayerState { Side = 2 }]).ShouldBeNull();
        TeamPalette teams = new();
        teams.Names.Count.ShouldBe(MatchState.MostTeams);
        teams.Colors.Count.ShouldBe(MatchState.MostTeams);
        teams.Name(0).ShouldBeEmpty();
        teams.Name(5).ShouldBeEmpty();
        teams.Color(0).ShouldBeNull();
        teams.Color(9).ShouldBeNull();
        ArenaPalette[] palettes = [.. content.Arenas.All.Select(arena => ArenaPalette.Of(arena.Scene))];
        palettes.ShouldBeUnique();
    }

    // Lets the first side win whatever bout is fought right now.
    private void Decide(Func<BoutState, bool> isMeant)
    {
        foreach (BoutState bout in Hosted.Capture().Entities.Values.Where(entity => entity.Type == EntityType.Bout).Select(entity => StateCodec<BoutState>.Read(entity.Values)).Where(bout => bout.Phase == BoutPhase.Fight && isMeant(bout)))
        {
            if (Hosted.FindPlayer(bout.Second) is { State.IsAlive: true } second)
            {
                Fell(second, Hosted.FindPlayer(bout.First));
            }
        }
    }

    private void Fell(Player player, Player? by)
    {
        player.State.SafeUntil = 0;
        Hosted.Combat.StrikePlayer(player, deathblow, deathblow.Power, by?.Id ?? 0, player.State.Position + Vector3.Back, player.State.Center).ShouldBe(StrikeOutcome.Landed);
        player.State.IsAlive.ShouldBeFalse();
    }

    private LookPicker Line(LobbyScreen page, string label)
        => Driver.Below(page).OfType<LookPicker>().Single(line => line.Label == label);

    private IReadOnlyList<string> Labels(LobbyScreen page)
        => [.. Driver.Below(page).OfType<LookPicker>().Select(line => line.Label)];

    private IReadOnlyList<string> Texts(LobbyScreen page)
        => [.. Driver.Below(page).OfType<Label>().Select(label => label.Text)];

    private Button Start(LobbyScreen page)
        => Driver.Below(page).OfType<Button>().Single(button => button.Text == "Start the battle");
}
