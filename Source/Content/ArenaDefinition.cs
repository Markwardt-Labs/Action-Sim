namespace Markwardt.LingeringSky;

/// <summary>A round floor battles are fought on.</summary>
/// <param name="Scene">The place it is.</param>
/// <param name="Name">The name shown to players.</param>
/// <param name="Radius">How far it reaches.</param>
/// <param name="Room">The most players it is meant for.</param>
/// <param name="Monsters">The most monsters that enter it at once.</param>
/// <param name="Courts">The courts bouts are held on. The first one lies in the middle and overlaps the others, so it is only used by itself.</param>
internal sealed record ArenaDefinition(SceneId Scene, string Name, float Radius, int Room, int Monsters, IReadOnlyList<Court> Courts);
