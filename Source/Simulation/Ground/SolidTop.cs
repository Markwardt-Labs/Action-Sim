namespace Markwardt.ActionSim;

/// <summary>The shape of the upper side of something solid.</summary>
internal enum SolidTop
{
    /// <summary>Level.</summary>
    Flat,

    /// <summary>Rising evenly along the solid's own X.</summary>
    Ramp,

    /// <summary>A roof whose ridge runs along the solid's own X.</summary>
    Gable
}
