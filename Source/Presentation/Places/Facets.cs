namespace Markwardt.LingeringSky;

/// <summary>
/// Gathers the faces of a part of a place on whichever thread builds it. The color of a corner holds its tint and the light painted on
/// it, with a half for none, and its second coordinates hold its picture and its trait.
/// </summary>
internal sealed class Facets
{
    private readonly List<Vector3> places = [];
    private readonly List<Vector3> normals = [];
    private readonly List<Color> tints = [];
    private readonly List<Vector2> coords = [];
    private readonly List<Vector2> traits = [];
    private readonly List<int> order = [];
    private (Vector3[] Places, Vector3[] Normals, Color[] Tints, Vector2[] Coords, Vector2[] Traits, int[] Order)? seal;

    /// <summary>The number of corners gathered so far.</summary>
    public int Corners => places.Count;

    /// <summary>The number of triangles gathered so far.</summary>
    public int Triangles => order.Count / 3;

    /// <summary>Where the corners are.</summary>
    public IReadOnlyList<Vector3> Places => places;

    /// <summary>The colors of the corners, with the light painted on them.</summary>
    public IReadOnlyList<Color> Tints => tints;

    /// <summary>The places of the corners on their picture.</summary>
    public IReadOnlyList<Vector2> Coords => coords;

    /// <summary>Adds a corner that faces can share.</summary>
    /// <param name="place">Where it is.</param>
    /// <param name="normal">Which way the surface faces there.</param>
    /// <param name="tint">Its color.</param>
    /// <param name="light">The light painted on it, from minus one to one.</param>
    /// <param name="coord">Its place on the picture.</param>
    /// <param name="trait">Its picture and its trait.</param>
    /// <returns>Its number.</returns>
    public int Add(Vector3 place, Vector3 normal, Color tint, float light, Vector2 coord, Vector2 trait)
    {
        places.Add(place);
        normals.Add(normal);
        tints.Add(tint with { A = Math.Clamp(0.5f + (light * 0.5f), 0, 1) });
        coords.Add(coord);
        traits.Add(trait);
        return places.Count - 1;
    }

    /// <summary>Adds a face of three corners, turned to the side its corners face.</summary>
    /// <param name="a">The first corner.</param>
    /// <param name="b">The second corner.</param>
    /// <param name="c">The third corner.</param>
    public void Triangle(int a, int b, int c)
    {
        Vector3 normal = (places[c] - places[a]).Cross(places[b] - places[a]);

        if (normal.LengthSquared() < 1e-12f)
        {
            return;
        }

        order.Add(a);

        if (normal.Dot(normals[a] + normals[b] + normals[c]) >= 0)
        {
            order.Add(b);
            order.Add(c);
        }
        else
        {
            order.Add(c);
            order.Add(b);
        }
    }

    /// <summary>Adds a face of four corners, given in order around it.</summary>
    /// <param name="a">The first corner.</param>
    /// <param name="b">The second corner.</param>
    /// <param name="c">The third corner.</param>
    /// <param name="d">The fourth corner.</param>
    public void Quad(int a, int b, int c, int d)
    {
        Triangle(a, b, c);
        Triangle(a, c, d);
    }

    /// <summary>Takes over everything another one has gathered.</summary>
    /// <param name="other">The other one.</param>
    public void Append(Facets other)
    {
        int first = places.Count;
        places.AddRange(other.places);
        normals.AddRange(other.normals);
        tints.AddRange(other.tints);
        coords.AddRange(other.coords);
        traits.AddRange(other.traits);
        order.EnsureCapacity(order.Count + other.order.Count);

        foreach (int corner in other.order)
        {
            order.Add(corner + first);
        }
    }

    /// <summary>Gets every face it has.</summary>
    /// <returns>The corners of each.</returns>
    public IEnumerable<(Vector3 A, Vector3 B, Vector3 C)> Faces()
    {
        for (int index = 0; index + 2 < order.Count; index += 3)
        {
            yield return (places[order[index]], places[order[index + 1]], places[order[index + 2]]);
        }
    }

    /// <summary>Gets the numbers of the corners of every face it has.</summary>
    /// <returns>The numbers of the three corners of each.</returns>
    public IEnumerable<(int A, int B, int C)> Triples()
    {
        for (int index = 0; index + 2 < order.Count; index += 3)
        {
            yield return (order[index], order[index + 1], order[index + 2]);
        }
    }

    /// <summary>Lays everything out the way the engine takes it, so that the main thread does not have to. Nothing is added afterward.</summary>
    public void Seal()
        => seal ??= ([.. places], [.. normals], [.. tints], [.. coords], [.. traits], [.. order]);

    /// <summary>Adds what was gathered to a mesh as a surface of its own. Only the main thread may do so.</summary>
    /// <param name="mesh">The mesh.</param>
    /// <param name="material">What it is shown with.</param>
    public void Commit(ArrayMesh mesh, Material material)
    {
        if (order.Count == 0)
        {
            return;
        }

        Seal();
        Godot.Collections.Array arrays = [];
        arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = seal!.Value.Places;
        arrays[(int)Mesh.ArrayType.Normal] = seal.Value.Normals;
        arrays[(int)Mesh.ArrayType.Color] = seal.Value.Tints;
        arrays[(int)Mesh.ArrayType.TexUV] = seal.Value.Coords;
        arrays[(int)Mesh.ArrayType.TexUV2] = seal.Value.Traits;
        arrays[(int)Mesh.ArrayType.Index] = seal.Value.Order;
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
        mesh.SurfaceSetMaterial(mesh.GetSurfaceCount() - 1, material);
    }
}
