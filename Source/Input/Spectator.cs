namespace Markwardt.LingeringSky;

/// <summary>Picks whom somebody who only looks on follows: the one they turned to for as long as that one fights, and somebody else after that.</summary>
/// <param name="world">The world as it is shown.</param>
internal sealed class Spectator(WorldView world)
{
    /// <summary>The player who is followed, or zero while nobody fights.</summary>
    public int Watched { get; private set; }

    /// <summary>Looks for somebody else once the one who is followed is out of the fight.</summary>
    public void Refresh()
    {
        IReadOnlyList<int> fighters = Fighters();

        if (!fighters.Contains(Watched))
        {
            Watched = fighters.FirstOrDefault();
        }
    }

    /// <summary>Turns to another player.</summary>
    /// <param name="step">How many further along, or back when negative.</param>
    public void Turn(int step)
    {
        IReadOnlyList<int> fighters = Fighters();

        if (fighters.Count > 0)
        {
            int place = Enumerable.Range(0, fighters.Count).FirstOrDefault(index => fighters[index] == Watched, -1);
            Watched = fighters[Mathf.PosMod(place < 0 ? 0 : place + step, fighters.Count)];
        }
    }

    // In a tournament the bout that matters most comes first and those who fight each other follow one another. Otherwise it goes by team and score.
    private IReadOnlyList<int> Fighters()
    {
        if (world.Match.Phase == MatchPhase.Results && world.Match.Kind == BattleKind.Tournament)
        {
            return world.Match.Winner != 0 ? [world.Match.Winner] : [];
        }

        if (world.Match.Kind == BattleKind.Tournament)
        {
            return [.. world.Bouts.Where(bout => bout.IsOn).Reverse().SelectMany(bout => new[] { bout.First, bout.Second, bout.FirstPartner, bout.SecondPartner }).Where(id => id != 0)];
        }

        int team = Side.Of(world.Self?.Side ?? 0).Team;
        return [.. world.Scores.Where(line => !line.State.IsWatching).OrderBy(line => team != 0 && Side.Of(line.State.Side).Team != team).Select(line => line.Id)];
    }
}
