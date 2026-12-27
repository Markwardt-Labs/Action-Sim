namespace Markwardt.LingeringSky;

/// <summary>
/// Gathers the surface of a body while it is built. Everything is wrapped around limbs, follows bones and is painted on sheets of one
/// canvas, on which whoever wraps a surface goes on painting afterwards.
/// </summary>
/// <param name="canvas">The canvas.</param>
internal sealed class Sculpt(Canvas canvas)
{
    private readonly List<Corner> corners = [];
    private readonly List<int> faces = [];
    private readonly Dictionary<Paint, Sheet> swatches = [];
    private readonly List<SpringChain> chains = [];
    private readonly int samples = 20;
    private readonly float sideShade = 0.26f;
    private readonly float underShade = 0.3f;
    private readonly float topLight = 0.08f;
    private Vector3[] normals = [];

    private int Free => BodyRig.Count + chains.Sum(chain => chain.Joints.Count - 1);

    /// <summary>The canvas the body is painted on.</summary>
    public Canvas Canvas => canvas;

    /// <summary>The tails that swing on the body, whose bones follow those of the skeleton in this order.</summary>
    public IReadOnlyList<SpringChain> Chains => chains;

    /// <summary>The number of triangles gathered so far.</summary>
    public int Triangles => faces.Count / 3;

    /// <summary>The bones whose surfaces are rigid parts of their own, for a body whose parts are moved one by one, or nothing for one that bends.</summary>
    public IReadOnlyList<int> Parts => corners.Any(corner => corner.Bind.SecondShare > 0) ? [] : [.. corners.Select(corner => corner.Bind.First).Distinct()];

    /// <summary>Adds a corner that faces can share.</summary>
    /// <param name="corner">The corner.</param>
    /// <returns>Its number.</returns>
    public int Add(Corner corner)
    {
        corners.Add(corner);
        return corners.Count - 1;
    }

    /// <summary>Adds a face of three corners.</summary>
    /// <param name="a">The first corner.</param>
    /// <param name="b">The second corner.</param>
    /// <param name="c">The third corner.</param>
    public void Triangle(int a, int b, int c)
        => faces.AddRange([a, b, c]);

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

    /// <summary>Adds a tail that swings.</summary>
    /// <param name="root">The bone it hangs on.</param>
    /// <param name="joints">Where its joints are at rest, from the one it hangs by to its end.</param>
    /// <param name="stiffness">How strongly it returns to the way it hangs at rest.</param>
    /// <param name="drag">How much of its swing it loses with every step.</param>
    /// <param name="weight">How strongly it is pulled down.</param>
    /// <returns>Gets the bones a place follows at a share of the length of the tail.</returns>
    public Func<float, Bind> Tail(BodyBone root, IReadOnlyList<Vector3> joints, float stiffness = 0.6f, float drag = 0.25f, float weight = 0.25f)
        => Tail(new SpringChain(root, joints, stiffness, drag, weight));

    /// <inheritdoc cref="Tail(BodyBone, IReadOnlyList{Vector3}, float, float, float)" />
    /// <param name="chain">The tail.</param>
    public Func<float, Bind> Tail(SpringChain chain)
    {
        int first = Free;
        int segments = chain.Joints.Count - 1;
        chains.Add(chain);
        return along =>
        {
            float place = Math.Clamp(along, 0, 1) * segments;
            int segment = Math.Min((int)place, segments - 1);
            float within = place - segment;
            Bind here = Bind.To(first + segment);

            if (within < 0.35f)
            {
                return (segment == 0 ? Bind.To(chain.Root) : Bind.To(first + segment - 1)).Mix(here, 0.5f + (within / 0.7f));
            }

            return within > 0.65f && segment < segments - 1 ? here.Mix(Bind.To(first + segment + 1), (within - 0.65f) / 0.7f) : here;
        };
    }

    /// <summary>Adds a cloth that swings: tails side by side, each sewn to the next.</summary>
    /// <param name="tails">The tails in order, each with as many joints as the others.</param>
    /// <param name="isClosed">Whether the last one is sewn to the first, for a cloth that goes all the way around.</param>
    /// <returns>Gets the bones a place follows from where it is across the cloth, counted in tails from the first one, and at a share of their length.</returns>
    public Func<float, float, Bind> Drape(IReadOnlyList<SpringChain> tails, bool isClosed = false)
    {
        int first = chains.Count;
        Func<float, Bind>[] strips = [.. tails.Select((tail, index) => Tail(tail with { Beside = index > 0 ? first + index - 1 : isClosed ? first + tails.Count - 1 : -1 }))];
        return (across, along) =>
        {
            float place = isClosed ? Mathf.PosMod(across, strips.Length) : Math.Clamp(across, 0, strips.Length - 1);
            int strip = Math.Min((int)place, strips.Length - 1);
            return strips[strip](along).Mix(strips[(strip + 1) % strips.Length](along), place - strip);
        };
    }

    /// <summary>Gets a sheet of nothing but one paint, for what needs no picture: linings, soles, the backs of things.</summary>
    /// <param name="paint">The paint.</param>
    /// <returns>The sheet, shared by everything that asks for the same paint.</returns>
    public Sheet Swatch(Paint paint)
    {
        if (!swatches.TryGetValue(paint, out Sheet? sheet))
        {
            sheet = canvas.Add(new Sheet(paint, (0, 1), (0, 1), [0.012f], 0.012f) { Unevenness = 0 });
            swatches.Add(paint, sheet);
        }

        return sheet;
    }

    /// <summary>Lays out the sheet of a surface, as wide and as long as the surface itself, without building it: for surfaces that are bent in different ways but are to share one sheet.</summary>
    /// <param name="shell">The surface.</param>
    /// <returns>The sheet.</returns>
    public Sheet Lay(Shell shell)
    {
        float[] girths = new float[samples + 1];
        float left = float.MaxValue;
        float right = float.MinValue;

        for (int row = 0; row <= samples; row++)
        {
            float along = Mathf.Lerp(shell.From, shell.To, (float)row / samples);
            (float first, float last) = shell.Span?.Invoke(along) ?? (-0.5f, 0.5f);
            left = MathF.Min(left, first);
            right = MathF.Max(right, last);
            girths[row] = Walk(shell, share => (along, Mathf.Lerp(first, last, share))) / (last - first);
        }

        float middle = (left + right) * 0.5f;
        float quarter = (right - left) * 0.25f;
        float length = new[] { middle - quarter, middle, middle + quarter }.Average(turn => Walk(shell, share => (Mathf.Lerp(shell.From, shell.To, share), turn)));
        return canvas.Add(new Sheet(shell.Paint, (left, right), (shell.From, shell.To), girths, length / MathF.Abs(shell.To - shell.From), shell.Fineness, shell.Span));
    }

    /// <summary>Wraps a surface around a limb. One that goes all the way around has its seam behind, opposite of where the way around the limb starts.</summary>
    /// <param name="shell">The surface.</param>
    /// <returns>The sheet it is painted on.</returns>
    public Sheet Wrap(Shell shell)
    {
        int mark = Triangles;
        bool isWhole = shell.Span is null;
        Sheet sheet = shell.Sheet ?? Lay(shell);
        int[,] outer = new int[shell.Rings + 1, shell.Sides + 1];
        int[,]? inner = shell.Thickness > 0 ? new int[shell.Rings + 1, shell.Sides + 1] : null;
        Sheet lining = Swatch(shell.Lining ?? shell.Paint.Lit(-0.45f));

        for (int ring = 0; ring <= shell.Rings; ring++)
        {
            float share = (float)ring / shell.Rings;
            float along = Mathf.Lerp(shell.From, shell.To, shell.Rows?.Invoke(share) ?? share);
            (float first, float last) = shell.Span?.Invoke(along) ?? (-0.5f, 0.5f);

            for (int column = 0; column <= shell.Sides; column++)
            {
                float across = (float)column / shell.Sides;
                float turn = Mathf.Lerp(first, last, shell.Columns?.Invoke(across) ?? across);
                float ease = shell.Ease?.Invoke(along, turn) ?? 0;
                bool isTwin = isWhole && column == shell.Sides;
                Bind bind = shell.Limb.Bind(along, turn);
                outer[ring, column] = Add(new Corner(shell.Limb.At(along, turn, ease), bind, sheet, sheet.Place(turn, along))
                {
                    Light = shell.Light?.Invoke(along, turn) ?? 0,
                    Feature = shell.Feature?.Invoke(along, turn) ?? default,
                    Facing = shell.Facing?.Invoke(along, turn),
                    Twin = isTwin ? outer[ring, 0] : null
                });

                if (inner is not null)
                {
                    inner[ring, column] = Add(new Corner(shell.Limb.At(along, turn, ease - shell.Thickness), bind, lining, Vector2.One * 0.5f) { Twin = isTwin ? inner[ring, 0] : null });
                }
            }
        }

        for (int ring = 0; ring < shell.Rings; ring++)
        {
            for (int column = 0; column < shell.Sides; column++)
            {
                Quad(outer[ring, column], outer[ring, column + 1], outer[ring + 1, column + 1], outer[ring + 1, column]);

                if (inner is not null)
                {
                    Quad(inner[ring, column], inner[ring + 1, column], inner[ring + 1, column + 1], inner[ring, column + 1]);
                }
            }
        }

        if (inner is not null)
        {
            Rim([.. Enumerable.Range(0, shell.Sides + 1).Select(column => (outer[0, column], inner[0, column]))], true);
            Rim([.. Enumerable.Range(0, shell.Sides + 1).Select(column => (outer[shell.Rings, column], inner[shell.Rings, column]))], false);

            if (!isWhole)
            {
                Rim([.. Enumerable.Range(0, shell.Rings + 1).Select(ring => (outer[ring, 0], inner[ring, 0]))], false);
                Rim([.. Enumerable.Range(0, shell.Rings + 1).Select(ring => (outer[ring, shell.Sides], inner[ring, shell.Sides]))], true);
            }
        }

        if (shell.IsClosedAtStart)
        {
            Cap([.. Enumerable.Range(0, shell.Sides + 1).Select(column => outer[0, column])], shell.Lining is null ? null : lining, false);
        }

        if (shell.IsClosedAtEnd)
        {
            Cap([.. Enumerable.Range(0, shell.Sides + 1).Select(column => outer[shell.Rings, column])], shell.Lining is null ? null : lining, true);
        }

        Orient(mark, shell, outer);
        return sheet;
    }

    /// <summary>Gives the sheets their places on the canvas and makes the mesh of what was gathered.</summary>
    /// <param name="part">The bone whose surface alone is made into a mesh, for a body whose parts are moved one by one, or null for all of it.</param>
    /// <returns>
    /// The mesh, which is only handed to the engine once somebody asks for it. Its first coordinates are those on the canvas and its
    /// second ones those on the picture of the face, and its colors hold the gloss, the shelter, the light its shape gives it (with a
    /// half for none) and the glow. Only one that is made of all bones follows them.
    /// </returns>
    public Lazy<ArrayMesh> Commit(int? part = null)
    {
        if (normals.Length != corners.Count)
        {
            normals = Face();
        }

        int[] taken = [.. Enumerable.Range(0, corners.Count).Where(index => part is null || corners[index].Bind.First == part)];
        Dictionary<int, int> places = taken.Select((index, place) => (index, place)).ToDictionary(pair => pair.index, pair => pair.place);
        Vector3[] facing = new Vector3[taken.Length];
        Color[] colors = new Color[taken.Length];
        int[] bones = new int[taken.Length * 4];
        float[] weights = new float[taken.Length * 4];

        for (int place = 0; place < taken.Length; place++)
        {
            Corner corner = corners[taken[place]];
            Vector3 normal = normals[corner.Twin ?? taken[place]];
            normal = corner.Facing ?? (normal.LengthSquared() > 0 ? normal.Normalized() : Vector3.Up);
            Paint paint = corner.Sheet.Ground;
            float form = corner.Light - (sideShade * normal.X * normal.X) - (underShade * MathF.Max(-normal.Y, 0)) + (topLight * MathF.Max(normal.Y, 0));
            facing[place] = normal;
            colors[place] = new Color(paint.Gloss, paint.Shelter, Math.Clamp(0.5f + (form * 0.5f), 0, 1), Math.Clamp(paint.Glow, 0, 1));
            Bind bind = corner.Bind;
            (bones[place * 4], bones[(place * 4) + 1], bones[(place * 4) + 2], bones[(place * 4) + 3]) = (bind.First, bind.Second, bind.Third, bind.Fourth);
            (weights[place * 4], weights[(place * 4) + 1], weights[(place * 4) + 2], weights[(place * 4) + 3]) = (bind.FirstShare, bind.SecondShare, bind.ThirdShare, bind.FourthShare);
        }

        Vector3[] spots = [.. taken.Select(index => corners[index].At)];
        Vector2[] coords = [.. taken.Select(index => canvas.Coord(corners[index].Sheet, corners[index].Spot))];
        Vector2[] features = [.. taken.Select(index => corners[index].Feature)];
        int[] triangles = [.. faces.Where(places.ContainsKey).Select(index => places[index])];
        return new(() =>
        {
            Godot.Collections.Array arrays = [];
            arrays.Resize((int)Mesh.ArrayType.Max);
            arrays[(int)Mesh.ArrayType.Vertex] = spots;
            arrays[(int)Mesh.ArrayType.Normal] = facing;
            arrays[(int)Mesh.ArrayType.Color] = colors;
            arrays[(int)Mesh.ArrayType.TexUV] = coords;
            arrays[(int)Mesh.ArrayType.TexUV2] = features;
            arrays[(int)Mesh.ArrayType.Index] = triangles;

            if (part is null)
            {
                arrays[(int)Mesh.ArrayType.Bones] = bones;
                arrays[(int)Mesh.ArrayType.Weights] = weights;
            }

            ArrayMesh mesh = new();
            mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
            return mesh;
        });
    }

    // Which way the surface faces at each corner: as the faces around it do together, the larger ones more.
    private Vector3[] Face()
    {
        Vector3[] sums = new Vector3[corners.Count];

        for (int face = 0; face < faces.Count; face += 3)
        {
            (int a, int b, int c) = (faces[face], faces[face + 1], faces[face + 2]);
            Vector3 normal = (corners[c].At - corners[a].At).Cross(corners[b].At - corners[a].At);
            sums[corners[a].Twin ?? a] += normal;
            sums[corners[b].Twin ?? b] += normal;
            sums[corners[c].Twin ?? c] += normal;
        }

        return sums;
    }

    private float Walk(Shell shell, Func<float, (float Along, float Turn)> way)
    {
        float length = 0;
        Vector3 before = default;

        for (int step = 0; step <= samples; step++)
        {
            (float along, float turn) = way((float)step / samples);
            Vector3 at = shell.Limb.At(along, turn, shell.Ease?.Invoke(along, turn) ?? 0);
            length += step == 0 ? 0 : at.DistanceTo(before);
            before = at;
        }

        return length;
    }

    // Closes the gap between the two walls of a piece of cloth with an edge of its own, painted like the border of the outer wall.
    private void Rim((int Outer, int Inner)[] border, bool isTurned)
    {
        (int Outer, int Inner)[] edge = [.. border.Select(pair => (Add(corners[pair.Outer] with { Twin = null }), Add(corners[pair.Outer] with { At = corners[pair.Inner].At, Twin = null, Facing = null })))];

        for (int index = 0; index + 1 < edge.Length; index++)
        {
            if (isTurned)
            {
                Quad(edge[index + 1].Outer, edge[index].Outer, edge[index].Inner, edge[index + 1].Inner);
            }
            else
            {
                Quad(edge[index].Outer, edge[index + 1].Outer, edge[index + 1].Inner, edge[index].Inner);
            }
        }
    }

    // An end is rounded off with the surface unless it is closed with a paint of its own.
    private void Cap(int[] ring, Sheet? sheet, bool isEnd)
    {
        Vector3 middle = Vector3.Zero;

        for (int column = 1; column < ring.Length; column++)
        {
            middle += corners[ring[column]].At / (ring.Length - 1);
        }

        int[] edge = sheet is null ? ring : [.. ring.Select(corner => Add(corners[corner] with { Sheet = sheet, Spot = Vector2.One * 0.5f, Twin = null, Facing = null, Light = -0.3f }))];
        Corner pattern = corners[edge[ring.Length / 2]];
        int center = Add(pattern with { At = middle, Twin = null, Facing = null });

        for (int column = 0; column + 1 < edge.Length; column++)
        {
            Triangle(center, edge[isEnd ? column : column + 1], edge[isEnd ? column + 1 : column]);
        }
    }

    // Faces are wound the way the engine wants them seen from outside: what was added since a mark is turned around when its outer wall faces inward. What is outward is asked in the middle of each face, since a limb may be bent sharply between two of them.
    private void Orient(int mark, Shell shell, int[,] outer)
    {
        int ring = shell.Rings / 2;
        float share = (ring + 0.5f) / shell.Rings;
        float along = Mathf.Lerp(shell.From, shell.To, shell.Rows?.Invoke(share) ?? share);
        (float first, float last) = shell.Span?.Invoke(along) ?? (-0.5f, 0.5f);
        float outward = 0;

        for (int column = 0; column < shell.Sides; column++)
        {
            float across = (column + 0.5f) / shell.Sides;
            float turn = Mathf.Lerp(first, last, shell.Columns?.Invoke(across) ?? across);
            float ease = shell.Ease?.Invoke(along, turn) ?? 0;
            Vector3 at = corners[outer[ring, column]].At;
            Vector3 normal = (corners[outer[ring + 1, column + 1]].At - at).Cross(corners[outer[ring, column + 1]].At - at);
            outward += normal.Dot(shell.Limb.At(along, turn, ease + 0.004f) - shell.Limb.At(along, turn, ease));
        }

        for (int face = mark * 3; outward < 0 && face < faces.Count; face += 3)
        {
            (faces[face + 1], faces[face + 2]) = (faces[face + 2], faces[face + 1]);
        }
    }
}

/// <summary>The shapes a body is put together from besides limbs of its own: balls, turned solids and horns.</summary>
internal static class SculptExtensions
{
    extension(Sculpt sculpt)
    {
        /// <summary>Adds a ball: a jewel, a bobble, a bun of hair.</summary>
        /// <param name="paint">Its paint.</param>
        /// <param name="bind">The bones it follows.</param>
        /// <param name="center">Its middle.</param>
        /// <param name="radii">Its radius along each axis.</param>
        /// <param name="turn">How it is turned, or null for upright.</param>
        /// <param name="sides">How many faces it has around it.</param>
        /// <returns>Its sheet, on which places along run from zero at the bottom to one on top and the way around starts in front.</returns>
        public Sheet Ball(Paint paint, Bind bind, Vector3 center, Vector3 radii, Basis? turn = null, int sides = 14)
        {
            Basis basis = turn ?? Basis.Identity;
            Limb ball = new(
                (along, turn, ease) =>
                {
                    float angle = (along - 0.5f) * MathF.PI;
                    float around = turn * MathF.Tau;
                    return center + (basis * new Vector3(MathF.Sin(around) * MathF.Cos(angle) * (radii.X + ease), MathF.Sin(angle) * (radii.Y + ease), MathF.Cos(around) * MathF.Cos(angle) * (radii.Z + ease)));
                },
                (_, _) => bind);
            return sculpt.Wrap(new Shell(ball, 0.02f, 0.98f, Math.Max(sides / 2, 6), sides, paint) { IsClosedAtStart = true, IsClosedAtEnd = true })
                .Light((_, along, _) => (0.35f * MathF.Exp(-MathF.Pow((along - 0.76f) / 0.12f, 2))) - (0.25f * Mathf.SmoothStep(0.4f, 0, along)));
        }

        /// <summary>Adds a solid as it is turned on a lathe around a straight axis: a collar, a cuff, a knob, a cone.</summary>
        /// <param name="paint">Its paint.</param>
        /// <param name="bind">The bones it follows.</param>
        /// <param name="from">Where its axis starts.</param>
        /// <param name="to">Where its axis ends.</param>
        /// <param name="outline">How far off the axis its surface is, along the axis from zero to one.</param>
        /// <param name="ridge">Roughly where the first place around it faces, or null for the front.</param>
        /// <param name="flat">How thick it is toward there, compared with across.</param>
        /// <param name="rings">How many rows of faces it has.</param>
        /// <param name="sides">How many faces each row has.</param>
        /// <returns>Its sheet, on which places along run with the axis.</returns>
        public Sheet Turned(Paint paint, Bind bind, Vector3 from, Vector3 to, Profile outline, Vector3? ridge = null, float flat = 1, int rings = 12, int sides = 18)
            => sculpt.Wrap(new Shell(Limb.Path(along => from.Lerp(to, along), along => outline[along], _ => bind, ridge ?? Vector3.Back, flat), 0, 1, rings, sides, paint) { IsClosedAtStart = true, IsClosedAtEnd = true });

        /// <summary>Adds a horn: a bent spike with a thickness of its own at every place, as the prongs of a guard are.</summary>
        /// <param name="paint">Its paint.</param>
        /// <param name="bind">The bones it follows.</param>
        /// <param name="way">The points its middle goes through, evenly spread along it.</param>
        /// <param name="thickness">How thick it is along it, from zero to one.</param>
        /// <param name="ridge">Roughly where the first place around it faces, or null for the front.</param>
        /// <param name="flat">How thick it is toward there, compared with across.</param>
        /// <param name="rings">How many rows of faces it has.</param>
        /// <param name="sides">How many faces each row has.</param>
        /// <param name="sheet">The sheet of an earlier one to be painted on as well, as for the other one of a pair, or null for one of its own.</param>
        /// <returns>Its sheet, on which places along run from its root to its point.</returns>
        public Sheet Horn(Paint paint, Bind bind, IReadOnlyList<Vector3> way, Profile thickness, Vector3? ridge = null, float flat = 1, int rings = 14, int sides = 12, Sheet? sheet = null)
        {
            float last = way.Count - 1;
            Profile x = new([.. way.Select((point, index) => (index / last, point.X))]);
            Profile y = new([.. way.Select((point, index) => (index / last, point.Y))]);
            Profile z = new([.. way.Select((point, index) => (index / last, point.Z))]);
            Limb horn = Limb.Path(along => new Vector3(x[along], y[along], z[along]), along => thickness[along], _ => bind, ridge ?? Vector3.Back, flat);
            return sculpt.Wrap(new Shell(horn, 0, 1, rings, sides, paint) { Sheet = sheet, IsClosedAtStart = true, IsClosedAtEnd = true });
        }

        /// <summary>Adds a hoop: the rim around a jewel, a ring that floats around something.</summary>
        /// <param name="paint">Its paint.</param>
        /// <param name="bind">The bones it follows.</param>
        /// <param name="middle">Its middle.</param>
        /// <param name="facing">Which way its open side faces.</param>
        /// <param name="radius">How far the middle of its bar is from its own middle.</param>
        /// <param name="girth">How thick its bar is.</param>
        /// <param name="flat">How thick the bar is toward its open sides, compared with across.</param>
        /// <param name="rings">How many rows of faces it has.</param>
        /// <param name="sides">How many faces each row has.</param>
        /// <returns>Its sheet, on which places along run once around the hoop and the way around its bar starts on the outside and goes on to the side it faces.</returns>
        public Sheet Hoop(Paint paint, Bind bind, Vector3 middle, Vector3 facing, float radius, float girth, float flat = 1, int rings = 40, int sides = 10)
        {
            Vector3 front = facing.Normalized();
            Vector3 across = (MathF.Abs(front.Y) > 0.95f ? Vector3.Right : Vector3.Up.Cross(front)).Normalized();
            Vector3 up = front.Cross(across);
            Vector3 Outward(float along)
                => (across * MathF.Sin(along * MathF.Tau)) + (up * MathF.Cos(along * MathF.Tau));
            Limb hoop = new((along, turn, ease) => middle + (Outward(along) * (radius + (MathF.Cos(turn * MathF.Tau) * (girth + ease)))) + (front * MathF.Sin(turn * MathF.Tau) * ((girth * flat) + ease)), (_, _) => bind);
            return sculpt.Wrap(new Shell(hoop, 0, 1, rings, sides, paint) { Facing = (along, turn) => ((Outward(along) * MathF.Cos(turn * MathF.Tau) * flat) + (front * MathF.Sin(turn * MathF.Tau))).Normalized() })
                .Light((_, along, turn) => (0.5f * MathF.Exp(-MathF.Pow((turn - 0.16f) / 0.07f, 2))) + (0.3f * MathF.Exp(-MathF.Pow((turn + 0.2f) / 0.06f, 2))) - (0.5f * Mathf.SmoothStep(0.28f, 0.46f, MathF.Abs(turn))) + (0.22f * MathF.Sin((along * MathF.Tau * 3) + 0.7f)));
        }
    }
}
