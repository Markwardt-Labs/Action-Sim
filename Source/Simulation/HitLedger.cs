namespace Markwardt.LingeringSky;

/// <summary>Remembers whom the blows of one action have struck, so that each blow touches each victim once.</summary>
internal sealed class HitLedger
{
    private readonly HashSet<(int Hit, int Victim)> struck = [];
    private int action = -1;

    /// <summary>Notes that a blow strikes a victim.</summary>
    /// <param name="actionStart">When the action the blow belongs to began.</param>
    /// <param name="hit">The place of the blow among those of the action.</param>
    /// <param name="victim">The victim.</param>
    /// <returns>Whether the blow had not struck that victim yet.</returns>
    public bool Mark(int actionStart, int hit, int victim)
    {
        if (action != actionStart)
        {
            action = actionStart;
            struck.Clear();
        }

        return struck.Add((hit, victim));
    }
}
