namespace Markwardt.LingeringSky;

/// <summary>A humanoid monster: a puppet in a look of its own, moved by the animations the hero uses too.</summary>
internal sealed partial class PuppetEnemyView : EnemyView
{
    /// <summary>Builds the monster.</summary>
    /// <param name="definition">What kind of monster it is.</param>
    /// <param name="kit">The shapes and materials.</param>
    /// <param name="clips">The animations.</param>
    /// <param name="art">How the kind is shown.</param>
    /// <param name="look">The look of the kind.</param>
    public PuppetEnemyView(EnemyDefinition definition, IModelKit kit, IClipLibrary clips, FoeArt art, IFoeLook look)
        : base(definition)
    {
        animator = new FoeAnimator(clips, art, definition);
        puppet = new Puppet(clips.Rig, kit) { Scale = Vector3.One * art.Scale, Stillness = art.Stillness };
        AddChild(puppet);
        gear = look.Dress(puppet);
        animator.Measure(puppet);
        trail = new BladeTrail(kit, gear.Edge);
        AddChild(trail);

        if (gear.OffBlade is not null)
        {
            offTrail = new BladeTrail(kit, gear.Edge);
            AddChild(offTrail);
        }
    }

    private readonly FoeAnimator animator;
    private readonly Puppet puppet;
    private readonly PuppetGear gear;
    private readonly BladeTrail trail;
    private readonly BladeTrail? offTrail;
    private readonly Eyelids lids = new();

    /// <inheritdoc />
    public override void Ward()
        => animator.Ward();

    /// <inheritdoc />
    protected override void Pose(EnemyState state, float time, float span, float delta)
    {
        Vector3 flat = Heading.Flat(Velocity);
        animator.Update(state, time, span, flat.Length(), delta);
        gear.Slide(animator.Slide);
        puppet.Apply(animator.Pose, 1 - animator.Both);
        puppet.Swing(new Quaternion(Vector3.Up, animator.Yaw), animator.Lift);

        if (HasJumped)
        {
            puppet.Settle();
            trail.Clear();
            offTrail?.Clear();
        }

        puppet.Sway(delta);
        gear.Halo?.Rotation = new Vector3(0, Clock * 0.9f, 0);

        Trace(trail, gear.Blade, animator.IsSlashing, delta);
        Trace(offTrail, gear.OffBlade, animator.IsOffSlashing, delta);
        lids.Update(puppet, gear, state.Action is EnemyAction.Stagger or EnemyAction.Launched or EnemyAction.Down, delta);
    }

    /// <inheritdoc />
    protected override void Tint(Color flash, float fade)
    {
        puppet.Flash(flash);
        puppet.Fade(fade);
    }

    private void Trace(BladeTrail? streak, Node3D? blade, bool isCutting, float delta)
    {
        if (blade is not null)
        {
            streak?.Feed(blade.GlobalTransform * new Vector3(0, MathF.Max(gear.BladeFoot, gear.BladeLength * 0.3f), 0), blade.GlobalTransform * new Vector3(0, gear.BladeLength, 0), isCutting, delta);
        }
    }
}
