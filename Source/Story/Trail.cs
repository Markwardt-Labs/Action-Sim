namespace Markwardt.LingeringSky;

/// <summary>The way a hero came lately, for whoever walks after them: a hero has found around the water and the houses already.</summary>
internal sealed class Trail
{
    private readonly List<Vector3> places = [];
    private readonly float gap = 1;
    private readonly float leap = 12;
    private readonly float tallest = 0.9f;
    private readonly float near = 8;
    private readonly int most = 90;

    /// <summary>Notes where the hero is.</summary>
    /// <param name="place">The last dry place the hero stood on.</param>
    public void Step(Vector3 place)
    {
        if (places.Count > 0 && places[^1].DistanceTo(place) > leap)
        {
            places.Clear();
        }

        if (places.Count == 0 || places[^1].DistanceTo(place) >= gap)
        {
            places.Add(place);
        }

        if (places.Count > most)
        {
            places.RemoveAt(0);
        }
    }

    /// <summary>Gets the way from somebody to the hero.</summary>
    /// <param name="from">Where they are.</param>
    /// <param name="behind">How far behind the hero it ends.</param>
    /// <returns>The corners of the way, or nothing when they are not beside it or cannot walk it.</returns>
    public Vector3[] From(Vector3 from, float behind)
    {
        int end = places.Count - (int)MathF.Round(behind / gap);
        int start = Enumerable.Range(0, places.Count).OrderBy(index => places[index].DistanceTo(from)).FirstOrDefault();

        if (start >= end || places[start].DistanceTo(from) > near)
        {
            return [];
        }

        Vector3[] way = [.. places[(start + 1)..end]];
        return way.Zip(way.Skip(1)).Any(pair => MathF.Abs(pair.First.Y - pair.Second.Y) > tallest) ? [] : way;
    }
}
