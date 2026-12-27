namespace Markwardt.LingeringSky;

/// <summary>The sky, the sun and how the picture is finished: a bright dusk above a sea of clouds.</summary>
internal sealed partial class Atmosphere : Node3D
{
    /// <summary>Builds the sky and the lights.</summary>
    /// <param name="kit">The shapes and materials.</param>
    /// <param name="graphics">How fine the picture is drawn.</param>
    public Atmosphere(IModelKit kit, IGraphics graphics)
    {
        this.graphics = graphics;
        Vector3 toSun = new Vector3(0.42f, 0.34f, -0.84f).Normalized();
        ShaderMaterial sky = new() { Shader = kit.Shader("Sky") };
        sky.SetShaderParameter("noise", kit.Noise);
        sky.SetShaderParameter("sun_direction", toSun);

        Environment = new Godot.Environment
        {
            BackgroundMode = Godot.Environment.BGMode.Sky,
            Sky = new Sky { SkyMaterial = sky, RadianceSize = Sky.RadianceSizeEnum.Size64 },
            AmbientLightSource = Godot.Environment.AmbientSource.Disabled,
            TonemapMode = Godot.Environment.ToneMapper.Linear,
            GlowEnabled = true,
            GlowIntensity = 0.75f,
            GlowBloom = 0.05f,
            GlowHdrThreshold = 1.05f,
            GlowBlendMode = Godot.Environment.GlowBlendModeEnum.Additive,
            FogEnabled = true,
            FogLightColor = new Color(0.86f, 0.6f, 0.62f),
            FogDensity = 0.0022f,
            FogSkyAffect = 0
        };
        AddChild(new WorldEnvironment { Environment = Environment });

        // Light comes from over the camera's usual shoulder rather than from the painted sun, so that faces are lit and shadows fall away.
        sun = new()
        {
            LightColor = new Color(1, 0.98f, 0.95f),
            LightEnergy = 1.14f,
            ShadowEnabled = true,
            ShadowBlur = 0.6f
        };
        AddChild(sun);
        sun.LookAtFromPosition(new Vector3(-9, 16, 11), Vector3.Zero, Vector3.Up);

        // Motes of the low sun and blossoms from the islands drift by.
        motes = new ShaderMaterial { Shader = kit.Shader("Down") };
        motes.SetShaderParameter("room", new Vector3(30, 13, 30));
        motes.SetShaderParameter("breeze", new Vector3(0.3f, 0.06f, 0.18f));
        motes.SetShaderParameter("down_color", new Color(1, 0.86f, 0.66f));
        motes.SetShaderParameter("leaf_color", new Color(0.95f, 0.55f, 0.66f));
        motes.SetShaderParameter("glow", 0.45f);
        drift = new DriftView(motes);
        AddChild(drift);
        Dress();
    }

    private readonly IGraphics graphics;
    private readonly DirectionalLight3D sun;
    private readonly ShaderMaterial motes;
    private readonly DriftView drift;
    private int dressed;

    /// <summary>The sky and how the picture is finished.</summary>
    public Godot.Environment Environment { get; }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        if (dressed != graphics.Revision)
        {
            Dress();
        }

        if (GetViewport().GetCamera3D() is { } camera)
        {
            motes.SetShaderParameter("eye", camera.GlobalPosition);
        }
    }

    private void Dress()
    {
        dressed = graphics.Revision;
        graphics.Dress(Environment);
        graphics.Dress(sun, 70, DirectionalLight3D.ShadowMode.Parallel4Splits);
        drift.Fill(graphics.Drift);
    }
}
