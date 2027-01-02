#if DEBUG
namespace Markwardt.LingeringSky;

/// <summary>
/// The story as the player meets it: the real screen on a network that only exists in memory. The picture waits for the place, talks
/// are read and answered with the keys, shots are cut short, and the pack changes what the hero carries.
/// </summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class TellingTests(Node testScene) : TestClass(testScene)
{
    private readonly Backstage backstage = new();
    private readonly ErrorWatch watch = new();
    private readonly SimulatedMatchmaker matchmaker = new();
    private readonly SceneDriver driver = new(testScene);
    private readonly Shortcut shortcut = new();
    private readonly List<Node> shown = [];
    private readonly HitDefinition deathblow = new() { Start = 0, End = 1, Power = 100000, Flags = HitFlags.Finisher };
    private Screens? screens;

    private Screens Made => screens ?? throw new InvalidOperationException("The screens were not built.");

    private StoryDirector Told => matchmaker.Game.Server.World.Story ?? throw new InvalidOperationException("No story is told.");

    /// <summary>Builds what makes the screens, as the game does when it starts.</summary>
    [SetupAll]
    public void Build()
    {
        screens = backstage.Screens(matchmaker);
        TestScene.AddChild(screens.Sounds);
        OS.AddLogger(watch);
    }

    /// <summary>Takes down what plays the sounds, a moment after they have stopped.</summary>
    /// <returns>A task that ends once everything is taken down.</returns>
    [CleanupAll]
    public async Task Clear()
    {
        OS.RemoveLogger(watch);
        Made.Sounds.Hush();
        await driver.Wait(0.2);
        Made.Sounds.QueueFree();
    }

    /// <summary>Lets go of every key and takes the screen down.</summary>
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
        await driver.Frames(2);
    }

    /// <summary>The picture is dark and the story waits until the place is built. Then a talk is written out, read on with a button, and what the hero stands before is offered, held and answered for.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task ATalkIsReadAndAnswered()
    {
        GameScreen screen = await Enter(StoryBeat.Memories);
        VeilPanel veil = Find<VeilPanel>(screen);
        DialogPanel dialog = Find<DialogPanel>(screen);
        PromptPanel prompt = Find<PromptPanel>(screen);
        veil.Darkness.ShouldBe(1);
        (await driver.Until(() => dialog.Who is not null, 90)).ShouldBeTrue();
        veil.IsReady.ShouldBeTrue();
        dialog.Who.ShouldBe(Townsfolk.Posy);
        dialog.Line.ShouldStartWith("There's no up.");
        (await driver.Until(() => veil.Darkness < 0.05f)).ShouldBeTrue();
        dialog.IsWriting.ShouldBeTrue();
        await driver.Click(MouseButton.Left);
        dialog.IsWriting.ShouldBeFalse();
        dialog.Who.ShouldBe(Townsfolk.Posy);
        await Read(screen, () => Told.State.Objective == ObjectiveId.ListenToThings);

        Player hero = matchmaker.Game.PlayerOf(screen.Client);
        Vector3 top = Told.Stage.Plan.Spots["top"];
        Told.Rescue.Put(hero, new Vector3(top.X + 0.95f, 0, top.Z), -MathF.PI * 0.5f);
        (await driver.Until(() => prompt.Offer == "Hold")).ShouldBeTrue();
        await driver.Tap(Key.E);
        (await driver.Until(() => dialog.Line.StartsWith("The top turns", StringComparison.Ordinal))).ShouldBeTrue();
        dialog.Who.ShouldBeNull();
        await Read(screen, () => Told.State.Count == 1);

        // The answer is what the cursor is on, which the keys move, and a turn past the last goes back to the first.
        Told.Talks.Begin(TalkId.ChooseMemory, hero, 0, choice => hero.State.Energy = 100 + choice);
        await Read(screen, () => dialog.IsAsking);
        dialog.Choice.ShouldBe(0);
        await driver.Tap(Key.Up);
        dialog.Choice.ShouldBe(3);
        await driver.Tap(Key.Down);
        await driver.Tap(Key.Down);
        dialog.Choice.ShouldBe(1);
        await driver.Click(MouseButton.Left);
        (await driver.Until(() => hero.State.Energy == 101)).ShouldBeTrue();
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>A drama goes on by itself and cuts from take to take, what is said floats beside the face of whoever says it and never over it, its question is answered beside the hero, and a button that is held skips the rest.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task ADramaIsFilmed()
    {
        GameScreen screen = await Enter(StoryBeat.Sharing);
        DialogPanel dialog = Find<DialogPanel>(screen);
        PlayerState hero = matchmaker.Game.PlayerOf(screen.Client).State;
        (await driver.Until(() => Find<VeilPanel>(screen).Darkness < 0.05f, 90)).ShouldBeTrue();
        Told.Rehearse(TalkId.DotSharing);
        (await driver.Until(() => screen.World.Drama?.Talk == TalkId.DotSharing && screen.World.DramaLine == 0 && screen.World.DramaSeconds > 1, 90)).ShouldBeTrue();
        screen.World.IsStaged.ShouldBeTrue();
        Drama drama = screen.World.Drama.ShouldNotBeNull();
        screen.Camera.Lens.GlobalPosition.DistanceTo(drama.Place(drama.Takes[0].From.Eye)).ShouldBeLessThan(2.5f);
        Beside(Townsfolk.Dot);
        Vector3 wide = screen.Camera.Lens.GlobalPosition;
        (await driver.Until(() => screen.World.DramaLine == 1 && screen.World.DramaSeconds > 0.6f, 20)).ShouldBeTrue("nobody has to press anything");
        screen.Take.ShouldBe(1);
        screen.Camera.Lens.GlobalPosition.DistanceTo(wide).ShouldBeGreaterThan(1);
        Beside(Townsfolk.Dot);
        driver.Hold(Key.J);
        (await driver.Until(() => hero.Action != PlayerAction.Talk && screen.World.Drama is null)).ShouldBeTrue();
        driver.Release(Key.J);
        (await driver.Until(() => Find<VeilPanel>(screen).Darkness < 0.05f)).ShouldBeTrue();

        Told.Rehearse(TalkId.PosyKnock);
        (await driver.Until(() => dialog.IsAsking && screen.World.DramaSeconds > 5, 90)).ShouldBeTrue();
        Beside(Townsfolk.Posy);
        Rect2 picture = new(Vector2.Zero, dialog.Size);
        picture.Encloses(dialog.Replies).ShouldBeTrue();
        dialog.Replies.Intersects(dialog.Box).ShouldBeFalse();
        dialog.Replies.HasPoint(screen.Camera.Lens.UnprojectPosition(Head(screen.World.HeroAt(0).ShouldNotBeNull().Crown))).ShouldBeFalse();
        await driver.Click(MouseButton.Left);
        (await driver.Until(() => dialog.Line == "There's no cloud.")).ShouldBeTrue();
        (await driver.Until(() => screen.World.Drama is null, 15)).ShouldBeTrue();
        watch.Found.ShouldBeEmpty();

        void Beside(Townsfolk who)
        {
            dialog.Who.ShouldBe(who);
            Vector2 face = screen.Camera.Lens.UnprojectPosition(Head(screen.World.Person(who).ShouldNotBeNull().Crown));
            new Rect2(Vector2.Zero, dialog.Size).Encloses(dialog.Box).ShouldBeTrue($"{dialog.Box}");
            dialog.Box.HasPoint(face).ShouldBeFalse($"{dialog.Box} covers {face}");
            dialog.Tip.ShouldNotBeNull().DistanceTo(face).ShouldBeLessThan(dialog.Size.Y * 0.2f);
        }

        Vector3 Head(Vector3 crown)
            => crown - new Vector3(0, 0.17f, 0);
    }

    /// <summary>Whoever still holds the key to sprint or guard with when a scene begins does not skip it with that, for themselves and everybody else.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task ASceneIsNotSkippedByAccident()
    {
        GameScreen screen = await Enter(StoryBeat.Sharing);
        (await driver.Until(() => Find<VeilPanel>(screen).Darkness < 0.05f, 90)).ShouldBeTrue();
        driver.Hold(Key.Shift);
        Told.Rehearse(TalkId.DotSharing);
        (await driver.Until(() => screen.World.Drama?.Talk == TalkId.DotSharing && screen.World.DramaLine == 0, 90)).ShouldBeTrue();
        await driver.Wait(1.5);
        screen.World.Drama.ShouldNotBeNull();
        screen.World.DramaLine.ShouldBeLessThan(2);
        driver.Release(Key.Shift);
        driver.Hold(Key.J);
        (await driver.Until(() => screen.World.Drama is null)).ShouldBeTrue();
        driver.Release(Key.J);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>The three tools to choose from each have a card over them that says what sets it apart. The cards never cover each other, that of the tool in reach offers it, and all are gone once it is taken. No other mark or prompt gets in between.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task ThreeCardsTellTheToolsApart()
    {
        GameScreen screen = await Enter(StoryBeat.Breach);
        ToolPanel panel = Find<ToolPanel>(screen);
        PromptPanel prompt = Find<PromptPanel>(screen);
        Player hero = matchmaker.Game.PlayerOf(screen.Client);
        WeaponId[] tools = [WeaponId.Knife, WeaponId.Pole, WeaponId.Mallet];
        driver.EachFrame += Hurry;
        await Read(screen, () => Told.State is { Objective: ObjectiveId.TakeTool, Shot: ShotId.None }, 400);
        driver.EachFrame -= Hurry;
        (await driver.Until(() => panel.Cards.Count == 3)).ShouldBeTrue();
        await driver.Wait(0.4);
        panel.Cards.Select(card => card.Tool).ShouldBe(tools, "from left to right, before the hero does anything");
        panel.Head.ShouldBe(new StoryWords().Choice(null).Head);
        Apart();

        foreach (WeaponId tool in tools)
        {
            backstage.Ui.Written.ShouldContain(new StoryWords().Tool(tool));
        }

        foreach (WeaponId tool in tools)
        {
            Prop prop = Told.Props.Single(prop => backstage.Content.Props.IsOffered(prop.State) && backstage.Content.Props[prop.State.Kind].Tool == tool);
            Told.Rescue.Put(hero, prop.State.Position + new Vector3(1.1f, 0, 0), -MathF.PI * 0.5f);
            (await driver.Until(() => panel.Near == tool)).ShouldBeTrue(tool.ToString());
            await driver.Wait(0.3);
            Apart();
            prompt.Offer.ShouldBeEmpty();
        }

        backstage.Ui.Written.ShouldContain("Take this one");
        await driver.Tap(Key.E);
        (await driver.Until(() => hero.State.Weapon == WeaponId.Mallet && panel.Cards.Count == 0)).ShouldBeTrue();
        panel.Head.ShouldBeEmpty();
        watch.Found.ShouldBeEmpty();

        void Apart()
            => panel.Cards.Zip(panel.Cards.Skip(1)).ShouldAllBe(pair => pair.First.Box.End.X < pair.Second.Box.Position.X);

        // The shots before it take half a minute.
        void Hurry()
            => Told.State.ShotStart -= Told.State.Shot != ShotId.None ? 8 : 0;
    }

    /// <summary>Whoever stops before a door sees what there is to see at it, and no longer once they turn away. A door that is gone has nothing to say.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task ADoorTellsOfItsHouse()
    {
        GameScreen screen = await Enter(StoryBeat.Tipping);
        DoorPanel panel = Find<DoorPanel>(screen);
        Player hero = matchmaker.Game.PlayerOf(screen.Client);
        (await driver.Until(() => Find<VeilPanel>(screen).Darkness < 0.05f && screen.World.Self is not null, 90)).ShouldBeTrue();
        panel.Text.ShouldBeEmpty();
        Before(12, 0);
        (await driver.Until(() => panel.Text == new DoorWords()[12])).ShouldBeTrue();
        Before(12, MathF.PI);
        (await driver.Until(() => panel.Text.Length == 0)).ShouldBeTrue();
        Told.State.Signs.ShouldBe(Signs.NoDoor);
        Before(21, 0);
        await driver.Wait(1.5);
        panel.Text.ShouldBeEmpty();
        watch.Found.ShouldBeEmpty();

        void Before(int number, float turn)
        {
            Building house = backstage.Content.Places.Plan(SceneId.Town)!.Buildings.Single(building => building.Number == number);
            Vector3 inward = house.Doorstep(-0.8f) - house.Doorstep(0.7f);
            Told.Rescue.Put(hero, house.Doorstep(0.7f), MathF.Atan2(inward.X, inward.Z) + turn);
        }
    }

    /// <summary>The pack shows what the hero has, asks the host for whatever is chosen, tells when nothing can be changed, and closes when somebody speaks to the hero.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task ThePackChangesWhatAHeroCarries()
    {
        GameScreen screen = await Enter(StoryBeat.End);
        HeroMenu pack = Find<HeroMenu>(screen);
        Player hero = matchmaker.Game.PlayerOf(screen.Client);
        (await driver.Until(() => Find<VeilPanel>(screen).Darkness < 0.05f && screen.World.Self is { Action: PlayerAction.Idle }, 90)).ShouldBeTrue();
        pack.Visible.ShouldBeFalse();
        await driver.Tap(Key.Tab);
        pack.Visible.ShouldBeTrue();
        screen.Controls.IsEnabled.ShouldBeFalse();
        hero.State.Weapon.ShouldBe(WeaponId.Knife);
        driver.Press(pack.Page, backstage.Content.Weapons[WeaponId.Mallet].Name);
        (await driver.Until(() => hero.State.Weapon == WeaponId.Mallet && screen.World.Self?.Weapon == WeaponId.Mallet)).ShouldBeTrue();
        CharmId worn = hero.State.FirstCharm;
        worn.ShouldNotBe(CharmId.None);
        await driver.Frames(3);
        Find<Hud>(screen).Visible.ShouldBeFalse();
        pack.Turn(HeroTab.Bag);
        driver.Press(pack.Page, new GearWords().Charm(worn).Name);
        (await driver.Until(() => !hero.State.Wears(worn))).ShouldBeTrue();
        hero.State.Health = 20;
        int bread = hero.State.Bread;
        (await driver.Until(() => screen.World.Self?.Health == 20)).ShouldBeTrue();
        driver.Press(pack.Page, new GearWords().Bread.Name);
        (await driver.Until(() => hero.State.Bread == bread - 1 && hero.State.Health > 20)).ShouldBeTrue();
        (await driver.Until(() => screen.World.Self is { Action: PlayerAction.Idle })).ShouldBeTrue();
        backstage.Ui.Written.ShouldNotContain("Something is after you");
        await driver.Tap(Key.Tab);
        pack.Visible.ShouldBeFalse();
        screen.Controls.IsEnabled.ShouldBeTrue();
        Find<Hud>(screen).Visible.ShouldBeTrue();

        await driver.Tap(Key.Tab);
        pack.Visible.ShouldBeTrue();
        matchmaker.Game.Server.World.SpawnEnemy(EnemyKind.Mote, hero.State.Position + new Vector3(0, 0, 2));
        (await driver.Until(() => backstage.Ui.Written.Contains("Something is after you"))).ShouldBeTrue();
        driver.Press(pack.Page, backstage.Content.Weapons[WeaponId.Pole].Name);
        await driver.Frames(10);
        hero.State.Weapon.ShouldBe(WeaponId.Mallet);
        Told.Talks.Begin(TalkId.PosyWaits, hero, 0);
        (await driver.Until(() => !pack.Visible)).ShouldBeTrue();
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>The display tells how a friend is and who needs helping up, what the hero has just come by, and what somebody calls out.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task FriendsFindsAndCallsAreShown()
    {
        GameScreen screen = await Enter(StoryBeat.End);
        List<string> written = backstage.Ui.Written;
        GameClient friend = matchmaker.Game.Join("Bob");
        Player hero = matchmaker.Game.PlayerOf(screen.Client);
        (await driver.Until(() => Find<VeilPanel>(screen).Darkness < 0.05f && friend.Status == ClientStatus.Playing && written.Contains("Bob"), 90)).ShouldBeTrue();
        World world = matchmaker.Game.Server.World;
        Player bob = matchmaker.Game.PlayerOf(friend);
        Enemy striker = world.SpawnEnemy(EnemyKind.Mote, hero.State.Position + new Vector3(0, 0, 3));

        void Fell(Player player)
        {
            player.State.SafeUntil = 0;
            world.Combat.StrikePlayer(player, deathblow, deathblow.Power, striker.Id, striker.State.Position, player.State.Center);
        }

        hero.State.Position = bob.State.Position + new Vector3(0, 0, -4);
        Fell(bob);
        written.Clear();
        (await driver.Until(() => written.Contains("Help up"))).ShouldBeTrue();
        bob.State.Action = PlayerAction.Idle;
        bob.State.Health = bob.State.MaxHealth;
        Fell(hero);
        written.Clear();
        (await driver.Until(() => written.Contains("You are down") && written.Contains("A friend can help you up"))).ShouldBeTrue();
        world.Remove(striker);
        hero.State.Action = PlayerAction.Idle;
        hero.State.Health = hero.State.MaxHealth;

        Told.Stage.Bark(Townsfolk.Posy, BarkId.LikesLight, true);
        string call = new StoryWords().Bark(BarkId.LikesLight);
        (await driver.Until(() => written.Contains(call))).ShouldBeTrue();
        Find<BarkPanel>(screen).Lines.ShouldBe([call]);
        hero.State.Kit &= ~Kit.HeronFeather;
        Told.Stage.GiveAll(Kit.HeronFeather);
        (await driver.Until(() => written.Contains(new GearWords().Find(Kit.HeronFeather)))).ShouldBeTrue();
        (await driver.Until(() => !Find<BarkPanel>(screen).Lines.Any())).ShouldBeTrue();
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>The town is shown once it is built, the camera flies its first course between two bars, and a button that is held brings the hero back into the hands of the player.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task TheFirstMorningIsShown()
    {
        GameScreen screen = await Enter(StoryBeat.BreadRound);
        VeilPanel veil = Find<VeilPanel>(screen);
        ObjectivePanel objective = Find<ObjectivePanel>(screen);
        (await driver.Until(() => veil.IsReady && veil.Darkness < 0.05f, 90)).ShouldBeTrue();
        screen.World.Story.ShouldNotBeNull().Shot.ShouldNotBe(ShotId.None);
        backstage.Ui.Written.Clear();
        (await driver.Until(() => backstage.Ui.Written.Any(text => text.EndsWith("to skip", StringComparison.Ordinal)))).ShouldBeTrue();
        int length = backstage.Content.Shots[Told.State.Shot].Length;
        int start = Told.State.ShotStart;
        driver.Hold(Key.J);
        (await driver.Until(() => Told.State.Shot == ShotId.None)).ShouldBeTrue();
        driver.Release(Key.J);
        (matchmaker.Game.Server.World.Tick - start).ShouldBeLessThan(length);
        await Read(screen, () => Told.State.Objective != ObjectiveId.None);
        backstage.Ui.Written.Clear();
        string wanted = new StoryWords().Objective(Told.State.Objective);
        (await driver.Until(() => backstage.Ui.Written.Contains(wanted))).ShouldBeTrue();
        objective.Visible.ShouldBeTrue();
        Vector3 from = matchmaker.Game.PlayerOf(screen.Client).State.Position;
        driver.Hold(Key.W);
        (await driver.Until(() => matchmaker.Game.PlayerOf(screen.Client).State.Position.DistanceTo(from) > 1)).ShouldBeTrue();
        driver.Release(Key.W);
        watch.Found.ShouldBeEmpty();
    }

    // Presses the button that goes on with a talk until something is so.
    private async Task Read(GameScreen screen, Func<bool> isEnough, int presses = 40)
    {
        for (int press = 0; press < presses && !isEnough(); press++)
        {
            if (Find<DialogPanel>(screen).Who is not null || Find<DialogPanel>(screen).Line.Length > 0)
            {
                await driver.Click(MouseButton.Left);
            }

            await driver.Wait(0.15);
        }

        isEnough().ShouldBeTrue($"{Find<DialogPanel>(screen).Line}, {Told.State.Objective}");
    }

    private async Task<GameScreen> Enter(StoryBeat beat)
    {
        JourneyRecord journey = shortcut.To(beat, WeaponId.Knife);
        matchmaker.Game = new TestGame(journey);
        watch.Found.Clear();
        backstage.Ui.Written.Clear();
        GameScreen screen = Made.Game(matchmaker.Join(matchmaker.Game.Host, "Ada", backstage.Wardrobe.Starter, journey.Hero));
        shown.Add(screen);
        TestScene.AddChild(screen);
        driver.EachFrame = matchmaker.Game.KeepPace;
        (await driver.Until(() => screen.Client.Status == ClientStatus.Playing && screen.World is { Self: not null, Story: not null }, 60)).ShouldBeTrue();
        return screen;
    }

    private T Find<T>(Node screen)
        where T : Node
        => driver.Below(screen).OfType<T>().Single();
}
#endif
