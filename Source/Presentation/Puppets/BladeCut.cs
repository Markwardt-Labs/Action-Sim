namespace Markwardt.LingeringSky;

/// <summary>How a blade is cut: flat in the middle, with a dark inlay that carries a strip of light, and falling off to an edge on either side.</summary>
/// <param name="Foot">How far above the hand it starts.</param>
/// <param name="Length">How far above the hand its point is.</param>
/// <param name="Wide">How far it reaches to either side, along it from its foot at zero to its point at one.</param>
/// <param name="Deep">How far it reaches to the front and to the back.</param>
/// <param name="Flat">How much of its width is flat, as a share of it.</param>
/// <param name="Fades">Where along it the inlay starts to run out into a point, and where it ends.</param>
/// <param name="Steel">The paint of its edges.</param>
/// <param name="Inlay">The paint of the inlay.</param>
/// <param name="Strip">The paint of the strip of light.</param>
/// <param name="Shines">From where to where above the hand the strip runs.</param>
/// <param name="Bright">How far the strip reaches to either side.</param>
internal sealed record BladeCut(float Foot, float Length, Profile Wide, Profile Deep, float Flat, (float From, float To) Fades, Paint Steel, Paint Inlay, Paint Strip, (float From, float To) Shines, float Bright);
