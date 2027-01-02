namespace Markwardt.LingeringSky;

/// <summary>Draws the picture as fine as the player wants it: tells the engine and the shaders, and dresses skies and suns.</summary>
internal interface IGraphics
{
    /// <summary>The levels the picture is drawn with: the player's, unless others are held.</summary>
    GraphicsLevels Levels { get; }

    /// <summary>Goes up every time something changes, so that whoever was dressed knows to be dressed again.</summary>
    int Revision { get; }

    /// <summary>The factor on how far grass and fine shapes are seen.</summary>
    float SceneryReach { get; }

    /// <summary>How much of what drifts in the air is there, where one is all there can be.</summary>
    float Drift { get; }

    /// <summary>Holds other levels than the player's, as pictures that are taken to be compared do.</summary>
    /// <param name="levels">The levels, or null to go back to the player's.</param>
    void Hold(GraphicsLevels? levels);

    /// <summary>Takes over the player's choice for everything that is not a single sky or sun.</summary>
    /// <param name="screen">The viewport the game is drawn in.</param>
    void Apply(Viewport screen);

    /// <summary>Takes over the player's choice for the window: its mode, its size and how often it is drawn.</summary>
    void ApplyWindow();

    /// <summary>Finishes the picture under a sky.</summary>
    /// <param name="environment">The sky and how the picture is finished.</param>
    void Dress(Godot.Environment environment);

    /// <summary>Gives a sun its shadows.</summary>
    /// <param name="sun">The sun.</param>
    /// <param name="reach">How far its shadows usually reach.</param>
    /// <param name="splits">How many splits it usually has, which finer shadows may raise.</param>
    void Dress(DirectionalLight3D sun, float reach, DirectionalLight3D.ShadowMode splits);
}

/// <inheritdoc cref="IGraphics" />
/// <param name="settings">What the player has set.</param>
internal sealed class Graphics(ISettingsStore settings) : IGraphics
{
    private GraphicsLevels? held;
    private Vector2I? given;

    /// <inheritdoc />
    public GraphicsLevels Levels => held ?? settings.Graphics;

    /// <inheritdoc />
    public int Revision { get; private set; }

    /// <inheritdoc />
    public float SceneryReach => Levels.Scenery switch { Detail.Low => 0.7f, Detail.Medium => 1, Detail.High => 1.3f, _ => 1.8f };

    /// <inheritdoc />
    public float Drift => Levels.Scenery switch { Detail.Low => 0.15f, Detail.Medium => 0.35f, Detail.High => 0.5f, _ => 1 };

    private float Brightness => held is null ? settings.Brightness : 1;

    /// <inheritdoc />
    public void Hold(GraphicsLevels? levels)
    {
        held = levels;
        Revision++;
    }

    /// <inheritdoc />
    public void Apply(Viewport screen)
    {
        GraphicsLevels levels = Levels;
        screen.Scaling3DScale = levels.RenderScale / 100f;
        screen.Msaa3D = levels.Smoothing switch { Smoothing.Msaa2 => Viewport.Msaa.Msaa2X, Smoothing.Msaa4 => Viewport.Msaa.Msaa4X, Smoothing.Msaa8 => Viewport.Msaa.Msaa8X, _ => Viewport.Msaa.Disabled };
        screen.ScreenSpaceAA = levels.Smoothing == Smoothing.Smaa ? Viewport.ScreenSpaceAAEnum.Smaa : Viewport.ScreenSpaceAAEnum.Disabled;
        screen.AnisotropicFilteringLevel = levels.Filtering switch { <= 2 => Viewport.AnisotropicFiltering.Anisotropy2X, <= 4 => Viewport.AnisotropicFiltering.Anisotropy4X, <= 8 => Viewport.AnisotropicFiltering.Anisotropy8X, _ => Viewport.AnisotropicFiltering.Anisotropy16X };

        // The skies are wide gradients, which show their steps without this.
        screen.UseDebanding = true;
        (int atlas, RenderingServer.ShadowQuality softness) = levels.Shadows switch
        {
            Detail.Low => (2048, RenderingServer.ShadowQuality.SoftVeryLow),
            Detail.Medium => (4096, RenderingServer.ShadowQuality.SoftLow),
            Detail.High => (4096, RenderingServer.ShadowQuality.SoftMedium),
            _ => (8192, RenderingServer.ShadowQuality.SoftHigh)
        };
        RenderingServer.DirectionalShadowAtlasSetSize(atlas, true);
        RenderingServer.DirectionalSoftShadowFilterSetQuality(softness);
        bool isFine = levels.Contact == ContactShading.Fine;
        RenderingServer.EnvironmentSetSsaoQuality(isFine ? RenderingServer.EnvironmentSsaoQuality.High : RenderingServer.EnvironmentSsaoQuality.Medium, !isFine, 0.5f, 2, 50, 300);
        RenderingServer.EnvironmentGlowSetUseBicubicUpscale(levels.Scenery >= Detail.High);
        RenderingServer.GlobalShaderParameterSet("scenery_reach", SceneryReach);
        RenderingServer.GlobalShaderParameterSet("weather_life", levels.HasWeather ? 1f : 0f);
        Revision++;
    }

    /// <inheritdoc />
    public void ApplyWindow()
    {
        Engine.MaxFps = settings.FrameLimit;

        if (DisplayServer.GetName() == "headless")
        {
            return;
        }

        DisplayServer.WindowSetVsyncMode(settings.IsVsync ? DisplayServer.VSyncMode.Enabled : DisplayServer.VSyncMode.Disabled);
        DisplayServer.WindowMode mode = settings.ScreenMode switch { ScreenMode.Borderless => DisplayServer.WindowMode.Fullscreen, ScreenMode.Exclusive => DisplayServer.WindowMode.ExclusiveFullscreen, _ => DisplayServer.WindowMode.Windowed };

        if (mode != DisplayServer.WindowMode.Windowed)
        {
            DisplayServer.WindowSetMode(mode);
            return;
        }

        // A window that the player has stretched or maximized is left as it is unless another size was picked.
        bool wasFull = DisplayServer.WindowGetMode() is DisplayServer.WindowMode.Fullscreen or DisplayServer.WindowMode.ExclusiveFullscreen;

        if (wasFull)
        {
            DisplayServer.WindowSetMode(mode);
        }

        bool isPicked = wasFull || given != settings.WindowSize;
        given = settings.WindowSize;

        if (isPicked && DisplayServer.WindowGetSize() != settings.WindowSize)
        {
            int screen = DisplayServer.WindowGetCurrentScreen();
            DisplayServer.WindowSetSize(settings.WindowSize);
            DisplayServer.WindowSetPosition(DisplayServer.ScreenGetPosition(screen) + ((DisplayServer.ScreenGetSize(screen) - settings.WindowSize) / 2));
        }
    }

    /// <inheritdoc />
    public void Dress(Godot.Environment environment)
    {
        GraphicsLevels levels = Levels;
        environment.GlowEnabled = levels.HasBloom;
        environment.AdjustmentEnabled = !Mathf.IsEqualApprox(Brightness, 1);
        environment.AdjustmentBrightness = Brightness;

        // There is no ambient light to take away, so it is the light itself that the shade where things meet is taken from.
        environment.SsaoEnabled = levels.Contact != ContactShading.Off;
        environment.SsaoRadius = 1.6f;
        environment.SsaoIntensity = 4.5f;
        environment.SsaoPower = 1.3f;
        environment.SsaoLightAffect = 1;
    }

    /// <inheritdoc />
    public void Dress(DirectionalLight3D sun, float reach, DirectionalLight3D.ShadowMode splits)
    {
        Detail shadows = Levels.Shadows;
        sun.DirectionalShadowMaxDistance = reach * shadows switch { Detail.Low => 0.65f, Detail.Medium => 1, Detail.High => 1.35f, _ => 1.8f };
        sun.DirectionalShadowMode = shadows switch { Detail.Low => DirectionalLight3D.ShadowMode.Parallel2Splits, Detail.Medium => splits, _ => DirectionalLight3D.ShadowMode.Parallel4Splits };
    }
}
