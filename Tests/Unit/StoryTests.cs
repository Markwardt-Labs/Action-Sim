#if DEBUG
namespace Markwardt.LingeringSky;

/// <summary>The chapter on the host alone, without a picture or a network: heroes that play by themselves finish it, and it holds up when a player does something else than what was asked.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class StoryTests(Node testScene) : TestClass(testScene)
{
    private readonly WeaponId[] tools = [WeaponId.Knife, WeaponId.Pole, WeaponId.Mallet];
    private readonly SkillId[] skills = [SkillId.Roll, SkillId.Riposte, SkillId.SpringUp];
    private readonly Shortcut shortcut = new();
    private readonly int patience = SimTime.Ticks(60 * 8);
    private readonly HitDefinition deathblow = new() { Start = 0, End = 1, Power = 100000, Flags = HitFlags.Finisher };

    /// <summary>A hero alone gets through the two ordinary days, in which nothing can hurt anyone.</summary>
    [Test]
    public void AHeroAloneLivesThroughTheOrdinaryDays()
    {
        World world = Play([WeaponId.Knife], StoryBeat.BreadRound, StoryBeat.Fair, town => town.Players.ShouldAllBe(player => player.State.IsAlive && player.State.Energy == 0));
        Kit finds = Kit.BakersButton | Kit.CorkFloat | Kit.TwineKnot | Kit.Apron | Kit.Oilskin;
        (world.Players[0].State.Kit & finds).ShouldBe(finds);
    }

    /// <summary>Two friends take up a tool each when the sky breaks, fight their way over the Long Walk and lose to the outsiders, as they are meant to.</summary>
    [Test]
    public void TwoFriendsFightThroughTheBreach()
    {
        World world = Play([WeaponId.Pole, WeaponId.Mallet], StoryBeat.Fair, StoryBeat.Halt, town => town.Story!.Folk.Where(folk => town.Ground.IsDeep(folk.State.Position)).Select(folk => folk.State.Who).ShouldNotContain(Townsfolk.Posy, "whoever is led over the walk stays dry"));
        world.Players.Select(player => player.Own).ShouldBe([WeaponId.Pole, WeaponId.Mallet]);
        world.Story!.State.Signs.HasFlag(Signs.Gauges).ShouldBeTrue();
    }

    /// <summary>The sky breaks in the very tick the airship comes through it, with all of its noise, also for whoever cuts the shot short before. However long the story waits until the town is seen, the ship comes only once.</summary>
    [Test]
    public void TheSkyBreaksAsTheShipComesThrough()
    {
        foreach (bool isCut in new[] { false, true })
        {
            TestWorld test = Begin(StoryBeat.Breach, WeaponId.Knife);
            World world = test.World;
            StoryState state = world.Story!.State;
            ShotCourse course = world.Content.Shots[ShotId.SkyBreaks];
            int early = 0;
            int waited = 0;
            test.RunUntil(() => state.Shot == ShotId.SkyBreaks, SimTime.Ticks(40), () => (early, waited) = (early + (IsThrough() ? 1 : 0), waited + (Ship() is null ? 0 : 1))).ShouldBeTrue();
            waited.ShouldBeGreaterThan(course.Reveal, "the ship is there long before the shot begins");
            int start = state.ShotStart;
            Ship().ShouldNotBeNull().State.Since.ShouldBe(start + course.Reveal);
            test.RunUntil(() => state.Signs.HasFlag(Signs.Break), course.Length, () =>
            {
                early += IsThrough() ? 1 : 0;
                world.Players[0].Input = PlayerInput.From(isCut ? InputButtons.Jump : InputButtons.None, default);
            }).ShouldBeTrue();
            early.ShouldBe(0, "nobody sees the ship before the sky breaks");
            Prop ship = Ship().ShouldNotBeNull();
            ship.State.Since.ShouldBe(world.Tick);
            (world.Tick - start).ShouldBeInRange(isCut ? 1 : course.Reveal, isCut ? course.Reveal - 1 : course.Reveal);
            state.Mood.ShouldBe(TownMood.Broken);
            SoundKind[] heard = [.. test.Events.Where(happened => happened.Kind == GameEventKind.Sounded).Select(happened => (SoundKind)happened.Value)];
            heard.Count(sound => sound == SoundKind.SkyBreak).ShouldBe(1);
            heard.Count(sound => sound == SoundKind.Earthquake).ShouldBe(1);
            heard.Count(sound => sound == SoundKind.SkyRam).ShouldBe(isCut ? 0 : course.Blows.Count);
            world.Players[0].Input = default;
            test.RunUntil(() => state.Shot == ShotId.Descent, course.Length).ShouldBeTrue();
            ship.State.Stage.ShouldBe(1);
            state.Track.ShouldBe(MusicTrack.Breach);
            test.Events.Count(happened => happened.Kind == GameEventKind.Sounded && happened.Value == (int)SoundKind.SkyBreak).ShouldBe(1);

            Prop? Ship()
                => world.Story.Props.SingleOrDefault(prop => prop.State.Kind == PropKind.Airship);

            bool IsThrough()
                => Ship() is { State: { Shown: true } shown } && world.Tick >= shown.Since;
        }
    }

    /// <summary>After the sky has broken a full party stands on open ground before three barrels, looking at them, with a tool to take from each. Everybody takes one, whoever was quick can change their mind until the last has chosen, and a tool somebody brought along stays theirs.</summary>
    [Test]
    public void ThreeToolsAreOffered()
    {
        TestWorld test = Begin(StoryBeat.Breach, WeaponId.Knife, Tuning.PartySize);
        World world = test.World;
        StoryDirector story = world.Story.ShouldNotBeNull();
        PropBook book = world.Content.Props;
        Run(test, WeaponId.Bare, () => story.State.Objective == ObjectiveId.TakeTool);
        test.Run(2);
        Prop[] offered = [.. story.Props.Where(prop => book.IsOffered(prop.State))];
        offered.Select(prop => book[prop.State.Kind].Tool).ShouldBe(tools, true);

        foreach (Player player in world.Players)
        {
            string name = player.Id.ToString(CultureInfo.InvariantCulture);
            world.Ground.Holds(player.State.Position + new Vector3(0, 0.9f, 0), Tuning.PlayerRadius).ShouldBeFalse(name);
            Vector3 way = offered.Aggregate(Vector3.Zero, (sum, prop) => sum + (prop.State.Position / offered.Length)) - player.State.Position;
            MathF.Abs(Heading.Wrap(Heading.Of(way) - player.State.Yaw)).ShouldBeLessThan(0.7f, name);
        }

        foreach (Prop prop in offered)
        {
            world.Ground.Holds(prop.State.Position + new Vector3(0, 0.6f, 0), book.BarrelRadius).ShouldBeFalse(prop.State.Kind.ToString());
            BodyInfo barrel = book.BodyOf(prop.Id, prop.State).ShouldNotBeNull();
            barrel.IsSolid.ShouldBeTrue();
            barrel.IsTargetable.ShouldBeFalse("a barrel is not in the way of a blow");
            offered.Count(other => Heading.FlatDistance(other.State.Position, prop.State.Position) < 1.6f).ShouldBe(1);
        }

        Player first = world.Players[0];
        Player guest = world.Players[1];
        Take(first, WeaponId.Knife);
        Take(first, WeaponId.Pole);
        Take(guest, WeaponId.Mallet);
        Take(guest, WeaponId.Pole);
        first.State.Weapon.ShouldBe(WeaponId.Pole, "two may well pick the same");
        story.State.Objective.ShouldBe(ObjectiveId.TakeTool);

        foreach (Player player in world.Players.Skip(2))
        {
            Take(player, WeaponId.Mallet);
        }

        story.State.Objective.ShouldNotBe(ObjectiveId.TakeTool);
        offered.Select(prop => (book[prop.State.Kind].Tool, prop.State.Stage)).ShouldBe(tools.Select(tool => (tool, book.Taken)), true);
        offered.ShouldAllBe(prop => prop.State.Verb == Verb.None && book.BodyOf(prop.Id, prop.State) != null);

        void Take(Player player, WeaponId tool)
        {
            Prop prop = offered.Single(prop => book[prop.State.Kind].Tool == tool);
            test.Place(player, prop.State.Position + new Vector3(1.1f, 0, 0), -MathF.PI * 0.5f);
            test.Run(2);
            player.State.Focus.ShouldBe(prop.Id);
            test.Tap(player, InputButtons.Reaction);
            test.Run(2);
            player.State.Weapon.ShouldBe(tool);
            player.State.Kit.HasFlag(Kit.Knife | Kit.Pole | Kit.Mallet).ShouldBeTrue("whoever picks one takes all three along");
        }
    }

    /// <summary>A friend who joins once the tools are chosen has all three as well, and one of them in hand.</summary>
    [Test]
    public void ALateFriendIsArmed()
    {
        TestWorld test = Begin(StoryBeat.Breach, WeaponId.Pole);
        StoryDirector story = test.World.Story.ShouldNotBeNull();
        Run(test, WeaponId.Pole, () => story.State.Beat == StoryBeat.Breach && story.Mark > 0);
        Player late = test.World.Add("Late", Appearance.Plain, new HeroRecord()).ShouldNotBeNull();
        test.Run(2);
        late.State.Kit.HasFlag(Kit.Knife | Kit.Pole | Kit.Mallet).ShouldBeTrue();
        tools.ShouldContain(late.State.Weapon);
    }

    /// <summary>A friend who still makes their hero holds nobody up, neither at the barrels nor over the memories, and has a tool in hand once they are ready.</summary>
    [Test]
    public void NobodyWaitsForAHeroInTheMaking()
    {
        TestWorld breach = Begin(StoryBeat.Breach, WeaponId.Pole);
        StoryDirector story = breach.World.Story.ShouldNotBeNull();
        Player late = breach.World.Add("Late", Appearance.Plain, new HeroRecord(), true).ShouldNotBeNull();
        story.State.IsDesigning(late.Id).ShouldBeTrue();
        RunAlone(breach, WeaponId.Pole, () => story.Mark > 0);
        late.State.Weapon.ShouldBe(WeaponId.Bare);
        story.Obey(late, RequestKind.Ready, 1);
        late.State.Kit.HasFlag(Kit.Knife | Kit.Pole | Kit.Mallet).ShouldBeTrue();
        tools.ShouldContain(late.State.Weapon);

        TestWorld memories = Begin(StoryBeat.Memories, WeaponId.Pole);
        memories.World.Add("Late", Appearance.Plain, new HeroRecord(), true).ShouldNotBeNull();
        RunAlone(memories, WeaponId.Pole, () => memories.World.Story!.State.Beat == StoryBeat.End);
    }

    /// <summary>A guest who has been farther in their own story is not left with bare hands when the others choose their tools.</summary>
    [Test]
    public void AGuestKeepsTheirToolThroughTheBreach()
    {
        TestWorld test = Begin(StoryBeat.Breach, WeaponId.Pole);
        StoryDirector story = test.World.Story.ShouldNotBeNull();
        Player guest = test.World.Add("Guest", Appearance.Plain, shortcut.To(StoryBeat.Magpie, WeaponId.Mallet).Hero).ShouldNotBeNull();
        guest.State.Weapon.ShouldBe(WeaponId.Bare, "nobody has a tool in hand before the sky breaks");
        RunAlone(test, WeaponId.Pole, () => story.Mark > 0);
        guest.State.Weapon.ShouldBe(WeaponId.Mallet);
    }

    /// <summary>Whoever does not know yet which memory to hold on to is asked once, and then not again until they take one of the things in hand.</summary>
    [Test]
    public void AMemoryCanWait()
    {
        TestWorld test = Begin(StoryBeat.Memories, WeaponId.Pole);
        StoryDirector story = test.World.Story.ShouldNotBeNull();
        Player player = test.World.Players[0];
        Run(test, WeaponId.Pole, IsAsked);

        for (int tick = 0; tick < 300 && IsAsked(); tick++)
        {
            test.Tap(player, InputButtons.Attack);
            story.Obey(player, RequestKind.Choose, 3);
        }

        IsAsked().ShouldBeFalse();
        test.Run(60);
        int free = 0;
        test.RunUntil(() => false, 300, () => free += player.State.Action == PlayerAction.Idle ? 1 : 0);
        free.ShouldBe(300);
        player.State.Skill.ShouldBe(SkillId.None);
        story.State.Beat.ShouldBe(StoryBeat.Memories);
        story.Props.First(prop => prop.State.Kind == PropKind.OarBlade).Use.ShouldNotBeNull()(player);
        IsAsked().ShouldBeTrue();

        bool IsAsked()
            => player.State is { Action: PlayerAction.Talk, Param: (int)TalkId.ChooseMemory };
    }

    /// <summary>The lane up to the mill does not turn back on itself any more once somebody has found out how to get past.</summary>
    [Test]
    public void TheLaneStaysOpen()
    {
        TestWorld test = Begin(StoryBeat.LongRise, WeaponId.Mallet);
        StoryDirector story = test.World.Story.ShouldNotBeNull();
        Player player = test.World.Players[0];
        Fold fold = TestWorld.Content.Places.Plan(SceneId.LongRise)!.Folds.ShouldHaveSingleItem();
        bool isFree = false;
        Run(test, WeaponId.Mallet, () => isFree |= story.Props.All(prop => prop.State.Kind != PropKind.Key) && story.Mark >= 2 && !story.Talks.IsPartyTalking);
        story.State.Beat.ShouldBe(StoryBeat.LongRise);
        test.Place(player, fold.Middle + new Vector3(0, 0.1f, 0));
        test.Run(5);
        player.State.Position.DistanceTo(fold.Middle).ShouldBeLessThan(fold.Radius);
    }

    /// <summary>Three friends run the errands of the changed town, beat the Magpie, leave on the train and learn a skill each.</summary>
    [Test]
    public void ThreeFriendsFinishTheChapter()
    {
        World world = Play(tools, StoryBeat.Halt, StoryBeat.End);
        world.Story!.Errands.ShouldBe(Errands.All);
        world.Players.Select(player => player.State.Skill).ShouldBe(skills);
        world.Players.ShouldAllBe(player => player.State.Energy >= Tuning.MythGift && player.State.Dress == Dress.TravelingCoat);
        Kit things = Kit.Top | Kit.OarBlade | Kit.Doll | Kit.TravelingCoat;
        world.Players.ShouldAllBe(player => (player.State.Kit & things) == things);
    }

    /// <summary>A hero alone beats the Magpie with every tool.</summary>
    [Test]
    public void EveryToolBeatsTheMagpie()
    {
        foreach (WeaponId tool in tools)
        {
            Play([tool], StoryBeat.Magpie, StoryBeat.Departure).Story!.State.Beat.ShouldBe(StoryBeat.Departure, tool.ToString());
        }
    }

    /// <summary>Every part of the story can be begun by itself, which is where a saved journey goes on: the party stands on firm ground, sees the picture and has what it needs.</summary>
    [Test]
    public void EveryPartCanBeBegunByItself()
    {
        foreach (StoryBeat beat in Enum.GetValues<StoryBeat>())
        {
            TestWorld test = Begin(beat, WeaponId.Knife, 3);
            World world = test.World;
            test.Run(SimTime.Ticks(4));
            string name = beat.ToString();
            world.Story!.State.Beat.ShouldBe(beat, name);
            world.Scene.ShouldNotBe(SceneId.Plaza, name);

            foreach (Player player in world.Players)
            {
                player.State.Scene.ShouldBe(world.Scene, name);
                player.State.IsAlive.ShouldBeTrue(name);
                player.WetSince.ShouldBe(0, name);
                world.Ground.IsDeep(player.State.Position).ShouldBeFalse(name);
                (player.State.Weapon != WeaponId.Bare).ShouldBe(beat > StoryBeat.Breach, name);
            }
        }
    }

    /// <summary>Whoever joins in the middle comes in beside the others, with the tool in hand that the moment asks for.</summary>
    [Test]
    public void WhoeverJoinsLateIsBesideTheOthers()
    {
        foreach (StoryBeat beat in new[] { StoryBeat.Parcels, StoryBeat.Tipping, StoryBeat.Crossing, StoryBeat.DryMere, StoryBeat.Magpie, StoryBeat.Memories })
        {
            TestWorld test = Begin(beat, WeaponId.Knife);
            test.Run(SimTime.Ticks(12));
            Player late = test.World.Add("Late", Appearance.Plain, new HeroRecord())!;
            late.State.Position.DistanceTo(test.World.Players[0].State.Position).ShouldBeLessThan(5, beat.ToString());
            late.State.Scene.ShouldBe(test.World.Scene);
            test.Run(30);
            late.WetSince.ShouldBe(0, beat.ToString());
            late.State.Weapon.ShouldBe(beat > StoryBeat.Breach ? WeaponId.Knife : WeaponId.Bare, beat.ToString());
        }
    }

    /// <summary>Whoever joins a friend who stands at the edge of the water, or one who has fallen, is set down where there is ground.</summary>
    [Test]
    public void WhoeverJoinsIsOnFirmGround()
    {
        TestWorld test = Begin(StoryBeat.Reeds, WeaponId.Knife);
        test.Run(SimTime.Ticks(4));
        World world = test.World;
        Player host = world.Players[0];
        int edges = 0;

        for (int step = 0; step < 720; step++)
        {
            Vector3 place = world.Ground.Settle(host.Dry + (Heading.Forward(step * 0.7f) * (step * 0.05f)) + new Vector3(0, 2, 0));
            float yaw = step * 1.3f;

            if (world.Ground.IsDeep(place) || !world.Ground.IsDeep(world.Ground.Settle(place + (Heading.Right(yaw) * 0.9f) + new Vector3(0, 0.6f, 0))))
            {
                continue;
            }

            edges++;
            Rescue rescue = world.Story!.Rescue;
            rescue.Put(host, place, yaw);
            Player late = world.Add("Late", Appearance.Plain, new HeroRecord()).ShouldNotBeNull();
            world.Ground.IsDeep(late.State.Position).ShouldBeFalse($"beside {place}");
            late.State.Position.DistanceTo(place).ShouldBeLessThan(1);
            world.Remove(late.Id);

            if (edges == 12)
            {
                break;
            }
        }

        edges.ShouldBe(12);

        // The place one arrives at may lie outside of the fight in which everybody has fallen.
        TestWorld lost = Begin(StoryBeat.LongRise, WeaponId.Knife);
        lost.Run(SimTime.Ticks(4));
        Player fallen = lost.World.Players[0];
        lost.World.Story!.Rescue.Put(fallen, lost.World.Story.Stage.Plan.Spots["mill"], 0);
        Fell(lost, fallen);
        Player friend = lost.World.Add("Friend", Appearance.Plain, new HeroRecord()).ShouldNotBeNull();
        friend.State.Position.DistanceTo(fallen.State.Position).ShouldBeLessThan(1.5f);
    }

    /// <summary>A party that has fallen finds itself where the fight began, whole again.</summary>
    [Test]
    public void AFallenPartyBeginsTheFightAgain()
    {
        TestWorld test = Begin(StoryBeat.Magpie, WeaponId.Knife, 2);
        World world = test.World;
        Enemy? Boss()
            => world.Enemies.FirstOrDefault(enemy => enemy.State.Kind == EnemyKind.Magpie);

        Run(test, WeaponId.Knife, () => world.Story!.State.Boss != 0 && Boss() is { State.Action: not EnemyAction.Spawn });
        Boss().ShouldNotBeNull().State.Health = 300;
        Fell(test, world.Players[0]);
        test.Run(30);
        world.Players[0].State.IsAlive.ShouldBeFalse();
        world.Story!.State.Beat.ShouldBe(StoryBeat.Magpie);
        Fell(test, world.Players[1]);
        test.Run(SimTime.Ticks(5));
        world.Players.ShouldAllBe(player => player.State.IsAlive && player.State.Health == player.State.MaxHealth);
        Boss().ShouldNotBeNull().State.Health.ShouldBeGreaterThan(1000);
        world.Story.State.Boss.ShouldBe(Boss()!.Id);
    }

    /// <summary>A fallen hero is raised by a friend who stays beside them, not by one who only runs past, and comes round alone once nothing is left to fight.</summary>
    [Test]
    public void AFriendRaisesTheFallen()
    {
        TestWorld test = Begin(StoryBeat.Halt, WeaponId.Knife, 2);
        World world = test.World;
        Run(test, WeaponId.Knife, () => world.Players.All(player => player.State.Action == PlayerAction.Idle) && world.Story!.State.Objective == ObjectiveId.ThreeErrands);
        (Player ada, Player bob) = (world.Players[0], world.Players[1]);
        Enemy watcher = world.SpawnEnemy(EnemyKind.Dummy, ada.State.Position + new Vector3(0, 0, 30));
        test.Place(bob, ada.State.Position + new Vector3(1.2f, 0, 0));
        Fell(test, ada);
        test.Run(Tuning.RaiseTicks / 2);
        ada.State.Param.ShouldBeGreaterThan(10);
        Vector3 beside = bob.State.Position;
        test.Place(bob, beside + new Vector3(6, 0, 0));
        world.SpawnEnemy(EnemyKind.Mote, ada.State.Position + new Vector3(0, 0, 60));
        test.Run(Tuning.RaiseTicks / 2);
        ada.State.IsAlive.ShouldBeFalse();
        ada.State.Param.ShouldBe(0);
        test.Place(bob, beside);
        test.Run(Tuning.RaiseTicks + 5);
        ada.State.IsAlive.ShouldBeTrue();
        ada.State.Health.ShouldBeInRange((ada.State.MaxHealth / 2) - 1, (ada.State.MaxHealth / 2) + 1);

        foreach (Enemy enemy in world.Enemies.ToArray())
        {
            world.Remove(enemy);
        }

        test.Run(60);
        test.Place(bob, beside + new Vector3(9, 0, 0));
        Fell(test, ada);
        test.Run(Tuning.RaiseTicks + 20);
        ada.State.IsAlive.ShouldBeFalse();
        test.Run(Tuning.RaiseTicks * 3);
        ada.State.IsAlive.ShouldBeTrue();
        watcher.Definition.IsFoe.ShouldBeFalse();
    }

    /// <summary>A fight that is fenced in fetches whoever was still farther back, instead of holding them at the edge of nothing.</summary>
    [Test]
    public void AFightFetchesWhoeverIsBehind()
    {
        TestWorld test = Begin(StoryBeat.LongRise, WeaponId.Knife, 2);
        World world = test.World;
        test.Run(60);
        Player ahead = world.Players[0];
        Player behind = world.Players[1];
        Fence fence = world.Story!.Stage.Plan.Fences[0];
        test.Place(ahead, world.Ground.Settle(new Vector3(fence.Middle.X, 40, fence.Middle.Y)));
        behind.State.Position.DistanceTo(ahead.State.Position).ShouldBeGreaterThan(8);
        world.Story.Stage.Enclose(fence.Name);
        behind.State.Position.DistanceTo(ahead.State.Position).ShouldBeLessThan(1);
        test.Run(120);
        behind.WetSince.ShouldBe(0);
        world.Ground.IsDeep(behind.State.Position).ShouldBeFalse();
        world.Players.ShouldAllBe(player => player.State.Fence == world.Fence);
    }

    /// <summary>Whoever falls into the water is back on the boards a moment later and has lost nothing by it.</summary>
    [Test]
    public void WhoeverFallsInClimbsOut()
    {
        TestWorld test = Begin(StoryBeat.Parcels, WeaponId.Knife);
        test.Run(120);
        Player player = test.World.Players[0];
        Vector3 dry = player.Dry;
        test.Place(player, new Vector3(20, 0, 90));
        test.Run(40);
        test.Events.ShouldContain(happening => happening.Kind == GameEventKind.Splashed && happening.Target == player.Id);
        test.Run(90);
        player.State.Position.DistanceTo(dry).ShouldBeLessThan(1.5f);
        player.State.Health.ShouldBe(player.State.MaxHealth);
    }

    /// <summary>A hero who is struck down in the water is brought ashore, but stays down until somebody helps or the fight is over.</summary>
    [Test]
    public void TheFallenAreBroughtAshore()
    {
        TestWorld test = Begin(StoryBeat.Crossing, WeaponId.Knife, 2);
        test.Run(120);
        test.World.SpawnEnemy(EnemyKind.Mote, test.World.Players[1].State.Position + new Vector3(12, 0, 0)).SafeUntil = int.MaxValue;
        Player player = test.World.Players[0];
        Vector3 dry = player.Dry;
        test.Place(player, new Vector3(20, 0, 90));
        test.RunUntil(() => player.WetSince != 0, 60).ShouldBeTrue();
        Fell(test, player);
        test.Run(60);
        player.WetSince.ShouldBe(0);
        player.State.Position.DistanceTo(dry).ShouldBeLessThan(1.5f);
        player.State.IsAlive.ShouldBeFalse();
    }

    /// <summary>Tools, charms and clothes change only to what a hero has, and tools and charms only while nothing is fought.</summary>
    [Test]
    public void OnlyWhatAHeroHasIsWorn()
    {
        TestWorld test = Begin(StoryBeat.Halt, WeaponId.Knife);
        World world = test.World;
        StoryDirector story = world.Story!;
        Player player = world.Players[0];
        Run(test, WeaponId.Knife, () => story.State.Objective == ObjectiveId.ThreeErrands && player.State.Action == PlayerAction.Idle);
        story.Obey(player, RequestKind.Hold, (int)WeaponId.Pole);
        player.State.Weapon.ShouldBe(WeaponId.Pole);
        story.Obey(player, RequestKind.Hold, (int)WeaponId.Blade);
        story.Obey(player, RequestKind.Hold, 99);
        story.Obey(player, RequestKind.Hold, -4);
        player.State.Weapon.ShouldBe(WeaponId.Pole);

        player.State.FirstCharm.ShouldBe(CharmId.BakersButton);
        int hearty = player.State.MaxHealth;
        story.Obey(player, RequestKind.Wear, (int)CharmId.BakersButton);
        player.State.Wears(CharmId.BakersButton).ShouldBeFalse();
        player.State.MaxHealth.ShouldBeLessThan(hearty);
        player.State.Health.ShouldBeLessThanOrEqualTo(player.State.MaxHealth);
        story.Obey(player, RequestKind.Wear, (int)CharmId.GlassChip);
        player.State.Wears(CharmId.GlassChip).ShouldBeFalse();
        story.Obey(player, RequestKind.Dress, (int)Dress.TravelingCoat);
        player.State.Dress.ShouldNotBe(Dress.TravelingCoat);
        story.Obey(player, RequestKind.Dress, (int)Dress.Oilskin);
        player.State.Dress.ShouldBe(Dress.Oilskin);

        world.SpawnEnemy(EnemyKind.Mote, player.State.Position + new Vector3(0, 0, 9));
        story.CanChangeGear.ShouldBeFalse();
        story.Obey(player, RequestKind.Hold, (int)WeaponId.Mallet);
        story.Obey(player, RequestKind.Wear, (int)CharmId.BakersButton);
        player.State.Weapon.ShouldBe(WeaponId.Pole);
        player.State.Wears(CharmId.BakersButton).ShouldBeFalse();
    }

    /// <summary>Whoever slips out of the world where nothing lies below is brought back as well.</summary>
    [Test]
    public void NobodyFallsForever()
    {
        TestWorld test = Begin(StoryBeat.Memories, WeaponId.Knife);
        test.Run(60);
        Player player = test.World.Players[0];
        test.World.Ground.Sink.ShouldBeNull();
        Vector3 inside = player.State.Position;
        test.Place(player, inside with { Y = -30 });
        test.Run(120);
        player.State.Position.DistanceTo(inside).ShouldBeLessThan(1);
    }

    /// <summary>However hard they are struck, monsters do not fall off the walkway for good, or a fight could not be ended.</summary>
    [Test]
    public void MonstersStayOnTheWalkway()
    {
        TestWorld test = Begin(StoryBeat.Magpie, WeaponId.Knife);
        World world = test.World;
        Run(test, WeaponId.Knife, () => world.Story!.State.Boss != 0);
        Player player = world.Players[0];
        Enemy magpie = world.Enemies[0];
        Random random = new(4);
        int sunk = 0;

        for (int blow = 0; blow < 240; blow++)
        {
            float angle = random.NextSingle() * MathF.Tau;
            HitDefinition hit = deathblow with { Power = 0, Push = 14, Lift = blow % 3 == 0 ? 7 : 0 };
            magpie.State.Health = magpie.State.MaxHealth;
            player.State.SafeUntil = world.Tick + 100;
            world.Combat.StrikeEnemy(magpie, hit, 0, player, magpie.State.Position + new Vector3(MathF.Sin(angle), 0, MathF.Cos(angle)), magpie.Center);
            test.Run(12);
            sunk += world.Ground.IsDeep(magpie.State.Position) ? 1 : 0;
        }

        sunk.ShouldBe(0);
    }

    /// <summary>A monster that has ended up where nobody can get at it, as far down in the water as it may be, comes back into the fight.</summary>
    [Test]
    public void ALostMonsterComesBack()
    {
        TestWorld test = Begin(StoryBeat.Magpie, WeaponId.Knife);
        World world = test.World;
        Run(test, WeaponId.Knife, () => world.Story!.State.Boss != 0);
        Enemy magpie = world.Enemies.Single(enemy => enemy.Definition.Kind == EnemyKind.Magpie);
        Fence fence = world.Story!.Stage.Plan.Fences[world.Fence - 1];
        Vector3 below = new(fence.Middle.X, -2.5f, fence.Middle.Y + 8);
        world.Ground.IsDeep(below).ShouldBeTrue();
        magpie.State.Position = below;
        world.Players[0].State.SafeUntil = int.MaxValue;
        test.RunUntil(() => !world.Ground.IsDeep(magpie.State.Position), SimTime.Ticks(8)).ShouldBeTrue($"{magpie.State.Position}");
        magpie.State.Position.Y.ShouldBeGreaterThan(0);
    }

    /// <summary>Posy speaks of the end of the rails only once the mist has opened over it and the train is still on them, and the world is left only after the wheels have run on nothing and begun to spark. Whoever cuts a shot short finds the train where the next one begins.</summary>
    [Test]
    public void TheRailsEndInSight()
    {
        foreach (bool isCut in new[] { false, true })
        {
            TestWorld test = Begin(StoryBeat.Departure, WeaponId.Knife);
            World world = test.World;
            StoryState story = world.Story!.State;
            Player player = world.Players[0];
            TrainRun run = TestWorld.Content.Places.Departure;
            Run(test, WeaponId.Knife, () => story.Shot == ShotId.Leaving);
            Clearing clearing = new(world.Story.Stage.Plan.Rails);
            clearing.At(story, world.Tick).W.ShouldBe(0);

            if (isCut)
            {
                test.Hold(player, 43, InputButtons.Attack);
            }

            test.RunUntil(() => IsSpeaking(), SimTime.Ticks(30)).ShouldBeTrue();
            story.Shot.ShouldBe(ShotId.RailsEnd);
            clearing.At(story, world.Tick).W.ShouldBe(1);
            Gone().ShouldBeInRange(run.RailTime * 0.6f, run.RailTime - 4);
            world.Story.Find(Townsfolk.Posy).ShouldNotBeNull().State.IsAboard.ShouldBeTrue();

            if (isCut)
            {
                test.Hold(player, 43, InputButtons.Attack);
            }

            test.RunUntil(() => story.Shot == ShotId.ThinAir, SimTime.Ticks(12)).ShouldBeTrue();
            IsSpeaking().ShouldBeFalse();
            Gone().ShouldBeInRange(run.RailTime - 1.5f, run.RailTime);
            test.RunUntil(() => story.Mood == TownMood.Void, SimTime.Ticks(12)).ShouldBeTrue();
            Gone().ShouldBeGreaterThan(run.SparkTime + 1);

            bool IsSpeaking()
                => player.State is { Action: PlayerAction.Talk, Param: (int)TalkId.RailsEnd };

            float Gone()
                => (world.Tick - world.Story.Props.Single(prop => prop.State.Kind == PropKind.Engine).State.Since) * SimTime.Delta;
        }
    }

    /// <summary>The Magpie comes down onto the walk while the camera watches, and the fight begins with it already standing there.</summary>
    [Test]
    public void TheMagpieArrivesInItsShot()
    {
        TestWorld test = Begin(StoryBeat.Magpie, WeaponId.Knife);
        World world = test.World;
        StoryState story = world.Story!.State;
        Run(test, WeaponId.Knife, () => story.Shot == ShotId.MagpieComes);
        world.Enemies.ShouldBeEmpty();
        test.Run(TestWorld.Content.Shots[ShotId.MagpieComes].Length - 40);
        story.Shot.ShouldBe(ShotId.MagpieComes);
        Enemy magpie = world.Enemies.Single();
        magpie.State.Action.ShouldBe(EnemyAction.Spawn);
        test.RunUntil(() => story.Boss != 0, SimTime.Ticks(10)).ShouldBeTrue();
        story.Boss.ShouldBe(magpie.Id);
        world.Fence.ShouldBeGreaterThan(0);
        world.Enemies.Count.ShouldBe(1);
    }

    /// <summary>A shot nobody speaks in is cut short by whoever keeps a button pressed, and not by one who only taps it.</summary>
    [Test]
    public void AShotIsCutShort()
    {
        TestWorld test = Begin(StoryBeat.Magpie, WeaponId.Knife, 2);
        StoryState story = test.World.Story!.State;
        Run(test, WeaponId.Knife, () => story.Shot == ShotId.MagpieComes);
        test.Hold(test.World.Players[1], 12, InputButtons.Attack);
        test.Run(60);
        story.Shot.ShouldBe(ShotId.MagpieComes);
        test.Hold(test.World.Players[1], 60, InputButtons.Attack);
        story.Shot.ShouldBe(ShotId.None);
        test.RunUntil(() => story.Boss != 0, SimTime.Ticks(8)).ShouldBeTrue();
        test.World.Enemies.Single().Definition.Kind.ShouldBe(EnemyKind.Magpie);
    }

    /// <summary>Everything that is to be cut or struck loose shows how far it has come, and is gone from the hands of the story once it is through.</summary>
    [Test]
    public void ReedsFallWhereTheyAreCut()
    {
        TestWorld test = Begin(StoryBeat.Reeds, WeaponId.Knife);
        World world = test.World;
        Run(test, WeaponId.Knife, () => world.Story!.State.Count > 0);
        world.Story!.Props.Count(prop => prop.State.Kind == PropKind.Reeds && prop.State.Stage > 0).ShouldBeGreaterThan(0);
    }

    /// <summary>What a monster leaves in the story heals, and nothing is left of what only the matches know: magic, surge and what the fallen drop.</summary>
    [Test]
    public void MonstersLeaveOnlyWhatHeals()
    {
        TestWorld test = Begin(StoryBeat.Halt, WeaponId.Knife, 2);
        World world = test.World;
        Run(test, WeaponId.Knife, () => world.Story!.State.Objective == ObjectiveId.ThreeErrands);
        Player hero = world.Players[0];
        hero.State.Health = 20;
        Fell(test, world.Players[1]);
        world.Orbs.ShouldBeEmpty();
        Enemy mote = test.Spawn(EnemyKind.Mote, hero.State.Position + new Vector3(0, 0, 2));
        world.Combat.StrikeEnemy(mote, deathblow, deathblow.Power, hero, hero.State.Position, mote.Center);
        world.Orbs.ShouldNotBeEmpty();
        world.Orbs.ShouldAllBe(orb => orb.State.Kind == OrbKind.Health);
        hero.State.SafeUntil = int.MaxValue;
        test.RunUntil(() => hero.State.Health > 20, SimTime.Ticks(5)).ShouldBeTrue();
    }

    // Begins the story somewhere with some heroes who have what they would have by then.
    private TestWorld Begin(StoryBeat beat, WeaponId tool, int party = 1)
    {
        TestWorld test = new(true, 7, shortcut.To(beat, tool));

        for (int index = 0; index < party; index++)
        {
            test.World.Add($"Hero {index}", Appearance.Plain, shortcut.To(beat, tool).Hero).ShouldNotBeNull();
        }

        return test;
    }

    // Lets the heroes play until something is so.
    private void Run(TestWorld test, WeaponId tool, Func<bool> isEnough)
    {
        List<(Player Player, StoryPilot Pilot)> heroes = [.. test.World.Players.Select((player, index) => (player, Pilot(test.World, player, tool, skills[index])))];
        int until = test.World.Tick + patience;

        while (!isEnough())
        {
            Step(test, heroes);
            test.World.Tick.ShouldBeLessThan(until, "It never came to that.");
        }

        foreach ((Player player, _) in heroes)
        {
            player.Input = default;
        }
    }

    // Lets only the first of the heroes play until something is so.
    private void RunAlone(TestWorld test, WeaponId tool, Func<bool> isEnough)
    {
        List<(Player Player, StoryPilot Pilot)> host = [(test.World.Players[0], Pilot(test.World, test.World.Players[0], tool, skills[0]))];
        int until = test.World.Tick + patience;

        while (!isEnough())
        {
            Step(test, host);
            test.World.Tick.ShouldBeLessThan(until, "It never came to that.");
        }
    }

    private World Play(IReadOnlyList<WeaponId> party, StoryBeat from, StoryBeat until, Action<World>? check = null)
    {
        TestWorld test = new(true, 7, shortcut.To(from, party[0]));
        World world = test.World;
        List<(Player Player, StoryPilot Pilot)> heroes = [];

        for (int index = 0; index < party.Count; index++)
        {
            Player player = world.Add($"Hero {index}", Appearance.Plain, shortcut.To(from, party[index]).Hero).ShouldNotBeNull();
            heroes.Add((player, Pilot(world, player, party[index], skills[index])));
        }

        StoryState story = world.Story.ShouldNotBeNull().State;
        StoryBeat beat = from;
        int since = 0;

        while (story.Beat < until)
        {
            (beat, since) = story.Beat == beat ? (beat, since) : (story.Beat, world.Tick);
            Step(test, heroes);

            check?.Invoke(world);

            (world.Tick - since).ShouldBeLessThan(patience, $"Stuck in {story.Beat} for {story.Objective}: {string.Join(", ", heroes.Select(hero => $"{hero.Pilot.Aim} at {hero.Player.State.Position}"))}, against {string.Join(", ", world.Enemies.Select(enemy => $"{enemy.Definition.Kind} {enemy.State.Action} at {enemy.State.Position}"))}");
        }

        return world;
    }

    private StoryPilot Pilot(World world, Player player, WeaponId tool, SkillId skill)
        => new(TestWorld.Content, (kind, value) => world.Story!.Obey(player, kind, value)) { Tool = tool, Skill = skill };

    private void Step(TestWorld test, List<(Player Player, StoryPilot Pilot)> heroes)
    {
        foreach ((Player player, StoryPilot pilot) in heroes)
        {
            player.Input = pilot.Decide(See(test.World, player));
        }

        test.Run();
        test.Events.Clear();
        Sort(test.World);
    }

    // At no moment does anything lie twice in one place, and there is one music box: on its shelf until somebody has it in their arms.
    private void Sort(World world)
    {
        StoryDirector story = world.Story!;
        PropState[] things = [.. story.Props.Select(prop => prop.State).Where(thing => thing.Kind != PropKind.None)];

        for (int index = 0; index < things.Length; index++)
        {
            things.Skip(index + 1).Any(other => other.Kind == things[index].Kind && other.Position.DistanceTo(things[index].Position) < 0.1f).ShouldBeFalse($"{things[index].Kind} lies twice at {things[index].Position} in {story.State.Beat}");
        }

        int boxes = things.Count(thing => thing.Kind == PropKind.MusicBox) + story.Folk.Count(folk => folk.State.Holds == PropKind.MusicBox);
        bool isAtHome = world.Scene == SceneId.Town && story.State.Beat < StoryBeat.Crossing;
        boxes.ShouldBeInRange(isAtHome ? 1 : 0, 1, $"There are {boxes} music boxes in {story.State.Beat}.");
    }

    private void Fell(TestWorld test, Player player)
    {
        player.State.SafeUntil = 0;
        Enemy striker = test.World.SpawnEnemy(EnemyKind.Mote, player.State.Position + new Vector3(0, 0, 1));
        test.World.Combat.StrikePlayer(player, deathblow, deathblow.Power, striker.Id, striker.State.Position, player.State.Center);
        test.World.Remove(striker);
        player.State.IsAlive.ShouldBeFalse();
    }

    private StorySight See(World world, Player player)
        => new(player.State, world.Story!.State, world.Story.Folk.ToDictionary(folk => folk.Id, folk => folk.State), world.Story.Props.ToDictionary(prop => prop.Id, prop => prop.State), world.Enemies.ToDictionary(enemy => enemy.Id, enemy => enemy.State), [.. world.Players.Where(friend => friend != player).Select(friend => friend.State)], world.Tick);
}
#endif
