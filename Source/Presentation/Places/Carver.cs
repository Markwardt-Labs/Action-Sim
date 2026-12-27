namespace Markwardt.LingeringSky;

/// <summary>Carves the shapes places are built from, seen from wherever its frame stands: beams, boards, stones, posts, bent sheets and cards of leaves.</summary>
/// <param name="solid">Gathers what is solid.</param>
/// <param name="leaf">Gathers what is cut out of cards.</param>
/// <param name="frame">Where its origin is and which way it is turned.</param>
/// <param name="extents">How many meters each picture covers, by its number.</param>
internal sealed class Carver(Facets solid, Facets leaf, Transform3D frame, IReadOnlyList<Vector2> extents)
{
    private readonly float softness = 0.55f;

    /// <summary>Starts with nothing.</summary>
    /// <param name="frame">Where its origin is and which way it is turned.</param>
    /// <param name="extents">How many meters each picture covers, by its number.</param>
    public Carver(Transform3D frame, IReadOnlyList<Vector2> extents)
        : this(new Facets(), new Facets(), frame, extents)
    {
    }

    /// <summary>What it carved that is solid.</summary>
    public Facets Solid => solid;

    /// <summary>What it cut out of cards.</summary>
    public Facets Leaf => leaf;

    /// <summary>Where its origin is and which way it is turned.</summary>
    public Transform3D Frame => frame;

    /// <summary>Gets a carver that adds to the same faces from a frame within this one.</summary>
    /// <param name="local">The frame, seen from this one.</param>
    /// <returns>The carver.</returns>
    public Carver In(Transform3D local)
        => new(solid, leaf, frame * local, extents);

    /// <summary>Gets a carver that adds to the same faces from another place within this frame.</summary>
    /// <param name="place">The place.</param>
    /// <param name="yaw">Which way it is turned.</param>
    /// <returns>The carver.</returns>
    public Carver In(Vector3 place, float yaw = 0)
        => In(new Transform3D(new Basis(Vector3.Up, yaw), place));

    /// <summary>Carves a block with worn edges.</summary>
    /// <param name="brush">What it is painted with.</param>
    /// <param name="middle">Its middle.</param>
    /// <param name="half">Half its extent along its own axes.</param>
    /// <param name="bevel">How far its edges are worn.</param>
    /// <param name="turn">How it is turned, or null for not at all.</param>
    /// <param name="warp">How far its corners stray.</param>
    /// <param name="seed">What chance is taken from.</param>
    /// <param name="hidden">Which of its sides nobody sees.</param>
    public void Slab(Brush brush, Vector3 middle, Vector3 half, float bevel = 0.015f, Basis? turn = null, float warp = 0, int seed = 0, Hidden hidden = Hidden.None)
    {
        Basis basis = turn ?? Basis.Identity;

        if (hidden != Hidden.None)
        {
            Boss(brush, middle, half, bevel, basis, warp, seed, hidden == Hidden.Back ? 2 : 1);
            return;
        }

        // An edge that nobody could see is not worn at all.
        bevel = MathF.Min(bevel, MathF.Min(half.X, MathF.Min(half.Y, half.Z)) * 0.8f);
        bevel = bevel < 0.009f ? 0 : bevel;
        Span<int> corners = stackalloc int[24];
        int grain = half.X >= half.Y && half.X >= half.Z ? 0 : half.Y >= half.Z ? 1 : 2;
        Vector2 extent = extents[(int)brush.Coating];
        Vector2 shift = new(Roll(seed, 1), Roll(seed, 2));
        Vector2 trait = new((int)brush.Coating, brush.Trait);

        for (int corner = 0; corner < 8; corner++)
        {
            Vector3 sign = new((corner & 1) * 2 - 1, (corner & 2) - 1, ((corner & 4) * 0.5f) - 1);
            Vector3 stray = warp > 0 ? new Vector3(Roll(seed, corner + 3) - 0.5f, Roll(seed, corner + 13) - 0.5f, Roll(seed, corner + 23) - 0.5f) * 2 * warp : Vector3.Zero;

            for (int axis = 0; axis < 3; axis++)
            {
                Vector3 inset = new(axis == 0 ? half.X : half.X - bevel, axis == 1 ? half.Y : half.Y - bevel, axis == 2 ? half.Z : half.Z - bevel);
                Vector3 local = (sign * inset) + stray;
                Vector3 normal = axis == 0 ? new Vector3(sign.X, 0, 0) : axis == 1 ? new Vector3(0, sign.Y, 0) : new Vector3(0, 0, sign.Z);
                Vector2 flat = axis == 0 ? new Vector2(local.Z, -local.Y) : axis == 1 ? new Vector2(local.X, local.Z) : new Vector2(local.X, -local.Y);

                // Grain follows the longest side, on whichever of the two axes of the face that lies.
                bool isAcross = brush.IsGrained ? (axis == 0 ? grain == 2 : grain == 0) : brush.IsTurned;
                flat = isAcross ? new Vector2(flat.Y, flat.X) : flat;
                corners[(corner * 3) + axis] = solid.Add(frame * (middle + (basis * local)), (frame.Basis * (basis * normal)).Normalized(), brush.Tint, brush.Light, (flat / extent) + shift, trait);
            }
        }

        for (int axis = 0; axis < 3; axis++)
        {
            int one = axis == 0 ? 2 : 1;
            int other = axis == 2 ? 2 : 4;
            int own = 1 << axis;

            for (int side = 0; side < 2; side++)
            {
                int first = side * own;
                solid.Quad(corners[(first * 3) + axis], corners[((first + one) * 3) + axis], corners[((first + one + other) * 3) + axis], corners[((first + other) * 3) + axis]);
            }

            if (bevel == 0)
            {
                continue;
            }

            // The four worn edges that run along this axis lie between the faces of the other two.
            int left = (axis + 1) % 3;
            int right = (axis + 2) % 3;

            for (int edge = 0; edge < 4; edge++)
            {
                int start = ((edge & 1) << left) | ((edge >> 1) << right);
                solid.Quad(corners[(start * 3) + left], corners[(start * 3) + right], corners[((start + own) * 3) + right], corners[((start + own) * 3) + left]);
            }
        }

        for (int corner = 0; corner < 8 && bevel > 0; corner++)
        {
            solid.Triangle(corners[corner * 3], corners[(corner * 3) + 1], corners[(corner * 3) + 2]);
        }
    }

    /// <summary>Carves a beam from one place to another.</summary>
    /// <param name="brush">What it is painted with.</param>
    /// <param name="from">The middle of its one end.</param>
    /// <param name="to">The middle of its other end.</param>
    /// <param name="wide">How wide it is.</param>
    /// <param name="deep">How thick it is toward its face.</param>
    /// <param name="face">Roughly where its face looks.</param>
    /// <param name="seed">What chance is taken from.</param>
    /// <param name="bevel">How far its edges are worn.</param>
    /// <param name="hidden">Which of its sides nobody sees: with <see cref="Hidden.Back"/> the one away from its face.</param>
    public void Beam(Brush brush, Vector3 from, Vector3 to, float wide, float deep, Vector3 face, int seed = 0, float bevel = 0.014f, Hidden hidden = Hidden.None)
    {
        Vector3 along = to - from;
        float length = along.Length();

        if (length < 0.001f)
        {
            return;
        }

        Vector3 up = along / length;
        Vector3 across = up.Cross(face).Normalized();
        Slab(brush, (from + to) * 0.5f, new Vector3(wide * 0.5f, length * 0.5f, deep * 0.5f), bevel, new Basis(across, up, across.Cross(up)), wide * 0.06f, seed, hidden);
    }

    /// <summary>Carves something round along a way: a post, a pole, a pipe, a rope.</summary>
    /// <param name="brush">What it is painted with.</param>
    /// <param name="way">The points its middle goes through.</param>
    /// <param name="girth">Its radius at a share of its length.</param>
    /// <param name="sides">How many faces it has around it.</param>
    /// <param name="isClosed">Whether its ends are closed.</param>
    /// <param name="light">The light painted on it at a share of its length, or null for none.</param>
    public void Rod(Brush brush, IReadOnlyList<Vector3> way, Func<float, float> girth, int sides = 8, bool isClosed = true, Func<float, float>? light = null)
    {
        Vector2 extent = extents[(int)brush.Coating];
        Vector2 trait = new((int)brush.Coating, brush.Trait);
        Vector3 aim = (way[^1] - way[0]).Normalized();
        Vector3 across = (MathF.Abs(aim.Y) > 0.9f ? Vector3.Right : Vector3.Up).Cross(aim).Normalized();
        float passed = 0;
        int before = -1;
        float turns = MathF.Max(MathF.Round(MathF.Tau * girth(0.5f) / extent.X), 1);

        for (int ring = 0; ring < way.Count; ring++)
        {
            float share = ring / (float)(way.Count - 1);
            Vector3 along = (way[Math.Min(ring + 1, way.Count - 1)] - way[Math.Max(ring - 1, 0)]).Normalized();
            across = (across - (along * across.Dot(along))).Normalized();
            Vector3 up = along.Cross(across);
            float radius = girth(share);
            passed += ring > 0 ? way[ring].DistanceTo(way[ring - 1]) : 0;
            float painted = brush.Light + (light?.Invoke(share) ?? 0);
            int first = solid.Corners;

            for (int side = 0; side <= sides; side++)
            {
                float angle = MathF.Tau * side / sides;
                Vector3 away = (across * MathF.Cos(angle)) + (up * MathF.Sin(angle));
                solid.Add(frame * (way[ring] + (away * radius)), (frame.Basis * away).Normalized(), brush.Tint, painted, new Vector2(side / (float)sides * turns, passed / extent.Y), trait);
            }

            for (int side = 0; before >= 0 && side < sides; side++)
            {
                solid.Quad(before + side, before + side + 1, first + side + 1, first + side);
            }

            if (isClosed && (ring == 0 || ring == way.Count - 1))
            {
                Vector3 outward = ring == 0 ? -along : along;
                Lid(brush, way[ring], outward, across, up, radius, sides);
            }

            before = first;
        }
    }

    /// <summary>Carves a round post from one place to another.</summary>
    /// <param name="brush">What it is painted with.</param>
    /// <param name="from">Its foot.</param>
    /// <param name="to">Its head.</param>
    /// <param name="foot">Its radius at the foot.</param>
    /// <param name="head">Its radius at the head.</param>
    /// <param name="sides">How many faces it has around it.</param>
    public void Post(Brush brush, Vector3 from, Vector3 to, float foot, float head, int sides = 8)
        => Rod(brush, [from, to], share => Mathf.Lerp(foot, head, share), sides);

    /// <summary>Turns a solid around an upright axis.</summary>
    /// <param name="brush">What it is painted with.</param>
    /// <param name="foot">Where the axis starts.</param>
    /// <param name="outline">Its outline from bottom to top, as radius and height.</param>
    /// <param name="sides">How many faces it has around it.</param>
    /// <param name="turn">How the axis leans, or null for upright.</param>
    /// <param name="light">The light painted on it at each point of the outline, or null for none.</param>
    public void Turned(Brush brush, Vector3 foot, ReadOnlySpan<Vector2> outline, int sides = 12, Basis? turn = null, float[]? light = null)
    {
        Basis basis = turn ?? Basis.Identity;
        Vector2 extent = extents[(int)brush.Coating];
        Vector2 trait = new((int)brush.Coating, brush.Trait);
        float widest = 0;

        foreach (Vector2 point in outline)
        {
            widest = MathF.Max(widest, point.X);
        }

        float turns = MathF.Max(MathF.Round(MathF.Tau * widest / extent.X), 1);
        float passed = 0;

        // Every piece of the outline is a surface of its own, joined smoothly to the next where the two hardly bend.
        for (int piece = 0; piece + 1 < outline.Length; piece++)
        {
            Vector2 way = outline[piece + 1] - outline[piece];
            float length = way.Length();

            if (length < 0.0001f)
            {
                continue;
            }

            Vector2 away = new Vector2(way.Y, -way.X) / length;
            Vector2 low = piece > 0 ? Joined(away, outline[piece] - outline[piece - 1]) : away;
            Vector2 high = piece + 2 < outline.Length ? Joined(away, outline[piece + 2] - outline[piece + 1]) : away;
            int first = solid.Corners;

            for (int side = 0; side <= sides; side++)
            {
                float angle = MathF.Tau * side / sides;
                (float sine, float cosine) = MathF.SinCos(angle);

                for (int end = 0; end < 2; end++)
                {
                    Vector2 point = outline[piece + end];
                    Vector2 normal = end == 0 ? low : high;
                    float painted = brush.Light + (light is null ? 0 : light[piece + end]);
                    solid.Add(frame * (foot + (basis * new Vector3(cosine * point.X, point.Y, sine * point.X))), (frame.Basis * (basis * new Vector3(cosine * normal.X, normal.Y, sine * normal.X))).Normalized(), brush.Tint, painted, new Vector2(side / (float)sides * turns, (passed + (end * length)) / -extent.Y), trait);
                }
            }

            for (int side = 0; side < sides; side++)
            {
                int at = first + (side * 2);
                solid.Quad(at, at + 1, at + 3, at + 2);
            }

            passed += length;
        }
    }

    /// <summary>Carves a sheet that is bent over a grid: a wall that bulges, a roof that sags, a sail.</summary>
    /// <param name="brush">What it is painted with.</param>
    /// <param name="columns">How many faces it has across.</param>
    /// <param name="rows">How many faces it has along.</param>
    /// <param name="at">Where it is, by the shares across and along from zero to one.</param>
    /// <param name="outward">Roughly where it faces.</param>
    /// <param name="coord">Where on its picture a place is, in meters, or null to lay the picture along its edges.</param>
    /// <param name="light">The light painted on a place, or null for none.</param>
    /// <param name="isDouble">Whether it is seen from both sides.</param>
    /// <param name="tint">The color of a place, or null for that of the brush.</param>
    /// <param name="trait">The trait of a place, or null for that of the brush.</param>
    public void Sheet(Brush brush, int columns, int rows, Func<float, float, Vector3> at, Vector3 outward, Func<float, float, Vector2>? coord = null, Func<float, float, float>? light = null, bool isDouble = false, Func<float, float, Color>? tint = null, Func<float, float, float>? trait = null)
    {
        Vector2 extent = extents[(int)brush.Coating];
        Vector3[,] places = new Vector3[columns + 1, rows + 1];

        for (int row = 0; row <= rows; row++)
        {
            for (int column = 0; column <= columns; column++)
            {
                places[column, row] = at(column / (float)columns, row / (float)rows);
            }
        }

        Vector2 size = new(places[0, 0].DistanceTo(places[columns, 0]), places[0, 0].DistanceTo(places[0, rows]));

        for (int face = 0; face < (isDouble ? 2 : 1); face++)
        {
            int first = solid.Corners;

            for (int row = 0; row <= rows; row++)
            {
                for (int column = 0; column <= columns; column++)
                {
                    (float u, float v) = (column / (float)columns, row / (float)rows);
                    Vector3 across = places[Math.Min(column + 1, columns), row] - places[Math.Max(column - 1, 0), row];
                    Vector3 along = places[column, Math.Min(row + 1, rows)] - places[column, Math.Max(row - 1, 0)];
                    Vector3 normal = across.Cross(along);
                    normal = normal.LengthSquared() > 1e-10f ? normal.Normalized() : outward.Normalized();
                    normal = normal.Dot(outward) < 0 ? -normal : normal;
                    normal = face == 0 ? normal : -normal;
                    Vector2 flat = coord?.Invoke(u, v) ?? new Vector2(u * size.X, v * size.Y);
                    flat = brush.IsTurned ? new Vector2(flat.Y, flat.X) : flat;
                    solid.Add(frame * places[column, row], (frame.Basis * normal).Normalized(), tint?.Invoke(u, v) ?? brush.Tint, brush.Light + (light?.Invoke(u, v) ?? 0) - (face * 0.2f), flat / extent, new Vector2((int)brush.Coating, trait?.Invoke(u, v) ?? brush.Trait));
                }
            }

            for (int row = 0; row < rows; row++)
            {
                for (int column = 0; column < columns; column++)
                {
                    int corner = first + (row * (columns + 1)) + column;
                    solid.Quad(corner, corner + 1, corner + columns + 2, corner + columns + 1);
                }
            }
        }
    }

    /// <summary>Carves a flat face of four corners.</summary>
    /// <param name="brush">What it is painted with.</param>
    /// <param name="a">The corner at the upper left of its picture.</param>
    /// <param name="b">The corner at its upper right.</param>
    /// <param name="c">The corner at its lower right.</param>
    /// <param name="d">The corner at its lower left.</param>
    /// <param name="outward">Roughly where it faces.</param>
    /// <param name="part">Which part of the picture it shows, or null to lay the picture along its edges.</param>
    /// <param name="shade">How much darker its lower edge is.</param>
    public void Plate(Brush brush, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 outward, Rect2? part = null, float shade = 0)
    {
        Vector2 extent = extents[(int)brush.Coating];
        Vector3 normal = (b - a).Cross(d - a).Normalized();
        normal = (frame.Basis * (normal.Dot(outward) < 0 ? -normal : normal)).Normalized();
        Rect2 shown = part ?? new Rect2(0, 0, a.DistanceTo(b) / extent.X, a.DistanceTo(d) / extent.Y);
        Vector2 trait = new((int)brush.Coating, brush.Trait);
        int first = solid.Add(frame * a, normal, brush.Tint, brush.Light, Spot(0, 0), trait);
        solid.Add(frame * b, normal, brush.Tint, brush.Light, Spot(1, 0), trait);
        solid.Add(frame * c, normal, brush.Tint, brush.Light - shade, Spot(1, 1), trait);
        solid.Add(frame * d, normal, brush.Tint, brush.Light - shade, Spot(0, 1), trait);
        solid.Quad(first, first + 1, first + 2, first + 3);

        Vector2 Spot(float across, float along)
        {
            Vector2 at = brush.IsTurned ? new Vector2(along, across) : new Vector2(across, along);
            return shown.Position + (shown.Size * at);
        }
    }

    /// <summary>Carves a lump with an uneven surface: a boulder, a clod of earth, a sack.</summary>
    /// <param name="brush">What it is painted with.</param>
    /// <param name="middle">Its middle.</param>
    /// <param name="radii">Its radius along each axis.</param>
    /// <param name="rough">How far its surface strays, as a share of the radius.</param>
    /// <param name="seed">What chance is taken from.</param>
    /// <param name="sides">How many faces it has around it.</param>
    /// <param name="flat">How far down it is cut off, from zero for not at all to one for its middle.</param>
    /// <param name="turn">How it is turned, or null for upright.</param>
    public void Lump(Brush brush, Vector3 middle, Vector3 radii, float rough, int seed, int sides = 10, float flat = 0, Basis? turn = null)
    {
        Basis basis = turn ?? Basis.Identity;
        int rings = Math.Max(sides / 2, 4);
        Vector2 extent = extents[(int)brush.Coating];
        Grain grain = new();
        Vector3[,] places = new Vector3[sides + 1, rings + 1];

        for (int ring = 0; ring <= rings; ring++)
        {
            float height = (ring / (float)rings * MathF.PI) - (MathF.PI * 0.5f);

            for (int side = 0; side <= sides; side++)
            {
                (float sine, float cosine) = MathF.SinCos(MathF.Tau * side / sides);
                Vector3 way = new(cosine * MathF.Cos(height), MathF.Sin(height), sine * MathF.Cos(height));
                float stray = 1 + (rough * (grain.At((way.X * 1.7f) + (way.Y * 1.1f) + seed, (way.Z * 1.7f) - (way.Y * 0.9f) + (seed * 0.37f)) + (0.5f * grain.At((way.X * 3.9f) - (way.Y * 2.1f) - seed, (way.Z * 3.9f) + (way.Y * 2.7f)))));
                Vector3 place = way * radii * stray;
                places[side, ring] = place with { Y = MathF.Max(place.Y, -radii.Y * (1 - flat)) };
            }
        }

        int first = solid.Corners;

        for (int ring = 0; ring <= rings; ring++)
        {
            for (int side = 0; side <= sides; side++)
            {
                Vector3 across = places[side == sides ? 1 : side + 1, ring] - places[side == 0 ? sides - 1 : side - 1, ring];
                Vector3 along = places[side, Math.Min(ring + 1, rings)] - places[side, Math.Max(ring - 1, 0)];
                Vector3 normal = along.Cross(across);
                normal = normal.LengthSquared() > 1e-10f && ring > 0 && ring < rings ? normal.Normalized() : new Vector3(0, ring == 0 ? -1 : 1, 0);
                normal = normal.Lerp((places[side, ring] / radii).Normalized(), softness * 0.5f).Normalized();
                Vector2 coord = new Vector2((side / (float)sides * MathF.Tau * radii.X) + seed, ring / (float)rings * MathF.PI * -radii.Y) / extent;
                float light = brush.Light + (0.16f * normal.Y) - (ring == 0 ? 0.3f : 0);
                solid.Add(frame * (middle + (basis * places[side, ring])), (frame.Basis * (basis * normal)).Normalized(), brush.Tint, light, coord, new Vector2((int)brush.Coating, brush.Trait));
            }
        }

        for (int ring = 0; ring < rings; ring++)
        {
            for (int side = 0; side < sides; side++)
            {
                int corner = first + (ring * (sides + 1)) + side;
                solid.Quad(corner, corner + 1, corner + sides + 2, corner + sides + 1);
            }
        }
    }

    /// <summary>Hangs up a card with leaves on it, which is seen from both sides.</summary>
    /// <param name="spray">What is painted on it.</param>
    /// <param name="tint">The color of its leaves.</param>
    /// <param name="middle">Its middle.</param>
    /// <param name="across">Half its width, as a way to the right.</param>
    /// <param name="up">Half its height, as a way up.</param>
    /// <param name="facing">Where its leaves face, whichever side they are seen from.</param>
    /// <param name="light">The light painted on it.</param>
    /// <param name="lower">How far the wind moves its lower edge, in meters.</param>
    /// <param name="upper">How far the wind moves its upper edge.</param>
    /// <param name="fade">How much darker its lower edge is.</param>
    public void Card(Spray spray, Color tint, Vector3 middle, Vector3 across, Vector3 up, Vector3 facing, float light, float lower, float upper, float fade = 0.2f)
    {
        Vector2 cell = spray.Corner;
        Vector2 extent = Spray.Extent;
        Vector3 normal = (frame.Basis * facing).Normalized();
        float phase = Roll((int)(middle.X * 100), (int)(middle.Z * 100));
        int first = leaf.Add(frame * (middle - across + up), normal, tint, light, cell, new Vector2(phase, upper));
        leaf.Add(frame * (middle + across + up), normal, tint, light, cell + new Vector2(extent.X, 0), new Vector2(phase, upper));
        leaf.Add(frame * (middle + across - up), normal, tint, light - fade, cell + extent, new Vector2(phase, lower));
        leaf.Add(frame * (middle - across - up), normal, tint, light - fade, cell + new Vector2(0, extent.Y), new Vector2(phase, lower));
        leaf.Quad(first, first + 1, first + 2, first + 3);
    }

    /// <summary>Bends a sheet of leaves over a grid: the closed outside of a crown or a hedge, a curtain, a frond, a trunk seen from afar.</summary>
    /// <param name="spray">What is painted on it.</param>
    /// <param name="repeats">How often the picture is laid across and along it, turned over from one time to the next, so that no seam shows. The faces are a multiple of it.</param>
    /// <param name="columns">How many faces it has across.</param>
    /// <param name="rows">How many faces it has along.</param>
    /// <param name="at">Where it is, by the shares across and along from zero to one.</param>
    /// <param name="facing">Where its leaves face, whichever side they are seen from.</param>
    /// <param name="paint">The color of a place and the light painted on it.</param>
    /// <param name="sway">How far the wind moves a place, in meters, or null for not at all.</param>
    public void Quilt(Spray spray, Vector2I repeats, int columns, int rows, Func<float, float, Vector3> at, Func<float, float, Vector3> facing, Func<float, float, (Color Tint, float Light)> paint, Func<float, float, float>? sway = null)
    {
        // A sheet that repeats its picture stays clear of the pictures beside it.
        float inset = repeats == Vector2I.One ? 0 : 0.02f;
        float phase = Roll((int)(at(0, 0).X * 100), (int)(at(0, 0).Z * 100));

        for (int row = 0; row < rows; row++)
        {
            for (int column = 0; column < columns; column++)
            {
                int first = leaf.Corners;

                for (int corner = 0; corner < 4; corner++)
                {
                    (int right, int down) = (corner is 1 or 2 ? 1 : 0, corner >> 1);
                    (float u, float v) = ((column + right) / (float)columns, (row + down) / (float)rows);
                    (Color tint, float light) = paint(u, v);
                    Vector2 spot = new(Folded(column, right, columns, repeats.X), Folded(row, down, rows, repeats.Y));
                    leaf.Add(frame * at(u, v), (frame.Basis * facing(u, v)).Normalized(), tint, light, spray.Corner + (((spot * (1 - (inset * 2))) + new Vector2(inset, inset)) * Spray.Extent), new Vector2(phase, sway?.Invoke(u, v) ?? 0));
                }

                leaf.Quad(first, first + 1, first + 2, first + 3);
            }
        }

        // Where a corner of a face lies on the picture, when that is turned over every other time.
        float Folded(int face, int end, int faces, int times)
        {
            int time = (int)MathF.Floor((face + 0.5f) * times / faces);
            float share = Math.Clamp(((face + end) * times / (float)faces) - time, 0, 1);
            return time % 2 == 0 ? share : 1 - share;
        }
    }

    // A block of which only the front and the sides are there, with the edges of its front worn.
    private void Boss(Brush brush, Vector3 middle, Vector3 half, float bevel, Basis basis, float warp, int seed, int depth)
    {
        bevel = MathF.Min(bevel, MathF.Min(half.X, MathF.Min(half.Y, half.Z)) * 0.8f);
        int grain = half.X >= half.Y && half.X >= half.Z ? 0 : half.Y >= half.Z ? 1 : 2;
        Vector2 extent = extents[(int)brush.Coating];
        Vector2 shift = new(Roll(seed, 1), Roll(seed, 2));
        Vector2 trait = new((int)brush.Coating, brush.Trait);
        int one = (depth + 1) % 3;
        int other = (depth + 2) % 3;
        Span<int> front = stackalloc int[4];
        Span<int> rims = stackalloc int[8];
        Span<int> feet = stackalloc int[8];

        for (int corner = 0; corner < 4; corner++)
        {
            Vector3 sign = Vector3.Zero;
            sign[one] = (corner & 1) * 2 - 1;
            sign[other] = (corner & 2) - 1;
            Vector3 stray = warp > 0 ? new Vector3(Roll(seed, corner + 3) - 0.5f, Roll(seed, corner + 13) - 0.5f, Roll(seed, corner + 23) - 0.5f) * 2 * warp : Vector3.Zero;
            Vector3 full = sign * half;
            full[depth] = -half[depth];
            Vector3 rim = full;
            rim[depth] = half[depth] - bevel;
            Vector3 face = (sign * (half - (Vector3.One * bevel)));
            face[depth] = half[depth];
            front[corner] = Corner(face + stray, depth, 1);

            foreach (int axis in new[] { one, other })
            {
                int place = (corner * 2) + (axis == one ? 0 : 1);
                rims[place] = Corner(rim + stray, axis, sign[axis]);
                feet[place] = Corner(full + stray, axis, sign[axis]);
            }
        }

        solid.Quad(front[0], front[1], front[3], front[2]);

        // The sides across the one axis have the corners that share their sign on it, and those across the other likewise.
        for (int side = 0; side < 4; side++)
        {
            (int near, int far, int kind) = side switch { 0 => (0, 2, 0), 1 => (1, 3, 0), 2 => (0, 1, 1), _ => (2, 3, 1) };
            (int near2, int far2) = ((near * 2) + kind, (far * 2) + kind);

            if (bevel > 0.004f)
            {
                solid.Quad(front[near], front[far], rims[far2], rims[near2]);
            }

            solid.Quad(rims[near2], rims[far2], feet[far2], feet[near2]);
        }

        int Corner(Vector3 local, int axis, float side)
        {
            Vector3 normal = Vector3.Zero;
            normal[axis] = side;
            Vector2 flat = axis == 0 ? new Vector2(local.Z, -local.Y) : axis == 1 ? new Vector2(local.X, local.Z) : new Vector2(local.X, -local.Y);
            bool isAcross = brush.IsGrained ? (axis == 0 ? grain == 2 : grain == 0) : brush.IsTurned;
            flat = isAcross ? new Vector2(flat.Y, flat.X) : flat;
            return solid.Add(frame * (middle + (basis * local)), (frame.Basis * (basis * normal)).Normalized(), brush.Tint, brush.Light, (flat / extent) + shift, trait);
        }
    }

    private Vector2 Joined(Vector2 away, Vector2 next)
    {
        Vector2 other = new Vector2(next.Y, -next.X).Normalized();
        return away.Dot(other) > softness ? (away + other).Normalized() : away;
    }

    private void Lid(Brush brush, Vector3 middle, Vector3 outward, Vector3 across, Vector3 up, float radius, int sides)
    {
        Vector2 trait = new((int)brush.Coating, brush.Trait);
        Vector3 normal = (frame.Basis * outward).Normalized();
        int center = solid.Add(frame * (middle + (outward * radius * 0.12f)), normal, brush.Tint, brush.Light + 0.1f, new Vector2(0.5f, 0.5f), trait);

        for (int side = 0; side <= sides; side++)
        {
            (float sine, float cosine) = MathF.SinCos(MathF.Tau * side / sides);
            solid.Add(frame * (middle + (((across * cosine) + (up * sine)) * radius)), normal, brush.Tint, brush.Light - 0.1f, new Vector2(0.5f + (cosine * radius), 0.5f + (sine * radius)), trait);

            if (side > 0)
            {
                solid.Triangle(center, center + side, center + side + 1);
            }
        }
    }

    private float Roll(int seed, int number)
    {
        unchecked
        {
            uint mixed = ((uint)seed * 374761393) + ((uint)number * 668265263);
            mixed = (mixed ^ (mixed >> 13)) * 1274126177;
            return (mixed ^ (mixed >> 16)) / (float)uint.MaxValue;
        }
    }
}
