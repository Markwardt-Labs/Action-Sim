namespace Markwardt.LingeringSky;

/// <summary>A thing of the story as the host keeps it.</summary>
/// <param name="id">The entity.</param>
/// <param name="kind">What it is.</param>
internal sealed class Prop(int id, PropKind kind)
{
    /// <summary>The entity.</summary>
    public int Id => id;

    /// <summary>The state the network carries.</summary>
    public PropState State { get; } = new() { Kind = kind };

    /// <summary>What happens when a player uses it, or null for nothing.</summary>
    public Action<Player>? Use { get; set; }

    /// <summary>Which players can, or null for all.</summary>
    public Func<Player, bool>? Can { get; set; }

    /// <summary>What a blow takes off it, given who struck and with which move, or null for one.</summary>
    public Func<Player, MoveDefinition, int>? Harm { get; set; }

    /// <summary>What happens when nothing is left of it, or null for nothing.</summary>
    public Action<Player>? Broken { get; set; }

    /// <summary>How many blows it took when it was whole.</summary>
    public int Whole { get; private set; }

    /// <summary>Whether it is left out when the stage is next set.</summary>
    public bool IsStale { get; set; }

    /// <summary>Brings it to another of its stages, unless it is there already.</summary>
    /// <param name="stage">Which.</param>
    /// <param name="tick">The tick.</param>
    public void Turn(int stage, int tick)
    {
        if (State.Stage != stage)
        {
            State.Stage = stage;
            State.Since = tick;
        }
    }

    /// <summary>Takes a blow.</summary>
    /// <param name="harm">What it takes off.</param>
    /// <param name="stages">Through how many stages blows take it until nothing is left of it.</param>
    /// <param name="tick">The tick.</param>
    public void Suffer(int harm, int stages, int tick)
    {
        Whole = Math.Max(Whole, State.Health);
        State.Health = Math.Max(State.Health - harm, 0);
        Turn(stages - (int)MathF.Ceiling(stages * State.Health / (float)Whole), tick);
    }
}
