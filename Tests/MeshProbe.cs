namespace Markwardt.LingeringSky;

/// <summary>Reads what a mesh is made of, for the tests of the shapes and bodies that are built in code.</summary>
internal sealed class MeshProbe
{
    /// <summary>Lists the triangles of a mesh that have an area.</summary>
    /// <param name="mesh">The mesh.</param>
    /// <returns>The corners of each triangle and the sum of the normals at them.</returns>
    public IEnumerable<(Vector3[] Corners, Vector3 Normal)> Triangles(Mesh mesh)
    {
        for (int surface = 0; surface < mesh.GetSurfaceCount(); surface++)
        {
            Godot.Collections.Array arrays = mesh.SurfaceGetArrays(surface);
            Vector3[] corners = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
            Vector3[] normals = arrays[(int)Mesh.ArrayType.Normal].AsVector3Array();
            int[] order = arrays[(int)Mesh.ArrayType.Index].AsInt32Array();

            if (order.Length == 0)
            {
                order = [.. Enumerable.Range(0, corners.Length)];
            }

            for (int index = 0; index + 2 < order.Length; index += 3)
            {
                Vector3[] triangle = [corners[order[index]], corners[order[index + 1]], corners[order[index + 2]]];

                if ((triangle[2] - triangle[0]).Cross(triangle[1] - triangle[0]).Length() > 0.0000001f)
                {
                    yield return (triangle, normals[order[index]] + normals[order[index + 1]] + normals[order[index + 2]]);
                }
            }
        }
    }

    /// <summary>Tells which way a mesh is wound.</summary>
    /// <param name="mesh">The mesh.</param>
    /// <returns>The share of its triangles whose corners run clockwise seen from where their normals point.</returns>
    public float Winding(Mesh mesh)
    {
        (Vector3[] Corners, Vector3 Normal)[] triangles = [.. Triangles(mesh)];
        return triangles.Length == 0 ? 0.5f : triangles.Count(triangle => (triangle.Corners[2] - triangle.Corners[0]).Cross(triangle.Corners[1] - triangle.Corners[0]).Dot(triangle.Normal) > 0) / (float)triangles.Length;
    }

    /// <summary>Counts the edges at which a mesh is open, which are those that only one triangle runs along. A mesh without any cannot be looked into from anywhere.</summary>
    /// <param name="mesh">The mesh.</param>
    /// <returns>The number of open edges.</returns>
    public int Gaps(Mesh mesh)
    {
        Dictionary<(Vector3I From, Vector3I To), int> edges = [];

        foreach ((Vector3[] corners, Vector3 _) in Triangles(mesh))
        {
            // Corners at the same place are told apart by their normals, so they are matched by where they are, to a tenth of a millimeter.
            Vector3I[] places = [.. corners.Select(corner => (Vector3I)(corner * 10000).Round())];

            for (int index = 0; index < places.Length; index++)
            {
                (Vector3I, Vector3I) edge = (places[index], places[(index + 1) % places.Length]);
                edges[edge] = edges.GetValueOrDefault(edge) + 1;
            }
        }

        return edges.Sum(edge => Math.Max(0, edge.Value - edges.GetValueOrDefault((edge.Key.To, edge.Key.From))));
    }

    /// <summary>Measures how much of a part of a body lies in the same plane as another part that looks the same way. Neither is in front there, so the two flicker as if they had holes.</summary>
    /// <param name="part">The part, which has to be in the tree.</param>
    /// <param name="other">The other part.</param>
    /// <returns>The area they share, in square millimeters.</returns>
    public float Shared(MeshInstance3D part, MeshInstance3D other)
    {
        if (!(part.GlobalTransform * part.GetAabb()).Grow(0.001f).Intersects(other.GlobalTransform * other.GetAabb()))
        {
            return 0;
        }

        int steps = 12;
        int points = (steps + 1) * (steps + 2) / 2;
        float area = 0;
        (Vector3[] Corners, Vector3 Normal)[] faces = Faces(other);

        foreach ((Vector3[] corners, Vector3 normal) in Faces(part))
        {
            Vector3 along = corners[1] - corners[0];
            Vector3 across = corners[2] - corners[0];
            float slope = MathF.Max(along.Length(), across.Length()) * 0.045f;

            foreach ((Vector3[] facing, Vector3 way) in faces)
            {
                if (normal.Dot(way) < 0.999f || MathF.Abs((corners[0] - facing[0]).Dot(way)) > 0.0005f + slope)
                {
                    continue;
                }

                int shared = 0;

                for (int first = 0; first <= steps; first++)
                {
                    for (int second = 0; first + second <= steps; second++)
                    {
                        Vector3 point = corners[0] + (along * first / steps) + (across * second / steps);
                        shared += MathF.Abs((point - facing[0]).Dot(way)) < 0.0005f && Holds(facing, way, point) ? 1 : 0;
                    }
                }

                area += along.Cross(across).Length() * 500000 * shared / points;
            }
        }

        return area;
    }

    /// <summary>Looks at a mesh from all around for places where the back of a face is what lies in front. The engine draws no backs, so the mesh could be looked into there as if a face was missing.</summary>
    /// <param name="mesh">The mesh.</param>
    /// <returns>The side from which most of such places are seen, and their share of the picture from there.</returns>
    public (Vector3 Side, float Share) Holes(Mesh mesh)
        => Look([.. Triangles(mesh).SelectMany(triangle => triangle.Corners)]);

    /// <summary>Looks at a body from all around for places where the back of a face is what lies in front.</summary>
    /// <param name="parts">The parts of the body, which have to be in the tree.</param>
    /// <returns>The side from which most of such places are seen, and their share of the picture from there.</returns>
    public (Vector3 Side, float Share) Holes(IEnumerable<MeshInstance3D> parts)
        => Look([.. parts.SelectMany(Faces).SelectMany(face => face.Corners)]);

    /// <summary>Finds where the edges of some faces go through others.</summary>
    /// <param name="faces">The faces whose edges are followed.</param>
    /// <param name="others">The faces they may go through.</param>
    /// <returns>The places where one of them does.</returns>
    public IReadOnlyList<Vector3> Crossings(IReadOnlyList<Vector3[]> faces, IReadOnlyList<Vector3[]> others)
    {
        ConcurrentBag<Vector3> places = [];
        (Vector3[] Face, Vector3 Normal, Aabb Box)[] walls = [.. others.Select(face => (face, (face[2] - face[0]).Cross(face[1] - face[0]), new Aabb(face[0], Vector3.Zero).Expand(face[1]).Expand(face[2]).Grow(0.0001f)))];
        Parallel.For(0, faces.Count * 3, edge =>
        {
            Vector3 from = faces[edge / 3][edge % 3];
            Vector3 to = faces[edge / 3][(edge + 1) % 3];

            foreach ((Vector3[] face, Vector3 normal, Aabb box) in walls)
            {
                float before = normal.Dot(from - face[0]);
                float after = normal.Dot(to - face[0]);

                if ((before > 0) != (after > 0) && box.IntersectsSegment(from, to) && from.Lerp(to, before / (before - after)) is { } place && Holds(face, normal, place))
                {
                    places.Add(place);
                }
            }
        });
        return [.. places];
    }

    /// <summary>Follows rays until they meet the front of a face.</summary>
    /// <param name="mesh">The mesh.</param>
    /// <param name="rays">Where each ray starts and the way it takes.</param>
    /// <returns>For each ray the number of the corner of the mesh nearest to where it ends, or minus one for a ray that meets nothing.</returns>
    public int[] Hits(Mesh mesh, IReadOnlyList<(Vector3 From, Vector3 Way)> rays)
    {
        Godot.Collections.Array arrays = mesh.SurfaceGetArrays(0);
        Vector3[] corners = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
        int[] order = arrays[(int)Mesh.ArrayType.Index].AsInt32Array();
        int[] hits = new int[rays.Count];
        Parallel.For(0, rays.Count, ray =>
        {
            (Vector3 from, Vector3 way) = rays[ray];
            float nearest = float.MaxValue;
            hits[ray] = -1;

            for (int index = 0; index + 2 < order.Length; index += 3)
            {
                Vector3 corner = corners[order[index]];
                Vector3 first = corners[order[index + 1]] - corner;
                Vector3 second = corners[order[index + 2]] - corner;
                Vector3 normal = second.Cross(first);
                float slope = normal.Dot(way);

                // Faces turned away from the ray are as good as not there.
                if (slope > -1e-12f)
                {
                    continue;
                }

                float distance = normal.Dot(corner - from) / slope;
                Vector3 off = from + (way * distance) - corner;
                float across = second.Cross(off).Dot(normal) / normal.LengthSquared();
                float along = off.Cross(first).Dot(normal) / normal.LengthSquared();

                if (distance > 0 && distance < nearest && across >= 0 && along >= 0 && across + along <= 1)
                {
                    nearest = distance;
                    hits[ray] = order[index + (across > 0.5f ? 1 : along > 0.5f ? 2 : 0)];
                }
            }
        });
        return hits;
    }

    /// <summary>Tells how much of a mesh faces away from its middle.</summary>
    /// <param name="mesh">The mesh.</param>
    /// <returns>The share of its triangles whose normals point away from the middle of the box around it.</returns>
    public float Outward(Mesh mesh)
    {
        Vector3 middle = mesh.GetAabb().GetCenter();
        (Vector3[] Corners, Vector3 Normal)[] triangles = [.. Triangles(mesh)];
        return triangles.Length == 0 ? 0 : triangles.Count(triangle => (((triangle.Corners[0] + triangle.Corners[1] + triangle.Corners[2]) / 3) - middle).Dot(triangle.Normal) > -0.0001f) / (float)triangles.Length;
    }

    // The corners of the faces come one after the other, three for each.
    private (Vector3 Side, float Share) Look(Vector3[] corners)
    {
        List<Vector3> sides = [];

        foreach (int x in new[] { -1, 0, 1 })
        {
            foreach (int y in new[] { -1, 0, 1 })
            {
                foreach (int z in new[] { -1, 0, 1 })
                {
                    // From right below one looks past the shoes up into the legs of trousers, but nobody ever sees a body from there.
                    if ((x, y, z) != (0, 0, 0) && (x, y, z) != (0, -1, 0))
                    {
                        // A little off the straight ways, along which many faces are seen exactly edge on.
                        sides.Add(new Vector3(x + 0.07f, y + 0.045f, z - 0.03f).Normalized());
                    }
                }
            }
        }

        (Vector3 Side, float Share)[] views = new (Vector3, float)[sides.Count];
        Parallel.For(0, sides.Count, index => views[index] = (sides[index], Look(corners, sides[index])));
        return views.MaxBy(view => view.Share);
    }

    // Draws the faces as seen from one side and tells how much of the picture shows a back.
    private float Look(Vector3[] corners, Vector3 side)
    {
        int size = 260;
        float bias = 0.0015f;
        Basis view = Basis.LookingAt(-side, MathF.Abs(side.Y) > 0.9f ? Vector3.Right : Vector3.Up).Transposed();
        Vector3[] seen = new Vector3[corners.Length];
        Vector3 low = Vector3.Inf;
        Vector3 high = -Vector3.Inf;

        for (int corner = 0; corner < corners.Length; corner++)
        {
            seen[corner] = view * corners[corner];
            low = low.Min(seen[corner]);
            high = high.Max(seen[corner]);
        }

        float scale = (size - 1) / MathF.Max(high.X - low.X, high.Y - low.Y);
        float[] fronts = new float[size * size];
        float[] backs = new float[size * size];
        fronts.AsSpan().Fill(float.MinValue);
        backs.AsSpan().Fill(float.MinValue);

        for (int face = 0; face < seen.Length; face += 3)
        {
            (float ax, float ay) = ((seen[face].X - low.X) * scale, (seen[face].Y - low.Y) * scale);
            (float bx, float by) = (((seen[face + 1].X - low.X) * scale) - ax, ((seen[face + 1].Y - low.Y) * scale) - ay);
            (float cx, float cy) = (((seen[face + 2].X - low.X) * scale) - ax, ((seen[face + 2].Y - low.Y) * scale) - ay);
            float area = (bx * cy) - (by * cx);

            if (MathF.Abs(area) < 0.000001f)
            {
                continue;
            }

            float[] nearest = area < 0 ? fronts : backs;
            int bottom = Math.Max((int)MathF.Ceiling(ay + MathF.Min(0, MathF.Min(by, cy))), 0);
            int top = Math.Min((int)MathF.Floor(ay + MathF.Max(0, MathF.Max(by, cy))), size - 1);
            int left = Math.Max((int)MathF.Ceiling(ax + MathF.Min(0, MathF.Min(bx, cx))), 0);
            int right = Math.Min((int)MathF.Floor(ax + MathF.Max(0, MathF.Max(bx, cx))), size - 1);

            for (int y = bottom; y <= top; y++)
            {
                for (int x = left; x <= right; x++)
                {
                    float second = (((x - ax) * cy) - ((y - ay) * cx)) / area;
                    float third = ((bx * (y - ay)) - (by * (x - ax))) / area;

                    if (second >= 0 && third >= 0 && second + third <= 1)
                    {
                        float depth = seen[face].Z + ((seen[face + 1].Z - seen[face].Z) * second) + ((seen[face + 2].Z - seen[face].Z) * third);
                        nearest[(y * size) + x] = MathF.Max(nearest[(y * size) + x], depth);
                    }
                }
            }
        }

        int covered = 0;
        int open = 0;

        for (int pixel = 0; pixel < fronts.Length; pixel++)
        {
            covered += fronts[pixel] > float.MinValue || backs[pixel] > float.MinValue ? 1 : 0;
            open += backs[pixel] > fronts[pixel] + bias ? 1 : 0;
        }

        return open / (float)Math.Max(covered, 1);
    }

    // The faces of a part where they are in the world.
    private (Vector3[] Corners, Vector3 Normal)[] Faces(MeshInstance3D part)
        => [.. Triangles(part.Mesh).Select(triangle => triangle.Corners.Select(corner => part.GlobalTransform * corner).ToArray()).Select(corners => (corners, (corners[2] - corners[0]).Cross(corners[1] - corners[0]).Normalized()))];

    // A point is within a triangle when it lies on the same side of all three edges.
    private bool Holds(Vector3[] corners, Vector3 normal, Vector3 point)
    {
        float first = (corners[1] - corners[0]).Cross(point - corners[0]).Dot(normal);
        float second = (corners[2] - corners[1]).Cross(point - corners[1]).Dot(normal);
        float third = (corners[0] - corners[2]).Cross(point - corners[2]).Dot(normal);
        return (first >= 0 && second >= 0 && third >= 0) || (first <= 0 && second <= 0 && third <= 0);
    }
}
