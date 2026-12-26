namespace Markwardt.ActionSim;

/// <summary>Somebody of the story as the host keeps them.</summary>
/// <param name="id">The entity.</param>
/// <param name="who">Who it is.</param>
internal sealed class Folk(int id, Townsfolk who)
{
    private readonly Queue<Vector3> path = new();
    private float pace;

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

    /// <summary>Which way they look when nobody speaks to them.</summary>
    public float Facing { get; set; }

    /// <summary>Whether they are left out when the stage is next set.</summary>
    public bool IsStale { get; set; }

    /// <summary>When they are gone at the latest, or zero when they stay.</summary>
    public int LeavesAt { get; set; }

    /// <summary>Until when they do what the line they are saying asks for.</summary>
    public int SpeaksUntil { get; set; }

    /// <summary>Whether they are on their way somewhere.</summary>
    public bool IsWalking => path.Count > 0;

    /// <summary>Whether they stay as they are while they speak, because they sit, lie or have their hands full.</summary>
    public bool IsSettled => Habit.IsSettled;

    /// <summary>Sends them along a path.</summary>
    /// <param name="speed">How fast, in meters a second.</param>
    /// <param name="places">The corners of the path.</param>
    public void Walk(float speed, params Vector3[] places)
    {
        path.Clear();
        pace = speed;

        foreach (Vector3 place in places)
        {
            path.Enqueue(place);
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
        if (path.TryPeek(out Vector3 next))
        {
            Vector3 way = Heading.Flat(next - State.Position);
            float step = pace * SimTime.Delta;
            Do(FolkGesture.Stand, tick);

            if (way.Length() <= step)
            {
                State.Position = ground.Settle(next + new Vector3(0, 0.6f, 0));
                Facing = State.Yaw;
                path.Dequeue();
            }
            else
            {
                Vector3 place = State.Position + (way.Normalized() * step);
                State.Position = place with { Y = ground.Floor(place + new Vector3(0, 0.2f, 0), 0.6f) };
                State.Yaw = Heading.Turn(State.Yaw, Heading.Of(way), 9 * SimTime.Delta);
            }
        }
        else if (tick > SpeaksUntil)
        {
            Do(Habit, tick);
            State.Yaw = Heading.Turn(State.Yaw, Facing, 4 * SimTime.Delta);
        }

        StateCodec<FolkState>.Round(State);
    }
}
