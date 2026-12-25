namespace Markwardt.ActionSim;

/// <summary>The look of a lancer: a lanky suit of dusk armor with a pointed helm, a buckler and a long lance.</summary>
internal sealed class LancerLook : IFoeLook
{
    private readonly Color plate = new(0.3f, 0.28f, 0.62f);
    private readonly Color dark = new(0.15f, 0.13f, 0.3f);
    private readonly Color brass = new(0.98f, 0.74f, 0.3f);
    private readonly Color glow = new(1, 0.3f, 0.6f);
    private readonly float lanceLength = 1.95f;

    /// <inheritdoc />
    public PuppetGear Dress(Puppet puppet)
    {
        puppet.Strip();
        IModelKit kit = puppet.Kit;
        Material armor = kit.Toon(plate, 0.5f);
        Material under = kit.Toon(dark);
        Material metal = kit.Toon(brass, 0.9f);
        Material light = kit.Toon(glow, 0, 2.2f, false);
        Material plume = kit.Toon(glow, 0, 0.4f);

        puppet.Ball(BodyBone.Hips, new Vector3(0, 0.94f, -0.03f), new Vector3(0.17f, 0.13f, 0.14f), under);
        puppet.Limb(BodyBone.Spine, new Vector3(0, 1, -0.02f), new Vector3(0, 1.2f, 0), 0.11f, 0.14f, under);
        puppet.Ball(BodyBone.UpperChest, new Vector3(0, 1.34f, 0), new Vector3(0.25f, 0.19f, 0.18f), armor);
        puppet.Add(BodyBone.UpperChest, kit.Plate(0.03f, new Vector2(-0.09f, 0.08f), new Vector2(0.09f, 0.08f), new Vector2(0, -0.12f)), light, new Transform3D(Basis.Identity, new Vector3(0, 1.34f, 0.172f)));
        puppet.Add(BodyBone.Spine, kit.Lathe(new Vector2(0.125f, -0.03f), new Vector2(0.14f, 0), new Vector2(0.125f, 0.03f)), metal, new Transform3D(Basis.FromScale(new Vector3(1, 1, 0.9f)), new Vector3(0, 1.05f, -0.02f)));
        puppet.Add(BodyBone.Neck, kit.Lathe(new Vector2(0.11f, -0.03f), new Vector2(0.15f, 0), new Vector2(0.12f, 0.05f)), metal, new Transform3D(Basis.Identity, new Vector3(0, 1.47f, -0.045f)));

        puppet.Add(BodyBone.Head, kit.Lathe(new Vector2(0, -0.17f), new Vector2(0.12f, -0.13f), new Vector2(0.175f, 0), new Vector2(0.15f, 0.12f), new Vector2(0.07f, 0.26f), new Vector2(0, 0.44f)), armor, new Transform3D(new Basis(Vector3.Right, -0.14f), new Vector3(0, 1.68f, -0.05f)));
        puppet.Add(BodyBone.Head, kit.Box(new Vector3(0.22f, 0.036f, 0.06f)), light, new Transform3D(Basis.Identity, new Vector3(0, 1.7f, 0.1f)));
        puppet.Ball(BodyBone.Head, new Vector3(0, 1.6f, 0.03f), new Vector3(0.1f, 0.06f, 0.11f), metal);
        puppet.Spike(BodyBone.Head, new Vector3(0, 2.02f, -0.12f), new Vector3(0, 1.84f, -0.52f), 0.07f, plume);
        puppet.Spike(BodyBone.Head, new Vector3(0, 1.94f, -0.12f), new Vector3(0, 1.66f, -0.4f), 0.06f, plume);

        foreach (int side in new[] { 1, -1 })
        {
            Arm(puppet, side, armor, under, metal);
            Leg(puppet, side, armor, under, metal);
        }

        puppet.Add(BodyBone.LeftLowerArm, kit.Lathe(new Vector2(0, -0.035f), new Vector2(0.2f, -0.03f), new Vector2(0.25f, 0), new Vector2(0.2f, 0.03f), new Vector2(0, 0.06f)), armor, new Transform3D(Basis.Identity, new Vector3(0.64f, 1.56f, 0.026f)));
        puppet.Ball(BodyBone.LeftLowerArm, new Vector3(0.64f, 1.62f, 0.026f), new Vector3(0.07f, 0.035f, 0.07f), light);
        puppet.Add(BodyBone.LeftLowerArm, kit.Lathe(new Vector2(0.235f, -0.02f), new Vector2(0.265f, 0), new Vector2(0.235f, 0.02f)), metal, new Transform3D(Basis.Identity, new Vector3(0.64f, 1.56f, 0.026f)));

        List<Streamer> streamers = [];
        Node3D tail = puppet.Mount(BodyBone.Hips, new Transform3D(Basis.Identity, new Vector3(0, 0.98f, -0.15f)));
        MeshInstance3D cloth = new()
        {
            Mesh = kit.Plate(0.016f, new Vector2(-0.13f, 0), new Vector2(0.13f, 0), new Vector2(0.17f, -0.42f), new Vector2(0, -0.6f), new Vector2(-0.17f, -0.42f)),
            MaterialOverride = plume
        };
        tail.AddChild(cloth);
        puppet.Track(cloth);
        streamers.Add(new Streamer(tail, 0.2f, 0.16f, 2.6f));

        Node3D lance = puppet.Mount(BodyBone.RightHand, new Transform3D(new Basis(Vector3.Up, Vector3.Back, Vector3.Right), new Vector3(-0.845f, 1.47f, 0.035f)));
        Forge(puppet, kit, lance, under, metal, light);
        return new PuppetGear(lance, null, lanceLength, glow, streamers);
    }

    private void Arm(Puppet puppet, int side, Material armor, Material under, Material metal)
    {
        BodyBone upper = side > 0 ? BodyBone.LeftUpperArm : BodyBone.RightUpperArm;
        BodyBone lower = side > 0 ? BodyBone.LeftLowerArm : BodyBone.RightLowerArm;
        BodyBone hand = side > 0 ? BodyBone.LeftHand : BodyBone.RightHand;
        puppet.Ball(upper, new Vector3(side * 0.25f, 1.5f, 0.02f), new Vector3(0.13f, 0.11f, 0.12f), metal);
        puppet.Spike(upper, new Vector3(side * 0.27f, 1.56f, 0.02f), new Vector3(side * 0.44f, 1.72f, 0.02f), 0.055f, metal);
        puppet.Limb(upper, new Vector3(side * 0.27f, 1.474f, 0.024f), new Vector3(side * 0.5f, 1.474f, 0.024f), 0.052f, 0.046f, under);
        puppet.Limb(lower, new Vector3(side * 0.515f, 1.474f, 0.024f), new Vector3(side * 0.76f, 1.475f, 0.03f), 0.072f, 0.09f, armor);
        puppet.Ball(hand, new Vector3(side * 0.845f, 1.472f, 0.035f), new Vector3(0.09f, 0.075f, 0.08f), under);
    }

    private void Leg(Puppet puppet, int side, Material armor, Material under, Material metal)
    {
        BodyBone upper = side > 0 ? BodyBone.LeftUpperLeg : BodyBone.RightUpperLeg;
        BodyBone lower = side > 0 ? BodyBone.LeftLowerLeg : BodyBone.RightLowerLeg;
        BodyBone foot = side > 0 ? BodyBone.LeftFoot : BodyBone.RightFoot;
        BodyBone toes = side > 0 ? BodyBone.LeftToes : BodyBone.RightToes;
        float x = side * 0.089f;
        puppet.Limb(upper, new Vector3(x, 0.92f, 0), new Vector3(x, 0.56f, 0), 0.085f, 0.064f, under);
        puppet.Ball(lower, new Vector3(x, 0.532f, 0.025f), new Vector3(0.078f, 0.078f, 0.078f), metal);
        puppet.Limb(lower, new Vector3(x, 0.5f, 0), new Vector3(x, 0.15f, -0.02f), 0.068f, 0.1f, armor);
        puppet.Ball(foot, new Vector3(x, 0.072f, 0.04f), new Vector3(0.1f, 0.076f, 0.16f), armor);
        puppet.Spike(toes, new Vector3(x, 0.07f, 0.16f), new Vector3(x, 0.13f, 0.36f), 0.065f, metal);
    }

    // The lance runs along the Y axis of the node it is forged on, with the hand at the origin.
    private void Forge(Puppet puppet, IModelKit kit, Node3D mount, Material shaft, Material metal, Material light)
    {
        void Part(Mesh mesh, Material material, Vector3 place)
        {
            MeshInstance3D part = new() { Mesh = mesh, MaterialOverride = material, Position = place };
            mount.AddChild(part);
            puppet.Track(part);
        }

        Part(kit.Limb(1.75f, 0.03f, 0.026f), shaft, new Vector3(0, -0.55f, 0));
        Part(kit.Ball, metal, new Vector3(0, -0.55f, 0));
        mount.GetChild<MeshInstance3D>(1).Scale = Vector3.One * 0.055f;
        Part(kit.Lathe(new Vector2(0.03f, 0), new Vector2(0.17f, 0.05f), new Vector2(0.15f, 0.08f), new Vector2(0.03f, 0.34f)), metal, new Vector3(0, 0.09f, 0));
        Part(kit.Lathe(new Vector2(0.03f, 0), new Vector2(0.09f, 0.04f), new Vector2(0.06f, 0.3f), new Vector2(0, 0.77f)), kit.Toon(new Color(0.9f, 0.94f, 1), 1, 0.25f), new Vector3(0, 1.18f, 0));
        Part(kit.Lathe(new Vector2(0.095f, -0.02f), new Vector2(0.105f, 0), new Vector2(0.095f, 0.02f)), light, new Vector3(0, 1.22f, 0));
    }
}
