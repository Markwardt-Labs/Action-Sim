namespace Markwardt.LingeringSky;

/// <summary>Whoever goes through a tournament together: one player, or two who fight side by side.</summary>
/// <param name="members">The players.</param>
internal sealed class Entrant(IEnumerable<Player> members)
{
    private readonly List<Player> present = [.. members];
    private int whole;
    private int parted;

    /// <summary>The players who are still there.</summary>
    public IReadOnlyList<Player> Members => present;

    /// <summary>Whether everyone has left.</summary>
    public bool IsGone => Members.Count == 0;

    /// <summary>Whether anybody is still on their feet.</summary>
    public bool IsStanding => Members.Any(member => member.State.IsAlive);

    /// <summary>How much of the health they began a fight with they have left together, from zero to one. Whoever has left in the meantime has none.</summary>
    public float Health => Members.Sum(member => member.State.IsAlive ? member.State.Health : 0) / (float)Math.Max(whole, 1);

    /// <summary>All the damage they have dealt so far, with that of somebody who has left.</summary>
    public int Dealt => parted + Members.Sum(member => member.State.Damage);

    /// <summary>Takes note of the health they begin a fight with.</summary>
    public void Brace()
        => whole = Members.Sum(member => member.State.MaxHealth);

    /// <summary>Goes on without somebody who leaves.</summary>
    /// <param name="player">The player, who may belong to others.</param>
    public void Part(Player player)
    {
        if (present.Remove(player))
        {
            parted += player.State.Damage;
        }
    }
}
