namespace Markwardt.LingeringSky;

/// <summary>How one of the people who only live in the town spend their days: a round for each part of the day, made again and again.</summary>
/// <param name="Who">Who.</param>
/// <param name="Pace">How fast they walk, in meters a second.</param>
/// <param name="Day">What they say on an ordinary day.</param>
/// <param name="Fair">What they say at the fair.</param>
/// <param name="Rounds">The stops of each round, in order.</param>
internal sealed record Routine(Townsfolk Who, float Pace, TalkId Day, TalkId Fair, IReadOnlyDictionary<DayPart, IReadOnlyList<RoutineStop>> Rounds);
