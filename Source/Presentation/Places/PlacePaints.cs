namespace Markwardt.LingeringSky;

/// <summary>The materials one place is shown with. They share their pictures with those of every other place and follow its light together.</summary>
internal sealed class PlacePaints
{
    private readonly ShaderMaterial[] all;

    /// <summary>Mixes the paints.</summary>
    /// <param name="kit">Gets the shaders and the noise.</param>
    /// <param name="pictures">The stack of pictures.</param>
    /// <param name="sprays">The leaves.</param>
    /// <param name="crowns">The pictures of plants far away.</param>
    public PlacePaints(IModelKit kit, Texture2DArray pictures, Texture2D sprays, Texture2D crowns)
    {
        Scenery = Made(kit, "Scenery");
        Ground = Made(kit, "Ground");
        Soil = Made(kit, "Ground");
        Foliage = Made(kit, "Foliage");
        Grass = Made(kit, "Foliage");
        Crowns = Made(kit, "Crown");
        Mere = Made(kit, "Mere");

        // The banks of mist drift over the water, so it is drawn before them.
        Mere.RenderPriority = -1;
        Stream = Made(kit, "Mere");
        Mist = Made(kit, "Mist");
        Globe = Made(kit, "Globe");
        Smoke = Made(kit, "Mist");
        all = [Scenery, Ground, Soil, Foliage, Grass, Crowns, Mere, Stream, Mist, Globe, Smoke];
        Array.ForEach([Scenery, Ground, Soil], paint => paint.SetShaderParameter("pictures", pictures));
        Array.ForEach([Foliage, Grass], paint => paint.SetShaderParameter("sprays", sprays));
        Ground.SetShaderParameter("mapped", 1f);
        Grass.SetShaderParameter("rooted", 1f);
        Crowns.SetShaderParameter("sprays", crowns);
        Crowns.SetShaderParameter("extent", Vector2.One / CrownBook.Grid);
        Stream.SetShaderParameter("flow", 0.9f);
        Smoke.SetShaderParameter("pace", 32f);
        Smoke.SetShaderParameter("lean", 1.7f);
        Smoke.SetShaderParameter("softness", 0.7f);
    }

    /// <summary>Everything built.</summary>
    public ShaderMaterial Scenery { get; }

    /// <summary>The land, painted by its maps.</summary>
    public ShaderMaterial Ground { get; }

    /// <summary>Land without maps, painted by its corners.</summary>
    public ShaderMaterial Soil { get; }

    /// <summary>Leaves.</summary>
    public ShaderMaterial Foliage { get; }

    /// <summary>Grass, which is only there near the eye.</summary>
    public ShaderMaterial Grass { get; }

    /// <summary>Pictures of trees and shrubs far away.</summary>
    public ShaderMaterial Crowns { get; }

    /// <summary>Still water.</summary>
    public ShaderMaterial Mere { get; }

    /// <summary>Water that runs.</summary>
    public ShaderMaterial Stream { get; }

    /// <summary>Banks of mist.</summary>
    public ShaderMaterial Mist { get; }

    /// <summary>Globes of water.</summary>
    public ShaderMaterial Globe { get; }

    /// <summary>The smoke of chimneys.</summary>
    public ShaderMaterial Smoke { get; }

    /// <summary>Sets where the world ends.</summary>
    /// <param name="bounds">The part of the world anyone can be in, as X and Z.</param>
    /// <param name="width">Over how many meters before its edge the mist closes.</param>
    public void Enclose(Rect2 bounds, float width)
    {
        foreach (ShaderMaterial paint in all)
        {
            paint.SetShaderParameter("border", new Vector4(bounds.Position.X, bounds.Position.Y, bounds.End.X, bounds.End.Y));
            paint.SetShaderParameter("border_width", width);
        }
    }

    /// <summary>Opens the mist somewhere, and takes the place away as it is left for what lies between the worlds.</summary>
    /// <param name="opening">Where the mist opens as X and Z, how far around, and how far that has come.</param>
    /// <param name="leaving">How much of the place has been left.</param>
    public void Open(Vector4 opening, float leaving)
    {
        foreach (ShaderMaterial paint in all)
        {
            paint.SetShaderParameter("opening", opening);
            paint.SetShaderParameter("leaving", leaving);
        }
    }

    /// <summary>Lays another light on everything.</summary>
    /// <param name="light">The light.</param>
    /// <param name="level">The height the mist lies on.</param>
    /// <param name="line">West of which X the land folds.</param>
    /// <param name="eye">Where the camera is.</param>
    public void Show(DayLight light, float level, float line, Vector3 eye)
    {
        Array.ForEach([Scenery, Foliage, Grass, Crowns], paint => paint.SetShaderParameter("viewer", eye));

        foreach (ShaderMaterial paint in all)
        {
            paint.SetShaderParameter("mist_color", light.Mist);
            paint.SetShaderParameter("mist_glow", light.Glow);
            paint.SetShaderParameter("mist_sun", light.SunWay.Normalized());
            paint.SetShaderParameter("mist_shape", new Vector4(light.Reach, level, light.Depth, 1));
            paint.SetShaderParameter("drain", light.Drain);
            paint.SetShaderParameter("folding", new Vector2(light.Folding, line));
            paint.SetShaderParameter("air_top", light.Top);
            paint.SetShaderParameter("air_middle", light.Middle);
            paint.SetShaderParameter("air_low", light.Low);
            paint.SetShaderParameter("lamps", light.Lamps);
            paint.SetShaderParameter("wind", light.Wind);
            paint.SetShaderParameter("tremor", light.Tremor);
            paint.SetShaderParameter("sunshine", light.Sun * Math.Clamp(light.Energy, 0, 1) * (1 - light.Void));
        }

        Color day = (light.Light * MathF.Min(light.Energy, 1.05f)) with { A = 1 };

        foreach (ShaderMaterial water in new[] { Mere, Stream })
        {
            water.SetShaderParameter("deep_color", light.Deep);
            water.SetShaderParameter("shallow_color", light.Shallow);
            water.SetShaderParameter("sky_low", light.Low.Lerp(light.Mist, 0.5f));
            water.SetShaderParameter("sky_high", light.Middle.Lerp(light.Top, 0.45f));
            water.SetShaderParameter("daylight", day);
        }

        Globe.SetShaderParameter("daylight", day);
        Globe.SetShaderParameter("sky_high", light.Middle.Lerp(Colors.White, 0.25f));
        Mist.SetShaderParameter("amount", light.Banks);
        Mist.SetShaderParameter("pour", light.Pour);
        Mist.SetShaderParameter("mist_color", light.Mist.Lerp(light.CloudLight, light.Void * 0.8f));
        Ground.SetShaderParameter("drowned", light.Drowned);
        Smoke.SetShaderParameter("pour", 1f);
        Smoke.SetShaderParameter("amount", 1 - (light.Hollow * 0.8f));
        Smoke.SetShaderParameter("mist_color", light.Mist.Lerp(light.CloudLight, 0.5f));
    }

    private ShaderMaterial Made(IModelKit kit, string shader)
    {
        ShaderMaterial paint = new() { Shader = kit.Shader(shader) };
        paint.SetShaderParameter("noise", kit.Noise);
        return paint;
    }
}
