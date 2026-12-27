namespace Markwardt.LingeringSky;

/// <summary>A face a player can pick: the measures its picture is painted by, in meters on the head. They are those of a woman's face; a man's eyes are painted narrower and his brows lower and heavier.</summary>
internal sealed record FaceStyle
{
    /// <summary>What the face is called.</summary>
    public required string Name { get; init; }

    /// <summary>How wide an eye is.</summary>
    public float EyeWide { get; init; } = 0.0386f;

    /// <summary>How far the upper lid rises above the middle of the eye.</summary>
    public float EyeHigh { get; init; } = 0.0122f;

    /// <summary>How far the lower lid drops below the middle of the eye.</summary>
    public float EyeLow { get; init; } = 0.011f;

    /// <summary>How much the outer corner of the eye is raised, as a slope; less than zero for an eye that droops.</summary>
    public float Tilt { get; init; } = 0.1f;

    /// <summary>How square the upper lid is: two for an arch, more for a lid that runs level.</summary>
    public float Round { get; init; } = 2.4f;

    /// <summary>How tall the iris is.</summary>
    public float Iris { get; init; } = 0.0248f;

    /// <summary>How heavy the lashes are, where one is the usual.</summary>
    public float Lash { get; init; } = 1;

    /// <summary>How far the inner end of the brow is above the middle of the eye.</summary>
    public float BrowLift { get; init; } = 0.0222f;

    /// <summary>How much the outer end of the brow is raised, as a slope.</summary>
    public float BrowTilt { get; init; } = 0.06f;

    /// <summary>How much the brow arches.</summary>
    public float BrowArch { get; init; } = 0.006f;

    /// <summary>How thick the brow is at its inner end.</summary>
    public float BrowThick { get; init; } = 0.0034f;

    /// <summary>How wide the mouth is.</summary>
    public float MouthWide { get; init; } = 0.053f;

    /// <summary>How far the corners of the mouth are raised above its middle; less than zero for a frown.</summary>
    public float Smile { get; init; } = 0.003f;

    /// <summary>How far the mouth stands open.</summary>
    public float Open { get; init; }

    /// <summary>How full the lips are, where one is the usual.</summary>
    public float Lips { get; init; } = 1;

    /// <summary>How rosy the cheeks are, from zero to one.</summary>
    public float Blush { get; init; } = 0.3f;

    /// <summary>How deeply the years have lined it, from zero to one.</summary>
    public float Lines { get; init; }

    /// <summary>How long ago a man with this face has shaved, from zero to one.</summary>
    public float Stubble { get; init; }

    /// <summary>How heavy a moustache a man with this face wears, from zero for none to one.</summary>
    public float Moustache { get; init; }

    /// <summary>How freckled the cheeks and the nose are, from zero to one.</summary>
    public float Freckles { get; init; }
}
