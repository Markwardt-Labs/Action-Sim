namespace Markwardt.LingeringSky;

/// <summary>
/// Cuts the garments of an outfit onto a body and hands out the sheets they are painted on, with the folds already in them, so that an
/// outfit goes on with seams, zips and trims. A garment takes the place of the body it covers rather than lying on top of it, so nothing
/// can poke through, and the tailor keeps track of what is covered: whatever is left bare at the end is built as skin.
/// </summary>
/// <param name="fit">What the body is built with.</param>
/// <param name="anatomy">Builds what the body shows of itself.</param>
internal sealed class Tailor(Fitting fit, Anatomy anatomy)
{
    private readonly List<(float From, float To)> sleeves = [];
    private readonly List<(float From, float To)> hose = [];
    private readonly List<(float Low, float High, Func<float, float> Ease, Func<float, (float From, float To)>? Span)> worn = [];
    private readonly List<Sheet> necks = [];
    private readonly HashSet<Sheet> opened = [];
    private readonly int around = 40;
    private readonly float root = -0.2f;
    private readonly float under = 0.1f;
    private readonly (int Side, float Anchor)[] fronts = [(1, 0), (-1, 1)];
    private readonly List<(float Middle, float Half, float Top, Func<float, float, Bind> Bind)> hangings = [];
    private readonly int[] both = [1, -1];
    private float baggy;
    private Limb? hung;
    private Limb? plated;
    private Action<Sheet>? stitch;
    private Paint? palm;
    private Paint? digits;

    /// <summary>What the body is built with.</summary>
    public Fitting Fit => fit;

    /// <summary>The measures of the body.</summary>
    public BodyMeasures Measures => fit.Body.Measures;

    /// <summary>The two halves of what is worn on the trunk: the side of each, one for the left and minus one for the right, and where around the trunk distances across from the middle of the front are counted from for it.</summary>
    public IReadOnlyList<(int Side, float Anchor)> Fronts => fronts;

    /// <summary>The trunk as cloth hangs on it: below the belt it hangs clear of the hips instead of following them, and the further down a place is the more it follows the leg of its side. Where a skirt or the tails of a coat hang already, it is what they are: whatever is put on there goes along with them.</summary>
    public Limb Trunk => hung ??= Hung();

    /// <summary>The trunk as armor lies on it: one stiff piece from the lowest ribs up, which gives only below them.</summary>
    public Limb Cuirass => plated ??= new Limb(Trunk.At, (height, turn) => Trunk.Bind(MathF.Max(height, Mathf.Lerp(Measures.Waist - 0.03f, Measures.Bust + 0.045f, Mathf.SmoothStep(Measures.Waist - 0.03f, Measures.Bust - 0.1f, height))), turn));

    /// <summary>Gets how far off the trunk the outermost garment is, which whatever is put on next lies upon.</summary>
    /// <param name="height">How high above the ground.</param>
    /// <param name="turn">Where around the trunk, or null for the furthest anywhere around it.</param>
    /// <returns>The distance in meters.</returns>
    public float Worn(float height, float? turn = null)
    {
        float most = 0;

        foreach ((float low, float high, Func<float, float> ease, Func<float, (float From, float To)>? span) in worn)
        {
            if (height >= low && height <= high && (span is null || turn is not { } place || (Mathf.PosMod(place, 1) >= span(height).From && Mathf.PosMod(place, 1) <= span(height).To)))
            {
                most = MathF.Max(most, ease(height));
            }
        }

        return most;
    }

    /// <summary>
    /// Puts a garment on the trunk that is closed all the way around: a shirt, a tunic, a breastplate. One that reaches up to the neck
    /// runs on as the neck itself, which is painted as skin above its edge.
    /// </summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="hem">How high its lower edge is. Below the belt it hangs clear of the hips.</param>
    /// <param name="ease">How loosely it sits.</param>
    /// <param name="flare">How much wider it is at the hem.</param>
    /// <param name="thickness">How thick its cloth is, for one whose hem shows, or zero for one that is tucked in.</param>
    /// <param name="top">How high it reaches, or null for up to the neck.</param>
    /// <param name="isStiff">Whether it is armor, which does not bend with the spine.</param>
    /// <returns>Its sheet, on which places along are heights above the ground.</returns>
    public Sheet Top(Paint paint, float hem, float ease = 0.004f, float flare = 0, float thickness = 0, float? top = null, bool isStiff = false)
    {
        float end = top ?? (fit.Body.Chin + 0.075f);
        float layer = 0.0015f * necks.Count;
        float Loose(float height)
            => layer + (ease * Mathf.SmoothStep(Measures.Top, Measures.Collar - 0.05f, height)) + (flare * MathF.Pow(1 - Math.Clamp((height - hem) / 0.2f, 0, 1), 1.4f));

        // One that reaches down over the legs swings from the belt on.
        if (!isStiff && thickness > 0 && hem <= Measures.Crotch + 0.001f)
        {
            Hang(Measures.Belt, _ => hem, (0, 1), (height, turn) => Trunk.At(height, turn, Loose(height)), 0.14f);
        }

        Sheet sheet = fit.Sculpt.Wrap(new Shell(isStiff ? Cuirass : Trunk, hem, end, (int)MathF.Round((end - hem) / 0.016f), around, paint) { Ease = (height, _) => Loose(height), Thickness = thickness });
        worn.Add((hem, end, Loose, null));

        if (top is null)
        {
            necks.Add(sheet);
        }

        return Draped(sheet, hem);
    }

    /// <summary>Puts a garment on the trunk that stands open in front: a jacket, a vest, a coat.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="lining">The paint of its inside.</param>
    /// <param name="hem">How high its lower edge is.</param>
    /// <param name="low">How far its edges are apart at the hem, in meters.</param>
    /// <param name="high">How far its edges are apart at the top.</param>
    /// <param name="ease">How loosely it sits.</param>
    /// <param name="flare">How much wider it is at the hem.</param>
    /// <param name="top">How high it reaches, or null for up to the collar.</param>
    /// <returns>Its sheet, on which places along are heights above the ground.</returns>
    public Sheet Jacket(Paint paint, Paint lining, float hem, float low, float high, float ease = 0.016f, float flare = 0.02f, float? top = null)
    {
        float end = top ?? (Measures.Collar + 0.004f);
        Profile beneath = Beneath(hem, end);
        float Loose(float height)
            => MathF.Max(beneath[height], (ease * (0.5f + (0.5f * Mathf.SmoothStep(Measures.Collar, Measures.Bust, height)))) + (flare * MathF.Pow(1 - Math.Clamp((height - hem) / 0.2f, 0, 1), 1.4f)));
        (float From, float To) Open(float height)
        {
            float gap = Mathf.Lerp(low, high, MathF.Pow(Math.Clamp((height - hem) / (end - hem), 0, 1), 1.5f)) * 0.5f / Girth(height, ease);
            return (gap, 1 - gap);
        }

        Sheet sheet = fit.Sculpt.Wrap(new Shell(Trunk, hem, end, (int)MathF.Round((end - hem) / 0.018f), around, paint) { Ease = (height, _) => Loose(height), Span = Open, Thickness = 0.007f, Lining = lining });
        worn.Add((hem, end, Loose, Open));
        return Draped(sheet, hem);
    }

    /// <summary>Cuts an opening for the neck into a garment on the trunk, in which the skin shows.</summary>
    /// <param name="sheet">The sheet of the garment.</param>
    /// <param name="depth">How far below the collar it reaches in front.</param>
    /// <param name="width">How far it reaches to each side.</param>
    /// <param name="point">How it is cut: one for straight to a point, two for round, more for square.</param>
    /// <param name="trim">The paint of its border, or null for none.</param>
    /// <param name="border">How wide the border is.</param>
    public void Neckline(Sheet sheet, float depth, float width = 0.078f, float point = 2, Paint? trim = null, float border = 0.009f)
    {
        Limb trunk = fit.Body.Trunk;
        float top = Measures.Collar + 0.012f;
        float Inside(float along, float turn)
        {
            float middle = MathF.Abs(turn - MathF.Round(turn));
            float deep = Mathf.Lerp(depth, 0.03f, Mathf.SmoothStep(0.17f, 0.3f, middle)) + 0.012f;
            float aside = MathF.Pow(MathF.Abs(trunk.At(along, turn).X) / width, point);
            float below = MathF.Pow(MathF.Max(top - along, 0) / deep, point);
            return (1 - MathF.Pow(aside + below, 1 / point)) * MathF.Min(width, deep);
        }

        Open(sheet, Inside, top - depth - 0.03f, trim, border);

        // The collar bones run from the hollow of the neck to the shoulders.
        float collar = Measures.Collar + 0.006f;

        foreach ((int side, float anchor) in fronts)
        {
            sheet.Crease(anchor, new Vector2(side * 0.012f, collar - 0.028f), new Vector2(side * 0.1f, collar - 0.012f), 0.007f, side * -0.34f, side * 0.004f);
        }

        sheet.Dab(-0.3f, 0, new Vector2(0, collar - 0.022f), new Vector2(0.016f, 0.02f));
    }

    /// <summary>Wraps a band around the trunk: a belt, a sash, the ribbed hem of a jacket.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="height">How high its middle is.</param>
    /// <param name="width">How wide it is from its lower to its upper edge.</param>
    /// <param name="ease">How far it stands off what is worn beneath it.</param>
    /// <param name="slant">How much lower it hangs on the left than on the right, for a belt worn aslant.</param>
    /// <returns>Its sheet, on which places along run from zero at its lower edge to one.</returns>
    public Sheet Band(Paint paint, float height, float width = 0.036f, float ease = 0.009f, float slant = 0)
    {
        Limb trunk = Trunk;
        float Slung(float turn)
            => height - (slant * MathF.Sin(turn * MathF.Tau));
        Limb band = new((along, turn, extra) => trunk.At(Slung(turn) + ((along - 0.5f) * width), turn, Worn(Slung(turn)) + ease + extra), (along, turn) => trunk.Bind(Slung(turn) + ((along - 0.5f) * width), turn));
        Sheet sheet = fit.Sculpt.Wrap(new Shell(band, 0, 1, 2, around, paint) { Thickness = 0.007f, Ease = (along, _) => 0.0015f * MathF.Sin(MathF.PI * along) });
        float half = (width * 0.5f) + MathF.Abs(slant);
        float off = Worn(height) + ease;
        worn.Add((height - half, height + half, _ => off, null));
        return sheet.Light((_, along, _) => (0.18f * Bell((along - 0.72f) / 0.2f)) - (0.4f * Bell(along / 0.12f)) - (0.35f * Bell((along - 1) / 0.08f)));
    }

    /// <summary>Wraps a leather belt with holes and a buckle around the trunk.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="metal">The paint of the buckle.</param>
    /// <param name="height">How high its middle is.</param>
    /// <param name="width">How wide it is.</param>
    /// <param name="ease">How far it stands off what is worn beneath it.</param>
    /// <param name="slant">How much lower it hangs on the left than on the right.</param>
    /// <param name="buckle">Where around the trunk the buckle is.</param>
    /// <returns>Its sheet.</returns>
    public Sheet Belt(Paint paint, Paint metal, float height, float width = 0.036f, float ease = 0.009f, float slant = 0, float buckle = 0)
    {
        Sheet sheet = Band(paint, height, width, ease, slant);
        sheet.Stitches(paint.Toned(1.7f), buckle, 0, [new Vector2(-0.2f, 0.12f), new Vector2(0.2f, 0.12f)], false).Stitches(paint.Toned(1.7f), buckle, 0, [new Vector2(-0.2f, 0.88f), new Vector2(0.2f, 0.88f)], false);

        for (int hole = 0; hole < 5; hole++)
        {
            sheet.Stud(metal.Toned(0.6f), buckle, new Vector2((width * 0.95f) + (hole * width * 0.55f), 0.5f), 0.0028f);
        }

        sheet.Buckle(metal, buckle, new Vector2(0, 0.5f), new Vector2(width * 1.35f, width * 0.96f));
        Plate(metal, height - (slant * MathF.Sin(buckle * MathF.Tau)), new Vector2(width * 1.5f, width * 1.22f), ease + 0.009f, buckle, true);
        return sheet;
    }

    /// <summary>Sets a small plate onto the trunk: a buckle, a brooch, a button.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="height">How high it is.</param>
    /// <param name="size">How wide and how tall it is.</param>
    /// <param name="ease">How far it stands off what is worn beneath it.</param>
    /// <param name="turn">Where around the trunk it is.</param>
    /// <param name="isFrame">Whether it is only the frame of a buckle.</param>
    /// <returns>Its sheet, on which places along run from zero at its lower edge to one.</returns>
    public Sheet Plate(Paint paint, float height, Vector2 size, float ease = 0.012f, float turn = 0, bool isFrame = false)
    {
        Limb trunk = Trunk;
        float off = Worn(height, turn) + ease;
        float half = size.X * 0.5f / Girth(height, off);
        Limb plate = new((along, at, extra) => trunk.At(height + ((along - 0.5f) * size.Y), at, off + extra), (_, _) => trunk.Bind(height, turn));
        Sheet sheet = fit.Sculpt.Wrap(new Shell(plate, 0, 1, 4, 5, paint)
        {
            Span = along =>
            {
                float corner = MathF.Pow(MathF.Max(1 - MathF.Pow(MathF.Abs((2 * along) - 1), 5), 0), 0.5f);
                return (turn - (half * (0.72f + (0.28f * corner))), turn + (half * (0.72f + (0.28f * corner))));
            },
            Thickness = 0.008f,
            Ease = (along, at) => -0.004f * (MathF.Pow(MathF.Abs((2 * along) - 1), 3) + MathF.Pow(MathF.Abs(at - turn) / half, 3)),
            Fineness = 1.4f
        });

        if (isFrame)
        {
            float bar = MathF.Min(size.X, size.Y) * 0.24f;
            sheet.Cover(paint.Toned(0.3f), (across, along, _) => MathF.Min((size.X * 0.5f) - MathF.Abs(across), MathF.Min(along, 1 - along) * size.Y) - bar, 0, turn);
            sheet.Cover(paint, (across, along, _) => MathF.Min((bar * 0.36f) - MathF.Abs((along - 0.5f) * size.Y), across + (size.X * 0.42f)), 0, turn);
        }

        return sheet.Light((_, along, _) => (0.4f * Bell((along - 0.86f) / 0.1f)) - (0.45f * Bell(along / 0.14f)));
    }

    /// <summary>Sets a round jewel in a frame onto the front of the trunk: a brooch, a pendant.</summary>
    /// <param name="paint">The paint of the jewel.</param>
    /// <param name="frame">The paint of the frame.</param>
    /// <param name="height">How high it is.</param>
    /// <param name="size">How wide it is.</param>
    public void Gem(Paint paint, Paint frame, float height, float size)
    {
        Bind bind = Trunk.Bind(height, 0);
        Vector3 middle = Trunk.At(height, 0, Worn(height, 0) + 0.003f);
        fit.Sculpt.Ball(frame, bind, middle, new Vector3(size * 0.5f, size * 0.56f, size * 0.2f));
        fit.Sculpt.Ball(paint, bind, middle + new Vector3(0, 0, size * 0.08f), new Vector3(size * 0.34f, size * 0.4f, size * 0.24f));
    }

    /// <summary>Slings a strap across the trunk, over one shoulder and down to the other hip.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="side">The shoulder it goes over: one for the left, minus one for the right.</param>
    /// <param name="low">How high it is at the hip.</param>
    /// <param name="width">How wide it is.</param>
    /// <param name="ease">How far it stands off what is worn beneath it.</param>
    /// <returns>Its sheet, on which places along run from zero at its lower edge to one.</returns>
    public Sheet Strap(Paint paint, int side, float low, float width = 0.034f, float ease = 0.009f)
    {
        Limb trunk = Trunk;
        float high = Measures.Collar - 0.022f;
        float Slung(float turn)
            => Mathf.Lerp(low, high, MathF.Pow(0.5f + (0.5f * side * MathF.Sin(turn * MathF.Tau)), 1.15f));
        Limb strap = new((along, turn, extra) => trunk.At(Slung(turn) + ((along - 0.5f) * width), turn, Worn(Slung(turn)) + ease + extra), (_, turn) => trunk.Bind(Slung(turn), turn));
        return fit.Sculpt.Wrap(new Shell(strap, 0, 1, 2, around, paint) { Thickness = 0.006f }).Light((_, along, _) => (0.15f * Bell((along - 0.6f) / 0.3f)) - (0.4f * Bell(along / 0.12f)) - (0.4f * Bell((along - 1) / 0.12f)));
    }

    /// <summary>Lays a flat strap onto the trunk that runs over places of its own: a sling, the loop of an apron, a border sewn on aslant.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="way">The places it runs over in order: where around the trunk and how high each is.</param>
    /// <param name="width">How wide it is.</param>
    /// <param name="ease">How far it stands off what is worn beneath it.</param>
    /// <param name="isTaut">Whether it is drawn tight, so that it spans the steps between garments instead of following them.</param>
    /// <returns>Its sheet, on which places along run from zero at its first place to one at its last.</returns>
    public Sheet Sling(Paint paint, IReadOnlyList<(float Turn, float Height)> way, float width = 0.03f, float ease = 0.006f, bool isTaut = false)
    {
        Limb trunk = Trunk;
        Profile turns = new([.. way.Select((place, index) => ((float)index / (way.Count - 1), place.Turn))]);
        Profile heights = new([.. way.Select((place, index) => ((float)index / (way.Count - 1), place.Height))]);
        int steps = Math.Max((way.Count - 1) * 6, 8);

        // What it lies on is measured once at every step, and evened out so that it runs smoothly over hems.
        float[] beneath = [.. Enumerable.Range(0, steps + 1).Select(step => (float)step / steps).Select(share => Worn(heights[share], turns[share]))];
        float[] off = [.. beneath.Select((_, step) => ease + Enumerable.Range(Math.Max(step - 1, 0), Math.Min(step + 1, steps) - Math.Max(step - 1, 0) + 1).Max(near => beneath[near]))];

        if (isTaut)
        {
            off = [.. off.Select((_, step) => Enumerable.Range(step - 2, 5).Average(near => off[Math.Clamp(near, 0, steps)]))];
        }

        Vector3 Facing(float share)
        {
            (float turn, float height) = (turns[share], heights[share]);
            Vector3 around = trunk.At(height, turn + 0.01f) - trunk.At(height, turn - 0.01f);
            Vector3 upward = trunk.At(height + 0.006f, turn) - trunk.At(height - 0.006f, turn);
            return around.Cross(upward).Normalized();
        }

        Vector3 On(float share)
        {
            float held = Math.Clamp(share, 0, 1) * steps;
            int from = Math.Min((int)held, steps - 1);
            return trunk.At(heights[share], turns[share]) + (Facing(share) * Mathf.Lerp(off[from], off[from + 1], held - from));
        }

        Limb strap = new(
            (along, turn, extra) =>
            {
                Vector3 outward = Facing(along);
                Vector3 heading = (On(MathF.Min(along + 0.02f, 1)) - On(MathF.Max(along - 0.02f, 0))).Normalized();
                Vector3 side = outward.Cross(heading).Normalized();
                return On(along) + (side * ((2 * turn) - 1) * width * 0.5f) + (side.Cross(heading) * -(extra + (0.0015f * MathF.Sin(turn * MathF.PI))));
            },
            (along, _) => trunk.Bind(heights[along], turns[along]));
        return fit.Sculpt.Wrap(new Shell(strap, 0, 1, steps, 3, paint) { Span = _ => (0, 1), Thickness = 0.005f }).Light((_, _, turn) => (0.14f * Bell((turn - 0.5f) / 0.3f)) - (0.3f * Bell(turn / 0.12f)) - (0.3f * Bell((turn - 1) / 0.12f)));
    }

    /// <summary>Winds a scarf around the neck, with one end that lies on the chest.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="girth">How thick a coil of it is.</param>
    /// <param name="side">The side its end hangs on: one for the left, minus one for the right.</param>
    /// <param name="length">How long the end is.</param>
    /// <returns>The sheets of the coils, on which places along run once around the neck, and of the end, on which they are heights above the ground.</returns>
    public (Sheet Coils, Sheet End) Scarf(Paint paint, float girth = 0.03f, int side = 1, float length = 0.24f)
    {
        float foot = Measures.Collar;
        float beneath = Worn(foot - 0.02f) * 0.5f;
        Sheet? coils = null;
        Limb? outer = null;

        // Two coils that cross each other, the lower one lying on the shoulders.
        foreach ((float rise, float tilt, float size, float off) in new[] { (0.002f, 0.012f * side, 1.08f, 0.012f), (0.026f, -0.014f * side, 0.94f, 0.004f) })
        {
            Vector3 Around(float along)
            {
                float turn = along + 0.5f;
                float ahead = MathF.Cos(turn * MathF.Tau);
                float height = foot + rise + (tilt * MathF.Sin(turn * MathF.Tau)) - (0.018f * MathF.Max(ahead, 0)) + (0.012f * MathF.Max(-ahead, 0));
                return Trunk.At(height, turn, (girth * 0.62f) + off + beneath);
            }

            Limb coil = Limb.Path(Around, along => girth * size * (1 + (0.09f * MathF.Sin(along * 23)) + (0.05f * MathF.Sin(along * 41))), along => Bind.To(BodyBone.UpperChest).Mix(Bind.To(BodyBone.Neck), rise > 0.01f ? 0.5f : 0.2f), Vector3.Up, 0.86f);
            coils = fit.Sculpt.Wrap(new Shell(coil, 0, 1, 34, 12, paint) { Sheet = coils });
            outer ??= coil;
        }

        fit.Surround(foot + 0.026f + (girth * 0.9f), turn => outer!.At(Mathf.PosMod(turn - 0.5f, 1), 0.25f, 0.004f) with { Y = foot });

        foreach ((float turn, float strength) in new[] { (0.06f, 0.45f), (0.2f, -0.45f), (0.34f, 0.4f), (0.55f, -0.4f), (0.72f, 0.4f), (0.88f, -0.45f) })
        {
            for (int fold = 0; fold < 5; fold++)
            {
                float from = (fold * 0.2f) + (turn * 0.16f);
                coils!.Crease(turn, new Vector2(-0.014f, from), new Vector2(0.014f, from + 0.2f), 0.008f, strength, 0.004f);
            }
        }

        coils!.Light((_, _, turn) => -0.4f * Bell((MathF.Abs(Mathf.PosMod(turn + 0.5f, 1) - 0.5f) - 0.5f) / 0.14f));

        // The end hangs before the chest, which it does not get into.
        float middle = side * 0.055f;
        (float low, float high) = (foot - 0.012f - length, foot - 0.012f);
        float lift = Enumerable.Range(0, 9).Max(step => Worn(Mathf.Lerp(low, high, step / 8f), middle)) + 0.006f;
        float half = girth * 1.15f / Girth(Measures.Bust, lift);
        Func<float, float, Bind> hangs = fit.Sculpt.Drape([.. new[] { -1, 1 }.Select(edge => new SpringChain(BodyBone.UpperChest, [.. Enumerable.Range(0, 4).Select(joint => Trunk.At(Mathf.Lerp(high - 0.01f, low, joint / 3f), middle + (edge * half * 0.8f), lift))], 0.45f, 0.24f, 0.6f)
        {
            Air = 0.6f,
            Outward = Vector3.Back,
            Minds = fit.Body.Back,
            Room = 0.06f,
            Give = 0.004f
        })]);
        Limb tail = new(Trunk.At, (height, turn) => hangs((((turn - middle) / (half * 0.8f)) + 1) * 0.5f, Mathf.InverseLerp(high - 0.01f, low, height)));
        Sheet end = fit.Sculpt.Wrap(new Shell(tail, low, high, 12, 6, paint)
        {
            Span = height =>
            {
                float wide = half * Mathf.Lerp(1.12f, 0.72f, Mathf.SmoothStep(low, high, height));
                float place = middle + (side * 0.014f * Mathf.InverseLerp(high, low, height));
                return (place - wide, place + wide);
            },
            Ease = (height, turn) => lift + (0.012f * Mathf.SmoothStep(high - 0.05f, high, height)) + (0.004f * MathF.Cos((turn - middle) / half * MathF.PI)),
            Thickness = 0.011f
        });
        end.Crease(middle, new Vector2(-0.012f, high), new Vector2(-0.016f, low), 0.012f, 0.4f, 0.004f).Crease(middle, new Vector2(0.01f, high), new Vector2(0.014f, low), 0.012f, -0.36f, -0.004f);
        end.Shadow(high - 0.03f, high - 0.11f, 0.7f);
        return (coils, end);
    }

    /// <summary>Folds cuffs over the ends of sleeves, trousers or boots: a ring around both arms or both legs that stands off them.</summary>
    /// <param name="paint">Their paint.</param>
    /// <param name="from">Where along the arm or the leg they start.</param>
    /// <param name="to">Where they end.</param>
    /// <param name="ease">How far they stand off.</param>
    /// <param name="isLeg">Whether they are around the legs.</param>
    /// <param name="flare">How much further they stand off where they end.</param>
    /// <returns>Their sheet, on which places along are shares of the arm or the leg.</returns>
    public Sheet Cuffs(Paint paint, float from, float to, float ease, bool isLeg = false, float flare = 0)
    {
        Sheet? sheet = null;

        foreach (int side in new[] { 1, -1 })
        {
            // A hem stays with the shin while the foot turns inside it.
            Limb limb = isLeg ? fit.Body.Leg(side) : fit.Body.Arm(side);
            Limb held = new(limb.At, (along, turn) => limb.Bind(isLeg ? MathF.Min(along, 0.94f) : along, turn));
            sheet = fit.Sculpt.Wrap(new Shell(held, from, to, 4, isLeg ? 24 : 18, paint)
            {
                Sheet = sheet,
                Thickness = 0.009f,
                Ease = (along, _) =>
                {
                    float share = Mathf.InverseLerp(from, to, along);
                    return ease + (flare * share) - (0.004f * MathF.Pow(MathF.Abs((2 * share) - 1), 3));
                }
            });
        }

        float edge = 0.12f * (to - from);
        return sheet!.Light((_, along, _) => (0.16f * Bell((along - Mathf.Lerp(from, to, 0.5f)) / (0.3f * (to - from)))) - (0.4f * Bell((along - from) / edge)) - (0.4f * Bell((along - to) / edge)));
    }

    /// <summary>Stands a collar around the neck.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="lining">The paint of its inside.</param>
    /// <param name="height">How tall it is behind.</param>
    /// <param name="lean">How far it leans outward at its upper edge.</param>
    /// <param name="gap">How far its ends are apart in front, in meters.</param>
    /// <param name="points">How much taller its ends in front are.</param>
    /// <param name="ease">How loosely it sits.</param>
    /// <returns>Its sheet, on which places along run from zero at the neck to one at its upper edge.</returns>
    public Sheet Collar(Paint paint, Paint lining, float height = 0.06f, float lean = 0.022f, float gap = 0.05f, float points = 0, float ease = 0.012f)
    {
        float foot = Measures.Collar - 0.002f;
        float open = gap * 0.5f / Girth(foot, ease);
        Limb collar = new(
            (along, turn, extra) =>
            {
                Vector3 at = fit.Body.Trunk.At(foot, turn, ease);
                Vector3 outward = new Vector3(MathF.Sin(turn * MathF.Tau), 0, MathF.Cos(turn * MathF.Tau));
                float ahead = MathF.Pow(MathF.Max(MathF.Cos(turn * MathF.Tau), 0), 3);
                return at + (Vector3.Up * along * (height + (points * ahead) + (0.012f * MathF.Max(-MathF.Cos(turn * MathF.Tau), 0)))) + (outward * ((lean * MathF.Pow(along, 1.3f) * (1 + (0.5f * ahead))) + extra)) + (Vector3.Back * 0.012f * along * ahead);
            },
            (along, _) => Bind.To(BodyBone.UpperChest).Mix(Bind.To(BodyBone.Neck), 0.35f * along));
        fit.Surround(foot + height, turn => collar.At(1, turn));
        Sheet sheet = fit.Sculpt.Wrap(new Shell(collar, 0, 1, 4, 28, paint) { Span = _ => (open, 1 - open), Thickness = 0.007f, Lining = lining });
        return sheet.Light((_, along, _) => -0.4f * Mathf.SmoothStep(0.45f, 0, along));
    }

    /// <summary>Lays a collar of cloth down flat over the shoulders: a small round one, or a wide square one as sailors wear it.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="lining">The paint of its underside.</param>
    /// <param name="inner">How far below the root of the neck its upper edge is, by how far around from the middle of the front, from zero to a half behind.</param>
    /// <param name="outer">How far below the root of the neck its lower edge is, measured the same way.</param>
    /// <param name="gap">How far its ends are apart in front, in meters.</param>
    /// <param name="ease">How far it stands off what is worn beneath it. Its upper edge lies closer.</param>
    /// <param name="lift">How much further it stands off on top of the shoulders, where it lies over the sleeves.</param>
    /// <param name="stripes">The stripes that run along its lower edge: the paint of each, and from where to where it reaches, in meters from the edge.</param>
    /// <returns>Its sheet, on which places along run from zero at its upper edge to one at its lower edge.</returns>
    public Sheet Spread(Paint paint, Paint lining, Profile inner, Profile outer, float gap = 0.01f, float ease = 0.008f, float lift = 0.01f, params (Paint Paint, float From, float To)[] stripes)
    {
        Limb trunk = Trunk;
        float open = gap * 0.5f / Girth(Measures.Collar - 0.03f, ease);
        float Aside(float turn)
            => MathF.Abs(turn - MathF.Round(turn));
        float Edge(float turn)
            => Measures.Collar - outer[Aside(turn)];
        float Height(float along, float turn)
            => Mathf.Lerp(Measures.Collar - inner[Aside(turn)], Edge(turn), along);
        Limb spread = new(
            (along, turn, extra) =>
            {
                float height = Height(along, turn);
                Vector3 around = trunk.At(height, turn + 0.01f) - trunk.At(height, turn - 0.01f);
                Vector3 upward = trunk.At(height + 0.006f, turn) - trunk.At(height - 0.006f, turn);
                float top = Mathf.SmoothStep(0.5f, 0.85f, MathF.Abs(MathF.Sin(turn * MathF.Tau))) * Mathf.SmoothStep(0.1f, 0.7f, along);
                float loose = ease * (0.3f + (0.7f * Mathf.SmoothStep(0, 0.4f, along)));
                return trunk.At(height, turn) + (around.Cross(upward).Normalized() * (Worn(height, turn) + loose + (lift * top) + extra));
            },
            (along, turn) => trunk.Bind(Height(along, turn), turn));
        fit.Surround(Measures.Collar + 0.004f, turn => spread.At(0.3f, turn));
        Sheet sheet = fit.Sculpt.Wrap(new Shell(spread, 0, 1, 8, 72, paint) { Span = _ => (open, 1 - open), Thickness = 0.005f, Lining = lining });

        // The lower edge runs up and down, so how far a place is from it is measured to the nearest of some places along it.
        float Inside(float along, float turn)
        {
            float height = Height(along, turn);
            float girth = Girth(MathF.Min(height, Measures.Collar - 0.05f), ease);
            return Enumerable.Range(-10, 21).Select(step => step * 0.004f).Min(aside => new Vector2(aside * girth, height - Edge(turn + aside)).Length());
        }

        foreach ((Paint stripe, float from, float to) in stripes)
        {
            sheet.Cover(stripe, (_, along, turn) => MathF.Min(Inside(along, turn) - from, to - Inside(along, turn)));
        }

        return sheet.Light((_, along, turn) => (-0.3f * Mathf.SmoothStep(0.35f, 0, along)) - (0.4f * Bell(Inside(along, turn) / 0.0025f)));
    }

    /// <summary>Lays a hood down on the shoulders: flat over the collar bones in front, and behind a sack of cloth that hangs down to a point.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="lining">The paint of its inside.</param>
    /// <param name="size">How large it is, where one is the usual.</param>
    /// <param name="gap">How far its ends are apart in front, in meters.</param>
    /// <returns>Its sheet, on which places along run from zero inside at the neck over the fold to one at its lower edge.</returns>
    public Sheet Hood(Paint paint, Paint lining, float size = 1, float gap = 0.07f)
    {
        float foot = Measures.Collar - 0.004f;
        float open = gap * 0.5f / Girth(foot, 0.01f);
        float beneath = Worn(foot - 0.03f);
        Limb hood = new(
            (along, turn, extra) =>
            {
                float behind = 0.5f - (0.5f * MathF.Cos(turn * MathF.Tau));
                float sack = Mathf.SmoothStep(0.42f, 0.95f, behind);
                float point = MathF.Exp(-MathF.Pow((Mathf.PosMod(turn, 1) - 0.5f) / 0.1f, 2));
                float wide = size * Mathf.Lerp(0.052f, 0.078f, sack);
                float drop = size * (Mathf.Lerp(0.034f, 0.108f, sack) + (0.034f * point));
                float rise = size * Mathf.Lerp(0.014f, 0.042f, sack);
                Vector3 at = fit.Body.Trunk.At(foot, turn, 0.006f);
                Vector3 outward = new Vector3(MathF.Sin(turn * MathF.Tau), 0, MathF.Cos(turn * MathF.Tau) * 1.1f).Normalized();
                float share = Math.Clamp((along - 0.3f) / 0.7f, 0, 1);
                float inside = Math.Clamp(1 - (along / 0.3f), 0, 1);
                float over = MathF.Sin(share * MathF.PI * 0.5f);
                float lift = along < 0.3f ? rise * MathF.Cos(inside * MathF.PI * 0.5f) : (rise * MathF.Cos(share * MathF.PI * 0.5f)) - (drop * MathF.Pow(share, 1.7f)) + (0.022f * size * sack * MathF.Sin(share * MathF.PI));
                float reach = along < 0.3f ? -0.008f * inside : (wide * over * (1 - (0.24f * sack * share * share))) + (beneath * share);
                return at + (outward * (reach + (extra * (along < 0.3f ? -1 : 0.4f + (0.6f * share))))) + (Vector3.Up * (lift + (along < 0.3f ? 0 : extra * (1 - share)))) + (Vector3.Up * 0.004f * MathF.Sin(turn * 41) * share);
            },
            (_, _) => Bind.To(BodyBone.UpperChest));
        fit.Surround(foot + (0.03f * size), turn => hood.At(0.9f, turn));
        Sheet sheet = fit.Sculpt.Wrap(new Shell(hood, 0, 1, 16, 44, paint) { Span = _ => (open, 1 - open), Thickness = 0.006f, Lining = lining });
        sheet.Cover(lining, (_, along, _) => (0.27f - along) * sheet.Pace);
        sheet.Light((_, along, _) => (-0.75f * Mathf.SmoothStep(0.27f, 0.05f, along)) + (0.24f * Bell((along - 0.42f) / 0.1f)) - (0.4f * Mathf.SmoothStep(0.72f, 1, along)));

        foreach ((float turn, float strength) in new[] { (0.14f, 0.4f), (0.24f, -0.4f), (0.36f, 0.45f), (0.45f, -0.4f), (0.55f, -0.4f), (0.64f, 0.45f), (0.76f, 0.4f), (0.86f, -0.4f) })
        {
            sheet.Crease(turn, new Vector2(0.02f * MathF.Sign(turn - 0.5f), 0.38f), new Vector2(-0.03f * MathF.Sign(turn - 0.5f), 1.04f), 0.015f, strength, 0.01f);
        }

        return sheet;
    }

    /// <summary>Covers the arms with sleeves.</summary>
    /// <param name="paint">Their paint.</param>
    /// <param name="to">Where along the arm they end.</param>
    /// <param name="ease">How loosely they sit.</param>
    /// <param name="flare">How much wider they are at their end.</param>
    /// <param name="lining">The paint of their inside.</param>
    /// <param name="bag">How much they balloon in the middle.</param>
    /// <returns>The sheet of both, on which places along are shares of the arm and the way around starts on top and goes on to the front.</returns>
    public Sheet Sleeves(Paint paint, float to = 0.95f, float ease = 0.01f, float flare = 0, Paint? lining = null, float bag = 0)
    {
        Sheet? sheet = null;
        float Wide(float along)
            => (ease * Mathf.SmoothStep(root, 0.02f, along)) + (flare * MathF.Pow(Math.Clamp((along - (to - 0.35f)) / 0.35f, 0, 1), 1.3f)) + (bag * MathF.Pow(MathF.Max(MathF.Sin(MathF.PI * Math.Clamp(along / to, 0, 1)), 0), 1.5f));

        foreach (int side in both)
        {
            Limb arm = fit.Body.Arm(side);
            sheet = fit.Sculpt.Wrap(new Shell(flare > 0.05f ? Bell(arm, side, to, Wide) : arm, root, to, Math.Max((int)MathF.Round((to - root) * 24), 4), 18, paint)
            {
                Sheet = sheet,
                Thickness = 0.006f,
                Lining = lining,
                Ease = (along, _) => Wide(along)
            });
        }

        sleeves.Add((root, to - under));
        float elbow = fit.Body.Elbow;
        float loose = 0.5f + MathF.Min((ease + flare + bag) * 22, 0.7f);
        sheet!.Dab(0.16f, 0.1f, new Vector2(0, (to * 0.45f) + 0.04f), new Vector2(0.05f, to * 0.6f));
        sheet.Rumple(0.36f, new Vector2(0, 0.06f), new Vector2(0.02f, 0.07f), 3, 0.09f, 0.7f, 0.4f * loose);

        if (to > elbow + 0.1f)
        {
            sheet.Rumple(0.25f, new Vector2(0, elbow), new Vector2(0.02f, 0.09f), 5, 0.085f, 0.15f, 0.5f * loose);
            sheet.Rumple(-0.2f, new Vector2(0, elbow), new Vector2(0.02f, 0.07f), 3, 0.06f, -0.2f, 0.35f * loose);
            sheet.Rumple(0.2f, new Vector2(0, (elbow + to) * 0.5f), new Vector2(0.05f, 0.1f), 3, 0.08f, -0.5f, 0.3f * loose);
        }

        return sheet;
    }

    /// <summary>Covers the forearms with gloves, bracers or wraps, and the hands with them.</summary>
    /// <param name="paint">Their paint.</param>
    /// <param name="from">Where along the arm they start.</param>
    /// <param name="hand">The paint of the hand, or null for the skin.</param>
    /// <param name="fingers">The paint of the fingers, or null for the skin.</param>
    /// <param name="ease">How loosely they sit.</param>
    /// <param name="flare">How far their upper edge stands off the arm.</param>
    /// <param name="details">Goes on painting the back of the hand, or null for nothing more.</param>
    /// <returns>The sheet of what is on the forearms.</returns>
    public Sheet Gloves(Paint paint, float from = 0.93f, Paint? hand = null, Paint? fingers = null, float ease = 0.004f, float flare = 0, Action<Sheet>? details = null)
    {
        Sheet? sheet = null;

        foreach (int side in new[] { 1, -1 })
        {
            sheet = fit.Sculpt.Wrap(new Shell(fit.Body.Arm(side), from, 1.02f, Math.Max((int)MathF.Round((1.02f - from) * 26), 3), 18, paint)
            {
                Sheet = sheet,
                Thickness = 0.005f,
                Lining = fit.Dark,
                Ease = (along, _) => ease + (flare * (1 - Mathf.SmoothStep(from, from + 0.2f, along)))
            });
        }

        sleeves.Add((from + 0.04f, 1.03f));
        palm = hand;
        digits = fingers;
        stitch = details;
        return sheet!.Light((_, along, _) => -0.35f * Bell((along - 0.985f) / 0.03f));
    }

    /// <summary>Covers the hips and the legs with trousers, both legs of which meet in a seam.</summary>
    /// <param name="paint">Their paint.</param>
    /// <param name="to">Where along the leg they end.</param>
    /// <param name="cut">How loosely they sit at each place along the leg, where less than zero is above the joint of the hip. On the inside, where the other leg is, they sit half as loosely.</param>
    /// <param name="lining">The paint of their inside.</param>
    /// <param name="waist">How high they reach, or null for up to the belt.</param>
    /// <returns>The sheet of both legs, on which places along are shares of the leg and the way around starts in front and goes on to the outside.</returns>
    public Sheet Trousers(Paint paint, float to, Profile cut, Paint? lining = null, float? waist = null)
    {
        Sheet? sheet = null;
        float from = fit.Body.LegAt((waist ?? Measures.Belt) + 0.006f);
        bool isLong = to > fit.Body.Knee + 0.1f;

        foreach (int side in new[] { 1, -1 })
        {
            // The hem stays with the shin while the foot turns inside it.
            Limb leg = fit.Body.Leg(side);
            sheet = fit.Sculpt.Wrap(new Shell(new Limb(leg.At, (along, turn) => leg.Bind(MathF.Min(along, 0.94f), turn)), from, to, (int)MathF.Round((to - from) * 34), 24, paint)
            {
                Sheet = sheet,
                Thickness = 0.005f,
                Lining = lining,
                Ease = (along, turn) => MathF.Max(cut[along] * (1 - (0.5f * MathF.Max(-MathF.Sin(turn * MathF.Tau), 0))), 0.006f)
            });
        }

        hose.Add((-0.3f, to - under));
        baggy = MathF.Max(baggy, new[] { 0.25f, 0.4f, 0.55f, 0.7f }.Where(along => along < to).Select(along => cut[along]).DefaultIfEmpty(0).Max());
        worn.Add((Measures.Crotch, (waist ?? Measures.Belt) + 0.006f, height => MathF.Max(cut[fit.Body.LegAt(height)], 0.006f) - Clear(height), null));
        float crotch = fit.Body.LegAt(Measures.Crotch);
        float knee = fit.Body.Knee;
        float loose = 0.45f + MathF.Min(cut[(knee + 0.1f) * (isLong ? 1 : 0.6f)] * 12, 0.75f);

        // Light runs down the middle of each leg, and cloth gathers where the legs meet, at the knees and above the hem.
        sheet!.Dab(0.2f, 0.06f, new Vector2(0, MathF.Min(to, 0.9f) * 0.42f), new Vector2(0.07f, MathF.Min(to, 0.9f) * 0.62f));
        sheet.Light((_, along, turn) => -0.42f * Bell((Mathf.PosMod(turn, 1) - 0.76f) / 0.12f) * Mathf.SmoothStep(crotch + 0.01f, crotch + 0.12f, along));
        sheet.Dab(-0.2f, -0.03f, new Vector2(0, crotch + 0.02f), new Vector2(0.03f, 0.06f));
        sheet.Crease(0, new Vector2(0.004f, crotch - 0.015f), new Vector2(0.1f, crotch - 0.055f), 0.011f, -0.4f * loose, 0.006f);
        sheet.Crease(0, new Vector2(0.002f, crotch + 0.012f), new Vector2(0.115f, crotch + 0.0f), 0.013f, -0.45f * loose, 0.008f);
        sheet.Crease(0.06f, new Vector2(-0.05f, crotch + 0.05f), new Vector2(0.07f, crotch + 0.075f), 0.014f, 0.32f * loose, 0.01f);
        sheet.Dab(0.14f, 0.42f, new Vector2(0, 0.02f), new Vector2(0.06f, 0.09f)).Dab(-0.35f, 0.44f, new Vector2(0, crotch + 0.035f), new Vector2(0.07f, 0.035f));

        if (isLong)
        {
            sheet.Rumple(0.02f, new Vector2(0, knee + 0.02f), new Vector2(0.03f, 0.06f), 3, 0.12f, 0.2f, 0.36f * loose, 0.017f);
            sheet.Rumple(0.5f, new Vector2(0, knee), new Vector2(0.02f, 0.06f), 4, 0.12f, 0, 0.42f * loose, 0.015f);
            sheet.Rumple(0.12f, new Vector2(0, (knee + to) * 0.5f + 0.02f), new Vector2(0.04f, 0.11f), 3, 0.17f, -0.6f, 0.32f * loose, 0.021f);
            sheet.Rumple(-0.3f, new Vector2(0, (knee + to) * 0.5f), new Vector2(0.03f, 0.1f), 2, 0.15f, 0.55f, 0.28f * loose, 0.02f);
        }

        if (to > 0.8f)
        {
            sheet.Rumple(0, new Vector2(0, to - 0.09f), new Vector2(0.07f, 0.045f), 3, 0.16f, 0.12f, 0.36f * loose, 0.017f);
            sheet.Rumple(0.5f, new Vector2(0, to - 0.08f), new Vector2(0.07f, 0.045f), 3, 0.16f, -0.12f, 0.34f * loose, 0.017f);
        }

        return sheet;
    }

    /// <summary>Pulls hose over the legs that lies close to the skin: stockings, wraps, the shafts of boots.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="from">Where along the leg it starts.</param>
    /// <param name="to">Where along the leg it ends.</param>
    /// <param name="ease">How loosely it sits.</param>
    /// <param name="flare">How far its upper edge stands off the leg.</param>
    /// <param name="lining">The paint of its inside.</param>
    /// <returns>The sheet of both legs, on which places along are shares of the leg.</returns>
    public Sheet Hose(Paint paint, float from, float to = 1, float ease = 0.004f, float flare = 0, Paint? lining = null)
    {
        Sheet? sheet = null;
        float end = to >= 1 ? to + 0.04f : to;

        foreach (int side in new[] { 1, -1 })
        {
            sheet = fit.Sculpt.Wrap(new Shell(fit.Body.Leg(side), from, end, Math.Max((int)MathF.Round((to - from) * 32), 3), 22, paint)
            {
                Sheet = sheet,
                Thickness = 0.006f,
                Lining = lining ?? fit.Dark,
                Ease = (along, _) => ease + (flare * MathF.Pow(1 - Math.Clamp((along - from) / 0.16f, 0, 1), 1.4f))
            });
        }

        hose.Add((from + 0.03f, end));
        return sheet!.Dab(0.16f, 0.03f, new Vector2(0, (from + to) * 0.5f), new Vector2(0.03f, (to - from) * 0.5f));
    }

    /// <summary>Puts shoes on the feet, with thick soles.</summary>
    /// <param name="paint">Their paint.</param>
    /// <param name="sole">The paint of the soles.</param>
    /// <param name="height">How high above the ground they end at the ankle.</param>
    /// <param name="bulk">How heavy they are, where one is the usual.</param>
    /// <param name="tread">How thick the soles are.</param>
    /// <param name="mouth">How much wider than the ankle they are where they end.</param>
    /// <returns>
    /// The sheet of the uppers, on which places along run from zero at the sole to one at the ankle and the way around starts at the
    /// toes and goes on to the outside, and the sheet of the sides of the soles, which runs from zero at the ground to one.
    /// </returns>
    public (Sheet Upper, Sheet Sole) Shoes(Paint paint, Paint sole, float height = 0.13f, float bulk = 1, float tread = 0.042f, float mouth = 0.012f)
    {
        Sheet? upper = null;
        Sheet? rubber = null;
        Vector2 feet = Measures.Feet;
        float length = 0.35f * feet.X * (0.75f + (0.25f * bulk));
        float box = 0.055f * MathF.Sqrt(feet.Y) * bulk;
        Profile wide = new((0, 0), (0.02f, 0.024f), (0.09f, 0.043f), (0.25f, 0.05f), (0.42f, 0.052f), (0.66f, 0.066f), (0.82f, 0.063f), (0.93f, 0.047f), (0.985f, 0.022f), (1, 0));

        foreach (int side in new[] { 1, -1 })
        {
            Vector3 ankle = fit.Body.Joint(BodyBone.LeftFoot, side);
            Vector3 ball = fit.Body.Joint(BodyBone.LeftToes, side);
            Bind foot = Bind.To(fit.Body.Bone(BodyBone.LeftFoot, side));
            Bind toes = Bind.To(fit.Body.Bone(BodyBone.LeftToes, side));
            float heel = ankle.Z - (0.082f * feet.X * bulk);

            Vector3 Outline(float turn, float grow)
            {
                float angle = turn * MathF.Tau;
                float share = 0.5f + (0.5f * MathF.Cos(angle));
                float across = MathF.Sin(angle);
                float half = (wide[share] * feet.Y * bulk) + (grow * MathF.Min(1, MathF.Abs(across) * 3));
                float aside = (across >= 0 ? 1.04f : -0.95f) * half * MathF.Min(1, MathF.Abs(across) * 60);
                return new Vector3(ankle.X + (side * (aside - (0.009f * share * share * feet.Y))), 0, heel - grow + (share * (length + (2 * grow))));
            }

            Bind Follows(float z)
                => foot.Mix(toes, Mathf.SmoothStep(ball.Z - 0.035f, ball.Z + 0.03f, z));

            Limb shoe = new(
                (along, turn, ease) =>
                {
                    float angle = turn * MathF.Tau;
                    Vector3 edge = Outline(turn, ease);
                    Vector3 rim = ankle + new Vector3(side * MathF.Sin(angle) * (Measures.Leg[1] + mouth + ease), 0, 0.006f + (MathF.Cos(angle) * ((Measures.Leg[1] * 1.12f) + mouth + ease)));
                    float wall = Math.Clamp(along / 0.4f, 0, 1);
                    float slope = Math.Clamp((along - 0.4f) / 0.6f, 0, 1);
                    float inward = (0.11f * (1 - MathF.Cos(wall * MathF.PI * 0.5f))) - (0.03f * MathF.Sin(wall * MathF.PI)) + (0.89f * MathF.Pow(slope, 0.86f));
                    float up = tread - 0.004f + (box * MathF.Sin(wall * MathF.PI * 0.5f)) + ((height - tread - box) * MathF.Pow(slope, 1.35f));
                    return new Vector3(Mathf.Lerp(edge.X, rim.X, inward), up, Mathf.Lerp(edge.Z, rim.Z, inward));
                },
                (along, turn) => Follows(Mathf.Lerp(Outline(turn, 0).Z, ankle.Z, MathF.Pow(along, 1.5f))));
            Limb slab = new((along, turn, ease) => Outline(turn, 0.005f + (0.004f * MathF.Sin(along * MathF.PI)) + ease) with { Y = along * tread }, (_, turn) => Follows(Outline(turn, 0).Z));
            upper = fit.Sculpt.Wrap(new Shell(shoe, 0, 1, 14, 30, paint) { Sheet = upper, Thickness = 0.006f, Lining = fit.Dark });
            rubber = fit.Sculpt.Wrap(new Shell(slab, 0, 1, 3, 30, sole) { Sheet = rubber, IsClosedAtStart = true, IsClosedAtEnd = true, Lining = sole.Lit(-0.3f) });
        }

        hose.Add((fit.Body.LegAt(height), 1.1f));
        upper!.Light((_, along, _) => (0.2f * Bell((along - 0.4f) / 0.12f)) - (0.45f * Bell(along / 0.07f)) - (0.2f * Mathf.SmoothStep(0.75f, 1, along)));
        rubber!.Light((_, along, _) => (0.25f * Bell((along - 0.88f) / 0.1f)) - (0.5f * Bell(along / 0.2f)) - (0.35f * Bell((along - 0.7f) / 0.05f)));
        return (upper, rubber);
    }

    /// <summary>Hangs a skirt, the tails of a coat or a kilt from the hips, which swings and lies on the legs as they move. One that ends above the legs, such as the plates of an armor, stays as it is.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="lining">The paint of its inside.</param>
    /// <param name="top">How high it starts.</param>
    /// <param name="hem">How high its lower edge is.</param>
    /// <param name="flare">How much wider than the hips it is at the hem.</param>
    /// <param name="gap">How far it stands open in front at its top and at its hem, as shares of the way around, or null for a closed skirt.</param>
    /// <param name="pleats">How many folds run down it; zero for smooth cloth.</param>
    /// <param name="ease">How far it stands off what is worn beneath it at the top.</param>
    /// <param name="fall">Gets how much lower the hem is at a place around it, or null for a level one.</param>
    /// <param name="reach">For an apron, which covers the front alone: how far it reaches to either side at its top and at its hem, as shares of the way around. Null for one that hangs all around.</param>
    /// <param name="isFull">Whether it has room for a leg that goes back, for a closed one that covers the thighs.</param>
    /// <returns>Its sheet, on which places along run from zero at the top to one at the hem.</returns>
    public Sheet Skirt(Paint paint, Paint lining, float top, float hem, float flare = 0.06f, (float Top, float Hem)? gap = null, int pleats = 0, float ease = 0.01f, Func<float, float>? fall = null, (float Top, float Hem)? reach = null, bool isFull = false)
    {
        float off = Worn(top) + ease;
        Profile beneath = Beneath(hem, top);
        float Loose(float height, float along)
            => MathF.Max(beneath[height], off + (flare * MathF.Pow(along, 0.8f)));
        float Low(float turn)
            => hem - (fall?.Invoke(turn) ?? 0);

        // Behind a leg that goes back a skirt needs some room.
        float Full(float along, float turn)
            => isFull ? 0.034f * along * MathF.Max(-MathF.Cos(turn * MathF.Tau), 0) : 0;
        Vector3 At(float height, float turn, float extra)
        {
            float along = Mathf.InverseLerp(top, Low(turn), height);
            return Trunk.At(height, turn, Loose(height, along) + Full(along, turn) + extra);
        }

        bool isFirm = hem >= Measures.Crotch;

        if (!isFirm)
        {
            float edge = gap is { } apart ? (apart.Top + apart.Hem) * 0.5f : 0;
            Hang(top, Low, reach is { } wide ? (-wide.Hem, wide.Hem) : (edge, 1 - edge), (height, turn) => At(height, turn, 0), gap is null ? 0.14f : 0.26f);
        }

        Limb drape = new(
            (along, turn, extra) => At(Mathf.Lerp(top, Low(turn), along), turn, extra),
            (along, turn) => isFirm ? Firm(Mathf.Lerp(top, Low(turn), along), turn) : Trunk.Bind(Mathf.Lerp(top, Low(turn), along), turn));
        Sheet sheet = fit.Sculpt.Wrap(new Shell(drape, 0, 1, Math.Max((int)MathF.Round((top - hem) / 0.03f), 4), pleats > 0 ? pleats * 5 : isFull ? around * 2 : around, paint)
        {
            Ease = pleats > 0 ? (along, turn) => 0.013f * MathF.Pow(along, 0.7f) * MathF.Cos(turn * MathF.Tau * pleats) : null,
            Span = reach is { } front ? along => (-Mathf.Lerp(front.Top, front.Hem, along), Mathf.Lerp(front.Top, front.Hem, along)) : gap is { } open ? along => (Mathf.Lerp(open.Top, open.Hem, along), 1 - Mathf.Lerp(open.Top, open.Hem, along)) : null,
            Thickness = 0.007f,
            Lining = lining
        });
        worn.Add((hem, top, height => Loose(height, Math.Clamp((top - height) / (top - hem), 0, 1)), null));

        if (pleats > 0)
        {
            sheet.Light((_, along, turn) => 0.34f * Mathf.SmoothStep(0, 0.4f, along) * MathF.Cos(turn * MathF.Tau * pleats));
            return sheet.Shadow(0, 0.22f, 0.35f);
        }

        // Cloth that hangs falls in long soft folds.
        foreach ((float turn, float strength) in new[] { (0.12f, 0.3f), (0.2f, -0.34f), (0.31f, 0.34f), (0.41f, -0.3f), (0.5f, 0.3f), (0.6f, 0.3f), (0.7f, -0.34f), (0.8f, 0.34f), (0.89f, -0.3f) })
        {
            sheet.Crease(turn, new Vector2(0, 0.1f), new Vector2(0.02f * MathF.Sign(strength), 1.05f), 0.02f, strength, 0.012f);
        }

        return sheet.Shadow(0, 0.2f, 0.4f);
    }

    /// <summary>Hangs a flat panel of cloth from the waist, in front, behind or at the side.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="lining">The paint of its inside.</param>
    /// <param name="top">How high it starts.</param>
    /// <param name="hem">How high its lower edge is.</param>
    /// <param name="middle">Where around the trunk its middle is.</param>
    /// <param name="width">How wide it is at the top and at its lower edge, in meters.</param>
    /// <param name="ease">How far it stands off what is worn beneath it at the top.</param>
    /// <param name="flare">How much further it stands off at its lower edge.</param>
    /// <param name="point">How much lower its middle hangs than its corners.</param>
    /// <returns>Its sheet, on which places along run from zero at the top to one at its lower edge.</returns>
    public Sheet Panel(Paint paint, Paint lining, float top, float hem, float middle, Vector2 width, float ease = 0.012f, float flare = 0.03f, float point = 0)
    {
        float off = Worn(top) + ease;
        float girth = Girth(Measures.Crotch + 0.06f, off + (flare * 0.6f) + 0.03f);
        float Low(float turn, float along)
            => hem - (point * (1 - (MathF.Abs(turn - middle) * girth * 2 / Mathf.Lerp(width.X, width.Y, along))));
        float side = Mathf.Lerp(width.X, width.Y, 0.7f) * 0.5f / girth;
        Profile beneath = Beneath(hem - point, top);
        float Off(float height)
            => MathF.Max(beneath[height] + (0.4f * ease), off + (flare * MathF.Pow(Math.Clamp((top - height) / (top - hem), 0, 1), 0.8f)));
        Hang(top, turn => Low(turn, 1), (middle - side, middle + side), (height, turn) => Trunk.At(height, turn, Off(height)), 0.3f, 0.085f);
        Limb drape = new(
            (along, turn, extra) => Trunk.At(Mathf.Lerp(top, Low(turn, along), along), turn, Off(Mathf.Lerp(top, Low(turn, along), along)) + extra),
            (along, turn) => Trunk.Bind(Mathf.Lerp(top, Low(turn, along), along), turn));
        Sheet sheet = fit.Sculpt.Wrap(new Shell(drape, 0, 1, Math.Max((int)MathF.Round((top - hem) / 0.035f), 3), 8, paint)
        {
            Span = along =>
            {
                float half = Mathf.Lerp(width.X, width.Y, along) * 0.5f / girth;
                return (middle - half, middle + half);
            },
            Thickness = 0.007f,
            Lining = lining
        });
        return sheet.Shadow(0, 0.2f, 0.4f).Crease(middle, new Vector2(-0.012f, 0.15f), new Vector2(-0.02f, 1), 0.02f, 0.3f, 0.01f).Crease(middle, new Vector2(0.03f, 0.25f), new Vector2(0.036f, 1), 0.016f, -0.28f, 0.01f);
    }

    /// <summary>Lays a raised piece onto an arm, a leg or the trunk: a plate, a guard, a pocket that stands out.</summary>
    /// <param name="limb">What it lies on.</param>
    /// <param name="paint">Its paint.</param>
    /// <param name="along">Where along the limb it starts and ends.</param>
    /// <param name="turn">Where around the limb its middle is.</param>
    /// <param name="half">How far around it reaches to either side, as a share of the way around.</param>
    /// <param name="ease">How far it stands off the limb.</param>
    /// <param name="thickness">How thick it is.</param>
    /// <param name="point">How much narrower it is at its end, from zero to one.</param>
    /// <param name="shared">A sheet to share, for the other one of a pair.</param>
    /// <returns>Its sheet, on which places along are those of the limb.</returns>
    public Sheet Patch(Limb limb, Paint paint, (float From, float To) along, float turn, float half, float ease, float thickness = 0.01f, float point = 0, Sheet? shared = null)
        => fit.Sculpt.Wrap(new Shell(limb, along.From, along.To, 7, 10, paint)
        {
            Sheet = shared,
            Span = at =>
            {
                float share = Math.Clamp((at - along.From) / (along.To - along.From), 0, 1);
                float round = MathF.Pow(MathF.Max(1 - MathF.Pow(MathF.Abs((2 * share) - 1), 6), 0), 0.4f);
                float reach = half * (1 - (point * share * share)) * (0.8f + (0.2f * round));
                return (turn - reach, turn + reach);
            },
            Ease = (at, across) => ease - (0.35f * thickness * (MathF.Pow(MathF.Abs((2 * Mathf.InverseLerp(along.From, along.To, at)) - 1), 4) + MathF.Pow(MathF.Min(MathF.Abs(across - turn) / half, 1), 4))),
            Thickness = thickness
        });

    /// <summary>Sets plates onto the shoulders, or pads, each of which can lie over the next one down the arm.</summary>
    /// <param name="paint">Their paint.</param>
    /// <param name="from">Where along the arm they start.</param>
    /// <param name="to">Where along the arm they end.</param>
    /// <param name="ease">How far they stand off the arm at their end.</param>
    /// <param name="reach">How far around the arm they reach to either side, as a share of the way around.</param>
    /// <param name="sides">The arms that wear one: one for the left, minus one for the right.</param>
    /// <returns>The sheet of all of them, on which places along are shares of the arm.</returns>
    public Sheet Pauldrons(Paint paint, float from, float to, float ease = 0.034f, float reach = 0.29f, params int[] sides)
    {
        Sheet? sheet = null;

        foreach (int side in sides.Length == 0 ? [1, -1] : sides)
        {
            sheet = fit.Sculpt.Wrap(new Shell(fit.Body.Arm(side), from, to, 8, 18, paint)
            {
                Sheet = sheet,
                Span = along => (-reach * (1 - (0.25f * Mathf.InverseLerp(to, from, along))), reach * (1 - (0.25f * Mathf.InverseLerp(to, from, along)))),
                Ease = (along, _) => 0.012f + (ease * MathF.Pow(Mathf.InverseLerp(from, to, along), 0.7f)),
                Thickness = 0.009f
            });
        }

        return sheet!.Dab(0.3f, 0, new Vector2(0, Mathf.Lerp(from, to, 0.55f)), new Vector2(0.05f, (to - from) * 0.4f));
    }

    /// <summary>Hangs a cape from the shoulders that swings behind its wearer.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="lining">The paint of its inside.</param>
    /// <param name="length">How long it is.</param>
    /// <param name="width">How wide it is at the shoulders.</param>
    /// <param name="spread">How much wider it is at its lower edge.</param>
    /// <param name="aside">How far to the left its middle is, for a cape over one shoulder.</param>
    /// <param name="heft">How heavy its cloth is: the heavier, the closer it hangs to its wearer.</param>
    /// <returns>Its sheet, on which places along run from zero at the shoulders to one at its lower edge and the way around from its right edge at zero to its left edge at one.</returns>
    public Sheet Cape(Paint paint, Paint lining, float length = 0.6f, float width = 0.26f, float spread = 0.16f, float aside = 0, float heft = 1)
    {
        Vector3 top = new(aside, Measures.Collar - 0.03f, Measures.TrunkBack[Measures.Collar - 0.04f] - Worn(Measures.Collar - 0.1f, 0.5f) - 0.014f);
        int joints = Math.Max((int)MathF.Round(length / 0.17f), 2);
        int strips = 5;
        Vector3 fall = new Vector3(0, -1, -0.16f).Normalized();
        Vector3 At(float along, float turn, float ease)
        {
            float place = (2 * turn) - 1;
            float across = place * 0.5f * (width + (spread * along));
            float far = 2 * (aside + across) / (width + (spread * along));
            float wrap = 0.05f * MathF.Min(far * far, 1.7f) * (1 - (0.6f * along));
            float fold = 0.014f * along * MathF.Cos(place * MathF.PI * 3);
            float drop = 0.02f * (1 - (place * place)) * along;
            return top + (fall * ((length * along) + drop)) + (Vector3.Right * across) + (Vector3.Back * (wrap - (0.018f * MathF.Sin(MathF.PI * MathF.Min(along * 2.2f, 1) * 0.5f)) - fold - ease)) + (Vector3.Down * 0.03f * place * place * (1 - along));
        }

        Func<float, float, Bind> bind = fit.Sculpt.Drape([.. Enumerable.Range(0, strips).Select(strip => new SpringChain(BodyBone.UpperChest, [.. Enumerable.Range(0, joints + 1).Select(joint => At((float)joint / joints, (float)strip / (strips - 1), 0))], 0.5f * heft, 0.22f * MathF.Sqrt(heft), 0.35f * heft)
        {
            Air = 0.62f,
            Outward = Vector3.Forward,
            Minds = [.. fit.Body.Back, .. fit.Body.Legs, .. fit.Body.Arms],
            Room = 0.035f,
            Slack = 1.12f
        })]);
        Limb cloth = new(At, (along, turn) => bind(turn * (strips - 1), along));
        Sheet sheet = fit.Sculpt.Wrap(new Shell(cloth, 0, 1, joints * 4, 14, paint) { Span = _ => (0, 1), Thickness = 0.008f, Lining = lining, Fineness = 0.8f });

        foreach ((float turn, float strength) in new[] { (0.17f, 0.35f), (0.33f, -0.4f), (0.5f, 0.42f), (0.67f, 0.4f), (0.83f, -0.35f) })
        {
            sheet.Crease(turn, new Vector2(0, 0.08f), new Vector2(0, 1.04f), 0.026f, strength, 0.008f);
        }

        return sheet.Shadow(0, 0.18f, 0.4f);
    }

    /// <summary>Ties a strip of cloth to the body that trails behind its wearer: the end of a sash or a ribbon.</summary>
    /// <param name="paint">Its paint.</param>
    /// <param name="root">The bone it is tied to.</param>
    /// <param name="from">Where it is tied.</param>
    /// <param name="to">Where its end hangs at rest.</param>
    /// <param name="width">How wide it is.</param>
    /// <param name="facing">Which way its flat side faces, or null for backward.</param>
    /// <param name="notch">How deep a notch is cut into its end, or less than zero for a point.</param>
    /// <returns>Its sheet, on which places along run from zero where it is tied to one at its end and the way around across it.</returns>
    public Sheet Ribbon(Paint paint, BodyBone root, Vector3 from, Vector3 to, float width = 0.06f, Vector3? facing = null, float notch = 0.04f)
    {
        int joints = Math.Max((int)MathF.Round(from.DistanceTo(to) / 0.13f), 2);
        Func<float, Bind> bind = fit.Sculpt.Tail(new SpringChain(root, [.. Enumerable.Range(0, joints + 1).Select(joint => from.Lerp(to, (float)joint / joints))], 0.5f, 0.2f, 0.3f)
        {
            Air = 0.7f,
            Outward = new Vector3(to.X, 0, to.Z + 0.03f).Normalized(),
            Minds = [.. fit.Body.Back, .. fit.Body.Legs],
            Room = 0.045f
        });
        Vector3 way = (to - from).Normalized();
        Vector3 face = facing ?? Vector3.Forward;
        Vector3 side = way.Cross(face).Normalized();
        float length = from.DistanceTo(to);
        Limb strip = new(
            (along, turn, ease) =>
            {
                float place = (2 * turn) - 1;
                float end = 1 - (notch / length * (1 - MathF.Abs(place)));
                float wave = 0.006f * MathF.Sin((along * 7) + (place * 0.8f)) * along;
                return from.Lerp(to, along * end) + (side * place * width * 0.5f * (0.62f + (0.38f * MathF.Sqrt(along)))) + (face * (ease + wave));
            },
            (along, _) => bind(along));
        Sheet sheet = fit.Sculpt.Wrap(new Shell(strip, 0, 1, joints * 4, 4, paint) { Span = _ => (0, 1), Thickness = 0.005f });
        return sheet.Shadow(0, 0.3f, 0.5f).Crease(0.35f, new Vector2(0, 0), new Vector2(0, 1), width * 0.2f, 0.34f).Crease(0.7f, new Vector2(0, 0.1f), new Vector2(0, 1), width * 0.16f, -0.3f);
    }

    /// <summary>Builds as skin whatever the garments left bare, and the head and the hands.</summary>
    /// <param name="hasHead">Whether the head shows, which it does not inside a closed helmet.</param>
    public void Finish(bool hasHead = true)
    {
        if (hasHead)
        {
            anatomy.Head();
        }

        // A garment without a neckline ends at the root of the neck, a little higher behind than in front.
        foreach (Sheet sheet in necks.Where(sheet => !opened.Contains(sheet)).ToArray())
        {
            Open(sheet, (height, turn) => height - Measures.Collar - 0.028f + (0.006f * MathF.Cos(turn * MathF.Tau)), Measures.Collar);
        }

        foreach ((float from, float to) in Bare(sleeves, root, 1.02f))
        {
            anatomy.Arms(from, to);
        }

        foreach ((float from, float to) in Bare(hose, -0.09f, 1.02f))
        {
            anatomy.Legs(from, to);
        }

        (Sheet back, Sheet _) = anatomy.Hands(palm ?? fit.Skin, digits ?? fit.Skin);
        stitch?.Invoke(back);
    }

    /// <summary>Gets how far it is once around the trunk.</summary>
    /// <param name="height">How high above the ground.</param>
    /// <param name="ease">How far off the trunk.</param>
    /// <returns>The distance in meters.</returns>
    public float Girth(float height, float ease = 0)
        => MathF.PI * 1.04f * (Measures.TrunkWide[height] + ((Measures.TrunkFront[height] - Measures.TrunkBack[height]) * 0.5f) + (2 * ease));

    // Bares the skin above the edge of a garment on the trunk.
    private void Open(Sheet sheet, Func<float, float, float> inside, float low, Paint? trim = null, float border = 0)
    {
        opened.Add(sheet);
        (float From, float To) reach = (low, float.PositiveInfinity);

        if (trim is { } edge)
        {
            sheet.Cover(edge, (_, along, turn) => inside(along, turn) + border, along: reach);
        }

        sheet.Light((_, along, turn) => -0.55f * Bell((inside(along, turn) + (trim is null ? 0 : border)) / 0.0035f), along: reach);
        sheet.Cover(fit.Skin, (_, along, turn) => inside(along, turn), along: reach);
        sheet.Light((_, along, turn) => -0.4f * Bell(inside(along, turn) / 0.005f), along: reach);
        anatomy.Neck(sheet, inside);
    }

    // How far off the trunk a garment has to be to lie clear of everything beneath it, measured once so that it need not be asked for every corner.
    private Profile Beneath(float low, float high)
        => new([.. Enumerable.Range(0, 17).Select(step => Mathf.Lerp(low, high, step / 16f)).Select(height => (height, MathF.Max(Worn(height), 0) + 0.008f))]);

    // The stretches nothing covers, each reaching a little way under the garments beside it.
    private List<(float From, float To)> Bare(List<(float From, float To)> covered, float start, float end)
    {
        List<(float From, float To)> bare = [];
        float at = start;

        foreach ((float from, float to) in covered.OrderBy(stretch => stretch.From))
        {
            if (from > at + 0.01f)
            {
                bare.Add((at, from + 0.02f));
            }

            at = MathF.Max(at, to);
        }

        if (at < end - 0.01f)
        {
            bare.Add((at, end));
        }

        return bare;
    }

    // Light and folds every garment on the trunk has: the chest catches the light, cloth is drawn to the arms and gathers at the waist.
    private Sheet Draped(Sheet sheet, float hem)
    {
        float bust = Measures.Bust;
        float waist = Measures.Waist;
        sheet.Dab(0.16f, 0, new Vector2(0, bust + 0.02f), new Vector2(0.13f, 0.13f)).Dab(0.14f, 0.5f, new Vector2(0, bust + 0.03f), new Vector2(0.13f, 0.14f));

        foreach ((int side, float anchor) in fronts)
        {
            if (fit.Body.IsFemale)
            {
                float aside = Measures.Breast.Aside + 0.004f;
                sheet.Dab(0.2f, anchor, new Vector2(side * aside, bust + 0.016f), new Vector2(0.05f, 0.05f));
                sheet.Dab(-0.36f, anchor, new Vector2(side * aside * 1.1f, bust - 0.058f), new Vector2(0.062f, 0.032f));
                sheet.Crease(anchor, new Vector2(side * 0.012f, bust - 0.02f), new Vector2(side * 0.1f, bust - 0.036f), 0.01f, side * 0.28f, side * -0.012f);
            }
            else
            {
                sheet.Dab(-0.15f, anchor, new Vector2(side * 0.07f, bust - 0.07f), new Vector2(0.075f, 0.04f));
            }

            sheet.Crease(anchor, new Vector2(side * 0.165f, bust + 0.045f), new Vector2(side * 0.07f, bust + 0.03f), 0.011f, side * 0.36f, side * 0.008f);
            sheet.Crease(anchor, new Vector2(side * 0.17f, bust + 0.015f), new Vector2(side * 0.1f, bust - 0.01f), 0.01f, side * 0.3f, side * 0.006f);

            if (hem < waist)
            {
                sheet.Rumple(anchor + (side * 0.2f), new Vector2(0, waist), new Vector2(0.03f, 0.055f), 4, 0.09f, side * -0.35f, 0.34f);
                sheet.Rumple(anchor + (side * 0.36f), new Vector2(0, waist - 0.01f), new Vector2(0.03f, 0.05f), 3, 0.08f, side * 0.35f, 0.32f);
            }

            sheet.Dab(-0.16f, anchor, new Vector2(side * 0.3f, bust), new Vector2(0.05f, 0.09f));
        }

        return sheet;
    }

    private Limb Hung()
    {
        float hips = Measures.Crotch + 0.065f;
        return new Limb(
            (height, turn, ease) => fit.Body.Trunk.At(MathF.Max(height, hips), turn, ease + Clear(height)) with { Y = height },
            (height, turn) => hangings.FindIndex(hanging => Covers(hanging.Middle, hanging.Half, turn)) is >= 0 and int found ? hangings[found].Bind(height, turn) : Firm(height, turn));
    }

    // What cloth follows that does not swing: the hips, and further down the leg of its side.
    private Bind Firm(float height, float turn)
    {
        float knee = fit.Body.Joint(BodyBone.LeftLowerLeg, 1).Y;
        Bind Leg(BodyBone upper, BodyBone lower)
            => Bind.To(upper).Mix(Bind.To(lower), 0.75f * Mathf.SmoothStep(knee + 0.1f, knee - 0.3f, height));
        float across = MathF.Sin(turn * MathF.Tau);
        float legs = Mathf.SmoothStep(Measures.Crotch + 0.09f, Measures.Crotch - 0.28f, height) * 0.92f;
        return fit.Body.Trunk.Bind(MathF.Max(height, Measures.Crotch), turn).Mix(Leg(BodyBone.LeftUpperLeg, BodyBone.LeftLowerLeg).Mix(Leg(BodyBone.RightUpperLeg, BodyBone.RightLowerLeg), 0.5f - (0.5f * Math.Clamp(across * 2.2f, -1, 1))), legs);
    }

    private bool Covers(float middle, float half, float turn)
        => half >= 0.49f || MathF.Abs(turn - middle - MathF.Round(turn - middle)) <= half + 0.03f;

    // Hangs a cloth from the hips, which goes from one place around the trunk to another. Layers over each other swing as one, or they would run into each other: what comes later hangs on what is there.
    private void Hang(float top, Func<float, float> hem, (float From, float To) span, Func<float, float, Vector3> place, float air, float room = 0.04f)
    {
        float middle = (span.From + span.To) * 0.5f;
        float half = (span.To - span.From) * 0.5f;

        if (hangings.Exists(hanging => Covers(hanging.Middle, hanging.Half, middle) && Covers(hanging.Middle, hanging.Half, 0.5f)) || hangings.Exists(hanging => Covers(hanging.Middle, hanging.Half, middle) && hanging.Half >= half))
        {
            return;
        }

        bool isClosed = half >= 0.499f;

        // The tails of a coat that stands open fall to either side of a leg that comes up.
        bool isParted = half < 0.44f && Covers(middle, half, 0.5f);
        float start = MathF.Min(top - 0.012f, fit.Body.Joint(BodyBone.LeftUpperLeg, 1).Y + 0.11f);
        float low = hem(middle);
        float around = Enumerable.Range(0, 24).Sum(step => place(low, Mathf.Lerp(span.From, span.To, step / 24f)).DistanceTo(place(low, Mathf.Lerp(span.From, span.To, (step + 1) / 24f))));
        int strips = Math.Clamp((int)MathF.Round(around / 0.09f) + (isClosed ? 0 : 1), 2, 15);
        int joints = Math.Clamp((int)MathF.Round((start - low) / 0.095f), 1, 6);
        float Turn(int strip)
            => Mathf.Lerp(span.From, span.To, isClosed ? (float)strip / strips : (float)strip / (strips - 1));
        Func<float, float, Bind> bind = fit.Sculpt.Drape(
            [.. Enumerable.Range(0, strips).Select(strip =>
            {
                float turn = Turn(strip);
                (float across, float ahead) = MathF.SinCos(turn * MathF.Tau);
                return new SpringChain(BodyBone.Hips, [.. Enumerable.Range(0, joints + 1).Select(joint => place(Mathf.Lerp(start, hem(turn), (float)joint / joints), turn))], 0.42f, 0.28f, 0.6f)
                {
                    Air = air,
                    Outward = new Vector3(across, 0, ahead),
                    Minds = fit.Body.Legs,
                    Room = isParted ? 0.032f + (0.6f * baggy) : room + (1.4f * baggy),
                    Give = 0.008f,
                    Follows = MathF.Abs(across) < 0.2f ? null : across > 0 ? BodyBone.LeftUpperLeg : BodyBone.RightUpperLeg,
                    Share = 0.4f * MathF.Min(MathF.Abs(across) * 1.4f, 1),
                    Lifts = isParted ? [] : [(BodyBone.LeftUpperLeg, Mathf.SmoothStep(-0.6f, -0.1f, across)), (BodyBone.RightUpperLeg, Mathf.SmoothStep(-0.6f, -0.1f, -across))],
                    Widest = 1.9f,
                    Loose = isClosed ? (0.5f, 0.3f) : (0.8f, 0.45f)
                };
            })],
            isClosed);
        hangings.Insert(0, (middle, isClosed ? 0.5f : half, start, (height, turn) =>
        {
            if (height >= start + 0.015f)
            {
                return Firm(height, turn);
            }

            float off = isClosed ? Mathf.PosMod(turn - span.From, 1) * strips : (turn - middle - MathF.Round(turn - middle) + half) / (2 * half) * (strips - 1);
            return Firm(height, turn).Mix(bind(off, (start - height) / (start - hem(turn))), Mathf.SmoothStep(start + 0.015f, start - 0.03f, height));
        }
        ));
    }

    // Lets the end of a wide sleeve hang from the forearm.
    private Limb Bell(Limb arm, int side, float to, Func<float, float> wide)
    {
        int strips = 8;
        int joints = 2;
        float from = MathF.Max(fit.Body.Elbow + 0.06f, to - 0.36f);
        Vector3 axis = Vector3.Right * side;
        Func<float, float, Bind> bind = fit.Sculpt.Drape(
            [.. Enumerable.Range(0, strips).Select(strip =>
            {
                float turn = (float)strip / strips;
                Vector3 outward = arm.At(to, turn, 0.1f) - arm.At(to, turn);
                return new SpringChain((BodyBone)fit.Body.Bone(BodyBone.LeftLowerArm, side), [.. Enumerable.Range(0, joints + 1).Select(joint => arm.At(Mathf.Lerp(from, to, (float)joint / joints), turn, wide(Mathf.Lerp(from, to, (float)joint / joints))))], 0.4f, 0.3f, 0.7f)
                {
                    Air = 0.3f,
                    Outward = (outward - (axis * outward.Dot(axis))).Normalized(),
                    Minds = [.. fit.Body.Arms.Where(bulk => bulk.Bone == (BodyBone)fit.Body.Bone(BodyBone.LeftLowerArm, side))],
                    Room = 0.012f
                };
            })],
            true);
        return new Limb(arm.At, (along, turn) => arm.Bind(along, turn).Mix(bind(Mathf.PosMod(turn, 1) * strips, (along - from) / (to - from)), Mathf.SmoothStep(from - 0.03f, from + 0.05f, along)));
    }

    // How far cloth hangs off the hips below the belt.
    private float Clear(float height)
        => 0.03f * Mathf.SmoothStep(Measures.Belt + 0.02f, Measures.Crotch, height);

    private float Bell(float distance)
        => MathF.Exp(-distance * distance);
}
