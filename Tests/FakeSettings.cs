namespace Markwardt.LingeringSky;

/// <summary>Settings kept in memory only, so that a test neither reads nor changes those of whoever runs it.</summary>
internal sealed class FakeSettings : ISettingsStore
{
    /// <inheritdoc />
    public string Name { get; set; } = "Tester";

    /// <inheritdoc />
    public Appearance Look { get; set; } = Appearance.Plain;

    /// <inheritdoc />
    public int Port { get; set; } = 27999;

    /// <inheritdoc />
    public string Address { get; set; } = "127.0.0.1";

    /// <inheritdoc />
    public GameMode Mode { get; set; }

    /// <inheritdoc />
    public float Master { get; set; } = 0.5f;

    /// <inheritdoc />
    public float Music { get; set; } = 0.5f;

    /// <inheritdoc />
    public float Effects { get; set; } = 0.5f;

    /// <inheritdoc />
    public float Ambience { get; set; } = 0.5f;

    /// <inheritdoc />
    public float Interface { get; set; } = 0.5f;

    /// <inheritdoc />
    public float Voices { get; set; } = 0.5f;

    /// <inheritdoc />
    public bool IsQuietInBackground { get; set; }

    /// <inheritdoc />
    public float Sensitivity { get; set; } = 1;

    /// <inheritdoc />
    public float MouseSensitivity { get; set; } = 1;

    /// <inheritdoc />
    public bool InvertsTurn { get; set; }

    /// <inheritdoc />
    public bool InvertsLook { get; set; }

    /// <inheritdoc />
    public float DeadZone { get; set; } = 0.25f;

    /// <inheritdoc />
    public string Bindings { get; set; } = "";

    /// <inheritdoc />
    public float CameraShake { get; set; } = 1;

    /// <inheritdoc />
    public bool IsTargetFollowed { get; set; } = true;

    /// <inheritdoc />
    public TextPace TextPace { get; set; } = TextPace.Normal;

    /// <inheritdoc />
    public bool HasHints { get; set; } = true;

    /// <inheritdoc />
    public bool IsDevMode { get; set; }

    /// <inheritdoc />
    public ScreenMode ScreenMode { get; set; }

    /// <inheritdoc />
    public Vector2I WindowSize { get; set; } = new(1600, 900);

    /// <inheritdoc />
    public bool IsVsync { get; set; } = true;

    /// <inheritdoc />
    public int FrameLimit { get; set; }

    /// <inheritdoc />
    public GraphicsLevels Graphics { get; set; } = new PictureBook().All[Detail.High];

    /// <inheritdoc />
    public float FieldOfView { get; set; } = 54;

    /// <inheritdoc />
    public float Brightness { get; set; } = 1;

    /// <inheritdoc />
    public bool IsStatsShown { get; set; }

    /// <summary>How often the settings were written.</summary>
    public int Saves { get; private set; }

    /// <inheritdoc />
    public void Save()
        => Saves++;
}
