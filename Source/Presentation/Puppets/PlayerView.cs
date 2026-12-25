namespace Markwardt.ActionSim;

/// <summary>A hero in the world: the puppet, its blades and their streaks, and the name above its head.</summary>
internal sealed partial class PlayerView : Node3D
{
    /// <summary>Builds the hero.</summary>
    /// <param name="kit">The shapes and materials.</param>
    /// <param name="clips">The animations.</param>
    /// <param name="arts">How moves are shown.</param>
    /// <param name="content">The game content.</param>
    /// <param name="look">The look of the hero.</param>
    /// <param name="styles">The colors players wear.</param>
    public PlayerView(IModelKit kit, IClipLibrary clips, IMoveArtBook arts, IGameContent content, IHeroLook look, IHeroStyles styles)
    {
        this.kit = kit;
        this.look = look;
        this.styles = styles;
        animator = new HeroAnimator(clips, arts, content);
        puppet = new Puppet(clips.Rig, kit) { Scale = Vector3.One * size };
        AddChild(puppet);
        label = new Label3D
        {
            Billboard = BaseMaterial3D.BillboardModeEnum.Enabled,
            FontSize = 44,
            PixelSize = 0.0052f,
            OutlineSize = 12,
            OutlineModulate = new Color(0.05f, 0.04f, 0.12f),
            Position = new Vector3(0, 2.05f, 0),
            NoDepthTest = true,
            FixedSize = false,
            Visible = false
        };
        AddChild(label);
    }

    private readonly IModelKit kit;
    private readonly IHeroLook look;
    private readonly IHeroStyles styles;
    private readonly HeroAnimator animator;
    private readonly Puppet puppet;
    private readonly Label3D label;
    private readonly float size = 0.86f;
    private PuppetGear? gear;
    private BladeTrail? trail;
    private BladeTrail? offTrail;
    private (int Style, FormId Form) worn = (-1, FormId.Base);
    private Vector3 last;
    private Vector3 velocity;
    private float clock;
    private float hurt;
    private float shield;
    private bool wasAlive = true;
    private bool isPlaced;

    /// <summary>The color the hero's blade leaves in the air.</summary>
    public Color Edge => gear?.Edge ?? Colors.White;

    /// <summary>The color of the hero's coat.</summary>
    public Color Tint { get; private set; } = Colors.White;

    /// <summary>The middle of the body.</summary>
    public Vector3 Chest => GlobalPosition + new Vector3(0, 0.95f, 0);

    /// <summary>Where the point of the blade is, or the hand when there is none.</summary>
    public Vector3 BladeTip => gear?.Blade is { } blade ? blade.GlobalTransform * new Vector3(0, gear.BladeLength, 0) : puppet.Bone(BodyBone.RightHand).GlobalPosition;

    /// <summary>Where the hand that casts is.</summary>
    public Vector3 CastHand => puppet.Bone(BodyBone.LeftHand).GlobalPosition;

    /// <summary>Shows the hero as it is at this moment.</summary>
    /// <param name="state">What the hero does.</param>
    /// <param name="position">Where its feet are.</param>
    /// <param name="yaw">Where it faces.</param>
    /// <param name="tick">The tick shown, which may lie between two whole ticks.</param>
    /// <param name="style">The colors of the player.</param>
    /// <param name="name">The name of the player, or nothing to show none.</param>
    /// <param name="delta">The seconds since the last call.</param>
    public void Show(PlayerState state, Vector3 position, float yaw, double tick, int style, string name, float delta)
    {
        clock += delta;

        if (worn != (style, state.Form))
        {
            worn = (style, state.Form);
            Dress(styles[style], state.Form);
        }

        if (!isPlaced || position.DistanceTo(last) > 5)
        {
            isPlaced = true;
            velocity = Vector3.Zero;
            trail?.Clear();
            offTrail?.Clear();
        }
        else if (delta > 0)
        {
            velocity = velocity.Lerp((position - last) / delta, 0.3f);
        }

        last = position;
        Position = position;
        Rotation = new Vector3(0, yaw, 0);
        float pace = Heading.Flat(velocity).Length();
        animator.Update(state, tick, pace, velocity.Y, delta);
        puppet.Apply(animator.Pose);
        puppet.Swing(animator.Yaw, animator.Pitch, animator.Roll, animator.Lift);

        if (gear is not null)
        {
            float forward = Heading.Flat(velocity).Dot(Heading.Forward(yaw));

            foreach (Streamer streamer in gear.Streamers)
            {
                streamer.Update(forward, velocity.Y, clock, delta);
            }

            Trace(trail, gear.Blade, delta);
            Trace(offTrail, gear.OffBlade, delta);
        }

        if (state.IsAlive && !wasAlive)
        {
            shield = Tuning.RespawnSafeTicks * SimTime.Delta;
        }

        wasAlive = state.IsAlive;
        hurt = MathF.Max(0, hurt - (delta * 5));
        shield = MathF.Max(0, shield - delta);
        float fallen = state.IsAlive ? 1 : Mathf.Lerp(1, 0.4f, Math.Clamp((float)(tick - state.ActionStart) / 40, 0, 1));
        puppet.Fade(shield > 0 ? 0.55f + (0.35f * MathF.Sin(clock * 22)) : fallen);
        puppet.Flash(hurt > 0 ? new Color(1, 0.35f, 0.3f, hurt * 0.9f) : state.Form == FormId.Ember ? new Color(1, 0.4f, 0.1f, 0.12f) : state.Form == FormId.Tide ? new Color(0.2f, 0.7f, 1, 0.12f) : default);
        label.Visible = name.Length > 0 && state.IsAlive;
        label.Text = name;
        label.Modulate = Tint.Lightened(0.45f);
    }

    /// <summary>Lights the hero up for a moment, for a blow that landed on it.</summary>
    public void Hurt()
        => hurt = 1;

    private void Dress(HeroStyle style, FormId form)
    {
        gear = look.Dress(puppet, style, form);
        Tint = style.Coat;
        trail?.QueueFree();
        offTrail?.QueueFree();
        trail = gear.Blade is null ? null : new BladeTrail(kit, gear.Edge);
        offTrail = gear.OffBlade is null ? null : new BladeTrail(kit, gear.Edge);

        if (trail is not null)
        {
            AddChild(trail);
        }

        if (offTrail is not null)
        {
            AddChild(offTrail);
        }
    }

    private void Trace(BladeTrail? streak, Node3D? blade, float delta)
    {
        if (streak is not null && blade is not null && gear is not null)
        {
            streak.Feed(blade.GlobalTransform * new Vector3(0, 0.25f, 0), blade.GlobalTransform * new Vector3(0, gear.BladeLength, 0), animator.IsSlashing, delta);
        }
    }
}
