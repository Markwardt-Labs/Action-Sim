namespace Markwardt.LingeringSky;

/// <summary>
/// The Stair from Low Street up to the Crook: a paved way between kerbs, with two short flights on each of its legs and a round landing
/// wherever it turns, so that every piece meets the next at any angle.
/// </summary>
/// <param name="map">The map of the town.</param>
internal sealed class StairPlan(TownMap map)
{
    private readonly float width = 2.5f;
    private readonly float round = 1.95f;
    private readonly float joint = 1.48f;
    private readonly float foot = 1.6f;
    private readonly float head = 0.4f;
    private readonly float steepness = 2.9f;
    private readonly float lift = 0.05f;
    private readonly float sunk = 0.34f;

    /// <summary>Slopes the land below it evenly and sinks it a little, so that it never shows through the stones.</summary>
    /// <param name="land">The land.</param>
    public void Grade(LandShaper land)
    {
        Outline line = new(map.Stair, false);
        (float low, float high) = Ends(land.Height);
        land.Shape((place, height) =>
        {
            (float distance, float along) = line.Nearest(place);
            float share = Math.Clamp((along - foot) / (line.Length - foot - head), 0, 1);
            float below = sunk * land.Ease((along - foot - 0.4f) / 1.4f) * land.Ease((line.Length - head - 0.4f - along) / 1.4f) * land.Ease((2.2f - distance) / 0.7f);
            return along <= 0.01f || along >= line.Length - 0.01f ? height : Mathf.Lerp(Mathf.Lerp(low, high, share), height, land.Ease((distance - 1.7f) / 4.5f)) - below;
        });
    }

    /// <summary>Lays its stones.</summary>
    /// <param name="terrain">The land.</param>
    /// <returns>The flights, the level stretches between them and the landings.</returns>
    public IEnumerable<Deck> Lay(Terrain terrain)
    {
        IReadOnlyList<Vector2> points = map.Stair;
        (float low, float high) = Ends(place => terrain.Height(place.X, place.Y));
        float whole = Enumerable.Range(0, points.Count - 1).Sum(index => points[index].DistanceTo(points[index + 1])) - foot - head;
        float passed = 0;
        float level = low + lift;

        for (int leg = 0; leg + 1 < points.Count; leg++)
        {
            bool isFirst = leg == 0;
            bool isLast = leg + 2 == points.Count;
            Vector2 way = (points[leg + 1] - points[leg]).Normalized();
            float length = points[leg].DistanceTo(points[leg + 1]);
            passed += length - (isFirst ? foot : 0) - (isLast ? head : 0);
            float next = Mathf.Lerp(low, high, passed / whole) + lift;
            float start = isFirst ? foot : joint;
            float end = length - (isLast ? head : joint);
            float half = (next - level) * 0.5f;
            float run = half * steepness;
            float rest = (end - start - (run * 2)) / 3;
            float at = start;
            Vector3 On(float along, float height)
                => new(points[leg].X + (way.X * along), height, points[leg].Y + (way.Y * along));

            foreach ((float reach, float rise) in new[] { (rest, 0), (run, half), (rest, 0), (run, half), (rest, 0) })
            {
                yield return new Deck(On(at, level), On(at + reach, level + rise), width, rise > 0 ? DeckKind.Steps : DeckKind.Stone) { Depth = 0.7f, HasKerb = true };
                at += reach;
                level += rise;
            }

            if (!isLast)
            {
                Vector2 onward = (way + (points[leg + 2] - points[leg + 1]).Normalized()).Normalized();
                Vector3 middle = On(length, level + 0.012f);
                Vector3 aside = new Vector3(onward.X, 0, onward.Y) * round;
                yield return new Deck(middle - aside, middle + aside, round * 2, DeckKind.Landing) { Depth = 0.7f };
            }
        }
    }

    private (float Low, float High) Ends(Func<Vector2, float> height)
    {
        Outline line = new(map.Stair, false);
        return (height(line.At(foot).Place), height(line.At(line.Length - head).Place));
    }
}
