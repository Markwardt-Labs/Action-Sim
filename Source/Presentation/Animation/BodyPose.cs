namespace Markwardt.LingeringSky;

/// <summary>How a body holds itself at one moment: a rotation for every bone and the place of the hips.</summary>
internal sealed class BodyPose
{
    /// <summary>The bones from the waist up, for poses that only take the upper body.</summary>
    public static readonly bool[] Upper = [.. Enum.GetValues<BodyBone>().Select(bone => bone is >= BodyBone.Spine and <= BodyBone.RightHand)];

    /// <summary>The rotation of every bone against the bone it hangs on.</summary>
    public Quaternion[] Rotations { get; } = [.. Enumerable.Repeat(Quaternion.Identity, BodyRig.Count)];

    /// <summary>Where the hips are above the ground the body stands on.</summary>
    public Vector3 Hips { get; set; } = new(0, 0.9f, 0);

    /// <summary>Takes over another pose.</summary>
    /// <param name="other">The pose to copy.</param>
    public void Copy(BodyPose other)
    {
        Array.Copy(other.Rotations, Rotations, Rotations.Length);
        Hips = other.Hips;
    }

    /// <summary>Moves toward another pose.</summary>
    /// <param name="other">The other pose.</param>
    /// <param name="weight">How far to go: nothing at zero, all the way at one.</param>
    public void Blend(BodyPose other, float weight)
    {
        if (weight <= 0)
        {
            return;
        }

        if (weight >= 1)
        {
            Copy(other);
            return;
        }

        for (int bone = 0; bone < Rotations.Length; bone++)
        {
            Rotations[bone] = Rotations[bone].Slerp(other.Rotations[bone], weight);
        }

        Hips = Hips.Lerp(other.Hips, weight);
    }

    /// <summary>Moves some of the bones toward another pose and leaves the hips where they are.</summary>
    /// <param name="other">The other pose.</param>
    /// <param name="mask">Which bones to move.</param>
    /// <param name="weight">How far to go.</param>
    public void Overlay(BodyPose other, bool[] mask, float weight)
    {
        if (weight <= 0)
        {
            return;
        }

        for (int bone = 0; bone < Rotations.Length; bone++)
        {
            if (mask[bone])
            {
                Rotations[bone] = Rotations[bone].Slerp(other.Rotations[bone], Math.Min(weight, 1));
            }
        }
    }
}
