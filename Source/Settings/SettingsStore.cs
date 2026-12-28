namespace Markwardt.LingeringSky;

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

    /// <summary>The way to play that the title screen opens with, which is the one last chosen there.</summary>
    GameMode Mode { get; set; }

    /// <summary>The loudness of everything, from zero to one.</summary>
    float Master { get; set; }

    /// <summary>The loudness of the music, from zero to one.</summary>
    float Music { get; set; }

    /// <summary>The loudness of the sounds, from zero to one.</summary>
    float Effects { get; set; }

    /// <summary>The loudness of what can be heard all the time in a place, from zero to one.</summary>
    float Ambience { get; set; }

    /// <summary>The loudness of menus, from zero to one.</summary>
    float Interface { get; set; }

    /// <summary>The loudness of voices, from zero to one.</summary>
    float Voices { get; set; }

    /// <summary>Whether the game falls silent while another window is in front.</summary>
    bool IsQuietInBackground { get; set; }

    /// <summary>How fast the stick turns the camera, where one is the usual speed.</summary>
    float Sensitivity { get; set; }

    /// <summary>How fast the mouse turns the camera, where one is the usual speed.</summary>
    float MouseSensitivity { get; set; }

    /// <summary>Whether pushing left turns the camera right.</summary>
    bool InvertsTurn { get; set; }

    /// <summary>Whether pushing up tilts the camera down.</summary>
    bool InvertsLook { get; set; }

    /// <summary>How far a stick has to be pushed before it counts, from zero to one.</summary>
    float DeadZone { get; set; }

    /// <summary>The keys and buttons the player has changed, as <see cref="IInputBindings.Overrides"/> writes them.</summary>
    string Bindings { get; set; }

    /// <summary>How much the camera shakes at blows, from zero to one.</summary>
    float CameraShake { get; set; }

    /// <summary>Whether the camera swings round by itself to what is locked on to.</summary>
    bool IsTargetFollowed { get; set; }

    /// <summary>How fast talk is written out.</summary>
    TextPace TextPace { get; set; }

    /// <summary>Whether the story teaches the controls as it goes.</summary>
    bool HasHints { get; set; }

    /// <summary>Whether the host of a story can skip to any part of it, for testing.</summary>
    bool IsDevMode { get; set; }

    /// <summary>How the game sits on the screen.</summary>
    ScreenMode ScreenMode { get; set; }

    /// <summary>How large the window is while the game is in one.</summary>
    Vector2I WindowSize { get; set; }

    /// <summary>Whether pictures wait for the screen, so that none is torn.</summary>
    bool IsVsync { get; set; }

    /// <summary>How many pictures a second are drawn at most, or zero for no limit.</summary>
    int FrameLimit { get; set; }

    /// <summary>How fine the picture is.</summary>
    GraphicsLevels Graphics { get; set; }

    /// <summary>How wide the camera sees behind the hero, in degrees from top to bottom.</summary>
    float FieldOfView { get; set; }

    /// <summary>How bright the world is, where one is as it was painted.</summary>
    float Brightness { get; set; }

    /// <summary>Whether the measurements of the connection and the frames are shown.</summary>
    bool IsStatsShown { get; set; }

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
        Mode = Choice(file, "mode", GameMode.Story);
        FactorySettings factory = new();

        foreach (SettingsTab tab in Enum.GetValues<SettingsTab>())
        {
            factory.Restore(this, tab);
        }

        Master = Share(file, "master", Master);
        Music = Share(file, "music", Music);
        Effects = Share(file, "effects", Effects);
        Ambience = Share(file, "ambience", Effects);
        Interface = Share(file, "interface", Effects);
        Voices = Share(file, "voices", Effects);
        IsQuietInBackground = Flag(file, "quiet_in_background", IsQuietInBackground);
        Sensitivity = Within(file, "sensitivity", Sensitivity, 0.2f, 3);
        MouseSensitivity = Within(file, "mouse_sensitivity", Sensitivity, 0.2f, 3);
        InvertsTurn = Flag(file, "inverts_turn", InvertsTurn);
        InvertsLook = Flag(file, "inverts_look", InvertsLook);
        DeadZone = Within(file, "dead_zone", DeadZone, 0.05f, 0.6f);
        Bindings = file.GetValue(section, "bindings", Bindings).AsString();
        CameraShake = Share(file, "camera_shake", CameraShake);
        IsTargetFollowed = Flag(file, "follows_target", IsTargetFollowed);
        TextPace = Choice(file, "text_pace", TextPace);
        HasHints = Flag(file, "hints", HasHints);
        IsDevMode = Flag(file, "dev_mode", IsDevMode);
        ScreenMode = Choice(file, "screen_mode", Flag(file, "fullscreen", false) ? ScreenMode.Borderless : ScreenMode);
        WindowSize = file.GetValue(section, "window_size", WindowSize).AsVector2I().Clamp(new Vector2I(960, 540), new Vector2I(7680, 4320));
        IsVsync = Flag(file, "vsync", IsVsync);
        FrameLimit = Math.Clamp(file.GetValue(section, "frame_limit", FrameLimit).AsInt32(), 0, 500);
        Graphics = new GraphicsLevels
        {
            RenderScale = Math.Clamp(file.GetValue(section, "render_scale", Graphics.RenderScale).AsInt32(), 50, 200),
            Smoothing = Choice(file, "smoothing", Graphics.Smoothing),
            Shadows = Choice(file, "shadows", Graphics.Shadows),
            Contact = Choice(file, "contact_shading", Graphics.Contact),
            Scenery = Choice(file, "scenery", Graphics.Scenery),
            HasWeather = Flag(file, "weather", Graphics.HasWeather),
            HasBloom = Flag(file, "bloom", Graphics.HasBloom),
            Filtering = Math.Clamp(file.GetValue(section, "filtering", Graphics.Filtering).AsInt32(), 2, 16),
            HasSoftFocus = Flag(file, "soft_focus", Graphics.HasSoftFocus)
        };
        FieldOfView = Within(file, "field_of_view", FieldOfView, 45, 75);
        Brightness = Within(file, "brightness", Brightness, 0.7f, 1.3f);
        IsStatsShown = Flag(file, "stats", IsStatsShown);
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
    public GameMode Mode { get; set; }

    /// <inheritdoc />
    public float Master { get; set; }

    /// <inheritdoc />
    public float Music { get; set; }

    /// <inheritdoc />
    public float Effects { get; set; }

    /// <inheritdoc />
    public float Ambience { get; set; }

    /// <inheritdoc />
    public float Interface { get; set; }

    /// <inheritdoc />
    public float Voices { get; set; }

    /// <inheritdoc />
    public bool IsQuietInBackground { get; set; }

    /// <inheritdoc />
    public float Sensitivity { get; set; }

    /// <inheritdoc />
    public float MouseSensitivity { get; set; }

    /// <inheritdoc />
    public bool InvertsTurn { get; set; }

    /// <inheritdoc />
    public bool InvertsLook { get; set; }

    /// <inheritdoc />
    public float DeadZone { get; set; }

    /// <inheritdoc />
    public string Bindings { get; set; } = "";

    /// <inheritdoc />
    public float CameraShake { get; set; }

    /// <inheritdoc />
    public bool IsTargetFollowed { get; set; }

    /// <inheritdoc />
    public TextPace TextPace { get; set; }

    /// <inheritdoc />
    public bool HasHints { get; set; }

    /// <inheritdoc />
    public bool IsDevMode { get; set; }

    /// <inheritdoc />
    public ScreenMode ScreenMode { get; set; }

    /// <inheritdoc />
    public Vector2I WindowSize { get; set; }

    /// <inheritdoc />
    public bool IsVsync { get; set; }

    /// <inheritdoc />
    public int FrameLimit { get; set; }

    /// <inheritdoc />
    public GraphicsLevels Graphics { get; set; } = null!;

    /// <inheritdoc />
    public float FieldOfView { get; set; }

    /// <inheritdoc />
    public float Brightness { get; set; }

    /// <inheritdoc />
    public bool IsStatsShown { get; set; }

    /// <inheritdoc />
    public void Save()
    {
        ConfigFile file = new();
        file.SetValue(section, "name", Name);
        file.SetValue(section, "look", Look.Code);
        file.SetValue(section, "port", Port);
        file.SetValue(section, "address", Address);
        file.SetValue(section, "mode", (int)Mode);
        file.SetValue(section, "master", Master);
        file.SetValue(section, "music", Music);
        file.SetValue(section, "effects", Effects);
        file.SetValue(section, "ambience", Ambience);
        file.SetValue(section, "interface", Interface);
        file.SetValue(section, "voices", Voices);
        file.SetValue(section, "quiet_in_background", IsQuietInBackground);
        file.SetValue(section, "sensitivity", Sensitivity);
        file.SetValue(section, "mouse_sensitivity", MouseSensitivity);
        file.SetValue(section, "inverts_turn", InvertsTurn);
        file.SetValue(section, "inverts_look", InvertsLook);
        file.SetValue(section, "dead_zone", DeadZone);
        file.SetValue(section, "bindings", Bindings);
        file.SetValue(section, "camera_shake", CameraShake);
        file.SetValue(section, "follows_target", IsTargetFollowed);
        file.SetValue(section, "text_pace", (int)TextPace);
        file.SetValue(section, "hints", HasHints);
        file.SetValue(section, "dev_mode", IsDevMode);
        file.SetValue(section, "screen_mode", (int)ScreenMode);
        file.SetValue(section, "window_size", WindowSize);
        file.SetValue(section, "vsync", IsVsync);
        file.SetValue(section, "frame_limit", FrameLimit);
        file.SetValue(section, "render_scale", Graphics.RenderScale);
        file.SetValue(section, "smoothing", (int)Graphics.Smoothing);
        file.SetValue(section, "shadows", (int)Graphics.Shadows);
        file.SetValue(section, "contact_shading", (int)Graphics.Contact);
        file.SetValue(section, "scenery", (int)Graphics.Scenery);
        file.SetValue(section, "weather", Graphics.HasWeather);
        file.SetValue(section, "bloom", Graphics.HasBloom);
        file.SetValue(section, "filtering", Graphics.Filtering);
        file.SetValue(section, "soft_focus", Graphics.HasSoftFocus);
        file.SetValue(section, "field_of_view", FieldOfView);
        file.SetValue(section, "brightness", Brightness);
        file.SetValue(section, "stats", IsStatsShown);
        file.Save(path);
    }

    private bool Flag(ConfigFile file, string key, bool usual)
        => file.GetValue(section, key, usual).AsBool();

    private float Within(ConfigFile file, string key, float usual, float low, float high)
        => Math.Clamp(file.GetValue(section, key, usual).AsSingle(), low, high);

    private float Share(ConfigFile file, string key, float usual)
        => Within(file, key, usual, 0, 1);

    private T Choice<T>(ConfigFile file, string key, T usual)
        where T : struct, Enum
    {
        T read = (T)Enum.ToObject(typeof(T), file.GetValue(section, key, Convert.ToInt32(usual)).AsInt32());
        return Enum.IsDefined(read) ? read : usual;
    }
}
