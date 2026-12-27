namespace Markwardt.LingeringSky;

/// <summary>A tail of hair or cloth that hangs on a bone and swings behind it: a chain of bones of its own, one from each joint to the next. Several of them side by side make a cloth.</summary>
/// <param name="Root">The bone it hangs on.</param>
/// <param name="Joints">Where its joints are while the body stands at rest, from the one it hangs by to its end.</param>
/// <param name="Stiffness">How strongly it returns to the way it hangs at rest.</param>
/// <param name="Drag">How much of its swing it loses with every step, from zero to one.</param>
/// <param name="Weight">How strongly it is pulled down once its wearer is not upright.</param>
internal sealed record SpringChain(BodyBone Root, IReadOnlyList<Vector3> Joints, float Stiffness, float Drag, float Weight)
{
    /// <summary>How much the air holds it back while its wearer moves: not at all at zero, wholly at one.</summary>
    public float Air { get; init; } = 1;

    /// <summary>Which way it faces away from the body while the body stands at rest, or zero when it has no such side.</summary>
    public Vector3 Outward { get; init; }

    /// <summary>How far its first joint can get nearer to the body than it is at rest, in meters. The second one gets four times as far, the third one nine times and so on. It only counts with a side that faces away.</summary>
    public float Give { get; init; } = float.PositiveInfinity;

    /// <summary>What it does not get into.</summary>
    public IReadOnlyList<Bulk> Minds { get; init; } = [];

    /// <summary>How far it stays away from that, in meters.</summary>
    public float Room { get; init; } = 0.02f;

    /// <summary>The number of the chain beside it that it is sewn to, joint by joint, or less than zero for none.</summary>
    public int Beside { get; init; } = -1;

    /// <summary>How much further apart than at rest the two can get, as a multiple.</summary>
    public float Slack { get; init; } = 1.25f;

    /// <summary>The bone that takes it along besides the one it hangs on, for a skirt that goes with the leg beneath it, or null for none.</summary>
    public BodyBone? Follows { get; init; }

    /// <summary>How far that bone takes it along, from zero to one.</summary>
    public float Share { get; init; }

    /// <summary>The limbs that carry it when they come up beneath it, and how far each does, from zero to one. It goes with the one that takes it furthest out, and falls straight again beyond the end of that limb.</summary>
    public IReadOnlyList<(BodyBone Bone, float Share)> Lifts { get; init; } = [];

    /// <summary>How far it can bend away at the joint it hangs by, in radians.</summary>
    public float Widest { get; init; } = 1.25f;

    /// <summary>How far it swings out by itself at the joint it hangs by and at every further one, in radians. Only what it lies on lifts it higher, so that a skirt is never turned up by a jump or a fall.</summary>
    public (float First, float Further) Loose { get; init; } = (1.25f, 1.25f);
}
