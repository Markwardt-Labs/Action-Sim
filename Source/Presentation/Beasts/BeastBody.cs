namespace Markwardt.LingeringSky;

/// <summary>
/// How a creature that is no human is built: where its joints are while it stands at rest, and the surface that is sculpted and painted
/// around them. Whoever sculpts it and whoever moves it share the numbers of the joints.
/// </summary>
internal abstract class BeastBody
{
    private readonly List<BeastBone> bones = [];
    private readonly Grain grain = new();

    /// <summary>The joints.</summary>
    public IReadOnlyList<BeastBone> Bones => bones;

    /// <summary>The two sides of a body: its left one and its right one.</summary>
    protected int[] Sides { get; } = [1, -1];

    /// <summary>Sculpts and paints the creature.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public abstract void Build(Sculpt sculpt);

    /// <summary>Adds a joint.</summary>
    /// <param name="parent">The number of the joint it hangs on, or -1 for the first one.</param>
    /// <param name="place">Where it is at rest, seen from the ground between the feet.</param>
    /// <returns>Its number.</returns>
    protected int Joint(int parent, Vector3 place)
    {
        bones.Add(new BeastBone(parent, place));
        return bones.Count - 1;
    }

    /// <summary>Adds a row of joints, each of which hangs on the one before.</summary>
    /// <param name="parent">The number of the joint the first one hangs on.</param>
    /// <param name="places">Where they are at rest.</param>
    /// <returns>Their numbers.</returns>
    protected int[] Chain(int parent, params Vector3[] places)
    {
        int[] chain = new int[places.Length];

        for (int link = 0; link < places.Length; link++)
        {
            chain[link] = Joint(link == 0 ? parent : chain[link - 1], places[link]);
        }

        return chain;
    }

    /// <summary>Gets where a joint is at rest.</summary>
    /// <param name="bone">Its number.</param>
    /// <returns>The place, seen from the ground between the feet.</returns>
    protected Vector3 Place(int bone)
        => bones[bone].Place;

    /// <summary>Lets a long surface follow several joints one after another, and bend softly where one takes over from the next.</summary>
    /// <param name="stretches">Up to where along the surface each joint is followed, in rising order. The last one is followed to the end.</param>
    /// <returns>Gets the joints a place along the surface follows.</returns>
    protected Func<float, Bind> Along(params (float To, int Bone)[] stretches)
        => at =>
        {
            Bind bind = Bind.To(stretches[0].Bone);

            for (int next = 1; next < stretches.Length; next++)
            {
                float border = stretches[next - 1].To;
                float before = next > 1 ? border - stretches[next - 2].To : border;
                float after = next < stretches.Length - 1 ? stretches[next].To - border : 1 - border;
                float half = Math.Clamp(MathF.Min(before, after), 0.02f, 0.4f) * 0.48f;
                bind = bind.Mix(Bind.To(stretches[next].Bone), Mathf.SmoothStep(border - half, border + half, at));
            }

            return bind;
        };

    /// <summary>Makes a trunk, a neck or a tail: a limb that is as high above its path as it is told, as deep below it, and as wide aside.</summary>
    /// <param name="center">Gets the middle of the path at a share of its length.</param>
    /// <param name="wide">Gets how far it reaches to either side.</param>
    /// <param name="over">Gets how far it reaches toward the ridge.</param>
    /// <param name="under">Gets how far it reaches away from the ridge.</param>
    /// <param name="bind">Gets the joints followed there.</param>
    /// <param name="ridge">Roughly where its back faces, across the path.</param>
    /// <param name="square">How square its cross section is, from zero for an oval on.</param>
    /// <returns>The limb, which starts its way around at the ridge and goes on to its left side when it runs ahead.</returns>
    protected Limb Hull(Func<float, Vector3> center, Func<float, float> wide, Func<float, float> over, Func<float, float> under, Func<float, Bind> bind, Vector3 ridge, float square = 0)
        => new(
            (along, turn, ease) =>
            {
                Vector3 heading = (center(MathF.Min(along + 0.01f, 1.01f)) - center(MathF.Max(along - 0.01f, -0.01f))).Normalized();
                Vector3 side = ridge.Cross(heading).Normalized();
                Vector3 outward = heading.Cross(side);
                float angle = turn * MathF.Tau;
                float up = MathF.Cos(angle);
                float aside = MathF.Sin(angle);
                float round = 1 + (square * MathF.Pow(MathF.Sin(angle * 2), 2));
                return center(along) + (outward * up * (((up > 0 ? over(along) : under(along)) * round) + ease)) + (side * aside * ((wide(along) * round) + ease));
            },
            (along, _) => bind(along));

    /// <summary>
    /// Makes a fin, a crest or the torn hem of a wing: skin between rays, thick where it grows and as thin as a blade at its rim, which
    /// the rays stick out of. Both of its faces are painted alike.
    /// </summary>
    /// <param name="sculpt">What it is made of.</param>
    /// <param name="paint">What it is painted with where it grows.</param>
    /// <param name="hem">What it is painted with at its rim.</param>
    /// <param name="bind">Gets the joints it follows from how far out a place is and how far from the first ray to the last.</param>
    /// <param name="root">Gets where it grows, from the first ray to the last.</param>
    /// <param name="rim">Gets where it ends.</param>
    /// <param name="rays">How many stretches of skin lie between the rays.</param>
    /// <param name="thick">How thick it is where it grows, in meters.</param>
    /// <param name="notch">How deep the rim is cut between two rays, as a share of its length.</param>
    /// <param name="bow">How far its middle is bent out of its plane, in meters.</param>
    /// <returns>Its sheet, on which places along run from the root to the rim.</returns>
    protected Sheet Fin(Sculpt sculpt, Paint paint, Paint hem, Func<float, float, Bind> bind, Func<float, Vector3> root, Func<float, Vector3> rim, int rays, float thick = 0.03f, float notch = 0.2f, float bow = 0)
    {
        Vector3 normal = (rim(0.5f) - root(0.5f)).Cross(rim(0.75f) + root(1) - root(0) - rim(0.25f)).Normalized();
        float Torn(float share)
        {
            float ray = share * rays;
            float gap = MathF.Abs(MathF.Sin(MathF.PI * ray));
            return 1 - (notch * MathF.Pow(gap, 0.75f) * (0.75f + (0.5f * grain.Roll((int)ray + (rays * 31)))));
        }

        Limb fin = new(
            (along, turn, ease) =>
            {
                float share = MathF.Abs(turn) * 2;
                float reach = along * Mathf.Lerp(1, Torn(share), along);
                float swell = MathF.Sqrt(MathF.Max(MathF.Sin(MathF.PI * share), 0)) * (1 - along) * thick * 0.5f;
                float bent = bow * MathF.Sin(MathF.PI * share) * MathF.Sin(MathF.PI * MathF.Min(along * 0.8f, 1));
                return root(share).Lerp(rim(share), reach) + (normal * ((MathF.Sign(turn) * (swell + ease)) + bent));
            },
            (along, turn) => bind(along, MathF.Abs(turn) * 2));
        Sheet sheet = sculpt.Wrap(new Shell(fin, 0, 1, 9, rays * 8, paint) { IsClosedAtStart = true });
        sheet.Cover(hem, (_, along, _) => (along - 0.62f) * sheet.Pace, 0.34f * sheet.Pace);
        sheet.Light((_, along, turn) =>
        {
            float ray = MathF.Abs(turn) * 2 * rays;
            float off = MathF.Abs(ray - MathF.Round(ray)) / rays * 0.5f * sheet.Girth(along);
            float width = Mathf.Lerp(0.011f, 0.004f, along);
            return (0.55f * Hill(off / width)) - (0.5f * Hill((off - (width * 2.1f)) / width)) - (0.35f * Mathf.SmoothStep(0.35f, 0, along)) + (0.25f * Mathf.SmoothStep(0.6f, 1, along));
        });
        return sheet;
    }

    /// <summary>Lays a patch onto a surface: an eye, or a hole through which the light of the inside is seen.</summary>
    /// <param name="sculpt">What it is made of.</param>
    /// <param name="on">The surface it lies on.</param>
    /// <param name="paint">Its paint.</param>
    /// <param name="at">Its middle: where around the surface and where along.</param>
    /// <param name="radii">How far it reaches aside and up, in meters.</param>
    /// <param name="slant">How far it is turned, in radians.</param>
    /// <param name="lid">How much of its upper half is cut off, as by a lid, from zero to one.</param>
    /// <param name="lift">How far it stands off the surface, in meters.</param>
    /// <param name="ragged">How uneven its outline is.</param>
    /// <param name="seed">What makes its outline different from that of another one.</param>
    /// <returns>Its sheet, on which places along run from its middle to its outline.</returns>
    protected Sheet Patch(Sculpt sculpt, Limb on, Paint paint, Vector2 at, Vector2 radii, float slant, float lid, float lift, float ragged = 0, float seed = 0)
    {
        float probe = 0.004f;
        float girth = on.At(at.Y, at.X - probe).DistanceTo(on.At(at.Y, at.X + probe)) / (2 * probe);
        Vector3 climb = on.At(at.Y + probe, at.X) - on.At(at.Y - probe, at.X);
        float pace = climb.Length() / (2 * probe) * MathF.Sign(climb.Y);
        Bind bind = on.Bind(at.Y, at.X);
        Limb patch = new(
            (along, turn, ease) =>
            {
                float angle = turn * MathF.Tau;
                float reach = along * (1 + (ragged * Rough((MathF.Cos(angle) * 2.4f) + seed, MathF.Sin(angle) * 2.4f)));
                float x = MathF.Sin(angle) * radii.X * reach;
                float y = MathF.Min(MathF.Cos(angle) * radii.Y * reach, radii.Y * (1 - lid));
                return on.At(at.Y + (((x * MathF.Sin(slant)) + (y * MathF.Cos(slant))) / pace), at.X + (((x * MathF.Cos(slant)) - (y * MathF.Sin(slant))) / girth), lift + ease);
            },
            (_, _) => bind);
        return sculpt.Wrap(new Shell(patch, 0.02f, 1, 5, 32, paint) { IsClosedAtStart = true });
    }

    /// <summary>Gets the light on a skin of scales: each lies over the next one like a tile, with a bright rim and a shadow under it.</summary>
    /// <param name="across">How far across the place is, in meters.</param>
    /// <param name="along">How far along it is, in meters, in the direction the scales point away from.</param>
    /// <param name="size">How large a scale is, in meters.</param>
    /// <returns>The light, less than zero for shade.</returns>
    protected float Scale(float across, float along, float size)
    {
        float y = along / size;
        int top = (int)MathF.Ceiling(y) + 1;

        for (int row = top; row >= top - 3; row--)
        {
            float shift = (row & 1) * 0.5f;
            float x = (across / size) - shift;
            float off = x - MathF.Round(x);
            float down = row - y;
            float far = MathF.Sqrt((off * off * 1.7f) + (down * down * 0.42f));

            if (down >= 0 && far < 0.66f)
            {
                return (0.34f * Hill((far - 0.5f) / 0.1f)) - (0.75f * Hill((far - 0.66f) / 0.07f)) - (0.22f * (1 - (far / 0.66f)));
            }
        }

        return -0.3f;
    }

    /// <summary>Gets a number for a place that changes gently, to make a surface uneven.</summary>
    /// <param name="x">Where the place is across. The number changes about once per unit.</param>
    /// <param name="y">Where it is along.</param>
    /// <returns>The number, from minus one to one.</returns>
    protected float Rough(float x, float y)
        => grain.At(x, y);

    /// <summary>Rolls a die that always falls the same way for the same throw.</summary>
    /// <param name="number">The number of the throw.</param>
    /// <returns>What it shows, from zero to one.</returns>
    protected float Roll(int number)
        => grain.Roll(number);

    /// <summary>Gets a hill that is one in its middle and fades to both sides.</summary>
    /// <param name="distance">How far from its middle, in widths of the hill.</param>
    /// <returns>Its height.</returns>
    protected float Hill(float distance)
        => MathF.Exp(-distance * distance);
}
