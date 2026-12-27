namespace Markwardt.LingeringSky;

/// <summary>A picture that is taken of a place.</summary>
/// <param name="Name">The name of the file.</param>
/// <param name="Scene">The place.</param>
/// <param name="Hour">The hour of the day.</param>
/// <param name="Eye">Where the camera is.</param>
/// <param name="Target">What it looks at.</param>
[ExcludeFromCodeCoverage]
internal sealed record PlaceView(string Name, SceneId Scene, float Hour, Vector3 Eye, Vector3 Target)
{
    /// <summary>The state the town is in.</summary>
    public TownMood Mood { get; init; }

    /// <summary>What has gone wrong there.</summary>
    public Signs Signs { get; init; }

    /// <summary>How wide the picture is, in degrees from top to bottom.</summary>
    public float Fov { get; init; } = 58;

    /// <summary>Where a hero stands for scale, or null for none.</summary>
    public Vector3? Hero { get; init; }
}
