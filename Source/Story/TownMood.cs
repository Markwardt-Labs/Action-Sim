namespace Markwardt.LingeringSky;

/// <summary>The state a place is in, which decides its sky and its light. The numbers are sent.</summary>
internal enum TownMood
{
    /// <summary>An ordinary day. The hour decides the light.</summary>
    Ordinary,

    /// <summary>The evening of the fair, with lanterns from the Crook to the Landing.</summary>
    Fair,

    /// <summary>The sky is broken and mist pours upward.</summary>
    Broken,

    /// <summary>The box is gone, and the town comes apart.</summary>
    Hollow,

    /// <summary>Between the worlds.</summary>
    Void
}
