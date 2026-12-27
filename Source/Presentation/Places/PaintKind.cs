namespace Markwardt.LingeringSky;

/// <summary>Which of the paints of a place a part of it is shown with.</summary>
internal enum PaintKind
{
    /// <summary>Everything built.</summary>
    Scenery,

    /// <summary>The land, painted by its maps.</summary>
    Ground,

    /// <summary>Land without maps, painted by its corners.</summary>
    Soil,

    /// <summary>Leaves and reeds.</summary>
    Foliage,

    /// <summary>Grass near the eye.</summary>
    Grass,

    /// <summary>Pictures of trees and shrubs far away.</summary>
    Crowns,

    /// <summary>Still water.</summary>
    Mere,

    /// <summary>Water that runs.</summary>
    Stream,

    /// <summary>Globes of water.</summary>
    Globe,

    /// <summary>Banks of mist.</summary>
    Mist,

    /// <summary>The smoke of chimneys.</summary>
    Smoke
}
