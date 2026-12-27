namespace Markwardt.ActionSim;

/// <summary>What the player has set, kept between runs of the game.</summary>
internal interface ISettingsStore
{
    /// <summary>The player's name.</summary>
    string Name { get; set; }

    /// <summary>What the player's hero looks like.</summary>
    Appearance Look { get; set; }

    /// <summary>The port matches are hosted on.</summary>
    int Port { get; set; }

    /// <summary>The address last joined.</summary>
    string Address { get; set; }

    /// <summary>The loudness of everything, from zero to one.</summary>
    float Master { get; set; }

    /// <summary>The loudness of the music, from zero to one.</summary>
    float Music { get; set; }

    /// <summary>The loudness of the sounds, from zero to one.</summary>
    float Effects { get; set; }

    /// <summary>How fast the camera turns, where one is the usual speed.</summary>
    float Sensitivity { get; set; }

    /// <summary>Whether pushing up tilts the camera down.</summary>
    bool InvertsLook { get; set; }

    /// <summary>Whether the game fills the screen.</summary>
    bool IsFullscreen { get; set; }

    /// <summary>Whether the host of a story can skip to any part of it, for testing.</summary>
    bool IsDevMode { get; set; }

    /// <summary>Writes the settings to disk.</summary>
    void Save();
}

/// <inheritdoc cref="ISettingsStore" />
[ExcludeFromCodeCoverage]
internal sealed class SettingsStore : ISettingsStore
{
    /// <summary>Reads the settings, or starts with the usual ones when there are none.</summary>
    /// <param name="wardrobe">What players pick their looks from.</param>
    public SettingsStore(IWardrobe wardrobe)
    {
        ConfigFile file = new();
        file.Load(path);
        Name = NetConfig.Clean(file.GetValue(section, "name", "Warden").AsString(), NetConfig.MaxName);
        Look = file.HasSectionKey(section, "look") ? Appearance.Parse(file.GetValue(section, "look").AsString()) : wardrobe.Starter;
        Port = Math.Clamp(file.GetValue(section, "port", NetConfig.DefaultPort).AsInt32(), 1024, 65535);
        Address = file.GetValue(section, "address", "127.0.0.1").AsString();
        Master = Math.Clamp(file.GetValue(section, "master", 0.8f).AsSingle(), 0, 1);
        Music = Math.Clamp(file.GetValue(section, "music", 0.6f).AsSingle(), 0, 1);
        Effects = Math.Clamp(file.GetValue(section, "effects", 0.9f).AsSingle(), 0, 1);
        Sensitivity = Math.Clamp(file.GetValue(section, "sensitivity", 1f).AsSingle(), 0.2f, 3);
        InvertsLook = file.GetValue(section, "inverts_look", false).AsBool();
        IsFullscreen = file.GetValue(section, "fullscreen", false).AsBool();
        IsDevMode = file.GetValue(section, "dev_mode", false).AsBool();
    }

    private readonly string path = "user://settings.cfg";
    private readonly string section = "settings";

    /// <inheritdoc />
    public string Name { get; set; }

    /// <inheritdoc />
    public Appearance Look { get; set; }

    /// <inheritdoc />
    public int Port { get; set; }

    /// <inheritdoc />
    public string Address { get; set; }

    /// <inheritdoc />
    public float Master { get; set; }

    /// <inheritdoc />
    public float Music { get; set; }

    /// <inheritdoc />
    public float Effects { get; set; }

    /// <inheritdoc />
    public float Sensitivity { get; set; }

    /// <inheritdoc />
    public bool InvertsLook { get; set; }

    /// <inheritdoc />
    public bool IsFullscreen { get; set; }

    /// <inheritdoc />
    public bool IsDevMode { get; set; }

    /// <inheritdoc />
    public void Save()
    {
        ConfigFile file = new();
        file.SetValue(section, "name", Name);
        file.SetValue(section, "look", Look.Code);
        file.SetValue(section, "port", Port);
        file.SetValue(section, "address", Address);
        file.SetValue(section, "master", Master);
        file.SetValue(section, "music", Music);
        file.SetValue(section, "effects", Effects);
        file.SetValue(section, "sensitivity", Sensitivity);
        file.SetValue(section, "inverts_look", InvertsLook);
        file.SetValue(section, "fullscreen", IsFullscreen);
        file.SetValue(section, "dev_mode", IsDevMode);
        file.Save(path);
    }
}
