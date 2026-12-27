#if DEBUG
namespace Markwardt.LingeringSky;

/// <summary>The dramas on the host alone: that everybody finds their mark, that the camera sees whom it is about, and that each comes to its end by itself, for a hero alone and for a full party.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class DramaTests(Node testScene) : TestClass(testScene)
{
    private readonly float stature = 1.5f;
    private readonly float seated = 0.95f;
    private readonly int longest = SimTime.Ticks(75);
    private readonly Shortcut shortcut = new();
    private readonly Viewfinder viewfinder = new();

    private DramaBook Book => TestWorld.Content.Dramas;

    /// <summary>What is written down for a drama belongs to a line that is said, is told in order, and names nobody who is not there.</summary>
    [Test]
    public void EveryDramaHoldsTogether()
    {
        Book.All.Count.ShouldBeGreaterThan(35);

        foreach (Drama drama in Book.All.Values)
        {
            string name = $"{drama.Talk}";
            TalkDefinition talk = TestWorld.Content.Talks.Find(drama.Talk).ShouldNotBeNull(name);
            int last = talk.Lines.Count - (talk.Choices.Any(choice => choice.Reply is not null) ? 0 : 1);
            drama.Heroes.Count.ShouldBe(Tuning.PartySize, name);
            drama.Takes.ShouldNotBeEmpty(name);
            (drama.Takes[0].Line, drama.Takes[0].After).ShouldBe((0, 0f), name);
            drama.Takes.ShouldAllBe(take => take.Line >= 0 && take.Line <= last, name);
            drama.Blocking.ShouldAllBe(blocking => blocking.Line >= 0 && blocking.Line <= last, name);
            drama.Takes.Zip(drama.Takes.Skip(1)).ShouldAllBe(pair => pair.First.Line < pair.Second.Line || (pair.First.Line == pair.Second.Line && pair.First.After < pair.Second.After), name);
            drama.Takes.Select(take => take.Line).Distinct().Count().ShouldBe(last + 1, $"{name} cuts with every line");

            IEnumerable<Townsfolk> named = drama.Blocking.SelectMany(blocking => new[] { blocking.Who, blocking.Look, blocking.Toward }).OfType<Actor>().Concat(drama.Takes.SelectMany(take => take.Framing == Framing.Wide ? Array.Empty<Actor>() : [take.Subject, take.Other])).Select(actor => actor.Who).OfType<Townsfolk>().Concat(talk.Lines.Select(line => line.Who).OfType<Townsfolk>());

            foreach (Townsfolk who in named.Distinct())
            {
                drama.Cast.ShouldContain(entrance => entrance.Who == who, $"{who} has a part in {name}");
            }
        }
    }

    /// <summary>A hero alone stands where the drama wants it, and the camera is on nobody's back and behind no wall.</summary>
    [Test]
    public void EveryDramaPlaysForOne()
        => Play(1);

    /// <summary>The same for three, who take up more room.</summary>
    [Test]
    public void EveryDramaPlaysForAParty()
        => Play(Tuning.PartySize);

    /// <summary>Whoever keeps a button pressed is past a drama soon, but still asked what it asks, and everybody is where it leaves them.</summary>
    [Test]
    public void ADramaCanBeSkipped()
    {
        foreach (TalkId id in new[] { TalkId.PosyReeds, TalkId.PosyKnock })
        {
            TestWorld test = Rehearse(id, 1);
            Player player = test.World.Players[0];
            Drama drama = Book.Find(id).ShouldNotBeNull();
            TalkDefinition talk = TestWorld.Content.Talks.Find(id).ShouldNotBeNull();
            test.RunUntil(() => IsOn(test, id), SimTime.Ticks(20)).ShouldBeTrue();
            player.Input = PlayerInput.From(InputButtons.Guard, default);

            if (talk.HasChoice)
            {
                test.RunUntil(() => player.State.TalkLine == talk.Lines.Count - 1, SimTime.Ticks(2)).ShouldBeTrue();
                test.Run(SimTime.Ticks(3));
                IsOn(test, id).ShouldBeTrue("nobody can skip a question");
                player.Input = default;
                test.World.Story!.Talks.Answer(player.Id, 0);
                test.Run(SimTime.Ticks(1));
                player.Input = PlayerInput.From(InputButtons.Guard, default);
            }

            test.RunUntil(() => player.State.Action != PlayerAction.Talk, SimTime.Ticks(4)).ShouldBeTrue();
            Vector3 mark = drama.Place(drama.MarkOf(0));
            Heading.FlatDistance(player.State.Position, mark).ShouldBeLessThan(0.3f);
        }
    }

    /// <summary>A button goes on to the next line at once, as in every talk.</summary>
    [Test]
    public void AButtonGoesOn()
    {
        TestWorld test = Rehearse(TalkId.DotMorning, 1);
        Player player = test.World.Players[0];
        test.RunUntil(() => IsOn(test, TalkId.DotMorning), SimTime.Ticks(20)).ShouldBeTrue();
        test.Run(SimTime.Ticks(0.5f));
        player.State.TalkLine.ShouldBe(0);
        test.Tap(player, InputButtons.Reaction);
        test.Run(2);
        player.State.TalkLine.ShouldBe(1);
    }

    private void Play(int party)
    {
        List<string> faults = [];

        foreach (Drama drama in Book.All.Values)
        {
            Perform(drama, party, faults);
        }

        faults.ShouldBeEmpty();
    }

    // Plays one drama to its end and notes down whatever is wrong with it.
    private void Perform(Drama drama, int party, List<string> faults)
    {
        TestWorld test = Rehearse(drama.Talk, party);
        World world = test.World;
        TalkDefinition talk = TestWorld.Content.Talks.Find(drama.Talk)!;
        HashSet<string> found = [];
        Dictionary<Townsfolk, Vector3> before = [];
        test.RunUntil(() => IsOn(test, drama.Talk), SimTime.Ticks(20), () => before = world.Story!.Folk.GroupBy(folk => folk.State.Who).ToDictionary(group => group.Key, group => group.First().State.Position)).ShouldBeTrue($"{drama.Talk} never begins");
        int start = world.Tick;
        Player first = world.Players[0];

        while (IsOn(test, drama.Talk) && world.Tick - start < longest)
        {
            int line = Math.Min(first.State.TalkLine, talk.Lines.Count);
            float seconds = (world.Tick - first.State.ActionStart) * SimTime.Delta;

            if (talk.HasChoice && first.State.TalkLine == talk.Lines.Count - 1 && seconds > 6)
            {
                world.Story!.Talks.Answer(first.Id, 0);
            }

            if (world.Tick % 10 == 0)
            {
                Take take = drama.Takes[drama.TakeAt(line, seconds)];
                float since = take.Line == line ? seconds - take.After : seconds + 3;
                Look(world, drama, take, since, party, fault => found.Add($"{drama.Talk} for {party}, line {take.Line} after {take.After:0.0} s: {fault}"));
            }

            test.Run();
        }

        if (IsOn(test, drama.Talk))
        {
            found.Add($"{drama.Talk} never ends");
        }

        test.Run(SimTime.Ticks(1.5f));

        foreach (Entrance entrance in drama.Cast.Where(entrance => !entrance.Stays))
        {
            Vector3? now = world.Story!.Folk.FirstOrDefault(folk => folk.State.Who == entrance.Who)?.State.Position;

            if (before.TryGetValue(entrance.Who, out Vector3 then) && (now is not { } place || Heading.FlatDistance(place, then) > 0.3f))
            {
                found.Add($"{drama.Talk}: {entrance.Who} is at {now} and not back at {then}");
            }
        }

        faults.AddRange(found);
    }

    // What the camera sees at one moment, and whether everybody stands on something.
    private void Look(World world, Drama drama, Take take, float since, int party, Action<string> fault)
    {
        Ground ground = world.Ground;
        List<(string Name, Vector3 Head, Actor Actor)> heads = [];

        for (int index = 0; index < world.Players.Count; index++)
        {
            PlayerState state = world.Players[index].State;
            heads.Add(($"hero {index}", state.Position + new Vector3(0, stature, 0), new Actor(null, index)));

            if (ground.IsDeep(state.Position) || ground.Holds(state.Position + new Vector3(0, 0.9f, 0), 0.1f) || MathF.Abs(state.Position.Y - ground.Settle(state.Position + new Vector3(0, 0.5f, 0)).Y) > 0.3f)
            {
                fault($"hero {index} does not stand on firm ground at {Local(drama, state.Position)}");
            }
        }

        foreach (Entrance entrance in drama.Cast)
        {
            FolkState state = world.Story!.Find(entrance.Who).ShouldNotBeNull($"{entrance.Who} in {drama.Talk}").State;
            heads.Add(($"{entrance.Who}", state.Position + new Vector3(0, state.Gesture.IsSeated ? seated : stature, 0), entrance.Who));

            if (!state.Gesture.IsSeated && (ground.IsDeep(state.Position) || ground.Holds(state.Position + new Vector3(0, 0.9f, 0), 0.1f)))
            {
                fault($"{entrance.Who} does not stand on firm ground at {Local(drama, state.Position)}");
            }
        }

        // Nobody is told whether a second friend is there: a take that is about one is only written where there is somebody else as well.
        ShotKey key = viewfinder.Frame(drama, take, actor => heads.First(head => head.Actor == actor).Head, since);

        if (ground.Holds(key.Eye, 0.12f))
        {
            fault($"the camera is in a wall at {Local(drama, key.Eye)}");
        }

        foreach ((string name, Vector3 head, Actor _) in heads)
        {
            if (Heading.FlatDistance(key.Eye, head) < 0.42f && key.Eye.Y < head.Y + 0.3f)
            {
                fault($"the camera is in {name}");
            }
        }

        Actor[] shown = take.Framing switch { Framing.Pair => [take.Subject, take.Other], Framing.Wide => [], _ => [take.Subject] };
        Vector3 way = (key.Look - key.Eye).Normalized();

        // From within a house nearby it would see nothing but the wall.
        if (take.Framing == Framing.Wide && heads.All(head => ground.Sight(key.Eye, head.Head) < 1))
        {
            fault($"nobody is in sight of the camera at {Local(drama, key.Eye)}");
        }

        foreach (Actor actor in shown)
        {
            (string name, Vector3 head, Actor _) = heads.First(head => head.Actor == actor);

            if (ground.Sight(key.Eye, head) < 1)
            {
                fault($"{name} is behind a wall");
            }

            if (way.AngleTo(head - key.Eye) > Mathf.DegToRad(MathF.Max(key.Angle, 30)))
            {
                fault($"{name} is not in the picture");
            }

            foreach ((string other, Vector3 between, Actor _) in heads.Where(other => other.Actor != actor && (take.Framing == Framing.Wide || other.Actor != take.Other)))
            {
                Vector3 toward = head - key.Eye;
                float share = (between - key.Eye).Dot(toward) / toward.LengthSquared();

                if (share is > 0.05f and < 0.95f && (key.Eye + (toward * share)).DistanceTo(between) < 0.16f)
                {
                    fault($"{other} stands before {name}");
                }
            }
        }
    }

    private bool IsOn(TestWorld test, TalkId talk)
        => test.World.Players[0].State is { Action: PlayerAction.Talk } state && state.Param == (int)talk;

    private string Local(Drama drama, Vector3 place)
    {
        Vector3 off = place - drama.At;
        return $"({off.Dot(Heading.Right(drama.Yaw)):0.0}, {off.Y:0.0}, {off.Dot(Heading.Forward(drama.Yaw)):0.0})";
    }

    private TestWorld Rehearse(TalkId talk, int party)
    {
        StoryBeat beat = Book.Find(talk).ShouldNotBeNull().Beat;
        TestWorld test = new(true, 7, shortcut.To(beat, WeaponId.Knife));

        for (int index = 0; index < party; index++)
        {
            test.World.Add($"Hero {index}", Appearance.Plain, shortcut.To(beat, WeaponId.Knife).Hero).ShouldNotBeNull();
        }

        test.World.Story.ShouldNotBeNull().Rehearse(talk);
        return test;
    }
}
#endif
