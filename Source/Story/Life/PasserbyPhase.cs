namespace Markwardt.LingeringSky;

/// <summary>Where somebody is on the round they make through the town.</summary>
internal enum PasserbyPhase
{
    /// <summary>At one of its stops.</summary>
    Staying,

    /// <summary>On the way to the next one.</summary>
    Going,

    /// <summary>Going in at a door.</summary>
    Entering,

    /// <summary>Behind it, out of sight.</summary>
    Inside
}
