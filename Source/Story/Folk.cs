namespace Markwardt.LingeringSky;

/// <summary>Somebody of the story as the host keeps them.</summary>
/// <param name="id">The entity.</param>
/// <param name="who">Who it is.</param>
internal sealed class Folk(int id, Townsfolk who)
{
    private readonly Queue<Vector3> path = new();
    private readonly float nearly = 1.7f;
    private readonly float deepest = 0.6f;
    private Vector3? detour;
    private int waitsUntil;
    private bool isWaiting;
    private float pace;
    private Vector3 lost;

    /// <summary>The entity.</summary>
    public int Id => id;

    /// <summary>The state the network carries.</summary>
    public FolkState State { get; } = new() { Who = who };

    /// <summary>What happens when a player turns to them, or null for nothing.</summary>
    public Action<Player>? Use { get; set; }

    /// <summary>Which players can, or null for all.</summary>
    public Func<Player, bool>? Can { get; set; }

    /// <summary>What they do when nobody speaks to them.</summary>
    public FolkGesture Habit { get; set; }

    /// <summary>What they do with their hands on the way somewhere.</summary>
    public FolkGesture Gait { get; set; }

    /// <summary>Which way they look when nobody speaks to them.</summary>
    public float Facing { get; set; }

    /// <summary>Whether they are left out when the stage is next set.</summary>
    public bool IsStale { get; set; }

    /// <summary>When they are gone at the latest, or zero when they stay.</summary>
    public int LeavesAt { get; set; }

    /// <summary>Until when they do what the line they are saying asks for.</summary>
    public int SpeaksUntil { get; set; }

    /// <summary>Whether they only live in the town and have no part in the story, whose scenes leave them alone.</summary>
    public bool IsPasserby { get; set; }

    /// <summary>How near a player has to be to be told of them, or null when everybody always is.</summary>
    public float? Reach { get; init; }

    /// <summary>Whether they are on their way somewhere and not standing still for a moment.</summary>
    public bool IsWalking => path.Count > 0 && !isWaiting;

    /// <summary>Whether they have got where they were going.</summary>
    public bool HasArrived => path.Count == 0;

    /// <summary>The next place on their way, or null when they have got where they were going.</summary>
    public Vector3? Next => detour ?? (path.TryPeek(out Vector3 next) ? next : null);

    /// <summary>The first corner of their way that is not right before their feet, or null when they have got where they were going.</summary>
    public Vector3? Beyond => path.Count == 0 ? null : path.Cast<Vector3?>().FirstOrDefault(place => Heading.FlatDistance(State.Position, place!.Value) >= nearly) ?? path.Last();

    /// <summary>Whether the next place on their way is where it ends.</summary>
    public bool IsArriving => path.Count == 1 && detour is null;

    /// <summary>Whether they stay as they are while they speak, because they sit, lie or have their hands full.</summary>
    public bool IsSettled => Habit.IsSettled;

    /// <summary>Sends them along a path.</summary>
    /// <param name="speed">How fast, in meters a second.</param>
    /// <param name="places">The corners of the path.</param>
    public void Walk(float speed, params Vector3[] places)
    {
        path.Clear();
        detour = null;
        isWaiting = false;
        waitsUntil = 0;
        pace = speed;

        foreach (Vector3 place in places)
        {
            path.Enqueue(place);
        }
    }

    /// <summary>Leads them around something on their way.</summary>
    /// <param name="place">The place beside it.</param>
    public void Sidestep(Vector3 place)
    {
        detour = place;

        // What lies this side of it would make them turn back.
        while (path.Count > 1 && Heading.FlatDistance(State.Position, path.Peek()) < nearly)
        {
            path.Dequeue();
        }
    }

    /// <summary>Has them stand still on their way for a while.</summary>
    /// <param name="until">The tick at which they go on.</param>
    public void Wait(int until)
    {
        waitsUntil = until;

        if (path.Count > 0 && !isWaiting)
        {
            isWaiting = true;
            Facing = State.Yaw;
        }
    }

    /// <summary>Changes what they do.</summary>
    /// <param name="gesture">What.</param>
    /// <param name="tick">The tick.</param>
    public void Do(FolkGesture gesture, int tick)
    {
        if (State.Gesture != gesture)
        {
            State.Gesture = gesture;
            State.GestureStart = tick;
        }
    }

    /// <summary>Advances them by one tick.</summary>
    /// <param name="ground">The ground they are on.</param>
    /// <param name="tick">The tick.</param>
    public void Step(Ground ground, int tick)
    {
        isWaiting = isWaiting && tick < waitsUntil;
        Vector3 exact = State.Position;

        if (!isWaiting && Next is { } next)
        {
            // Slow steps at a slant are finer than what the network carries, and would be rounded away one by one.
            exact += lost;
            Vector3 way = Heading.Flat(next - exact);
            float step = pace * SimTime.Delta;
            Do(Gait, tick);

            if (way.Length() <= step)
            {
                exact = ground.Settle(next + new Vector3(0, 0.6f, 0));
                Facing = State.Yaw;

                if (detour is null)
                {
                    path.Dequeue();
                }

                detour = null;
            }
            else
            {
                Vector3 place = exact + (way.Normalized() * step);
                float floor = ground.Floor(place + new Vector3(0, 0.2f, 0), 0.6f);

                // Between two walks there may be a crack, which nobody falls through who has found this way.
                exact = Reach is not null && (ground.IsDeep(place) || place.Y - floor > deepest) ? place : place with { Y = floor };
                State.Yaw = Heading.Turn(State.Yaw, Heading.Of(way), 9 * SimTime.Delta);
            }
        }
        else if (tick > SpeaksUntil)
        {
            Do(isWaiting ? Gait : Habit, tick);
            State.Yaw = Heading.Turn(State.Yaw, Facing, 4 * SimTime.Delta);
        }

        State.Position = exact;
        StateCodec<FolkState>.Round(State);
        lost = Heading.Flat(exact - State.Position);
    }
}
