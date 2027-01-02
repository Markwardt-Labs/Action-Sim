#if DEBUG
namespace Markwardt.LingeringSky;

/// <summary>A party that makes its heroes before the story begins, over a network that only exists in memory: who comes meanwhile, who is ready, and who comes too late.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class GatheringTests(Node testScene) : TestClass(testScene)
{
    private readonly Wardrobe wardrobe = new();

    /// <summary>The story waits for everyone who has come, shows each of them what the others look like, and begins once all have locked in.</summary>
    [Test]
    public void TheStoryBeginsOnceAllAreReady()
    {
        TestGame game = new(new JourneyRecord(), gathers: true);
        game.Network.Loss = 0.2;
        StoryState story = game.Server.World.Story.ShouldNotBeNull().State;
        GameClient ada = game.Join("Ada");
        game.RunUntil(() => ada.Status == ClientStatus.Playing).ShouldBeTrue();
        game.Run(300);
        story.IsGathering.ShouldBeTrue();
        story.Scene.ShouldBe(SceneId.Plaza);
        game.Server.World.Story.Folk.ShouldBeEmpty();

        GameClient bob = game.Join("Bob");
        game.RunUntil(() => bob.Status == ClientStatus.Playing).ShouldBeTrue();
        Appearance chosen = wardrobe.Shuffle(new Random(9));
        ada.Dress(wardrobe.Starter);
        ada.Dress(chosen);
        game.RunUntil(() => bob.Roster.GetValueOrDefault(ada.PlayerId).Look == chosen).ShouldBeTrue();
        Told(bob).IsDesigning(ada.PlayerId).ShouldBeTrue();

        ada.Ask(RequestKind.Ready, 1);
        game.Run(SimTime.Ticks(8));
        story.IsGathering.ShouldBeTrue("Bob is not ready");
        Told(bob).IsDesigning(ada.PlayerId).ShouldBeFalse();
        Told(bob).IsDesigning(bob.PlayerId).ShouldBeTrue();

        // What is locked in stays as it is until the player goes over it again.
        ada.Dress(wardrobe.Starter);
        game.Run(60);
        game.PlayerOf(ada).Look.ShouldBe(chosen);

        bob.Ask(RequestKind.Ready, 1);
        game.RunUntil(() => story.GatheredAt != 0).ShouldBeTrue();
        ada.Ask(RequestKind.Ready, 0);
        game.Run(SimTime.Ticks(8));
        story.IsGathering.ShouldBeTrue("Ada thought better of it");
        story.GatheredAt.ShouldBe(0);
        ada.Dress(wardrobe.Starter);
        ada.Ask(RequestKind.Ready, 1);
        game.RunUntil(() => !story.IsGathering, SimTime.Ticks(8)).ShouldBeTrue();
        game.PlayerOf(ada).Look.ShouldBe(wardrobe.Starter);
        game.RunUntil(() => story.Scene == SceneId.Town).ShouldBeTrue();
        story.Beat.ShouldBe(StoryBeat.BreadRound);

        // From now on nobody can stop the story by going back to their hero.
        ada.Ask(RequestKind.Ready, 0);
        ada.Dress(chosen);
        game.Run(60);
        story.Designing.ShouldBe(0);
        game.PlayerOf(ada).Look.ShouldBe(wardrobe.Starter);
    }

    /// <summary>Whoever leaves is not waited for, and an empty party does not begin by itself.</summary>
    [Test]
    public void WhoeverLeavesIsNotWaitedFor()
    {
        TestGame game = new(new JourneyRecord(), gathers: true);
        StoryState story = game.Server.World.Story.ShouldNotBeNull().State;
        game.Run(SimTime.Ticks(6));
        story.IsGathering.ShouldBeTrue();
        GameClient ada = game.Join("Ada");
        GameClient bob = game.Join("Bob");
        game.RunUntil(() => ada.Status == ClientStatus.Playing && bob.Status == ClientStatus.Playing).ShouldBeTrue();
        ada.Ask(RequestKind.Ready, 1);
        game.Run(120);
        story.IsGathering.ShouldBeTrue();
        bob.Dispose();
        game.RunUntil(() => !story.IsGathering, SimTime.Ticks(8)).ShouldBeTrue();
        story.Designing.ShouldBe(0);
    }

    /// <summary>A friend who comes along later without a hero makes one while the others play on: it stands still and safe until it is ready.</summary>
    [Test]
    public void WhoeverComesLateMakesTheirHeroMeanwhile()
    {
        JourneyRecord journey = new Shortcut().To(StoryBeat.Halt, WeaponId.Knife);
        TestGame game = new(journey);
        StoryDirector story = game.Server.World.Story.ShouldNotBeNull();
        GameClient ada = game.Join("Ada", new ScriptedInput(tick => new PlayerInput { Buttons = tick % 40 < 3 ? InputButtons.Reaction : InputButtons.None }), journey.Hero);
        game.RunUntil(() => ada.Status == ClientStatus.Playing && game.PlayerOf(ada).State.Action == PlayerAction.Idle, SimTime.Ticks(60)).ShouldBeTrue();
        GameClient bob = game.Join("Bob", new ScriptedInput(_ => new PlayerInput { MoveX = 100 }), null, true);
        game.RunUntil(() => bob.Status == ClientStatus.Playing).ShouldBeTrue();
        game.Run(30);
        story.State.IsGathering.ShouldBeFalse();
        story.State.IsDesigning(bob.PlayerId).ShouldBeTrue();
        story.State.IsDesigning(ada.PlayerId).ShouldBeFalse();
        PlayerState late = game.PlayerOf(bob).State;
        Vector3 place = late.Position;
        game.Run(120);
        late.Position.DistanceTo(place).ShouldBeLessThan(0.05f);
        late.SafeUntil.ShouldBeGreaterThan(game.Server.World.Tick);
        bob.Dress(wardrobe.Starter);
        bob.Ask(RequestKind.Ready, 1);
        game.RunUntil(() => late.Action != PlayerAction.Talk).ShouldBeTrue();
        game.RunUntil(() => late.Position.DistanceTo(place) > 0.5f).ShouldBeTrue();
        game.PlayerOf(bob).Look.ShouldBe(wardrobe.Starter);

        // Nothing goes after a hero that is not made yet, and it raises nobody.
        game.Server.World.Standing.ShouldContain(game.PlayerOf(bob));
        GameClient cyd = game.Join("Cyd", new ScriptedInput(_ => default), null, true);
        game.RunUntil(() => cyd.Status == ClientStatus.Playing).ShouldBeTrue();
        game.Run(10);
        game.Server.World.Standing.ShouldNotContain(game.PlayerOf(cyd));

        // A party that has fallen is not kept waiting by somebody who has yet to begin.
        foreach (GameClient fallen in new[] { ada, bob })
        {
            game.PlayerOf(fallen).State.Health = 0;
            game.PlayerOf(fallen).State.Action = PlayerAction.Fallen;
        }

        game.RunUntil(() => story.State.Darkness(game.Server.World.Tick, 34) > 0.9f, SimTime.Ticks(6)).ShouldBeTrue();
        game.RunUntil(() => game.PlayerOf(ada).State.IsAlive, SimTime.Ticks(6)).ShouldBeTrue();
        story.State.IsDesigning(cyd.PlayerId).ShouldBeTrue();
    }

    /// <summary>A party that still gathers is found as one.</summary>
    [Test]
    public void AGatheringIsFoundAsOne()
    {
        foreach (bool gathers in new[] { true, false })
        {
            TestGame game = new(new JourneyRecord(), gathers: gathers);
            game.Join("Ada");
            game.Run(60);
            using LanBrowser browser = new(game.Network.Open(), [game.Host.Port], [IPAddress.Loopback]);

            for (int tick = 0; tick < 200 && browser.Games.Count == 0; tick++)
            {
                browser.Update(SimTime.Delta);
                game.Run(1);
            }

            browser.Games.Single().Beat.ShouldBe(StoryBeat.BreadRound);
            browser.Games.Single().IsUnderway.ShouldBe(!gathers);
        }
    }

    private StoryState Told(GameClient client)
        => StateCodec<StoryState>.Read(client.Frames.Latest.Entities[World.StoryId].Values);
}
#endif
