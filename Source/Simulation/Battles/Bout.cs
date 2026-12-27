namespace Markwardt.LingeringSky;

/// <summary>A bout as the host keeps it: the state the network carries and who fights it.</summary>
/// <param name="id">The entity.</param>
/// <param name="stage">The stage of the tournament, counted from one.</param>
/// <param name="number">Its place in the stage, counted from zero.</param>
internal sealed class Bout(int id, int stage, int number)
{
    /// <summary>The entity.</summary>
    public int Id => id;

    /// <summary>The state the network carries.</summary>
    public BoutState State { get; } = new() { Stage = stage, Number = number };

    /// <summary>The first side, or null while it is not known, or when there is none.</summary>
    public Entrant? First { get; private set; }

    /// <summary>The second side, or null while it is not known, or when there is none.</summary>
    public Entrant? Second { get; private set; }

    /// <summary>Who won, once that is decided.</summary>
    public Entrant? Winner => State.Winner switch { 1 => First, 2 => Second, _ => null };

    /// <summary>The damage each side had dealt when the fight began, which tells how much it did in it.</summary>
    public (int First, int Second) Dealt { get; set; }

    /// <summary>Everyone in it.</summary>
    public IReadOnlyList<Player> Fighters => [.. First?.Members ?? [], .. Second?.Members ?? []];

    /// <summary>Puts somebody on one of the two sides.</summary>
    /// <param name="side">Which side, one or two.</param>
    /// <param name="entrant">Who.</param>
    public void Seat(int side, Entrant? entrant)
    {
        (First, Second) = side == 1 ? (entrant, Second) : (First, entrant);
        Tell();
    }

    /// <summary>Writes down who is still there, after somebody has left.</summary>
    public void Tell()
    {
        State.First = First?.Members.ElementAtOrDefault(0)?.Id ?? 0;
        State.FirstPartner = First?.Members.ElementAtOrDefault(1)?.Id ?? 0;
        State.Second = Second?.Members.ElementAtOrDefault(0)?.Id ?? 0;
        State.SecondPartner = Second?.Members.ElementAtOrDefault(1)?.Id ?? 0;
    }
}
