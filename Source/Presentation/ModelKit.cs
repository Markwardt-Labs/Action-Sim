namespace Markwardt.LingeringSky;

/// <summary>Makes the shapes and the materials everything in the world is built from, since the game has no modeled art of its own.</summary>
internal interface IModelKit
{
    /// <summary>A sphere with a radius of one.</summary>
    Mesh Ball { get; }

    /// <summary>A flat square two units wide that lies on the ground, for what is drawn on discs.</summary>
    Mesh Disc { get; }

    /// <summary>A square two units wide that stands upright, for sprites.</summary>
    Mesh Card { get; }

    /// <summary>A tiling picture of noise.</summary>
    Texture2D Noise { get; }

    /// <summary>What the places of the story are painted with.</summary>
    PlaceKit Places { get; }

    /// <summary>Gets a shader.</summary>
    /// <param name="name">Its name under <c>Shaders</c> without the ending.</param>
    /// <returns>The shader.</returns>
    Shader Shader(string name);

    /// <summary>Gets a material for scenery and lights: one color, painted with soft light from above, worn edges and stains.</summary>
    /// <param name="color">The color in plain light.</param>
    /// <param name="gloss">How strong the highlight is, from zero to one.</param>
    /// <param name="glow">How much it shines in its own color.</param>
    /// <param name="rough">How uneven it is painted.</param>
    /// <param name="blocks">How many blocks lie side by side around a shape that is turned about an axis, and how tall each course of them is in meters, where zero is as tall as the shape. None are drawn when the first is zero.</param>
    /// <returns>The material, shared by everything that asks for the same.</returns>
    Material Coat(Color color, float gloss = 0, float glow = 0, float rough = 0.5f, Vector2 blocks = default);

    /// <summary>Gets a model that is sculpted and painted in code.</summary>
    /// <param name="name">Its name.</param>
    /// <param name="build">Builds it, on whichever thread it is needed or prepared on. It must not touch anything of the engine.</param>
    /// <param name="size">How many pixels wide and tall its picture is.</param>
    /// <returns>The model, shared by everything that asks for the same name.</returns>
    PaintedModel Painted(string name, Action<Sculpt> build, int size = 512);

    /// <summary>Makes a material that shows a painted picture.</summary>
    /// <param name="picture">The picture, whose alpha tells how far each place takes on the color of a form.</param>
    /// <param name="flare">The color of the form, or null for none.</param>
    /// <param name="face">The picture of a face that lies over the other one, or null for none.</param>
    /// <returns>The material.</returns>
    ShaderMaterial Skin(Texture2D picture, Color? flare = null, Texture2D? face = null);

    /// <summary>Makes a material that shows the same picture as another one, but can be seen through as far as the body that wears it is faint.</summary>
    /// <param name="skin">A material that shows a painted picture.</param>
    /// <returns>The material.</returns>
    ShaderMaterial Faint(ShaderMaterial skin);

    /// <summary>Makes a material of one of the effect shaders, whose look is set on each thing that uses it.</summary>
    /// <param name="shader">The name of the shader.</param>
    /// <returns>The material, shared by everything that asks for the same shader.</returns>
    ShaderMaterial Effect(string shader);

    /// <summary>Makes a solid by turning an outline around the Y axis. Where the outline does not reach the axis, a flat lid closes it.</summary>
    /// <param name="profile">The outline from bottom to top, as radius and height.</param>
    /// <returns>The mesh.</returns>
    Mesh Lathe(params Vector2[] profile);

    /// <summary>Makes a ring by turning an outline around the Y axis. A wall from the last point back to the first closes it on the inside.</summary>
    /// <param name="profile">The outline of its outside from bottom to top, as radius and height.</param>
    /// <returns>The mesh.</returns>
    Mesh Ring(params Vector2[] profile);

    /// <summary>Makes a solid as <see cref="Lathe"/> does and roughens it, as rocks and turf are.</summary>
    /// <param name="rough">How far its surface strays from the outline, as a share of the radius.</param>
    /// <param name="profile">The outline from bottom to top, as radius and height.</param>
    /// <returns>The mesh.</returns>
    Mesh Boulder(float rough, params Vector2[] profile);

    /// <summary>Makes a blade with a diamond cross section that runs from the origin along positive Y to a point.</summary>
    /// <param name="length">How long it is.</param>
    /// <param name="width">How wide it is along X.</param>
    /// <param name="thickness">How thick it is along Z.</param>
    /// <param name="taper">Where along its length it starts to narrow toward the point.</param>
    /// <returns>The mesh.</returns>
    Mesh Blade(float length, float width, float thickness, float taper = 0.75f);

    /// <summary>Makes an open tube around the Y axis that runs from the origin upward, for beams.</summary>
    /// <param name="radius">Its radius.</param>
    /// <param name="height">Its height.</param>
    /// <returns>The mesh.</returns>
    Mesh Tube(float radius, float height);
}

/// <inheritdoc cref="IModelKit" />
internal sealed class ModelKit : IModelKit
{
    private readonly Dictionary<string, Mesh> meshes = [];
    private readonly Dictionary<string, Material> materials = [];
    private readonly Dictionary<string, Shader> shaders = [];
    private readonly Dictionary<string, ShaderMaterial> effects = [];
    private readonly Dictionary<string, PaintedModel> models = [];
    private readonly Grain grain = new();
    private Texture2D? noise;
    private PlaceKit? places;

    /// <inheritdoc />
    public Mesh Ball => Cached("ball", () => new SphereMesh { Radius = 1, Height = 2, RadialSegments = 32, Rings = 16 });

    /// <inheritdoc />
    public Mesh Disc => Cached("disc", () => new PlaneMesh { Size = new Vector2(2, 2) });

    /// <inheritdoc />
    public Mesh Card => Cached("card", () => new QuadMesh { Size = new Vector2(2, 2) });

    /// <inheritdoc />
    public Texture2D Noise => noise ??= new NoiseTexture2D
    {
        Width = 256,
        Height = 256,
        Seamless = true,
        GenerateMipmaps = true,
        Noise = new FastNoiseLite { NoiseType = FastNoiseLite.NoiseTypeEnum.SimplexSmooth, Frequency = 0.012f, FractalOctaves = 4, Seed = 7 }
    };

    /// <inheritdoc />
    public PlaceKit Places => places ??= new PlaceKit(this);

    /// <inheritdoc />
    public Shader Shader(string name)
    {
        if (!shaders.TryGetValue(name, out Shader? shader))
        {
            shader = ResourceLoader.Load<Shader>($"res://Shaders/{name}.gdshader");
            shaders.Add(name, shader);
        }

        return shader;
    }

    /// <inheritdoc />
    public Material Coat(Color color, float gloss = 0, float glow = 0, float rough = 0.5f, Vector2 blocks = default)
    {
        string key = $"{color.ToRgba32():x8}/{gloss:0.00}/{glow:0.00}/{rough:0.00}/{blocks.X:0.00}/{blocks.Y:0.00}";

        if (!materials.TryGetValue(key, out Material? material))
        {
            ShaderMaterial coat = new() { Shader = Shader("Coat") };
            coat.SetShaderParameter("albedo", color);
            coat.SetShaderParameter("gloss", gloss);
            coat.SetShaderParameter("glow", glow);
            coat.SetShaderParameter("rough", rough);
            coat.SetShaderParameter("blocks", blocks);
            coat.SetShaderParameter("noise", Noise);
            material = coat;
            materials.Add(key, material);
        }

        return material;
    }

    /// <inheritdoc />
    public PaintedModel Painted(string name, Action<Sculpt> build, int size = 512)
    {
        if (!models.TryGetValue(name, out PaintedModel? model))
        {
            model = new PaintedModel(build, size, picture => Skin(picture));
            models.Add(name, model);
        }

        return model;
    }

    /// <inheritdoc />
    public ShaderMaterial Skin(Texture2D picture, Color? flare = null, Texture2D? face = null)
    {
        ShaderMaterial skin = new() { Shader = Shader("Character") };
        skin.SetShaderParameter("picture", picture);
        skin.SetShaderParameter("flare", flare ?? Colors.Transparent);

        if (face is not null)
        {
            skin.SetShaderParameter("paint", face);
        }

        return skin;
    }

    /// <inheritdoc />
    public ShaderMaterial Faint(ShaderMaterial skin)
    {
        // The body is first drawn into the depth alone, or its far side would show through the near one.
        ShaderMaterial shown = new() { Shader = Shader("Forgotten"), RenderPriority = 1 };

        foreach (string name in new[] { "picture", "paint", "flare", "depth" })
        {
            shown.SetShaderParameter(name, skin.GetShaderParameter(name));
        }

        return new ShaderMaterial { Shader = Shader("Hollow"), NextPass = shown };
    }

    /// <inheritdoc />
    public ShaderMaterial Effect(string shader)
    {
        if (!effects.TryGetValue(shader, out ShaderMaterial? material))
        {
            material = new ShaderMaterial { Shader = Shader(shader) };

            if (shader is "Aura" or "Beam" or "Fence" or "Ghost" or "Pane" or "Pool")
            {
                material.SetShaderParameter("noise", Noise);
            }

            effects.Add(shader, material);
        }

        return material;
    }

    /// <inheritdoc />
    public Mesh Lathe(params Vector2[] profile)
        => Boulder(0, profile);

    /// <inheritdoc />
    public Mesh Boulder(float rough, params Vector2[] profile)
        => Cached($"boulder/{rough:0.000}/{Name(profile)}", () => Turn(rough, [new Vector2(0, profile[0].Y), profile[0]], profile, [profile[^1], new Vector2(0, profile[^1].Y)]));

    /// <inheritdoc />
    public Mesh Ring(params Vector2[] profile)
        => Cached($"ring/{Name(profile)}", () => Turn(0, profile, [profile[^1], profile[0]]));

    /// <inheritdoc />
    public Mesh Blade(float length, float width, float thickness, float taper = 0.75f)
        => Cached($"blade/{length:0.000}/{width:0.000}/{thickness:0.000}/{taper:0.00}", () =>
        {
            SurfaceTool tool = new();
            tool.Begin(Mesh.PrimitiveType.Triangles);
            Vector3[] low = Diamond(0, width * 0.5f, thickness * 0.5f);
            Vector3[] high = Diamond(length * taper, width * 0.42f, thickness * 0.42f);
            Vector3 tip = new(0, length, 0);

            for (int corner = 0; corner < 4; corner++)
            {
                int next = (corner + 1) % 4;
                Vector3 away = low[corner] + low[next];
                float light = corner % 2 == 0 ? 0.22f : -0.2f;
                Face(tool, away, light - 0.1f, low[corner], low[next], high[next], high[corner]);
                Face(tool, away, light + 0.2f, high[corner], high[next], tip);
            }

            Face(tool, Vector3.Down, -0.4f, low);
            return tool.Commit();
        });

    /// <inheritdoc />
    public Mesh Tube(float radius, float height)
        => Cached($"tube/{radius:0.000}/{height:0.000}", () => Turn(0, [new Vector2(radius, 0), new Vector2(radius, height * 0.5f), new Vector2(radius, height)]));

    private string Name(Vector2[] outline)
        => string.Join('/', outline.Select(point => $"{point.X:0.000},{point.Y:0.000}"));

    private Mesh Cached(string key, Func<Mesh> make)
    {
        if (!meshes.TryGetValue(key, out Mesh? mesh))
        {
            mesh = make();
            meshes.Add(key, mesh);
        }

        return mesh;
    }

    private Vector3[] Diamond(float height, float halfWidth, float halfThickness)
        => [new Vector3(halfWidth, height, 0), new Vector3(0, height, halfThickness), new Vector3(-halfWidth, height, 0), new Vector3(0, height, -halfThickness)];

    // Adds a flat face of three or four corners, turned to the side a direction points to and lighter or darker than the next one.
    private void Face(SurfaceTool tool, Vector3 away, float light, params Vector3[] corners)
    {
        Vector3 normal = (corners[1] - corners[0]).Cross(corners[2] - corners[0]).Normalized();
        bool outward = normal.Dot(away) >= 0;
        normal = outward ? normal : -normal;

        for (int index = 1; index + 1 < corners.Length; index++)
        {
            Vector3[] triangle = outward ? [corners[0], corners[index + 1], corners[index]] : [corners[0], corners[index], corners[index + 1]];

            foreach (Vector3 corner in triangle)
            {
                tool.SetNormal(normal);
                tool.SetUV(new Vector2(corner.X, corner.Y));
                tool.SetUV2(new Vector2(light, 0));
                tool.AddVertex(corner);
            }
        }
    }

    // Every outline is shaded as one smooth surface with a sharp edge to the next. One that never leaves the axis has no surface. The second coordinates tell how worn each place is.
    private ArrayMesh Turn(float rough, params Vector2[][] outlines)
    {
        SurfaceTool tool = new();
        tool.Begin(Mesh.PrimitiveType.Triangles);
        float widest = outlines.Max(outline => outline.Max(point => point.X));
        int sides = Math.Clamp((int)(12 + (widest * 14)), 16, 128);
        int first = 0;

        Vector3 At(Vector2 point, float angle)
        {
            Vector2 around = new(MathF.Cos(angle), MathF.Sin(angle));
            float height = point.Y / widest;
            float radius = point.X * (1 + (rough * (grain.At((around.X * 1.6f) + (height * 2.1f), (around.Y * 1.6f) - (height * 1.3f)) + (0.5f * grain.At((around.X * 4.1f) - (height * 5), (around.Y * 4.1f) + (height * 4))))));
            return new Vector3(around.X * radius, point.Y, around.Y * radius);
        }

        foreach (Vector2[] outline in outlines.Where(outline => outline.Any(point => point.X > 0)))
        {
            (Vector2 Point, float Wear)[] rows = Worn(outline, widest * 0.05f);

            for (int row = 0; row < rows.Length; row++)
            {
                Vector2 before = rows[Math.Max(row - 1, 0)].Point;
                Vector2 after = rows[Math.Min(row + 1, rows.Length - 1)].Point;
                Vector2 along = after - before;
                Vector2 away = along.LengthSquared() > 0.0000001f ? new Vector2(along.Y, -along.X).Normalized() : Vector2.Right;

                for (int side = 0; side <= sides; side++)
                {
                    float angle = MathF.Tau * side / sides;
                    Vector3 normal = new(MathF.Cos(angle) * away.X, away.Y, MathF.Sin(angle) * away.X);

                    if (rough > 0 && rows[row].Point.X > 0)
                    {
                        normal = (At(after, angle) - At(before, angle)).Cross(At(rows[row].Point, angle + 0.05f) - At(rows[row].Point, angle - 0.05f));
                    }

                    tool.SetNormal(normal.Normalized());
                    tool.SetUV(new Vector2((float)side / sides, (float)row / (rows.Length - 1)));
                    tool.SetUV2(new Vector2(rows[row].Wear, 0));
                    tool.AddVertex(At(rows[row].Point, angle));
                }
            }

            for (int row = 0; row + 1 < rows.Length; row++)
            {
                for (int side = 0; side < sides; side++)
                {
                    int a = first + (row * (sides + 1)) + side;
                    int b = a + sides + 1;
                    tool.AddIndex(a);
                    tool.AddIndex(a + 1);
                    tool.AddIndex(b);
                    tool.AddIndex(b);
                    tool.AddIndex(a + 1);
                    tool.AddIndex(b + 1);
                }
            }

            first += rows.Length * (sides + 1);
        }

        return tool.Commit();
    }

    // Rounds the corners of an outline a little. An edge that stands out is worn bright, one that is turned in lies in the dark.
    private (Vector2 Point, float Wear)[] Worn(Vector2[] outline, float reach)
    {
        List<(Vector2, float)> places = [(outline[0], 0)];

        for (int corner = 1; corner + 1 < outline.Length; corner++)
        {
            Vector2 back = outline[corner - 1] - outline[corner];
            Vector2 onward = outline[corner + 1] - outline[corner];
            float bevel = MathF.Min(MathF.Min(back.Length(), onward.Length()) * 0.24f, reach);
            float wear = Math.Clamp(onward.Normalized().Cross(back.Normalized()), -0.6f, 0.6f);
            places.AddRange([(outline[corner] + (back.Normalized() * bevel * 2), 0), (outline[corner] + (back.Normalized() * bevel), wear), (outline[corner] + (onward.Normalized() * bevel), wear), (outline[corner] + (onward.Normalized() * bevel * 2), 0)]);
        }

        places.Add((outline[^1], 0));
        return [.. places];
    }
}
