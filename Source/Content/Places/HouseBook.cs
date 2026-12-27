namespace Markwardt.LingeringSky;

/// <summary>Knows every home of the town by the number beside its door. There is no number seven.</summary>
internal sealed class HouseBook
{
    /// <summary>Lists the homes of every quarter.</summary>
    public HouseBook()
    {
        All = [.. new[] { new LaneHomes().All, new ShoreHomes().All, new ThreadHomes().All, new BacksHomes().All, new PlanksHomes().All }.SelectMany(quarter => quarter).OrderBy(home => home.Number)];
        homes = All.ToDictionary(home => home.Number);
    }

    private readonly Dictionary<int, Homestead> homes;

    /// <summary>Every home, by its number.</summary>
    public IReadOnlyList<Homestead> All { get; }

    /// <summary>Finds a home.</summary>
    /// <param name="number">The number beside its door.</param>
    /// <returns>The home, or null when no door has that number.</returns>
    public Homestead? Find(int number)
        => homes.GetValueOrDefault(number);

    /// <summary>Gets the number beside the door of a house.</summary>
    /// <param name="index">Which house it is on the map of the town, counted from zero.</param>
    /// <returns>The number. One is skipped, and nobody has ever said why.</returns>
    public int NumberOf(int index)
        => index < 6 ? index + 1 : index + 2;
}
