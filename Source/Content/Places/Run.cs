namespace Markwardt.LingeringSky;

/// <summary>A run of wall, hedge or fence from point to point.</summary>
/// <param name="Kind">What it is.</param>
/// <param name="Points">Its corners, at the height of its upper side.</param>
/// <param name="Height">How far it goes down from there.</param>
/// <param name="Thickness">How thick it is.</param>
internal sealed record Run(RunKind Kind, IReadOnlyList<Vector3> Points, float Height, float Thickness)
{
    /// <summary>Gets everything about it that stands in the way.</summary>
    /// <returns>The solids.</returns>
    public IEnumerable<Solid> Solids()
    {
        for (int index = 0; index + 1 < Points.Count; index++)
        {
            Vector3 from = Points[index];
            Vector3 to = Points[index + 1];
            Vector3 way = Heading.Flat(to - from);
            Vector3 middle = (from + to) * 0.5f;
            yield return new Solid
            {
                Middle = new Vector2(middle.X, middle.Z),
                Half = new Vector2((way.Length() * 0.5f) + (Thickness * 0.5f), Thickness * 0.5f),
                Yaw = MathF.Atan2(-way.Z, way.X),
                Bottom = MathF.Min(from.Y, to.Y) - Height,
                Top = MathF.Max(from.Y, to.Y),
                Surface = Kind switch { RunKind.Hedge or RunKind.Fence => Surface.Grass, RunKind.Rail => Surface.Wood, _ => Surface.Stone },
                IsLow = Kind is RunKind.Garden or RunKind.Fence or RunKind.Hedge or RunKind.Rail
            };
        }
    }
}
