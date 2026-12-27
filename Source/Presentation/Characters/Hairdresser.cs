namespace Markwardt.LingeringSky;

/// <summary>
/// Builds hair, and what is worn on the head, out of a few kinds of shapes: a cap that lies on the skull, broad locks that are combed
/// from a parting and run out into points, tufts that stand off the head in layers, tails that swing, and shapes turned around the head
/// for hats and helmets. All locks are painted from a few sheets of strands, which run together toward the point as the lock narrows.
/// Places on the head are given the way <see cref="Physique.Skull" /> takes them: a share of the way around it, which starts in front
/// and goes on to the left, and a height between the chin at zero and the crown at one.
/// </summary>
/// <param name="fit">What the body is built with.</param>
internal sealed class Hairdresser(Fitting fit)
{
    private readonly Profile usualLine = new((0, 0.8f), (0.06f, 0.8f), (0.115f, 0.765f), (0.16f, 0.655f), (0.2f, 0.52f), (0.228f, 0.43f), (0.243f, 0.46f), (0.26f, 0.565f), (0.3f, 0.575f), (0.322f, 0.48f), (0.345f, 0.33f), (0.38f, 0.22f), (0.44f, 0.16f), (0.5f, 0.145f));
    private readonly Dictionary<(Paint Paint, int Kind), Sheet> strands = [];
    private readonly Grain grain = new();
    private readonly int kinds = 5;
    private readonly float widest = 0.42f;
    private readonly float deepest = 0.85f;
    private readonly float hangs = 0.36f;
    private readonly int strips = 9;
    private readonly int sectors = 6;
    private readonly Dictionary<(int Sector, bool IsHigh), Func<float, Bind>> stirs = [];
    private readonly float broadest = 0.05f;
    private Func<float, float>? brim;
    private Func<float, float, Bind>? fall;
    private float falling;
    private float room;
    private float covered;
    private int count;

    /// <summary>What the body is built with.</summary>
    public Fitting Fit => fit;

    /// <summary>The middle of the head at the height of the brow, where a hat sits.</summary>
    public Vector3 Brow => new(0, fit.Body.Chin + (0.7f * fit.Body.HeadHeight), fit.Body.Measures.SkullAxis - 0.022f);

    /// <summary>How large the head is, compared with one twenty-six hundredths of a meter tall, for hats that are to fit it.</summary>
    public float Size => fit.Body.HeadHeight / 0.26f;

    /// <summary>Gets a place on the head. Below its widest part hair hangs down instead of following the jaw.</summary>
    /// <param name="turn">Where around the head.</param>
    /// <param name="height">How high on the head, less than zero for below the chin.</param>
    /// <param name="lift">How far off the head.</param>
    /// <param name="hug">How closely it follows the jaw and the neck below the widest part of the head, from zero to one.</param>
    /// <returns>The place.</returns>
    public Vector3 On(float turn, float height, float lift = 0, float hug = 0.3f)
    {
        if (height >= widest)
        {
            return fit.Body.Skull(turn, height, lift);
        }

        float level = fit.Body.Chin + (height * fit.Body.HeadHeight);
        Vector3 hanging = fit.Body.Skull(turn, widest, lift) with { Y = level };
        Vector3 jaw = fit.Body.Skull(turn, MathF.Max(height, 0.2f), lift) with { Y = level };
        Vector3 neck = fit.Body.Neck.At(level, turn, lift);
        Vector3 close = Away(jaw) > Away(neck) ? jaw : neck;

        // Long hair comes away from the neck again to fall over the shoulders.
        return hanging.Lerp(close, hug * Mathf.SmoothStep(widest, 0.08f, height) * Mathf.SmoothStep(-0.75f, -0.1f, height));

        float Away(Vector3 at)
            => new Vector2(at.X, at.Z - fit.NeckAxis).LengthSquared();
    }

    /// <summary>Moves a place that would be in or under what stands around the neck to just outside of it, the more so the lower it is.</summary>
    /// <param name="at">The place.</param>
    /// <returns>The place outside.</returns>
    public Vector3 Clear(Vector3 at)
    {
        if (fit.Ruff is not { } ruff)
        {
            return at;
        }

        Vector2 off = new(at.X, at.Z - fit.NeckAxis);
        float away = off.Length();

        if (away < 0.01f)
        {
            return at;
        }

        float reach = Mathf.Lerp(away, ruff.Reach(MathF.Atan2(off.X, off.Y) / MathF.Tau) + 0.012f, Mathf.SmoothStep(ruff.Top + 0.14f, ruff.Top, at.Y));
        float beyond = away - reach;
        off *= (reach + (0.5f * (beyond + MathF.Sqrt((beyond * beyond) + 0.0001f)))) / away;
        return new Vector3(off.X, at.Y, fit.NeckAxis + off.Y);
    }

    /// <summary>Presses the hair down where a hat or a helmet is to sit on it: whatever is combed from here on lies flat above its edge.</summary>
    /// <param name="edge">How high the lower edge of the hat is at each share of the way from the front of the head to its back.</param>
    /// <param name="space">How far off the skull the hair may stand beneath it.</param>
    /// <param name="cover">How far up from its edge it covers the head, for a band over which the hair is free again.</param>
    public void Press(Profile edge, float space, float cover = 2)
        => Press(turn => edge[Fold(turn)], space, cover);

    /// <inheritdoc cref="Press(Profile, float, float)" />
    /// <param name="edge">Gets how high the lower edge of the hat is at a place around the head, for one that is worn to one side.</param>
    /// <param name="space">How far off the skull the hair may stand beneath it.</param>
    /// <param name="cover">How far up from its edge it covers the head, for a band over which the hair is free again.</param>
    public void Press(Func<float, float> edge, float space, float cover = 2)
    {
        brim = edge;
        room = space;
        covered = cover;
    }

    /// <summary>Lets combed hair that falls below the jaw swing as one mass: whatever is combed from here on down behind the face hangs on it, so that its layers stay together.</summary>
    /// <param name="low">How low it reaches at each share of the way from the front of the head to its back, from the first share that swings on.</param>
    /// <param name="hug">How closely it follows the neck.</param>
    /// <param name="stiffness">How strongly it returns to the way it hangs at rest.</param>
    public void Loosen(Profile low, float hug = 0.5f, float stiffness = 0.5f)
    {
        float from = low.Places.First();
        float lowest = low.Places.Min(place => low[place]);
        int joints = Math.Clamp((int)MathF.Round((hangs - lowest) * fit.Body.HeadHeight / 0.09f), 1, 4);
        float Turn(int strip)
            => Mathf.Lerp(from, 1 - from, strip / (strips - 1f));
        Func<float, float, Bind> bind = fit.Sculpt.Drape([.. Enumerable.Range(0, strips).Select(strip =>
        {
            float turn = Turn(strip);
            return new SpringChain(BodyBone.Head, [.. Enumerable.Range(0, joints + 1).Select(joint => Clear(On(turn, Mathf.Lerp(hangs, low[Fold(turn)], (float)joint / joints), 0.02f, hug)))], stiffness, 0.26f, 0.5f)
            {
                Air = 0.36f,
                Loose = (0.7f, 0.42f),
                Outward = new Vector3(MathF.Sin(turn * MathF.Tau), 0, MathF.Cos(turn * MathF.Tau)),
                Give = 0.008f,
                Minds = [fit.Body.Shoulders, .. fit.Body.Back],
                Room = 0.015f
            };
        })]);
        falling = from;
        fall = (turn, height) => Bind.To(BodyBone.Head).Mix(bind((Mathf.PosMod(turn, 1) - from) / (1 - (2 * from)) * (strips - 1), (hangs - height) / (hangs - low[Fold(turn)])), Mathf.SmoothStep(hangs + 0.02f, hangs - 0.1f, height));
    }

    /// <summary>Lays the hair next to the scalp, from the hairline to the crown.</summary>
    /// <param name="thickness">How far it stands off the skull on top of the head.</param>
    /// <param name="hairline">How high its lower edge is at each share of the way from the front to the back, or null for the usual hairline.</param>
    /// <param name="tone">How much light it is given: the hair underneath lies in the shade of the locks above.</param>
    /// <returns>Its sheet.</returns>
    public Sheet Scalp(float thickness = 0.012f, Profile? hairline = null, float tone = -0.3f)
    {
        Profile line = hairline ?? usualLine;
        float Height(float along, float turn)
            => Mathf.Lerp(line[Fold(turn)], 1, MathF.Pow(along, 0.92f));
        Limb cap = new((along, turn, ease) => fit.Body.Skull(turn, Height(along, turn), Sunk(along) + (thickness * along) + ease), (_, _) => Bind.To(BodyBone.Head));
        Sheet sheet = fit.Sculpt.Wrap(new Shell(cap, 0, 0.995f, 14, 80, fit.Hair) { IsClosedAtEnd = true, Fineness = 0.7f });

        Rootline(line, tone);
        return sheet.Light((_, along, turn) => tone + (0.3f * grain.At(turn * 150, along * 3)) + (0.22f * grain.At(turn * 330, along * 4)));
    }

    /// <summary>
    /// Covers the scalp from the hairline to the crown with a mat of low broad locks, each over the roots of the next, so that no bare
    /// skull shows between whatever stands off the head. Above the edge of a hat there is none.
    /// </summary>
    /// <param name="heading">Gets where the locks point at a share of the way from the front of the head to its back and at a height: zero for down, a quarter for toward the back and a half for up.</param>
    /// <param name="length">How long they are, in meters.</param>
    /// <param name="width">How wide they are.</param>
    /// <param name="lift">How steeply they stand, from zero for lying on the head to one for straight off it.</param>
    /// <param name="curl">How far their points bend away from the head, compared with their length.</param>
    /// <param name="thick">How thick they are, compared with their width.</param>
    /// <param name="from">At which share of the way from the front to the back they begin, for hair with a fringe that lies over the rest.</param>
    public void Mat(Func<float, float, float> heading, float length = 0.08f, float width = 0.05f, float lift = 0.12f, float curl = 0.06f, float thick = 0.42f, float from = 0)
    {
        float step = length * 0.5f / fit.Body.HeadHeight;
        int row = 0;

        for (float height = 0.17f; height < 0.97f; height += step * Mathf.Lerp(1, 0.6f, Mathf.SmoothStep(0.7f, 0.95f, height)), row++)
        {
            float girth = MathF.PI * (fit.Body.Skull(0.25f, height).X + (0.5f * fit.Body.Skull(0, height).DistanceTo(fit.Body.Skull(0.5f, height))));
            int locks = Math.Max((int)MathF.Round(girth / (width * 0.72f)), 5);

            for (int index = 0; index < locks; index++)
            {
                float roll = (grain.Roll((++count * 3) + 1) * 2) - 1;
                float turn = Mathf.PosMod((index + (row % 2 * 0.5f) + (0.22f * roll)) / locks, 1);
                float around = Fold(turn);

                if (around < from || height < usualLine[around] + 0.02f || (brim is not null && height > brim(turn)))
                {
                    continue;
                }

                float side = Math.Clamp((0.5f - turn) / 0.12f, -1, 1);
                Tuft(turn, height + (0.012f * roll), (heading(around, height) * side) + (0.03f * roll), lift * (1 + (0.4f * roll)), length * (1 + (0.18f * roll)), width * (1 - (0.12f * roll)), curl, thick, -0.12f, true);
            }
        }
    }

    /// <summary>Draws the hair from the hairline smoothly over the head to a knot.</summary>
    /// <param name="outline">Where it starts, in order around the part of the head it covers: how far around the head and how high.</param>
    /// <param name="knot">Where it is tied: how far around the head and how high.</param>
    /// <param name="thickness">How far it stands off the skull on the way.</param>
    /// <param name="gather">How far off the skull it is where it is tied.</param>
    /// <param name="locks">How many broad locks it is made of.</param>
    /// <returns>Its sheet, on which places along run from zero at the hairline to one at the knot.</returns>
    public Sheet Draw(IReadOnlyList<(float Turn, float Height)> outline, (float Turn, float Height) knot, float thickness = 0.02f, float gather = 0.02f, int locks = 15)
    {
        Vector3[] edge = [.. outline.Select(place => Globe(place.Turn, place.Height))];
        Vector3 tied = Globe(knot.Turn, knot.Height);
        Limb drawn = new(
            (along, turn, ease) =>
            {
                float place = Mathf.PosMod(turn, 1) * edge.Length;
                int from = (int)place % edge.Length;
                Vector3 start = edge[from].Slerp(edge[(from + 1) % edge.Length], place - MathF.Floor(place));
                (float around, float height) = Place(start.Slerp(tied, along));
                float ridge = 0.0032f * MathF.Cos(turn * locks * MathF.Tau) * MathF.Sin(MathF.PI * MathF.Min(along * 1.2f, 1));
                float off = Mathf.Lerp(thickness * MathF.Pow(MathF.Sin(MathF.PI * 0.5f * MathF.Min(along / 0.45f, 1)), 0.8f), gather, Mathf.SmoothStep(0.5f, 1, along));
                return fit.Body.Skull(around, height, Sunk(along) + off + ridge + ease);
            },
            (_, _) => Bind.To(BodyBone.Head));
        Sheet sheet = fit.Sculpt.Wrap(new Shell(drawn, 0, 0.97f, 14, locks * 5, fit.Hair) { Fineness = 0.9f });
        return sheet.Light((_, along, turn) =>
            (0.16f * MathF.Cos(turn * locks * MathF.Tau)) - (0.42f * MathF.Pow(MathF.Max(-MathF.Cos(turn * locks * MathF.Tau), 0), 8)) + (0.16f * grain.At(turn * 150, along * 1.5f)) + (0.1f * grain.At(turn * 380, along * 2))
            + (0.24f * Bell((along - 0.42f) / 0.16f)) - (0.45f * Mathf.SmoothStep(0.72f, 1, along)) - (0.2f * Mathf.SmoothStep(0.12f, 0, along)));
    }

    /// <summary>Gets the hairline as the outline of drawn hair: all of it, or that of one side together with a parting over the middle of the head.</summary>
    /// <param name="side">One for the left side, minus one for the right, or zero for all of it.</param>
    /// <returns>How far around the head and how high each place of it is.</returns>
    public IReadOnlyList<(float Turn, float Height)> Hairline(int side = 0)
        => side == 0
            ? [.. Enumerable.Range(0, 48).Select(step => (step / 48f, usualLine[Fold(step / 48f)]))]
            : [.. Enumerable.Range(0, 25).Select(step => (side * step / 48f, usualLine[step / 48f])), .. new[] { 0.3f, 0.5f, 0.7f, 0.86f, 0.96f }.Select(height => (side * 0.499f, height)), .. new[] { 0.985f, 0.94f, 0.87f }.Select(height => (side * 0.001f, height))];

    /// <summary>Combs the hair down from a parting in broad locks side by side, which lie on the head as one smooth mass and run out into points.</summary>
    /// <param name="parting">Where the hair parts, from in front to behind: how far around the head and how high each end of the parting is.</param>
    /// <param name="thickness">How far the hair stands off the skull.</param>
    /// <param name="tresses">The locks in order around the head.</param>
    /// <param name="isAround">Whether they lie all the way around the head.</param>
    /// <param name="hug">How closely they follow the jaw and the neck, from zero to one.</param>
    /// <param name="wave">How far they wave in and out on their way.</param>
    /// <param name="flare">How far the ends of long hair stand off the back.</param>
    /// <param name="tone">How much light it is given, less than zero for hair that lies beneath other hair.</param>
    public void Comb(((float Turn, float Height) Front, (float Turn, float Height) Back) parting, float thickness, IReadOnlyList<Tress> tresses, bool isAround = false, float hug = 0.3f, float wave = 0, float flare = 0, float tone = 0)
    {
        Vector3 front = Globe(parting.Front.Turn, parting.Front.Height);
        Vector3 back = Globe(parting.Back.Turn, parting.Back.Height);
        float hem = tresses.Min(tress => tress.Low);
        float[] roots = [.. tresses.Select(tress => tress.Turn - tress.Lean)];

        // Every lock starts at the part of the parting that lies on its side of the head.
        Vector3 Origin(float turn)
            => front.Slerp(back, 0.5f - (0.5f * MathF.Cos((turn - parting.Front.Turn) * MathF.Tau)));

        for (int index = 0; index < tresses.Count; index++)
        {
            Tress tress = tresses[index];
            float root = roots[index];
            float before = index > 0 ? roots[index - 1] : isAround ? roots[^1] - 1 : (root * 2) - roots[1];
            float after = index + 1 < roots.Length ? roots[index + 1] : isAround ? roots[0] + 1 : (root * 2) - roots[^2];
            (float left, float right) = (MathF.Max((before - root) * 0.6f, -broadest), MathF.Min((after - root) * 0.6f, broadest));
            float bends = MathF.Max(tress.Low, 0.5f);
            float over = Origin(root).AngleTo(Globe(tress.Turn, bends)) * 0.115f * Size;
            float length = over + ((bends - tress.Low) * fit.Body.HeadHeight);
            float lift = tress.Lift + (index % 2 == 0 ? 0.004f : 0);
            float bout = grain.Roll((index * 5) + 11) * 0.4f;
            float swell = wave * Mathf.SmoothStep(0.08f, 0.26f, length);

            (float Turn, float Height) Way(float along, float aside, float narrow)
            {
                float way = along * length;
                float turn = root + (tress.Lean * MathF.Pow(along, 1.3f)) + (aside * narrow) + (1.5f * swell * MathF.Sin(((along * 2.6f) + bout) * MathF.Tau) * Mathf.SmoothStep(0.25f, 0.6f, along));
                return way < over ? Place(Origin(root + aside).Slerp(Globe(turn, bends), way / over)) : (turn, bends - ((way - over) / fit.Body.HeadHeight));
            }

            float splits = Enumerable.Range(0, 33).Select(step => step / 32f).FirstOrDefault(along => Way(along, 0, 1).Height <= tress.Split, 0.5f);
            Func<float, float, Bind>? falls = Fold(tress.Turn) > falling - 0.03f && tress.Low < hangs - 0.06f ? fall : null;
            Func<float, Bind>? stir = falls is null ? Stir(tress.Turn, tress.Low, length) : null;
            float Narrow(float along)
                => 1 - MathF.Pow(Math.Clamp((along - splits) / (1 - splits), 0, 1), 1.12f);
            Leaf(
                (along, across, isUpper, ease) =>
                {
                    float narrow = Narrow(along);
                    (float turn, float height) = Way(along, MathF.Abs(across) * (across < 0 ? left : right), narrow);
                    float under = Pressed(turn, height);
                    float round = MathF.Pow(narrow, 0.6f) * (1 - MathF.Pow(MathF.Abs(across), 2.2f)) * (1 - (0.7f * under));

                    // It is fullest on top of the head, lies close to the temples and thins out toward its points, or it would sit on the head like a helmet.
                    float full = (0.78f + (0.22f * Mathf.SmoothStep(0, 0.12f, along))) * Mathf.Lerp(0.6f, 1, Mathf.SmoothStep(0.45f, 0.9f, height)) * (0.55f + (0.45f * narrow));
                    float off = (thickness * full) + (lift * Mathf.SmoothStep(0, 0.4f, along)) + (tress.Flick * (1 - narrow) * (1 - narrow)) + (swell * MathF.Sin(((along * 2.6f) - 0.6f + bout) * MathF.Tau) * Mathf.SmoothStep(0.25f, 0.5f, along));
                    off = Mathf.Lerp(off, MathF.Min(off, room - 0.004f), under);
                    Vector3 at = On(turn, height, off, hug);
                    Vector3 outward = height >= widest ? fit.Body.SkullFacing(turn, height) : fit.Body.SkullFacing(turn, widest);
                    float sinks = Math.Clamp((widest - height) / MathF.Max(widest - hem, 0.01f), 0, 1);
                    at += Vector3.Forward * flare * MathF.Pow(sinks, 1.6f) * Mathf.SmoothStep(0.1f, -0.4f, MathF.Cos(turn * MathF.Tau));
                    return Clear(at) + (outward * (isUpper ? (0.008f * round) + ease : (-0.005f * round) - ease));
                },
                (along, across) =>
                {
                    (float turn, float height) = Way(along, MathF.Abs(across) * (across < 0 ? left : right), Narrow(along));
                    return stir?.Invoke(along) ?? falls!(turn, height);
                },
                Math.Clamp((int)MathF.Round(length / 0.015f), 10, 26),
                6,
                fit.Hair,
                kinds + (++count % kinds),
                along => (0.2f * Bell((Way(along, 0, 1).Height - 0.8f) / 0.1f)) + (0.1f * grain.Roll(count * 7)) - 0.05f + tone,
                false);
        }
    }

    /// <summary>Cuts a stretch of combed hair into locks of about the same size, each a little different from the next.</summary>
    /// <param name="from">Where around the head the first one ends.</param>
    /// <param name="to">Where the last one ends.</param>
    /// <param name="locks">How many there are.</param>
    /// <param name="low">How high their points are at each share of the way from the front of the head to its back.</param>
    /// <param name="depth">How far up the gaps between them reach.</param>
    /// <param name="chance">How different they are from each other.</param>
    /// <param name="flick">How far their points bend away from the head.</param>
    /// <returns>The locks.</returns>
    public IReadOnlyList<Tress> Cut(float from, float to, int locks, Profile low, float depth, float chance = 1, float flick = 0)
        => [.. Enumerable.Range(0, locks).Select(index =>
        {
            float turn = locks == 1 ? (from + to) * 0.5f : Mathf.Lerp(from, to, (float)index / (locks - 1));
            float roll = ((grain.Roll(++count * 3) * 2) - 1) * chance;
            float other = ((grain.Roll((count * 3) + 1) * 2) - 1) * chance;
            float point = low[Fold(turn)] + (roll * depth * 0.4f);
            return new Tress(turn + (other * 0.2f * (to - from) / locks), point, point + (depth * (1 + (other * 0.35f))), 0, 0.003f * roll, flick * (1 + (0.4f * other)));
        })];

    /// <summary>Lays a shell over the head that stands off it all the way down: the crown of a cap, a bandana, a helmet.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="thickness">How far it stands off the skull.</param>
    /// <param name="edge">How high its lower edge is at each share of the way from the front to the back.</param>
    /// <param name="wall">How thick its wall is.</param>
    /// <param name="rise">How much further it stands off on top of the head.</param>
    /// <returns>Its sheet, on which places along run from zero at its edge to one at the crown.</returns>
    public Sheet Cover(Paint paint, float thickness, Profile edge, float wall = 0.01f, float rise = 0)
    {
        Limb cover = new((along, turn, ease) => fit.Body.Skull(turn, Mathf.Lerp(edge[Fold(turn)], 1, MathF.Pow(along, 0.92f)), thickness + (rise * MathF.Pow(along, 1.5f)) + ease), (_, _) => Bind.To(BodyBone.Head));
        return fit.Sculpt.Wrap(new Shell(cover, 0, 0.9999f, 16, 56, paint) { Thickness = wall, Lining = paint.Lit(-0.7f) }).Light((_, along, _) => (0.14f * Bell((along - 0.6f) / 0.25f)) - (0.35f * Bell(along / 0.05f)));
    }

    /// <summary>Straps a band around the head that lies on it all the way: the strap of a pair of goggles, a ring of gold.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="way">How high its middle is at each share of the way from the front to the back.</param>
    /// <param name="width">How wide it is, in meters.</param>
    /// <param name="thickness">How far it stands off the skull.</param>
    /// <param name="wall">How thick it is.</param>
    /// <param name="from">Where around the head it starts, for a piece of one.</param>
    /// <param name="to">Where around the head it ends, for a piece of one.</param>
    /// <returns>Its sheet, on which places along run from zero at its lower edge to one at its upper one.</returns>
    public Sheet Band(Paint paint, Profile way, float width, float thickness, float wall, float? from = null, float? to = null)
    {
        Limb band = new((along, turn, ease) => fit.Body.Skull(turn, way[Fold(turn)] + ((along - 0.5f) * width / fit.Body.HeadHeight), thickness + (0.35f * wall * MathF.Sin(MathF.PI * Math.Clamp(along, 0, 1))) + ease), (_, _) => Bind.To(BodyBone.Head));
        return fit.Sculpt.Wrap(new Shell(band, 0, 1, 4, from is null ? 64 : 8, paint) { Thickness = wall, Span = from is { } first && to is { } last ? _ => (first, last) : null }).Light((_, along, _) => (0.2f * Bell((along - 0.6f) / 0.2f)) - (0.35f * Bell(along / 0.12f)) - (0.2f * Bell((1 - along) / 0.1f)));
    }

    /// <summary>Sets one of the glasses of a pair of goggles onto the head: a cup whose foot follows the head all around, with a rim and a glass at its end.</summary>
    /// <param name="turn">Where around the head its middle is.</param>
    /// <param name="height">How high on the head its middle is.</param>
    /// <param name="radius">Its radius.</param>
    /// <param name="rise">How far off the skull its rim is.</param>
    /// <param name="cup">The paint of the cup.</param>
    /// <param name="frame">The paint of the rim.</param>
    /// <param name="glass">The paint of the glass.</param>
    public void Glass(float turn, float height, float radius, float rise, Paint cup, Paint frame, Paint glass)
    {
        Vector3 facing = fit.Body.SkullFacing(turn, height);
        Vector3 middle = fit.Body.Skull(turn, height, rise);
        Basis basis = Basis.LookingAt(-facing, Vector3.Up);
        float around = 0.02f / fit.Body.Skull(turn - 0.01f, height).DistanceTo(fit.Body.Skull(turn + 0.01f, height));
        float upward = 0.02f / fit.Body.Skull(turn, height - 0.01f).DistanceTo(fit.Body.Skull(turn, height + 0.01f));
        Limb wall = new(
            (along, share, ease) =>
            {
                (float across, float up) = MathF.SinCos(share * MathF.Tau);
                float reach = radius + (0.004f * (1 - along)) + ease;
                Vector3 foot = fit.Body.Skull(turn + (across * reach * around), height + (up * reach * upward));
                return foot.Lerp(middle + (basis * new Vector3(across * reach, up * reach, 0)), along);
            },
            (_, _) => Bind.To(BodyBone.Head));
        fit.Sculpt.Wrap(new Shell(wall, 0, 1, 4, 24, cup)).Light((_, along, _) => 0.2f - (0.6f * Mathf.SmoothStep(0.5f, 0, along)));
        Rim(frame, middle, facing, radius + 0.003f, radius - 0.007f);
        Lens(glass, middle + (facing * 0.001f), facing, radius - 0.005f);
    }

    /// <summary>Lays a brim around a hat that is not the same all around: what is worn long over the neck can be turned up over the face.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="lining">The paint of its underside.</param>
    /// <param name="edge">How high the hat ends at each share of the way from the front to the back.</param>
    /// <param name="off">How far off the skull it starts.</param>
    /// <param name="reach">How far out it reaches at each share of the way from the front to the back.</param>
    /// <param name="drop">How far down it falls on the way, less than zero where it is turned up.</param>
    /// <param name="span">How far around the head to either side of the front it reaches, for a visor, or null for all the way around.</param>
    /// <returns>Its sheet, on which places along run from zero at the hat to one at its rim.</returns>
    public Sheet Brim(Paint paint, Paint lining, Profile edge, float off, Profile reach, Profile drop, float? span = null)
    {
        return Brim(paint, lining, turn => fit.Body.Skull(turn, edge[Fold(turn)], off), reach, drop, span);
    }

    /// <summary>Lays a visor under the front of a hat that is turned around the head.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="lining">The paint of its underside.</param>
    /// <param name="middle">Where the axis of the hat stands.</param>
    /// <param name="tilt">How far the hat leans back, in radians.</param>
    /// <param name="ring">The ring of the hat it hangs on: how high above the middle it is, how wide and how deep.</param>
    /// <param name="reach">How far out it reaches at each share of the way from the front to the back.</param>
    /// <param name="drop">How far down it falls on the way.</param>
    /// <param name="span">How far around the head to either side of the front it reaches.</param>
    /// <returns>Its sheet, on which places along run from zero at the hat to one at its rim.</returns>
    public Sheet Visor(Paint paint, Paint lining, Vector3 middle, float tilt, (float Height, float Wide, float Deep) ring, Profile reach, Profile drop, float span)
    {
        Basis lean = new(Vector3.Right, -tilt);
        return Brim(paint, lining, turn => middle + (lean * (Size * new Vector3(MathF.Sin(turn * MathF.Tau) * ring.Wide, ring.Height, MathF.Cos(turn * MathF.Tau) * ring.Deep))), reach, drop, span);
    }

    private Sheet Brim(Paint paint, Paint lining, Func<float, Vector3> hat, Profile reach, Profile drop, float? span)
    {
        Limb brim = new(
            (along, turn, ease) =>
            {
                float fold = Fold(turn);
                Vector3 root = hat(turn);
                Vector3 outward = new Vector3(MathF.Sin(turn * MathF.Tau), 0, MathF.Cos(turn * MathF.Tau)).Normalized();
                return Clear(root - (outward * 0.004f) + (outward * reach[fold] * along) + (Vector3.Down * ((drop[fold] * MathF.Pow(along, 1.5f)) - ease)));
            },
            (_, _) => Bind.To(BodyBone.Head));
        return fit.Sculpt.Wrap(new Shell(brim, 0, 1, 6, 44, paint) { Thickness = 0.007f, Lining = lining, Span = span is { } half ? _ => (-half, half) : null }).Light((_, along, _) => (0.18f * Bell((along - 0.7f) / 0.25f)) - (0.5f * Mathf.SmoothStep(0.2f, 0, along)));
    }

    /// <summary>Draws a hood over the head: a loose shell that leaves the face free, comes to a soft point behind and falls down to the shoulders outside of what stands around the neck.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="lining">The paint of its inside.</param>
    /// <param name="edge">How high its edge is at each share of the way from the front to the back, less than zero for below the chin.</param>
    /// <param name="thickness">How far it stands off the head.</param>
    /// <param name="point">How far it is drawn out behind.</param>
    /// <returns>Its sheet, on which places along run from zero at its edge to one at the crown.</returns>
    public Sheet Cowl(Paint paint, Paint lining, Profile edge, float thickness, float point)
    {
        Limb cowl = new(
            (along, turn, ease) =>
            {
                float fold = Fold(turn);
                float height = Mathf.Lerp(edge[fold], 1, MathF.Pow(along, 0.92f));
                float behind = Mathf.SmoothStep(0.2f, 0.5f, fold);

                // Its edge stands out ahead of the face, so that it casts a shadow on it.
                float ahead = 0.022f * Mathf.SmoothStep(0.2f, 0, along) * Mathf.SmoothStep(0.24f, 0.12f, fold);
                float tip = point * behind * Bell((height - 0.78f) / 0.24f);
                Vector3 at = On(turn, height, thickness + (0.01f * MathF.Pow(MathF.Max(along, 0), 2)) + ease, 0.12f);
                return Clear(at + (Vector3.Back * (ahead - tip)) + (Vector3.Up * 0.4f * tip));
            },
            (along, turn) =>
            {
                float height = Mathf.Lerp(edge[Fold(turn)], 1, MathF.Pow(MathF.Max(along, 0), 0.92f));
                return Bind.To(BodyBone.Head).Mix(Bind.To(BodyBone.Neck), 0.7f * Mathf.SmoothStep(0.05f, -0.25f, height));
            });
        return fit.Sculpt.Wrap(new Shell(cowl, 0, 0.9999f, 22, 52, paint) { Thickness = 0.009f, Lining = lining }).Light((_, along, _) => (0.12f * Bell((along - 0.6f) / 0.25f)) - (0.25f * Mathf.SmoothStep(0.2f, 0, along)));
    }

    /// <summary>Grows a lock through places on and around the head.</summary>
    /// <param name="width">How wide it is.</param>
    /// <param name="way">The places it runs through from its root to its point: how far around the head, how high and how far off it.</param>
    public void Lock(float width, params (float Turn, float Height, float Lift)[] way)
        => Lock(width, 0.3f, way);

    /// <inheritdoc cref="Lock(float, ValueTuple{float, float, float}[])" />
    /// <param name="width">How wide it is.</param>
    /// <param name="thick">How thick it is, compared with its width.</param>
    /// <param name="way">The places it runs through from its root to its point: how far around the head, how high and how far off it.</param>
    public void Lock(float width, float thick, params (float Turn, float Height, float Lift)[] way)
    {
        Vector3[] places = Tuck([.. way.Select(place => On(place.Turn, place.Height, Mathf.Lerp(place.Lift, MathF.Min(place.Lift, MathF.Max(room - 0.007f, 0.002f)), Pressed(place.Turn, place.Height))))]);
        Vector3 facing = fit.Body.SkullFacing(way[0].Turn, MathF.Max(way[0].Height, 0.2f));
        Strand(places, width, thick, facing, way[^1].Height < 0.3f && !IsTucked(places[^1]) ? Dangling(places) : null);
    }

    /// <summary>Lets a row of broad tufts stand off the head, each a little different from the next. Rows are laid from the bottom up, each over the roots of the one below.</summary>
    /// <param name="from">Where around the head the row starts.</param>
    /// <param name="to">Where around the head the row ends.</param>
    /// <param name="tufts">How many tufts it has.</param>
    /// <param name="height">How high on the head they are rooted.</param>
    /// <param name="heading">Where they point, as a share of a whole turn on the head: zero for down, a quarter for toward the back and a half for up.</param>
    /// <param name="lift">How steeply they stand, from zero for lying on the head to one for straight off it.</param>
    /// <param name="length">How long they are, in meters.</param>
    /// <param name="width">How wide they are.</param>
    /// <param name="curl">How far their points bend away from the head, compared with their length.</param>
    /// <param name="chance">How different they are from each other.</param>
    public void Tufts(float from, float to, int tufts, float height, float heading, float lift, float length, float width, float curl = 0.1f, float chance = 1)
    {
        for (int index = 0; index < tufts; index++)
        {
            float turn = tufts == 1 ? (from + to) * 0.5f : Mathf.Lerp(from, to, (float)index / (tufts - 1));
            float roll = ((grain.Roll(++count * 3) * 2) - 1) * chance;
            float other = ((grain.Roll((count * 3) + 1) * 2) - 1) * chance;
            float around = Mathf.PosMod(turn, 1);
            float side = Math.Clamp((0.5f - around) / 0.12f, -1, 1);
            Tuft(turn + (other * 0.008f), height + (roll * 0.02f), (heading * side) + (other * 0.035f), lift * (1 + (roll * 0.22f)), length * (1 + (other * 0.16f)), width * (1 + (roll * 0.12f)), curl);
        }
    }

    /// <summary>Lets a broad tuft stand off the head: widest near its root, from where it runs with a slight bend to a sharp point.</summary>
    /// <param name="turn">Where around the head its root is.</param>
    /// <param name="height">How high on the head its root is.</param>
    /// <param name="heading">Where it points, as a share of a whole turn on the head: zero for down, a quarter for on around the head to the left and a half for up.</param>
    /// <param name="lift">How steeply it stands, from zero for lying on the head to one for straight off it.</param>
    /// <param name="length">How long it is, in meters.</param>
    /// <param name="width">How wide it is.</param>
    /// <param name="curl">How far its point bends away from the head, compared with its length.</param>
    /// <param name="thick">How thick it is, compared with its width.</param>
    /// <param name="tone">How much light it is given, less than zero for one that lies beneath others.</param>
    /// <param name="isStill">Whether it stays where it is, for one that covers the scalp.</param>
    public void Tuft(float turn, float height, float heading, float lift, float length, float width, float curl = 0.1f, float thick = 0.6f, float tone = 0, bool isStill = false)
    {
        float place = Math.Clamp(height, 0.02f, 0.98f);
        Vector3 facing = fit.Body.SkullFacing(turn, place);
        Vector3 around = (fit.Body.Skull(turn + 0.01f, place) - fit.Body.Skull(turn - 0.01f, place)).Normalized();
        Vector3 along = (around.Cross(facing) * MathF.Cos(heading * MathF.Tau)) + (around * MathF.Sin(heading * MathF.Tau));
        (float rise, float reach) = MathF.SinCos(lift * MathF.PI * 0.5f);
        Vector3 way = (along * reach) + (facing * rise);
        Vector3 above = (facing * reach) - (along * rise);
        Vector3 aside = way.Cross(above) * length * 0.16f * ((grain.Roll((++count * 3) + 5) * 2) - 1);
        Vector3 foot = fit.Body.Skull(turn, place, 0.004f) - (way * length * 0.1f);
        Strand(Tuck([foot, foot + (way * length * 0.52f) - (above * curl * length * 0.12f) + aside, foot + (way * length) + (above * curl * length) - (aside * 0.7f)]), width, thick, above, isStill ? _ => Bind.To(BodyBone.Head) : null, null, 0.12f, false, tone);
    }

    /// <summary>Lays a thick curl on the head, which rises from its root and rolls under at its end.</summary>
    /// <param name="turn">Where around the head its root is.</param>
    /// <param name="height">How high on the head its root is.</param>
    /// <param name="heading">Where it rolls to, as a share of a whole turn on the head: zero for down, a quarter for on around the head to the left and a half for up.</param>
    /// <param name="size">How large it is, in meters.</param>
    public void Curl(float turn, float height, float heading, float size)
    {
        Vector3 facing = fit.Body.SkullFacing(turn, height);
        Vector3 around = (fit.Body.Skull(turn + 0.01f, height) - fit.Body.Skull(turn - 0.01f, height)).Normalized();
        Vector3 along = (around.Cross(facing) * MathF.Cos(heading * MathF.Tau)) + (around * MathF.Sin(heading * MathF.Tau));
        Vector3 foot = fit.Body.Skull(turn, height, 0.002f);
        (float Along, float Off)[] roll = [(-0.1f, 0), (0.22f, 0.42f), (0.72f, 0.6f), (1.12f, 0.36f), (1.1f, 0.02f), (0.8f, -0.02f)];
        Strand([.. roll.Select(place => foot + (((along * place.Along) + (facing * place.Off)) * size))], size * 1.05f, 0.34f, facing, belly: 0.62f, isRound: true);
    }

    /// <summary>Lets a tuft stand off the head to a place in the air.</summary>
    /// <param name="turn">Where around the head its root is.</param>
    /// <param name="height">How high on the head its root is.</param>
    /// <param name="reach">Where its point is, seen from its root.</param>
    /// <param name="width">How wide it is.</param>
    /// <param name="bow">How far and which way its middle bows out.</param>
    /// <param name="thick">How thick it is, compared with its width.</param>
    /// <param name="paint">Its paint, or null for the hair's.</param>
    public void Spike(float turn, float height, Vector3 reach, float width, Vector3 bow = default, float thick = 0.5f, Paint? paint = null)
    {
        Vector3 facing = fit.Body.SkullFacing(turn, height);
        Vector3 foot = fit.Body.Skull(turn, height, 0.002f) - (facing * 0.012f);
        Vector3 way = reach.Normalized();
        Vector3 ridge = (Vector3.Up + (facing * 0.6f)) - (way * way.Dot(Vector3.Up + (facing * 0.6f)));
        Strand([foot, foot + (reach * 0.5f) + bow, foot + reach], width, thick, ridge.LengthSquared() < 0.02f ? Vector3.Back : ridge.Normalized(), null, paint, 0.12f);
    }

    /// <summary>Grows a strand through places in the air: a tail of hair, a plume, a loose lock.</summary>
    /// <param name="way">The places it runs through, from its root to its point.</param>
    /// <param name="width">How wide it is at its widest.</param>
    /// <param name="thick">How thick it is, compared with its width.</param>
    /// <param name="facing">Which way its flat side faces.</param>
    /// <param name="bind">Gets the bones it follows along its length, or null for the head, over which its point gives a little.</param>
    /// <param name="paint">Its paint, or null for the hair's.</param>
    /// <param name="belly">Where along it it is widest and starts to narrow toward its point.</param>
    /// <param name="isRound">Whether its root is closed, for one that does not grow out of the head.</param>
    /// <param name="shade">How much light it is given, less than zero for one that lies beneath others.</param>
    public void Strand(IReadOnlyList<Vector3> way, float width, float thick, Vector3 facing, Func<float, Bind>? bind = null, Paint? paint = null, float belly = 0.34f, bool isRound = false, float shade = 0)
    {
        float length = way.Zip(way.Skip(1), (from, to) => from.DistanceTo(to)).Sum();
        int rings = Math.Clamp((int)MathF.Round(length / 0.016f), isRound ? 8 : 6, 18);
        (Vector3 At, Vector3 Side, Vector3 Up)[] frames = Frames(way, facing, rings * 2);
        float tone = (grain.Roll((++count * 3) + 2) * 0.22f) - 0.13f + shade;
        Func<float, Bind> follow = bind ?? Stir(MathF.Atan2(way[^1].X, way[^1].Z - fit.Body.Measures.SkullAxis) / MathF.Tau, (way[^1].Y - fit.Body.Chin) / fit.Body.HeadHeight, length);

        // The upper side is a roof with a ridge along its middle and the lower one a flat arch, and both meet in a sharp edge. One that grows out of the head begins flat, so that it rises out of the hair around it.
        Leaf(
            (along, across, isUpper, ease) =>
            {
                float place = Math.Clamp(along, 0, 1) * (frames.Length - 1);
                int from = Math.Min((int)place, frames.Length - 2);
                (Vector3 at, Vector3 side, Vector3 up) = (frames[from].At.Lerp(frames[from + 1].At, place - from), frames[from].Side.Lerp(frames[from + 1].Side, place - from).Normalized(), frames[from].Up.Lerp(frames[from + 1].Up, place - from).Normalized());
                float half = 0.5f * width * (0.7f + (0.3f * MathF.Sin(MathF.Min(along / belly, 1) * MathF.PI * 0.5f))) * (1 - MathF.Pow(Math.Clamp((along - (belly * 0.7f)) / (1 - (belly * 0.7f)), 0, 1), 0.92f + (0.68f * belly)));
                half *= isRound ? MathF.Sqrt(Math.Clamp(along / 0.15f, 0, 1)) : 1;
                float rise = isRound ? 1 : 0.35f + (0.65f * Mathf.SmoothStep(0, 0.3f, along));
                float arch = (1 - MathF.Pow(MathF.Abs(across), isUpper ? 1.2f : 1.5f)) * half * thick * rise * (isUpper ? 1.6f : -0.6f);
                return at + (side * across * half) + (up * (arch + (isUpper ? ease : -ease)));
            },
            (along, _) => follow(along),
            rings,
            4,
            paint ?? fit.Hair,
            count % kinds,
            _ => tone,
            true);
    }

    /// <summary>Combs a lock over the head to somewhere in the air: from its root over a place above the head to its point.</summary>
    /// <param name="turn">Where around the head its root is.</param>
    /// <param name="height">How high on the head its root is.</param>
    /// <param name="over">The place it runs over: how far around the head, how high and how far off it.</param>
    /// <param name="end">Where its point is.</param>
    /// <param name="width">How wide it is.</param>
    /// <param name="thick">How thick it is, compared with its width.</param>
    public void Sweep(float turn, float height, (float Turn, float Height, float Lift) over, Vector3 end, float width, float thick = 0.3f)
        => Strand([fit.Body.Skull(turn, height, 0.004f), On(over.Turn, over.Height, over.Lift), end], width, thick, fit.Body.SkullFacing(turn, height), isRound: true);

    /// <summary>Lets a tail of hair hang from a knot: a bundle of locks that swing behind its wearer as one.</summary>
    /// <param name="knot">Where it is tied.</param>
    /// <param name="end">Where its longest lock ends at rest.</param>
    /// <param name="width">How thick the bundle is.</param>
    /// <param name="bow">How far and which way it bows out below the knot.</param>
    /// <param name="locks">How many locks it has.</param>
    /// <param name="stiffness">How strongly it returns to the way it hangs at rest.</param>
    public void Tail(Vector3 knot, Vector3 end, float width, Vector3 bow, int locks = 9, float stiffness = 0.45f)
    {
        Func<float, Bind> swing = Chain(knot, end, stiffness);
        Vector3 way = (end - knot).Normalized();
        Vector3 across = way.Cross(bow.LengthSquared() > 0.0001f ? bow : Vector3.Back).Normalized();
        Vector3 outward = across.Cross(way).Normalized();
        float length = knot.DistanceTo(end);

        for (int index = 0; index < locks; index++)
        {
            float angle = MathF.Tau * index / locks;
            Vector3 aside = (across * MathF.Sin(angle)) + (outward * MathF.Cos(angle));
            float reach = length * (index == 0 ? 1 : 0.66f + (0.34f * grain.Roll((++count * 3) + 1)));
            Vector3[] places = [knot + (aside * width * 0.1f), knot + (way * length * 0.16f) + (bow * 0.8f) + (aside * width * 0.4f), knot + (way * length * 0.5f) + (bow * 0.9f) + (aside * width * 0.44f), knot + (way * reach) + (aside * width * 0.12f)];
            Strand([.. places.Select(Clear)], width * 0.66f, 0.34f, aside, along => swing(along * reach / length), null, 0.5f, true);
        }
    }

    /// <summary>Hangs a chain of bones on the head that swings behind its wearer, for whatever is to follow it.</summary>
    /// <param name="from">Where it hangs.</param>
    /// <param name="to">Where its end is at rest.</param>
    /// <param name="stiffness">How strongly it returns to the way it hangs at rest.</param>
    /// <param name="drag">How much of its swing it loses with every step.</param>
    /// <param name="weight">How strongly it is pulled down.</param>
    /// <param name="way">Where it runs at each share of its length, or null for straight down past whatever stands around the neck.</param>
    /// <returns>Gets the bones a place follows at a share of the length of the chain.</returns>
    public Func<float, Bind> Chain(Vector3 from, Vector3 to, float stiffness = 0.5f, float drag = 0.2f, float weight = 0.3f, Func<float, Vector3>? way = null)
    {
        int joints = Math.Max((int)MathF.Round(from.DistanceTo(to) / 0.12f), 2);
        return Swinging([.. Enumerable.Range(0, joints + 1).Select(joint => way?.Invoke((float)joint / joints) ?? Clear(from.Lerp(to, (float)joint / joints)))], stiffness, drag, weight, 0.015f);
    }

    /// <summary>Hangs a braid on the head that swings behind its wearer.</summary>
    /// <param name="from">Where it starts.</param>
    /// <param name="to">Where it ends at rest.</param>
    /// <param name="width">How thick it is.</param>
    /// <param name="tie">The paint of what ties its end.</param>
    /// <param name="facing">Which way its outer side faces, or null for behind.</param>
    public void Braid(Vector3 from, Vector3 to, float width, Paint tie, Vector3? facing = null)
    {
        // From its knot it leads over the upper edge of what stands around the neck before it falls.
        Vector3 Way(float share)
        {
            Vector3 straight = from.Lerp(to, share);
            Vector3 aside = Clear(straight) - straight;
            return straight + (aside * Mathf.SmoothStep(0, 0.16f, share)) + (Vector3.Up * aside.Length() * 0.8f * MathF.Sin(MathF.PI * Math.Clamp(share / 0.3f, 0, 1)));
        }

        Func<float, Bind> swing = Chain(from, to, 0.6f, way: Way);
        float length = from.DistanceTo(to);
        int knots = Math.Max((int)MathF.Round(length / (width * 0.42f)), 5);
        Vector3 way = (to - from).Normalized();
        Vector3 across = way.Cross(facing ?? Vector3.Forward).Normalized();
        Vector3 end = Clear(to);

        // Covers where the hair runs together.
        Ball(from, new Vector3(0.3f, 0.26f, 0.22f) * width);

        for (int knot = 0; knot < knots; knot++)
        {
            float share = (float)knot / knots;
            float size = width * Mathf.Lerp(1, 0.7f, share);
            int side = knot % 2 == 0 ? 1 : -1;
            Vector3 at = Way(share);
            Vector3 next = Way(share + (width * 0.95f / length));
            Vector3 outward = across.Cross(next - at).Normalized() * width / 0.08f;
            Strand([at + (across * side * size * 0.46f) - (outward * 0.01f), at.Lerp(next, 0.45f) + (across * side * size * 0.24f) + (outward * 0.016f), next + (across * -side * size * 0.2f) + (outward * 0.004f)], size * 0.8f, 0.75f, outward.Normalized(), _ => swing(share), isRound: true);
        }

        Ball(end, new Vector3(0.34f, 0.24f, 0.34f) * width, tie, swing(1));

        foreach (float side in new[] { -0.3f, 0, 0.3f })
        {
            Strand([end, end + (way * width * 0.8f) + (across * side * width), end + (way * width * (1.8f - MathF.Abs(side))) + (across * side * width * 1.4f)], width * 0.5f, 0.5f, Vector3.Forward, _ => swing(1));
        }
    }

    /// <summary>Sets a ball onto the head: a bun, a bobble, a jewel.</summary>
    /// <param name="center">Its middle.</param>
    /// <param name="radii">Its radius along each axis.</param>
    /// <param name="paint">Its paint, or null for the hair's.</param>
    /// <param name="bind">The bones it follows, or null for the head alone.</param>
    /// <returns>Its sheet, on which places along run from zero at the bottom to one on top.</returns>
    public Sheet Ball(Vector3 center, Vector3 radii, Paint? paint = null, Bind? bind = null)
    {
        Sheet sheet = fit.Sculpt.Ball(paint ?? fit.Hair, bind ?? Bind.To(BodyBone.Head), center, radii);
        return paint is null ? sheet.Light((_, along, turn) => -0.12f + (0.3f * grain.At((turn * 26) + (along * 5), along * 3)) + (0.2f * Bell((along - 0.7f) / 0.15f))) : sheet;
    }

    /// <summary>Sets a round rim onto the head: the frame of a pair of goggles.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="middle">Its middle.</param>
    /// <param name="facing">Which way it faces.</param>
    /// <param name="outer">Its radius outside.</param>
    /// <param name="inner">Its radius inside.</param>
    /// <returns>Its sheet, on which places along run from zero at the back outside over the front to one at the back inside.</returns>
    public Sheet Rim(Paint paint, Vector3 middle, Vector3 facing, float outer, float inner)
    {
        Basis frame = Basis.LookingAt(-facing, Vector3.Up);
        float half = (outer - inner) * 0.5f;
        Limb rim = new(
            (along, turn, ease) =>
            {
                float angle = turn * MathF.Tau;
                float around = (along - 0.5f) * MathF.Tau;
                float radius = inner + half - (MathF.Sin(around) * (half + ease));
                return middle + (frame * new Vector3(MathF.Sin(angle) * radius, MathF.Cos(angle) * radius, (MathF.Cos(around) * (0.012f + ease)) - 0.004f));
            },
            (_, _) => Bind.To(BodyBone.Head));
        return fit.Sculpt.Wrap(new Shell(rim, 0, 1, 8, 24, paint)).Light((_, along, _) => (0.3f * Bell((along - 0.4f) / 0.14f)) - (0.5f * Mathf.SmoothStep(0.62f, 0.9f, along)));
    }

    /// <summary>Sets a round glass into a rim.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="middle">Its middle.</param>
    /// <param name="facing">Which way it faces.</param>
    /// <param name="radius">Its radius.</param>
    /// <returns>Its sheet, on which places along run from zero at its edge to one in the middle.</returns>
    public Sheet Lens(Paint paint, Vector3 middle, Vector3 facing, float radius)
    {
        Basis frame = Basis.LookingAt(-facing, Vector3.Up);
        Limb lens = new(
            (along, turn, ease) =>
            {
                float angle = turn * MathF.Tau;
                float away = (1 - along) * radius;
                return middle + (frame * new Vector3(MathF.Sin(angle) * away, MathF.Cos(angle) * away, (0.008f * MathF.Sin(along * MathF.PI * 0.5f)) + ease));
            },
            (_, _) => Bind.To(BodyBone.Head));
        Sheet sheet = fit.Sculpt.Wrap(new Shell(lens, 0, 0.98f, 4, 20, paint) { IsClosedAtStart = true, IsClosedAtEnd = true, Fineness = 1.4f });

        // Two streaks of light run aslant across the glass.
        return sheet.Light((_, along, turn) =>
        {
            float reach = 1 - along;
            float place = (MathF.Sin(turn * MathF.Tau) * reach * 0.8f) + (MathF.Cos(turn * MathF.Tau) * reach * 0.6f);
            return (0.8f * Bell((place - 0.42f) / 0.16f)) + (0.5f * Bell((place - 0.05f) / 0.07f)) - (0.45f * Mathf.SmoothStep(0.25f, 0, along));
        });
    }

    /// <summary>Turns a shape around the head: the crown or the brim of a hat, a band, a ring.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="tilt">How far it leans back, in radians.</param>
    /// <param name="rings">Its outline from bottom to top: how high above its middle each ring is, how wide and how deep.</param>
    /// <param name="thickness">How thick its wall is; zero for a solid shape closed at both ends.</param>
    /// <param name="lining">The paint of its inside, or of its underside when it is solid.</param>
    /// <param name="span">From where to where around the head it reaches, or null for all the way around.</param>
    /// <param name="middle">Where its axis stands on the head, or null for the brow.</param>
    /// <param name="roll">How far it leans to the right, in radians.</param>
    /// <returns>Its sheet, on which places along run from zero at its first ring to one at its last.</returns>
    public Sheet Turned(Paint paint, float tilt, (float Height, float Wide, float Deep)[] rings, float thickness = 0, Paint? lining = null, (float From, float To)? span = null, Vector3? middle = null, float roll = 0)
    {
        Vector3 foot = middle ?? Brow;
        Basis lean = new Basis(Vector3.Back, roll) * new Basis(Vector3.Right, -tilt);
        Profile height = new([.. rings.Select((ring, index) => ((float)index / (rings.Length - 1), ring.Height))]);
        Profile wide = new([.. rings.Select((ring, index) => ((float)index / (rings.Length - 1), ring.Wide))]);
        Profile deep = new([.. rings.Select((ring, index) => ((float)index / (rings.Length - 1), ring.Deep))]);
        Limb shape = new(
            (along, turn, ease) =>
            {
                float angle = turn * MathF.Tau;
                Vector2 outline = new(wide[along + 0.02f] - wide[along - 0.02f], height[along + 0.02f] - height[along - 0.02f]);
                Vector2 away = outline.LengthSquared() < 1e-12f ? Vector2.Right : new Vector2(outline.Y, -outline.X).Normalized();
                return foot + (lean * (Size * new Vector3(MathF.Sin(angle) * (wide[along] + (away.X * ease)), height[along] + (away.Y * ease), MathF.Cos(angle) * (deep[along] + (away.X * ease)))));
            },
            (_, _) => Bind.To(BodyBone.Head));
        int rows = Math.Max((rings.Length - 1) * 3, 4);
        Shell shell = new(shape, 0, 1, rows, 36, paint) { Lining = lining };
        return fit.Sculpt.Wrap(span is { } part ? shell with { Sides = 24, Span = _ => part, Thickness = MathF.Max(thickness, 0.006f) } : thickness > 0 ? shell with { Thickness = thickness } : shell with { IsClosedAtStart = true, IsClosedAtEnd = true });
    }

    /// <summary>Sets a horn, a spike or a feather onto the head.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="way">The places it runs through, from its root to its point.</param>
    /// <param name="width">How thick it is at the root.</param>
    /// <param name="flat">How thick it is, compared with its width.</param>
    /// <param name="facing">Which way its flat side faces.</param>
    /// <returns>Its sheet, on which places along run from zero at the root to one at the point.</returns>
    public Sheet Horn(Paint paint, IReadOnlyList<Vector3> way, float width, float flat, Vector3 facing)
    {
        (Vector3 At, Vector3 Side, Vector3 Up)[] frames = Frames(way, facing, 24);
        Limb horn = new(
            (along, turn, ease) =>
            {
                (Vector3 at, Vector3 side, Vector3 up) = frames[Math.Clamp((int)MathF.Round(along * (frames.Length - 1)), 0, frames.Length - 1)];
                float angle = turn * MathF.Tau;
                float size = width * 0.5f * MathF.Pow(MathF.Max(1 - along, 0.0005f), 0.75f);
                return at + (up * MathF.Cos(angle) * ((size * flat) + ease)) + (side * MathF.Sin(angle) * (size + ease));
            },
            (_, _) => Bind.To(BodyBone.Head));
        return fit.Sculpt.Wrap(new Shell(horn, 0, 1, 12, 14, paint) { IsClosedAtStart = true, IsClosedAtEnd = true }).Light((_, along, _) => Mathf.Lerp(-0.3f, 0.25f, along));
    }

    // Paints the hair that grows out of the skin along the edge, so that it does not look like the rim of a cap: first the skin darkens where it is thin, then it runs out into small points, which lean away from the middle of the brow the way the hair grows.
    private void Rootline(Profile line, float tone)
    {
        float Above(float along, float turn)
            => (along - line[Fold(turn)]) * fit.Body.HeadHeight;

        // Before the ear and over it there is only a soft edge.
        float Free(float turn)
            => 1 - (0.85f * Mathf.SmoothStep(0.17f, 0.21f, Fold(turn)) * Mathf.SmoothStep(0.36f, 0.32f, Fold(turn)));
        float Points(float along, float turn, int number, float length, float lean)
        {
            float above = Above(along, turn);
            float place = (Mathf.PosMod(turn, 1) * number) + (MathF.Sign(0.5f - Mathf.PosMod(turn, 1)) * lean * above * number);
            int point = (int)MathF.Floor(place);
            float middle = 0.5f + (0.3f * (grain.Roll((point * 2) + number) - 0.5f));
            float within = place - point;
            float aside = within < middle ? within / middle : (1 - within) / (1 - middle);
            return above + (length * Free(turn) * (0.45f + (0.55f * grain.Roll((point * 2) + number + 1))) * MathF.Pow(Math.Clamp(aside, 0, 1), 1.5f));
        }

        Paint hair = fit.Hair.Lit(tone - 0.05f);
        fit.Head?.Cover(new Paint(fit.Skin.Color.Lerp(hair.Color, 0.42f)), (_, along, turn) => Above(along, turn) + 0.004f + (0.004f * Free(turn)), 0.013f)
            .Cover(new Paint(fit.Skin.Color.Lerp(hair.Color, 0.72f)), (_, along, turn) => Points(along, turn, 82, 0.0105f, 1.5f) + 0.0005f, 0.006f)
            .Cover(hair, (_, along, turn) => Points(along, turn, 57, 0.0095f, 1.2f) - 0.002f, 0.0045f);
    }

    // Wraps both sides of a lock, whose upper one is painted with one of the sheets of strands.
    private void Leaf(Func<float, float, bool, float, Vector3> place, Func<float, float, Bind> bind, int rings, int sides, Paint paint, int kind, Func<float, float> light, bool isOpen)
    {
        Limb leaf = new(
            (along, turn, ease) =>
            {
                bool isUpper = MathF.Abs(turn) <= 0.25f;
                return place(along, (isUpper ? turn : 0.5f - turn) * 4, isUpper, ease);
            },
            (along, turn) => bind(along, (MathF.Abs(turn) <= 0.25f ? turn : 0.5f - turn) * 4));
        fit.Sculpt.Wrap(new Shell(leaf, 0, 1, rings, sides, paint) { Span = _ => (-0.25f, 0.25f), Sheet = Strands(paint, kind), Light = (along, _) => light(along) });

        // Hair that stands off the head is seen from below as well, while the inside of combed hair lies in the dark.
        fit.Sculpt.Wrap(new Shell(leaf, 0, 1, rings, 2, paint) { Span = _ => (0.25f, 0.75f), Sheet = Strands(paint, isOpen ? -1 : -2), Light = (along, _) => light(along) - 0.08f });
    }

    // A few sheets are enough for all locks: strands from the root to the point, which is lighter than the rest. The first ones are for tufts, which come out of the dark between others, the next ones for combed hair, and the ones below zero for the undersides of both.
    private Sheet Strands(Paint paint, int kind)
    {
        if (strands.TryGetValue((paint, kind), out Sheet? known))
        {
            return known;
        }

        bool isUnder = kind < 0;
        bool isCombed = kind >= kinds;
        float half = 0.036f;
        Sheet sheet = fit.Sculpt.Canvas.Add(new Sheet(paint, isUnder ? (0.25f, 0.75f) : (-0.25f, 0.25f), (0, 1), [half * 4], isCombed ? 0.26f : 0.18f, 1.2f));
        strands.Add((paint, kind), sheet);
        float anchor = isUnder ? 0.5f : 0;
        float seed = (kind + 3) * 31.7f;
        sheet.Light((_, along, _) => (kind < -1 ? -0.42f : isUnder ? -0.1f : 0) - ((isCombed ? 0.22f : 0.56f) * Mathf.SmoothStep(isCombed ? 0.12f : 0.5f, 0, along)) + ((isCombed ? 0.2f : 0.5f) * Mathf.SmoothStep(0.4f, 1, along)), anchor);
        sheet.Light((across, along, _) => (0.24f * grain.At((across * 75) + seed, (along * 1.2f) + seed)) + (0.17f * grain.At((across * 210) + seed, (along * 1.7f) - seed)) + (0.1f * grain.At((across * 520) + seed, (along * 2.4f) + seed)), anchor);
        sheet.Light((across, _, _) => (0.1f * Bell(across / (half * 0.45f))) - (0.3f * MathF.Pow(MathF.Min(MathF.Abs(across) / half, 1), 5)), anchor);

        // A tuft has a ridge with a light side and a dark one, which is what makes a point of it instead of a leaf.
        if (kind >= 0 && !isCombed)
        {
            float lit = kind % 2 == 0 ? 1 : -1;
            sheet.Light((across, along, _) => Mathf.SmoothStep(0.06f, 0.4f, along) * ((0.17f * Math.Clamp(lit * across / 0.0022f, -1, 1)) + (0.22f * Bell((across - (lit * 0.001f)) / 0.0024f))), anchor);
        }

        for (int line = 0; line < (kind < -1 ? 2 : 5); line++)
        {
            int number = (((kind + 3) * 40) + line) * 4;
            float place = (((line + 0.5f + ((grain.Roll(number) - 0.5f) * 0.7f)) / 5 * 2) - 1) * half * 0.86f;
            float start = 0.05f + (0.45f * grain.Roll(number + 1));
            float bend = (grain.Roll(number + 2) - 0.5f) * half * 0.4f;
            float strength = line % 2 == 1 ? 0.24f : -0.36f;
            Track track = sheet.Draw([new Vector2(place, start), new Vector2(place + bend, (start + 1) * 0.5f), new Vector2(place + (bend * 0.4f), 1.02f)], true);
            sheet.Follow(track, anchor, 0.008f, (aside, way) => strength * Bell(aside / 0.0021f) * MathF.Min(way / 0.05f, 1));
        }

        return sheet;
    }

    private Func<float, Bind> Swinging(IReadOnlyList<Vector3> joints, float stiffness, float drag, float weight, float give)
        => fit.Sculpt.Tail(new SpringChain(BodyBone.Head, joints, stiffness, drag, weight)
        {
            Air = 0.7f,
            Loose = (0.95f, 0.5f),
            Outward = new Vector3(joints[^1].X, 0, joints[^1].Z - fit.NeckAxis).Normalized(),
            Give = give,
            Minds = [fit.Body.Shoulders, .. fit.Body.Back],
            Room = 0.03f
        });

    // A long lock swings by itself from where it leaves the head.
    private Func<float, Bind> Dangling(Vector3[] way)
    {
        float start = 0.4f;
        Vector3 At(float share)
        {
            float place = share * (way.Length - 1);
            int from = Math.Min((int)place, way.Length - 2);
            return way[from].Lerp(way[from + 1], place - from);
        }

        Func<float, Bind> swing = Swinging([At(start), At((1 + start) * 0.5f), At(1)], 0.5f, 0.24f, 0.4f, 0.006f);
        return along => Bind.To(BodyBone.Head).Mix(swing((along - start) / (1 - start)), Mathf.SmoothStep(start - 0.1f, start + 0.15f, along));
    }

    // Lets the point of a short lock give a little. Those that point to the same side share a bone, which is stiff and soon at rest again.
    private Func<float, Bind> Stir(float turn, float height, float length)
    {
        Bind head = Bind.To(BodyBone.Head);
        float share = 0.85f * MathF.Min(length / 0.09f, 1) * (1 - Pressed(turn, height));

        if (share < 0.1f)
        {
            return _ => head;
        }

        (int Sector, bool IsHigh) key = ((int)MathF.Round(Mathf.PosMod(turn, 1) * sectors) % sectors, height > 0.72f);

        if (!stirs.TryGetValue(key, out Func<float, Bind>? stir))
        {
            float middle = (float)key.Sector / sectors;
            Vector3 facing = fit.Body.SkullFacing(middle, 0.6f);
            Vector3 root = fit.Body.Skull(middle, key.IsHigh ? 0.9f : 0.78f);
            stir = fit.Sculpt.Tail(new SpringChain(BodyBone.Head, [root, key.IsHigh ? root + ((facing + Vector3.Up) * 0.07f) : fit.Body.Skull(middle, 0.42f, 0.015f)], 1.2f, 0.22f, 0.3f)
            {
                Air = 0.12f,
                Outward = facing,
                Give = key.IsHigh ? 0.03f : 0.006f
            });
            stirs.Add(key, stir);
        }

        return along => head.Mix(stir(1), share * Mathf.SmoothStep(0.25f, 1, along));
    }

    private bool IsTucked(Vector3 at)
        => fit.Ruff is { } ruff && at.Y < ruff.Top && new Vector2(at.X, at.Z - fit.NeckAxis).Length() < ruff.Reach(MathF.Atan2(at.X, at.Z - fit.NeckAxis) / MathF.Tau);

    // How much of a hat lies on the hair at a place.
    private float Pressed(float turn, float height)
    {
        float above = brim is null ? -1 : height - brim(turn);
        return Mathf.SmoothStep(-0.12f, 0.02f, above) * Mathf.SmoothStep(covered + 0.12f, covered, above);
    }

    // The edge of hair that lies on the head goes into the skin, or it could be looked under.
    private float Sunk(float along)
        => 0.002f - (0.005f * Mathf.SmoothStep(0.06f, 0, along));

    // A lock falls well over the upper edge of what stands around the neck and stays outside of it from there on, or it is tucked into it.
    private Vector3[] Tuck(Vector3[] way)
    {
        if (fit.Ruff is not { } ruff)
        {
            return way;
        }

        float Away(Vector3 at)
            => MathF.Max(new Vector2(at.X, at.Z - fit.NeckAxis).Length(), 0.01f);
        float Edge(Vector3 at)
            => ruff.Reach(MathF.Atan2(at.X, at.Z - fit.NeckAxis) / MathF.Tau);

        // Collars lean outward, so there is less room in them the further down it is.
        float Wall(Vector3 at)
            => Edge(at) - (0.55f * MathF.Max(ruff.Top - at.Y, 0));
        Vector3 Held(Vector3 at, float away)
            => new(at.X * away / Away(at), at.Y, fit.NeckAxis + ((at.Z - fit.NeckAxis) * away / Away(at)));

        // The places from its root on where it is in the wall or beyond it.
        (int Piece, Vector3 At)[] Beyond(Vector3[] places)
            => [.. Enumerable.Range(0, (places.Length - 1) * 12).Select(step => (step / 12, places[step / 12].Lerp(places[(step / 12) + 1], step % 12 / 11f))).Where(place => Wall(place.Item2) - Away(place.Item2) < 0.02f)];

        if (Beyond(way) is not [(int leaves, _), ..])
        {
            return way;
        }

        Vector3[] over = [.. way.Select((at, index) => index <= leaves || at.Y > ruff.Top + 0.03f ? at : Held(at, MathF.Max(Away(at), Edge(at) + 0.016f)))];
        return Beyond(over)[0].At.Y > ruff.Top + 0.024f ? over : [.. way.Select(at => at.Y > ruff.Top + 0.03f ? at : Held(at, MathF.Min(Away(at), MathF.Max(Wall(at) - 0.036f, 0.04f))))];
    }

    // Places on the head as places on a globe, on which the shortest way from one to another is easy to follow.
    private Vector3 Globe(float turn, float height)
    {
        float up = height >= widest ? (height - widest) / (1 - widest) : (height - widest) / widest * deepest;
        (float across, float ahead) = MathF.SinCos(turn * MathF.Tau);
        float round = MathF.Sqrt(MathF.Max(1 - (up * up), 0));
        return new Vector3(across * round, up, ahead * round).Normalized();
    }

    private (float Turn, float Height) Place(Vector3 at)
        => (MathF.Atan2(at.X, at.Z) / MathF.Tau, at.Y >= 0 ? widest + (at.Y * (1 - widest)) : widest + (at.Y / deepest * widest));

    // Carries a frame along a way without letting it twist: the middle, the direction across and the direction it faces at evenly spread places.
    private (Vector3 At, Vector3 Side, Vector3 Up)[] Frames(IReadOnlyList<Vector3> way, Vector3 facing, int steps)
    {
        Vector3 At(float share)
        {
            float place = Math.Clamp(share, 0, 1) * (way.Count - 1);
            int from = Math.Min((int)place, way.Count - 2);
            Vector3 before = from == 0 ? (way[0] * 2) - way[1] : way[from - 1];
            Vector3 after = from + 2 >= way.Count ? (way[^1] * 2) - way[^2] : way[from + 2];
            return way[from].CubicInterpolate(way[from + 1], before, after, place - from);
        }

        (Vector3 At, Vector3 Side, Vector3 Up)[] frames = new (Vector3, Vector3, Vector3)[steps + 1];
        Vector3 up = facing;

        for (int step = 0; step <= steps; step++)
        {
            float share = (float)step / steps;
            Vector3 heading = (At(share + 0.02f) - At(share - 0.02f)).Normalized();
            up -= heading * up.Dot(heading);
            up = up.LengthSquared() < 0.0001f ? heading.Cross(Vector3.Right).Normalized() : up.Normalized();
            frames[step] = (At(share), up.Cross(heading), up);
        }

        return frames;
    }

    private float Fold(float turn)
    {
        float around = Mathf.PosMod(turn, 1);
        return around > 0.5f ? 1 - around : around;
    }

    private float Bell(float distance)
        => MathF.Exp(-distance * distance);
}
