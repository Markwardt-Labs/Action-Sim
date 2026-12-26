namespace Markwardt.ActionSim;

/// <summary>
/// A humanoid body on the bones of a skeleton: a surface that bends with all of them and carries tails of hair and cloth that swing by
/// themselves, and models that hang on single bones, such as what it holds. Everything is placed where it is when the body stands at
/// rest with its arms out, which is how a look is easiest to describe.
/// </summary>
internal sealed partial class Puppet : Node3D
{
    /// <summary>Builds the bones.</summary>
    /// <param name="rig">The skeleton.</param>
    /// <param name="kit">The shapes and materials.</param>
    public Puppet(BodyRig rig, IModelKit kit)
    {
        this.rig = rig;
        this.kit = kit;
        rests = [.. rig.Rests];
        globalRests = [.. rig.GlobalRests];
        AddChild(pivot);

        for (int bone = 0; bone < BodyRig.Count; bone++)
        {
            Node3D node = new() { Name = ((BodyBone)bone).ToString(), Transform = rig.Rests[bone] };
            bones[bone] = node;
            (rig.Parents[bone] < 0 ? pivot : bones[rig.Parents[bone]]).AddChild(node);
        }
    }

    private readonly BodyRig rig;
    private readonly IModelKit kit;
    private readonly Node3D pivot = new() { Name = "Pivot" };
    private readonly Node3D[] bones = new Node3D[BodyRig.Count];
    private readonly Transform3D[] rests;
    private readonly Transform3D[] globalRests;
    private readonly List<GeometryInstance3D> parts = [];
    private readonly List<Node3D> mounts = [];
    private readonly Dictionary<GeometryInstance3D, Material> solid = [];
    private readonly List<(SpringChain Chain, int First, Vector3[] Tips, Vector3[] Before)> tails = [];
    private readonly List<(int Bone, BodyBone Over)> laps = [];
    private readonly Vector3 middle = new(0, 0.95f, 0);
    private readonly float widestSwing = 1.25f;
    private Skeleton3D? frame;
    private MeshInstance3D? surface;
    private Color flash;
    private float fade = 1;
    private float faint;
    private Vector3 raised;
    private Vector3 stood;
    private bool isSettled;

    /// <summary>The skeleton.</summary>
    public BodyRig Rig => rig;

    /// <summary>The shapes and materials the parts are made of.</summary>
    public IModelKit Kit => kit;

    /// <summary>How far arms that hang down are held away from the body besides what the animations do, in radians, for a body whose hips are wide for its shoulders.</summary>
    public float Spread { get; set; }

    /// <summary>How far the tails go along when the whole body moves, instead of being blown back: none of the way at zero, all of it at one.</summary>
    public float Stillness { get; init; }

    /// <summary>How much further from the ground this body has its hips than the animations do.</summary>
    public Vector3 Rise => raised;

    /// <summary>Gets the node of a bone, for what has to be hung on it by hand.</summary>
    /// <param name="bone">The bone.</param>
    /// <returns>The node.</returns>
    public Node3D Bone(BodyBone bone)
        => bones[(int)bone];

    /// <summary>Gets where the joint of a bone is while the body stands at rest, which is up to the surface it wears.</summary>
    /// <param name="bone">The bone.</param>
    /// <returns>The place.</returns>
    public Vector3 Joint(BodyBone bone)
        => globalRests[(int)bone].Origin;

    /// <summary>Gets where something is that both hands carry: between their palms, upright and facing as the body does.</summary>
    /// <returns>The place, seen from the ground the body stands on.</returns>
    public Transform3D Between()
    {
        Vector3 left = Palm(BodyBone.LeftHand);
        Vector3 right = Palm(BodyBone.RightHand);
        Vector3 across = left - right;
        across = across.Length() < 0.02f || across.X < 0.2f * across.Length() ? Vector3.Right : across.Normalized();
        Vector3 ahead = across.Cross(Vector3.Up).Normalized();
        return new Transform3D(new Basis(across, ahead.Cross(across), ahead), (left + right) * 0.5f);
    }

    /// <summary>Gets where the inside of a closed hand is.</summary>
    /// <param name="side">One for the left hand, minus one for the right.</param>
    /// <returns>The place, seen from the ground the body stands on.</returns>
    public Vector3 Grip(int side)
        => Palm(side > 0 ? BodyBone.LeftHand : BodyBone.RightHand);

    /// <summary>Removes the surface and every mount with what hangs on it, so that another look can be put on.</summary>
    public void Strip()
    {
        foreach (Node3D node in parts.Concat(mounts))
        {
            node.GetParent()?.RemoveChild(node);
            node.QueueFree();
        }

        parts.Clear();
        solid.Clear();
        mounts.Clear();
        tails.Clear();
        laps.Clear();
        surface = null;
        Place(null);

        if (frame is not null)
        {
            pivot.RemoveChild(frame);
            frame.QueueFree();
            frame = null;
        }
    }

    /// <summary>Puts on a surface that bends with the bones.</summary>
    /// <param name="mesh">The surface, whose corners follow the bones of the skeleton and, after those, the bones of the tails.</param>
    /// <param name="material">Its material.</param>
    /// <param name="chains">The tails that swing on the body.</param>
    /// <param name="joints">Where the joint of each bone is while this body stands at rest, or null for where the skeleton has them.</param>
    public void Wear(Mesh mesh, Material material, IReadOnlyList<SpringChain> chains, IReadOnlyList<Vector3>? joints = null)
    {
        Place(joints);
        frame = new Skeleton3D { Name = "Frame" };

        for (int bone = 0; bone < BodyRig.Count; bone++)
        {
            frame.AddBone(((BodyBone)bone).ToString());
            frame.SetBoneParent(bone, rig.Parents[bone]);
            frame.SetBoneRest(bone, rests[bone]);
        }

        foreach (SpringChain chain in chains)
        {
            int first = frame.GetBoneCount();

            for (int joint = 0; joint + 1 < chain.Joints.Count; joint++)
            {
                frame.AddBone($"Tail{first + joint}");
                frame.SetBoneParent(first + joint, joint == 0 ? (int)chain.Root : first + joint - 1);
                frame.SetBoneRest(first + joint, joint == 0 ? globalRests[(int)chain.Root].AffineInverse() * new Transform3D(Basis.Identity, chain.Joints[0]) : new Transform3D(Basis.Identity, chain.Joints[joint] - chain.Joints[joint - 1]));
            }

            if (chain.Over is { } over)
            {
                laps.Add((first, over));
                continue;
            }

            tails.Add((chain, first, new Vector3[chain.Joints.Count - 1], new Vector3[chain.Joints.Count - 1]));
        }

        frame.ResetBonePoses();
        pivot.AddChild(frame);
        surface = new MeshInstance3D { Mesh = mesh, MaterialOverride = material, Skin = frame.CreateSkinFromRestTransforms(), Skeleton = new NodePath(".."), CustomAabb = new Aabb(new Vector3(-1.6f, -0.6f, -1.6f), new Vector3(3.2f, 3.4f, 3.2f)) };
        frame.AddChild(surface);
        Track(surface);
        isSettled = false;
    }

    /// <summary>Changes a picture the material of the surface is drawn with.</summary>
    /// <param name="name">The name of the picture in the shader.</param>
    /// <param name="picture">The picture.</param>
    public void Paint(string name, Texture2D picture)
    {
        if (surface is null)
        {
            return;
        }

        foreach (Material? skin in new[] { solid.GetValueOrDefault(surface), surface.MaterialOverride, surface.MaterialOverride?.NextPass })
        {
            (skin as ShaderMaterial)?.SetShaderParameter(name, picture);
        }
    }

    /// <summary>Lets the tails hang still, for a body that was just put somewhere else.</summary>
    public void Settle()
        => isSettled = false;

    /// <summary>Lets the tails swing behind the bones they hang on.</summary>
    /// <param name="delta">The seconds since the last call.</param>
    public void Sway(float delta)
    {
        if (frame is null || !IsInsideTree())
        {
            return;
        }

        float step = MathF.Min(delta, 0.034f) * 60;
        Vector3 along = (GlobalPosition - stood) * Stillness;
        stood = GlobalPosition;

        foreach ((SpringChain chain, int first, Vector3[] tips, Vector3[] before) in tails)
        {
            Transform3D root = bones[(int)chain.Root].GlobalTransform;
            float scale = root.Basis.Scale.X;
            Quaternion turned = root.Basis.GetRotationQuaternion() * globalRests[(int)chain.Root].Basis.GetRotationQuaternion().Inverse();
            Quaternion carried = root.Basis.GetRotationQuaternion();
            Vector3 joint = root * (globalRests[(int)chain.Root].AffineInverse() * chain.Joints[0]);

            for (int segment = 0; segment < tips.Length; segment++)
            {
                Vector3 rest = chain.Joints[segment + 1] - chain.Joints[segment];
                float length = rest.Length() * scale;
                Vector3 ideal = (turned * rest).Normalized();

                if (!isSettled)
                {
                    tips[segment] = before[segment] = joint + (ideal * length);
                }
                else if (Stillness > 0)
                {
                    tips[segment] += along;
                    before[segment] += along;
                }

                Vector3 next = tips[segment] + ((tips[segment] - before[segment]) * MathF.Pow(1 - chain.Drag, step)) + (ideal * chain.Stiffness * 0.02f * scale * step) + (Vector3.Down * chain.Weight * 0.008f * scale * step);
                Vector3 heading = (next - joint).Normalized();
                float swing = ideal.AngleTo(heading);

                if (swing > widestSwing)
                {
                    heading = ideal.Slerp(heading, widestSwing / swing).Normalized();
                }

                before[segment] = tips[segment];
                tips[segment] = joint + (heading * length);
                Quaternion bent = (new Quaternion(ideal, heading) * turned).Normalized();
                frame.SetBonePoseRotation(first + segment, (carried.Inverse() * bent).Normalized());
                carried = bent;
                turned = bent;
                joint = tips[segment];
            }
        }

        isSettled = true;
    }

    /// <summary>Hangs an empty node on a bone, for a model to be hung on.</summary>
    /// <param name="bone">The bone that carries it.</param>
    /// <param name="place">Where it is while the body stands at rest.</param>
    /// <returns>The node.</returns>
    public Node3D Mount(BodyBone bone, Transform3D place)
    {
        Node3D mount = new() { Transform = globalRests[(int)bone].AffineInverse() * place };
        bones[(int)bone].AddChild(mount);
        mounts.Add(mount);
        return mount;
    }

    /// <summary>Hangs a painted model on a mount: a weapon in a hand, a crown over the head.</summary>
    /// <param name="mount">The mount.</param>
    /// <param name="model">The model.</param>
    /// <param name="material">What it is shown with, or null for its own material.</param>
    public void Hang(Node3D mount, PaintedModel model, Material? material = null)
    {
        MeshInstance3D part = new() { Mesh = model.Part(0), MaterialOverride = material ?? model.Material };
        mount.AddChild(part);
        Track(part);
    }

    /// <summary>Makes a part that is not hung on a bone take part in flashing and fading.</summary>
    /// <param name="part">The part.</param>
    public void Track(GeometryInstance3D part)
    {
        parts.Add(part);
        part.SetInstanceShaderParameter("flash", flash);
        part.SetInstanceShaderParameter("fade", fade);
        part.SetInstanceShaderParameter("faint", faint);
        Veil(part);
    }

    /// <summary>Has a mount that is not hung on a bone go when the look is taken off.</summary>
    /// <param name="mount">The mount.</param>
    public void Track(Node3D mount)
        => mounts.Add(mount);

    /// <summary>Poses the body.</summary>
    /// <param name="pose">The pose.</param>
    /// <param name="ease">How much of the spread the arms are given: none at zero, for both hands on one thing, which would be torn from it.</param>
    public void Apply(BodyPose pose, float ease = 1)
    {
        for (int bone = 0; bone < BodyRig.Count; bone++)
        {
            Quaternion turn = (BodyBone)bone switch
            {
                BodyBone.LeftUpperArm => Aside(bone, pose.Rotations[bone], Spread * ease),
                BodyBone.RightUpperArm => Aside(bone, pose.Rotations[bone], -Spread * ease),
                _ => pose.Rotations[bone]
            };
            bones[bone].Transform = new Transform3D(new Basis(turn), bone == 0 ? pose.Hips + raised : rests[bone].Origin);
            frame?.SetBonePoseRotation(bone, turn);
        }

        frame?.SetBonePosePosition(0, pose.Hips + raised);

        foreach ((int bone, BodyBone over) in laps)
        {
            frame?.SetBonePoseRotation(bone, Lap(pose, over));
        }
    }

    /// <summary>Turns the whole body about its middle, for flips and spins that no animation holds.</summary>
    /// <param name="turn">The turn.</param>
    /// <param name="lift">How far the body is raised.</param>
    public void Swing(Quaternion turn, float lift = 0)
        => pivot.Transform = new Transform3D(new Basis(turn), middle + new Vector3(0, lift, 0) - (turn * middle));

    /// <summary>Lights the whole body up in a color.</summary>
    /// <param name="color">The color, whose alpha is the strength.</param>
    public void Flash(Color color)
    {
        if (color != flash)
        {
            flash = color;

            foreach (GeometryInstance3D part in parts)
            {
                part.SetInstanceShaderParameter("flash", color);
            }
        }
    }

    /// <summary>Makes the body more or less see-through.</summary>
    /// <param name="amount">One for solid, zero for gone.</param>
    public void Fade(float amount)
    {
        if (!Mathf.IsEqualApprox(amount, fade))
        {
            fade = amount;

            foreach (GeometryInstance3D part in parts)
            {
                part.SetInstanceShaderParameter("fade", amount);
            }
        }
    }

    /// <summary>Makes the body pale and see-through, like something half forgotten.</summary>
    /// <param name="amount">Zero for one who is all there, one for one who is gone.</param>
    public void Pale(float amount)
    {
        if (!Mathf.IsEqualApprox(amount, faint))
        {
            faint = amount;

            foreach (GeometryInstance3D part in parts)
            {
                part.SetInstanceShaderParameter("faint", amount);
                Veil(part);
            }
        }
    }

    // Only what is faint is drawn with a material one can see through, since those are drawn later and cost more.
    private void Veil(GeometryInstance3D part)
    {
        if (faint > 0 && !solid.ContainsKey(part) && part.MaterialOverride is ShaderMaterial skin)
        {
            solid.Add(part, skin);
            part.MaterialOverride = kit.Faint(skin);
        }
        else if (faint <= 0 && solid.Remove(part, out Material? before))
        {
            part.MaterialOverride = before;
        }
    }

    // Cloth over the legs is lifted by the one that is further ahead. On the other side it hangs somewhat lower, the more so the further the legs are apart, but never behind the hips.
    private Quaternion Lap(BodyPose pose, BodyBone over)
    {
        Quaternion hips = globalRests[0].Basis.GetRotationQuaternion();
        Vector3 Way(BodyBone leg)
            => (hips * pose.Rotations[(int)leg] * globalRests[(int)leg].Basis.GetRotationQuaternion().Inverse()) * Vector3.Down;
        float Lift(Vector3 way)
            => MathF.Max(MathF.Atan2(way.Z, -way.Y), 0);
        Vector3 own = Way(over);
        float other = Lift(Way(over == BodyBone.LeftUpperLeg ? BodyBone.RightUpperLeg : BodyBone.LeftUpperLeg));
        float lift = Lift(own);
        float behind = MathF.Max(other - lift, 0);
        float raise = MathF.Max(lift, other - (0.45f * behind * behind));
        float ahead = MathF.Sqrt(1 - (own.X * own.X));
        return (hips.Inverse() * new Quaternion(Vector3.Down, new Vector3(own.X, -MathF.Cos(raise) * ahead, MathF.Sin(raise) * ahead))).Normalized();
    }

    private Vector3 Palm(BodyBone hand)
    {
        Transform3D place = Transform3D.Identity;

        for (int bone = (int)hand; bone >= 0; bone = rig.Parents[bone])
        {
            place = bones[bone].Transform * place;
        }

        Vector3 wrist = globalRests[(int)hand].Origin;
        return pivot.Transform * place * (globalRests[(int)hand].AffineInverse() * (wrist + new Vector3(MathF.Sign(wrist.X) * 0.07f, -0.03f, 0)));
    }

    // Turns an upper arm about the axis from the back of the body to its front, as far as it hangs. One that is lifted is clear of the hips anyway, and what it holds is aimed.
    private Quaternion Aside(int bone, Quaternion turn, float angle)
    {
        Quaternion carrier = globalRests[rig.Parents[bone]].Basis.GetRotationQuaternion();
        float hanging = Math.Clamp((-(carrier * (turn * Vector3.Up)).Y - 0.6f) / 0.25f, 0, 1);
        return carrier.Inverse() * new Quaternion(Vector3.Back, angle * hanging) * carrier * turn;
    }

    // Bones keep the way they point at rest, whatever body they carry: only where their joints are is up to the body. One that stands on thick soles has its hips higher than the animations do.
    private void Place(IReadOnlyList<Vector3>? joints)
    {
        for (int bone = 0; bone < BodyRig.Count; bone++)
        {
            globalRests[bone] = joints is null ? rig.GlobalRests[bone] : new Transform3D(rig.GlobalRests[bone].Basis, joints[bone]);
            rests[bone] = rig.Parents[bone] < 0 ? globalRests[bone] : globalRests[rig.Parents[bone]].AffineInverse() * globalRests[bone];
            bones[bone].Position = rests[bone].Origin;
        }

        raised = globalRests[0].Origin - rig.GlobalRests[0].Origin;
    }
}
