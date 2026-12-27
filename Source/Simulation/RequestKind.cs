namespace Markwardt.LingeringSky;

/// <summary>What a player asks of the host besides fighting. The numbers are sent, so new ones go at the end.</summary>
internal enum RequestKind
{
    /// <summary>Nothing.</summary>
    None,

    /// <summary>To answer a talk. The value is which answer.</summary>
    Choose,

    /// <summary>To take a weapon in hand. The value is which.</summary>
    Hold,

    /// <summary>To take up a charm, or to put it away. The value is which.</summary>
    Wear,

    /// <summary>To change clothes. The value is what into.</summary>
    Dress,

    /// <summary>To say whether the place the story is in can be seen yet. The value is one once it can, and zero before.</summary>
    See,

    /// <summary>To train another skill for the battle. The value is which.</summary>
    Learn,

    /// <summary>To join a team. The value is which, counted from one.</summary>
    Team,

    /// <summary>To set the kind of battle. The value is which. This and all that follow are for the leader.</summary>
    Battle,

    /// <summary>To set the time limit. The value is in seconds.</summary>
    Time,

    /// <summary>To set the goal. The value is the score or the fights to win.</summary>
    Goal,

    /// <summary>To let monsters into the battle or to keep them out. The value is one or zero.</summary>
    Monsters,

    /// <summary>To set how many teams there are. The value is the number.</summary>
    Teams,

    /// <summary>To set how many fight side by side in a tournament. The value is the number.</summary>
    Partners,

    /// <summary>To give everyone every ability, or only their own. The value is one or zero.</summary>
    Open,

    /// <summary>To set the arena. The value is which, counted from the smallest.</summary>
    Arena,

    /// <summary>To end the battle and return to the lobby.</summary>
    Stop,

    /// <summary>To say whether the player's hero is made and ready for the story. The value is one once it is, and zero to go on making it, which only a party that still gathers waits for.</summary>
    Ready
}
