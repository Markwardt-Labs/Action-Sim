namespace Markwardt.LingeringSky;

/// <summary>
/// The timetable of the people who only live in the town. Everybody makes a round of their own for each part of the day, and none
/// is as long as another, so the town never looks the same twice. Every quarter has a book of its own.
/// </summary>
/// <param name="town">Knows where everything is.</param>
/// <param name="plan">The plan of the town.</param>
internal sealed class RoutineBook(TownGuide town, ScenePlan plan)
{
    /// <summary>Everybody's round, in the order of their numbers.</summary>
    public IReadOnlyList<Routine> All { get; } = [.. new QuarterBook[] { new LaneBook(town, plan), new HillBook(town, plan), new ShoreBook(town, plan), new ThreadBook(town, plan), new BacksBook(town, plan), new PlanksBook(town, plan) }.SelectMany(book => book.Write()).OrderBy(routine => routine.Who)];
}
