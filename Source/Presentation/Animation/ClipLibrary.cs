namespace Markwardt.LingeringSky;

/// <summary>The animations humanoid bodies are shown with.</summary>
internal interface IClipLibrary
{
    /// <summary>The skeleton the animations are for.</summary>
    BodyRig Rig { get; }

    /// <summary>Gets an animation.</summary>
    /// <param name="name">The file and the animation in it, such as <c>UAL1/Idle</c>.</param>
    /// <param name="isMirrored">Whether left and right are swapped.</param>
    /// <returns>The animation, which stands still when there is none by that name.</returns>
    BodyClip Clip(string name, bool isMirrored = false);

    /// <summary>Tells whether there is an animation by a name.</summary>
    /// <param name="name">The file and the animation in it.</param>
    /// <returns>Whether it exists.</returns>
    bool Has(string name);
}

/// <summary>
/// Reads the animation files under <c>Assets/Animations</c> and samples what is asked for. The files are imported onto the humanoid
/// profile, so their tracks are named after its bones and both files share one skeleton. Where a body goes is up to the simulation,
/// so the path of the root is left out and only what the hips do above it is kept. The import straightens the skeleton at rest, so
/// the rest is not the pose the animations were made around: each file brings that pose along as a clip of its own, and every
/// animation is kept as what it turns each bone away from it, applied to the rest. A body built around the skeleton at rest then
/// stands the way it was built whenever an animation is at ease.
/// </summary>
internal sealed class ClipLibrary : IClipLibrary
{
    private readonly string root = "res://Assets/Animations/";
    private readonly string ease = "A_TPose";
    private readonly float rate = 30;
    private readonly Dictionary<(string Name, bool IsMirrored), BodyClip> clips = [];
    private readonly Dictionary<string, AnimationLibrary> files = [];
    private readonly Dictionary<string, Quaternion[]> eases = [];
    private BodyRig? rig;

    /// <inheritdoc />
    public BodyRig Rig => rig ??= Open("UAL1").Rig;

    /// <inheritdoc />
    public BodyClip Clip(string name, bool isMirrored = false)
    {
        if (!clips.TryGetValue((name, isMirrored), out BodyClip? clip))
        {
            clip = Bake(name, isMirrored);
            clips.Add((name, isMirrored), clip);
        }

        return clip;
    }

    /// <inheritdoc />
    public bool Has(string name)
    {
        string[] parts = name.Split('/');
        return parts.Length == 2 && ResourceLoader.Exists($"{root}{parts[0]}.glb") && Open(parts[0]).Animations.HasAnimation(parts[1]);
    }

    private BodyClip Bake(string name, bool isMirrored)
    {
        string[] parts = name.Split('/');
        BodyRig body = Rig;
        Quaternion[] rest = [.. body.Rests.Select(bone => bone.Basis.GetRotationQuaternion())];

        if (!Has(name))
        {
            GD.PushWarning($"There is no animation '{name}'.");
            return new BodyClip(name, 1, rate, [.. rest, .. rest], [body.Rests[0].Origin, body.Rests[0].Origin]);
        }

        Animation animation = Open(parts[0]).Animations.GetAnimation(parts[1]);
        Quaternion[] atEase = Ease(body, parts[0], rest);
        int[] tracks = Tracks(animation);
        int place = animation.FindTrack("%GeneralSkeleton:Hips", Animation.TrackType.Position3D);
        float length = (float)animation.Length;
        int samples = Math.Max(2, (int)MathF.Ceiling(length * rate) + 1);
        Quaternion[] rotations = new Quaternion[samples * BodyRig.Count];
        Vector3[] hips = new Vector3[samples];
        Quaternion[] pose = new Quaternion[BodyRig.Count];

        for (int sample = 0; sample < samples; sample++)
        {
            double time = Math.Min(length, sample / rate);

            for (int bone = 0; bone < BodyRig.Count; bone++)
            {
                pose[bone] = tracks[bone] < 0 ? rest[bone] : animation.RotationTrackInterpolate(tracks[bone], time).Normalized();
            }

            hips[sample] = place < 0 ? body.Rests[0].Origin : animation.PositionTrackInterpolate(place, time) * body.MotionScale;
            Straighten(body, pose, atEase);

            if (isMirrored)
            {
                Mirror(body, pose);
                hips[sample] = hips[sample] with { X = -hips[sample].X };
            }

            pose.CopyTo(rotations, sample * BodyRig.Count);
        }

        return new BodyClip(name, length, rate, rotations, hips);
    }

    private int[] Tracks(Animation animation)
        => [.. Enum.GetNames<BodyBone>().Select(bone => animation.FindTrack($"%GeneralSkeleton:{bone}", Animation.TrackType.Rotation3D))];

    // Where each bone points, seen from the ground, in the pose a file's animations were made around.
    private Quaternion[] Ease(BodyRig body, string file, Quaternion[] rest)
    {
        if (!eases.TryGetValue(file, out Quaternion[]? atEase))
        {
            AnimationLibrary animations = Open(file).Animations;
            Animation? animation = animations.HasAnimation(ease) ? animations.GetAnimation(ease) : null;
            int[] tracks = animation is null ? [] : Tracks(animation);
            atEase = new Quaternion[BodyRig.Count];

            for (int bone = 0; bone < BodyRig.Count; bone++)
            {
                Quaternion own = animation is null || tracks[bone] < 0 ? rest[bone] : animation.RotationTrackInterpolate(tracks[bone], 0).Normalized();
                atEase[bone] = (body.Parents[bone] < 0 ? own : atEase[body.Parents[bone]] * own).Normalized();
            }

            eases.Add(file, atEase);
        }

        return atEase;
    }

    // Each bone is turned as far from its rest as the animation turns it from the pose it was made around.
    private void Straighten(BodyRig body, Quaternion[] pose, Quaternion[] atEase)
    {
        Quaternion[] turned = new Quaternion[BodyRig.Count];
        Quaternion[] straight = new Quaternion[BodyRig.Count];

        for (int bone = 0; bone < BodyRig.Count; bone++)
        {
            turned[bone] = (body.Parents[bone] < 0 ? pose[bone] : turned[body.Parents[bone]] * pose[bone]).Normalized();
            straight[bone] = (turned[bone] * atEase[bone].Inverse() * body.GlobalRests[bone].Basis.GetRotationQuaternion()).Normalized();
        }

        for (int bone = 0; bone < BodyRig.Count; bone++)
        {
            pose[bone] = (body.Parents[bone] < 0 ? straight[bone] : straight[body.Parents[bone]].Inverse() * straight[bone]).Normalized();
        }
    }

    // Each bone takes what its twin on the other side does, reflected: its turn away from rest is read against the ground, flipped left to right and applied to the twin's rest.
    private void Mirror(BodyRig body, Quaternion[] pose)
    {
        Quaternion[] turned = new Quaternion[BodyRig.Count];
        Quaternion[] flipped = new Quaternion[BodyRig.Count];

        for (int bone = 0; bone < BodyRig.Count; bone++)
        {
            turned[bone] = (body.Parents[bone] < 0 ? pose[bone] : turned[body.Parents[bone]] * pose[bone]).Normalized();
        }

        for (int bone = 0; bone < BodyRig.Count; bone++)
        {
            int twin = body.Opposites[bone];
            Quaternion away = turned[twin] * body.GlobalRests[twin].Basis.GetRotationQuaternion().Inverse();
            flipped[bone] = (new Quaternion(away.X, -away.Y, -away.Z, away.W) * body.GlobalRests[bone].Basis.GetRotationQuaternion()).Normalized();
        }

        for (int bone = 0; bone < BodyRig.Count; bone++)
        {
            pose[bone] = (body.Parents[bone] < 0 ? flipped[bone] : flipped[body.Parents[bone]].Inverse() * flipped[bone]).Normalized();
        }
    }

    private (AnimationLibrary Animations, BodyRig Rig) Open(string file)
    {
        if (files.TryGetValue(file, out AnimationLibrary? known) && rig is not null)
        {
            return (known, rig);
        }

        Node scene = ResourceLoader.Load<PackedScene>($"{root}{file}.glb").Instantiate();
        AnimationPlayer player = scene.FindChildren("*", nameof(AnimationPlayer), true, false).OfType<AnimationPlayer>().First();
        Skeleton3D skeleton = scene.FindChildren("*", nameof(Skeleton3D), true, false).OfType<Skeleton3D>().First();
        AnimationLibrary animations = player.GetAnimationLibrary(player.GetAnimationLibraryList()[0]);
        rig ??= new BodyRig(skeleton);
        scene.Free();
        files[file] = animations;
        return (animations, rig);
    }
}
