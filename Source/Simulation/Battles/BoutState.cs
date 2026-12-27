namespace Markwardt.LingeringSky;

/// <summary>A bout of a tournament as the network carries it.</summary>
internal sealed class BoutState : IEntityState
{
    /// <summary>The stage of the tournament it belongs to, counted from one.</summary>
    public int Stage { get; set; }

    /// <summary>Its place in the stage, counted from zero. The winners of two that follow each other meet in the next stage.</summary>
    public int Number { get; set; }

    /// <summary>How far it is.</summary>
    public BoutPhase Phase { get; set; }

    /// <summary>When the stage it is in began.</summary>
    public int PhaseStart { get; set; }

    /// <summary>When that ends, at the latest.</summary>
    public int PhaseEnd { get; set; }

    /// <summary>The court it is fought on, counted from one, or zero.</summary>
    public int Court { get; set; }

    /// <summary>The first player of the first side, or zero.</summary>
    public int First { get; set; }

    /// <summary>The second player of the first side, or zero.</summary>
    public int FirstPartner { get; set; }

    /// <summary>The first player of the second side, or zero.</summary>
    public int Second { get; set; }

    /// <summary>The second player of the second side, or zero.</summary>
    public int SecondPartner { get; set; }

    /// <summary>The fights the first side has won.</summary>
    public int FirstWins { get; set; }

    /// <summary>The fights the second side has won.</summary>
    public int SecondWins { get; set; }

    /// <summary>Which side won, one or two, or zero while that is open.</summary>
    public int Winner { get; set; }

    /// <summary>Whether it was decided without a fight, because there was nobody on the other side.</summary>
    public bool IsFree { get; set; }

    /// <summary>Whether somebody is on their court.</summary>
    public bool IsOn => Phase is BoutPhase.Ready or BoutPhase.Fight or BoutPhase.Over;

    /// <inheritdoc />
    public void Pass(FieldStream stream)
    {
        Stage = stream.Whole(Stage);
        Number = stream.Whole(Number);
        Phase = (BoutPhase)stream.Whole((int)Phase);
        PhaseStart = stream.Whole(PhaseStart);
        PhaseEnd = stream.Whole(PhaseEnd);
        Court = stream.Whole(Court);
        First = stream.Whole(First);
        FirstPartner = stream.Whole(FirstPartner);
        Second = stream.Whole(Second);
        SecondPartner = stream.Whole(SecondPartner);
        FirstWins = stream.Whole(FirstWins);
        SecondWins = stream.Whole(SecondWins);
        Winner = stream.Whole(Winner);
        IsFree = stream.Truth(IsFree);
    }

    /// <summary>Tells which side of the bout a player is on.</summary>
    /// <param name="player">The player.</param>
    /// <returns>One or two, or zero for neither.</returns>
    public int SideOf(int player)
        => player == 0 ? 0 : player == First || player == FirstPartner ? 1 : player == Second || player == SecondPartner ? 2 : 0;
}
