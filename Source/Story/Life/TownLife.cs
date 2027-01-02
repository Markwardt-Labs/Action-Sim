namespace Markwardt.LingeringSky;

/// <summary>
/// Keeps the people going who only live in the town. It asks nothing of the scripts and tells them nothing: whether anybody is
/// about, and which round they make, follows from the state of the story alone, so any part of it can be begun by itself.
/// </summary>
/// <param name="world">The world.</param>
/// <param name="story">The story.</param>
internal sealed class TownLife(World world, StoryDirector story)
{
    private readonly float fadeTicks = 34;
    private readonly float leap = 0.4f;
    private readonly float flight = 5.2f;
    private readonly int flightTicks = SimTime.Ticks(5);
    private readonly int noticeTicks = 12;
    private readonly float reach = 95;
    private readonly List<Passerby> people = [];
    private readonly List<(int Id, Vector3 Place, bool IsPlayer, bool IsBusy)> crowd = [];
    private readonly Random random = new(11);
    private RoutineBook? book;
    private Footways? ways;
    private DayPart part;
    private TownMood mood;
    private float hour;
    private bool isDoorless;

    /// <summary>Everybody who is about, whether they can be seen or are behind their doors.</summary>
    public IReadOnlyList<Passerby> People => people;

    private StoryState State => story.State;

    private bool IsOrdinary => world.Scene == SceneId.Town && State.Scene == SceneId.Town && State.Beat <= StoryBeat.Breach && State.Mood is TownMood.Ordinary or TownMood.Fair && !State.Signs.HasFlag(Signs.Gauges);

    private DayPart Part => State.Mood == TownMood.Fair ? DayPart.Fair : State.Hour switch
    {
        < 11 => DayPart.Morning,
        < 14 => DayPart.Midday,
        < 17.5f => DayPart.Afternoon,
        _ => DayPart.Evening
    };

    /// <summary>Advances everybody by one tick.</summary>
    public void Step()
    {
        if (!IsOrdinary)
        {
            Leave();
            return;
        }

        if (people.Count == 0)
        {
            Settle();
        }
        else if ((MathF.Abs(State.Hour - hour) > leap || State.Mood != mood) && State.Darkness(world.Tick, fadeTicks) >= 1)
        {
            // Time has leapt while nobody saw it, and everybody has gone on with their day.
            Begin();
        }

        hour = State.Hour;
        mood = State.Mood;

        if (isDoorless != State.Signs.HasFlag(Signs.NoDoor))
        {
            Lock();
        }

        if (Part != part)
        {
            part = Part;

            foreach (Passerby one in people)
            {
                one.Turn(part);
            }
        }

        ways?.Step();
        Gather();

        foreach (Passerby one in people)
        {
            one.Mind(world.Tick, crowd);
            one.Step(world.Tick, Find);
            one.Body.State.Verb = one.IsOpen ? Verb.Talk : Verb.None;

            if ((world.Tick + one.Body.Id) % noticeTicks == 0)
            {
                one.Notice(world.Players);
            }
        }
    }

    /// <summary>Forgets everybody, when the story jumps to another part and has taken them off the stage. They are out again on the next tick that is an ordinary one.</summary>
    public void Reset()
        => people.Clear();

    /// <summary>Finds somebody who is about.</summary>
    /// <param name="who">Who.</param>
    /// <returns>Them, or null when they are not.</returns>
    public Passerby? Find(Townsfolk who)
        => people.Find(one => one.Who == who);

    private void Settle()
    {
        ScenePlan plan = world.Content.Places.Plan(SceneId.Town)!;
        book ??= new RoutineBook(new TownGuide(plan, world.Ground), plan);
        ways ??= new Footways(plan, world.Ground);

        foreach (Routine routine in book.All)
        {
            Folk body = new(world.NewId(), routine.Who) { IsPasserby = true, Reach = reach };
            Passerby one = new(routine, body, ways, random);
            body.State.Scene = SceneId.Town;
            body.Use = player =>
            {
                one.Hold(world.Tick);
                story.Talks.Begin(State.Mood == TownMood.Fair ? routine.Fair : routine.Day, player, body.Id);
            };
            people.Add(one);
            story.Add(body);
        }

        Begin();
    }

    private void Begin()
    {
        part = Part;
        Lock();

        foreach (Passerby one in people)
        {
            one.Begin(part, world.Tick);
        }
    }

    // On a day on which a house has no door, whoever lives in it stays out.
    private void Lock()
    {
        isDoorless = State.Signs.HasFlag(Signs.NoDoor);
        Vector3 door = new TownGuide(world.Content.Places.Plan(SceneId.Town)!, world.Ground).DoorlessHouse.Doorstep(0.1f);

        foreach (Passerby one in people)
        {
            one.IsShutOut = isDoorless && one.Routine.Rounds.Values.Any(round => round.Any(stop => stop.Door == door));
        }
    }

    // Everybody who can be walked into.
    private void Gather()
    {
        crowd.Clear();

        foreach (Player player in world.Players.Where(player => player.State.IsAlive && player.State.Riding == 0))
        {
            crowd.Add((player.Id, player.State.Position, true, player.State.Action == PlayerAction.Talk));
        }

        foreach (Folk somebody in story.Folk.Where(somebody => somebody.State.Faint < 100))
        {
            crowd.Add((somebody.Id, somebody.State.Position, false, false));
        }
    }

    // When the sky breaks they run for the nearest door. For any other reason, such as another place, they are simply not there.
    private void Leave()
    {
        if (people.Count == 0)
        {
            return;
        }

        bool isFlight = world.Scene == SceneId.Town && State.Beat == StoryBeat.Breach;

        foreach (Passerby one in people)
        {
            Folk body = one.Body;

            if (isFlight && one.IsOut)
            {
                body.Use = null;
                body.IsPasserby = false;
                body.LeavesAt = world.Tick + flightTicks;
                body.Gait = FolkGesture.Stand;
                body.State.Verb = Verb.None;
                body.State.Look = 0;
                body.Walk(flight, Shelter(body.State.Position));
            }
            else
            {
                story.Remove(body);
            }
        }

        people.Clear();
    }

    // The nearest door one can run straight to, or else the nearest of all.
    private Vector3 Shelter(Vector3 from)
    {
        Vector3[] doors = [.. story.Stage.Plan.Buildings.Where(house => MathF.Abs(house.Place.Y - from.Y) < 3).Select(house => house.Doorstep(0.5f)).OrderBy(door => Heading.FlatDistance(door, from)).Take(6)];
        return doors.Where(door => ways?.IsOpen(from, door) ?? false).DefaultIfEmpty(doors.Length > 0 ? doors[0] : from).First();
    }
}
