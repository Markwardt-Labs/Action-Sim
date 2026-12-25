namespace Markwardt.ActionSim;

/// <summary>
/// A humanoid body built from rigid parts that hang on the bones of a skeleton. Parts are placed where they are when the body stands
/// at rest with its arms out, which is how a look is easiest to describe.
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
    private readonly List<GeometryInstance3D> parts = [];
    private readonly Vector3 middle = new(0, 0.95f, 0);
    private Color flash;
    private float fade = 1;

    /// <summary>The skeleton.</summary>
    public BodyRig Rig => rig;

    /// <summary>The shapes and materials the parts are made of.</summary>
    public IModelKit Kit => kit;

    /// <summary>Gets the node of a bone, for what has to be hung on it by hand.</summary>
    /// <param name="bone">The bone.</param>
    /// <returns>The node.</returns>
    public Node3D Bone(BodyBone bone)
        => bones[(int)bone];

    /// <summary>Removes every part, so that another look can be put on.</summary>
    public void Strip()
    {
        foreach (GeometryInstance3D part in parts)
        {
            part.GetParent()?.RemoveChild(part);
            part.QueueFree();
        }

        parts.Clear();
    }

    /// <summary>Hangs a part on a bone.</summary>
    /// <param name="bone">The bone that carries it.</param>
    /// <param name="mesh">Its shape.</param>
    /// <param name="material">Its material.</param>
    /// <param name="place">Where it is while the body stands at rest.</param>
    /// <returns>The part.</returns>
    public MeshInstance3D Add(BodyBone bone, Mesh mesh, Material material, Transform3D place)
    {
        MeshInstance3D part = new() { Mesh = mesh, MaterialOverride = material, Transform = rig.GlobalRests[(int)bone].AffineInverse() * place };
        bones[(int)bone].AddChild(part);
        Track(part);
        return part;
    }

    /// <summary>Hangs an empty node on a bone, for parts that move by themselves.</summary>
    /// <param name="bone">The bone that carries it.</param>
    /// <param name="place">Where it is while the body stands at rest.</param>
    /// <returns>The node.</returns>
    public Node3D Mount(BodyBone bone, Transform3D place)
    {
        Node3D mount = new() { Transform = rig.GlobalRests[(int)bone].AffineInverse() * place };
        bones[(int)bone].AddChild(mount);
        return mount;
    }

    /// <summary>Makes a part that is not hung on a bone take part in flashing and fading.</summary>
    /// <param name="part">The part.</param>
    public void Track(GeometryInstance3D part)
    {
        parts.Add(part);
        part.SetInstanceShaderParameter("flash", flash);
        part.SetInstanceShaderParameter("fade", fade);
    }

    /// <summary>Adds a ball.</summary>
    /// <param name="bone">The bone that carries it.</param>
    /// <param name="center">Its middle at rest.</param>
    /// <param name="radii">Its radius along each axis.</param>
    /// <param name="material">Its material.</param>
    /// <returns>The part.</returns>
    public MeshInstance3D Ball(BodyBone bone, Vector3 center, Vector3 radii, Material material)
        => Add(bone, kit.Ball, material, new Transform3D(Basis.FromScale(radii), center));

    /// <summary>Adds a rounded limb between two points.</summary>
    /// <param name="bone">The bone that carries it.</param>
    /// <param name="from">Where it starts at rest.</param>
    /// <param name="to">Where it ends at rest.</param>
    /// <param name="fromRadius">The radius at the start.</param>
    /// <param name="toRadius">The radius at the end.</param>
    /// <param name="material">Its material.</param>
    /// <returns>The part.</returns>
    public MeshInstance3D Limb(BodyBone bone, Vector3 from, Vector3 to, float fromRadius, float toRadius, Material material)
        => Add(bone, kit.Limb(from.DistanceTo(to), fromRadius, toRadius), material, new Transform3D(Along(to - from), from));

    /// <summary>Adds a spike that narrows to a point.</summary>
    /// <param name="bone">The bone that carries it.</param>
    /// <param name="from">The middle of its base at rest.</param>
    /// <param name="to">Its point at rest.</param>
    /// <param name="radius">The radius of its base.</param>
    /// <param name="material">Its material.</param>
    /// <returns>The part.</returns>
    public MeshInstance3D Spike(BodyBone bone, Vector3 from, Vector3 to, float radius, Material material)
    {
        float length = MathF.Round(from.DistanceTo(to), 2);
        Mesh mesh = kit.Lathe(new Vector2(0, -radius * 0.5f), new Vector2(radius * 0.8f, -radius * 0.2f), new Vector2(radius, 0), new Vector2(radius * 0.62f, length * 0.5f), new Vector2(0, length));
        return Add(bone, mesh, material, new Transform3D(Along(to - from), from));
    }

    /// <summary>Poses the body.</summary>
    /// <param name="pose">The pose.</param>
    public void Apply(BodyPose pose)
    {
        for (int bone = 0; bone < BodyRig.Count; bone++)
        {
            bones[bone].Transform = new Transform3D(new Basis(pose.Rotations[bone]), bone == 0 ? pose.Hips : rig.Rests[bone].Origin);
        }
    }

    /// <summary>Turns the whole body about its middle, for flips and spins that no animation holds.</summary>
    /// <param name="yaw">The turn about the upright axis in radians.</param>
    /// <param name="pitch">The forward tumble in radians.</param>
    /// <param name="roll">The turn about the forward axis in radians.</param>
    /// <param name="lift">How far the body is raised.</param>
    public void Swing(float yaw, float pitch, float roll, float lift = 0)
    {
        Basis turn = new Basis(Vector3.Up, yaw) * new Basis(Vector3.Right, pitch) * new Basis(Vector3.Back, roll);
        pivot.Transform = new Transform3D(turn, middle + new Vector3(0, lift, 0) - (turn * middle));
    }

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

    // A basis whose Y axis runs along a direction, with the other two wherever they fall.
    private Basis Along(Vector3 direction)
    {
        Vector3 up = direction.Normalized();
        Vector3 side = MathF.Abs(up.Dot(Vector3.Forward)) > 0.95f ? up.Cross(Vector3.Right).Normalized() : up.Cross(Vector3.Forward).Normalized();
        return new Basis(side, up, side.Cross(up));
    }
}
