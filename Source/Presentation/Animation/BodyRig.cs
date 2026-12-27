namespace Markwardt.LingeringSky;

/// <summary>
/// The skeleton every humanoid body shares: which bone hangs on which, and where each one is at rest. At rest the body stands with
/// its arms out to the sides, looks along positive Z and has its left side toward positive X.
/// </summary>
internal sealed class BodyRig
{
    /// <summary>The number of posed bones.</summary>
    public static readonly int Count = Enum.GetValues<BodyBone>().Length;

    /// <summary>Reads the rig from an imported skeleton.</summary>
    /// <param name="skeleton">A skeleton on the humanoid profile.</param>
    public BodyRig(Skeleton3D skeleton)
    {
        string[] names = Enum.GetNames<BodyBone>();
        int[] source = [.. names.Select(name => skeleton.FindBone(name))];
        MotionScale = skeleton.MotionScale;

        for (int bone = 0; bone < Count; bone++)
        {
            if (source[bone] < 0)
            {
                throw new InvalidOperationException($"The skeleton has no bone '{names[bone]}'.");
            }

            Parents[bone] = Array.IndexOf(source, skeleton.GetBoneParent(source[bone]));
            Rests[bone] = skeleton.GetBoneRest(source[bone]);
            GlobalRests[bone] = Parents[bone] < 0 ? Rests[bone] : GlobalRests[Parents[bone]] * Rests[bone];
            Opposites[bone] = Array.IndexOf(names, names[bone].StartsWith("Left", StringComparison.Ordinal) ? $"Right{names[bone][4..]}" : names[bone].StartsWith("Right", StringComparison.Ordinal) ? $"Left{names[bone][5..]}" : names[bone]);
        }
    }

    /// <summary>The bone each bone hangs on, or minus one for the hips.</summary>
    public int[] Parents { get; } = new int[Count];

    /// <summary>The same bone on the other side of the body, or the bone itself in the middle.</summary>
    public int[] Opposites { get; } = new int[Count];

    /// <summary>Where each bone is at rest, seen from the bone it hangs on.</summary>
    public Transform3D[] Rests { get; } = new Transform3D[Count];

    /// <summary>Where each bone is at rest, seen from the ground the body stands on.</summary>
    public Transform3D[] GlobalRests { get; } = new Transform3D[Count];

    /// <summary>What the positions in animations have to be multiplied with.</summary>
    public float MotionScale { get; }

    /// <summary>Gets where a bone is at rest, seen from the ground the body stands on.</summary>
    /// <param name="bone">The bone.</param>
    /// <returns>The place of its joint.</returns>
    public Vector3 Joint(BodyBone bone)
        => GlobalRests[(int)bone].Origin;
}
