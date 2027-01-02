#if DEBUG
namespace Markwardt.LingeringSky;

/// <summary>The people who only live in the town: their timetable can be kept, they come and go with the parts of the story, and they are in nobody's way.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class TownLifeTests(Node testScene) : TestClass(testScene)
{
    private readonly Shortcut shortcut = new();
    private readonly Townsfolk[] everybody = [.. Enum.GetValues<Townsfolk>().Where(who => who.IsResident)];
    private readonly Dictionary<Townsfolk, int> homes = new()
    {
        [Townsfolk.Bess] = 31,
        [Townsfolk.Odo] = 8,
        [Townsfolk.Tilda] = 4,
        [Townsfolk.Gil] = 2,
        [Townsfolk.Hob] = 12,
        [Townsfolk.Winnie] = 3,
        [Townsfolk.Avice] = 11,
        [Townsfolk.Rafe] = 44,
        [Townsfolk.Linnet] = 16,
        [Townsfolk.Pim] = 47,
        [Townsfolk.Sorrel] = 36,
        [Townsfolk.Cuthbert] = 53,
        [Townsfolk.Greta] = 26,
        [Townsfolk.Barnaby] = 27,
        [Townsfolk.Perrin] = 6,
        [Townsfolk.Alwin] = 10,
        [Townsfolk.Marnie] = 13,
        [Townsfolk.Fenner] = 14,
        [Townsfolk.Tobit] = 16,
        [Townsfolk.Corwin] = 17,
        [Townsfolk.Hester] = 18,
        [Townsfolk.Osgood] = 18,
        [Townsfolk.Isolde] = 19,
        [Townsfolk.Basil] = 20,
        [Townsfolk.Edda] = 21,
        [Townsfolk.Bettany] = 22,
        [Townsfolk.Aldous] = 24,
        [Townsfolk.Yara] = 28,
        [Townsfolk.Ferris] = 29,
        [Townsfolk.Orla] = 33,
        [Townsfolk.Silas] = 34,
        [Townsfolk.Ronan] = 35,
        [Townsfolk.Elsbeth] = 35,
        [Townsfolk.Ingram] = 37,
        [Townsfolk.Merle] = 38,
        [Townsfolk.Sunniva] = 39,
        [Townsfolk.Thane] = 40,
        [Townsfolk.Mabel] = 41,
        [Townsfolk.Leopold] = 43,
        [Townsfolk.Philippa] = 45,
        [Townsfolk.Coralie] = 46,
        [Townsfolk.Agnes] = 47,
        [Townsfolk.Barrow] = 48,
        [Townsfolk.Tuck] = 48,
        [Townsfolk.Lucan] = 49,
        [Townsfolk.Pell] = 50,
        [Townsfolk.Isaura] = 51,
        [Townsfolk.Dunstan] = 52
    };

    private readonly Vector3[] sides = [Vector3.Right, Vector3.Left, Vector3.Back, Vector3.Forward];
    private readonly StoryBeat[] days = [StoryBeat.BreadRound, StoryBeat.Reeds, StoryBeat.Shelf, StoryBeat.Tipping];

    /// <summary>Everybody has a round of several stops for every part of the day or sleeps through it behind their own door, with words of their own, and whoever is met there comes there too.</summary>
    [Test]
    public void EverybodyHasARound()
    {
        ScenePlan plan = TestWorld.Content.Places.Plan(SceneId.Town).ShouldNotBeNull();
        TownGuide town = new(plan, TestWorld.Content.Places.Ground(SceneId.Town));
        RoutineBook book = new(town, plan);
        book.All.Select(routine => routine.Who).ShouldBe(everybody);
        book.All.SelectMany(routine => new[] { routine.Day, routine.Fair }).Distinct().Count().ShouldBe(everybody.Length * 2);

        foreach (Routine routine in book.All)
        {
            TestWorld.Content.Talks.Find(routine.Day).ShouldNotBeNull(routine.Who.ToString());
            TestWorld.Content.Talks.Find(routine.Fair).ShouldNotBeNull(routine.Who.ToString());
            routine.Rounds.Keys.ShouldBe(Enum.GetValues<DayPart>(), true);
            Vector3 home = town.House(homes[routine.Who]).ShouldNotBeNull().Doorstep(0.1f);
            routine.Rounds.Values.SelectMany(stops => stops).Where(stop => stop.Door is not null).Select(stop => stop.Door).Distinct().ShouldBe([home], routine.Who.ToString());

            foreach ((DayPart part, IReadOnlyList<RoutineStop> stops) in routine.Rounds)
            {
                string name = $"{routine.Who}, {part}";
                (stops.Count >= 3 || Sleeps(routine, part)).ShouldBeTrue(name);
                stops.ShouldAllBe(stop => stop.Seconds > 0, name);

                // Nobody goes home from a feast.
                stops.Any(stop => stop.Door is not null && part == DayPart.Fair).ShouldBeFalse(name);

                foreach (RoutineStop stop in stops.Where(stop => stop.With is not null))
                {
                    RoutineStop other = book.All.First(friend => friend.Who == stop.With).Rounds[part].Where(theirs => theirs.With == routine.Who).ShouldHaveSingleItem(name);
                    Heading.FlatDistance(stop.Place, other.Place).ShouldBeInRange(0.8f, 1.6f, name);
                    other.Seconds.ShouldBe(stop.Seconds, name);
                }
            }
        }
    }

    /// <summary>Every stop can be stood on with dry feet, and from each there is a way on foot to the next, by the ways the people find for themselves as well as by those a player without eyes finds.</summary>
    [Test]
    public void EveryStopCanBeReached()
    {
        ScenePlan plan = TestWorld.Content.Places.Plan(SceneId.Town).ShouldNotBeNull();
        Ground ground = TestWorld.Content.Places.Ground(SceneId.Town);
        RoutineBook book = new(new TownGuide(plan, ground), plan);
        Footways ways = new(plan, ground);
        PathFinder finder = new(ground);
        List<string> faults = [];

        foreach ((Routine routine, DayPart part, IReadOnlyList<RoutineStop> stops) in book.All.SelectMany(routine => routine.Rounds, (routine, round) => (routine, round.Key, round.Value)))
        {
            for (int index = 0; index < stops.Count; index++)
            {
                RoutineStop stop = stops[index];
                RoutineStop next = stops[(index + 1) % stops.Count];
                string name = $"{routine.Who}, {part}, {stop.Place}";

                if ((stop.IsExact ? stop.Place : ways.Room(stop.Place)) is not { } place || place.DistanceTo(stop.Place) > 1.5f)
                {
                    faults.Add($"{name}: no room");
                    continue;
                }

                if (ground.IsDeep(place) || (plan.Water is { } water && place.Y < water))
                {
                    faults.Add($"{name}: wet");
                }

                IReadOnlyList<Vector3> way = Way(ways, place, next.Place);

                if (way.Count == 0 || way[^1] != next.Place)
                {
                    faults.Add($"{name}: no way to {next.Place}");
                }
                else if (way.Any(ground.IsDeep))
                {
                    faults.Add($"{name}: a wet way to {next.Place}");
                }

                if (Heading.FlatDistance(place, next.Place) > 1.5f && (finder.Find(place, next.Place).Select(corner => (Vector3?)corner.Place).LastOrDefault() is not { } end || Heading.FlatDistance(end, next.Place) > 1.5f))
                {
                    faults.Add($"{name}: a player finds no way to {next.Place}");
                }
            }
        }

        faults.ShouldBeEmpty();
    }

    /// <summary>Nobody spends their day in somebody else's house or on top of whatever stands about, and nobody's way leads over it either.</summary>
    [Test]
    public void NobodyStandsOnTheFurniture()
    {
        ScenePlan plan = TestWorld.Content.Places.Plan(SceneId.Town).ShouldNotBeNull();
        Ground ground = TestWorld.Content.Places.Ground(SceneId.Town);
        RoutineBook book = new(new TownGuide(plan, ground), plan);
        Footways ways = new(plan, ground);
        Solid[] things = [.. plan.Fixtures.SelectMany(thing => thing.Solids().Where(solid => solid.Top - thing.Place.Y is > 0.25f and < 1))];
        things.Length.ShouldBeGreaterThan(100);
        List<string> faults = [];

        foreach ((Routine routine, DayPart part, IReadOnlyList<RoutineStop> stops) in book.All.SelectMany(routine => routine.Rounds, (routine, round) => (routine, round.Key, round.Value)))
        {
            foreach (RoutineStop stop in stops.Where(stop => !stop.IsExact && stop.Door is null))
            {
                string name = $"{routine.Who}, {part}, {stop.Place}";
                Vector3 place = ways.Room(stop.Place).ShouldNotBeNull(name);

                if (plan.Buildings.FirstOrDefault(house => Holds(house, place)) is { } inside && inside.Number != homes[routine.Who])
                {
                    faults.Add($"{name}: in house {inside.Number}");
                }

                if (things.Any(thing => IsOn(thing, place)))
                {
                    faults.Add($"{name}: on top of something");
                }
            }
        }

        // Right across the Crook, where most of what people work with stands about.
        foreach ((Vector3 from, Vector3 to) in new[] { (new Vector3(-38.8f, 4.7f, -27.4f), new Vector3(-37.6f, 4.7f, -21.4f)), (new Vector3(-43.4f, 4.7f, -30), new Vector3(-38.4f, 4.7f, -23)) })
        {
            IReadOnlyList<Vector3> way = Way(ways, ways.Room(from).ShouldNotBeNull(), ways.Room(to).ShouldNotBeNull());
            way.ShouldNotBeEmpty();

            foreach ((Vector3 corner, Vector3 next) in way.Zip(way.Skip(1)))
            {
                faults.AddRange(Enumerable.Range(0, 20).Select(step => ground.Settle(corner.Lerp(next, step / 20f) + (Vector3.Up * 0.3f))).Where(place => things.Any(thing => IsOn(thing, place))).Select(place => $"a way over something at {place}"));
            }
        }

        faults.ShouldBeEmpty();

        bool IsOn(Solid thing, Vector3 place)
            => thing.Covers(thing.Local(place.X, place.Z)) && place.Y > thing.Bottom - 0.3f && place.Y < thing.Top + 0.1f;

        bool Holds(Building house, Vector3 place)
        {
            Vector3 within = (place - house.Place).Rotated(Vector3.Up, -house.Yaw);
            return !house.IsDistant && MathF.Abs(within.X) < house.Half.X && MathF.Abs(within.Z) < house.Half.Y && within.Y > -1 && within.Y < house.Eaves;
        }
    }

    /// <summary>They are about on the ordinary days and at the fair, whichever part of the story is begun, and never once the town has changed or anywhere else. The people of the story are there as they always were.</summary>
    [Test]
    public void TheyComeAndGoWithTheStory()
    {
        foreach (StoryBeat beat in Enum.GetValues<StoryBeat>())
        {
            TestWorld test = Begin(beat);
            StoryDirector story = test.World.Story.ShouldNotBeNull();
            string name = beat.ToString();

            for (int second = 0; second < 6; second++)
            {
                test.Run(SimTime.Ticks(1));
                bool isExpected = beat <= StoryBeat.Breach && test.World.Scene == SceneId.Town;
                story.Life.People.Select(one => one.Who).ShouldBe(isExpected ? everybody : [], name);
                story.Folk.Where(somebody => somebody.State.Who >= Townsfolk.Bess).Select(somebody => somebody.State.Who).ShouldBe(isExpected ? everybody : [], true, name);
            }

            story.Folk.Select(somebody => somebody.State.Who).ShouldBeUnique(name);
        }
    }

    /// <summary>Over some minutes of every ordinary day part, and at the fair, they walk, stop, go in at doors and come out again, meet and talk, about twenty of them out of doors at a time by day, fewer in the evening, all of them at the fair, and all with dry feet.</summary>
    [Test]
    public void TheyKeepMoving()
    {
        int talks = 0;

        foreach (StoryBeat beat in days.Append(StoryBeat.Fair))
        {
            TestWorld test = Begin(beat);
            StoryDirector story = test.World.Story.ShouldNotBeNull();
            string name = beat.ToString();
            int before = talks;
            test.Run();
            Dictionary<Townsfolk, float> walked = everybody.ToDictionary(who => who, _ => 0f);
            Dictionary<Townsfolk, HashSet<RoutineStop>> visited = everybody.ToDictionary(who => who, _ => new HashSet<RoutineStop>());
            Dictionary<Townsfolk, Vector3> last = story.Life.People.ToDictionary(one => one.Who, one => one.Body.State.Position);
            List<int> seen = [];

            for (int tick = 0; tick < SimTime.Ticks(beat == StoryBeat.BreadRound ? 900 : 200); tick++)
            {
                test.Run();
                seen.Add(story.Life.People.Count(one => one.IsOut));
                talks += story.Life.People.Count(one => one.Phase == PasserbyPhase.Staying && one.Stop.With is not null && one.Body.State.Gesture == FolkGesture.Talk);

                foreach (Passerby one in story.Life.People)
                {
                    Vector3 place = one.Body.State.Position;
                    float step = place.DistanceTo(last[one.Who]);
                    step.ShouldBeLessThan(0.7f, $"{name}: {one.Who} leaps at {place}");
                    walked[one.Who] += step;
                    last[one.Who] = place;

                    if (one.Phase == PasserbyPhase.Staying && one.Stop.IsExact)
                    {
                        place.DistanceTo(one.Stop.Place).ShouldBeLessThan(0.02f, $"{name}: {one.Who} sits at {place}");
                    }

                    if (one.Phase is PasserbyPhase.Staying or PasserbyPhase.Inside)
                    {
                        visited[one.Who].Add(one.Stop);
                    }

                    if (tick % 30 == 0)
                    {
                        // A place is rounded to be sent, which may put a foot into the crack between two walks.
                        sides.All(side => test.World.Ground.IsDeep(place + (side * 0.05f))).ShouldBeFalse($"{name}: {one.Who} at {place}");
                    }
                }
            }

            DayPart part = beat switch { StoryBeat.Fair => DayPart.Fair, StoryBeat.Shelf => DayPart.Evening, StoryBeat.Tipping => DayPart.Midday, _ => DayPart.Morning };
            HashSet<Townsfolk> asleep = [.. story.Life.People.Where(one => Sleeps(one.Routine, part)).Select(one => one.Who)];
            asleep.Count.ShouldBe(part == DayPart.Midday ? 2 : 0, name);
            GD.Print($"{name}: {seen.Average():0.0} out of doors ({seen.Min()} to {seen.Max()})");
            walked.Values.Count(way => way > 15).ShouldBeGreaterThan(everybody.Length / 3, name);

            // Some stay behind their doors for as long as six minutes.
            if (beat == StoryBeat.BreadRound)
            {
                walked.Where(entry => entry.Value < 15).ShouldBeEmpty(name);
                visited.Where(entry => entry.Value.Count < 3).Select(entry => entry.Key).ShouldBeEmpty(name);
            }

            (double least, double most) = part switch { DayPart.Fair => (48, 48), DayPart.Evening => (12, 18), _ => (16, 24) };
            seen.Average().ShouldBeInRange(least, most, name);
            talks.ShouldBeGreaterThan(before, name);
        }

        talks.ShouldBeGreaterThan(SimTime.Ticks(60));
    }

    /// <summary>When the sky breaks they run for the doors, can no longer be spoken to, and are gone within a few seconds.</summary>
    [Test]
    public void TheyRunWhenTheSkyBreaks()
    {
        TestWorld test = Begin(StoryBeat.Breach);
        StoryDirector story = test.World.Story.ShouldNotBeNull();
        test.Run(SimTime.Ticks(1));
        Folk[] bodies = [.. story.Life.People.Select(one => one.Body)];
        bodies.Length.ShouldBe(everybody.Length);
        Vector3[] before = [.. bodies.Select(body => body.State.Position)];
        story.State.Mood = TownMood.Broken;
        test.Run(SimTime.Ticks(1));
        story.Life.People.ShouldBeEmpty();
        bodies.ShouldAllBe(body => body.State.Verb == Verb.None && body.Use == null);
        bodies.Zip(before).Count(pair => pair.First.State.Position.DistanceTo(pair.Second) > 3).ShouldBeGreaterThan(10);
        test.Run(SimTime.Ticks(5));
        story.Folk.Intersect(bodies).ShouldBeEmpty();
    }

    /// <summary>Whoever is spoken to stops, turns to the player, says something of their own and goes on with their day after it. Nobody else waits for it.</summary>
    [Test]
    public void TheyHaveAWordForAPlayer()
    {
        TestWorld test = Begin(StoryBeat.BreadRound);
        World world = test.World;
        Player player = world.Players[0];
        StoryDirector story = world.Story.ShouldNotBeNull();
        test.RunUntil(() => world.Tick > SimTime.Ticks(5) && player.State.Action == PlayerAction.Idle, SimTime.Ticks(60), () => player.Input = PlayerInput.From(world.Tick % 20 == 0 ? InputButtons.Attack : InputButtons.None, default)).ShouldBeTrue();
        player.Input = default;

        foreach (Townsfolk who in everybody)
        {
            Passerby one = story.Life.Find(who).ShouldNotBeNull();
            string name = who.ToString();
            test.RunUntil(() => one.Phase == PasserbyPhase.Going && one.Body.IsWalking && one.IsOpen && one.Body.Next is { } next && Heading.FlatDistance(next, one.Body.State.Position) > 2 && story.Folk.All(other => other == one.Body || other.State.Position.DistanceTo(one.Body.State.Position) > 3.6f) && story.Props.All(prop => prop.State.Position.DistanceTo(one.Body.State.Position) > 5) && HasRoomAhead(world.Ground, one.Body.State), SimTime.Ticks(1500)).ShouldBeTrue(name);
            FolkState state = one.Body.State;
            Vector3 beside = state.Position + (Heading.Forward(state.Yaw) * 1.2f);
            test.Place(player, world.Ground.Settle(beside), state.Yaw + MathF.PI);
            test.Run(2);
            player.State.Focus.ShouldBe(one.Body.Id, name);
            test.Tap(player, InputButtons.Reaction);
            story.Talks.IsTalking(player.Id).ShouldBeTrue(name);
            player.State.Param.ShouldBe((int)one.Routine.Day, name);
            test.Run(SimTime.Ticks(1.5f));
            Vector3 place = state.Position;
            test.Run(SimTime.Ticks(1));
            state.Position.ShouldBe(place, name);
            MathF.Abs(Heading.Wrap(Heading.Of(player.State.Position - place) - state.Yaw)).ShouldBeLessThan(0.6f, name);
            test.RunUntil(() => !story.Talks.IsTalking(player.Id), SimTime.Ticks(20), () => player.Input = PlayerInput.From(world.Tick % 20 == 0 ? InputButtons.Attack : InputButtons.None, default)).ShouldBeTrue(name);
            player.Input = default;
            test.RunUntil(() => state.Position.DistanceTo(place) > 0.5f || one.Phase != PasserbyPhase.Going, SimTime.Ticks(8)).ShouldBeTrue(name);
        }
    }

    /// <summary>A player who will not move aside is walked around or squeezed past, on a narrow walk and before a door too, and can always walk away.</summary>
    [Test]
    public void NobodyIsStuck()
    {
        TestWorld test = Begin(StoryBeat.BreadRound);
        World world = test.World;
        Player player = world.Players[0];
        StoryDirector story = world.Story.ShouldNotBeNull();
        test.RunUntil(() => world.Tick > SimTime.Ticks(5) && player.State.Action == PlayerAction.Idle, SimTime.Ticks(60), () => player.Input = PlayerInput.From(world.Tick % 20 == 0 ? InputButtons.Attack : InputButtons.None, default)).ShouldBeTrue();
        player.Input = default;

        foreach (Townsfolk who in new[] { Townsfolk.Cuthbert, Townsfolk.Pim, Townsfolk.Rafe, Townsfolk.Bess, Townsfolk.Odo })
        {
            Passerby one = story.Life.Find(who).ShouldNotBeNull();
            string name = who.ToString();

            // On the way, right before their feet.
            test.RunUntil(() => one.Phase == PasserbyPhase.Going && one.Body.IsWalking && one.IsOpen && one.Body.Next is { } next && Heading.FlatDistance(next, one.Body.State.Position) > 5, SimTime.Ticks(240)).ShouldBeTrue(name);
            Vector3 corner = one.Body.Next.ShouldNotBeNull();
            Vector3 way = Heading.Toward(one.Body.State.Position, corner, Vector3.Forward);
            Vector3 ahead = one.Body.State.Position + (way * 2.2f);
            test.Place(player, ahead with { Y = world.Ground.Floor(ahead + Vector3.Up, 2) });
            test.RunUntil(() => Heading.Flat(one.Body.State.Position - ahead).Dot(way) > 0.8f, SimTime.Ticks(12)).ShouldBeTrue($"{name} is held up at {ahead}");

            // Before the door they want to go in at.
            test.RunUntil(() => one.Phase == PasserbyPhase.Going && one.Stop.Door is not null, SimTime.Ticks(240)).ShouldBeTrue(name);
            test.Place(player, one.Stop.Place, one.Stop.Yaw ?? 0);
            test.RunUntil(() => one.Phase == PasserbyPhase.Inside, SimTime.Ticks(200)).ShouldBeTrue($"{name} is held up before a door");
            test.RunUntil(() => player.State.Action == PlayerAction.Idle, SimTime.Ticks(10)).ShouldBeTrue(name);
            Vector3 step = player.State.Position;
            test.Hold(player, SimTime.Ticks(1.5f), InputButtons.None, Heading.Forward((one.Stop.Yaw ?? 0) + MathF.PI));
            player.State.Position.DistanceTo(step).ShouldBeGreaterThan(1.5f, name);
        }
    }

    /// <summary>Heroes who are spoken to cannot step aside, and are neither pushed off the place a scene wants them in nor walked through. Whoever wanted past them goes on once they can move again.</summary>
    [Test]
    public void NobodyIsPushedOutOfATalk()
    {
        TestWorld test = Begin(StoryBeat.BreadRound);
        World world = test.World;
        StoryDirector story = world.Story.ShouldNotBeNull();
        world.Add("Friend", Appearance.Plain, new HeroRecord()).ShouldNotBeNull();
        world.Add("Other", Appearance.Plain, new HeroRecord()).ShouldNotBeNull();
        test.RunUntil(() => world.Tick > SimTime.Ticks(5) && world.Players.All(player => player.State.Action == PlayerAction.Idle), SimTime.Ticks(60), () => world.Players[0].Input = PlayerInput.From(world.Tick % 20 == 0 ? InputButtons.Attack : InputButtons.None, default)).ShouldBeTrue();
        world.Players[0].Input = default;

        foreach (Townsfolk who in new[] { Townsfolk.Cuthbert, Townsfolk.Pim, Townsfolk.Odo })
        {
            Passerby one = story.Life.Find(who).ShouldNotBeNull();
            Vector3[] places = [];
            test.RunUntil(() => one.Phase == PasserbyPhase.Going && one.Body.IsWalking && one.IsOpen && one.Body.Next is { } next && Heading.FlatDistance(next, one.Body.State.Position) > 5 && Array.TrueForAll(places = Across(next), place => !world.Ground.IsDeep(place) && story.Folk.All(other => Heading.FlatDistance(other.State.Position, place) > 1)), SimTime.Ticks(900)).ShouldBeTrue(who.ToString());
            Vector3 way = Heading.Toward(one.Body.State.Position, one.Body.Next.ShouldNotBeNull(), Vector3.Forward);
            Vector3 ahead = places[1];

            for (int index = 0; index < places.Length; index++)
            {
                test.Place(world.Players[index], places[index]);
            }

            test.Run(20);
            places = [.. world.Players.Select(player => player.State.Position)];

            for (int tick = 0; tick < SimTime.Ticks(12); tick++)
            {
                foreach (Player player in world.Players)
                {
                    story.Stage.Hold(player);
                }

                test.Run();
                world.Players.Select((player, index) => player.State.Position.DistanceTo(places[index])).Max().ShouldBeLessThan(0.05f, $"{who} pushes");
            }

            foreach (Player player in world.Players)
            {
                story.Stage.Free(player);
            }

            test.RunUntil(() => Heading.Flat(one.Body.State.Position - ahead).Dot(way) > 0.8f || one.Phase != PasserbyPhase.Going, SimTime.Ticks(14)).ShouldBeTrue($"{who} is held up at {ahead}");

            // Three places side by side before them.
            Vector3[] Across(Vector3 next)
            {
                Vector3 toward = Heading.Toward(one.Body.State.Position, next, Vector3.Forward);
                return [.. Enumerable.Range(-1, 3).Select(side => one.Body.State.Position + (toward * 2.2f) + (Heading.Right(Heading.Of(toward)) * side * 1.1f)).Select(place => place with { Y = world.Ground.Floor(place + Vector3.Up, 2) })];
            }
        }
    }

    /// <summary>Time that leaps while the picture is dark finds them somewhere else on their round. In sight of a player nobody is ever moved.</summary>
    [Test]
    public void ADayGoesByInTheDark()
    {
        TestWorld test = Begin(StoryBeat.BreadRound);
        StoryDirector story = test.World.Story.ShouldNotBeNull();
        test.RunUntil(() => story.State.Darkness(test.World.Tick, 34) <= 0, SimTime.Ticks(30)).ShouldBeTrue();
        Vector3[] before = [.. story.Life.People.Select(one => one.Body.State.Position)];
        story.State.Hour = 13;
        test.Run();
        story.Life.People.Select(one => one.Body.State.Position).Zip(before).ShouldAllBe(pair => pair.First.DistanceTo(pair.Second) < 0.2f);
        story.State.DarkFrom = test.World.Tick - SimTime.Ticks(2);
        story.State.DarkUntil = 0;
        story.State.Hour = 16;
        test.Run();
        story.Life.People.ShouldAllBe(one => one.Routine.Rounds[DayPart.Afternoon].Contains(one.Stop) && one.Phase != PasserbyPhase.Going);
    }

    /// <summary>A player is told of whoever comes near enough to be seen, until they are a few steps further off than that, and less often from afar. The people of the story are always told of.</summary>
    [Test]
    public void WhoIsFarOffIsNotTold()
    {
        TestWorld test = Begin(StoryBeat.BreadRound);
        World world = test.World;
        test.Run();
        Player player = world.Players[0];
        PeerView view = new(world, player);
        Folk somebody = world.Story!.Life.Find(Townsfolk.Thane).ShouldNotBeNull().Body;
        Folk orrin = world.Story.Find(Townsfolk.Orrin).ShouldNotBeNull();
        orrin.State.Position = player.State.Position + new Vector3(300, 0, 0);

        foreach ((float away, bool isTold) in new[] { (150f, false), (99, false), (94, true), (99, true), (104, false), (99, false), (20, true), (150, false) })
        {
            WorldFrame told = Tell(away);
            told.Entities.ContainsKey(somebody.Id).ShouldBe(isTold, $"at {away}");
            told.Entities.ContainsKey(orrin.Id).ShouldBeTrue();
            view.Find(told.Tick).ShouldBeSameAs(told);
            test.Run();
        }

        News(20).ShouldBe(30);
        News(60).ShouldBeInRange(4, 6);

        WorldFrame Tell(float away)
        {
            somebody.State.Position = player.State.Position + new Vector3(away, 0, 0);
            return view.Tell(world.Capture());
        }

        // How often in thirty snapshots something new is told of them.
        int News(float away)
        {
            int[] known = Tell(away).Entities[somebody.Id].Values;
            int count = 0;

            for (int frame = 1; frame <= 30; frame++)
            {
                int[] values = Tell(away + (frame * 0.1f)).Entities[somebody.Id].Values;
                count += values.SequenceEqual(known) ? 0 : 1;
                known = values;
            }

            return count;
        }
    }

    /// <summary>On a day on which the doorless house has no door, whoever lives in it is out of doors all day and goes in nowhere.</summary>
    [Test]
    public void NobodyGoesThroughADoorThatIsNotThere()
    {
        foreach (StoryBeat beat in new[] { StoryBeat.Lantern, StoryBeat.Tipping })
        {
            TestWorld test = Begin(beat);
            StoryDirector story = test.World.Story.ShouldNotBeNull();
            test.Run(SimTime.Ticks(1));
            story.State.Signs.HasFlag(Signs.NoDoor).ShouldBeTrue();
            Passerby edda = story.Life.Find(Townsfolk.Edda).ShouldNotBeNull();
            HashSet<RoutineStop> visited = [];

            for (int tick = 0; tick < SimTime.Ticks(200); tick++)
            {
                test.Run();
                edda.IsOut.ShouldBeTrue(beat.ToString());
                edda.Stop.Door.ShouldBeNull(beat.ToString());
                visited.Add(edda.Stop);
            }

            visited.Count.ShouldBeGreaterThan(1, beat.ToString());
        }
    }

    /// <summary>What three players are sent for them stays small beside what a fight costs.</summary>
    [Test]
    public void TheyCostLittleToSend()
    {
        TestWorld test = Begin(StoryBeat.BreadRound, 3);
        World world = test.World;
        SnapshotCodec codec = new();
        Queue<WorldFrame> known = [];
        PeerView view = new(world, world.Players[0]);
        HashSet<int> ids = [.. Bodies()];
        long whole = 0;
        long rest = 0;
        int seconds = 60;

        for (int tick = 0; tick < SimTime.Ticks(seconds); tick += NetConfig.SnapshotInterval)
        {
            test.Run(NetConfig.SnapshotInterval);
            WorldFrame frame = view.Tell(world.Capture());
            known.Enqueue(frame);

            // What the players are known to have is as old as the way to them and back takes.
            if (known.Count > 4)
            {
                WorldFrame baseline = known.Dequeue();
                whole += SizeOf(frame, baseline);
                rest += SizeOf(Without(frame), Without(baseline));
            }
        }

        ids.Count.ShouldBe(everybody.Length);
        long rate = (whole - rest) / seconds;
        GD.Print($"The people of the town cost {rate} bytes a second for each player, everything else {rest / seconds}.");
        rate.ShouldBeInRange(100, 4000);

        IEnumerable<int> Bodies()
        {
            test.Run();
            return world.Story!.Life.People.Select(one => one.Body.Id);
        }

        WorldFrame Without(WorldFrame frame)
            => new(frame.Tick, frame.Entities.Where(entity => !ids.Contains(entity.Key)).ToDictionary());

        int SizeOf(WorldFrame frame, WorldFrame baseline)
        {
            Snapshot snapshot = new() { Tick = (uint)frame.Tick };
            codec.Encode(snapshot, frame, baseline, world.Players[0].Id);
            return snapshot.CalculateSize();
        }
    }

    private bool HasRoomAhead(Ground ground, FolkState state)
        => ground.Settle(state.Position + (Heading.Forward(state.Yaw) * 1.2f)) is Vector3 place && !ground.IsDeep(place) && MathF.Abs(place.Y - state.Position.Y) < 0.5f && !ground.Holds(place + new Vector3(0, 0.9f, 0), Tuning.PlayerRadius);

    private bool Sleeps(Routine routine, DayPart part)
        => routine.Rounds[part] is [{ Door: not null }];

    private IReadOnlyList<Vector3> Way(Footways ways, Vector3 from, Vector3 to)
    {
        for (int tick = 0; tick < SimTime.Ticks(120); tick++)
        {
            if (ways.Find(from, to) is { } way)
            {
                return way;
            }

            ways.Step();
        }

        return [];
    }

    private TestWorld Begin(StoryBeat beat, int party = 1)
    {
        TestWorld test = new(true, 7, shortcut.To(beat, WeaponId.Knife));

        for (int index = 0; index < party; index++)
        {
            test.World.Add($"Hero {index}", Appearance.Plain, shortcut.To(beat, WeaponId.Knife).Hero).ShouldNotBeNull();
        }

        return test;
    }
}
#endif
