namespace Markwardt.LingeringSky;

/// <summary>Every arena of battle mode, from the smallest to the largest.</summary>
internal sealed class ArenaBook
{
    /// <summary>All arenas.</summary>
    public IReadOnlyList<ArenaDefinition> All { get; } =
    [
        new(SceneId.Plaza, "The Plaza", Tuning.ArenaRadius, 8, 14, [new(Vector2.Zero, Tuning.ArenaRadius), new(new Vector2(-9.6f, 0), 9), new(new Vector2(9.6f, 0), 9)]),
        new(SceneId.Forecourt, "The Forecourt", 28, 16, 24, [new(Vector2.Zero, 15), new(new Vector2(17.6f, 0), 10), new(new Vector2(0, 17.6f), 10), new(new Vector2(-17.6f, 0), 10), new(new Vector2(0, -17.6f), 10)]),
        new(SceneId.GreatCourt, "The Great Court", 38, 32, 36, [new(Vector2.Zero, 17), .. Enumerable.Range(0, 8).Select(index => new Court(Vector2.Right.Rotated(MathF.Tau * index / 8) * 27.4f, 10))])
    ];

    /// <summary>Gets an arena.</summary>
    /// <param name="scene">Which place, which may be a number off the network.</param>
    /// <returns>The arena, or null when no battle is fought there.</returns>
    public ArenaDefinition? Find(SceneId scene)
        => All.FirstOrDefault(arena => arena.Scene == scene);

    /// <summary>Finds the arena for a number of players.</summary>
    /// <param name="players">How many players there are.</param>
    /// <param name="wanted">The arena that is asked for, counted from the smallest.</param>
    /// <returns>The one that is asked for, or the smallest one that has room when that one has not.</returns>
    public ArenaDefinition Pick(int players, int wanted)
        => All.Skip(Math.Clamp(wanted, 0, All.Count - 1)).FirstOrDefault(arena => arena.Room >= players) ?? All[^1];
}
