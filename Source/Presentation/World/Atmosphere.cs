namespace Markwardt.ActionSim;

/// <summary>The sky, the sun and how the picture is finished: a bright dusk above a sea of clouds.</summary>
internal sealed partial class Atmosphere : Node3D
{
    /// <summary>Builds the sky and the lights.</summary>
    /// <param name="kit">The shapes and materials.</param>
    public Atmosphere(IModelKit kit)
    {
        Vector3 toSun = new Vector3(0.42f, 0.34f, -0.84f).Normalized();
        ShaderMaterial sky = new() { Shader = kit.Shader("Sky") };
        sky.SetShaderParameter("noise", kit.Noise);
        sky.SetShaderParameter("sun_direction", toSun);

        AddChild(new WorldEnvironment
        {
            Environment = new Godot.Environment
            {
                BackgroundMode = Godot.Environment.BGMode.Sky,
                Sky = new Sky { SkyMaterial = sky, RadianceSize = Sky.RadianceSizeEnum.Size64 },
                AmbientLightSource = Godot.Environment.AmbientSource.Color,
                AmbientLightColor = new Color(0.62f, 0.56f, 0.86f),
                AmbientLightEnergy = 0.7f,
                TonemapMode = Godot.Environment.ToneMapper.Filmic,
                TonemapWhite = 1.6f,
                GlowEnabled = true,
                GlowIntensity = 0.75f,
                GlowBloom = 0.05f,
                GlowHdrThreshold = 1.05f,
                GlowBlendMode = Godot.Environment.GlowBlendModeEnum.Additive,
                FogEnabled = true,
                FogLightColor = new Color(0.86f, 0.6f, 0.62f),
                FogDensity = 0.0022f,
                FogSkyAffect = 0,
                AdjustmentEnabled = true,
                AdjustmentSaturation = 1.12f,
                AdjustmentContrast = 1.04f
            }
        });

        // Light comes from over the camera's usual shoulder rather than from the painted sun, so that faces are lit and shadows fall away.
        DirectionalLight3D sun = new()
        {
            LightColor = new Color(1, 0.96f, 0.9f),
            LightEnergy = 1.04f,
            ShadowEnabled = true,
            ShadowBlur = 0.6f,
            DirectionalShadowMaxDistance = 70,
            DirectionalShadowMode = DirectionalLight3D.ShadowMode.Parallel4Splits
        };
        AddChild(sun);
        sun.LookAtFromPosition(new Vector3(-9, 16, 11), Vector3.Zero, Vector3.Up);
    }
}
