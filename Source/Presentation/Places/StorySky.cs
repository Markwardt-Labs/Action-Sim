namespace Markwardt.ActionSim;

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

    /// <summary>Builds the sky and its light.</summary>
    /// <param name="kit">The shapes and materials.</param>
    public StorySky(IModelKit kit)
    {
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
        AddChild(Drift());
    }

    /// <summary>The light as it is.</summary>
    public DayLight Light => track.Light;

    /// <summary>Brings the sky up to a moment of the story. To be called each frame.</summary>
    /// <param name="state">How far the story is.</param>
    /// <param name="step">The seconds since the last frame.</param>
    /// <param name="eye">Where the camera is.</param>
    public void Show(StoryState state, float step, Vector3 eye)
    {
        DayLight light = track.Follow(state, step);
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
        sky.SetShaderParameter("shimmer", light.Shimmer);
        sky.SetShaderParameter("hollow", light.Hollow);
        sky.SetShaderParameter("emptiness", light.Void);
        sky.SetShaderParameter("drowned", light.Drowned);
        sky.SetShaderParameter("hole_way", toHole.Normalized());
        sky.SetShaderParameter("hole_size", Math.Clamp(width / MathF.Max(toHole.Length(), 1), 0.18f, 0.5f));
    }

    private MultiMeshInstance3D Drift()
    {
        Random random = new(3);
        Crowd crowd = new();

        for (int index = 0; index < 190; index++)
        {
            crowd.Add(new Transform3D(Basis.Identity, new Vector3(random.NextSingle(), random.NextSingle(), random.NextSingle()) - (Vector3.One * 0.5f)), Colors.White, new Vector4(random.NextSingle(), random.NextSingle(), random.NextSingle(), random.NextSingle()));
        }

        QuadMesh card = new() { Size = new Vector2(2, 2), Material = down };
        return new MultiMeshInstance3D
        {
            Multimesh = new MultiMesh { TransformFormat = MultiMesh.TransformFormatEnum.Transform3D, UseColors = true, UseCustomData = true, Mesh = card, InstanceCount = crowd.Count, Buffer = crowd.Numbers() },
            CastShadow = GeometryInstance3D.ShadowCastingSetting.Off,
            CustomAabb = new Aabb(new Vector3(-5000, -5000, -5000), new Vector3(10000, 10000, 10000))
        };
    }
}
