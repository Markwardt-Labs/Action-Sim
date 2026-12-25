namespace Markwardt.ActionSim;

/// <summary>Dresses a puppet as the hero players control: a young warden with swept-back hair tied in a tail, in a long-sleeved coat with a scarf, a slanted half cape and a broad blade.</summary>
internal interface IHeroLook
{
    /// <summary>Puts the look on a puppet, replacing what it wore.</summary>
    /// <param name="puppet">The puppet.</param>
    /// <param name="style">The colors of the player.</param>
    /// <param name="form">The form the hero has taken.</param>
    /// <returns>The blades and the cloth, for whoever animates them.</returns>
    PuppetGear Dress(Puppet puppet, HeroStyle style, FormId form);
}

/// <inheritdoc cref="IHeroLook" />
internal sealed class HeroLook : IHeroLook
{
    private readonly Color dark = new(0.13f, 0.12f, 0.2f);
    private readonly Color gold = new(1, 0.8f, 0.3f);
    private readonly Color ember = new(1, 0.42f, 0.12f);
    private readonly Color tide = new(0.25f, 0.85f, 1);
    private readonly float bladeLength = 1.12f;

    /// <inheritdoc />
    public PuppetGear Dress(Puppet puppet, HeroStyle style, FormId form)
    {
        puppet.Strip();
        IModelKit kit = puppet.Kit;
        Color flare = form == FormId.Ember ? ember : form == FormId.Tide ? tide : style.Trim;
        float shine = form == FormId.Base ? 0 : 1.1f;
        Material coat = kit.Toon(form == FormId.Base ? style.Coat : style.Coat.Lerp(flare, 0.35f));
        Material coatDark = kit.Toon(style.Coat.Darkened(0.28f));
        Material cloth = kit.Toon(style.Cloth);
        Material trim = kit.Toon(flare, 0, shine);
        Material skin = kit.Toon(style.Skin);
        Material hair = kit.Toon(style.Hair, 0.5f);
        Material leather = kit.Toon(dark, 0.25f);
        Material metal = kit.Toon(gold, 0.9f);

        Body(puppet, coat, coatDark, cloth, trim, skin, leather, metal);
        Head(puppet, kit, skin, hair, trim);

        foreach (int side in new[] { 1, -1 })
        {
            Arm(puppet, side, coat, coatDark, leather, metal);
            Leg(puppet, side, cloth, leather, trim, metal);
        }

        List<Streamer> streamers = Cloth(puppet, kit, trim, hair, form);
        Color edge = form == FormId.Ember ? ember : form == FormId.Tide ? tide : new Color(0.75f, 0.95f, 1);
        Node3D? blade = null;
        Node3D? offBlade = null;

        if (form == FormId.Tide)
        {
            Node3D back = puppet.Mount(BodyBone.UpperChest, new Transform3D(new Basis(Vector3.Back, 2.6f), new Vector3(0.05f, 1.72f, -0.3f)));
            Forge(puppet, kit, back, edge, metal, leather);
        }
        else
        {
            blade = puppet.Mount(BodyBone.RightHand, new Transform3D(new Basis(Vector3.Up, Vector3.Back, Vector3.Right), new Vector3(-0.845f, 1.47f, 0.035f)));
            Forge(puppet, kit, blade, edge, metal, leather);

            if (form == FormId.Ember)
            {
                offBlade = puppet.Mount(BodyBone.LeftHand, new Transform3D(new Basis(Vector3.Up, Vector3.Back, Vector3.Right), new Vector3(0.845f, 1.47f, 0.035f)));
                Forge(puppet, kit, offBlade, edge, metal, leather);
            }
        }

        return new PuppetGear(blade, offBlade, bladeLength, edge, streamers);
    }

    private void Body(Puppet puppet, Material coat, Material coatDark, Material cloth, Material trim, Material skin, Material leather, Material metal)
    {
        IModelKit kit = puppet.Kit;
        puppet.Ball(BodyBone.Hips, new Vector3(0, 0.94f, -0.03f), new Vector3(0.165f, 0.14f, 0.135f), cloth);
        puppet.Limb(BodyBone.Spine, new Vector3(0, 1.0f, -0.02f), new Vector3(0, 1.2f, 0), 0.135f, 0.155f, coat);
        puppet.Ball(BodyBone.UpperChest, new Vector3(0, 1.33f, 0), new Vector3(0.2f, 0.165f, 0.15f), coat);
        puppet.Add(BodyBone.Spine, kit.Lathe(new Vector2(0.25f, -0.2f), new Vector2(0.24f, -0.19f), new Vector2(0.15f, 0.02f), new Vector2(0.14f, 0.06f)), coatDark, new Transform3D(Basis.FromScale(new Vector3(1, 1, 0.86f)), new Vector3(0, 1.08f, -0.02f)));
        puppet.Add(BodyBone.Spine, kit.Lathe(new Vector2(0.15f, -0.03f), new Vector2(0.162f, 0), new Vector2(0.15f, 0.03f)), leather, new Transform3D(Basis.FromScale(new Vector3(1, 1, 0.88f)), new Vector3(0, 1.06f, -0.02f)));
        puppet.Add(BodyBone.Spine, kit.Box(new Vector3(0.075f, 0.075f, 0.03f)), metal, new Transform3D(new Basis(Vector3.Back, 0.785f), new Vector3(0, 1.06f, 0.125f)));
        puppet.Add(BodyBone.UpperChest, kit.Box(new Vector3(0.05f, 0.3f, 0.02f)), trim, new Transform3D(Basis.Identity, new Vector3(0, 1.27f, 0.148f)));
        puppet.Limb(BodyBone.Neck, new Vector3(0, 1.44f, -0.05f), new Vector3(0, 1.56f, -0.06f), 0.055f, 0.055f, skin);
    }

    private void Head(Puppet puppet, IModelKit kit, Material skin, Material hair, Material trim)
    {
        Material eye = kit.Toon(new Color(0.1f, 0.12f, 0.3f), 0, 0, false);
        Material glint = kit.Toon(Colors.White, 0, 1, false);
        puppet.Ball(BodyBone.Head, new Vector3(0, 1.67f, -0.045f), new Vector3(0.168f, 0.172f, 0.168f), skin);
        puppet.Ball(BodyBone.Head, new Vector3(0, 1.716f, -0.075f), new Vector3(0.186f, 0.166f, 0.19f), hair);
        puppet.Add(BodyBone.Head, kit.Lathe(new Vector2(0.186f, -0.014f), new Vector2(0.191f, 0), new Vector2(0.186f, 0.014f)), trim, new Transform3D(new Basis(Vector3.Right, -0.3f), new Vector3(0, 1.765f, -0.07f)));

        foreach (int side in new[] { 1, -1 })
        {
            Basis turn = new(Vector3.Up, side * 0.4f);
            puppet.Add(BodyBone.Head, kit.Ball, eye, new Transform3D(turn * Basis.FromScale(new Vector3(0.036f, 0.056f, 0.012f)), new Vector3(side * 0.068f, 1.66f, 0.107f)));
            puppet.Add(BodyBone.Head, kit.Ball, glint, new Transform3D(Basis.FromScale(new Vector3(0.013f, 0.014f, 0.006f)), new Vector3((side * 0.068f) + 0.013f, 1.684f, 0.119f)));
            puppet.Spike(BodyBone.Head, new Vector3(side * 0.16f, 1.73f, 0.0f), new Vector3(side * 0.176f, 1.57f, 0.04f), 0.042f, hair);
            puppet.Spike(BodyBone.Head, new Vector3(side * 0.12f, 1.75f, -0.15f), new Vector3(side * 0.14f, 1.7f, -0.33f), 0.078f, hair);
        }

        // The fringe is swept across the brow to one side and the rest is combed back to where it is tied.
        puppet.Spike(BodyBone.Head, new Vector3(-0.1f, 1.8f, 0.045f), new Vector3(0.09f, 1.722f, 0.152f), 0.062f, hair);
        puppet.Spike(BodyBone.Head, new Vector3(-0.03f, 1.815f, 0.035f), new Vector3(0.17f, 1.752f, 0.1f), 0.058f, hair);
        puppet.Spike(BodyBone.Head, new Vector3(-0.1f, 1.79f, 0.04f), new Vector3(-0.165f, 1.7f, 0.1f), 0.05f, hair);
        puppet.Spike(BodyBone.Head, new Vector3(0, 1.815f, -0.1f), new Vector3(0, 1.79f, -0.34f), 0.092f, hair);
        puppet.Ball(BodyBone.Head, new Vector3(0, 1.745f, -0.27f), new Vector3(0.05f, 0.05f, 0.045f), trim);
    }

    private void Arm(Puppet puppet, int side, Material coat, Material sleeve, Material leather, Material metal)
    {
        BodyBone upper = side > 0 ? BodyBone.LeftUpperArm : BodyBone.RightUpperArm;
        BodyBone lower = side > 0 ? BodyBone.LeftLowerArm : BodyBone.RightLowerArm;
        BodyBone hand = side > 0 ? BodyBone.LeftHand : BodyBone.RightHand;
        puppet.Ball(upper, new Vector3(side * 0.235f, 1.478f, 0.022f), new Vector3(0.092f, 0.088f, 0.088f), coat);
        puppet.Limb(upper, new Vector3(side * 0.25f, 1.474f, 0.024f), new Vector3(side * 0.5f, 1.474f, 0.024f), 0.072f, 0.06f, coat);
        puppet.Limb(lower, new Vector3(side * 0.515f, 1.474f, 0.024f), new Vector3(side * 0.76f, 1.475f, 0.03f), 0.06f, 0.054f, sleeve);
        puppet.Limb(lower, new Vector3(side * 0.63f, 1.474f, 0.026f), new Vector3(side * 0.755f, 1.475f, 0.03f), 0.066f, 0.074f, leather);
        puppet.Add(lower, puppet.Kit.Lathe(new Vector2(0.078f, -0.012f), new Vector2(0.084f, 0), new Vector2(0.078f, 0.012f)), metal, new Transform3D(new Basis(Vector3.Back, MathF.PI * 0.5f), new Vector3(side * 0.64f, 1.474f, 0.026f)));
        puppet.Ball(hand, new Vector3(side * 0.845f, 1.472f, 0.035f), new Vector3(0.082f, 0.068f, 0.074f), leather);
    }

    private void Leg(Puppet puppet, int side, Material cloth, Material leather, Material trim, Material metal)
    {
        BodyBone upper = side > 0 ? BodyBone.LeftUpperLeg : BodyBone.RightUpperLeg;
        BodyBone lower = side > 0 ? BodyBone.LeftLowerLeg : BodyBone.RightLowerLeg;
        BodyBone foot = side > 0 ? BodyBone.LeftFoot : BodyBone.RightFoot;
        BodyBone toes = side > 0 ? BodyBone.LeftToes : BodyBone.RightToes;
        float x = side * 0.089f;
        puppet.Limb(upper, new Vector3(x, 0.92f, 0), new Vector3(x, 0.56f, 0), 0.108f, 0.09f, cloth);
        puppet.Limb(lower, new Vector3(x, 0.532f, 0), new Vector3(x, 0.3f, -0.01f), 0.09f, 0.08f, cloth);
        puppet.Limb(lower, new Vector3(x, 0.34f, -0.008f), new Vector3(x, 0.12f, -0.03f), 0.088f, 0.082f, leather);
        puppet.Add(lower, puppet.Kit.Lathe(new Vector2(0.094f, -0.022f), new Vector2(0.104f, 0), new Vector2(0.094f, 0.022f)), trim, new Transform3D(Basis.Identity, new Vector3(x, 0.35f, -0.008f)));
        puppet.Add(lower, puppet.Kit.Box(new Vector3(0.05f, 0.05f, 0.024f)), metal, new Transform3D(new Basis(Vector3.Back, 0.785f), new Vector3(x, 0.262f, 0.082f)));
        puppet.Ball(foot, new Vector3(x, 0.068f, 0.03f), new Vector3(0.082f, 0.068f, 0.135f), leather);
        puppet.Ball(toes, new Vector3(x, 0.058f, 0.15f), new Vector3(0.076f, 0.054f, 0.08f), leather);
    }

    private List<Streamer> Cloth(Puppet puppet, IModelKit kit, Material trim, Material hair, FormId form)
    {
        List<Streamer> streamers = [];
        puppet.Add(BodyBone.Neck, kit.Lathe(new Vector2(0.075f, -0.05f), new Vector2(0.125f, -0.035f), new Vector2(0.135f, 0.005f), new Vector2(0.1f, 0.05f), new Vector2(0.06f, 0.055f)), trim, new Transform3D(new Basis(Vector3.Right, 0.2f), new Vector3(0, 1.475f, -0.04f)));
        Node3D cape = puppet.Mount(BodyBone.UpperChest, new Transform3D(Basis.Identity, new Vector3(0, 1.44f, -0.15f)));
        MeshInstance3D panel = new()
        {
            Mesh = kit.Plate(0.018f, new Vector2(-0.17f, 0), new Vector2(0.17f, 0), new Vector2(0.29f, -0.4f), new Vector2(-0.24f, -0.74f)),
            MaterialOverride = trim
        };
        cape.AddChild(panel);
        puppet.Track(panel);
        streamers.Add(new Streamer(cape, 0.16f, form == FormId.Base ? 0.11f : 0.13f, 2.3f));

        foreach (int side in new[] { 1, -1 })
        {
            Node3D tail = puppet.Mount(BodyBone.Neck, new Transform3D(new Basis(Vector3.Up, side * 0.3f), new Vector3(side * 0.06f, 1.48f, -0.14f)));
            MeshInstance3D strip = new()
            {
                Mesh = kit.Plate(0.014f, new Vector2(-0.035f, 0), new Vector2(0.035f, 0), new Vector2(0.055f, -0.36f), new Vector2(0, -0.46f), new Vector2(-0.055f, -0.36f)),
                MaterialOverride = trim
            };
            tail.AddChild(strip);
            puppet.Track(strip);
            streamers.Add(new Streamer(tail, 0.3f, 0.15f, 3.1f + side));
        }

        Node3D knot = puppet.Mount(BodyBone.Head, new Transform3D(Basis.Identity, new Vector3(0, 1.745f, -0.29f)));
        MeshInstance3D tress = new()
        {
            Mesh = kit.Lathe(new Vector2(0, -0.4f), new Vector2(0.03f, -0.28f), new Vector2(0.052f, -0.12f), new Vector2(0.046f, -0.01f), new Vector2(0, 0.03f)),
            MaterialOverride = hair
        };
        knot.AddChild(tress);
        puppet.Track(tress);
        streamers.Add(new Streamer(knot, 0.22f, 0.1f, 2.7f));
        return streamers;
    }

    // The blade runs along the Y axis of the node it is forged on, with the hand at the origin.
    private void Forge(Puppet puppet, IModelKit kit, Node3D mount, Color edge, Material metal, Material leather)
    {
        void Part(Mesh mesh, Material material, Transform3D place)
        {
            MeshInstance3D part = new() { Mesh = mesh, MaterialOverride = material, Transform = place };
            mount.AddChild(part);
            puppet.Track(part);
        }

        Part(kit.Limb(0.24f, 0.024f, 0.024f), leather, new Transform3D(Basis.Identity, new Vector3(0, -0.13f, 0)));
        Part(kit.Ball, metal, new Transform3D(Basis.FromScale(new Vector3(0.045f, 0.045f, 0.03f)), new Vector3(0, -0.17f, 0)));
        Part(kit.Plate(0.035f, new Vector2(-0.2f, 0.07f), new Vector2(-0.12f, -0.02f), new Vector2(0, -0.045f), new Vector2(0.12f, -0.02f), new Vector2(0.2f, 0.07f), new Vector2(0.1f, 0.045f), new Vector2(0, 0.035f), new Vector2(-0.1f, 0.045f)), metal, new Transform3D(Basis.Identity, new Vector3(0, 0.14f, 0)));
        Part(kit.Blade(bladeLength - 0.16f, 0.15f, 0.034f, 0.72f), kit.Toon(new Color(0.9f, 0.94f, 1), 1, 0.25f), new Transform3D(Basis.Identity, new Vector3(0, 0.16f, 0)));
        Part(kit.Blade(bladeLength - 0.32f, 0.045f, 0.042f, 0.8f), kit.Toon(edge, 0, 1.5f, false), new Transform3D(Basis.Identity, new Vector3(0, 0.18f, 0)));
        Part(kit.Ball, kit.Toon(edge, 0, 1.2f, false), new Transform3D(Basis.FromScale(new Vector3(0.032f, 0.032f, 0.04f)), new Vector3(0, 0.14f, 0)));
    }
}
