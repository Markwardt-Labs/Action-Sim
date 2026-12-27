#if DEBUG
namespace Markwardt.LingeringSky;

/// <summary>Skipping about in the story, as dev mode does: a part jumped to is the part as a saved journey would load it, and nothing of it is kept.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class SkipTests(Node testScene) : TestClass(testScene)
{
    private readonly Shortcut shortcut = new();

    /// <summary>From wherever the story is, every part can be jumped to, and is set as it would be for a journey that stands there.</summary>
    [Test]
    public void EveryPartCanBeJumpedTo()
    {
        StoryBeat[] beats = Enum.GetValues<StoryBeat>();
        TestWorld skipped = Begin(StoryBeat.BreadRound);

        // There and back again, so that parts are left in the middle, forwards, backwards and for themselves.
        foreach (StoryBeat beat in beats.Concat(beats.Reverse()).Concat([StoryBeat.Memories, StoryBeat.End, StoryBeat.End, StoryBeat.LongRise, StoryBeat.LongRise]))
        {
            StoryDirector story = skipped.World.Story!;
            story.Skip(beat);
            skipped.Run(SimTime.Ticks(6));
            TestWorld loaded = Begin(beat, story.Errands);
            loaded.Run(SimTime.Ticks(6));
            string name = beat.ToString();
            story.State.Beat.ShouldBe(beat, name);
            skipped.World.Scene.ShouldBe(loaded.World.Scene, name);
            story.State.Signs.ShouldBe(loaded.World.Story!.State.Signs, name);
            story.State.Mood.ShouldBe(loaded.World.Story.State.Mood, name);
            story.State.Objective.ShouldBe(loaded.World.Story.State.Objective, name);
            story.State.Shot.ShouldBe(loaded.World.Story.State.Shot, name);
            story.Props.Select(prop => prop.State.Kind).Order().ShouldBe(loaded.World.Story.Props.Select(prop => prop.State.Kind).Order(), name);

            // Who was out of doors when the sky broke, and runs for one now, is left to chance.
            Staying(story).ShouldBe(Staying(loaded.World.Story), name);

            foreach (Player player in skipped.World.Players)
            {
                player.State.Scene.ShouldBe(skipped.World.Scene, name);
                player.State.IsAlive.ShouldBeTrue(name);
                player.State.IsTrial.ShouldBeTrue(name);
                player.State.Health.ShouldBe(player.State.MaxHealth, name);
                player.State.Riding.ShouldBe(0, name);
                (player.State.Weapon != WeaponId.Bare).ShouldBe(beat > StoryBeat.Breach, name);
                player.State.Kit.Holds(player.State.Weapon).ShouldBeTrue(name);
                (player.State.Energy > 0).ShouldBe(beat > StoryBeat.Magpie, name);
                skipped.World.Ground.IsDeep(player.State.Position).ShouldBeFalse(name);
            }
        }

        IEnumerable<Townsfolk> Staying(StoryDirector story)
            => story.Folk.Where(somebody => somebody.LeavesAt == 0).Select(somebody => somebody.State.Who).Order();
    }

    /// <summary>A jump out of the middle of a fight leaves no monster and no fence behind, and gets the fallen up.</summary>
    [Test]
    public void AFightIsLeftBehind()
    {
        TestWorld test = Begin(StoryBeat.Magpie);
        World world = test.World;
        test.Run(SimTime.Ticks(4));
        world.SpawnEnemy(EnemyKind.Mote, world.Players[0].State.Position + new Vector3(0, 0, 3));
        world.Enclose(1);
        world.Players[0].State.Action = PlayerAction.Fallen;
        world.Players[0].State.Health = 0;
        world.Story!.Skip(StoryBeat.Parcels);
        world.Enemies.ShouldBeEmpty();
        world.Fence.ShouldBe(0);
        world.Story.State.Boss.ShouldBe(0);
        world.Players.ShouldAllBe(player => player.State.IsAlive && player.State.Action == PlayerAction.Idle);
        test.Run(SimTime.Ticks(4));
        world.Story.State.Beat.ShouldBe(StoryBeat.Parcels);
    }

    /// <summary>The errands that come before the part jumped to are done, so that the part after an errand leads on.</summary>
    [Test]
    public void ErrandsBeforeAreDone()
    {
        TestWorld test = Begin(StoryBeat.Halt);
        StoryDirector story = test.World.Story!;

        foreach ((StoryBeat beat, Errands done) in new[]
        {
            (StoryBeat.Halt, Errands.None), (StoryBeat.FoldedPlanks, Errands.None), (StoryBeat.DryMere, Errands.Planks),
            (StoryBeat.LongRise, Errands.Planks | Errands.Mere), (StoryBeat.Magpie, Errands.All), (StoryBeat.BreadRound, Errands.None)
        })
        {
            story.Skip(beat);
            story.Errands.ShouldBe(done, beat.ToString());
        }
    }

    /// <summary>A story that still gathers has nothing to jump to yet, and neither is a part that there is none of.</summary>
    [Test]
    public void NothingIsSkippedBeforeTheStoryBegins()
    {
        World gathering = new(TestWorld.Content, 1, new JourneyRecord(), true);
        gathering.Add("Ada", Appearance.Plain);
        gathering.Story!.Skip(StoryBeat.Halt);
        gathering.Story.State.Beat.ShouldBe(StoryBeat.BreadRound);
        gathering.Players[0].State.IsTrial.ShouldBeFalse();
        World world = Begin(StoryBeat.Reeds).World;
        world.Story!.Skip((StoryBeat)999);
        world.Story.State.Beat.ShouldBe(StoryBeat.Reeds);
        world.Players.ShouldAllBe(player => !player.State.IsTrial);
    }

    /// <summary>Nothing of a story that was skipped about in is written down, for the teller or for a friend, one who comes later included.</summary>
    [Test]
    public void NothingIsKeptOfASkippedStory()
    {
        FakeJourneys store = new();
        JourneyKeeper keeper = new(store, 0, true);
        PlayerState self = new() { Kit = Kit.BakersButton };
        keeper.Follow(new StoryState { Beat = StoryBeat.Parcels }, self);
        JourneyRecord kept = store.Read(0);
        World world = Begin(StoryBeat.Parcels).World;
        world.Story!.Skip(StoryBeat.Memories);
        Player late = world.Add("Cas", Appearance.Plain)!;

        foreach (Player player in world.Players)
        {
            // What the friend's own game is told is what reaches its keeper.
            PlayerState told = StateCodec<PlayerState>.Read(StateCodec<PlayerState>.Write(player.State));
            told.IsTrial.ShouldBeTrue(player.Name);
            keeper.Follow(world.Story.State, told).ShouldBeFalse();
        }

        late.State.IsTrial.ShouldBeTrue();
        store.Read(0).ShouldBe(kept);
        keeper.Kept.ShouldBe(kept);
        PlayerState spent = new() { AirJumps = 1, AirSlides = 2, IsTrial = true };
        PlayerState read = StateCodec<PlayerState>.Read(StateCodec<PlayerState>.Write(spent));
        (read.AirJumps, read.AirSlides, read.IsTrial).ShouldBe((1, 2, true));
    }

    private TestWorld Begin(StoryBeat beat, Errands errands = Errands.None)
    {
        JourneyRecord journey = shortcut.To(beat, WeaponId.Knife);
        TestWorld test = new(true, 3, journey with { Errands = journey.Errands | errands });

        foreach (string name in new[] { "Ada", "Bo" })
        {
            // Whoever sees the place is not waited for.
            test.World.Add(name, Appearance.Plain, shortcut.To(beat, WeaponId.Knife).Hero)!.CanSee = true;
        }

        return test;
    }
}
#endif
