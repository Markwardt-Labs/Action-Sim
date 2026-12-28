namespace Markwardt.LingeringSky;

/// <summary>
/// A match as the player meets it: the real screen with its display, camera and controls, on a network that only exists in memory,
/// so that the test decides what the match does. Keys, buttons and sticks are pressed the way the engine reports them, and what the
/// display writes is read back.
/// </summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class DisplayTests(Node testScene) : TestClass(testScene)
{
    private readonly Playhouse house = new(testScene);
    private readonly IGameContent content = TestWorld.Content;
    private readonly HitDefinition blow = new() { Start = 0, End = 1, Power = 30 };
    private readonly HitDefinition deathblow = new() { Start = 0, End = 1, Power = 100000, Flags = HitFlags.Finisher };

    private SceneDriver Driver => house.Driver;

    private ErrorWatch Watch => house.Watch;

    private RecordingUi Ui => house.Ui;

    private FakeSettings Settings => house.Backstage.Settings;

    private TestGame Game => house.Game;

    private World Hosted => house.Hosted;

    /// <summary>Builds what makes the screens, as the game does when it starts.</summary>
    [SetupAll]
    public void Build()
        => house.Build();

    /// <summary>Takes down what plays the sounds, a moment after they have stopped, as the game does when it ends.</summary>
    /// <returns>A task that ends once everything is taken down.</returns>
    [CleanupAll]
    public async Task Clear()
        => await house.Clear();

    /// <summary>Lets go of every key and takes down whatever a test that failed has left standing, which would go on drawing and listening.</summary>
    /// <returns>A task that ends once the scene is empty again.</returns>
    [Cleanup]
    public async Task Strike()
        => await house.Strike();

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

        Driver.Hold(Key.W);
        (await Driver.Until(() => Heading.Flat(hero.State.Position - from).Dot(ahead) > 2)).ShouldBeTrue();
        Driver.Release(Key.W);
        MathF.Abs(Heading.Flat(hero.State.Position - from).Dot(right)).ShouldBeLessThan(0.5f);
        (await Driver.Until(() => hero.State.Velocity.Length() < 0.05f && screen.World.SelfPosition.DistanceTo(hero.State.Position) < 0.3f)).ShouldBeTrue();

        from = hero.State.Position;
        Driver.Push(JoyAxis.LeftX, 1);
        (await Driver.Until(() => Heading.Flat(hero.State.Position - from).Dot(right) > 2)).ShouldBeTrue();
        Driver.Push(JoyAxis.LeftX, 0);
        MathF.Abs(Heading.Flat(hero.State.Position - from).Dot(ahead)).ShouldBeLessThan(0.5f);

        from = hero.State.Position;
        Driver.Push(JoyAxis.LeftY, 1);
        (await Driver.Until(() => Heading.Flat(hero.State.Position - from).Dot(ahead) < -1.5f)).ShouldBeTrue();
        Driver.Push(JoyAxis.LeftY, 0);
        (await Driver.Until(() => hero.State.Velocity.Length() < 0.05f)).ShouldBeTrue();

        float yaw = screen.Camera.Yaw;
        Driver.Move(new Vector2(120, 0));
        await Driver.Frames(3);
        Heading.Wrap(screen.Camera.Yaw - yaw).ShouldBe(-120 * 0.0027f, 0.01f);
        yaw = screen.Camera.Yaw;
        Driver.Push(JoyAxis.RightX, 1);
        (await Driver.Until(() => Heading.Wrap(screen.Camera.Yaw - yaw) < -0.4f)).ShouldBeTrue();
        Driver.Push(JoyAxis.RightX, 0);
        await Driver.Frames(3);

        ahead = Heading.Forward(screen.Camera.Yaw);
        from = hero.State.Position;
        Driver.Hold(Key.W);
        (await Driver.Until(() => Heading.Flat(hero.State.Position - from).Dot(ahead) > 1.5f)).ShouldBeTrue();
        Driver.Release(Key.W);
        await Leave(screen);
    }

    /// <summary>The keys, the mouse and the gamepad make the hero jump, strike, guard and dodge.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task TheHandsMakeTheHeroAct()
    {
        GameScreen screen = await Enter();
        Player hero = Game.PlayerOf(screen.Client);
        await Driver.Tap(Key.Space);
        (await Driver.Until(() => !hero.State.Grounded, 2)).ShouldBeTrue();
        (await Driver.Until(() => hero.State.Grounded)).ShouldBeTrue();
        await Driver.Tap(JoyButton.B);
        (await Driver.Until(() => !hero.State.Grounded, 2)).ShouldBeTrue();
        (await Driver.Until(() => hero.State.Grounded)).ShouldBeTrue();

        await Driver.Tap(Key.J);
        (await Driver.Until(() => hero.State.Action == PlayerAction.Move, 2)).ShouldBeTrue();
        (await Driver.Until(() => hero.State.Action == PlayerAction.Idle)).ShouldBeTrue();
        await Driver.Click(MouseButton.Left);
        (await Driver.Until(() => hero.State.Action == PlayerAction.Move, 2)).ShouldBeTrue();
        (await Driver.Until(() => hero.State.Action == PlayerAction.Idle)).ShouldBeTrue();
        await Driver.Tap(JoyButton.A);
        (await Driver.Until(() => hero.State.Action == PlayerAction.Move, 2)).ShouldBeTrue();
        (await Driver.Until(() => hero.State.Action == PlayerAction.Idle)).ShouldBeTrue();

        Driver.Hold(Key.Shift);
        (await Driver.Until(() => hero.State.Action == PlayerAction.Guard, 2)).ShouldBeTrue();
        Driver.Release(Key.Shift);
        (await Driver.Until(() => hero.State.Action == PlayerAction.Idle)).ShouldBeTrue();
        Driver.Hold(Key.W);
        await Driver.Wait(0.25);
        await Driver.Click(MouseButton.Right);
        (await Driver.Until(() => hero.State.Action == PlayerAction.Dodge, 2)).ShouldBeTrue();
        Driver.Release(Key.W);
        (await Driver.Until(() => hero.State.Action == PlayerAction.Idle && hero.State.Velocity.Length() < 0.05f)).ShouldBeTrue();
        await Leave(screen);
    }

    /// <summary>Shift sprints outside of a fight for as long as it is held, a press on the left stick until the stick is let go, and the right mouse button dodges even then. Among the posts Shift dodges.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task TheHandsMakeTheHeroSprint()
    {
        GameScreen screen = await Enter();
        Player hero = Game.PlayerOf(screen.Client);
        Driver.Hold(Key.W);
        await Driver.Tap(Key.Shift);
        (await Driver.Until(() => hero.State.Action == PlayerAction.Dodge, 2)).ShouldBeTrue();
        (await Driver.Until(() => hero.State.Action == PlayerAction.Idle)).ShouldBeTrue();
        await Alone();
        Driver.Hold(Key.Shift);
        (await Driver.Until(() => Pace() > Tuning.RunSpeed * 1.4f, 2)).ShouldBeTrue();
        hero.State.Action.ShouldBe(PlayerAction.Idle);
        Driver.Release(Key.Shift);
        (await Driver.Until(() => Pace() < Tuning.RunSpeed + 0.1f, 2)).ShouldBeTrue();
        Pace().ShouldBeGreaterThan(Tuning.RunSpeed * 0.8f);
        await Alone();
        Driver.Hold(Key.Shift);
        (await Driver.Until(() => Pace() > Tuning.RunSpeed * 1.4f, 2)).ShouldBeTrue();
        await Driver.Click(MouseButton.Right);
        (await Driver.Until(() => hero.State.Action == PlayerAction.Dodge, 2)).ShouldBeTrue();
        Driver.Release(Key.Shift);
        Driver.Release(Key.W);

        await Alone();
        Driver.Push(JoyAxis.LeftY, -1);
        await Driver.Tap(JoyButton.LeftStick);
        (await Driver.Until(() => Pace() > Tuning.RunSpeed * 1.4f, 2)).ShouldBeTrue();
        Driver.Push(JoyAxis.LeftY, 0);
        (await Driver.Until(() => Pace() < 0.1f, 2)).ShouldBeTrue();
        await Alone();
        Driver.Push(JoyAxis.LeftY, -1);
        (await Driver.Until(() => Pace() > Tuning.RunSpeed * 0.95f, 2)).ShouldBeTrue();
        await Driver.Wait(0.3);
        Pace().ShouldBeLessThan(Tuning.RunSpeed + 0.1f);
        Driver.Push(JoyAxis.LeftY, 0);
        await Leave(screen);

        float Pace()
            => Heading.Flat(hero.State.Velocity).Length();

        // Far from the posts, with all the way across the floor ahead of the camera.
        async Task Alone()
        {
            Hosted.Clear();
            hero.State.Position = Heading.Forward(screen.Camera.Yaw) * -(Tuning.ArenaRadius - 2);
            hero.State.FoughtTick = 0;
            (await Driver.Until(() => screen.Client.Prediction is { IsFighting: false } prediction && prediction.State.Position.DistanceTo(hero.State.Position) < 3 && hero.State.Action == PlayerAction.Idle, 5)).ShouldBeTrue();
        }
    }

    /// <summary>The guard is shown above the health for as long as it is raised or worn, tells when it is broken and goes away once it has mended.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task TheGuardIsShown()
    {
        GameScreen screen = await Enter();
        Player hero = Game.PlayerOf(screen.Client);
        HitDefinition knock = blow with { Power = 12, Stun = 10 };
        await Driver.Frames(3);
        Ui.Written.Clear();
        await Driver.Frames(3);
        Ui.Written.ShouldNotContain("GUARD");
        Driver.Hold(Key.Shift);
        (await Reads("GUARD")).ShouldBeTrue();
        (await Driver.Until(() => hero.State.IsGuarding && Hosted.Tick - hero.State.ActionStart > Tuning.GuardFreshTicks)).ShouldBeTrue();

        for (int count = 0; count < 12 && hero.State.Action == PlayerAction.Guard; count++)
        {
            hero.State.SafeUntil = 0;
            Vector3 from = hero.State.Position + Heading.Forward(hero.State.Yaw);
            Hosted.Combat.StrikePlayer(hero, knock, knock.Power, 0, from, from + Vector3.Up);
            await Driver.Frames(4);
        }

        hero.State.Action.ShouldBe(PlayerAction.Flinch);
        (await Reads("BROKEN")).ShouldBeTrue();
        await Driver.Wait(0.4);
        Driver.Release(Key.Shift);
        hero.State.GuardWear = 0;
        (await Driver.Until(() => screen.Client.Prediction!.State.GuardWear == 0)).ShouldBeTrue();
        await Driver.Wait(1.2);
        Ui.Written.Clear();
        await Driver.Frames(3);
        Ui.Written.ShouldNotContain("GUARD");
        Ui.Written.ShouldNotContain("BROKEN");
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
        (await Driver.Until(() => screen.World.SelfPosition.DistanceTo(hero.State.Position) < 0.3f)).ShouldBeTrue();

        foreach ((FormId form, int cuts) in new[] { (FormId.Base, 1), (FormId.Ember, 2) })
        {
            hero.State.Form = form;
            hero.State.FormEnd = int.MaxValue;
            (await Driver.Until(() => screen.World.Self?.Form == form)).ShouldBeTrue();
            AudioStream swing = house.Backstage.Bank.Get(SoundKind.Swing);
            List<double> heard = [];
            Quiet();
            Driver.Hold(Key.J);
            (await Driver.Until(() => screen.World.Self?.Action == PlayerAction.Move, 2)).ShouldBeTrue();
            Driver.Release(Key.J);
            MoveDefinition move = content.Moves[(MoveId)screen.World.Self.ShouldNotBeNull().Param];
            int start = screen.World.Self.ActionStart;

            (await Driver.Until(() =>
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
                AudioStreamPlayer3D[] players = [.. house.Screens.Sounds.GetChildren().OfType<AudioStreamPlayer3D>().Where(player => player.Stream == swing)];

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
        (await Driver.Until(() => screen.World.Targets.All(target => target.Center.DistanceTo(screen.World.SelfPosition) > 33))).ShouldBeTrue();
        await Driver.Tap(Key.Q);
        screen.Controls.Target.ShouldBe(0);
        hero.State.Position = new Vector3(0, 0, -4);
        post.State.Position = Vector3.Zero;
        (await Driver.Until(() => screen.World.Targets.Any(target => target.Center.DistanceTo(screen.World.SelfPosition) < 6))).ShouldBeTrue();

        await Driver.Tap(Key.J);
        (await Driver.Until(() => screen.World.Self?.Target == post.Id && screen.Controls.Target == 0, 3)).ShouldBeTrue();
        (await Shown()).ShouldContain("Training Post");
        Ui.Written.ShouldNotContain("locked on");
        (await Driver.Until(() => hero.State.Action == PlayerAction.Idle)).ShouldBeTrue();

        await Driver.Tap(Key.Q);
        screen.Controls.Target.ShouldBe(post.Id);
        (await Reads("locked on")).ShouldBeTrue();
        Ui.Written.ShouldContain("Training Post");
        (await Driver.Until(() => hero.Input.Target == post.Id, 2)).ShouldBeTrue();
        (await Driver.Until(() => MathF.Abs(Heading.Wrap(Heading.Of(Heading.Flat(post.Center - screen.World.SelfPosition)) - screen.Camera.Yaw)) < 0.15f)).ShouldBeTrue();
        screen.Camera.Lens.IsPositionBehind(post.Center).ShouldBeFalse();

        GameClient bo = Game.Join("Bo");
        (await Reads("Bo joined")).ShouldBeTrue();
        (await Driver.Until(() => screen.World.Player(bo.PlayerId) is not null)).ShouldBeTrue();
        screen.World.Targets.ShouldAllBe(target => !target.IsPlayer, "nobody is an enemy in the lobby");
        Game.Feud();
        (await Driver.Until(() => screen.World.Targets.Any(target => target.IsPlayer))).ShouldBeTrue();
        await Driver.Tap(Key.R);
        screen.Controls.Target.ShouldBe(bo.PlayerId);
        (await Reads("locked on")).ShouldBeTrue();
        Ui.Written.ShouldContain("Bo");
        await Driver.Wait(0.8);
        await Driver.Tap(JoyButton.RightStick);
        screen.Controls.Target.ShouldBe(post.Id);
        await Driver.Click(MouseButton.Middle);
        screen.Controls.Target.ShouldBe(0);
        (await Driver.Until(() => hero.Input.Target == 0, 2)).ShouldBeTrue();

        await Driver.Tap(JoyButton.RightShoulder);
        screen.Controls.Target.ShouldNotBe(0);

        for (int press = 0; press < 3 && screen.Controls.Target != bo.PlayerId; press++)
        {
            await Driver.Tap(Key.R);
        }

        screen.Controls.Target.ShouldBe(bo.PlayerId);
        bo.Dispose();
        (await Reads("Bo left")).ShouldBeTrue();
        (await Driver.Until(() => screen.Controls.Target == 0)).ShouldBeTrue();

        Enemy regent = Hosted.SpawnEnemy(EnemyKind.Regent, new Vector3(0, 0, 9));
        (await Driver.Until(() => screen.World.Targets.Any(target => target.Id == regent.Id && target.Bars > 1))).ShouldBeTrue();

        for (int press = 0; press < 4 && screen.Controls.Target != regent.Id; press++)
        {
            await Driver.Tap(Key.R);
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

        await Driver.Tap(Key.Down);
        await Driver.Tap(Key.Right);
        (await Reads("MAGIC")).ShouldBeTrue();

        foreach (SpellDefinition spell in content.Spells.All)
        {
            Ui.Written.ShouldContain(spell.Name);
        }

        Ui.Written.ShouldContain("All");
        await Driver.Tap(JoyButton.DpadDown);
        await Driver.Tap(JoyButton.DpadRight);
        (await Driver.Until(() => hero.State.Action == PlayerAction.Cast && hero.State.Param == (int)SpellId.Frost, 2)).ShouldBeTrue();
        (await Reads("ACTIONS")).ShouldBeTrue();
        (await Driver.Until(() => hero.State.Action == PlayerAction.Idle)).ShouldBeTrue();

        await Driver.Click(MouseButton.WheelDown);
        await Driver.Click(MouseButton.WheelDown);
        await Driver.Tap(Key.J);
        (await Reads("ITEMS")).ShouldBeTrue();
        Ui.Written.ShouldContain("Tonic");
        Ui.Written.ShouldContain($"x{Tuning.Tonics}");
        await Driver.Wait(0.2);
        hero.State.Action.ShouldBe(PlayerAction.Idle);

        hero.State.Health = Tuning.MaxHealth;
        await Driver.Tap(Key.J);
        await Driver.Wait(0.2);
        hero.State.Action.ShouldBe(PlayerAction.Idle);
        (await Reads("ITEMS")).ShouldBeTrue();
        await Driver.Tap(Key.Left);
        (await Reads("ACTIONS")).ShouldBeTrue();
        (await Driver.Until(() => !Input.IsActionPressed(house.Backstage.Keys.MenuBack), 1)).ShouldBeTrue();
        await Driver.Tap(Key.C);
        (await Reads("ACTIONS")).ShouldBeTrue();

        await Driver.Click(MouseButton.WheelUp);
        await Driver.Tap(Key.Up);
        await Driver.Tap(Key.J);
        (await Driver.Until(() => hero.State.Action == PlayerAction.Move, 2)).ShouldBeTrue();
        (await Driver.Until(() => hero.State.Action == PlayerAction.Idle)).ShouldBeTrue();

        hero.State.Surge = Tuning.MaxSurge;
        (await Driver.Until(() => screen.World.Self?.Surge >= content.Forms[FormId.Tide].Cost)).ShouldBeTrue();
        await Driver.Tap(Key.Up);
        await Driver.Tap(Key.Right);
        (await Reads("Tide")).ShouldBeTrue();
        Ui.Written.ShouldContain("Ember");
        await Driver.Tap(Key.Down);
        await Driver.Tap(Key.Right);
        (await Driver.Until(() => hero.State.Form == FormId.Tide, 3)).ShouldBeTrue();
        (await Reads("TIDE")).ShouldBeTrue();
        (await Driver.Until(() => hero.State.Action == PlayerAction.Idle)).ShouldBeTrue();
        await Driver.Tap(Key.Up);
        await Driver.Tap(Key.Right);
        (await Driver.Until(() => hero.State.Form == FormId.Base, 3)).ShouldBeTrue();
        (await Driver.Until(() => hero.State.Action == PlayerAction.Idle)).ShouldBeTrue();
        await Leave(screen);
    }

    /// <summary>The number and letter keys give the commands of the menu without it, and one that cannot be given yet does nothing.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task CommandsHaveKeysOfTheirOwn()
    {
        GameScreen screen = await Enter();
        Player hero = Game.PlayerOf(screen.Client);
        await Driver.Tap(Key.G);
        await Driver.Wait(0.2);
        hero.State.Form.ShouldBe(FormId.Base);
        hero.State.Action.ShouldBe(PlayerAction.Idle);

        hero.State.Surge = Tuning.MaxSurge;
        (await Driver.Until(() => screen.World.Self?.Surge >= content.Forms[FormId.Ember].Cost)).ShouldBeTrue();
        await Driver.Tap(Key.F);
        (await Driver.Until(() => hero.State.Form == FormId.Ember, 3)).ShouldBeTrue();
        (await Reads("EMBER")).ShouldBeTrue();
        (await Reads("Revert")).ShouldBeTrue();
        (await Driver.Until(() => hero.State.Action == PlayerAction.Idle)).ShouldBeTrue();
        await Driver.Tap(Key.V);
        (await Driver.Until(() => hero.State.Form == FormId.Base, 3)).ShouldBeTrue();
        (await Reads("SURGE")).ShouldBeTrue();
        (await Driver.Until(() => hero.State.Action == PlayerAction.Idle)).ShouldBeTrue();

        await Driver.Tap(Key.Key1);
        (await Driver.Until(() => hero.State.Action == PlayerAction.Cast && hero.State.Param == (int)SpellId.Flare, 2)).ShouldBeTrue();
        (await Driver.Until(() => hero.State.Action == PlayerAction.Idle)).ShouldBeTrue();

        hero.State.Health = 30;
        (await Driver.Until(() => screen.World.Self?.Health < Tuning.MaxHealth)).ShouldBeTrue();
        await Driver.Tap(Key.Z);
        (await Driver.Until(() => hero.State.Action == PlayerAction.Item && hero.State.Param == (int)CommandCode.Tonic, 2)).ShouldBeTrue();
        (await Driver.Until(() => hero.State.Action == PlayerAction.Idle)).ShouldBeTrue();

        hero.State.Magic = 5;
        (await Driver.Until(() => screen.World.Self?.Magic < Tuning.MaxMagic)).ShouldBeTrue();
        await Driver.Tap(Key.X);
        (await Driver.Until(() => hero.State.Action == PlayerAction.Item && hero.State.Param == (int)CommandCode.Ether, 2)).ShouldBeTrue();
        (await Driver.Until(() => hero.State.Action == PlayerAction.Idle)).ShouldBeTrue();

        await Driver.Tap(Key.Key4);
        (await Driver.Until(() => hero.State.Action == PlayerAction.Cast && hero.State.Param == (int)SpellId.Mend, 2)).ShouldBeTrue();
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
        Ui.Written.ShouldContain("E");
        hero.State.Reaction.ShouldBe(ReactionKind.Vault);
        await Driver.Tap(Key.E);
        (await Driver.Until(() => hero.State.Action == PlayerAction.Move && hero.State.Param == (int)MoveId.Vault, 2)).ShouldBeTrue();
        (await Driver.Until(() => lancer.State.Action == EnemyAction.Stagger, 3)).ShouldBeTrue();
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
        Ui.Written.ShouldContain("Press Enter to start the battle");
        Ui.Written.ShouldContain("HP");
        Ui.Written.ShouldContain("MP");
        Ui.Written.ShouldContain("SURGE");
        Ui.Written.ShouldContain($"Tonic x{Tuning.Tonics}    Ether x{Tuning.Ethers}");
        Ui.Written.ShouldContain("Ada");
        Ui.Written.ShouldContain($"{Tuning.MaxHealth}");

        await Driver.Tap(Key.Enter);
        (await Driver.Until(() => match.Phase == MatchPhase.Intro, 2)).ShouldBeTrue();
        (await Reads("ROUND 1")).ShouldBeTrue();
        (await Reads(content.Rounds.All[0].Name)).ShouldBeTrue();
        Ui.Written.ShouldContain($"ROUND 1 / {rounds}");
        match.PhaseEnd = Hosted.Tick + 20;
        (await Reads("Foes left:")).ShouldBeTrue();
        match.Phase.ShouldBe(MatchPhase.Fight);

        Hosted.Combat.StrikePlayer(hero, blow, blow.Power, 0, hero.State.Position + Vector3.Back, hero.State.Center);
        (await Driver.Until(() => screen.World.Self?.Health < Tuning.MaxHealth)).ShouldBeTrue();
        (await Reads($"{hero.State.Health}")).ShouldBeTrue();
        hero.State.Health = 20;
        (await Driver.Until(() => screen.World.Self?.Health <= 20)).ShouldBeTrue();
        await Driver.Frames(3);

        Hosted.Combat.StrikePlayer(hero, deathblow, deathblow.Power, 0, hero.State.Position + Vector3.Back, hero.State.Center);
        (await Reads("YOU FELL")).ShouldBeTrue();
        (await Reads("Back on your feet in")).ShouldBeTrue();
        (await Reads("Ada fell")).ShouldBeTrue();
        hero.State.RespawnAt = Hosted.Tick + 10;
        (await Driver.Until(() => screen.World.Self?.IsAlive == true)).ShouldBeTrue();
        (await Shown()).ShouldNotContain("YOU FELL");

        (await Driver.Until(() =>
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

        foreach (string head in (string[])["Score", "Foes", "Falls", "Damage", "Ada"])
        {
            Ui.Written.ShouldContain(head);
        }

        Ui.Written.ShouldContain(written => written.StartsWith("Press Enter to return to the lobby", StringComparison.Ordinal));
        hero.State.Falls.ShouldBe(1);
        hero.State.Defeats.ShouldBeGreaterThan(0);
        await Driver.Tap(Key.Enter);
        (await Driver.Until(() => match.Phase == MatchPhase.Lobby, 2)).ShouldBeTrue();
        (await Reads("LOBBY")).ShouldBeTrue();
        await Leave(screen);
    }

    /// <summary>Someone who does not lead the match is told whom to wait for, before the match and after it, and cannot start it.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task AFollowerWaitsForTheLeader()
    {
        house.Matchmaker.Game = new TestGame();
        GameClient bo = Game.Join("Bo");
        Game.RunUntil(() => bo.Status == ClientStatus.Playing).ShouldBeTrue();
        GameScreen screen = await Enter(false);
        MatchState match = Hosted.Match;
        match.Leader.ShouldBe(bo.PlayerId);
        (await Reads("Waiting for Bo to start the battle")).ShouldBeTrue();
        await Driver.Tap(Key.Enter);
        await Driver.Wait(0.3);
        match.Phase.ShouldBe(MatchPhase.Lobby);

        bo.Start();
        (await Driver.Until(() => match.Phase == MatchPhase.Intro, 2)).ShouldBeTrue();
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
        house.Matchmaker.Game = new TestGame();
        GameClient bo = Game.Join("Bo");
        Game.RunUntil(() => bo.Status == ClientStatus.Playing).ShouldBeTrue();
        GameScreen screen = await Enter(false);
        Player hero = Game.PlayerOf(screen.Client);
        Player rival = Game.PlayerOf(bo);
        Game.Feud();
        Camera3D lens = screen.Camera.Lens;
        Vector3 ahead = Heading.Flat(-lens.GlobalBasis.Z).Normalized();
        Vector3 right = Heading.Flat(lens.GlobalBasis.X).Normalized();
        Vector3 eye = Heading.Flat(lens.GlobalPosition);
        Vector3 place = hero.State.Position + (ahead * 2.2f) + (right * 1.2f);
        int health = Tuning.MaxHealth / 2;
        List<Rect2> bars = [];

        // The lobby mends everyone twice a second, so the rival is put back before every step of the match.
        Driver.EachFrame = () =>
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

        (await Driver.Until(() => Share() is > 0.49f and < 0.51f)).ShouldBeTrue();
        bars[^2].Size.X.ShouldBeInRange(36, 96);
        lens.GetViewport().GetVisibleRect().HasPoint(bars[^2].GetCenter()).ShouldBeTrue();

        health = 1;
        (await Driver.Until(() => Share() is > 0 and < 0.01f)).ShouldBeTrue();

        health = Tuning.MaxHealth;
        (await Driver.Until(() => Share() == 1)).ShouldBeTrue();

        place = eye + ahead + (right * 14);
        (await Driver.Until(IsBare)).ShouldBeTrue();
        await Driver.Frames(3);
        bars.ShouldBeEmpty();
        screen.World.Targets.ShouldContain(target => target.Id == rival.Id);

        place = hero.State.Position + (ahead * 2.2f) + (right * 1.2f);
        (await Driver.Until(() => Share() == 1)).ShouldBeTrue();

        place = eye - (ahead * 3);
        (await Driver.Until(IsBare)).ShouldBeTrue();
        await Driver.Frames(3);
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
                Ui.Slab(canvas, box, Colors.White, 0);
                Ui.Slab(canvas, box, Colors.White);
            }

            drawn++;
        };

        Watch.Found.Clear();
        house.Show(canvas);
        (await Driver.Until(() => drawn > 0)).ShouldBeTrue();
        await Driver.Frames(2);
        Watch.Found.ShouldBeEmpty();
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
        EffectLayer effects = Driver.Below(screen).OfType<EffectLayer>().Single();
        MultiMesh sparks = effects.GetChildren().OfType<MultiMeshInstance3D>().Single().Multimesh;
        Vector3 place = post.Center;
        int me = hero.Id;
        (await Driver.Until(() => sparks.VisibleInstanceCount == 0)).ShouldBeTrue();

        Hosted.Emit(GameEventKind.Hit, me, post.Id, 5, 0, place);
        Hosted.Emit(GameEventKind.Hit, post.Id, me, 30, (int)HitFlags.Finisher, hero.State.Center);
        Hosted.Emit(GameEventKind.Hit, bo.PlayerId, post.Id, 30, (int)HitFlags.Launch, place);
        Hosted.Emit(GameEventKind.Guarded, post.Id, me, 0, 0, hero.State.Center);
        Hosted.Emit(GameEventKind.Guarded, post.Id, me, 1, 0, hero.State.Center);
        Hosted.Emit(GameEventKind.GuardBroken, post.Id, me, 0, 0, hero.State.Center);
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
        (await Driver.Until(() => sparks.VisibleInstanceCount > 40)).ShouldBeTrue();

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
        (await Driver.Until(() => Driver.Below(screen).OfType<ProjectileView>().Count() == 2)).ShouldBeTrue();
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
        await Driver.Wait(0.3);
        Driver.Below(screen).OfType<FeedPanel>().Single()._Process(8);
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
        PauseMenu pause = Driver.Below(screen).OfType<PauseMenu>().Single();
        pause.Visible.ShouldBeFalse();
        screen.Controls.IsEnabled.ShouldBeTrue();

        await Driver.Tap(Key.Escape);
        pause.Visible.ShouldBeTrue();
        screen.Controls.IsEnabled.ShouldBeFalse();
        screen.Camera.IsLooking.ShouldBeFalse();
        Vector3 from = hero.State.Position;
        int tick = Hosted.Tick;
        Driver.Hold(Key.W);
        await Driver.Tap(Key.J);
        await Driver.Wait(0.4);
        Driver.Release(Key.W);
        hero.State.Position.DistanceTo(from).ShouldBeLessThan(0.05f);
        hero.State.Action.ShouldBe(PlayerAction.Idle);
        Hosted.Tick.ShouldBeGreaterThan(tick + 10);
        float yaw = screen.Camera.Yaw;
        Driver.Move(new Vector2(200, 0));
        await Driver.Frames(3);
        screen.Camera.Yaw.ShouldBe(yaw);

        SettingsPanel options = Driver.Below(pause).OfType<SettingsPanel>().Single();
        options.IsVisibleInTree().ShouldBeFalse();
        Driver.Press(pause, "Settings");
        options.IsVisibleInTree().ShouldBeTrue();
        options.Tab.ShouldBe(SettingsTab.Gameplay);
        await Driver.Tap(Key.E);
        options.Tab.ShouldBe(SettingsTab.Video);
        await Driver.Tap(Key.Q);
        await Driver.Tap(Key.Q);
        options.Tab.ShouldBe(SettingsTab.Controls);
        await Driver.Tap(Key.Escape);
        options.IsVisibleInTree().ShouldBeFalse("escape goes back to the menu first");
        pause.Visible.ShouldBeTrue();
        await Driver.Tap(Key.Escape);
        pause.Visible.ShouldBeFalse();
        screen.Controls.IsEnabled.ShouldBeTrue();
        screen.Camera.IsLooking.ShouldBeTrue();

        await Driver.Tap(JoyButton.Back);
        pause.Visible.ShouldBeTrue();
        Driver.Press(pause, "Back to the match");
        pause.Visible.ShouldBeFalse();
        Driver.Hold(Key.W);
        (await Driver.Until(() => hero.State.Position.DistanceTo(from) > 1)).ShouldBeTrue();
        Driver.Release(Key.W);

        (await Shown()).ShouldNotContain(written => written.StartsWith("ping ", StringComparison.Ordinal));
        await Driver.Tap(Key.F3);
        (await Reads("ping ")).ShouldBeTrue();
        Ui.Written.ShouldContain(written => written.StartsWith("lost 0 %", StringComparison.Ordinal));
        await Driver.Tap(Key.F3);
        (await Shown()).ShouldNotContain(written => written.StartsWith("ping ", StringComparison.Ordinal));

        await Driver.Tap(Key.Escape);
        closed.ShouldBeNull();
        Driver.Press(pause, "Leave the match");
        closed.ShouldBe("");
        await Leave(screen);

        GameScreen second = await Enter();
        second.Closed += reason => closed = reason;
        Game.Server.Close();
        (await Driver.Until(() => closed is { Length: > 0 })).ShouldBeTrue();
        closed.ShouldBe("The host ended the match.");
        await Leave(second);
    }

    /// <summary>The join page of the title screen searches, lists the match that answers with its players and its round, and joins the one that is picked.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task TheJoinPageListsTheMatchesItFinds()
    {
        house.Matchmaker.Game = new TestGame();
        Settings.Port = Game.Host.Port + 1;
        MenuScreen menu = house.Screens.Menu("");
        string joined = "";
        menu.Joined += address => joined = address;
        house.Show(menu);
        Driver.EachFrame = Game.KeepPace;
        menu.Open(MenuTab.Join);
        await Driver.Wait(0.3);
        ItemList list = Driver.Below(menu).OfType<ItemList>().Single();
        list.ItemCount.ShouldBe(1);
        list.GetItemText(0).ShouldBe("Searching...");
        list.IsItemSelectable(0).ShouldBeFalse();

        Settings.Port = Game.Host.Port;
        menu.Open(MenuTab.Join);
        list = Driver.Below(menu).OfType<ItemList>().Single();
        (await Driver.Until(() => list.ItemCount == 1 && list.GetItemText(0).StartsWith("Test Match", StringComparison.Ordinal))).ShouldBeTrue();
        list.GetItemText(0).ShouldContain($"0/{Tuning.MaxPlayers}, Monster Rounds, in the lobby");
        list.IsItemDisabled(0).ShouldBeFalse();

        GameClient bo = Game.Join("Bo");
        (await Driver.Until(() => list.ItemCount == 1 && list.GetItemText(0).Contains($"1/{Tuning.MaxPlayers},", StringComparison.Ordinal))).ShouldBeTrue();
        bo.Start();

        // The simulated match only goes so far in a frame, and frames are slow while the town behind the title is built.
        (await Driver.Until(() => list.ItemCount == 1 && list.GetItemText(0).Contains("round 1", StringComparison.Ordinal), 60)).ShouldBeTrue();

        list.Select(0);
        list.EmitSignal(ItemList.SignalName.ItemSelected, 0);
        Settings.Address.ShouldBe(Game.Host.ToString());
        Driver.Below(menu).OfType<LineEdit>().ShouldContain(field => field.Text == Game.Host.ToString());
        list.EmitSignal(ItemList.SignalName.ItemActivated, 0);
        joined.ShouldBe(Game.Host.ToString());

        await house.Leave(menu);
    }

    private async Task<GameScreen> Enter(bool isNew = true)
    {
        if (isNew)
        {
            house.Matchmaker.Game = new TestGame();
        }

        GameScreen screen = await house.Enter();
        (await Driver.Until(() => screen.World.Targets.Count > 0)).ShouldBeTrue();
        return screen;
    }

    private async Task Leave(GameScreen screen)
        => await house.Leave(screen);

    private async Task<List<string>> Shown()
        => await house.Shown();

    private async Task<bool> Reads(string text, double seconds = 5)
        => await house.Reads(text, seconds);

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
