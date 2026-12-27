namespace Markwardt.LingeringSky;

/// <summary>What someone sees of a match, as a test says it is.</summary>
/// <param name="Self">The own player, or null.</param>
/// <param name="SelfPosition">Where the own player's feet are.</param>
/// <param name="Targets">Everyone the own player can aim at.</param>
internal sealed record FakeSight(PlayerState? Self, Vector3 SelfPosition, IReadOnlyList<TargetInfo> Targets) : IBattleSight;
