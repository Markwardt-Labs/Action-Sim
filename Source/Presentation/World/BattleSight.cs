namespace Markwardt.LingeringSky;

/// <summary>What someone in a match can see of it: themselves and whom they could aim at.</summary>
internal interface IBattleSight
{
    /// <summary>The own player, or null before the host has told of it.</summary>
    PlayerState? Self { get; }

    /// <summary>Where the own player's feet are.</summary>
    Vector3 SelfPosition { get; }

    /// <summary>Everyone the own player can aim at.</summary>
    IReadOnlyList<TargetInfo> Targets { get; }
}
