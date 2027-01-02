namespace Markwardt.LingeringSky;

/// <summary>Somebody who only lives in the town, on the round of their day: from stop to stop, in at a door and out again, and with a word for whoever turns to them.</summary>
/// <param name="routine">How they spend their days.</param>
/// <param name="body">Their body.</param>
/// <param name="ways">Finds their ways.</param>
/// <param name="random">What the length of their stops is drawn from.</param>
internal sealed class Passerby(Routine routine, Folk body, Footways ways, Random random)
{
    private readonly int fadeTicks = SimTime.Ticks(0.7f);
    private readonly int patience = SimTime.Ticks(70);
    private readonly int linger = SimTime.Ticks(1.2f);
    private readonly int turnTicks = SimTime.Ticks(4.2f);
    private readonly int retryTicks = SimTime.Ticks(5);
    private readonly int blockedTicks = SimTime.Ticks(2.5f);
    private readonly float yielding = 1.5f;
    private readonly float shoulder = 0.66f;
    private readonly float[] berths = [0.95f, 1.8f];
    private readonly float sight = 3.6f;
    private IReadOnlyList<RoutineStop> stops = [];
    private RoutineStop stop = new(Vector3.Zero, 0);
    private int at;
    private int skipped;
    private int until;
    private int fadedAt;
    private int blockedSince;
    private int minds;
    private bool isTogether;

    /// <summary>Who it is.</summary>
    public Townsfolk Who => routine.Who;

    /// <summary>How they spend their days.</summary>
    public Routine Routine => routine;

    /// <summary>Their body.</summary>
    public Folk Body => body;

    /// <summary>Where they are on their round.</summary>
    public PasserbyPhase Phase { get; private set; }

    /// <summary>The stop they are at or on the way to.</summary>
    public RoutineStop Stop => stop;

    /// <summary>Whether the door they go in at is missing today, so that they stay outside.</summary>
    public bool IsShutOut { get; set; }

    /// <summary>Whether a player can turn to them, which nobody can who is about to go through a door.</summary>
    public bool IsOpen => body.State.Faint == 0 && Phase is PasserbyPhase.Staying or PasserbyPhase.Going;

    /// <summary>Whether they can be seen at all.</summary>
    public bool IsOut => body.State.Faint < 100;

    /// <summary>Puts them somewhere on their round, as if they had been at it for a while.</summary>
    /// <param name="part">The part of the day.</param>
    /// <param name="tick">The tick.</param>
    public void Begin(DayPart part, int tick)
    {
        stops = routine.Rounds[part];
        at = 0;

        // Most people are where they spend most of their time.
        for (float drawn = random.NextSingle() * stops.Sum(place => place.Seconds); at < stops.Count - 1 && drawn > stops[at].Seconds; at++)
        {
            drawn -= stops[at].Seconds;
        }

        // Whoever would stand nowhere begins at the stop after that.
        for (int attempt = 1; attempt < stops.Count && (IsShut(stops[at]) || Settle(stops[at]) is null); attempt++)
        {
            at = (at + 1) % stops.Count;
        }

        stop = stops[at];
        body.Walk(0);
        body.State.Position = stop.Door ?? Settle(stop) ?? stop.Place;
        body.State.Yaw = body.Facing = stop.Yaw ?? body.State.Yaw;
        body.State.Faint = stop.Door is null ? 0 : 100;
        body.State.Look = 0;
        Phase = stop.Door is null ? PasserbyPhase.Staying : PasserbyPhase.Inside;
        Stay(tick, 0.1f + (0.8f * random.NextSingle()));
    }

    /// <summary>Takes up the round of another part of the day, once they are done with where they are.</summary>
    /// <param name="part">The part of the day.</param>
    public void Turn(DayPart part)
    {
        if (stops != routine.Rounds[part])
        {
            stops = routine.Rounds[part];
            at = -1;
        }
    }

    /// <summary>Advances them by one tick.</summary>
    /// <param name="tick">The tick.</param>
    /// <param name="others">Finds somebody else who lives in the town.</param>
    public void Step(int tick, Func<Townsfolk, Passerby?> others)
    {
        if (body.SpeaksUntil >= tick)
        {
            Hold(tick);
            return;
        }

        switch (Phase)
        {
            case PasserbyPhase.Staying:
                Meet(tick, others);
                Leave(tick);
                break;

            case PasserbyPhase.Inside:
                Leave(tick);
                break;

            case PasserbyPhase.Going when body.HasArrived:
                Arrive(tick);
                break;

            case PasserbyPhase.Going when body.State.Faint > 0:
                body.State.Faint = Math.Max(100 - ((tick - fadedAt) * 100 / fadeTicks), 0);
                break;

            case PasserbyPhase.Entering:
                body.State.Faint = Math.Min((tick - fadedAt) * 100 / fadeTicks, 100);

                if (body.State.Faint == 100)
                {
                    body.Walk(0);
                    Phase = PasserbyPhase.Inside;
                    Stay(tick, 0.7f + (0.6f * random.NextSingle()));
                }

                break;
        }
    }

    /// <summary>Has them stop for whoever turns to them.</summary>
    /// <param name="tick">The tick.</param>
    public void Hold(int tick)
    {
        body.Wait(tick + linger);
        until = Math.Max(until, tick + linger);
    }

    /// <summary>Goes around whoever stands on their way. Where there is no room for that they wait a little, and then they squeeze past, but never through somebody who is being spoken to.</summary>
    /// <param name="tick">The tick.</param>
    /// <param name="crowd">Where the others are, whether each is a player, and whether they are in a talk, which they cannot step aside from.</param>
    public void Mind(int tick, IReadOnlyList<(int Id, Vector3 Place, bool IsPlayer, bool IsBusy)> crowd)
    {
        // Also while they wait: one step taken between two looks would bring them through little by little.
        if (Phase != PasserbyPhase.Going || tick < minds || body.Next is not { } next)
        {
            return;
        }

        Vector3 here = body.State.Position;
        Vector3 way = Heading.Toward(here, next, Heading.Forward(body.State.Yaw));
        Vector3 right = Heading.Right(Heading.Of(way));

        foreach ((int id, Vector3 place, bool isPlayer, bool isBusy) in crowd)
        {
            Vector3 rest = Heading.Flat(place - here);
            float ahead = rest.Dot(way);
            float beside = rest.Dot(right);

            if (id == body.Id || ahead < 0.1f || ahead > yielding || MathF.Abs(beside) > shoulder || MathF.Abs(place.Y - here.Y) > 1.2f)
            {
                continue;
            }

            // Whoever stands where they were going will not go away for it, and being nearly there is enough, except for a seat.
            if (body.IsArriving && Heading.FlatDistance(place, next) < shoulder)
            {
                if (stop.IsExact)
                {
                    minds = tick + SimTime.Ticks(1.5f);
                }
                else
                {
                    body.Walk(0);
                }

                return;
            }

            // Two who stand together are passed on the far side of both.
            foreach (float off in berths.SelectMany(far => beside > 0 ? new[] { -far, far } : [far, -far]))
            {
                Vector3 around = place + (right * off);

                if (crowd.All(other => other.Id == body.Id || other.Id == id || Gap(here, around, other.Place) > shoulder) && ways.IsOpen(here, around) && body.Beyond is { } beyond && ways.IsOpen(around, beyond))
                {
                    body.Sidestep(around);
                    minds = tick + SimTime.Ticks(0.8f);
                    blockedSince = 0;
                    return;
                }
            }

            blockedSince = blockedSince == 0 ? tick : blockedSince;

            if (isBusy || (isPlayer && tick - blockedSince < blockedTicks))
            {
                body.Wait(tick + 15);
                return;
            }

            minds = tick + SimTime.Ticks(1.5f);
            blockedSince = 0;
            return;
        }

        blockedSince = 0;
    }

    /// <summary>Has them look at whoever comes near.</summary>
    /// <param name="players">The players.</param>
    public void Notice(IReadOnlyList<Player> players)
    {
        if (isTogether)
        {
            return;
        }

        Player? near = players.Where(player => player.State.IsAlive).MinBy(player => player.State.Position.DistanceTo(body.State.Position));
        body.State.Look = near is not null && near.State.Position.DistanceTo(body.State.Position) < sight ? near.Id : 0;
    }

    private void Stay(int tick, float share)
    {
        body.Habit = stop.Habit;
        until = tick + (stop.With is null ? SimTime.Ticks(stop.Seconds * share) : patience);
        isTogether = false;
        skipped = 0;
    }

    // Two who are to meet wait for each other, turn to each other once both are there and take turns.
    private void Meet(int tick, Func<Townsfolk, Passerby?> others)
    {
        if (stop.With is not { } with)
        {
            return;
        }

        bool isThere = others(with) is { Phase: PasserbyPhase.Staying } other && other.Stop.With == routine.Who && Heading.FlatDistance(other.Body.State.Position, body.State.Position) < 4;

        if (!isThere)
        {
            until = isTogether ? Math.Min(until, tick + linger) : until;
            body.Habit = stop.Habit;
            return;
        }

        Folk partner = others(with)!.Body;

        if (!isTogether)
        {
            isTogether = true;
            until = tick + SimTime.Ticks(stop.Seconds);
            body.State.Look = partner.Id;
        }

        body.Facing = Heading.Of(partner.State.Position - body.State.Position);
        body.Habit = tick / turnTicks % 2 == 0 == (routine.Who < with) ? FolkGesture.Talk : stop.Habit;
    }

    private void Leave(int tick)
    {
        // A round of a single stop is no round. They stay.
        if (stops.Count == 1 && at == 0)
        {
            return;
        }

        RoutineStop next = stops[(at + 1 + skipped) % stops.Count];
        bool isInside = Phase == PasserbyPhase.Inside;

        if (IsShut(next))
        {
            skipped++;
            return;
        }

        // The way is looked for as soon as they are there, and known by the time they go.
        if (ways.Find(isInside ? stop.Place : body.State.Position, next.Place) is not { } way || tick < until)
        {
            return;
        }

        if (way.Count == 0)
        {
            // What cannot be reached is left out, as if it had never been on the round.
            skipped++;

            if (skipped >= stops.Count)
            {
                skipped = 0;
                until = tick + retryTicks;
            }

            return;
        }

        IEnumerable<Vector3> corners = way.Take(way.Count - 1).Append(next.IsExact ? Before(next) : Settle(next) ?? next.Place);

        if (stop.IsExact && Phase == PasserbyPhase.Staying)
        {
            body.State.Position = Before(stop);
        }

        body.Gait = next.Gait;
        body.Habit = FolkGesture.Stand;
        body.State.Look = 0;
        body.Walk(routine.Pace, [.. isInside ? corners.Prepend(stop.Place) : corners]);
        at = (at + 1 + skipped) % stops.Count;
        stop = next;
        fadedAt = tick;
        isTogether = false;
        Phase = PasserbyPhase.Going;
    }

    private void Arrive(int tick)
    {
        body.State.Faint = 0;
        body.Facing = stop.Yaw ?? body.State.Yaw;

        if (stop.Door is { } door)
        {
            Phase = PasserbyPhase.Entering;
            fadedAt = tick;
            body.State.Look = 0;
            body.Walk(routine.Pace * 0.8f, door);
            return;
        }

        if (stop.IsExact)
        {
            body.State.Position = stop.Place;
        }

        Phase = PasserbyPhase.Staying;
        Stay(tick, 0.75f + (0.5f * random.NextSingle()));
    }

    private bool IsShut(RoutineStop place)
        => IsShutOut && place.Door is not null;

    // How near a way comes to somebody, unless they stand on another level.
    private float Gap(Vector3 from, Vector3 to, Vector3 place)
        => MathF.Abs(place.Y - from.Y) > 1.2f ? float.PositiveInfinity : Heading.Flat(Geometry3D.GetClosestPointToSegment(place with { Y = from.Y }, from, to with { Y = from.Y }) - place).Length();

    // Nobody climbs onto a seat to sit down on it.
    private Vector3 Before(RoutineStop seat)
        => seat.Place + (Heading.Forward(seat.Yaw ?? 0) * 0.25f);

    private Vector3? Settle(RoutineStop place)
        => place.IsExact ? place.Place : ways.Room(place.Place);
}
