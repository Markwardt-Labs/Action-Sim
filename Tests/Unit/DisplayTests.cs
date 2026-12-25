namespace Markwardt.ActionSim;

/// <summary>
/// A match as the player meets it: the real screen with its display, camera and controls, on a network that only exists in memory,
/// so that the test decides what the match does. Keys, buttons and sticks are pressed the way the engine reports them, and what the
/// display writes is read back.
/// </summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class DisplayTests(Node testScene) : TestClass(testScene)
{
    private readonly Backstage backstage = new();
    private readonly IGameContent content = TestWorld.Content;
    private readonly ErrorWatch watch = new();
    private readonly SimulatedMatchmaker matchmaker = new();
    private readonly SceneDriver driver = new(testScene);
    private readonly HitDefinition blow = new() { Start = 0, End = 1, Power = 30 };
    private readonly HitDefinition deathblow = new() { Start = 0, End = 1, Power = 100000, Flags = HitFlags.Finisher };
    private readonly List<Node> shown = [];
    private Screens? screens;

    private Screens Made => screens ?? throw new InvalidOperationException("The screens were not built.");

    private RecordingUi Ui => backstage.Ui;

    private FakeSettings Settings => backstage.Settings;

    private TestGame Game => matchmaker.Game;

    private World Hosted => matchmaker.Game.Server.World;

    /// <summary>Builds what makes the screens, as the game does when it starts.</summary>
    [SetupAll]
    public void Build()
    {
        screens = backstage.Screens(matchmaker);
        TestScene.AddChild(screens.Sounds);
        OS.AddLogger(watch);
    }

    /// <summary>Takes down what plays the sounds, a moment after they have stopped, as the game does when it ends.</summary>
    /// <returns>A task that ends once everything is taken down.</returns>
    [CleanupAll]
    public async Task Clear()
    {
        OS.RemoveLogger(watch);
        Made.Sounds.Hush();
        await driver.Wait(0.2);
        Made.Sounds.QueueFree();
    }

    /// <summary>Lets go of every key and takes down whatever a test that failed has left standing, which would go on drawing and listening.</summary>
    /// <returns>A task that ends once the scene is empty again.</returns>
    [Cleanup]
    public async Task Strike()
    {
        await driver.LetGo();

        foreach (Node node in shown.Where(GodotObject.IsInstanceValid))
        {
            node.GetParent()?.RemoveChild(node);
            node.QueueFree();
        }

        shown.Clear();
        driver.EachFrame = null;
        Ui.Filling = null;
        await driver.Frames(2);
    }

    /// <summary>The keys and the gamepad make the hero run, relative to where the camera looks, and the mouse and the right stick turn the camera.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task TheHandsMoveTheHero()
    {
        GameScreen screen = await Enter();
        Player hero = Game.PlayerOf(screen.Client);
        Vector3 ahead = Heading.Forward(screen.Camera.Yaw);
        Vector3 right = Heading.Right(screen.Camera.Yaw);
        Vector3 from = hero.State.Position;

        driver.Hold(Key.W);
        (await driver.Until(() => Heading.Flat(hero.State.Position - from).Dot(ahead) > 2)).ShouldBeTrue();
        driver.Release(Key.W);
        MathF.Abs(Heading.Flat(hero.State.Position - from).Dot(right)).ShouldBeLessThan(0.5f);
        (await driver.Until(() => hero.State.Velocity.Length() < 0.05f && screen.World.SelfPosition.DistanceTo(hero.State.Position) < 0.3f)).ShouldBeTrue();

        from = hero.State.Position;
        driver.Push(JoyAxis.LeftX, 1);
        (await driver.Until(() => Heading.Flat(hero.State.Position - from).Dot(right) > 2)).ShouldBeTrue();
        driver.Push(JoyAxis.LeftX, 0);
        MathF.Abs(Heading.Flat(hero.State.Position - from).Dot(ahead)).ShouldBeLessThan(0.5f);

        from = hero.State.Position;
        driver.Push(JoyAxis.LeftY, 1);
        (await driver.Until(() => Heading.Flat(hero.State.Position - from).Dot(ahead) < -1.5f)).ShouldBeTrue();
        driver.Push(JoyAxis.LeftY, 0);
        (await driver.Until(() => hero.State.Velocity.Length() < 0.05f)).ShouldBeTrue();

        float yaw = screen.Camera.Yaw;
        driver.Move(new Vector2(120, 0));
        await driver.Frames(3);
        Heading.Wrap(screen.Camera.Yaw - yaw).ShouldBe(-120 * 0.0027f, 0.01f);
        yaw = screen.Camera.Yaw;
        driver.Push(JoyAxis.RightX, 1);
        (await driver.Until(() => Heading.Wrap(screen.Camera.Yaw - yaw) < -0.4f)).ShouldBeTrue();
        driver.Push(JoyAxis.RightX, 0);
        await driver.Frames(3);

        ahead = Heading.Forward(screen.Camera.Yaw);
        from = hero.State.Position;
        driver.Hold(Key.W);
        (await driver.Until(() => Heading.Flat(hero.State.Position - from).Dot(ahead) > 1.5f)).ShouldBeTrue();
        driver.Release(Key.W);
        await Leave(screen);
    }

    /// <summary>The keys, the mouse and the gamepad make the hero jump, strike, guard and dodge.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task TheHandsMakeTheHeroAct()
    {
        GameScreen screen = await Enter();
        Player hero = Game.PlayerOf(screen.Client);
        await driver.Tap(Key.Space);
        (await driver.Until(() => !hero.State.Grounded, 2)).ShouldBeTrue();
        (await driver.Until(() => hero.State.Grounded)).ShouldBeTrue();
        await driver.Tap(JoyButton.B);
        (await driver.Until(() => !hero.State.Grounded, 2)).ShouldBeTrue();
        (await driver.Until(() => hero.State.Grounded)).ShouldBeTrue();

        await driver.Tap(Key.J);
        (await driver.Until(() => hero.State.Action == PlayerAction.Move, 2)).ShouldBeTrue();
        (await driver.Until(() => hero.State.Action == PlayerAction.Idle)).ShouldBeTrue();
        await driver.Click(MouseButton.Left);
        (await driver.Until(() => hero.State.Action == PlayerAction.Move, 2)).ShouldBeTrue();
        (await driver.Until(() => hero.State.Action == PlayerAction.Idle)).ShouldBeTrue();
        await driver.Tap(JoyButton.A);
        (await driver.Until(() => hero.State.Action == PlayerAction.Move, 2)).ShouldBeTrue();
        (await driver.Until(() => hero.State.Action == PlayerAction.Idle)).ShouldBeTrue();

        driver.Hold(Key.Shift);
        (await driver.Until(() => hero.State.Action == PlayerAction.Guard, 2)).ShouldBeTrue();
        driver.Release(Key.Shift);
        (await driver.Until(() => hero.State.Action == PlayerAction.Idle)).ShouldBeTrue();
        driver.Hold(Key.W);
        await driver.Wait(0.25);
        await driver.Click(MouseButton.Right);
        (await driver.Until(() => hero.State.Action == PlayerAction.Dodge, 2)).ShouldBeTrue();
        driver.Release(Key.W);
        (await driver.Until(() => hero.State.Action == PlayerAction.Idle && hero.State.Velocity.Length() < 0.05f)).ShouldBeTrue();
        await Leave(screen);
    }

    /// <summary>A swing is heard as the blade comes by rather than when the button is pressed, and a move with several cuts is heard once for each of them.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task ASwingIsHeardWithItsCut()
    {
        GameScreen screen = await Enter();
        Player hero = Game.PlayerOf(screen.Client);
        hero.State.Position = new Vector3(0, 0, -15);
        (await driver.Until(() => screen.World.SelfPosition.DistanceTo(hero.State.Position) < 0.3f)).ShouldBeTrue();

        foreach ((FormId form, int cuts) in new[] { (FormId.Base, 1), (FormId.Ember, 2) })
        {
            hero.State.Form = form;
            hero.State.FormEnd = int.MaxValue;
            (await driver.Until(() => screen.World.Self?.Form == form)).ShouldBeTrue();
            AudioStream swing = backstage.Bank.Get(SoundKind.Swing);
            List<double> heard = [];
            Quiet();
            driver.Hold(Key.J);
            (await driver.Until(() => screen.World.Self?.Action == PlayerAction.Move, 2)).ShouldBeTrue();
            driver.Release(Key.J);
            MoveDefinition move = content.Moves[(MoveId)screen.World.Self.ShouldNotBeNull().Param];
            int start = screen.World.Self.ActionStart;

            (await driver.Until(() =>
            {
                heard.AddRange(Enumerable.Repeat(screen.Client.PredictedTick - start, Quiet()));
                return screen.World.Self?.Action == PlayerAction.Idle;
            })).ShouldBeTrue();

            move.Hits.Count.ShouldBe(cuts, move.Name);
            heard.Count.ShouldBe(cuts, move.Name);

            foreach ((double tick, HitDefinition hit) in heard.Zip(move.Hits))
            {
                tick.ShouldBeInRange(hit.Start - 3, hit.Start + 8, move.Name);
            }

            // Takes the swings that were begun off the stage and tells how many there were.
            int Quiet()
            {
                AudioStreamPlayer3D[] players = [.. Made.Sounds.GetChildren().OfType<AudioStreamPlayer3D>().Where(player => player.Stream == swing)];

                foreach (AudioStreamPlayer3D player in players)
                {
                    player.Stop();
                    player.Stream = null;
                }

                return players.Length;
            }
        }

        await Leave(screen);
    }

    /// <summary>
    /// The lock is put on what is nearest to the middle of the picture, moved from one target to the next, shown on the display, told
    /// to the host and let go of by hand or when the target is gone, and without a lock the display marks what the hero strikes at.
    /// </summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task TargetsAreLockedOnToAndLetGo()
    {
        GameScreen screen = await Enter();
        Player hero = Game.PlayerOf(screen.Client);
        Enemy post = Hosted.Enemies.Single(enemy => enemy.Definition.Kind == EnemyKind.Dummy);
        screen.Controls.Target.ShouldBe(0);
        (await Shown()).ShouldNotContain("locked on");

        hero.State.Position = new Vector3(0, 0, -18);
        post.State.Position = new Vector3(0, 0, 18);
        (await driver.Until(() => screen.World.Targets.All(target => target.Center.DistanceTo(screen.World.SelfPosition) > 33))).ShouldBeTrue();
        await driver.Tap(Key.Tab);
        screen.Controls.Target.ShouldBe(0);
        hero.State.Position = new Vector3(0, 0, -4);
        post.State.Position = Vector3.Zero;
        (await driver.Until(() => screen.World.Targets.Any(target => target.Center.DistanceTo(screen.World.SelfPosition) < 6))).ShouldBeTrue();

        await driver.Tap(Key.J);
        (await driver.Until(() => screen.World.Self?.Target == post.Id && screen.Controls.Target == 0, 3)).ShouldBeTrue();
        (await Shown()).ShouldContain("Training Post");
        Ui.Written.ShouldNotContain("locked on");
        (await driver.Until(() => hero.State.Action == PlayerAction.Idle)).ShouldBeTrue();

        await driver.Tap(Key.Tab);
        screen.Controls.Target.ShouldBe(post.Id);
        (await Reads("locked on")).ShouldBeTrue();
        Ui.Written.ShouldContain("Training Post");
        (await driver.Until(() => hero.Input.Target == post.Id, 2)).ShouldBeTrue();
        (await driver.Until(() => MathF.Abs(Heading.Wrap(Heading.Of(Heading.Flat(post.Center - screen.World.SelfPosition)) - screen.Camera.Yaw)) < 0.15f)).ShouldBeTrue();
        screen.Camera.Lens.IsPositionBehind(post.Center).ShouldBeFalse();

        GameClient bo = Game.Join("Bo");
        (await Reads("Bo joined")).ShouldBeTrue();
        (await driver.Until(() => screen.World.Targets.Any(target => target.IsPlayer))).ShouldBeTrue();
        await driver.Tap(Key.R);
        screen.Controls.Target.ShouldBe(bo.PlayerId);
        (await Reads("locked on")).ShouldBeTrue();
        Ui.Written.ShouldContain("Bo");
        await driver.Wait(0.8);
        await driver.Tap(JoyButton.RightStick);
        screen.Controls.Target.ShouldBe(post.Id);
        await driver.Click(MouseButton.Middle);
        screen.Controls.Target.ShouldBe(0);
        (await driver.Until(() => hero.Input.Target == 0, 2)).ShouldBeTrue();

        await driver.Tap(JoyButton.RightShoulder);
        screen.Controls.Target.ShouldNotBe(0);

        for (int press = 0; press < 3 && screen.Controls.Target != bo.PlayerId; press++)
        {
            await driver.Tap(Key.R);
        }

        screen.Controls.Target.ShouldBe(bo.PlayerId);
        bo.Dispose();
        (await Reads("Bo left")).ShouldBeTrue();
        (await driver.Until(() => screen.Controls.Target == 0)).ShouldBeTrue();

        Enemy regent = Hosted.SpawnEnemy(EnemyKind.Regent, new Vector3(0, 0, 9));
        (await driver.Until(() => screen.World.Targets.Any(target => target.Id == regent.Id && target.Bars > 1))).ShouldBeTrue();

        for (int press = 0; press < 4 && screen.Controls.Target != regent.Id; press++)
        {
            await driver.Tap(Key.R);
        }

        screen.Controls.Target.ShouldBe(regent.Id);
        (await Reads(regent.Definition.Name)).ShouldBeTrue();
        Ui.Written.ShouldContain("locked on");
        await Leave(screen);
    }

    /// <summary>
    /// The command menu is walked with the keys, the wheel and the pad: its pages open and close, a row gives its command to the host,
    /// the attack button confirms instead of striking while another row is chosen, and a row that cannot be used is refused.
    /// </summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task TheCommandMenuGivesCommands()
    {
        GameScreen screen = await Enter();
        Player hero = Game.PlayerOf(screen.Client);
        (await Reads("ACTIONS")).ShouldBeTrue();
        Ui.Written.ShouldContain("Attack");
        Ui.Written.ShouldContain("Magic");
        Ui.Written.ShouldContain("Items");
        Ui.Written.ShouldContain("Surge");

        await driver.Tap(Key.Down);
        await driver.Tap(Key.Right);
        (await Reads("MAGIC")).ShouldBeTrue();

        foreach (SpellDefinition spell in content.Spells.All)
        {
            Ui.Written.ShouldContain(spell.Name);
        }

        Ui.Written.ShouldContain("All");
        await driver.Tap(JoyButton.DpadDown);
        await driver.Tap(JoyButton.DpadRight);
        (await driver.Until(() => hero.State.Action == PlayerAction.Cast && hero.State.Param == (int)SpellId.Frost, 2)).ShouldBeTrue();
        (await Reads("ACTIONS")).ShouldBeTrue();
        (await driver.Until(() => hero.State.Action == PlayerAction.Idle)).ShouldBeTrue();

        await driver.Click(MouseButton.WheelDown);
        await driver.Click(MouseButton.WheelDown);
        await driver.Tap(Key.J);
        (await Reads("ITEMS")).ShouldBeTrue();
        Ui.Written.ShouldContain("Tonic");
        Ui.Written.ShouldContain($"x{Tuning.Tonics}");
        await driver.Wait(0.2);
        hero.State.Action.ShouldBe(PlayerAction.Idle);

        hero.State.Health = Tuning.MaxHealth;
        await driver.Tap(Key.J);
        await driver.Wait(0.2);
        hero.State.Action.ShouldBe(PlayerAction.Idle);
        (await Reads("ITEMS")).ShouldBeTrue();
        await driver.Tap(Key.Left);
        (await Reads("ACTIONS")).ShouldBeTrue();
        (await driver.Until(() => !Input.IsActionPressed(backstage.Keys.MenuBack), 1)).ShouldBeTrue();
        await driver.Tap(Key.Q);
        (await Reads("ACTIONS")).ShouldBeTrue();

        await driver.Click(MouseButton.WheelUp);
        await driver.Tap(Key.Up);
        await driver.Tap(Key.J);
        (await driver.Until(() => hero.State.Action == PlayerAction.Move, 2)).ShouldBeTrue();
        (await driver.Until(() => hero.State.Action == PlayerAction.Idle)).ShouldBeTrue();

        hero.State.Surge = Tuning.MaxSurge;
        (await driver.Until(() => screen.World.Self?.Surge >= content.Forms[FormId.Tide].Cost)).ShouldBeTrue();
        await driver.Tap(Key.Up);
        await driver.Tap(Key.Right);
        (await Reads("Tide")).ShouldBeTrue();
        Ui.Written.ShouldContain("Ember");
        await driver.Tap(Key.Down);
        await driver.Tap(Key.Right);
        (await driver.Until(() => hero.State.Form == FormId.Tide, 3)).ShouldBeTrue();
        (await Reads("TIDE")).ShouldBeTrue();
        (await driver.Until(() => hero.State.Action == PlayerAction.Idle)).ShouldBeTrue();
        await driver.Tap(Key.Up);
        await driver.Tap(Key.Right);
        (await driver.Until(() => hero.State.Form == FormId.Base, 3)).ShouldBeTrue();
        (await driver.Until(() => hero.State.Action == PlayerAction.Idle)).ShouldBeTrue();
        await Leave(screen);
    }

    /// <summary>The number and letter keys give the commands of the menu without it, and one that cannot be given yet does nothing.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task CommandsHaveKeysOfTheirOwn()
    {
        GameScreen screen = await Enter();
        Player hero = Game.PlayerOf(screen.Client);
        await driver.Tap(Key.G);
        await driver.Wait(0.2);
        hero.State.Form.ShouldBe(FormId.Base);
        hero.State.Action.ShouldBe(PlayerAction.Idle);

        hero.State.Surge = Tuning.MaxSurge;
        (await driver.Until(() => screen.World.Self?.Surge >= content.Forms[FormId.Ember].Cost)).ShouldBeTrue();
        await driver.Tap(Key.F);
        (await driver.Until(() => hero.State.Form == FormId.Ember, 3)).ShouldBeTrue();
        (await Reads("EMBER")).ShouldBeTrue();
        (await Reads("Revert")).ShouldBeTrue();
        (await driver.Until(() => hero.State.Action == PlayerAction.Idle)).ShouldBeTrue();
        await driver.Tap(Key.V);
        (await driver.Until(() => hero.State.Form == FormId.Base, 3)).ShouldBeTrue();
        (await Reads("SURGE")).ShouldBeTrue();
        (await driver.Until(() => hero.State.Action == PlayerAction.Idle)).ShouldBeTrue();

        await driver.Tap(Key.Key1);
        (await driver.Until(() => hero.State.Action == PlayerAction.Cast && hero.State.Param == (int)SpellId.Flare, 2)).ShouldBeTrue();
        (await driver.Until(() => hero.State.Action == PlayerAction.Idle)).ShouldBeTrue();

        hero.State.Health = 30;
        (await driver.Until(() => screen.World.Self?.Health < Tuning.MaxHealth)).ShouldBeTrue();
        await driver.Tap(Key.Z);
        (await driver.Until(() => hero.State.Action == PlayerAction.Item && hero.State.Param == (int)CommandCode.Tonic, 2)).ShouldBeTrue();
        (await driver.Until(() => hero.State.Action == PlayerAction.Idle)).ShouldBeTrue();

        hero.State.Magic = 5;
        (await driver.Until(() => screen.World.Self?.Magic < Tuning.MaxMagic)).ShouldBeTrue();
        await driver.Tap(Key.X);
        (await driver.Until(() => hero.State.Action == PlayerAction.Item && hero.State.Param == (int)CommandCode.Ether, 2)).ShouldBeTrue();
        (await driver.Until(() => hero.State.Action == PlayerAction.Idle)).ShouldBeTrue();

        await driver.Tap(Key.Key4);
        (await driver.Until(() => hero.State.Action == PlayerAction.Cast && hero.State.Param == (int)SpellId.Mend, 2)).ShouldBeTrue();
        (await Reads("CHARGE")).ShouldBeTrue();
        await Leave(screen);
    }

    /// <summary>A reaction command is offered on the display for as long as it can be taken, and its key takes it.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task AReactionIsOfferedAndTaken()
    {
        GameScreen screen = await Enter();
        Player hero = Game.PlayerOf(screen.Client);
        (await Shown()).ShouldNotContain("Vault");
        hero.State.Position = new Vector3(0, 0, -14);
        Enemy lancer = Hosted.SpawnEnemy(EnemyKind.Lancer, new Vector3(0, 0, -5));
        lancer.ReadyAt[0] = int.MaxValue;
        (await Reads("Vault", 25)).ShouldBeTrue();
        Ui.Written.ShouldContain("E / Y");
        hero.State.Reaction.ShouldBe(ReactionKind.Vault);
        await driver.Tap(Key.E);
        (await driver.Until(() => hero.State.Action == PlayerAction.Move && hero.State.Param == (int)MoveId.Vault, 2)).ShouldBeTrue();
        (await driver.Until(() => lancer.State.Action == EnemyAction.Stagger, 3)).ShouldBeTrue();
        (await Shown()).ShouldNotContain("Vault");
        await Leave(screen);
    }

    /// <summary>
    /// The display says what the match is doing: the lobby and how to start, each round with its name and the foes that are left, the
    /// player's own gauges, a fall and the wait after it, a cleared round, and the results with everyone's figures.
    /// </summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task TheDisplayFollowsTheMatch()
    {
        GameScreen screen = await Enter();
        Player hero = Game.PlayerOf(screen.Client);
        MatchState match = Hosted.Match;
        int rounds = content.Rounds.All.Count;
        (await Reads("LOBBY")).ShouldBeTrue();
        Ui.Written.ShouldContain("Press Enter to start the match");
        Ui.Written.ShouldContain("HP");
        Ui.Written.ShouldContain("MP");
        Ui.Written.ShouldContain("SURGE");
        Ui.Written.ShouldContain($"Tonic x{Tuning.Tonics}    Ether x{Tuning.Ethers}");
        Ui.Written.ShouldContain("Ada");
        Ui.Written.ShouldContain($"{Tuning.MaxHealth}");

        await driver.Tap(Key.Enter);
        (await driver.Until(() => match.Phase == MatchPhase.Intro, 2)).ShouldBeTrue();
        (await Reads("ROUND 1")).ShouldBeTrue();
        (await Reads(content.Rounds.All[0].Name)).ShouldBeTrue();
        Ui.Written.ShouldContain($"ROUND 1 / {rounds}");
        match.PhaseEnd = Hosted.Tick + 20;
        (await Reads("Foes left:")).ShouldBeTrue();
        match.Phase.ShouldBe(MatchPhase.Fight);

        Hosted.Combat.StrikePlayer(hero, blow, blow.Power, 0, hero.State.Position + Vector3.Back, hero.State.Center);
        (await driver.Until(() => screen.World.Self?.Health < Tuning.MaxHealth)).ShouldBeTrue();
        (await Reads($"{hero.State.Health}")).ShouldBeTrue();
        hero.State.Health = 20;
        (await driver.Until(() => screen.World.Self?.Health <= 20)).ShouldBeTrue();
        await driver.Frames(3);

        Hosted.Combat.StrikePlayer(hero, deathblow, deathblow.Power, 0, hero.State.Position + Vector3.Back, hero.State.Center);
        (await Reads("YOU FELL")).ShouldBeTrue();
        (await Reads("Back on your feet in")).ShouldBeTrue();
        (await Reads("Ada fell")).ShouldBeTrue();
        hero.State.RespawnAt = Hosted.Tick + 10;
        (await driver.Until(() => screen.World.Self?.IsAlive == true)).ShouldBeTrue();
        (await Shown()).ShouldNotContain("YOU FELL");

        (await driver.Until(() =>
        {
            Slay(hero);
            return match.Phase == MatchPhase.Cleared;
        }, 20)).ShouldBeTrue();
        (await Reads("ROUND CLEARED")).ShouldBeTrue();
        Ui.Written.ShouldContain("Cleared");
        match.Round = rounds;
        match.PhaseEnd = Hosted.Tick + 20;
        (await Reads("MATCH OVER")).ShouldBeTrue();
        (await Reads("RESULTS")).ShouldBeTrue();

        foreach (string head in (string[])["Score", "Foes", "KOs", "Falls", "Damage", "Ada"])
        {
            Ui.Written.ShouldContain(head);
        }

        Ui.Written.ShouldContain(written => written.StartsWith("Press Enter to return to the lobby", StringComparison.Ordinal));
        hero.State.Falls.ShouldBe(1);
        hero.State.Defeats.ShouldBeGreaterThan(0);
        await driver.Tap(Key.Enter);
        (await driver.Until(() => match.Phase == MatchPhase.Lobby, 2)).ShouldBeTrue();
        (await Reads("LOBBY")).ShouldBeTrue();
        await Leave(screen);
    }

    /// <summary>Someone who does not lead the match is told whom to wait for, before the match and after it, and cannot start it.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task AFollowerWaitsForTheLeader()
    {
        matchmaker.Game = new TestGame();
        GameClient bo = Game.Join("Bo");
        Game.RunUntil(() => bo.Status == ClientStatus.Playing).ShouldBeTrue();
        GameScreen screen = await Enter(false);
        MatchState match = Hosted.Match;
        match.Leader.ShouldBe(bo.PlayerId);
        (await Reads("Waiting for Bo to start the match")).ShouldBeTrue();
        await driver.Tap(Key.Enter);
        await driver.Wait(0.3);
        match.Phase.ShouldBe(MatchPhase.Lobby);

        bo.Start();
        (await driver.Until(() => match.Phase == MatchPhase.Intro, 2)).ShouldBeTrue();
        match.Round = content.Rounds.All.Count;
        match.Phase = MatchPhase.Cleared;
        match.PhaseEnd = Hosted.Tick + 5;
        (await Reads("Back to the lobby in")).ShouldBeTrue();
        Ui.Written.ShouldContain("Bo");
        Ui.Written.ShouldContain("Ada");
        await Leave(screen);
    }

    /// <summary>A rival carries a bar of health above the head, down to the last sliver of it, and nothing is drawn for one who stands beside the picture or behind it.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task RivalsCarryTheirHealth()
    {
        matchmaker.Game = new TestGame();
        GameClient bo = Game.Join("Bo");
        Game.RunUntil(() => bo.Status == ClientStatus.Playing).ShouldBeTrue();
        GameScreen screen = await Enter(false);
        Player hero = Game.PlayerOf(screen.Client);
        Player rival = Game.PlayerOf(bo);
        Camera3D lens = screen.Camera.Lens;
        Vector3 ahead = Heading.Flat(-lens.GlobalBasis.Z).Normalized();
        Vector3 right = Heading.Flat(lens.GlobalBasis.X).Normalized();
        Vector3 eye = Heading.Flat(lens.GlobalPosition);
        Vector3 place = hero.State.Position + (ahead * 2.2f) + (right * 1.2f);
        int health = Tuning.MaxHealth / 2;
        List<Rect2> bars = [];

        // The lobby mends everyone twice a second, so the rival is put back before every step of the match.
        driver.EachFrame = () =>
        {
            rival.State.Position = place;
            rival.State.Velocity = Vector3.Zero;
            rival.State.Health = health;
            Game.KeepPace();
        };

        Ui.Filling = (on, box) =>
        {
            if (on is ReticlePanel)
            {
                bars.Add(box);
            }
        };

        float Share()
            => bars.Count < 2 ? -1 : bars[^1].Size.X / bars[^2].Size.X;

        bool IsBare()
        {
            bool isBare = bars.Count == 0;
            bars.Clear();
            return isBare;
        }

        (await driver.Until(() => Share() is > 0.49f and < 0.51f)).ShouldBeTrue();
        bars[^2].Size.X.ShouldBeInRange(36, 96);
        lens.GetViewport().GetVisibleRect().HasPoint(bars[^2].GetCenter()).ShouldBeTrue();

        health = 1;
        (await driver.Until(() => Share() is > 0 and < 0.01f)).ShouldBeTrue();

        health = Tuning.MaxHealth;
        (await driver.Until(() => Share() == 1)).ShouldBeTrue();

        place = eye + ahead + (right * 14);
        (await driver.Until(IsBare)).ShouldBeTrue();
        await driver.Frames(3);
        bars.ShouldBeEmpty();
        screen.World.Targets.ShouldContain(target => target.Id == rival.Id);

        place = hero.State.Position + (ahead * 2.2f) + (right * 1.2f);
        (await driver.Until(() => Share() == 1)).ShouldBeTrue();

        place = eye - (ahead * 3);
        (await driver.Until(IsBare)).ShouldBeTrue();
        await driver.Frames(3);
        bars.ShouldBeEmpty();
        await Leave(screen);
    }

    /// <summary>A box is filled wherever and however small it is: the sliver left of a bar and a box far outside the picture, which the engine refuses as polygons, raise no error, and neither does one without any size.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task ABoxOfAnySizeIsFilled()
    {
        Rect2[] boxes =
        [
            new(1510.37f, 810.21f, 0.01f, 7),
            new(1510.37f, 810.21f, 0.3f, 7),
            new(3e7f, -2e7f, 36, 7),
            new(10, 10, 0, 7),
            new(10, 10, 30, 0),
            new(10, 10, -4, 7),
            new(10, 10, 30, 7)
        ];
        Control canvas = new();
        int drawn = 0;

        canvas.Draw += () =>
        {
            foreach (Rect2 box in boxes)
            {
                backstage.Ui.Slab(canvas, box, Colors.White, 0);
                backstage.Ui.Slab(canvas, box, Colors.White);
            }

            drawn++;
        };

        watch.Found.Clear();
        shown.Add(canvas);
        TestScene.AddChild(canvas);
        (await driver.Until(() => drawn > 0)).ShouldBeTrue();
        await driver.Frames(2);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Whatever happens in a match is shown: every kind of event the host reports turns into sparks and shapes without a fault, and those worth a line are written to the feed.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task EverythingThatHappensIsShown()
    {
        GameScreen screen = await Enter();
        Player hero = Game.PlayerOf(screen.Client);
        Enemy post = Hosted.Enemies.Single(enemy => enemy.Definition.Kind == EnemyKind.Dummy);
        GameClient bo = Game.Join("Bo");
        (await Reads("Bo joined")).ShouldBeTrue();
        EffectLayer effects = driver.Below(screen).OfType<EffectLayer>().Single();
        MultiMesh sparks = effects.GetChildren().OfType<MultiMeshInstance3D>().Single().Multimesh;
        Vector3 place = post.Center;
        int me = hero.Id;
        (await driver.Until(() => sparks.VisibleInstanceCount == 0)).ShouldBeTrue();

        Hosted.Emit(GameEventKind.Hit, me, post.Id, 5, 0, place);
        Hosted.Emit(GameEventKind.Hit, post.Id, me, 30, (int)HitFlags.Finisher, hero.State.Center);
        Hosted.Emit(GameEventKind.Hit, bo.PlayerId, post.Id, 30, (int)HitFlags.Launch, place);
        Hosted.Emit(GameEventKind.Guarded, post.Id, me, 0, 0, hero.State.Center);
        Hosted.Emit(GameEventKind.Deflected, post.Id, me, 0, 0, place);
        Hosted.Emit(GameEventKind.Evaded, post.Id, me, 0, 0, place);
        Hosted.Emit(GameEventKind.Reflected, me, post.Id, 0, 0, place);
        Hosted.Emit(GameEventKind.Reacted, me, post.Id, (int)ReactionKind.Vault, 0, place);
        Hosted.Emit(GameEventKind.Transformed, me, 0, (int)FormId.Ember, 0, hero.State.Center);
        Hosted.Emit(GameEventKind.Healed, me, me, 20, 0, hero.State.Center);
        Hosted.Emit(GameEventKind.Used, me, 0, (int)CommandCode.Tonic, 0, hero.State.Center);
        Hosted.Emit(GameEventKind.Used, me, 0, (int)CommandCode.Ether, 0, hero.State.Center);
        Hosted.Emit(GameEventKind.Quake, post.Id, 0, 0, 0, place with { Y = 0 });
        Hosted.Emit(GameEventKind.Revenge, post.Id, 0, 0, 0, place);
        Hosted.Emit(GameEventKind.Revived, me, me, 0, 0, hero.State.Position);
        (await driver.Until(() => sparks.VisibleInstanceCount > 40)).ShouldBeTrue();

        foreach (SpellDefinition spell in content.Spells.All)
        {
            Hosted.Emit(GameEventKind.Cast, me, 0, (int)spell.Id, 0, hero.State.Center);
        }

        foreach (EnemyDefinition enemy in content.Enemies.All)
        {
            Hosted.Emit(GameEventKind.Spawned, 0, 0, (int)enemy.Kind, 0, place with { Y = 0 });
            Hosted.Emit(GameEventKind.Defeated, me, 0, 0, (int)enemy.Kind, place);
        }

        (await Reads("Ada defeated The Hollow Regent")).ShouldBeTrue();
        int fired = 0;
        screen.World.Fired += _ => fired++;
        Hosted.SpawnProjectiles(new ShotDefinition(0, ProjectileKind.WispBolt), place + new Vector3(0, 3, 0), Vector3.Up, post.Id, true, me);
        Hosted.SpawnProjectiles(new ShotDefinition(0, ProjectileKind.TideBolt), place + new Vector3(0, 3, 0), Vector3.Up, me, false, post.Id);
        (await driver.Until(() => driver.Below(screen).OfType<ProjectileView>().Count() == 2)).ShouldBeTrue();
        fired.ShouldBe(1);
        Hosted.Emit(GameEventKind.Downed, bo.PlayerId, me, 0, 0, hero.State.Position);
        Hosted.Emit(GameEventKind.Downed, 0, bo.PlayerId, 0, 0, place);
        Hosted.Emit(GameEventKind.Downed, 99, bo.PlayerId, 0, 0, place);
        Hosted.Emit(GameEventKind.Joined, 0, 0, 0, 0, default, "Cy");
        Hosted.Emit(GameEventKind.Left, 0, 0, 0, 0, default, "Cy");
        (await Reads("Cy left")).ShouldBeTrue();
        Ui.Written.ShouldContain("Bo felled Ada");
        Ui.Written.ShouldContain("Bo fell");
        Ui.Written.ShouldContain("Cy joined");
        effects.GetChildren().OfType<MeshInstance3D>().Count(shape => shape.Visible).ShouldBeGreaterThan(3);
        await driver.Wait(0.3);
        driver.Below(screen).OfType<FeedPanel>().Single()._Process(8);
        (await Shown()).ShouldNotContain("Cy left");
        await Leave(screen);
    }

    /// <summary>
    /// The menu over a match takes the player's hands off the hero while the match goes on, shows the controls, and leaves the match
    /// when asked to, and the connection figures are shown and hidden with their key. A host that ends the match sends the player off
    /// with the reason.
    /// </summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task TheMenuOverAMatchTakesTheHandsOff()
    {
        GameScreen screen = await Enter();
        Player hero = Game.PlayerOf(screen.Client);
        string? closed = null;
        screen.Closed += reason => closed = reason;
        PauseMenu pause = driver.Below(screen).OfType<PauseMenu>().Single();
        pause.Visible.ShouldBeFalse();
        screen.Controls.IsEnabled.ShouldBeTrue();

        await driver.Tap(Key.Escape);
        pause.Visible.ShouldBeTrue();
        screen.Controls.IsEnabled.ShouldBeFalse();
        screen.Camera.IsLooking.ShouldBeFalse();
        Vector3 from = hero.State.Position;
        int tick = Hosted.Tick;
        driver.Hold(Key.W);
        await driver.Tap(Key.J);
        await driver.Wait(0.4);
        driver.Release(Key.W);
        hero.State.Position.DistanceTo(from).ShouldBeLessThan(0.05f);
        hero.State.Action.ShouldBe(PlayerAction.Idle);
        Hosted.Tick.ShouldBeGreaterThan(tick + 10);
        float yaw = screen.Camera.Yaw;
        driver.Move(new Vector2(200, 0));
        await driver.Frames(3);
        screen.Camera.Yaw.ShouldBe(yaw);

        ControlsList help = driver.Below(pause).OfType<ControlsList>().Single();
        help.Visible.ShouldBeFalse();
        driver.Press(pause, "Controls");
        help.Visible.ShouldBeTrue();
        await driver.Frames(3);
        await driver.Tap(Key.Escape);
        pause.Visible.ShouldBeFalse();
        screen.Controls.IsEnabled.ShouldBeTrue();
        screen.Camera.IsLooking.ShouldBeTrue();

        await driver.Tap(JoyButton.Back);
        pause.Visible.ShouldBeTrue();
        driver.Press(pause, "Back to the match");
        pause.Visible.ShouldBeFalse();
        driver.Hold(Key.W);
        (await driver.Until(() => hero.State.Position.DistanceTo(from) > 1)).ShouldBeTrue();
        driver.Release(Key.W);

        (await Shown()).ShouldNotContain(written => written.StartsWith("ping ", StringComparison.Ordinal));
        await driver.Tap(Key.F3);
        (await Reads("ping ")).ShouldBeTrue();
        Ui.Written.ShouldContain(written => written.StartsWith("lost 0 %", StringComparison.Ordinal));
        await driver.Tap(Key.F3);
        (await Shown()).ShouldNotContain(written => written.StartsWith("ping ", StringComparison.Ordinal));

        await driver.Tap(Key.Escape);
        closed.ShouldBeNull();
        driver.Press(pause, "Leave the match");
        closed.ShouldBe("");
        await Leave(screen);

        GameScreen second = await Enter();
        second.Closed += reason => closed = reason;
        Game.Server.Close();
        (await driver.Until(() => closed is { Length: > 0 })).ShouldBeTrue();
        closed.ShouldBe("The host ended the match.");
        await Leave(second);
    }

    /// <summary>The join page of the title screen searches, lists the match that answers with its players and its round, and joins the one that is picked.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task TheJoinPageListsTheMatchesItFinds()
    {
        matchmaker.Game = new TestGame();
        Settings.Port = Game.Host.Port + 1;
        MenuScreen menu = Made.Menu("");
        string joined = "";
        menu.Joined += address => joined = address;
        shown.Add(menu);
        TestScene.AddChild(menu);
        driver.EachFrame = Game.KeepPace;
        menu.Open(MenuTab.Join);
        await driver.Wait(0.3);
        ItemList list = driver.Below(menu).OfType<ItemList>().Single();
        list.ItemCount.ShouldBe(1);
        list.GetItemText(0).ShouldBe("Searching...");
        list.IsItemSelectable(0).ShouldBeFalse();

        Settings.Port = Game.Host.Port;
        menu.Open(MenuTab.Join);
        list = driver.Below(menu).OfType<ItemList>().Single();
        (await driver.Until(() => list.ItemCount == 1 && list.GetItemText(0).StartsWith("Test Match", StringComparison.Ordinal))).ShouldBeTrue();
        list.GetItemText(0).ShouldContain($"0/{Tuning.MaxPlayers} players, in the lobby");
        list.IsItemDisabled(0).ShouldBeFalse();

        GameClient bo = Game.Join("Bo");
        (await driver.Until(() => list.ItemCount == 1 && list.GetItemText(0).Contains($"1/{Tuning.MaxPlayers} players", StringComparison.Ordinal))).ShouldBeTrue();
        bo.Start();
        (await driver.Until(() => list.ItemCount == 1 && list.GetItemText(0).Contains("round 1", StringComparison.Ordinal))).ShouldBeTrue();

        list.Select(0);
        list.EmitSignal(ItemList.SignalName.ItemSelected, 0);
        Settings.Address.ShouldBe(Game.Host.ToString());
        driver.Below(menu).OfType<LineEdit>().ShouldContain(field => field.Text == Game.Host.ToString());
        list.EmitSignal(ItemList.SignalName.ItemActivated, 0);
        joined.ShouldBe(Game.Host.ToString());

        shown.Remove(menu);
        TestScene.RemoveChild(menu);
        menu.QueueFree();
        await driver.Frames(2);
        driver.EachFrame = null;
        watch.Found.ShouldBeEmpty();
    }

    private async Task<GameScreen> Enter(bool isNew = true)
    {
        if (isNew)
        {
            matchmaker.Game = new TestGame();
        }

        watch.Found.Clear();
        GameScreen screen = Made.Game(matchmaker.Join("", "Ada", Appearance.Plain.With(LookPart.Outfit, 1), out _).ShouldNotBeNull());
        shown.Add(screen);
        TestScene.AddChild(screen);
        driver.EachFrame = Game.KeepPace;
        (await Reads("Reaching the host")).ShouldBeTrue();
        (await driver.Until(() => screen.Client.Status == ClientStatus.Playing && screen.World.Self is not null && screen.World.Targets.Count > 0)).ShouldBeTrue();
        await driver.Frames(3);
        return screen;
    }

    private async Task Leave(GameScreen screen)
    {
        await driver.LetGo();
        shown.Remove(screen);
        TestScene.RemoveChild(screen);
        screen.QueueFree();
        await driver.Frames(2);
        driver.EachFrame = null;
        watch.Found.ShouldBeEmpty();
    }

    // What the display writes right now.
    private async Task<List<string>> Shown()
    {
        Ui.Written.Clear();
        await driver.Frames(2);
        return Ui.Written;
    }

    // Waits until the display writes something that contains a text, and leaves what it wrote on that frame to be looked at.
    private async Task<bool> Reads(string text, double seconds = 5)
    {
        Stopwatch time = Stopwatch.StartNew();

        do
        {
            Ui.Written.Clear();
            await driver.Frames();

            if (Ui.Written.Any(written => written.Contains(text, StringComparison.Ordinal)))
            {
                return true;
            }
        }
        while (time.Elapsed.TotalSeconds < seconds);

        return false;
    }

    private void Slay(Player by)
    {
        foreach (Enemy enemy in Hosted.Enemies.ToArray())
        {
            if (enemy.Definition.IsFoe)
            {
                Hosted.Combat.StrikeEnemy(enemy, deathblow, deathblow.Power, by, enemy.State.Position + Vector3.Back, enemy.Center);
            }
        }
    }
}
