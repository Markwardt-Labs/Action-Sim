namespace Markwardt.ActionSim;

/// <summary>
/// The look of the boss: a tall king in bone-white armor whose chest is an empty ring around a burning core, with a blank mask,
/// a crown that floats above its head and a greatsword.
/// </summary>
internal sealed class RegentLook : IFoeLook
{
    private readonly Color bone = new(0.93f, 0.9f, 0.84f);
    private readonly Color dusk = new(0.17f, 0.12f, 0.3f);
    private readonly Color wine = new(0.66f, 0.12f, 0.3f);
    private readonly Color gilt = new(0.96f, 0.72f, 0.26f);
    private readonly Color core = new(1, 0.25f, 0.62f);
    private readonly float swordLength = 1.72f;

    /// <inheritdoc />
    public PuppetGear Dress(Puppet puppet)
    {
        puppet.Strip();
        IModelKit kit = puppet.Kit;
        Material armor = kit.Toon(bone, 0.6f);
        Material under = kit.Toon(dusk);
        Material cloth = kit.Toon(wine);
        Material metal = kit.Toon(gilt, 0.9f);
        Material light = kit.Toon(core, 0, 2.4f, false);
        Material hollow = kit.Toon(new Color(0.03f, 0.02f, 0.08f), 0, 0, false);

        puppet.Ball(BodyBone.Hips, new Vector3(0, 0.94f, -0.03f), new Vector3(0.18f, 0.15f, 0.15f), under);
        puppet.Limb(BodyBone.Spine, new Vector3(0, 1, -0.02f), new Vector3(0, 1.2f, 0), 0.115f, 0.15f, under);
        puppet.Add(BodyBone.Spine, kit.Lathe(new Vector2(0.135f, -0.035f), new Vector2(0.15f, 0), new Vector2(0.135f, 0.035f)), metal, new Transform3D(Basis.FromScale(new Vector3(1, 1, 0.9f)), new Vector3(0, 1.05f, -0.02f)));
        puppet.Ball(BodyBone.UpperChest, new Vector3(0, 1.34f, 0), new Vector3(0.26f, 0.2f, 0.18f), armor);
        puppet.Ball(BodyBone.UpperChest, new Vector3(0, 1.33f, 0.125f), new Vector3(0.105f, 0.105f, 0.07f), hollow);
        puppet.Ball(BodyBone.UpperChest, new Vector3(0, 1.33f, 0.17f), new Vector3(0.048f, 0.048f, 0.035f), light);
        puppet.Add(BodyBone.UpperChest, new TorusMesh { InnerRadius = 0.1f, OuterRadius = 0.135f, Rings = 20, RingSegments = 8 }, metal, new Transform3D(new Basis(Vector3.Right, MathF.PI * 0.5f), new Vector3(0, 1.33f, 0.16f)));
        puppet.Add(BodyBone.UpperChest, kit.Lathe(new Vector2(0.1f, -0.04f), new Vector2(0.21f, 0.12f), new Vector2(0.25f, 0.3f), new Vector2(0.24f, 0.31f)), cloth, new Transform3D(new Basis(Vector3.Right, 0.5f), new Vector3(0, 1.44f, -0.05f)));

        Head(puppet, kit, armor, under, metal, light);

        foreach (int side in new[] { 1, -1 })
        {
            Arm(puppet, side, armor, under, metal);
            Leg(puppet, side, armor, under, metal);
        }

        List<Streamer> streamers = [];
        Hang(puppet, streamers, BodyBone.UpperChest, new Vector3(0, 1.45f, -0.17f), 0, kit.Plate(0.02f, new Vector2(-0.24f, 0), new Vector2(0.24f, 0), new Vector2(0.42f, -0.95f), new Vector2(0.27f, -0.8f), new Vector2(0.14f, -1.02f), new Vector2(0, -0.82f), new Vector2(-0.14f, -1.02f), new Vector2(-0.27f, -0.8f), new Vector2(-0.42f, -0.95f)), under, 0.14f, 0.07f, 1.9f);

        foreach (int side in new[] { 1, -1 })
        {
            Hang(puppet, streamers, BodyBone.Hips, new Vector3(side * 0.1f, 1, -0.13f), side * 0.35f, kit.Plate(0.018f, new Vector2(-0.1f, 0), new Vector2(0.1f, 0), new Vector2(0.15f, -0.56f), new Vector2(0, -0.72f), new Vector2(-0.15f, -0.56f)), cloth, 0.14f, 0.1f, 2.4f + side);
            Hang(puppet, streamers, BodyBone.Hips, new Vector3(side * 0.19f, 1, -0.02f), side * 1.35f, kit.Plate(0.018f, new Vector2(-0.09f, 0), new Vector2(0.09f, 0), new Vector2(0.12f, -0.36f), new Vector2(0, -0.48f), new Vector2(-0.12f, -0.36f)), cloth, 0.1f, 0.05f, 2.9f + side);
        }

        Node3D halo = puppet.Mount(BodyBone.Head, new Transform3D(Basis.Identity, new Vector3(0, 1.95f, -0.06f)));
        Crown(puppet, kit, halo, metal, light);
        Node3D sword = puppet.Mount(BodyBone.RightHand, new Transform3D(new Basis(Vector3.Up, Vector3.Back, Vector3.Right), new Vector3(-0.845f, 1.47f, 0.035f)));
        Forge(puppet, kit, sword, under, metal, light);
        return new PuppetGear(sword, null, swordLength, core, streamers, halo);
    }

    private void Head(Puppet puppet, IModelKit kit, Material armor, Material under, Material metal, Material light)
    {
        puppet.Limb(BodyBone.Neck, new Vector3(0, 1.44f, -0.05f), new Vector3(0, 1.56f, -0.06f), 0.05f, 0.05f, under);
        puppet.Ball(BodyBone.Head, new Vector3(0, 1.675f, -0.06f), new Vector3(0.165f, 0.18f, 0.17f), under);
        puppet.Ball(BodyBone.Head, new Vector3(0, 1.655f, 0.035f), new Vector3(0.125f, 0.165f, 0.115f), armor);
        puppet.Add(BodyBone.Head, kit.Box(new Vector3(0.018f, 0.12f, 0.02f)), metal, new Transform3D(Basis.Identity, new Vector3(0, 1.76f, 0.118f)));

        foreach (int side in new[] { 1, -1 })
        {
            puppet.Add(BodyBone.Head, kit.Ball, light, new Transform3D(new Basis(Vector3.Up, side * 0.35f) * new Basis(Vector3.Back, side * 0.4f) * Basis.FromScale(new Vector3(0.046f, 0.016f, 0.012f)), new Vector3(side * 0.058f, 1.68f, 0.137f)));
            puppet.Spike(BodyBone.Head, new Vector3(side * 0.13f, 1.74f, -0.08f), new Vector3(side * 0.3f, 1.93f, -0.2f), 0.055f, metal);
        }
    }

    private void Arm(Puppet puppet, int side, Material armor, Material under, Material metal)
    {
        BodyBone upper = side > 0 ? BodyBone.LeftUpperArm : BodyBone.RightUpperArm;
        BodyBone lower = side > 0 ? BodyBone.LeftLowerArm : BodyBone.RightLowerArm;
        BodyBone hand = side > 0 ? BodyBone.LeftHand : BodyBone.RightHand;
        puppet.Ball(upper, new Vector3(side * 0.27f, 1.52f, 0.02f), new Vector3(0.17f, 0.12f, 0.15f), armor);
        puppet.Add(upper, puppet.Kit.Lathe(new Vector2(0.15f, -0.02f), new Vector2(0.17f, 0), new Vector2(0.15f, 0.02f)), metal, new Transform3D(new Basis(Vector3.Back, side * -0.35f), new Vector3(side * 0.27f, 1.5f, 0.02f)));
        puppet.Spike(upper, new Vector3(side * 0.31f, 1.59f, 0.01f), new Vector3(side * 0.55f, 1.78f, -0.03f), 0.065f, metal);
        puppet.Limb(upper, new Vector3(side * 0.27f, 1.474f, 0.024f), new Vector3(side * 0.5f, 1.474f, 0.024f), 0.064f, 0.054f, under);
        puppet.Limb(lower, new Vector3(side * 0.515f, 1.474f, 0.024f), new Vector3(side * 0.75f, 1.475f, 0.03f), 0.07f, 0.088f, armor);
        puppet.Add(lower, puppet.Kit.Lathe(new Vector2(0.09f, -0.014f), new Vector2(0.1f, 0), new Vector2(0.09f, 0.014f)), metal, new Transform3D(new Basis(Vector3.Back, MathF.PI * 0.5f), new Vector3(side * 0.74f, 1.475f, 0.03f)));
        puppet.Ball(hand, new Vector3(side * 0.845f, 1.472f, 0.035f), new Vector3(0.09f, 0.075f, 0.08f), under);
    }

    private void Leg(Puppet puppet, int side, Material armor, Material under, Material metal)
    {
        BodyBone upper = side > 0 ? BodyBone.LeftUpperLeg : BodyBone.RightUpperLeg;
        BodyBone lower = side > 0 ? BodyBone.LeftLowerLeg : BodyBone.RightLowerLeg;
        BodyBone foot = side > 0 ? BodyBone.LeftFoot : BodyBone.RightFoot;
        BodyBone toes = side > 0 ? BodyBone.LeftToes : BodyBone.RightToes;
        float x = side * 0.089f;
        puppet.Limb(upper, new Vector3(x, 0.92f, 0), new Vector3(x, 0.56f, 0), 0.1f, 0.078f, under);
        puppet.Spike(lower, new Vector3(x, 0.52f, 0.05f), new Vector3(x, 0.66f, 0.13f), 0.06f, metal);
        puppet.Limb(lower, new Vector3(x, 0.5f, 0), new Vector3(x, 0.15f, -0.02f), 0.08f, 0.098f, armor);
        puppet.Ball(foot, new Vector3(x, 0.072f, 0.04f), new Vector3(0.1f, 0.076f, 0.16f), armor);
        puppet.Ball(toes, new Vector3(x, 0.066f, 0.18f), new Vector3(0.09f, 0.066f, 0.1f), metal);
    }

    private void Hang(Puppet puppet, List<Streamer> streamers, BodyBone bone, Vector3 place, float turn, Mesh mesh, Material material, float rest, float reach, float sway)
    {
        Node3D hinge = puppet.Mount(bone, new Transform3D(new Basis(Vector3.Up, turn), place));
        MeshInstance3D panel = new() { Mesh = mesh, MaterialOverride = material };
        hinge.AddChild(panel);
        puppet.Track(panel);
        streamers.Add(new Streamer(hinge, rest, reach, sway));
    }

    private void Crown(Puppet puppet, IModelKit kit, Node3D halo, Material metal, Material light)
    {
        void Part(Mesh mesh, Material material, Transform3D place)
        {
            MeshInstance3D part = new() { Mesh = mesh, MaterialOverride = material, Transform = place };
            halo.AddChild(part);
            puppet.Track(part);
        }

        Part(kit.Lathe(new Vector2(0.14f, -0.016f), new Vector2(0.154f, 0), new Vector2(0.14f, 0.016f)), metal, Transform3D.Identity);

        for (int point = 0; point < 6; point++)
        {
            float angle = MathF.Tau * point / 6;
            Vector3 around = new(MathF.Sin(angle) * 0.147f, 0, MathF.Cos(angle) * 0.147f);
            float height = point % 2 == 0 ? 0.15f : 0.09f;
            Part(kit.Lathe(new Vector2(0.026f, 0), new Vector2(0.016f, height * 0.5f), new Vector2(0, height)), metal, new Transform3D(Basis.Identity, around));

            if (point % 2 == 0)
            {
                Part(kit.Ball, light, new Transform3D(Basis.FromScale(Vector3.One * 0.018f), around + new Vector3(0, height + 0.025f, 0)));
            }
        }
    }

    // The sword runs along the Y axis of the node it is forged on, with the hand at the origin.
    private void Forge(Puppet puppet, IModelKit kit, Node3D mount, Material grip, Material metal, Material light)
    {
        void Part(Mesh mesh, Material material, Transform3D place)
        {
            MeshInstance3D part = new() { Mesh = mesh, MaterialOverride = material, Transform = place };
            mount.AddChild(part);
            puppet.Track(part);
        }

        Part(kit.Limb(0.36f, 0.027f, 0.027f), grip, new Transform3D(Basis.Identity, new Vector3(0, -0.22f, 0)));
        Part(kit.Ball, metal, new Transform3D(Basis.FromScale(new Vector3(0.055f, 0.055f, 0.04f)), new Vector3(0, -0.26f, 0)));
        Part(kit.Plate(0.04f, new Vector2(-0.26f, 0.12f), new Vector2(-0.2f, -0.01f), new Vector2(0, -0.05f), new Vector2(0.2f, -0.01f), new Vector2(0.26f, 0.12f), new Vector2(0.13f, 0.05f), new Vector2(0, 0.04f), new Vector2(-0.13f, 0.05f)), metal, new Transform3D(Basis.Identity, new Vector3(0, 0.15f, 0)));
        Part(kit.Blade(swordLength - 0.17f, 0.21f, 0.04f, 0.8f), kit.Toon(new Color(0.24f, 0.18f, 0.4f), 1), new Transform3D(Basis.Identity, new Vector3(0, 0.17f, 0)));
        Part(kit.Blade(swordLength - 0.36f, 0.06f, 0.05f, 0.85f), light, new Transform3D(Basis.Identity, new Vector3(0, 0.19f, 0)));
        Part(kit.Ball, light, new Transform3D(Basis.FromScale(new Vector3(0.04f, 0.04f, 0.045f)), new Vector3(0, 0.15f, 0)));
    }
}
