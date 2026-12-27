namespace Markwardt.LingeringSky;

/// <summary>The shape of a roof whose ridge, where it has one, runs along its own X.</summary>
internal enum RoofShape
{
    /// <summary>Two slopes that meet in a ridge.</summary>
    Gable,

    /// <summary>A gable whose tips lean back.</summary>
    HalfHip,

    /// <summary>Four slopes, or a pyramid where it is no longer than it is deep.</summary>
    Hip,

    /// <summary>Two slopes on each side, the lower one steep.</summary>
    Gambrel,

    /// <summary>Two slopes on all four sides, the lower ones steep.</summary>
    Mansard,

    /// <summary>A short slope in front and a long one behind that comes far down.</summary>
    Saltbox,

    /// <summary>A round back like that of a barrel.</summary>
    Barrel,

    /// <summary>The hull of a boat with its keel up.</summary>
    Hull,

    /// <summary>One slope that falls toward the front.</summary>
    Shed,

    /// <summary>A pointed cap over something round.</summary>
    Cone,

    /// <summary>Two slopes whose ridge runs toward the front, so that the gable shows there.</summary>
    Cross,

    /// <summary>Nothing but a lid that sheds the rain.</summary>
    Flat
}
