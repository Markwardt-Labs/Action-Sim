namespace Markwardt.LingeringSky;

/// <summary>The look of somebody of the story who takes up a weapon: the person as they stand in the world, with what they fight with in their hands.</summary>
/// <param name="look">Dresses the body.</param>
/// <param name="person">Who it is.</param>
/// <param name="kind">What they fight as.</param>
internal sealed class PersonLook(IHeroLook look, FolkDefinition person, EnemyKind kind) : IFoeLook
{
    private readonly Toolsmith smith = new();
    private readonly Color frost = new(0.62f, 0.95f, 1);
    private readonly Color dusk = new(0.5f, 0.7f, 1);
    private readonly Color moss = new(0.55f, 1, 0.92f);
    private readonly Color dust = new(1, 0.93f, 0.8f);

    /// <inheritdoc />
    public void Prepare(BodyRig rig, IModelKit kit)
    {
        look.Prepare(person.Look);
        Weapon(kit).Prepare();

        foreach ((BodyBone _, PaintedModel model) in new Trinkets(kit).Of(person))
        {
            model.Prepare();
        }
    }

    /// <inheritdoc />
    public PuppetGear Dress(Puppet puppet)
    {
        PuppetGear face = look.Wear(puppet, person.Look, kind == EnemyKind.Vell ? Grip.Right : Grip.Both);
        puppet.Scale *= new Vector3(person.Breadth, 1, person.Breadth) * person.Scale;
        new Trinkets(puppet.Kit).Hang(puppet, person);
        Node3D hand = look.Hand(puppet, -1);
        puppet.Hang(hand, Weapon(puppet.Kit));
        Node3D? other = null;

        if (kind == EnemyKind.Cas)
        {
            other = look.Hand(puppet, 1);
            puppet.Hang(other, Weapon(puppet.Kit));
        }

        (float length, float foot, float butt, Color edge) = kind switch
        {
            EnemyKind.Cas => (smith.ShortBladeLength, 0.14f, 0.1f, frost),
            EnemyKind.Vell => (smith.LongBladeLength, 0.4f, 0.2f, dusk),
            EnemyKind.Outsider => (smith.HookLength, 0.95f, smith.HookFoot, moss),
            _ => (smith.PoleLength, smith.PoleLength - 0.75f, smith.PoleFoot, dust)
        };
        return new PuppetGear(hand, other, length, edge, null, face.Face, face.Blink) { BladeFoot = foot, Butt = butt };
    }

    private PaintedModel Weapon(IModelKit kit)
        => kind switch
        {
            EnemyKind.Cas => kit.Painted("ShortBlade", smith.ShortBlade),
            EnemyKind.Vell => kit.Painted("LongBlade", smith.LongBlade, 1024),
            EnemyKind.Outsider => kit.Painted("Hook", smith.Hook, 1024),
            _ => kit.Painted("PuntPole", smith.Pole, 1024)
        };
}
