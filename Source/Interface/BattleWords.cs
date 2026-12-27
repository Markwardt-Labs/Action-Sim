namespace Markwardt.LingeringSky;

/// <summary>What battle mode says about its rules, its clock and the stages of a tournament.</summary>
internal sealed class BattleWords
{
    private readonly TeamPalette teams = new();

    /// <summary>Writes a time that runs down the way a clock shows it.</summary>
    /// <param name="ticks">The ticks that are left.</param>
    /// <returns>Minutes and seconds.</returns>
    public string Clock(double ticks)
    {
        int seconds = Math.Max(0, (int)Math.Ceiling(ticks / SimTime.TicksPerSecond));
        return $"{seconds / 60}:{seconds % 60:00}";
    }

    /// <summary>Writes a length of time.</summary>
    /// <param name="seconds">The seconds.</param>
    /// <returns>The time in the unit that suits it.</returns>
    public string Span(int seconds)
        => seconds >= 120 ? $"{seconds / 60} minutes" : $"{seconds} seconds";

    /// <summary>Writes the goal of a battle.</summary>
    /// <param name="battle">The kind of battle.</param>
    /// <param name="goal">The goal.</param>
    /// <returns>The goal.</returns>
    public string Goal(BattleDefinition battle, int goal)
        => battle.Kind == BattleKind.Tournament ? $"{goal}" : goal == 0 ? "None" : $"{goal} points";

    /// <summary>Names a stage of a tournament.</summary>
    /// <param name="stage">The stage, counted from one.</param>
    /// <param name="last">The stage of the final.</param>
    /// <returns>The name.</returns>
    public string Stage(int stage, int last)
        => (last - stage) switch
        {
            0 => "Final",
            1 => "Semifinal",
            2 => "Quarterfinal",
            _ => $"Round {stage}"
        };

    /// <summary>Sums up how a battle is set up.</summary>
    /// <param name="battle">The kind of battle.</param>
    /// <param name="match">The rules.</param>
    /// <returns>The rules in a line, or nothing when there are none to speak of.</returns>
    public string Rules(BattleDefinition battle, MatchState match)
    {
        List<string> parts = [];

        if (battle.Kind == BattleKind.Teams)
        {
            parts.Add($"{match.Teams} teams");
        }

        if (battle.Kind == BattleKind.Tournament)
        {
            parts.Add(match.Partners > 1 ? "two against two" : "one against one");
            parts.Add(match.Goal > 1 ? $"first to win {match.Goal} fights" : "a single fight decides");
            parts.Add($"{Span(match.Time)} each");
        }
        else if (match.Time > 0)
        {
            parts.Add(Span(match.Time));
        }

        if (battle.Kind != BattleKind.Tournament && match.Goal > 0)
        {
            parts.Add($"first to {match.Goal} points");
        }

        if (match.HasMonsters)
        {
            parts.Add("monsters roam");
        }

        if (match.IsOpen)
        {
            parts.Add("every weapon and skill for all");
        }

        return string.Join(", ", parts);
    }

    /// <summary>Tells how a battle between players ended.</summary>
    /// <param name="world">The world as it is shown.</param>
    /// <returns>Who won, with the color of the team if there is one, or null for a battle nobody can win.</returns>
    public (string Text, Color? Tint)? Outcome(WorldView world)
    {
        MatchState match = world.Match;

        if (match.Kind == BattleKind.Rounds)
        {
            return null;
        }

        if (match.Kind == BattleKind.Tournament && world.Bouts is [.., { Winner: > 0 } final])
        {
            (int first, int second) = final.Winner == 1 ? (final.First, final.FirstPartner) : (final.Second, final.SecondPartner);
            return ($"{world.NamesOf(first, second)} {(first != 0 && second != 0 ? "are champions" : "is champion")}", null);
        }

        return match.Winner == 0 ? ("A draw", null) : match.Kind == BattleKind.Teams ? ($"{teams.Name(match.Winner)} wins", teams.Color(match.Winner)) : ($"{world.NameOf(match.Winner)} wins", null);
    }

    /// <summary>Tells what keeps a battle from being begun.</summary>
    /// <param name="battle">The kind of battle.</param>
    /// <param name="match">The rules.</param>
    /// <param name="players">The players.</param>
    /// <returns>What is missing, or null when it can be begun.</returns>
    public string? Obstacle(BattleDefinition battle, MatchState match, IReadOnlyList<PlayerState> players)
        => match.CanStart(battle, players) ? null : players.Count < battle.LeastPlayers ? $"{battle.Name} needs at least {battle.LeastPlayers} players" : "Everyone is on the same team";
}
