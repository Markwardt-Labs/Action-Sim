namespace Markwardt.LingeringSky;

/// <summary>A kind of battle: what it is called and what the leader can set for it.</summary>
internal sealed record BattleDefinition
{
    /// <summary>Which kind this is.</summary>
    public required BattleKind Kind { get; init; }

    /// <summary>The name shown to players.</summary>
    public required string Name { get; init; }

    /// <summary>What it is about, in a sentence.</summary>
    public required string Text { get; init; }

    /// <summary>The least players it can be begun with.</summary>
    public int LeastPlayers { get; init; } = 1;

    /// <summary>Whether players can harm each other in it.</summary>
    public bool IsVersus { get; init; }

    /// <summary>Whether the leader may let monsters in.</summary>
    public bool OffersMonsters { get; init; }

    /// <summary>What the time limit is about.</summary>
    public string TimeName { get; init; } = "Time";

    /// <summary>The time limits the leader picks from, in seconds, the usual one first. None when there is no limit.</summary>
    public IReadOnlyList<int> Times { get; init; } = [];

    /// <summary>What the goal is about.</summary>
    public string GoalName { get; init; } = "First to";

    /// <summary>The goals the leader picks from, the usual one first. Zero stands for no goal. None when there is nothing to pick.</summary>
    public IReadOnlyList<int> Goals { get; init; } = [];

    /// <summary>The tonics everyone starts with, and gets back with every fall in a battle for the best score.</summary>
    public int Tonics { get; init; } = Tuning.Tonics;

    /// <summary>The ethers everyone starts with, and gets back with every fall in a battle for the best score.</summary>
    public int Ethers { get; init; } = Tuning.Ethers;
}
