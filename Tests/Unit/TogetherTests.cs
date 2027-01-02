#if DEBUG
namespace Markwardt.LingeringSky;

/// <summary>The story told over a network: every client is shown the same town, foresees its own steps in it, and is only obeyed where it may ask for something.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class TogetherTests(Node testScene) : TestClass(testScene)
{
    private readonly IGameContent content = TestWorld.Content;
    private readonly Shortcut shortcut = new();

    /// <summary>Whoever joins a story is shown where it stands, who and what is there, and brings along what their own hero has.</summary>
    [Test]
    public void WhoeverJoinsIsShownTheStory()
    {
        JourneyRecord journey = shortcut.To(StoryBeat.Halt, WeaponId.Pole);
        TestGame game = new(journey);
        GameClient ada = game.Join("Ada", new ScriptedInput(_ => default), journey.Hero);
        GameClient bob = game.Join("Bob", new ScriptedInput(_ => default), new HeroRecord { Kit = Kit.HeronFeather, FirstCharm = CharmId.HeronFeather, Bread = 7 });
        game.Run(200);

        foreach (GameClient client in new[] { ada, bob })
        {
            client.Status.ShouldBe(ClientStatus.Playing);
            WorldFrame frame = client.Frames.Latest;
            StoryState told = StateCodec<StoryState>.Read(frame.Entities[World.StoryId].Values);
            told.Beat.ShouldBe(StoryBeat.Halt);
            told.Scene.ShouldBe(SceneId.Town);
            told.Signs.HasFlag(Signs.Gauges).ShouldBeTrue();
            frame.Entities.Values.Count(record => record.Type == EntityType.Folk).ShouldBe(game.Server.World.Story!.Folk.Count);
            frame.Entities.Values.Count(record => record.Type == EntityType.Prop).ShouldBe(game.Server.World.Story.Props.Count);
        }

        PlayerState own = bob.Prediction.ShouldNotBeNull().State;
        own.Bread.ShouldBe(7);
        own.Wears(CharmId.HeronFeather).ShouldBeTrue();
        own.Kit.Holds(WeaponId.Mallet).ShouldBeTrue("who comes late is given the tools the others have by now");
        StateCodec<PlayerState>.Read(ada.Frames.Latest.Entities[ada.PlayerId].Values).Weapon.ShouldBe(WeaponId.Pole);
    }

    /// <summary>A client plays the first morning by what it is told alone, over a poor connection, and foresees its own steps through the town while it does.</summary>
    [Test]
    public void AMorningIsPlayedOverAPoorConnection()
    {
        TestGame game = new(new JourneyRecord());
        game.Network.Delay = 0.05;
        game.Network.Jitter = 0.02;
        game.Network.Loss = 0.02;
        StoryInput input = new(content, WeaponId.Knife, SkillId.Roll);
        GameClient client = game.Join("Ada", input, new HeroRecord());
        input.Client = client;
        StoryState story = game.Server.World.Story.ShouldNotBeNull().State;
        game.RunUntil(() => story.Beat > StoryBeat.BreadRound, SimTime.Ticks(400)).ShouldBeTrue($"{input.Aim}, {story.Objective} {story.Count}");
        client.Status.ShouldBe(ClientStatus.Playing);
        ClientPrediction foreseen = client.Prediction.ShouldNotBeNull();
        foreseen.Corrections.ShouldBeLessThan(foreseen.Tick / 20);
        game.PlayerOf(client).State.Bread.ShouldBeGreaterThan(0);
    }

    /// <summary>A new place stays dark from its very first tick until everybody has said that they see it, and nobody can keep the others waiting for ever.</summary>
    [Test]
    public void TheStoryWaitsUntilAllCanSee()
    {
        TestGame game = new(shortcut.To(StoryBeat.Memories, WeaponId.Knife));
        StoryState story = game.Server.World.Story.ShouldNotBeNull().State;
        GameClient ada = game.Join("Ada", new ScriptedInput(_ => default), new HeroRecord());
        GameClient bob = game.Join("Bob", new ScriptedInput(_ => default), new HeroRecord());
        game.RunUntil(() => ada.Status == ClientStatus.Playing && bob.Status == ClientStatus.Playing).ShouldBeTrue();
        ada.Ask(RequestKind.See, 0);
        bob.Ask(RequestKind.See, 0);

        for (int time = 0; time < 300; time++)
        {
            game.Run(1);
            story.Darkness(game.Server.World.Tick, 34).ShouldBe(1);
            game.Server.World.Players.ShouldAllBe(player => player.State.Action == PlayerAction.Talk);
        }

        ada.Ask(RequestKind.See, 1);
        game.Run(120);
        story.Darkness(game.Server.World.Tick, 34).ShouldBe(1);
        bob.Ask(RequestKind.See, 1);
        game.RunUntil(() => story.Darkness(game.Server.World.Tick, 34) == 0, 240).ShouldBeTrue();

        TestGame stubborn = new(shortcut.To(StoryBeat.Memories, WeaponId.Knife));
        GameClient cleo = stubborn.Join("Cleo", new ScriptedInput(_ => default), new HeroRecord());
        stubborn.RunUntil(() => cleo.Status == ClientStatus.Playing).ShouldBeTrue();
        cleo.Ask(RequestKind.See, 0);
        StoryState other = stubborn.Server.World.Story.ShouldNotBeNull().State;
        stubborn.RunUntil(() => other.Darkness(stubborn.Server.World.Tick, 34) == 0, SimTime.Ticks(45)).ShouldBeTrue();
    }

    /// <summary>What a client asks for is done once, in its order, and only when it may be.</summary>
    [Test]
    public void RequestsAreObeyedOnce()
    {
        JourneyRecord journey = shortcut.To(StoryBeat.Halt, WeaponId.Knife);
        TestGame game = new(journey);
        game.Network.Loss = 0.3;
        StoryInput input = new(content, WeaponId.Knife, SkillId.Roll);
        GameClient client = game.Join("Ada", input, journey.Hero);
        input.Client = client;
        StoryDirector story = game.Server.World.Story.ShouldNotBeNull();
        game.RunUntil(() => client.Status == ClientStatus.Playing && story.State.Objective == ObjectiveId.ThreeErrands && game.PlayerOf(client).State.Action == PlayerAction.Idle, SimTime.Ticks(200)).ShouldBeTrue();
        input.Client = null;
        PlayerState state = game.PlayerOf(client).State;
        state.Wears(CharmId.BakersButton).ShouldBeTrue();
        client.Ask(RequestKind.Hold, (int)WeaponId.Mallet);
        client.Ask(RequestKind.Wear, (int)CharmId.BakersButton);
        client.Ask(RequestKind.Hold, 4000);
        client.Ask((RequestKind)77, 1);
        game.Run(240);
        state.Weapon.ShouldBe(WeaponId.Mallet);
        state.Wears(CharmId.BakersButton).ShouldBeFalse("asked once, although it may have been sent more than once");
        client.Prediction.ShouldNotBeNull().State.Weapon.ShouldBe(WeaponId.Mallet);
    }

    /// <summary>A match knows no story: a hero brings the tools and skills it has learned there, but neither its charms nor the health they give, and what the story alone asks for is passed over.</summary>
    [Test]
    public void AMatchKnowsNoStory()
    {
        TestGame game = new();
        HeroRecord hero = shortcut.To(StoryBeat.Magpie, WeaponId.Pole).Hero;
        GameClient client = game.Join("Ada", new ScriptedInput(_ => default), hero);
        game.Run(120);
        PlayerState state = game.PlayerOf(client).State;
        state.Weapon.ShouldBe(WeaponId.Pole);
        state.Kit.ShouldBe(hero.Kit);
        client.Ask(RequestKind.Wear, (int)CharmId.BakersButton);
        client.Ask(RequestKind.Choose, 1);
        client.Ask(RequestKind.Hold, (int)WeaponId.Blade);
        game.Run(60);
        state.Weapon.ShouldBe(WeaponId.Blade);
        state.Charms.ShouldBe(0);
        state.MaxHealth.ShouldBe(Tuning.MaxHealth);
        client.Frames.Latest.Entities.ContainsKey(World.StoryId).ShouldBeFalse();
    }

    /// <summary>A story that is looked for on the network says which part it stands at, and a match says none.</summary>
    [Test]
    public void AStoryIsFoundAsOne()
    {
        foreach ((JourneyRecord? journey, StoryBeat? told) in new (JourneyRecord?, StoryBeat?)[] { (shortcut.To(StoryBeat.Tipping, WeaponId.Knife), StoryBeat.Tipping), (new JourneyRecord(), StoryBeat.BreadRound), (null, null) })
        {
            TestGame game = new(journey);
            game.Join("Ada");
            game.Run(60);
            using LanBrowser browser = new(game.Network.Open(), [game.Host.Port], [IPAddress.Loopback]);

            for (int tick = 0; tick < 200 && browser.Games.Count == 0; tick++)
            {
                browser.Update(SimTime.Delta);
                game.Run(1);
            }

            browser.Games.Single().Beat.ShouldBe(told);
        }
    }

    /// <summary>A story takes three heroes, and a fourth is told that there is no room.</summary>
    [Test]
    public void AStoryIsForThree()
    {
        TestGame game = new(new JourneyRecord());
        GameClient[] heroes = [.. Enumerable.Range(0, 3).Select(index => game.Join($"Hero {index}"))];
        game.Run(90);
        heroes.ShouldAllBe(hero => hero.Status == ClientStatus.Playing);
        GameClient fourth = game.Join("Fourth");
        game.Run(120);
        fourth.Status.ShouldBe(ClientStatus.Closed);
        fourth.CloseReason.ShouldNotBeNullOrEmpty();
        game.Server.World.Players.Count.ShouldBe(3);
    }
}
#endif
