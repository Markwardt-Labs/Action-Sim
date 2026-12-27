namespace Markwardt.LingeringSky;

/// <summary>
/// Swings the hair and the cloth that hang loose on a body. Every joint of a chain has a weight of its own: it is carried along by the
/// body, held back by the air, drawn toward the way it hangs at rest and to the ground, tied to the chain it is sewn to, and pushed out
/// of the legs, the arms and the trunk. Whoever holds the body tells it where the bones are and takes the turns of the chains.
/// </summary>
internal sealed class Dangle
{
    /// <summary>Hangs the chains on a body that stands at rest.</summary>
    /// <param name="chains">The chains.</param>
    /// <param name="rests">Where the bones of the body are at rest, seen from the ground it stands on.</param>
    public Dangle(IReadOnlyList<SpringChain> chains, IReadOnlyList<Transform3D> rests)
    {
        Chains = chains;
        undone = [.. rests.Select(rest => rest.Basis.GetRotationQuaternion().Inverse())];
        List<Bulk> minded = [];

        foreach (Bulk bulk in chains.SelectMany(chain => chain.Minds))
        {
            if (!minded.Exists(other => ReferenceEquals(other, bulk)))
            {
                minded.Add(bulk);
            }
        }

        limits = [.. minded.Select(bulk => new Limit(bulk, rests[(int)bulk.Bone].AffineInverse() * bulk.From, rests[(int)bulk.Bone].AffineInverse() * bulk.To))];
        strands = new Strand[chains.Count];
        int first = 0;

        for (int index = 0; index < chains.Count; index++)
        {
            SpringChain chain = chains[index];
            Transform3D back = rests[(int)chain.Root].AffineInverse();
            int joints = chain.Joints.Count - 1;
            strands[index] = new Strand
            {
                Chain = chain,
                First = first,
                Joints = [.. chain.Joints.Select(joint => back * joint)],
                Lengths = [.. Enumerable.Range(0, joints).Select(joint => chain.Joints[joint].DistanceTo(chain.Joints[joint + 1]))],
                Ways = [.. Enumerable.Range(0, joints).Select(joint => (chain.Joints[joint + 1] - chain.Joints[joint]).Normalized())],
                Gaps = chain.Beside < 0 ? [] : [.. Enumerable.Range(1, Math.Min(joints, chains[chain.Beside].Joints.Count - 1)).Select(joint => chain.Joints[joint].DistanceTo(chains[chain.Beside].Joints[joint]))],
                Lifts = [.. chain.Lifts],
                Sides = new Vector3[chain.Minds.Count],
                Raised = new float[chain.Minds.Count],
                Minds = [.. chain.Minds.Select(bulk => minded.FindIndex(other => ReferenceEquals(other, bulk)))],
                IsSided = [.. chain.Minds.Select(bulk => IsSided(chain, bulk))],
                Aside = [.. Enumerable.Range(1, joints).Select(joint => Aside(chains, index, joint))],
                Caps = [.. chain.Minds.Select(bulk => Enumerable.Range(1, joints).Select(joint => Cap(chain, bulk, chain.Joints[joint], Aside(chains, index, joint))).ToArray())],
                Way = (chain.Joints[^1] - chain.Joints[0]).Normalized(),
                Carried = chain.Lifts.Count == 0 ? joints : Enumerable.Range(0, joints).Count(joint => (chain.Joints[joint].Y + chain.Joints[joint + 1].Y) * 0.5f > chain.Minds.Where(bulk => chain.Lifts.Any(lift => lift.Bone == bulk.Bone)).Select(bulk => bulk.To.Y).DefaultIfEmpty(float.NegativeInfinity).Min()),
                Slowing = -MathF.Log(1 - chain.Drag) * SimTime.TicksPerSecond
            };
            first += joints;
        }

        Turns = new Quaternion[first];
        Array.Fill(Turns, Quaternion.Identity);
        places = new Vector3[first];
        starts = new Vector3[first];
        speeds = new Vector3[first];
        carried = new Vector3[first];
    }

    private readonly Quaternion[] undone;
    private readonly Limit[] limits;
    private readonly Strand[] strands;
    private readonly Vector3[] places;
    private readonly Vector3[] starts;
    private readonly Vector3[] speeds;
    private readonly Vector3[] carried;
    private readonly Transform3D[] before = new Transform3D[BodyRig.Count];
    private readonly Transform3D[] between = new Transform3D[BodyRig.Count];
    private readonly Quaternion[] turned = new Quaternion[BodyRig.Count];
    private readonly float draw = 72;
    private readonly float fall = 29;
    private readonly float longestStep = 0.02f;
    private readonly float longest = 0.08f;
    private readonly float fastest = 14;
    private readonly float widest = 1.25f;
    private readonly float farthest = 4;
    private readonly float closest = 0.6f;
    private readonly float evens = 0.12f;
    private readonly float falls = 0.7f;
    private readonly float lies = 0.14f;
    private readonly int passes = 2;
    private readonly int presses = 3;
    private readonly int settling = 30;
    private float scale = 1;
    private bool isSettled;

    /// <summary>What swings.</summary>
    public IReadOnlyList<SpringChain> Chains { get; }

    /// <summary>How each bone of the chains is turned, one chain after the other, seen from the bone before it.</summary>
    public Quaternion[] Turns { get; }

    /// <summary>Gets where the joints of the chains are, one chain after the other without the ones they hang by.</summary>
    public ReadOnlySpan<Vector3> Places => places;

    /// <summary>Lets everything hang still at the next step, for a body that was just put somewhere else.</summary>
    public void Settle()
        => isSettled = false;

    /// <summary>Lets time pass.</summary>
    /// <param name="bones">Where the bones of the body are now.</param>
    /// <param name="along">How far the air has gone along with the body.</param>
    /// <param name="ground">How high the ground is that nothing falls through.</param>
    /// <param name="delta">The seconds since the last call.</param>
    /// <param name="most">In how many steps the time passes at most: fewer are cheaper, and nobody sees the difference from far away.</param>
    public void Swing(ReadOnlySpan<Transform3D> bones, Vector3 along, float ground, float delta, int most = 4)
    {
        if (strands.Length == 0)
        {
            return;
        }

        scale = bones[0].Basis.X.Length();

        if (isSettled && bones[0].Origin.DistanceTo(before[0].Origin + along) > farthest)
        {
            isSettled = false;
        }

        if (!isSettled)
        {
            Hang(bones);

            for (int step = 0; step < settling; step++)
            {
                Step(bones, ground, SimTime.Delta, SimTime.Delta);
            }

            Array.Clear(speeds);
        }
        else if (delta > 0)
        {
            for (int bone = 0; bone < before.Length; bone++)
            {
                before[bone].Origin += along;
            }

            for (int joint = 0; joint < places.Length; joint++)
            {
                places[joint] += along;
                carried[joint] += along;
            }

            // Bones that move far in one frame would jump over what hangs on them, so they are led there in steps.
            int steps = Math.Clamp((int)MathF.Ceiling(delta / longestStep), 1, most);

            for (int step = 1; step <= steps; step++)
            {
                if (step == steps)
                {
                    Step(bones, ground, MathF.Min(delta, longest) / steps, delta / steps);
                    break;
                }

                for (int bone = 0; bone < between.Length; bone++)
                {
                    between[bone] = before[bone].InterpolateWith(bones[bone], (float)step / steps);
                }

                Step(between, ground, MathF.Min(delta, longest) / steps, delta / steps);
            }
        }

        bones.CopyTo(before);
    }

    private bool IsSided(SpringChain chain, Bulk bulk)
        => chain.Outward != Vector3.Zero && MathF.Abs(chain.Outward.Dot((bulk.To - bulk.From).Normalized())) < 0.6f;

    // How far to either side a joint keeps the cloth off a limb: over half the way to what it is sewn to, or a knee would slip through between the two.
    private float Aside(IReadOnlyList<SpringChain> chains, int index, int joint)
    {
        SpringChain chain = chains[index];

        if (chain.Lifts.Count == 0)
        {
            return 0;
        }

        IEnumerable<SpringChain> sewn = chains.Where((other, number) => number == chain.Beside || other.Beside == index);
        return 0.7f * sewn.Where(other => other.Joints.Count > joint).Select(other => other.Joints[joint].DistanceTo(chain.Joints[joint])).DefaultIfEmpty(0).Max();
    }

    // How much of a part of the body counts for a joint: only as much as there is room for at rest.
    private float Cap(SpringChain chain, Bulk bulk, Vector3 joint, float aside)
    {
        (float share, Vector3 middle) = Nearest(bulk.From, bulk.To, joint);
        float thick = Mathf.Lerp(bulk.Start, bulk.End, share) + chain.Room;

        if (!IsSided(chain, bulk))
        {
            return MathF.Min(joint.DistanceTo(middle) / thick, 1);
        }

        Vector3 axis = (bulk.To - bulk.From).Normalized();
        Vector3 off = joint - middle;
        float height = off.Dot((chain.Outward - (axis * chain.Outward.Dot(axis))).Normalized());
        float needed = Needed(off.LengthSquared() - (height * height), thick, aside);
        return needed <= 0 ? 1 : Math.Clamp(height / needed, 0, 1);
    }

    // How high over the middle of a limb a cloth has to be that is so far (squared) to the side of it.
    private float Needed(float beside, float thick, float aside)
    {
        float share = beside / ((thick + aside) * (thick + aside));
        return share >= 1 ? 0 : thick * MathF.Sqrt(1 - share);
    }

    private (float Share, Vector3 Place) Nearest(Vector3 from, Vector3 to, Vector3 at)
    {
        Vector3 way = to - from;
        float share = Math.Clamp((at - from).Dot(way) / MathF.Max(way.LengthSquared(), 0.000001f), 0, 1);
        return (share, from + (way * share));
    }

    private void Hang(ReadOnlySpan<Transform3D> bones)
    {
        Turn(bones);

        foreach (Strand strand in strands)
        {
            Transform3D root = bones[(int)strand.Chain.Root];
            Quaternion turn = strand.Turn;
            Vector3 joint = root * strand.Joints[0];

            for (int index = 0; index < strand.Lengths.Length; index++)
            {
                joint += turn * strand.Ways[index] * (strand.Lengths[index] * scale);
                places[strand.First + index] = joint;
                speeds[strand.First + index] = Vector3.Zero;
                carried[strand.First + index] = root * strand.Joints[index + 1];
            }
        }

        isSettled = true;
    }

    private void Turn(ReadOnlySpan<Transform3D> bones)
    {
        for (int bone = 0; bone < turned.Length; bone++)
        {
            turned[bone] = (bones[bone].Basis.GetRotationQuaternion() * undone[bone]).Normalized();
        }

        for (int index = 0; index < limits.Length; index++)
        {
            ref Limit limit = ref limits[index];
            Transform3D bone = bones[(int)limit.Bulk.Bone];
            limit.Start = bone * limit.From;
            limit.Way = (bone * limit.To) - limit.Start;
            limit.Shortness = 1 / MathF.Max(limit.Way.LengthSquared(), 0.000001f);
            limit.Axis = limit.Way.Normalized();
        }

        foreach (Strand strand in strands)
        {
            strand.Turn = Base(strand);
            strand.Outward = turned[(int)strand.Chain.Root] * strand.Chain.Outward;

            for (int mind = 0; mind < strand.Minds.Length; mind++)
            {
                if (strand.IsSided[mind])
                {
                    ref Limit limit = ref limits[strand.Minds[mind]];
                    Vector3 side = turned[(int)limit.Bulk.Bone] * strand.Chain.Outward;
                    strand.Sides[mind] = (side - (limit.Axis * side.Dot(limit.Axis))).Normalized();

                    // A limb that has come up takes all the room it needs, while beneath a cloth that hangs at rest it takes only what there is.
                    strand.Raised[mind] = strand.Lifts.Length == 0 ? 0 : Math.Clamp(2.5f * (1 - (turned[(int)limit.Bulk.Bone] * Vector3.Down).Dot(turned[(int)strand.Chain.Root] * Vector3.Down)), 0, 1);
                }
            }
        }
    }

    // How a chain is turned where it hangs: with its bone, somewhat with the other one that takes it along, and as far out as a limb beneath it has come up.
    private Quaternion Base(Strand strand)
    {
        SpringChain chain = strand.Chain;
        Quaternion holder = turned[(int)chain.Root];
        Quaternion turn = chain.Follows is { } other ? holder.Slerp(turned[(int)other], chain.Share) : holder;
        Vector3 way = turn * strand.Way;
        Vector3 outward = holder * chain.Outward;
        Vector3 lifted = way;

        foreach ((BodyBone bone, float share) in strand.Lifts)
        {
            Vector3 raised = way.Lerp(turned[(int)bone] * strand.Way.Lerp(Vector3.Down, MathF.Min(strand.Lengths.Length - 1, 4) * lies), share);
            lifted = raised.Dot(outward) > lifted.Dot(outward) ? raised : lifted;
        }

        return lifted == way ? turn : (Between(way, lifted.Normalized()) * turn).Normalized();
    }

    // Which way a bone of a chain points if nothing disturbs it. Beyond the end of the limb that carries it a cloth falls as it does from the hips.
    private Vector3 Ideal(Strand strand, int index, Quaternion turn)
    {
        Vector3 way = turn * strand.Ways[index];
        return index < strand.Carried ? way : way.Lerp(turned[(int)strand.Chain.Root] * strand.Ways[index], falls).Normalized();
    }

    private void Step(ReadOnlySpan<Transform3D> bones, float ground, float delta, float passed)
    {
        Turn(bones);
        places.CopyTo(starts, 0);

        foreach (Strand strand in strands)
        {
            Drift(strand, bones[(int)strand.Chain.Root], delta, passed);
        }

        for (int pass = 0; pass < passes; pass++)
        {
            foreach (Strand strand in strands)
            {
                Tie(strand);
            }

            foreach (Strand strand in strands)
            {
                Hold(strand, bones[(int)strand.Chain.Root], ground, pass == passes - 1);
            }
        }

        for (int joint = 0; joint < places.Length; joint++)
        {
            speeds[joint] = (places[joint] - starts[joint]) / delta;
        }
    }

    // Lets every joint fly on by itself: slowed down to the pace of the body, or of the air as far as that holds it, and drawn back to where it belongs.
    private void Drift(Strand strand, Transform3D root, float delta, float passed)
    {
        SpringChain chain = strand.Chain;
        Quaternion turn = strand.Turn;
        Vector3 pull = (Vector3.Down - (turn * Vector3.Down)) * chain.Weight * fall * scale;
        float keeps = MathF.Exp(-strand.Slowing * delta);
        Vector3 joint = root * strand.Joints[0];

        for (int index = 0; index < strand.Lengths.Length; index++)
        {
            int number = strand.First + index;
            Vector3 place = root * strand.Joints[index + 1];
            Vector3 pace = (place - carried[number]) / passed;
            carried[number] = place;
            Vector3 speed = speeds[number];
            Vector3 beyond = speed - pace;
            float hurry = beyond.Length();
            speed = hurry > fastest * scale ? pace + (beyond * (fastest * scale / hurry)) : speed;
            Vector3 air = pace * (1 - chain.Air);
            speed = air + ((speed - air) * keeps);
            Vector3 ideal = Ideal(strand, index, turn);
            Vector3 next = places[number] + (speed * delta) + (((ideal * chain.Stiffness * draw * scale) + pull) * delta * delta);
            Vector3 heading = Limited(ideal, next - joint, index == 0 ? chain.Loose.First : chain.Loose.Further);
            turn = (Between(turn * strand.Ways[index], heading) * turn).Normalized();
            joint += heading * (strand.Lengths[index] * scale);
            places[number] = joint;
        }
    }

    // Keeps the joints of two chains that are sewn together about as far from each other as they are at rest.
    private void Tie(Strand strand)
    {
        if (strand.Gaps.Length == 0)
        {
            return;
        }

        int other = strands[strand.Chain.Beside].First;

        for (int index = 0; index < strand.Gaps.Length; index++)
        {
            ref Vector3 one = ref places[strand.First + index];
            ref Vector3 two = ref places[other + index];
            float gap = strand.Gaps[index] * scale;
            Vector3 way = two - one;
            float apart = way.Length();

            if (apart < 0.0001f)
            {
                continue;
            }

            float wanted = Math.Clamp(apart, gap * closest, gap * strand.Chain.Slack);
            wanted += (gap - wanted) * evens;
            way *= (apart - wanted) * 0.5f / apart;
            one += way;
            two -= way;
        }
    }

    // Pushes the joints out of the body and off the ground, holds every one to its distance from the one before, and at last says how the bones are turned for that.
    private void Hold(Strand strand, Transform3D root, float ground, bool isLast)
    {
        SpringChain chain = strand.Chain;
        Quaternion turn = strand.Turn;
        Quaternion holder = root.Basis.GetRotationQuaternion();
        Vector3 joint = root * strand.Joints[0];
        Vector3 outward = strand.Outward;

        for (int index = 0; index < strand.Lengths.Length; index++)
        {
            int number = strand.First + index;
            Vector3 place = places[number];

            if (chain.Give < float.PositiveInfinity)
            {
                float inside = -(chain.Give * (index + 1) * (index + 1) * scale) - (place - carried[number]).Dot(outward);
                place += outward * MathF.Max(inside, 0);
            }

            float length = strand.Lengths[index] * scale;
            bool isPushed = true;

            // Held to its length again, a joint sinks back a little into what it was pushed out of.
            for (int press = 0; press < presses && isPushed; press++)
            {
                isPushed = Pushed(strand, index, ref place);
                place = joint + ((place - joint).Normalized() * length);
            }

            place.Y = MathF.Max(place.Y, MathF.Min(ground, joint.Y));
            Vector3 ideal = Ideal(strand, index, turn);
            Vector3 heading = Limited(ideal, place - joint, index == 0 ? chain.Widest : widest);
            turn = (Between(turn * strand.Ways[index], heading) * turn).Normalized();
            joint += heading * length;
            places[number] = joint;

            if (isLast)
            {
                Turns[number] = (holder.Inverse() * turn).Normalized();
                holder = turn;
            }
        }
    }

    // Whether a joint had to be pushed out of anything. Cloth that lies on one side of a limb is pushed out on that side, wherever the limb has got to since: a knee that comes up fast would come through it otherwise.
    private bool Pushed(Strand strand, int index, ref Vector3 place)
    {
        bool isPushed = false;

        for (int mind = 0; mind < strand.Minds.Length; mind++)
        {
            ref Limit limit = ref limits[strand.Minds[mind]];
            float cap = strand.Caps[mind][index];
            Vector3 off = place - limit.Start;
            float share = Math.Clamp(off.Dot(limit.Way) * limit.Shortness, 0, 1);
            off -= limit.Way * share;
            float thick = (limit.Bulk.Start + ((limit.Bulk.End - limit.Bulk.Start) * share) + strand.Chain.Room) * scale;

            if (!strand.IsSided[mind])
            {
                float away = off.LengthSquared();

                if (away < thick * thick * cap * cap && away > 0.000001f)
                {
                    place += off * ((thick * cap / MathF.Sqrt(away)) - 1);
                    isPushed = true;
                }

                continue;
            }

            float height = off.Dot(strand.Sides[mind]);

            if (height >= thick || height <= -limit.Bulk.Reach * thick)
            {
                continue;
            }

            float needed = Needed(off.LengthSquared() - (height * height), thick, strand.Aside[index] * scale) * Mathf.Lerp(cap, 1, strand.Raised[mind]);

            if (height < needed)
            {
                place += strand.Sides[mind] * (needed - height);
                isPushed = true;
            }
        }

        return isPushed;
    }

    private Vector3 Limited(Vector3 ideal, Vector3 way, float limit)
    {
        float length = way.Length();

        if (length < 0.000001f)
        {
            return ideal;
        }

        Vector3 heading = way / length;
        float along = ideal.Dot(heading);

        if (along >= MathF.Cos(limit))
        {
            return heading;
        }

        Vector3 aside = heading - (ideal * along);
        aside = aside.LengthSquared() < 0.000001f ? ideal.Cross(MathF.Abs(ideal.X) < 0.8f ? Vector3.Right : Vector3.Up).Normalized() : aside.Normalized();
        (float across, float ahead) = MathF.SinCos(limit);
        return (ideal * ahead) + (aside * across);
    }

    // The shortest turn from one way to another.
    private Quaternion Between(Vector3 from, Vector3 to)
    {
        Vector3 axis = from.Cross(to);
        return new Quaternion(axis.X, axis.Y, axis.Z, 1 + MathF.Max(from.Dot(to), -0.999f)).Normalized();
    }

    private sealed class Strand
    {
        /// <summary>What it is made after.</summary>
        public required SpringChain Chain { get; init; }

        /// <summary>The number of its first joint among those of all.</summary>
        public required int First { get; init; }

        /// <summary>Where its joints are at rest, seen from the bone it hangs on.</summary>
        public required Vector3[] Joints { get; init; }

        /// <summary>How long each of its bones is.</summary>
        public required float[] Lengths { get; init; }

        /// <summary>Which way each of its bones points while the body stands at rest.</summary>
        public required Vector3[] Ways { get; init; }

        /// <summary>Which way it points as a whole at rest.</summary>
        public required Vector3 Way { get; init; }

        /// <summary>How many of its bones lie on the limbs that carry it.</summary>
        public required int Carried { get; init; }

        /// <summary>How far each joint is from that of the chain it is sewn to.</summary>
        public required float[] Gaps { get; init; }

        /// <summary>The numbers of the parts of the body it does not get into.</summary>
        public required int[] Minds { get; init; }

        /// <summary>Whether it stays on its own side of each of them.</summary>
        public required bool[] IsSided { get; init; }

        /// <summary>How far to either side each of its joints keeps the cloth off a limb.</summary>
        public required float[] Aside { get; init; }

        /// <summary>How much of each of them counts for each of its joints.</summary>
        public required float[][] Caps { get; init; }

        /// <summary>The limbs that take it along, and how much.</summary>
        public required (BodyBone Bone, float Share)[] Lifts { get; init; }

        /// <summary>Which way out of each part of the body it stays now, for those it has a side of.</summary>
        public required Vector3[] Sides { get; init; }

        /// <summary>How far each of them has come up, from zero to one for as far as counts.</summary>
        public required float[] Raised { get; init; }

        /// <summary>How it is turned now where it hangs.</summary>
        public Quaternion Turn { get; set; }

        /// <summary>Which way is out of the body now.</summary>
        public Vector3 Outward { get; set; }

        /// <summary>How fast it is slowed down.</summary>
        public required float Slowing { get; init; }
    }

    private record struct Limit(Bulk Bulk, Vector3 From, Vector3 To)
    {
        /// <summary>Where it starts now.</summary>
        public Vector3 Start { get; set; }

        /// <summary>The way from there to its end.</summary>
        public Vector3 Way { get; set; }

        /// <summary>One by the square of how long that is.</summary>
        public float Shortness { get; set; }

        /// <summary>Which way it points.</summary>
        public Vector3 Axis { get; set; }
    }
}
