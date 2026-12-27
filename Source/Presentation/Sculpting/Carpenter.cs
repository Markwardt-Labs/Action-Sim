namespace Markwardt.LingeringSky;

/// <summary>Builds what is made of boards, beams, moldings and ropes: the shapes that things are put together from where a body is wrapped around limbs.</summary>
/// <param name="sculpt">What it is all added to.</param>
internal sealed class Carpenter(Sculpt sculpt)
{
    /// <summary>What it is all added to.</summary>
    public Sculpt Sculpt => sculpt;

    /// <summary>Below which width and depth a beam gets four plain sides, since nobody would see that its edges are worn.</summary>
    public float Slight { get; init; }

    /// <summary>Adds a block with worn edges. Its grain runs along its longest side.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="bind">The part it belongs to.</param>
    /// <param name="middle">Its middle.</param>
    /// <param name="half">Half its size along each axis.</param>
    /// <param name="bevel">How much is worn off its edges.</param>
    /// <param name="turn">How it is turned, or null for not at all.</param>
    /// <param name="sheet">The sheet of an earlier one of the same size to be painted on as well, or null for one of its own.</param>
    /// <returns>Its sheet.</returns>
    public Sheet Block(Paint paint, Bind bind, Vector3 middle, Vector3 half, float bevel = 0.015f, Basis? turn = null, Sheet? sheet = null)
    {
        Basis basis = turn ?? Basis.Identity;
        (Vector3 along, Vector3 across, Vector3 up) = half.X >= half.Y && half.X >= half.Z ? (Vector3.Right * half.X, Vector3.Back * half.Z, Vector3.Up * half.Y)
            : half.Y >= half.Z ? (Vector3.Up * half.Y, Vector3.Right * half.X, Vector3.Back * half.Z) : (Vector3.Back * half.Z, Vector3.Right * half.X, Vector3.Up * half.Y);
        return Beam(paint, bind, middle - (basis * along), middle + (basis * along), across.Length(), up.Length(), basis * up.Normalized(), bevel, sheet);
    }

    /// <summary>Adds a beam from one place to another.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="bind">The part it belongs to.</param>
    /// <param name="from">The middle of its one end.</param>
    /// <param name="to">The middle of its other end.</param>
    /// <param name="halfWide">Half its width.</param>
    /// <param name="halfDeep">Half its depth.</param>
    /// <param name="up">Roughly where its depth is measured, or null for upward.</param>
    /// <param name="bevel">How much is worn off its edges.</param>
    /// <param name="sheet">The sheet of an earlier one of the same size to be painted on as well, or null for one of its own.</param>
    /// <param name="taper">How much narrower its end is than its start, from zero to one.</param>
    /// <returns>Its sheet.</returns>
    public Sheet Beam(Paint paint, Bind bind, Vector3 from, Vector3 to, float halfWide, float halfDeep, Vector3? up = null, float bevel = 0.015f, Sheet? sheet = null, float taper = 0)
    {
        float length = MathF.Max(from.DistanceTo(to), 0.001f);
        Vector3 way = (to - from) / length;
        Vector3 toward = up ?? (MathF.Abs(way.Y) > 0.95f ? Vector3.Back : Vector3.Up);
        Vector3 side = way.Cross(toward).Normalized();
        Vector3 above = side.Cross(way);
        float cut = MathF.Min(bevel, MathF.Min(MathF.Min(halfWide, halfDeep) * 0.6f, length * 0.24f));
        bool isSlight = MathF.Max(halfWide, halfDeep) < Slight;
        Section section = isSlight ? new(new(halfWide, -halfDeep), new(halfWide, halfDeep), new(-halfWide, halfDeep), new(-halfWide, -halfDeep)) : Section.Box(halfWide, halfDeep, cut);
        float edge = cut / length;
        Limb beam = new(
            (along, turn, ease) =>
            {
                float inset = isSlight ? 0 : cut * Math.Clamp(1 - (MathF.Min(along, 1 - along) / edge), 0, 1);
                Vector2 at = section.At(turn, ease - inset) * (1 - (taper * along));
                return from + (way * length * along) + (side * at.X) + (above * at.Y);
            },
            (_, _) => bind);
        return sculpt.Wrap(new Shell(beam, 0, 1, isSlight ? 1 : 3, section.Count, paint) { Sheet = sheet, Columns = section.Column, Rows = share => share < 0.2f ? 0 : share < 0.5f ? edge : share < 0.8f ? 1 - edge : 1, IsClosedAtStart = true, IsClosedAtEnd = true });
    }

    /// <summary>Adds a molding that runs through a number of places with a corner at each: a rail, the frame of a window, a cornice.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="bind">The part it belongs to.</param>
    /// <param name="way">The places.</param>
    /// <param name="section">Its outline, whose height is measured toward the ridge.</param>
    /// <param name="ridge">Roughly where its height points.</param>
    /// <param name="isClosed">Whether it goes on from the last place to the first.</param>
    /// <param name="swell">Gets how thick it is at a share of its length, as a factor, or null for the same all along.</param>
    /// <param name="sheet">The sheet of an earlier one to be painted on as well, or null for one of its own.</param>
    /// <returns>Its sheet.</returns>
    public Sheet Sweep(Paint paint, Bind bind, IReadOnlyList<Vector3> way, Section section, Vector3 ridge, bool isClosed = false, Func<float, float>? swell = null, Sheet? sheet = null)
    {
        int rows = isClosed ? way.Count : way.Count - 1;
        float[] shares = new float[rows + 1];
        (Vector3 At, Vector3 Side, Vector3 Up, Vector3 Bend, float Miter)[] frames = new (Vector3, Vector3, Vector3, Vector3, float)[rows + 1];

        for (int row = 0; row <= rows; row++)
        {
            Vector3 at = way[row % way.Count];
            Vector3 before = row > 0 || isClosed ? (at - way[(row + way.Count - 1) % way.Count]).Normalized() : Vector3.Zero;
            Vector3 after = row < rows || isClosed ? (way[(row + 1) % way.Count] - at).Normalized() : Vector3.Zero;
            Vector3 heading = (before + after).Normalized();
            Vector3 side = heading.Cross(ridge).Normalized();
            float straight = MathF.Max(heading.Dot(after.LengthSquared() > 0 ? after : before), 0.35f);
            frames[row] = (at, side, side.Cross(heading), (after - before).LengthSquared() > 0.0001f && before != Vector3.Zero && after != Vector3.Zero ? (after - before).Normalized() : Vector3.Zero, (1 / straight) - 1);
            shares[row] = row == 0 ? 0 : shares[row - 1] + at.DistanceTo(way[row - 1]);
        }

        float length = shares[^1];
        Limb molding = new(
            (along, turn, ease) =>
            {
                int from = 0;

                while (from + 1 < rows && shares[from + 1] <= (along * length) + 0.00001f)
                {
                    from++;
                }

                float within = Math.Clamp(((along * length) - shares[from]) / MathF.Max(shares[from + 1] - shares[from], 0.00001f), 0, 1);
                Vector2 at = section.At(turn, ease) * (swell?.Invoke(along) ?? 1);
                return Place(frames[from], at).Lerp(Place(frames[from + 1], at), within);
            },
            (_, _) => bind);
        return sculpt.Wrap(new Shell(molding, 0, 1, rows, section.Count, paint)
        {
            Sheet = sheet,
            Columns = section.Column,
            Rows = share => shares[Math.Clamp((int)MathF.Round(share * rows), 0, rows)] / length,
            IsClosedAtStart = !isClosed,
            IsClosedAtEnd = !isClosed
        });

        Vector3 Place((Vector3 At, Vector3 Side, Vector3 Up, Vector3 Bend, float Miter) frame, Vector2 at)
        {
            Vector3 off = (frame.Side * at.X) + (frame.Up * at.Y);
            return frame.At + off + (frame.Bend * off.Dot(frame.Bend) * frame.Miter);
        }
    }

    /// <summary>Adds a flat piece that faces along the Z axis of its own place: a door, a pane, a sign, a patch of canvas. Distances on its sheet are counted across from its middle.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="bind">The part it belongs to.</param>
    /// <param name="place">Where the middle of its lower edge is and how it is turned.</param>
    /// <param name="height">How tall it is.</param>
    /// <param name="half">Gets half its width at a share of its height.</param>
    /// <param name="thickness">How thick it is.</param>
    /// <param name="rows">How many rows of faces it has.</param>
    /// <param name="columns">How many faces each row has.</param>
    /// <param name="bulge">Gets how far forward a place on it is, from how far across and how far up it is in meters, or null for a flat one.</param>
    /// <param name="spread">Gets how far up each share of the rows is, or null for even ones.</param>
    /// <param name="back">What its back is painted with, or null for a shade of its front.</param>
    /// <param name="sheet">The sheet of an earlier one to be painted on as well, or null for one of its own.</param>
    /// <returns>Its sheet.</returns>
    public Sheet Panel(Paint paint, Bind bind, Transform3D place, float height, Func<float, float> half, float thickness = 0.02f, int rows = 1, int columns = 2, Func<float, float, float>? bulge = null, Func<float, float>? spread = null, Paint? back = null, Sheet? sheet = null)
    {
        // The sheet is as wide as the widest part, so that what is painted on it stays straight where the piece narrows.
        float widest = Enumerable.Range(0, 41).Max(step => half(step / 40f));
        Limb panel = new(
            (along, turn, ease) =>
            {
                float across = turn * 2 * widest;
                float up = along * height;
                return place * new Vector3(across, up, (bulge?.Invoke(across, up) ?? 0) + ease);
            },
            (_, _) => bind);
        return sculpt.Wrap(new Shell(panel, 0, 1, rows, columns, paint) { Sheet = sheet, Span = along => (half(along) / widest * -0.5f, half(along) / widest * 0.5f), Thickness = thickness, Rows = spread, Lining = back });
    }

    /// <summary>Adds a flat piece whose top is an arch.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="bind">The part it belongs to.</param>
    /// <param name="place">Where the middle of its lower edge is and how it is turned.</param>
    /// <param name="half">Half its width.</param>
    /// <param name="height">How tall it is at its middle.</param>
    /// <param name="rise">How much of that is the arch.</param>
    /// <param name="thickness">How thick it is.</param>
    /// <param name="steps">How many corners each side of the arch has.</param>
    /// <param name="sheet">The sheet of an earlier one to be painted on as well, or null for one of its own.</param>
    /// <returns>Its sheet.</returns>
    public Sheet Arched(Paint paint, Bind bind, Transform3D place, float half, float height, float rise, float thickness = 0.02f, int steps = 6, Sheet? sheet = null)
        => Panel(paint, bind, place, height, along => half * MathF.Sqrt(MathF.Max(1 - MathF.Pow(MathF.Max((along * height) - height + rise, 0) / rise, 2), 0.0004f)), thickness, steps + 1, 2, null, share => Climb(share * (steps + 1), steps, (height - rise) / height), null, sheet);

    /// <summary>Adds a flat round piece that faces along the Z axis of its own place, whose origin is its middle. Places along its sheet run from its lowest point to its highest.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="bind">The part it belongs to.</param>
    /// <param name="place">Where its middle is and how it is turned.</param>
    /// <param name="radius">Its radius.</param>
    /// <param name="thickness">How thick it is.</param>
    /// <param name="swell">How far its middle stands out.</param>
    /// <param name="rows">How many rows of faces it has.</param>
    /// <param name="sheet">The sheet of an earlier one to be painted on as well, or null for one of its own.</param>
    /// <returns>Its sheet.</returns>
    public Sheet Disc(Paint paint, Bind bind, Transform3D place, float radius, float thickness = 0.02f, float swell = 0, int rows = 8, Sheet? sheet = null)
        => Panel(
            paint,
            bind,
            place * new Transform3D(Basis.Identity, new Vector3(0, -radius, 0)),
            radius * 2,
            along => radius * MathF.Sqrt(MathF.Max(1 - MathF.Pow((along * 2) - 1, 2), 0.0004f)),
            thickness,
            rows,
            swell == 0 ? 2 : 6,
            swell == 0 ? null : (across, up) => swell * MathF.Max(1 - ((across * across) + MathF.Pow(up - radius, 2)) / (radius * radius), 0),
            share => 0.5f - (0.5f * MathF.Cos(share * MathF.PI)),
            null,
            sheet);

    /// <summary>Adds the frame around an arched opening.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="bind">The part it belongs to.</param>
    /// <param name="place">Where the middle of the lower edge of the opening is and how it is turned.</param>
    /// <param name="half">Half the width of the opening.</param>
    /// <param name="height">How tall the opening is at its middle.</param>
    /// <param name="rise">How much of that is the arch.</param>
    /// <param name="section">The outline of the frame, whose height points out of the wall.</param>
    /// <param name="isClosed">Whether it goes along the lower edge as well.</param>
    /// <param name="steps">How many corners each side of the arch has.</param>
    /// <param name="sheet">The sheet of an earlier one to be painted on as well, or null for one of its own.</param>
    /// <returns>Its sheet.</returns>
    public Sheet Frame(Paint paint, Bind bind, Transform3D place, float half, float height, float rise, Section section, bool isClosed = true, int steps = 6, Sheet? sheet = null)
    {
        List<Vector3> way = [new(half, 0, 0)];

        for (int step = 0; step <= steps * 2; step++)
        {
            float angle = MathF.PI * step / (steps * 2);
            way.Add(new Vector3(MathF.Cos(angle) * half, height - rise + (MathF.Sin(angle) * rise), 0));
        }

        way.Add(new Vector3(-half, 0, 0));
        return Sweep(paint, bind, [.. way.Select(point => place * point)], section, place.Basis.Z.Normalized(), isClosed, null, sheet);
    }

    /// <summary>Adds a solid as it is turned on a lathe around a straight axis, with a row of faces wherever its outline was given and one between where that is far apart.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="bind">The part it belongs to.</param>
    /// <param name="from">Where its axis starts.</param>
    /// <param name="to">Where its axis ends.</param>
    /// <param name="outline">How far off the axis its surface is, along the axis from zero to one.</param>
    /// <param name="ridge">Roughly where the first place around it faces, or null for the front.</param>
    /// <param name="flat">How thick it is toward there, compared with across.</param>
    /// <param name="sides">How many faces each row has.</param>
    /// <param name="gap">How far apart two rows may be before one more is put between them, as a share of its length. The smaller, the rounder.</param>
    /// <returns>Its sheet, on which places along run with the axis.</returns>
    public Sheet Lathed(Paint paint, Bind bind, Vector3 from, Vector3 to, Profile outline, Vector3? ridge = null, float flat = 1, int sides = 12, float gap = 0.22f)
    {
        float[] places = [.. outline.Places];
        float[] rows = [places[0], .. places.Skip(1).Zip(places).SelectMany(pair => pair.First - pair.Second > gap && places.Length > 2 ? new[] { (pair.First + pair.Second) * 0.5f, pair.First } : [pair.First])];
        Limb solid = Limb.Path(along => from.Lerp(to, along), along => outline[along], _ => bind, ridge ?? Vector3.Back, flat);
        return sculpt.Wrap(new Shell(solid, 0, 1, rows.Length - 1, sides, paint) { Rows = share => rows[(int)MathF.Round(share * (rows.Length - 1))], IsClosedAtStart = true, IsClosedAtEnd = true });
    }

    /// <summary>Adds a small ball that nobody looks at closely: a knob, a bolt, a blossom.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="bind">The part it belongs to.</param>
    /// <param name="middle">Its middle.</param>
    /// <param name="radii">Its radius along each axis.</param>
    /// <param name="turn">How it is turned, or null for upright.</param>
    /// <param name="sides">How many faces it has around it.</param>
    /// <returns>Its sheet, on which places along run from zero at the bottom to one on top.</returns>
    public Sheet Knob(Paint paint, Bind bind, Vector3 middle, Vector3 radii, Basis? turn = null, int sides = 6)
    {
        Basis basis = turn ?? Basis.Identity;
        Limb ball = new(
            (along, around, ease) =>
            {
                float angle = (along - 0.5f) * MathF.PI;
                float way = around * MathF.Tau;
                return middle + (basis * new Vector3(MathF.Sin(way) * MathF.Cos(angle) * (radii.X + ease), MathF.Sin(angle) * (radii.Y + ease), MathF.Cos(way) * MathF.Cos(angle) * (radii.Z + ease)));
            },
            (_, _) => bind);
        return sculpt.Wrap(new Shell(ball, 0.08f, 0.92f, 4, sides, paint) { IsClosedAtStart = true, IsClosedAtEnd = true }).Light((_, along, _) => (0.35f * MathF.Exp(-MathF.Pow((along - 0.76f) / 0.12f, 2))) - (0.25f * Mathf.SmoothStep(0.4f, 0, along)));
    }

    /// <summary>Adds a round stick that may grow thinner toward its end.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="bind">The part it belongs to.</param>
    /// <param name="from">Where it starts.</param>
    /// <param name="to">Where it ends.</param>
    /// <param name="girth">Its radius at the start.</param>
    /// <param name="end">Its radius at the end, or null for the same.</param>
    /// <param name="sides">How many faces it has around it.</param>
    /// <returns>Its sheet.</returns>
    public Sheet Stick(Paint paint, Bind bind, Vector3 from, Vector3 to, float girth, float? end = null, int sides = 8)
    {
        Vector3 way = (to - from).Normalized();
        float last = end ?? girth;
        return sculpt.Turned(paint, bind, from, to, new Profile((0, girth), (1, last)), MathF.Abs(way.Z) > 0.9f ? Vector3.Up : Vector3.Back, 1, 1, sides);
    }

    /// <summary>Adds a rope through a number of places, with its strands wound around it.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="bind">The part it belongs to.</param>
    /// <param name="way">The places, evenly spread along it.</param>
    /// <param name="girth">Its radius.</param>
    /// <param name="rings">How many rows of faces it has.</param>
    /// <param name="sides">How many faces it has around it.</param>
    /// <returns>Its sheet.</returns>
    public Sheet Rope(Paint paint, Bind bind, IReadOnlyList<Vector3> way, float girth, int rings = 10, int sides = 6)
    {
        Sheet sheet = sculpt.Horn(paint, bind, way, new Profile((0, girth), (1, girth)), new Vector3(0.31f, 0.2f, 0.93f), 1, rings, sides);
        return sheet.Light((across, along, _) => 0.4f * MathF.Sin(((along * sheet.Pace) + (across * 0.8f)) * MathF.Tau / (girth * 3.4f)));
    }

    /// <summary>Hangs a line between two places.</summary>
    /// <param name="from">The one place.</param>
    /// <param name="to">The other place.</param>
    /// <param name="sag">How far its middle hangs down.</param>
    /// <param name="count">How many places it is given with.</param>
    /// <returns>The places along it.</returns>
    public IReadOnlyList<Vector3> Hang(Vector3 from, Vector3 to, float sag, int count = 7)
        => [.. Enumerable.Range(0, count).Select(index => index / (count - 1f)).Select(share => from.Lerp(to, share) - new Vector3(0, sag * 4 * share * (1 - share), 0))];

    private float Climb(float step, int steps, float foot)
        => step <= 1 ? step * foot : foot + ((1 - foot) * MathF.Sin(MathF.PI * 0.5f * Math.Clamp((step - 1) / steps, 0, 1)));
}
