namespace Markwardt.LingeringSky;

/// <summary>A course the camera takes by itself.</summary>
/// <param name="Length">How long it takes, in ticks.</param>
/// <param name="Keys">Where the camera is on the way. Where one follows on another in the same tick, the picture cuts.</param>
internal sealed record ShotCourse(int Length, IReadOnlyList<ShotKey> Keys)
{
    /// <summary>When what is to be seen begins, in ticks after the camera sets out.</summary>
    public int Reveal { get; init; }

    /// <summary>When something strikes at what is to be seen before it gives way, in ticks after the camera sets out.</summary>
    public IReadOnlyList<int> Blows { get; init; } = [];

    /// <summary>When each line of what is said in it begins, in ticks after the camera sets out, or nothing when nobody speaks.</summary>
    public IReadOnlyList<int> Lines { get; init; } = [];

    /// <summary>What the course is measured from: a thing that moves, or none for the place itself.</summary>
    public PropKind Follows { get; init; }

    /// <summary>From which tick on it is measured from there. Before, the places are those of the scene.</summary>
    public int FollowsFrom { get; init; }

    /// <summary>Whether the camera stands behind the hero once it is over, for a course that shows what lies before them.</summary>
    public bool EndsBehind { get; init; }

    /// <summary>Finds where the camera is. It sets out and comes to rest gently, and passes the keys in between without a halt.</summary>
    /// <param name="tick">The ticks since it set out.</param>
    /// <returns>Its place, what it looks at and how wide it sees.</returns>
    public ShotKey At(float tick)
    {
        for (int index = 1; index < Keys.Count; index++)
        {
            ShotKey from = Keys[index - 1];
            ShotKey to = Keys[index];

            if (to.Tick <= tick)
            {
                continue;
            }

            float span = to.Tick - from.Tick;
            float share = Math.Clamp((tick - from.Tick) / span, 0, 1);
            float square = share * share;
            float cube = square * share;
            float arrive = (3 * square) - (2 * cube);
            float leaving = (cube - (2 * square) + share) * span;
            float coming = (cube - square) * span;
            ShotKey before = Pace(index - 1);
            ShotKey after = Pace(index);
            return new ShotKey(
                (int)tick,
                from.Eye.Lerp(to.Eye, arrive) + (before.Eye * leaving) + (after.Eye * coming),
                from.Look.Lerp(to.Look, arrive) + (before.Look * leaving) + (after.Look * coming),
                Mathf.Lerp(from.Angle, to.Angle, arrive) + (before.Angle * leaving) + (after.Angle * coming));
        }

        return Keys[^1];
    }

    // How fast everything changes as the camera passes a key, which is not at all where it sets out, comes to rest or cuts.
    private ShotKey Pace(int index)
    {
        if (index == 0 || index == Keys.Count - 1 || Keys[index - 1].Tick == Keys[index].Tick || Keys[index + 1].Tick == Keys[index].Tick)
        {
            return new ShotKey(0, Vector3.Zero, Vector3.Zero, 0);
        }

        ShotKey before = Keys[index - 1];
        ShotKey after = Keys[index + 1];
        float span = after.Tick - before.Tick;
        return new ShotKey(0, (after.Eye - before.Eye) / span, (after.Look - before.Look) / span, (after.Angle - before.Angle) / span);
    }
}
