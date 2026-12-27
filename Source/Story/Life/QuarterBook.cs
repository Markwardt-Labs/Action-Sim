namespace Markwardt.LingeringSky;

/// <summary>
/// The timetable of one quarter of the town, and what it is written with. Stops are on lanes, squares, walks and doorsteps; the ways
/// between them are left to be found on the ground.
/// </summary>
/// <param name="town">Knows where everything is.</param>
/// <param name="plan">The plan of the town.</param>
internal abstract class QuarterBook(TownGuide town, ScenePlan plan)
{
    /// <summary>Knows where everything is.</summary>
    protected TownGuide Town => town;

    /// <summary>Writes the rounds of everybody who lives there.</summary>
    /// <returns>The rounds.</returns>
    public abstract IReadOnlyList<Routine> Write();

    /// <summary>Writes the rounds of one person. A round of a single stop is where they stay for all of that part of the day.</summary>
    /// <param name="who">Who.</param>
    /// <param name="pace">How fast they walk, in meters a second.</param>
    /// <param name="day">What they say on an ordinary day.</param>
    /// <param name="fair">What they say at the fair.</param>
    /// <param name="morning">The stops until eleven. A stop at a house that is not there any more is null and left out.</param>
    /// <param name="midday">The stops until two.</param>
    /// <param name="afternoon">The stops until half past five.</param>
    /// <param name="evening">The stops from then on.</param>
    /// <param name="feast">The stops at the fair.</param>
    /// <returns>The rounds.</returns>
    protected Routine Round(Townsfolk who, float pace, TalkId day, TalkId fair, IReadOnlyList<RoutineStop?> morning, IReadOnlyList<RoutineStop?> midday, IReadOnlyList<RoutineStop?> afternoon, IReadOnlyList<RoutineStop?> evening, IReadOnlyList<RoutineStop?> feast)
        => new(who, pace, day, fair, new Dictionary<DayPart, IReadOnlyList<RoutineStop>>
        {
            [DayPart.Morning] = Known(morning),
            [DayPart.Midday] = Known(midday),
            [DayPart.Afternoon] = Known(afternoon),
            [DayPart.Evening] = Known(evening),
            [DayPart.Fair] = Known(feast)
        });

    /// <summary>Stops at a place on the land.</summary>
    /// <param name="x">Its place to the east.</param>
    /// <param name="z">Its place to the south.</param>
    /// <param name="seconds">For how long.</param>
    /// <param name="habit">What they do there.</param>
    /// <param name="toward">What they look at, as X and Z, or null for the way they came.</param>
    /// <param name="gait">What they do with their hands on the way there.</param>
    /// <returns>The stop.</returns>
    protected RoutineStop At(float x, float z, float seconds, FolkGesture habit = FolkGesture.Stand, (float X, float Z)? toward = null, FolkGesture gait = FolkGesture.Stand)
        => At(town.On(x, z), seconds, habit, toward, gait);

    /// <summary>Stops at a place of any height.</summary>
    /// <param name="place">The place.</param>
    /// <param name="seconds">For how long.</param>
    /// <param name="habit">What they do there.</param>
    /// <param name="toward">What they look at, as X and Z, or null for the way they came.</param>
    /// <param name="gait">What they do with their hands on the way there.</param>
    /// <returns>The stop.</returns>
    protected RoutineStop At(Vector3 place, float seconds, FolkGesture habit, (float X, float Z)? toward, FolkGesture gait)
        => new(place, seconds) { Habit = habit, Gait = gait, Yaw = toward is { } seen ? town.Look(place, new Vector3(seen.X, 0, seen.Z)) : null };

    /// <summary>Stops before a house, a little beside its door.</summary>
    /// <param name="number">The number of the house.</param>
    /// <param name="seconds">For how long.</param>
    /// <param name="habit">What they do there.</param>
    /// <param name="gait">What they do with their hands on the way there.</param>
    /// <returns>The stop, or null when no house has that number.</returns>
    protected RoutineStop? Step(int number, float seconds, FolkGesture habit, FolkGesture gait = FolkGesture.Stand)
        => town.House(number) is { } house ? new RoutineStop(house.Doorstep(1.3f, 1.2f), seconds) { Habit = habit, Gait = gait, Yaw = house.FacingYaw + (habit == FolkGesture.Sweep ? 0.9f : 0) } : null;

    /// <summary>Stops along the front of a house or on its porch, where most of what is made in town is made.</summary>
    /// <param name="number">The number of the house.</param>
    /// <param name="aside">How far along the wall from the door.</param>
    /// <param name="seconds">For how long.</param>
    /// <param name="habit">What they do there.</param>
    /// <param name="isInward">Whether they turn to the wall, where the work is, instead of away from it.</param>
    /// <returns>The stop, or null when no house has that number.</returns>
    protected RoutineStop? Front(int number, float aside, float seconds, FolkGesture habit, bool isInward = false)
        => town.House(number) is { } house ? new RoutineStop(house.Doorstep(house.IsOnStilts ? 0.75f : 1.25f, aside), seconds) { Habit = habit, Yaw = house.FacingYaw + (isInward ? MathF.PI : 0) } : null;

    /// <summary>Stops inside a house that stands open, at the wall across from its door.</summary>
    /// <param name="number">The number of the house.</param>
    /// <param name="x">The place along its ridge.</param>
    /// <param name="depth">How far from its middle toward that wall.</param>
    /// <param name="seconds">For how long.</param>
    /// <param name="habit">What they do there.</param>
    /// <returns>The stop, or null when no house has that number.</returns>
    protected RoutineStop? Inside(int number, float x, float depth, float seconds, FolkGesture habit)
        => town.House(number) is { } house ? new RoutineStop(house.At(x, 0, -house.Front * depth), seconds) { Habit = habit, Yaw = house.FacingYaw + MathF.PI } : null;

    /// <summary>Goes in at the door of a house and stays out of sight.</summary>
    /// <param name="number">The number of the house.</param>
    /// <param name="seconds">For how long.</param>
    /// <param name="gait">What they do with their hands on the way there.</param>
    /// <returns>The stop, or null when no house has that number.</returns>
    protected RoutineStop? Home(int number, float seconds, FolkGesture gait = FolkGesture.Stand)
        => town.House(number) is { } house ? new RoutineStop(house.Doorstep(1), seconds) { Gait = gait, Yaw = house.FacingYaw + MathF.PI, Door = house.Doorstep(0.1f) } : null;

    /// <summary>Sits down on a bench.</summary>
    /// <param name="x">The place of the bench to the east.</param>
    /// <param name="z">The place of the bench to the south.</param>
    /// <param name="along">How far from its middle toward its left end.</param>
    /// <param name="seconds">For how long.</param>
    /// <returns>The stop.</returns>
    protected RoutineStop Seat(float x, float z, float along, float seconds)
    {
        Fixture bench = town.Near(FixtureKind.Bench, x, z);
        return new RoutineStop(town.SeatOn(bench, along), seconds) { Habit = FolkGesture.Sit, Yaw = bench.Yaw, IsExact = true };
    }

    /// <summary>Tends a bed of the gardens, on the side the lane is on.</summary>
    /// <param name="x">The place of the bed to the east.</param>
    /// <param name="z">The place of the bed to the south.</param>
    /// <param name="seconds">For how long.</param>
    /// <returns>The stop.</returns>
    protected RoutineStop Bed(float x, float z, float seconds)
    {
        Fixture bed = town.Near(FixtureKind.Bed, x, z);
        Vector3 place = bed.At(0.8f, 0, 1.5f);
        return new RoutineStop(town.On(place.X, place.Z), seconds) { Habit = FolkGesture.Garden, Yaw = bed.Yaw + MathF.PI };
    }

    /// <summary>Stops at something that stands about, and turns to it.</summary>
    /// <param name="kind">What it is.</param>
    /// <param name="x">Its place to the east.</param>
    /// <param name="z">Its place to the south.</param>
    /// <param name="left">How far to its left they stand.</param>
    /// <param name="ahead">How far before it they stand.</param>
    /// <param name="seconds">For how long.</param>
    /// <param name="habit">What they do there.</param>
    /// <param name="gait">What they do with their hands on the way there.</param>
    /// <returns>The stop.</returns>
    protected RoutineStop Beside(FixtureKind kind, float x, float z, float left, float ahead, float seconds, FolkGesture habit, FolkGesture gait = FolkGesture.Stand)
    {
        Fixture thing = town.Near(kind, x, z);
        Vector3 place = thing.At(left, 0, ahead);
        return new RoutineStop(place, seconds) { Habit = habit, Gait = gait, Yaw = town.Look(place, thing.Place) };
    }

    /// <summary>Meets somebody on the land. The two stand half a pace to either side of the place, whichever of them comes first.</summary>
    /// <param name="who">Who.</param>
    /// <param name="with">Whom they meet.</param>
    /// <param name="x">The place to the east.</param>
    /// <param name="z">The place to the south.</param>
    /// <param name="seconds">How long they talk.</param>
    /// <param name="habit">What they do while they listen.</param>
    /// <param name="gait">What they do with their hands on the way there.</param>
    /// <returns>The stop.</returns>
    protected RoutineStop Meet(Townsfolk who, Townsfolk with, float x, float z, float seconds, FolkGesture habit, FolkGesture gait = FolkGesture.Stand)
        => Meet(who, with, town.On(x, z), seconds, habit, gait);

    /// <summary>Meets somebody at a place of any height.</summary>
    /// <param name="who">Who.</param>
    /// <param name="with">Whom they meet.</param>
    /// <param name="place">The place.</param>
    /// <param name="seconds">How long they talk.</param>
    /// <param name="habit">What they do while they listen.</param>
    /// <param name="gait">What they do with their hands on the way there.</param>
    /// <returns>The stop.</returns>
    protected RoutineStop Meet(Townsfolk who, Townsfolk with, Vector3 place, float seconds, FolkGesture habit, FolkGesture gait = FolkGesture.Stand)
    {
        int side = who < with ? 1 : -1;
        return new RoutineStop(place + new Vector3(0.55f * side, 0, 0), seconds) { Habit = habit, Gait = gait, Yaw = side * MathF.PI * -0.5f, With = with };
    }

    /// <summary>Stops on the walks over the water.</summary>
    /// <param name="x">The place to the east.</param>
    /// <param name="z">The place to the south.</param>
    /// <param name="seconds">For how long.</param>
    /// <param name="habit">What they do there.</param>
    /// <param name="toward">What they look at, as X and Z, or null for the way they came.</param>
    /// <returns>The stop.</returns>
    protected RoutineStop Walk(float x, float z, float seconds, FolkGesture habit, (float X, float Z)? toward = null)
        => At(Over(x, z), seconds, habit, toward, FolkGesture.Stand);

    /// <summary>Finds a place on the walks over the water.</summary>
    /// <param name="x">The place to the east.</param>
    /// <param name="z">The place to the south.</param>
    /// <returns>The place on the boards.</returns>
    protected Vector3 Over(float x, float z)
        => town.OnPlanks(x, z);

    /// <summary>Leans on the nearest rail over the water, on the side that has boards.</summary>
    /// <param name="x">The place to the east.</param>
    /// <param name="z">The place to the south.</param>
    /// <param name="seconds">For how long.</param>
    /// <returns>The stop, or null when there is no rail.</returns>
    protected RoutineStop? Lean(float x, float z, float seconds)
    {
        Vector3 near = new(x, 0, z);
        Run? rail = plan.Runs.Where(run => run.Kind == RunKind.Rail && Heading.FlatDistance(run.Points[0], run.Points[^1]) > 1.6f).MinBy(run => Heading.FlatDistance(run.Points[0].Lerp(run.Points[^1], 0.5f), near));

        if (rail is null)
        {
            return null;
        }

        Vector3 way = Heading.Flat(rail.Points[^1] - rail.Points[0]);
        Vector3 place = rail.Points[0] + (way * Math.Clamp(Heading.Flat(near - rail.Points[0]).Dot(way) / way.LengthSquared(), 0.3f, 0.7f));
        Vector3 inward = new Vector3(way.Z, 0, -way.X).Normalized() * 0.52f;
        inward = plan.Decks.Any(deck => deck.Solids().Any(solid => solid.Covers(solid.Local(place.X + inward.X, place.Z + inward.Z)))) ? inward : -inward;
        return new RoutineStop(Over(place.X + inward.X, place.Z + inward.Z), seconds) { Habit = FolkGesture.Lean, Yaw = Heading.Of(-inward) };
    }

    private IReadOnlyList<RoutineStop> Known(IReadOnlyList<RoutineStop?> stops)
        => [.. stops.OfType<RoutineStop>()];
}
