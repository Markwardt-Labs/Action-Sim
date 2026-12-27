namespace Markwardt.LingeringSky;

/// <summary>Dresses a puppet in a plain box with an empty hand, and has a look ready only once a test says so.</summary>
internal sealed class FakeHeroLook : IHeroLook
{
    /// <summary>The looks that are ready.</summary>
    public HashSet<Appearance> Ready { get; } = [];

    /// <summary>The looks that were asked for ahead of time, in the order in which they were first asked for.</summary>
    public List<Appearance> Ordered { get; } = [];

    /// <summary>What the puppet was dressed in, one after the other.</summary>
    public List<(Appearance Look, FormId Form)> Worn { get; } = [];

    /// <summary>What the puppet was given to fight with, one after the other.</summary>
    public List<WeaponId> Held { get; } = [];

    /// <inheritdoc />
    public bool Prepare(Appearance look)
    {
        if (!Ordered.Contains(look))
        {
            Ordered.Add(look);
        }

        return Ready.Contains(look);
    }

    /// <inheritdoc />
    public PuppetGear Dress(Puppet puppet, Appearance look, FormId form, WeaponId weapon = WeaponId.Blade, bool isEating = false)
    {
        Worn.Add((look, form));
        Held.Add(weapon);
        return Wear(puppet, look, Grip.None);
    }

    /// <inheritdoc />
    public PuppetGear Wear(Puppet puppet, Appearance look, Grip grip)
    {
        puppet.Strip();
        puppet.Wear(new BoxMesh(), new StandardMaterial3D(), []);
        return new PuppetGear(null, null, 0, Colors.White);
    }

    /// <inheritdoc />
    public Node3D Hand(Puppet puppet, int side)
        => puppet.Mount(side > 0 ? BodyBone.LeftHand : BodyBone.RightHand, Transform3D.Identity);
}
