namespace Markwardt.LingeringSky;

/// <summary>
/// Whom a player stands with. Players harm each other when they are in the same ring and not in the same team, so the number alone
/// tells every machine who strikes whom, whatever is being fought over.
/// </summary>
/// <param name="Ring">What the player fights in, or zero for nothing, where nobody harms anybody.</param>
/// <param name="Team">Whom the player fights beside, or zero for nobody in particular.</param>
internal readonly record struct Side(int Ring, int Team)
{
    private static readonly int teams = 64;

    /// <summary>Reads the side out of the number it is sent as.</summary>
    /// <param name="code">The number.</param>
    /// <returns>The side.</returns>
    public static Side Of(int code)
        => new(code / teams, code % teams);

    /// <summary>The side as the number that is sent.</summary>
    public int Code => (Ring * teams) + Team;

    /// <summary>Tells whether the blows of one side land on the other.</summary>
    /// <param name="other">The other side.</param>
    /// <returns>Whether they do.</returns>
    public bool Opposes(Side other)
        => Ring > 0 && Ring == other.Ring && Team != other.Team;
}
