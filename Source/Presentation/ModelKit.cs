namespace Markwardt.ActionSim;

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

    /// <summary>Gets a shader.</summary>
    /// <param name="name">Its name under <c>Shaders</c> without the ending.</param>
    /// <returns>The shader.</returns>
    Shader Shader(string name);

    /// <summary>Gets a material in the flat, outlined style of the game.</summary>
    /// <param name="color">The color in the light.</param>
    /// <param name="gloss">How strong the highlight is.</param>
    /// <param name="glow">How much it shines in its own color.</param>
    /// <param name="isOutlined">Whether a dark line is drawn around it.</param>
    /// <returns>The material, shared by everything that asks for the same.</returns>
    Material Toon(Color color, float gloss = 0, float glow = 0, bool isOutlined = true);

    /// <summary>Makes a material of one of the effect shaders, whose look is set on each thing that uses it.</summary>
    /// <param name="shader">The name of the shader.</param>
    /// <returns>The material, shared by everything that asks for the same shader.</returns>
    ShaderMaterial Effect(string shader);

    /// <summary>Makes a rounded limb that runs from the origin along positive Y.</summary>
    /// <param name="length">How long it is between the middles of its round ends.</param>
    /// <param name="from">The radius at the origin.</param>
    /// <param name="to">The radius at the far end.</param>
    /// <returns>The mesh.</returns>
    Mesh Limb(float length, float from, float to);

    /// <summary>Makes a shape by turning an outline around the Y axis.</summary>
    /// <param name="profile">The outline from bottom to top, as radius and height.</param>
    /// <returns>The mesh.</returns>
    Mesh Lathe(params Vector2[] profile);

    /// <summary>Makes a blade with a diamond cross section that runs from the origin along positive Y to a point.</summary>
    /// <param name="length">How long it is.</param>
    /// <param name="width">How wide it is along X.</param>
    /// <param name="thickness">How thick it is along Z.</param>
    /// <param name="taper">Where along its length it starts to narrow toward the point.</param>
    /// <returns>The mesh.</returns>
    Mesh Blade(float length, float width, float thickness, float taper = 0.75f);

    /// <summary>Makes a flat plate from an outline in the XY plane.</summary>
    /// <param name="depth">How thick it is along Z.</param>
    /// <param name="outline">The corners of the outline.</param>
    /// <returns>The mesh.</returns>
    Mesh Plate(float depth, params Vector2[] outline);

    /// <summary>Makes a box.</summary>
    /// <param name="size">Its size.</param>
    /// <returns>The mesh.</returns>
    Mesh Box(Vector3 size);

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
    private readonly int sides = 14;
    private readonly int arc = 5;
    private Texture2D? noise;
    private Material? outline;

    /// <inheritdoc />
    public Mesh Ball => Cached("ball", () => new SphereMesh { Radius = 1, Height = 2, RadialSegments = 20, Rings = 10 });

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
    public Material Toon(Color color, float gloss = 0, float glow = 0, bool isOutlined = true)
    {
        string key = $"{color.ToRgba32():x8}/{gloss:0.00}/{glow:0.00}/{isOutlined}";

        if (!materials.TryGetValue(key, out Material? material))
        {
            ShaderMaterial toon = new() { Shader = Shader("Toon") };
            toon.SetShaderParameter("albedo", color);
            toon.SetShaderParameter("shade", ShadeOf(color));
            toon.SetShaderParameter("gloss", gloss);
            toon.SetShaderParameter("glow", color);
            toon.SetShaderParameter("glow_energy", glow);
            toon.SetShaderParameter("rim", glow > 0 ? 0 : 0.28f);

            if (isOutlined)
            {
                toon.NextPass = outline ??= new ShaderMaterial { Shader = Shader("Outline") };
            }

            material = toon;
            materials.Add(key, material);
        }

        return material;
    }

    /// <inheritdoc />
    public ShaderMaterial Effect(string shader)
    {
        if (!effects.TryGetValue(shader, out ShaderMaterial? material))
        {
            material = new ShaderMaterial { Shader = Shader(shader) };

            if (shader is "Aura" or "Beam")
            {
                material.SetShaderParameter("noise", Noise);
            }

            effects.Add(shader, material);
        }

        return material;
    }

    /// <inheritdoc />
    public Mesh Limb(float length, float from, float to)
        => Cached($"limb/{length:0.000}/{from:0.000}/{to:0.000}", () =>
        {
            List<Vector2> profile = [];

            for (int step = 0; step <= arc; step++)
            {
                float angle = MathF.PI * 0.5f * step / arc;
                profile.Add(new Vector2(MathF.Sin(angle) * from, -MathF.Cos(angle) * from));
            }

            for (int step = 0; step <= arc; step++)
            {
                float angle = MathF.PI * 0.5f * step / arc;
                profile.Add(new Vector2(MathF.Cos(angle) * to, length + (MathF.Sin(angle) * to)));
            }

            return Turn(profile);
        });

    /// <inheritdoc />
    public Mesh Lathe(params Vector2[] profile)
        => Cached($"lathe/{string.Join('/', profile.Select(point => $"{point.X:0.000},{point.Y:0.000}"))}", () => Turn(profile));

    /// <inheritdoc />
    public Mesh Blade(float length, float width, float thickness, float taper = 0.75f)
        => Cached($"blade/{length:0.000}/{width:0.000}/{thickness:0.000}/{taper:0.00}", () =>
        {
            SurfaceTool tool = new();
            tool.Begin(Mesh.PrimitiveType.Triangles);
            Vector3 inside = new(0, length * 0.4f, 0);
            Vector3[] low = Diamond(0, width * 0.5f, thickness * 0.5f);
            Vector3[] high = Diamond(length * taper, width * 0.42f, thickness * 0.42f);
            Vector3 tip = new(0, length, 0);

            for (int corner = 0; corner < 4; corner++)
            {
                int next = (corner + 1) % 4;
                Face(tool, inside, low[corner], low[next], high[next], high[corner]);
                Face(tool, inside, high[corner], high[next], tip);
            }

            Face(tool, inside, low[0], low[1], low[2], low[3]);
            return tool.Commit();
        });

    /// <inheritdoc />
    public Mesh Plate(float depth, params Vector2[] outline)
        => Cached($"plate/{depth:0.000}/{string.Join('/', outline.Select(point => $"{point.X:0.000},{point.Y:0.000}"))}", () =>
        {
            SurfaceTool tool = new();
            tool.Begin(Mesh.PrimitiveType.Triangles);
            int[] corners = Geometry2D.TriangulatePolygon(outline);
            Vector2 middle = outline.Aggregate(Vector2.Zero, (sum, point) => sum + point) / outline.Length;
            Vector3 inside = new(middle.X, middle.Y, 0);
            float half = depth * 0.5f;

            for (int index = 0; index + 2 < corners.Length; index += 3)
            {
                Vector2 a = outline[corners[index]];
                Vector2 b = outline[corners[index + 1]];
                Vector2 c = outline[corners[index + 2]];
                Vector3 near = ((new Vector3(a.X, a.Y, 0) + new Vector3(b.X, b.Y, 0) + new Vector3(c.X, c.Y, 0)) / 3) + new Vector3(0, 0, half * 0.5f);
                Face(tool, near - new Vector3(0, 0, half), new Vector3(a.X, a.Y, half), new Vector3(b.X, b.Y, half), new Vector3(c.X, c.Y, half));
                Face(tool, near - new Vector3(0, 0, half * 0.1f), new Vector3(a.X, a.Y, -half), new Vector3(b.X, b.Y, -half), new Vector3(c.X, c.Y, -half));
            }

            for (int index = 0; index < outline.Length; index++)
            {
                Vector2 a = outline[index];
                Vector2 b = outline[(index + 1) % outline.Length];
                Face(tool, inside, new Vector3(a.X, a.Y, half), new Vector3(b.X, b.Y, half), new Vector3(b.X, b.Y, -half), new Vector3(a.X, a.Y, -half));
            }

            return tool.Commit();
        });

    /// <inheritdoc />
    public Mesh Box(Vector3 size)
        => Cached($"box/{size.X:0.000}/{size.Y:0.000}/{size.Z:0.000}", () => new BoxMesh { Size = size });

    /// <inheritdoc />
    public Mesh Tube(float radius, float height)
        => Cached($"tube/{radius:0.000}/{height:0.000}", () => Turn([new Vector2(radius, 0), new Vector2(radius, height * 0.5f), new Vector2(radius, height)]));

    // The shade keeps the hue and leans toward a cool violet, which is what makes the flat colors read as painted.
    private Color ShadeOf(Color color)
    {
        Color cool = new(0.5f, 0.46f, 0.74f);
        return cool.Lerp(new Color(0.62f, 0.6f, 0.78f), color.V * 0.5f);
    }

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

    // Adds a flat face of three or four corners, turned so that it looks away from a point inside the shape.
    private void Face(SurfaceTool tool, Vector3 inside, params Vector3[] corners)
    {
        Vector3 normal = (corners[1] - corners[0]).Cross(corners[2] - corners[0]).Normalized();
        bool outward = normal.Dot(corners[0] - inside) >= 0;
        normal = outward ? normal : -normal;

        for (int index = 1; index + 1 < corners.Length; index++)
        {
            Vector3[] triangle = outward ? [corners[0], corners[index + 1], corners[index]] : [corners[0], corners[index], corners[index + 1]];

            foreach (Vector3 corner in triangle)
            {
                tool.SetNormal(normal);
                tool.SetUV(new Vector2(corner.X, corner.Y));
                tool.AddVertex(corner);
            }
        }
    }

    private ArrayMesh Turn(IReadOnlyList<Vector2> profile)
    {
        SurfaceTool tool = new();
        tool.Begin(Mesh.PrimitiveType.Triangles);
        int rows = profile.Count;

        for (int row = 0; row < rows; row++)
        {
            Vector2 along = profile[Math.Min(row + 1, rows - 1)] - profile[Math.Max(row - 1, 0)];
            Vector2 away = along.LengthSquared() > 0.0000001f ? new Vector2(along.Y, -along.X).Normalized() : Vector2.Right;

            for (int side = 0; side <= sides; side++)
            {
                float angle = MathF.Tau * side / sides;
                Vector3 around = new(MathF.Cos(angle), 0, MathF.Sin(angle));
                tool.SetNormal(new Vector3(around.X * away.X, away.Y, around.Z * away.X).Normalized());
                tool.SetUV(new Vector2((float)side / sides, (float)row / (rows - 1)));
                tool.AddVertex(new Vector3(around.X * profile[row].X, profile[row].Y, around.Z * profile[row].X));
            }
        }

        for (int row = 0; row + 1 < rows; row++)
        {
            for (int side = 0; side < sides; side++)
            {
                int a = (row * (sides + 1)) + side;
                int b = a + sides + 1;
                tool.AddIndex(a);
                tool.AddIndex(a + 1);
                tool.AddIndex(b);
                tool.AddIndex(b);
                tool.AddIndex(a + 1);
                tool.AddIndex(b + 1);
            }
        }

        return tool.Commit();
    }
}
