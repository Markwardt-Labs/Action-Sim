namespace Markwardt.LingeringSky;

/// <summary>
/// One piece of the picture a body is painted with: the surface of a garment, a stretch of skin or a lock of hair, laid out flat. It
/// is painted the way a texture is painted by hand: a ground color, on that whatever is sewn or printed onto it, and over all of it
/// soft light and shade. A place on it is given as on the surface itself: meters across from an anchor, which is a share of the way
/// around the surface, and the same measure along that the surface was built with. What is painted later lies on top.
/// </summary>
internal sealed class Sheet
{
    /// <summary>Lays out a sheet.</summary>
    /// <param name="ground">What it is painted with to begin with.</param>
    /// <param name="around">From where to where around its surface it reaches, in shares of a whole turn.</param>
    /// <param name="along">From where to where along its surface it reaches.</param>
    /// <param name="girths">How far it is once around the surface, in meters, at places spread evenly along it.</param>
    /// <param name="pace">How many meters a unit along the surface is.</param>
    /// <param name="fineness">How finely it is painted, where one is as finely as the rest of the body.</param>
    /// <param name="span">Gets from where to where around the surface the cloth reaches at a place along it, or null when it reaches everywhere.</param>
    public Sheet(Paint ground, (float From, float To) around, (float From, float To) along, IReadOnlyList<float> girths, float pace, float fineness = 1, Func<float, (float From, float To)>? span = null)
    {
        Ground = ground;
        Around = around;
        Along = along;
        Pace = pace;
        Fineness = fineness;
        this.girths = girths;
        this.span = span;
        Size = new Vector2(girths.Max() * MathF.Abs(around.To - around.From), MathF.Abs(along.To - along.From) * pace);
    }

    private readonly IReadOnlyList<float> girths;
    private readonly Func<float, (float From, float To)>? span;
    private readonly List<Mark> marks = [];
    private readonly Grain grain = new();
    private readonly float settled = 0.7f;
    private int creases;

    /// <summary>What the sheet is painted with to begin with, which also says how its surface shines.</summary>
    public Paint Ground { get; }

    /// <summary>From where to where around its surface the sheet reaches.</summary>
    public (float From, float To) Around { get; }

    /// <summary>From where to where along its surface the sheet reaches.</summary>
    public (float From, float To) Along { get; }

    /// <summary>How many meters a unit along the surface is.</summary>
    public float Pace { get; }

    /// <summary>How finely the sheet is painted, where one is as finely as the rest of the body.</summary>
    public float Fineness { get; }

    /// <summary>How wide and how long the surface is, in meters.</summary>
    public Vector2 Size { get; }

    /// <summary>How unevenly the paint lies: a little of it keeps a large surface from looking like plastic.</summary>
    public float Unevenness { get; set; } = 0.05f;

    /// <summary>Gets how far it is once around the surface.</summary>
    /// <param name="along">Where along the surface.</param>
    /// <returns>The distance in meters.</returns>
    public float Girth(float along)
    {
        float place = Math.Clamp(Share(along), 0, 1) * (girths.Count - 1);
        int from = Math.Min((int)place, Math.Max(girths.Count - 2, 0));
        return Mathf.Lerp(girths[from], girths[Math.Min(from + 1, girths.Count - 1)], place - from);
    }

    /// <summary>Gets how far along the sheet a place is.</summary>
    /// <param name="along">Where along the surface.</param>
    /// <returns>Zero at the start and one at the end.</returns>
    public float Share(float along)
        => (along - Along.From) / (Along.To - Along.From);

    /// <summary>Gets where on the sheet a place on the surface is.</summary>
    /// <param name="turn">Where around the surface.</param>
    /// <param name="along">Where along the surface.</param>
    /// <returns>The place, from zero to one both across and along the sheet.</returns>
    public Vector2 Place(float turn, float along)
        => new((turn - Around.From) / (Around.To - Around.From), Share(along));

    /// <summary>Paints whatever a measure covers.</summary>
    /// <param name="paint">The paint.</param>
    /// <param name="depth">Gets how deep inside the painted part a place is, in meters, from how far across from the anchor it is, how far along and where around. Less than zero is outside.</param>
    /// <param name="soft">How soft the edge is, in meters.</param>
    /// <param name="anchor">Where around the surface distances across are counted from.</param>
    /// <param name="across">From where to where across the paint reaches at most.</param>
    /// <param name="along">From where to where along the paint reaches at most.</param>
    /// <returns>This sheet.</returns>
    public Sheet Cover(Paint paint, Func<float, float, float, float> depth, float soft = 0, float anchor = 0, (float From, float To)? across = null, (float From, float To)? along = null)
    {
        marks.Add(new Mark(anchor, across ?? (float.NegativeInfinity, float.PositiveInfinity), along ?? (float.NegativeInfinity, float.PositiveInfinity), depth, paint, soft));
        return this;
    }

    /// <summary>Lays light and shade over a part of the sheet.</summary>
    /// <param name="light">Gets how much light a place is given, or how much is taken from it when less than zero, from how far across from the anchor it is, how far along and where around.</param>
    /// <param name="anchor">Where around the surface distances across are counted from.</param>
    /// <param name="across">From where to where across it reaches at most.</param>
    /// <param name="along">From where to where along it reaches at most.</param>
    /// <returns>This sheet.</returns>
    public Sheet Light(Func<float, float, float, float> light, float anchor = 0, (float From, float To)? across = null, (float From, float To)? along = null)
    {
        marks.Add(new Mark(anchor, across ?? (float.NegativeInfinity, float.PositiveInfinity), along ?? (float.NegativeInfinity, float.PositiveInfinity), light, null, 0));
        return this;
    }

    /// <summary>Lays a soft patch of light or shade onto the sheet.</summary>
    /// <param name="amount">How much light, less than zero for shade.</param>
    /// <param name="anchor">Where around the surface distances across are counted from.</param>
    /// <param name="middle">Its middle: how far across and where along.</param>
    /// <param name="radii">How far it reaches across, in meters, and along.</param>
    /// <returns>This sheet.</returns>
    public Sheet Dab(float amount, float anchor, Vector2 middle, Vector2 radii)
        => Light(
            (across, along, _) =>
            {
                float x = (across - middle.X) / radii.X;
                float y = (along - middle.Y) / radii.Y;
                float left = 1 - (x * x) - (y * y);
                return left <= 0 ? 0 : amount * left * left;
            },
            anchor,
            (middle.X - radii.X, middle.X + radii.X),
            (middle.Y - radii.Y, middle.Y + radii.Y));

    /// <summary>Paints a band all the way across the sheet.</summary>
    /// <param name="paint">The paint.</param>
    /// <param name="from">Where along the surface it starts.</param>
    /// <param name="to">Where it ends.</param>
    /// <param name="soft">How soft its edges are, in meters.</param>
    /// <returns>This sheet.</returns>
    public Sheet Band(Paint paint, float from, float to, float soft = 0)
        => Cover(paint, (_, along, _) => MathF.Min(along - from, to - along) * Pace, soft, 0, null, (from - (soft / Pace) - 0.01f, to + (soft / Pace) + 0.01f));

    /// <summary>Paints an area with corners.</summary>
    /// <param name="paint">The paint.</param>
    /// <param name="anchor">Where around the surface distances across are counted from.</param>
    /// <param name="corners">Its corners in order: how far across and where along each is.</param>
    /// <param name="isRound">Whether its outline is rounded at the corners.</param>
    /// <param name="soft">How soft its edge is, in meters.</param>
    /// <returns>This sheet.</returns>
    public Sheet Area(Paint paint, float anchor, IReadOnlyList<Vector2> corners, bool isRound = false, float soft = 0)
    {
        Track outline = Draw(corners, isRound, true);
        (float Across, float Along) margin = (soft + 0.004f, (soft + 0.004f) / Pace);
        return Cover(paint, (across, along, _) => outline.Depth(across, along * Pace), soft, anchor, (outline.Reach.Position.X - margin.Across, outline.Reach.End.X + margin.Across), ((outline.Reach.Position.Y / Pace) - margin.Along, (outline.Reach.End.Y / Pace) + margin.Along));
    }

    /// <summary>Paints a line.</summary>
    /// <param name="paint">The paint.</param>
    /// <param name="anchor">Where around the surface distances across are counted from.</param>
    /// <param name="width">How wide it is, in meters.</param>
    /// <param name="points">The points it goes through: how far across and where along each is.</param>
    /// <param name="isCurved">Whether it is rounded at the points.</param>
    /// <param name="taper">How much it narrows toward its end, from zero to one.</param>
    /// <param name="soft">How soft its edge is, in meters.</param>
    /// <returns>This sheet.</returns>
    public Sheet Line(Paint paint, float anchor, float width, IReadOnlyList<Vector2> points, bool isCurved = true, float taper = 0, float soft = 0)
    {
        Track line = Draw(points, isCurved);
        return Follow(line, anchor, width + soft, (aside, along) => (width * 0.5f * (1 - (taper * along / line.Length))) - MathF.Abs(aside), paint, soft);
    }

    /// <summary>Lays light and shade beside a line, which is how folds and seams are painted.</summary>
    /// <param name="line">The line, in meters.</param>
    /// <param name="anchor">Where around the surface distances across are counted from.</param>
    /// <param name="reach">How far from the line it reaches.</param>
    /// <param name="light">Gets how much light falls on a place from how far aside of the line it is and how far along the line.</param>
    /// <returns>This sheet.</returns>
    public Sheet Follow(Track line, float anchor, float reach, Func<float, float, float> light)
        => Light(
            (across, along, _) =>
            {
                (float aside, float way) = line.Nearest(across, along * Pace);
                return light(aside, way);
            },
            anchor,
            (line.Reach.Position.X - reach, line.Reach.End.X + reach),
            ((line.Reach.Position.Y - reach) / Pace, (line.Reach.End.Y + reach) / Pace));

    /// <summary>Paints beside a line.</summary>
    /// <param name="line">The line, in meters.</param>
    /// <param name="anchor">Where around the surface distances across are counted from.</param>
    /// <param name="reach">How far from the line it reaches at most.</param>
    /// <param name="depth">Gets how deep inside the painted part a place is from how far aside of the line it is and how far along the line.</param>
    /// <param name="paint">The paint.</param>
    /// <param name="soft">How soft the edge is, in meters.</param>
    /// <returns>This sheet.</returns>
    public Sheet Follow(Track line, float anchor, float reach, Func<float, float, float> depth, Paint paint, float soft = 0)
        => Cover(
            paint,
            (across, along, _) =>
            {
                (float aside, float way) = line.Nearest(across, along * Pace);
                return depth(aside, way);
            },
            soft,
            anchor,
            (line.Reach.Position.X - reach, line.Reach.End.X + reach),
            ((line.Reach.Position.Y - reach) / Pace, (line.Reach.End.Y + reach) / Pace));

    /// <summary>Paints one fold of cloth: a soft ridge with light on one side and shade on the other, which fades toward both ends.</summary>
    /// <param name="anchor">Where around the surface distances across are counted from.</param>
    /// <param name="from">Where it starts: how far across and where along.</param>
    /// <param name="to">Where it ends.</param>
    /// <param name="width">How broad it is, in meters.</param>
    /// <param name="strength">How deep it is.</param>
    /// <param name="bow">How far its middle bends aside, in meters.</param>
    /// <returns>This sheet.</returns>
    public Sheet Crease(float anchor, Vector2 from, Vector2 to, float width, float strength, float bow = 0)
    {
        Vector2 start = new(from.X, from.Y * Pace);
        Vector2 end = new(to.X, to.Y * Pace);
        Vector2 across = (end - start).Orthogonal().Normalized();
        Track line = new([start, ((start + end) * 0.5f) + (across * bow), end], true);
        return Follow(line, anchor, width * 2.4f, (aside, way) =>
        {
            float place = way / line.Length;
            float fade = 4 * place * (1 - place);
            float off = aside / width;
            float narrow = off * 2.6f;
            return strength * MathF.Sqrt(fade) * ((1.5f * off * MathF.Exp(-off * off)) - (0.35f * MathF.Exp(-narrow * narrow)));
        });
    }

    /// <summary>Paints a number of folds around a place, each a little different from the next, the way cloth gathers at a joint.</summary>
    /// <param name="anchor">Where around the surface distances across are counted from.</param>
    /// <param name="middle">The place: how far across and where along.</param>
    /// <param name="spread">How far apart the folds are at most, across in meters and along.</param>
    /// <param name="count">How many there are.</param>
    /// <param name="length">How long each is, in meters.</param>
    /// <param name="slant">How steeply they run, as an angle against straight across.</param>
    /// <param name="strength">How deep they are.</param>
    /// <param name="width">How broad they are, in meters.</param>
    /// <returns>This sheet.</returns>
    public Sheet Rumple(float anchor, Vector2 middle, Vector2 spread, int count, float length, float slant, float strength, float width = 0.012f)
    {
        for (int index = 0; index < count; index++)
        {
            float even = count == 1 ? 0 : (((float)index / (count - 1)) * 2) - 1;
            int number = creases++ * 5;
            Vector2 place = middle + new Vector2(((grain.Roll(number) * 2) - 1) * spread.X, ((even * 0.8f) + (0.25f * ((grain.Roll(number + 1) * 2) - 1))) * spread.Y);
            float angle = slant + (0.4f * ((grain.Roll(number + 2) * 2) - 1));
            float half = length * 0.5f * (0.65f + (0.7f * grain.Roll(number + 3)));
            Vector2 way = new(MathF.Cos(angle) * half, MathF.Sin(angle) * half / Pace);
            Crease(anchor, place - way, place + way, width * (0.75f + (0.5f * grain.Roll(number + 4))), strength * (0.7f + (0.6f * grain.Roll(number + 3))), half * 0.22f * (index % 2 == 0 ? 1 : -1));
        }

        return this;
    }

    /// <summary>Gets how far a place on the surface is from the nearest of some edges of the cloth.</summary>
    /// <param name="turn">Where around the surface.</param>
    /// <param name="along">Where along the surface.</param>
    /// <param name="edges">The edges.</param>
    /// <returns>The distance in meters, less than zero beyond an edge.</returns>
    public float Inside(float turn, float along, Edges edges)
    {
        float distance = float.MaxValue;

        if ((edges & Edges.Start) != 0)
        {
            distance = MathF.Min(distance, (along - Along.From) * Pace);
        }

        if ((edges & Edges.End) != 0)
        {
            distance = MathF.Min(distance, (Along.To - along) * Pace);
        }

        if ((edges & Edges.Sides) != 0 && span is not null)
        {
            (float from, float to) = span(along);
            distance = MathF.Min(distance, MathF.Min(turn - from, to - turn) * Girth(along));
        }

        return distance;
    }

    /// <summary>Turns points on the surface into a line in meters.</summary>
    /// <param name="points">The points: how far across and where along each is.</param>
    /// <param name="isCurved">Whether the line is rounded at the points.</param>
    /// <param name="isClosed">Whether it goes on from the last point to the first.</param>
    /// <returns>The line.</returns>
    public Track Draw(IReadOnlyList<Vector2> points, bool isCurved = false, bool isClosed = false)
        => new([.. points.Select(point => new Vector2(point.X, point.Y * Pace))], isCurved, isClosed);

    /// <summary>Paints the sheet into the picture of its body.</summary>
    /// <param name="picture">The picture, four bytes to a pixel: the color, and how far it takes on the color of a form.</param>
    /// <param name="width">How many pixels wide the picture is.</param>
    /// <param name="place">The part of the picture that belongs to the sheet.</param>
    /// <param name="margin">How many pixels of that lie beyond the edges of the sheet on every side.</param>
    public void Develop(Memory<byte> picture, int width, Rect2I place, int margin)
    {
        int columns = place.Size.X;
        int rows = place.Size.Y;
        Easel easel = new(columns, rows, margin, this);
        easel.Prime(Ground);

        foreach (Mark mark in marks)
        {
            easel.Apply(mark, settled);
        }

        easel.Finish(picture.Span, width, place.Position, grain, Unevenness);
    }
}

/// <summary>What is sewn onto cloth and set into leather: seams, borders, zips, pockets, studs, buckles and laces, and the shadow one garment casts on another.</summary>
internal static class SheetExtensions
{
    extension(Sheet sheet)
    {
        /// <summary>Sews two pieces of cloth together along a line: a fine groove with a raised edge beside it.</summary>
        /// <param name="anchor">Where around the surface distances across are counted from.</param>
        /// <param name="points">The points the seam goes through: how far across and where along each is.</param>
        /// <param name="isCurved">Whether it is rounded at the points.</param>
        /// <param name="strength">How deep it is.</param>
        /// <returns>The sheet.</returns>
        public Sheet Seam(float anchor, IReadOnlyList<Vector2> points, bool isCurved = true, float strength = 0.6f)
            => sheet.Follow(sheet.Draw(points, isCurved), anchor, 0.014f, (aside, _) => strength * ((0.45f * Bell((aside - 0.0055f) / 0.0035f)) - Bell(aside / 0.0021f)));

        /// <summary>Sews two pieces of cloth together all the way across the sheet.</summary>
        /// <param name="along">Where along the surface the seam is.</param>
        /// <param name="strength">How deep it is.</param>
        /// <returns>The sheet.</returns>
        public Sheet Ring(float along, float strength = 0.6f)
            => sheet.Light((_, at, _) => strength * ((0.45f * Bell((((at - along) * sheet.Pace) - 0.0055f) / 0.0035f)) - Bell((at - along) * sheet.Pace / 0.0021f)), 0, null, (along - (0.014f / sheet.Pace), along + (0.014f / sheet.Pace)));

        /// <summary>Sews a row of visible stitches beside a line.</summary>
        /// <param name="paint">The paint of the thread.</param>
        /// <param name="anchor">Where around the surface distances across are counted from.</param>
        /// <param name="aside">How far beside the line they are, less than zero for its other side.</param>
        /// <param name="points">The points the line goes through.</param>
        /// <param name="isCurved">Whether it is rounded at the points.</param>
        /// <returns>The sheet.</returns>
        public Sheet Stitches(Paint paint, float anchor, float aside, IReadOnlyList<Vector2> points, bool isCurved = true)
            => sheet.Follow(sheet.Draw(points, isCurved), anchor, MathF.Abs(aside) + 0.003f, (away, way) => MathF.Min(0.001f - MathF.Abs(away - aside), 0.003f - MathF.Abs(Mathf.PosMod(way, 0.0095f) - 0.00475f)), paint);

        /// <summary>Sews a border onto the edges of the cloth, with a groove where it ends.</summary>
        /// <param name="paint">The paint of the border.</param>
        /// <param name="width">How wide it is, in meters.</param>
        /// <param name="edges">The edges.</param>
        /// <param name="strength">How far it stands out from the cloth.</param>
        /// <returns>The sheet.</returns>
        public Sheet Trim(Paint paint, float width, Edges edges, float strength = 0.6f)
        {
            sheet.Cover(paint, (_, along, turn) => width - sheet.Inside(turn, along, edges));
            return sheet.Light((_, along, turn) =>
            {
                float inside = sheet.Inside(turn, along, edges);
                float swell = inside > 0 && inside < width ? 0.3f * MathF.Sin(MathF.PI * inside / width) : 0;
                return strength * (swell - Bell((inside - width - 0.0015f) / 0.003f) - (0.6f * Bell(inside / 0.0025f)));
            });
        }

        /// <summary>Sets the teeth of an open zip along the edges at which the cloth stands open.</summary>
        /// <param name="metal">The paint of the teeth.</param>
        /// <param name="tape">The paint of the tape they sit on.</param>
        /// <param name="width">How wide the tape is, in meters.</param>
        /// <returns>The sheet.</returns>
        public Sheet Teeth(Paint metal, Paint tape, float width = 0.013f)
        {
            sheet.Trim(tape, width, Edges.Sides, 0.45f);
            sheet.Cover(metal, (_, along, turn) => MathF.Min((width * 0.3f) - MathF.Abs(sheet.Inside(turn, along, Edges.Sides) - (width * 0.4f)), 0.0032f - MathF.Abs(Mathf.PosMod(along * sheet.Pace, 0.0115f) - 0.00575f)));
            return sheet;
        }

        /// <summary>Sews a closed zip onto the cloth: a tape with a row of teeth down its middle.</summary>
        /// <param name="metal">The paint of the teeth.</param>
        /// <param name="tape">The paint of the tape.</param>
        /// <param name="anchor">Where around the surface distances across are counted from.</param>
        /// <param name="points">The points it goes through, from the slider on: how far across and where along each is.</param>
        /// <param name="width">How wide it is, in meters.</param>
        /// <returns>The sheet.</returns>
        public Sheet Zip(Paint metal, Paint tape, float anchor, IReadOnlyList<Vector2> points, float width = 0.022f)
        {
            Track line = sheet.Draw(points, true);
            sheet.Follow(line, anchor, width, (aside, _) => (width * 0.5f) - MathF.Abs(aside), tape);
            sheet.Follow(line, anchor, width, (aside, _) => (0.35f * Bell((MathF.Abs(aside) - (width * 0.62f)) / 0.003f)) - (0.7f * Bell((MathF.Abs(aside) - (width * 0.5f)) / 0.0018f)));
            sheet.Follow(line, anchor, width, (aside, way) => MathF.Min((width * 0.2f) - MathF.Abs(aside), 0.0032f - MathF.Abs(Mathf.PosMod(way, 0.0105f) - 0.00525f)), metal);
            sheet.Follow(line, anchor, width, (aside, way) => MathF.Min((width * 0.24f) - MathF.Abs(aside), 0.017f - way), metal);
            return sheet.Follow(line, anchor, width, (aside, way) => way < 0.02f ? (0.5f * Bell((aside + (width * 0.08f)) / 0.0025f)) - (0.8f * Bell((way - 0.018f) / 0.002f)) : 0);
        }

        /// <summary>Sews a pocket onto the cloth.</summary>
        /// <param name="anchor">Where around the surface distances across are counted from.</param>
        /// <param name="middle">Its middle: how far across and where along.</param>
        /// <param name="size">How wide it is in meters, and how long in the measure along the surface, from its opening to its bottom. A length less than zero is for a surface that runs upward.</param>
        /// <param name="flap">The paint of the flap over its opening, or null for a pocket without one.</param>
        /// <returns>The sheet.</returns>
        public Sheet Pocket(float anchor, Vector2 middle, Vector2 size, Paint? flap = null)
        {
            Vector2 half = size * 0.5f;
            Vector2[] outline = [middle + new Vector2(-half.X, -half.Y), middle + new Vector2(half.X, -half.Y), middle + new Vector2(half.X * 0.94f, half.Y * 0.8f), middle + new Vector2(half.X * 0.7f, half.Y), middle + new Vector2(-half.X * 0.7f, half.Y), middle + new Vector2(-half.X * 0.94f, half.Y * 0.8f)];
            Track edge = sheet.Draw(outline, false, true);
            sheet.Dab(0.22f, anchor, middle, new Vector2(half.X * 1.1f, MathF.Abs(half.Y) * 1.1f));
            sheet.Follow(edge, anchor, 0.016f, (aside, _) => (0.4f * Bell((MathF.Abs(aside) - 0.006f) / 0.0035f)) - (0.75f * Bell(aside / 0.0024f)));

            if (flap is { } paint)
            {
                Vector2[] lid = [middle + new Vector2(-half.X * 1.06f, -half.Y * 1.08f), middle + new Vector2(half.X * 1.06f, -half.Y * 1.08f), middle + new Vector2(half.X * 1.06f, -half.Y * 0.42f), middle + new Vector2(0, -half.Y * 0.2f), middle + new Vector2(-half.X * 1.06f, -half.Y * 0.42f)];
                Track rim = sheet.Draw(lid, false, true);
                sheet.Follow(rim, anchor, 0.02f, (aside, _) => -0.6f * Bell(aside / 0.007f));
                sheet.Area(paint, anchor, lid);
                sheet.Follow(rim, anchor, 0.014f, (aside, _) => (0.3f * Bell((MathF.Abs(aside) - 0.005f) / 0.003f)) - (0.65f * Bell(aside / 0.002f)));
            }

            return sheet;
        }

        /// <summary>Sets a round stud, a button or an eyelet onto the surface.</summary>
        /// <param name="paint">Its paint.</param>
        /// <param name="anchor">Where around the surface distances across are counted from.</param>
        /// <param name="place">Where it is: how far across and where along.</param>
        /// <param name="radius">Its radius in meters.</param>
        /// <returns>The sheet.</returns>
        public Sheet Stud(Paint paint, float anchor, Vector2 place, float radius)
        {
            (float From, float To) across = (place.X - (radius * 2.2f), place.X + (radius * 2.2f));
            (float From, float To) along = (place.Y - (radius * 2.2f / sheet.Pace), place.Y + (radius * 2.2f / sheet.Pace));
            float Away(float x, float y, Vector2 from) => MathF.Sqrt(MathF.Pow(x - from.X, 2) + MathF.Pow((y - from.Y) * sheet.Pace, 2));
            float up = sheet.Along.To > sheet.Along.From ? -0.35f : 0.35f;
            sheet.Light((x, y, _) => -0.7f * Bell(MathF.Max(Away(x, y, place) - radius, 0) / (radius * 0.45f)), anchor, across, along);
            sheet.Cover(paint, (x, y, _) => radius - Away(x, y, place), 0, anchor, across, along);
            return sheet.Light((x, y, _) => Away(x, y, place) < radius ? (0.75f * Bell(Away(x, y, place + new Vector2(radius * 0.25f, up * radius / sheet.Pace)) / (radius * 0.4f))) - (0.65f * Bell((Away(x, y, place) - radius) / (radius * 0.3f))) : 0, anchor, across, along);
        }

        /// <summary>Puts a buckle onto a strap that runs across the surface: a frame with a prong.</summary>
        /// <param name="metal">Its paint.</param>
        /// <param name="anchor">Where around the surface distances across are counted from.</param>
        /// <param name="middle">Its middle: how far across and where along.</param>
        /// <param name="size">How wide and how tall it is, in meters.</param>
        /// <returns>The sheet.</returns>
        public Sheet Buckle(Paint metal, float anchor, Vector2 middle, Vector2 size)
        {
            float bar = MathF.Min(size.X, size.Y) * 0.2f;
            (float From, float To) across = (middle.X - size.X, middle.X + size.X);
            (float From, float To) along = (middle.Y - (size.Y / sheet.Pace), middle.Y + (size.Y / sheet.Pace));
            float Frame(float x, float y)
            {
                float wide = (size.X * 0.5f) - MathF.Abs(x - middle.X);
                float tall = (size.Y * 0.5f) - MathF.Abs((y - middle.Y) * sheet.Pace);
                return MathF.Min(wide, tall);
            }

            float up = sheet.Along.To > sheet.Along.From ? -1 : 1;
            sheet.Light((x, y, _) => -0.6f * Bell(MathF.Max(-Frame(x, y), 0) / 0.005f), anchor, across, along);
            sheet.Cover(metal, (x, y, _) => MathF.Max((bar * 0.5f) - MathF.Abs(Frame(x, y) - (bar * 0.5f)), MathF.Min(Frame(x, y), (bar * 0.35f) - MathF.Abs((y - middle.Y) * sheet.Pace))), 0, anchor, across, along);
            return sheet.Light((x, y, _) => Frame(x, y) > 0 && Frame(x, y) < bar ? (0.5f * Bell((Frame(x, y) - (bar * 0.6f)) / (bar * 0.3f))) + (0.35f * up * Math.Clamp((y - middle.Y) * sheet.Pace / size.Y * 2, -1, 1)) - (0.5f * Bell(Frame(x, y) / (bar * 0.25f))) : 0, anchor, across, along);
        }

        /// <summary>Threads laces back and forth between two rows of eyelets.</summary>
        /// <param name="paint">The paint of the laces.</param>
        /// <param name="metal">The paint of the eyelets.</param>
        /// <param name="anchor">Where around the surface distances across are counted from.</param>
        /// <param name="from">The first eyelet of one row: how far across and where along.</param>
        /// <param name="to">The last eyelet of the same row.</param>
        /// <param name="count">How many times they cross.</param>
        /// <param name="width">How thick they are, in meters.</param>
        /// <returns>The sheet.</returns>
        public Sheet Laces(Paint paint, Paint metal, float anchor, Vector2 from, Vector2 to, int count, float width = 0.006f)
        {
            for (int cross = 0; cross < count; cross++)
            {
                Vector2 near = from.Lerp(to, (float)cross / count);
                Vector2 far = from.Lerp(to, (cross + 1f) / count);

                foreach (int side in new[] { 1, -1 })
                {
                    Vector2[] way = [near with { X = side * near.X }, far with { X = -side * far.X }];
                    Track lace = sheet.Draw(way);
                    sheet.Follow(lace, anchor, width * 2, (aside, _) => -0.6f * Bell(aside / width));
                    sheet.Line(paint, anchor, width, way, false);
                    sheet.Follow(lace, anchor, width, (aside, _) => (0.35f * Bell(aside / (width * 0.25f))) - (0.4f * Bell((MathF.Abs(aside) - (width * 0.5f)) / (width * 0.18f))));
                }

                sheet.Stud(metal, anchor, near, width * 0.6f).Stud(metal, anchor, near with { X = -near.X }, width * 0.6f);
            }

            return sheet;
        }

        /// <summary>Knits ribs into a stretch of the cloth, as cuffs and hems have them.</summary>
        /// <param name="from">Where along the surface they start.</param>
        /// <param name="to">Where they end.</param>
        /// <param name="pitch">How far they are apart, in meters.</param>
        /// <param name="strength">How deep they are.</param>
        /// <returns>The sheet.</returns>
        public Sheet Ribs(float from, float to, float pitch = 0.008f, float strength = 0.28f)
            => sheet.Light(
                (across, along, _) =>
                {
                    float share = Math.Clamp((along - from) / (to - from), 0, 1);
                    return (strength * MathF.Cos(across * MathF.Tau / pitch)) - (0.55f * (Bell(share / 0.12f) + Bell((share - 1) / 0.12f))) + (0.18f * MathF.Sin(MathF.PI * share));
                },
                0,
                null,
                (MathF.Min(from, to), MathF.Max(from, to)));

        /// <summary>Quilts the cloth: seams that cross each other aslant, with a padded square between them.</summary>
        /// <param name="size">How far the seams are apart, in meters.</param>
        /// <param name="strength">How deep they are.</param>
        /// <returns>The sheet.</returns>
        public Sheet Quilt(float size = 0.028f, float strength = 0.4f)
            => sheet.Light((across, along, _) =>
            {
                float y = along * sheet.Pace;
                float one = MathF.Abs(Mathf.PosMod(across + y, size) - (size * 0.5f));
                float other = MathF.Abs(Mathf.PosMod(across - y, size) - (size * 0.5f));
                float seam = (size * 0.5f) - MathF.Max(one, other);
                return strength * ((0.35f * MathF.Min(seam / (size * 0.3f), 1)) - Bell(seam / 0.0022f));
            });

        /// <summary>Polishes metal: bands of light and dark one above the other, the way the ground and the sky are mirrored in it.</summary>
        /// <param name="strength">How strongly it mirrors them.</param>
        /// <param name="middle">Where along the sheet, as a share of it, the ground ends and the sky begins.</param>
        /// <returns>The sheet.</returns>
        public Sheet Polish(float strength = 0.5f, float middle = 0.45f)
            => sheet.Light((_, along, turn) =>
            {
                float share = sheet.Share(along) - middle + (0.03f * MathF.Sin(turn * MathF.Tau * 2));
                return strength * ((0.95f * Bell((share - 0.16f) / 0.1f)) - (0.75f * Bell((share + 0.02f) / 0.07f)) + (0.35f * Bell((share + 0.2f) / 0.08f)) - (0.4f * Mathf.SmoothStep(-0.3f, -0.5f, share)));
            });

        /// <summary>Gathers the cloth toward a band that holds it: folds side by side that are deepest at the band and fade away from it.</summary>
        /// <param name="band">Where along the surface the band is.</param>
        /// <param name="end">Where the folds have faded.</param>
        /// <param name="pitch">How far they are apart, in meters.</param>
        /// <param name="strength">How deep they are.</param>
        /// <returns>The sheet.</returns>
        public Sheet Gathers(float band, float end, float pitch = 0.034f, float strength = 0.45f)
            => sheet.Light(
                (across, along, _) =>
                {
                    float share = 1 - Math.Clamp((along - band) / (end - band), 0, 1);
                    float place = (across / pitch) + (0.35f * MathF.Sin(across * 31)) + (0.25f * MathF.Sin((along * 9) + (across * 17)));
                    float reach = share + (0.35f * MathF.Sin((across / pitch * 2.4f) + 1));
                    return strength * Math.Clamp(reach, 0, 1) * MathF.Sqrt(share) * MathF.Cos(place * MathF.Tau);
                },
                0,
                null,
                (MathF.Min(band, end), MathF.Max(band, end)));

        /// <summary>Lays the turns of a bandage over the cloth, each over the one before.</summary>
        /// <param name="pitch">How far the turns are apart, in meters.</param>
        /// <param name="slope">How steeply they run.</param>
        /// <param name="strength">How deep the shade between them is.</param>
        /// <returns>The sheet.</returns>
        public Sheet Wound(float pitch = 0.024f, float slope = 0.3f, float strength = 0.55f)
            => sheet.Light((across, along, _) =>
            {
                float place = Mathf.PosMod((along * sheet.Pace) + (slope * across) + (0.004f * MathF.Sin(across * 60)), pitch) / pitch;
                return strength * ((0.45f * Bell((place - 0.2f) / 0.16f)) - Bell(place / 0.09f) - Bell((place - 1) / 0.14f));
            });

        /// <summary>Paints a mark of two chevrons, one above the other, that point to the end of the body the head is at.</summary>
        /// <param name="paint">The paint.</param>
        /// <param name="anchor">Where around the surface distances across are counted from.</param>
        /// <param name="middle">Its middle: how far across and where along.</param>
        /// <param name="size">How wide it is, in meters.</param>
        /// <param name="isTurned">Whether places along the surface run downward.</param>
        /// <returns>The sheet.</returns>
        public Sheet Chevrons(Paint paint, float anchor, Vector2 middle, float size, bool isTurned = false)
        {
            float up = size / sheet.Pace * (isTurned ? -1 : 1);

            foreach (float place in new[] { -0.3f, 0.26f })
            {
                sheet.Line(paint, anchor, size * 0.21f, [middle + new Vector2(size * -0.5f, up * (place - 0.17f)), middle + new Vector2(0, up * (place + 0.21f)), middle + new Vector2(size * 0.5f, up * (place - 0.17f))], false);
            }

            return sheet;
        }

        /// <summary>Lays the shadow of something above onto the sheet, darkest where it starts.</summary>
        /// <param name="from">Where along the surface it starts.</param>
        /// <param name="to">Where it has faded.</param>
        /// <param name="amount">How dark it is.</param>
        /// <returns>The sheet.</returns>
        public Sheet Shadow(float from, float to, float amount = 0.6f)
            => sheet.Light((_, along, _) => -amount * MathF.Pow(1 - Math.Clamp((along - from) / (to - from), 0, 1), 1.6f), 0, null, (MathF.Min(from, to), MathF.Max(from, to)));
    }

    private static float Bell(float distance)
        => MathF.Exp(-distance * distance);
}
