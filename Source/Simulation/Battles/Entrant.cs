namespace Markwardt.LingeringSky;

/// <summary>Whoever goes through a tournament together: one player, or two who fight side by side.</summary>
/// <param name="members">The players.</param>
internal sealed class Entrant(IEnumerable<Player> members)
{
    /// <summary>The players who are still there.</summary>
    public List<Player> Members { get; } = [.. members];

    /// <summary>Whether everyone has left.</summary>
    public bool IsGone => Members.Count == 0;

    /// <summary>Whether anybody is still on their feet.</summary>
    public bool IsStanding => Members.Any(member => member.State.IsAlive);

    /// <summary>How much of their health they have left together, from zero to one.</summary>
    public float Health => IsGone ? 0 : Members.Sum(member => member.State.IsAlive ? member.State.Health : 0) / (float)Members.Sum(member => member.State.MaxHealth);
}
