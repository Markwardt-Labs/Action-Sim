namespace Markwardt.ActionSim;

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
    public float Master { get; set; } = 0.5f;

    /// <inheritdoc />
    public float Music { get; set; } = 0.5f;

    /// <inheritdoc />
    public float Effects { get; set; } = 0.5f;

    /// <inheritdoc />
    public float Sensitivity { get; set; } = 1;

    /// <inheritdoc />
    public bool InvertsLook { get; set; }

    /// <inheritdoc />
    public bool IsFullscreen { get; set; }

    /// <inheritdoc />
    public bool IsDevMode { get; set; }

    /// <summary>How often the settings were written.</summary>
    public int Saves { get; private set; }

    /// <inheritdoc />
    public void Save()
        => Saves++;
}
