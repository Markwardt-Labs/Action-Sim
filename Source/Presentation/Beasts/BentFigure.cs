namespace Markwardt.LingeringSky;

/// <summary>A body whose single painted surface bends with joints that are moved by hand, for creatures that are no humans and should show no seams.</summary>
internal sealed partial class BentFigure : Node3D
{
    /// <summary>Builds the joints and wraps the surface around them.</summary>
    /// <param name="model">The surface, whose corners follow the joints by their numbers.</param>
    /// <param name="bones">The joints. Each comes after the one it hangs on.</param>
    /// <param name="reach">How far from its feet the body can get in any pose, in meters, beyond which it is not drawn.</param>
    public BentFigure(PaintedModel model, IReadOnlyList<BeastBone> bones, float reach)
    {
        joints = new Node3D[bones.Count];
        rests = new Vector3[bones.Count];
        held = new Transform3D[bones.Count];
        parents = [.. bones.Select(bone => bone.Parent)];

        for (int bone = 0; bone < bones.Count; bone++)
        {
            (int parent, Vector3 place) = (bones[bone].Parent, bones[bone].Place);
            rests[bone] = parent < 0 ? place : place - bones[parent].Place;
            joints[bone] = new Node3D { Position = rests[bone] };
            (parent < 0 ? this : joints[parent]).AddChild(joints[bone]);
            frame.AddBone($"Bone{bone}");
            frame.SetBoneParent(bone, parent);
            frame.SetBoneRest(bone, new Transform3D(Basis.Identity, rests[bone]));
        }

        frame.ResetBonePoses();
        AddChild(frame);
        surface = new MeshInstance3D { Mesh = model.Part(), MaterialOverride = model.Material, Skin = frame.CreateSkinFromRestTransforms(), Skeleton = new NodePath(".."), CustomAabb = new Aabb(Vector3.One * -reach, Vector3.One * reach * 2) };
        frame.AddChild(surface);
    }

    private readonly Node3D[] joints;
    private readonly Vector3[] rests;
    private readonly int[] parents;
    private readonly Transform3D[] held;
    private readonly Skeleton3D frame = new();
    private readonly MeshInstance3D surface;
    private Color flash;
    private float fade = 1;

    /// <summary>Gets a joint, to turn it or to hang something on it.</summary>
    /// <param name="bone">Its number.</param>
    public Node3D this[int bone] => joints[bone];

    /// <summary>Gets where a joint is at rest, seen from the one it hangs on.</summary>
    /// <param name="bone">Its number.</param>
    /// <returns>The place.</returns>
    public Vector3 Rest(int bone)
        => rests[bone];

    /// <summary>Gets the joint another one hangs on.</summary>
    /// <param name="bone">The number of the other one.</param>
    /// <returns>The joint, or the figure itself for the first one.</returns>
    public Node3D Parent(int bone)
        => parents[bone] < 0 ? this : joints[parents[bone]];

    /// <summary>Turns and moves every joint back to rest, which is where a pose is made from.</summary>
    public void Relax()
    {
        for (int bone = 0; bone < joints.Length; bone++)
        {
            joints[bone].Transform = new Transform3D(Basis.Identity, rests[bone]);
        }
    }

    /// <summary>Turns a joint: first about its length, then up and down, then aside.</summary>
    /// <param name="bone">Its number.</param>
    /// <param name="pitch">How far what lies ahead of it is turned down, in radians.</param>
    /// <param name="yaw">How far it is turned aside.</param>
    /// <param name="roll">How far it is rolled.</param>
    public void Turn(int bone, float pitch, float yaw = 0, float roll = 0)
        => joints[bone].Basis = Basis.FromEuler(new Vector3(pitch, yaw, roll));

    /// <summary>Moves a joint away from where it is at rest.</summary>
    /// <param name="bone">Its number.</param>
    /// <param name="offset">How far.</param>
    public void Shift(int bone, Vector3 offset)
        => joints[bone].Position = rests[bone] + offset;

    /// <summary>Makes what hangs on a joint larger or smaller, on top of how it is turned.</summary>
    /// <param name="bone">Its number.</param>
    /// <param name="size">The factor along each axis.</param>
    public void Swell(int bone, Vector3 size)
        => joints[bone].Basis *= Basis.FromScale(size.Max(Vector3.One * 0.01f));

    /// <summary>Remembers the pose as it is now, to go over from it into the next one.</summary>
    public void Hold()
    {
        for (int bone = 0; bone < joints.Length; bone++)
        {
            held[bone] = joints[bone].Transform;
        }
    }

    /// <summary>Blends the pose with the one that was remembered.</summary>
    /// <param name="share">How much of the new pose is shown, from zero to one.</param>
    public void Blend(float share)
    {
        for (int bone = 0; bone < joints.Length; bone++)
        {
            joints[bone].Transform = held[bone].InterpolateWith(joints[bone].Transform, share);
        }
    }

    /// <summary>Bends the surface to where the joints are now, which ends a pose.</summary>
    public void Settle()
    {
        for (int bone = 0; bone < joints.Length; bone++)
        {
            Transform3D pose = joints[bone].Transform;
            frame.SetBonePosePosition(bone, pose.Origin);
            frame.SetBonePoseRotation(bone, pose.Basis.GetRotationQuaternion());
            frame.SetBonePoseScale(bone, pose.Basis.Scale);
        }
    }

    /// <summary>Lights the whole figure up in a color.</summary>
    /// <param name="color">The color, whose alpha is the strength.</param>
    public void Flash(Color color)
    {
        if (color != flash)
        {
            flash = color;
            surface.SetInstanceShaderParameter("flash", color);
        }
    }

    /// <summary>Makes the figure more or less see-through.</summary>
    /// <param name="amount">One for solid, zero for gone.</param>
    public void Fade(float amount)
    {
        if (!Mathf.IsEqualApprox(amount, fade))
        {
            fade = amount;
            surface.SetInstanceShaderParameter("fade", amount);
        }
    }
}
