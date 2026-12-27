namespace Markwardt.LingeringSky;

/// <summary>Everything about the light, the sky and the air of a place at one moment.</summary>
internal sealed record DayLight
{
    /// <summary>The color of the sky overhead.</summary>
    public Color Top { get; init; }

    /// <summary>The color of the sky halfway down.</summary>
    public Color Middle { get; init; }

    /// <summary>The color of the sky above the mist.</summary>
    public Color Low { get; init; }

    /// <summary>The color of the mist.</summary>
    public Color Mist { get; init; }

    /// <summary>The color of the mist toward the sun.</summary>
    public Color Glow { get; init; }

    /// <summary>The color of clouds in the light.</summary>
    public Color CloudLight { get; init; }

    /// <summary>The color of clouds in the shade.</summary>
    public Color CloudShade { get; init; }

    /// <summary>The color of the light that falls on everything.</summary>
    public Color Light { get; init; }

    /// <summary>How strong it is.</summary>
    public float Energy { get; init; } = 1;

    /// <summary>Where it comes from.</summary>
    public Vector3 LightWay { get; init; } = Vector3.Up;

    /// <summary>Where the sun stands in the sky.</summary>
    public Vector3 SunWay { get; init; } = Vector3.Up;

    /// <summary>How much of the sun is seen.</summary>
    public float Sun { get; init; }

    /// <summary>How much of the moon is seen.</summary>
    public float Moon { get; init; }

    /// <summary>How bright the stars are.</summary>
    public float Stars { get; init; }

    /// <summary>How much of the sky is clouds.</summary>
    public float Clouds { get; init; } = 0.5f;

    /// <summary>How far one sees, in meters.</summary>
    public float Reach { get; init; } = 200;

    /// <summary>Over how many meters above the water the mist thins out.</summary>
    public float Depth { get; init; } = 22;

    /// <summary>How thick the banks of mist are that drift over the water.</summary>
    public float Banks { get; init; } = 0.5f;

    /// <summary>How brightly the lamps shine.</summary>
    public float Lamps { get; init; }

    /// <summary>The color of the water where it is deep.</summary>
    public Color Deep { get; init; } = new(0.16f, 0.3f, 0.38f);

    /// <summary>The color of the water where it is shallow.</summary>
    public Color Shallow { get; init; } = new(0.4f, 0.55f, 0.5f);

    /// <summary>How much of all color has drained away.</summary>
    public float Drain { get; init; }

    /// <summary>How strong the wind is.</summary>
    public float Wind { get; init; } = 1;

    /// <summary>How thin the sky has become since the box is gone.</summary>
    public float Hollow { get; init; }

    /// <summary>How much of the sky is the void.</summary>
    public float Void { get; init; }

    /// <summary>How far cracks have run across the sky.</summary>
    public float Cracks { get; init; }

    /// <summary>How wide the sky stands open.</summary>
    public float Break { get; init; }

    /// <summary>How strongly mist pours upward.</summary>
    public float Pour { get; init; }

    /// <summary>How far the land across the water is folded.</summary>
    public float Folding { get; init; }

    /// <summary>How late reflections come.</summary>
    public float Lateness { get; init; }

    /// <summary>How strong the rings on the water are.</summary>
    public float Rings { get; init; }

    /// <summary>How much of the tune of the box shimmers in the air.</summary>
    public float Shimmer { get; init; }

    /// <summary>How much one is below the surface of the mere, though there is air.</summary>
    public float Drowned { get; init; }

    /// <summary>How far the sky is pressed in by what is about to break it. This and what follows is of the moment, and never gone over to.</summary>
    public float Strain { get; init; }

    /// <summary>The seconds since the sky was last struck or has burst, or less than zero.</summary>
    public float Wave { get; init; } = -1;

    /// <summary>How brightly the sky flashes as it bursts.</summary>
    public float Flash { get; init; }

    /// <summary>How hard the ground shakes.</summary>
    public float Tremor { get; init; }

    /// <summary>Goes over to another light.</summary>
    /// <param name="to">The other one.</param>
    /// <param name="share">How much of the way.</param>
    /// <param name="snap">How much of the way for the sky that breaks, which does not wait for the light to change.</param>
    /// <returns>The light in between.</returns>
    public DayLight Toward(DayLight to, float share, float? snap = null)
        => new()
        {
            Top = Top.Lerp(to.Top, share),
            Middle = Middle.Lerp(to.Middle, share),
            Low = Low.Lerp(to.Low, share),
            Mist = Mist.Lerp(to.Mist, share),
            Glow = Glow.Lerp(to.Glow, share),
            CloudLight = CloudLight.Lerp(to.CloudLight, share),
            CloudShade = CloudShade.Lerp(to.CloudShade, share),
            Light = Light.Lerp(to.Light, share),
            Energy = Mathf.Lerp(Energy, to.Energy, share),
            LightWay = Turned(LightWay, to.LightWay, share),
            SunWay = Turned(SunWay, to.SunWay, share),
            Sun = Mathf.Lerp(Sun, to.Sun, share),
            Moon = Mathf.Lerp(Moon, to.Moon, share),
            Stars = Mathf.Lerp(Stars, to.Stars, share),
            Clouds = Mathf.Lerp(Clouds, to.Clouds, share),
            Reach = Mathf.Lerp(Reach, to.Reach, share),
            Depth = Mathf.Lerp(Depth, to.Depth, share),
            Banks = Mathf.Lerp(Banks, to.Banks, share),
            Lamps = Mathf.Lerp(Lamps, to.Lamps, share),
            Deep = Deep.Lerp(to.Deep, share),
            Shallow = Shallow.Lerp(to.Shallow, share),
            Drain = Mathf.Lerp(Drain, to.Drain, share),
            Wind = Mathf.Lerp(Wind, to.Wind, share),
            Hollow = Mathf.Lerp(Hollow, to.Hollow, share),
            Void = Mathf.Lerp(Void, to.Void, share),
            Cracks = Mathf.Lerp(Cracks, to.Cracks, share),
            Break = Mathf.Lerp(Break, to.Break, snap ?? share),
            Pour = Mathf.Lerp(Pour, to.Pour, share),
            Folding = Mathf.Lerp(Folding, to.Folding, share),
            Lateness = Mathf.Lerp(Lateness, to.Lateness, share),
            Rings = Mathf.Lerp(Rings, to.Rings, share),
            Shimmer = Mathf.Lerp(Shimmer, to.Shimmer, share),
            Drowned = Mathf.Lerp(Drowned, to.Drowned, share)
        };

    private Vector3 Turned(Vector3 from, Vector3 to, float share)
    {
        Vector3 between = from.Lerp(to, share);
        return between.LengthSquared() > 0.0001f ? between.Normalized() : to;
    }
}
