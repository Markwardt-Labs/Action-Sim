namespace Markwardt.LingeringSky;

/// <summary>Every kind of battle.</summary>
internal sealed class BattleBook
{
    /// <summary>All kinds in the order of their numbers.</summary>
    public IReadOnlyList<BattleDefinition> All { get; } =
    [
        new()
        {
            Kind = BattleKind.Rounds,
            Name = "Monster Rounds",
            Text = "Everyone together against waves of monsters, and a boss at the end."
        },
        new()
        {
            Kind = BattleKind.FreeForAll,
            Name = "Free for All",
            Text = "Everyone for themselves. The best score when time is up wins.",
            LeastPlayers = 2,
            IsVersus = true,
            OffersMonsters = true,
            Times = [300, 180, 600],
            Goals = [0, 1000, 2000, 3000],
            Tonics = 2,
            Ethers = 1
        },
        new()
        {
            Kind = BattleKind.Teams,
            Name = "Team Battle",
            Text = "Teams against each other. Teammates cannot harm each other.",
            LeastPlayers = 2,
            IsVersus = true,
            OffersMonsters = true,
            Times = [300, 180, 600],
            Goals = [0, 2000, 4000, 8000],
            Tonics = 2,
            Ethers = 1
        },
        new()
        {
            Kind = BattleKind.Tournament,
            Name = "Tournament",
            Text = "Bouts on courts of their own. Whoever loses is out, until one is left as champion.",
            LeastPlayers = 2,
            IsVersus = true,
            TimeName = "Time for a fight",
            Times = [90, 60, 150],
            GoalName = "Fights to win",
            Goals = [1, 2, 3],
            Tonics = 1,
            Ethers = 1
        }
    ];

    /// <summary>Gets a kind of battle.</summary>
    /// <param name="kind">Which kind, which may be a number off the network.</param>
    /// <returns>The kind, or the first one when there is no such kind.</returns>
    public BattleDefinition this[BattleKind kind] => (int)kind >= 0 && (int)kind < All.Count ? All[(int)kind] : All[0];
}
