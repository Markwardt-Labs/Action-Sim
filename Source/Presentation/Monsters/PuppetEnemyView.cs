namespace Markwardt.ActionSim;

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
        puppet = new Puppet(clips.Rig, kit) { Scale = Vector3.One * art.Scale };
        AddChild(puppet);
        gear = look.Dress(puppet);
        trail = new BladeTrail(kit, gear.Edge);
        AddChild(trail);
    }

    private readonly FoeAnimator animator;
    private readonly Puppet puppet;
    private readonly PuppetGear gear;
    private readonly BladeTrail trail;

    /// <inheritdoc />
    protected override void Pose(EnemyState state, float time, float span, float delta)
    {
        Vector3 flat = Heading.Flat(Velocity);
        animator.Update(state, time, span, flat.Length(), delta);
        puppet.Apply(animator.Pose);
        puppet.Swing(animator.Yaw, 0, 0, animator.Lift);
        float forward = flat.Dot(Heading.Forward(Rotation.Y));

        foreach (Streamer streamer in gear.Streamers)
        {
            streamer.Update(forward, Velocity.Y, Clock, delta);
        }

        gear.Halo?.Rotation = new Vector3(0, Clock * 0.9f, 0);

        if (gear.Blade is { } blade)
        {
            trail.Feed(blade.GlobalTransform * new Vector3(0, gear.BladeLength * 0.3f, 0), blade.GlobalTransform * new Vector3(0, gear.BladeLength, 0), animator.IsSlashing, delta);
        }
    }

    /// <inheritdoc />
    protected override void Tint(Color flash, float fade)
    {
        puppet.Flash(flash);
        puppet.Fade(fade);
    }
}
