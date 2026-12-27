namespace Markwardt.LingeringSky;

/// <summary>What a player is doing. The numbers are sent.</summary>
internal enum PlayerAction
{
    /// <summary>Free to run, jump and start anything.</summary>
    Idle,

    /// <summary>Performing a move, whose id is the parameter.</summary>
    Move,

    /// <summary>Guarding.</summary>
    Guard,

    /// <summary>Rolling over the ground.</summary>
    Dodge,

    /// <summary>Sliding through the air.</summary>
    Slide,

    /// <summary>Casting a spell, whose id is the parameter.</summary>
    Cast,

    /// <summary>Using an item, whose command is the parameter.</summary>
    Item,

    /// <summary>Changing into the form that is the parameter.</summary>
    Transform,

    /// <summary>Reeling from a blow.</summary>
    Flinch,

    /// <summary>Thrown through the air.</summary>
    Tumble,

    /// <summary>Lying on the ground and getting up.</summary>
    Down,

    /// <summary>Out of health, waiting to be helped up.</summary>
    Fallen,

    /// <summary>Holding a blow back so that it builds up. The parameter is the move it was begun with.</summary>
    Charge,

    /// <summary>Listening to somebody or busy with something, and not free to move until the host lets go.</summary>
    Talk,

    /// <summary>Out of the battle and looking on, with no body in it.</summary>
    Watch,

    /// <summary>Standing on one's mark until the fight begins, which is when the action ends.</summary>
    Poise
}
