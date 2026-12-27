namespace Markwardt.LingeringSky;

/// <summary>Tells how wide the things are that are carried in both arms, which is how far apart the hands are that carry them.</summary>
internal sealed class Armful
{
    private readonly float usual = 0.2f;

    /// <summary>Gets how far each hand is from the middle of a thing.</summary>
    /// <param name="kind">The thing.</param>
    /// <returns>The distance on a body as large as the skeleton, in meters.</returns>
    public float Half(PropKind kind)
        => kind switch
        {
            PropKind.Loaf or PropKind.LampGlass or PropKind.Knife => 0.1f,
            PropKind.MusicBox or PropKind.Doll or PropKind.Top or PropKind.Lantern => 0.11f,
            PropKind.Key or PropKind.Glint or PropKind.Lamp or PropKind.Drop => 0.08f,
            PropKind.Parcel or PropKind.OarBlade or PropKind.Slate => 0.15f,
            PropKind.Tray => 0.24f,
            _ => usual
        };
}
