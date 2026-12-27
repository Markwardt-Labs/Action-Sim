namespace Markwardt.LingeringSky;

/// <summary>A monster in the world. What every kind shares is here: where it stands, how it fades in and out and how it lights up when struck.</summary>
/// <param name="definition">What kind of monster it is.</param>
internal abstract partial class EnemyView(EnemyDefinition definition) : Node3D
{
    private readonly float latest = 12;
    private (EnemyAction Action, int Attack, int Start) heard;
    private int beats;
    private Vector3 last;
    private float hurt;
    private bool isPlaced;

    /// <summary>It is heard doing something.</summary>
    public event Action<FoeCue>? Heard;

    /// <summary>What kind of monster it is.</summary>
    public EnemyDefinition Definition => definition;

    /// <summary>What it is heard doing, those sounds of one action and attack in the order they are heard in.</summary>
    public IReadOnlyList<FoeCue> Cues { get; set; } = [];

    /// <summary>The middle of the body.</summary>
    public Vector3 Center => GlobalPosition + new Vector3(0, definition.Height * 0.5f, 0);

    /// <summary>How the monster moved lately, in meters per second.</summary>
    protected Vector3 Velocity { get; private set; }

    /// <summary>Whether the monster was just put somewhere else rather than walking there.</summary>
    protected bool HasJumped { get; private set; }

    /// <summary>The seconds the view has been shown for.</summary>
    protected float Clock { get; private set; }

    /// <summary>Shows the monster as it is at this moment.</summary>
    /// <param name="state">What it does.</param>
    /// <param name="position">Where its feet are.</param>
    /// <param name="yaw">Where it faces.</param>
    /// <param name="tick">The tick shown, which may lie between two whole ticks.</param>
    /// <param name="delta">The seconds since the last call.</param>
    public void Show(EnemyState state, Vector3 position, float yaw, double tick, float delta)
    {
        Clock += delta;

        HasJumped = !isPlaced || position.DistanceTo(last) > 6;

        if (HasJumped)
        {
            isPlaced = true;
            Velocity = Vector3.Zero;
        }
        else if (delta > 0)
        {
            Velocity = Velocity.Lerp((position - last) / delta, 0.3f);
        }

        last = position;
        Position = position;
        Rotation = new Vector3(0, yaw, 0);
        float time = MathF.Max(0, (float)(tick - state.ActionStart));
        float span = MathF.Max(1, state.ActionEnd - state.ActionStart);
        hurt = MathF.Max(0, hurt - (delta * 6));
        float fade = Fading(state.Action, Math.Clamp(time / span, 0, 1));
        Color flash = hurt > 0 ? new Color(1, 1, 1, hurt * 0.7f)
            : state.Action == EnemyAction.Windup ? new Color(1, 0.25f, 0.55f, 0.18f + (0.18f * MathF.Sin(Clock * 26)))
            : default;
        Pose(state, time, span, delta);
        Tint(flash, fade);
        Listen(state, time);
    }

    /// <summary>Lights the monster up for a moment, for a blow that landed on it.</summary>
    public virtual void Hurt()
        => hurt = 1;

    /// <summary>Shows that a blow was turned aside.</summary>
    public virtual void Ward()
    {
    }

    /// <summary>Gets the attack the monster performs.</summary>
    /// <param name="state">What it does.</param>
    /// <returns>The attack, or null while it does not attack.</returns>
    protected EnemyAttackDefinition? AttackOf(EnemyState state)
        => state.Action is EnemyAction.Windup or EnemyAction.Strike or EnemyAction.Recover && state.Attack >= 0 && state.Attack < definition.Attacks.Count ? definition.Attacks[state.Attack] : null;

    /// <summary>Eases a share between zero and one.</summary>
    /// <param name="share">The share.</param>
    /// <returns>The eased share.</returns>
    protected float Ease(float share)
    {
        float clamped = Math.Clamp(share, 0, 1);
        return clamped * clamped * (3 - (2 * clamped));
    }

    /// <summary>Gets how solid the monster is: it fades in when it enters and out when it is defeated.</summary>
    /// <param name="action">What it does.</param>
    /// <param name="share">How much of the action is over, from zero to one.</param>
    /// <returns>One for solid, zero for gone.</returns>
    protected virtual float Fading(EnemyAction action, float share)
        => action switch
        {
            EnemyAction.Spawn => share,
            EnemyAction.Dying => 1 - share,
            _ => 1
        };

    /// <summary>Moves the parts of the body.</summary>
    /// <param name="state">What the monster does.</param>
    /// <param name="time">The ticks since the action began.</param>
    /// <param name="span">How many ticks the action lasts.</param>
    /// <param name="delta">The seconds since the last call.</param>
    protected abstract void Pose(EnemyState state, float time, float span, float delta);

    /// <summary>Lights the body up and fades it.</summary>
    /// <param name="flash">The color to light up in, whose alpha is the strength.</param>
    /// <param name="fade">One for solid, zero for gone.</param>
    protected abstract void Tint(Color flash, float fade);

    // Every sound is heard once, and not at all by somebody who only comes to see the monster when it is long over.
    private void Listen(EnemyState state, float time)
    {
        if (Cues.Count == 0)
        {
            return;
        }

        (EnemyAction Action, int Attack, int Start) now = (state.Action, state.Attack, state.ActionStart);

        if (now != heard)
        {
            heard = now;
            beats = 0;
        }

        string? attack = AttackOf(state)?.Name;
        int due = 0;

        foreach (FoeCue cue in Cues)
        {
            if (cue.Action != state.Action || (cue.Attack is not null && cue.Attack != attack) || time < cue.Tick)
            {
                continue;
            }

            due++;

            if (due > beats)
            {
                beats = due;

                if (time < cue.Tick + latest)
                {
                    Heard?.Invoke(cue);
                }
            }
        }
    }
}
