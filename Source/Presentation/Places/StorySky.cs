namespace Markwardt.LingeringSky;

/// <summary>The sky over the story: its colors, its sun and moon, the air under it and what breaks in it.</summary>
internal sealed partial class StorySky : Node3D
{
    private readonly DayTrack track = new(new DayBook());
    private readonly ShaderMaterial sky;
    private readonly ShaderMaterial down;
    private readonly Godot.Environment environment;
    private readonly DirectionalLight3D sun;
    private readonly Vector3 hole = new(95, 62, -95);
    private readonly float width = 38;
    private readonly Vector3 home = new(-30, 6, -10);
    private readonly float glow = 36;
    private readonly IGraphics graphics;
    private readonly DriftView drift;
    private int dressed;

    /// <summary>Builds the sky and its light.</summary>
    /// <param name="kit">The shapes and materials.</param>
    /// <param name="graphics">How fine the picture is drawn.</param>
    public StorySky(IModelKit kit, IGraphics graphics)
    {
        this.graphics = graphics;
        sky = new ShaderMaterial { Shader = kit.Shader("Welkin") };
        sky.SetShaderParameter("noise", kit.Noise);
        environment = new Godot.Environment
        {
            BackgroundMode = Godot.Environment.BGMode.Sky,
            Sky = new Sky { SkyMaterial = sky, RadianceSize = Sky.RadianceSizeEnum.Size32, ProcessMode = Sky.ProcessModeEnum.Incremental },
            AmbientLightSource = Godot.Environment.AmbientSource.Disabled,
            ReflectedLightSource = Godot.Environment.ReflectionSource.Disabled,
            TonemapMode = Godot.Environment.ToneMapper.Linear,
            GlowEnabled = true,
            GlowIntensity = 0.75f,
            GlowBloom = 0.05f,
            GlowHdrThreshold = 1.05f,
            GlowBlendMode = Godot.Environment.GlowBlendModeEnum.Additive,
            FogEnabled = true,
            FogMode = Godot.Environment.FogModeEnum.Depth,
            FogDepthCurve = 1.7f,
            FogDepthBegin = 0,
            FogSkyAffect = 0
        };
        AddChild(new WorldEnvironment { Environment = environment });
        sun = new DirectionalLight3D
        {
            ShadowEnabled = true,
            ShadowBlur = 0.7f,
            DirectionalShadowMaxDistance = 72,
            DirectionalShadowMode = DirectionalLight3D.ShadowMode.Parallel2Splits,
            DirectionalShadowBlendSplits = true
        };
        AddChild(sun);
        down = new ShaderMaterial { Shader = kit.Shader("Down") };
        drift = new DriftView(down);
        AddChild(drift);
        Dress();
    }

    /// <summary>The light as it is.</summary>
    public DayLight Light => track.Light;

    /// <summary>Brings the sky up to a moment of the story. To be called each frame.</summary>
    /// <param name="state">How far the story is.</param>
    /// <param name="tick">The tick that is shown, with its fraction.</param>
    /// <param name="step">The seconds since the last frame.</param>
    /// <param name="eye">Where the camera is.</param>
    public void Show(StoryState state, float tick, float step, Vector3 eye)
    {
        if (dressed != graphics.Revision)
        {
            Dress();
        }

        DayLight light = track.Follow(state, tick, step);
        Paint(light, eye);
        environment.FogLightColor = light.Mist;
        environment.FogDensity = 1;
        environment.FogDepthEnd = light.Reach * 1.25f;
        sun.LightColor = light.Light;
        sun.LightEnergy = light.Energy;
        Vector3 way = light.LightWay.Normalized();
        sun.LookAtFromPosition(way * 50, Vector3.Zero, MathF.Abs(way.Y) > 0.98f ? Vector3.Right : Vector3.Up);
        Vector3 toHome = home - eye;
        sky.SetShaderParameter("home_way", toHome.Normalized());
        sky.SetShaderParameter("home_size", state.Scene == SceneId.Town ? glow / MathF.Max(toHome.Length(), glow) : 0);
        down.SetShaderParameter("eye", eye);
        down.SetShaderParameter("breeze", new Vector3(0.34f, 0.03f + (light.Pour * 0.7f), 0.2f) * (0.4f + (light.Wind * 0.6f)));
        down.SetShaderParameter("down_color", Colors.White.Lerp(light.Glow, 0.5f) * light.Light);
        down.SetShaderParameter("leaf_color", new Color(0.86f, 0.52f, 0.2f).Lerp(light.Mist, light.Drain) * light.Light);
        down.SetShaderParameter("leaves", 1 - light.Void);
        down.SetShaderParameter("glow", light.Stars * 0.7f);
    }

    private void Dress()
    {
        dressed = graphics.Revision;
        graphics.Dress(environment);
        graphics.Dress(sun, 72, DirectionalLight3D.ShadowMode.Parallel2Splits);
        drift.Fill(graphics.Drift);
    }

    private void Paint(DayLight light, Vector3 eye)
    {
        Vector3 toHole = hole - eye;
        sky.SetShaderParameter("top_color", light.Top);
        sky.SetShaderParameter("middle_color", light.Middle);
        sky.SetShaderParameter("low_color", light.Low);
        sky.SetShaderParameter("mist_color", light.Mist);
        sky.SetShaderParameter("mist_glow", light.Glow);
        sky.SetShaderParameter("cloud_light", light.CloudLight);
        sky.SetShaderParameter("cloud_shade", light.CloudShade);
        sky.SetShaderParameter("sun_way", light.SunWay);
        sky.SetShaderParameter("sun", light.Sun);
        sky.SetShaderParameter("moon", light.Moon);
        sky.SetShaderParameter("stars", light.Stars);
        sky.SetShaderParameter("clouds", light.Clouds);
        sky.SetShaderParameter("cracks", light.Cracks);
        sky.SetShaderParameter("broken", light.Break);
        sky.SetShaderParameter("strain", light.Strain);
        sky.SetShaderParameter("struck", light.Wave);
        sky.SetShaderParameter("flash", light.Flash);
        sky.SetShaderParameter("shimmer", light.Shimmer);
        sky.SetShaderParameter("hollow", light.Hollow);
        sky.SetShaderParameter("emptiness", light.Void);
        sky.SetShaderParameter("drowned", light.Drowned);
        sky.SetShaderParameter("hole_way", toHole.Normalized());
        sky.SetShaderParameter("hole_size", Math.Clamp(width / MathF.Max(toHole.Length(), 1), 0.18f, 0.5f));
    }
}
