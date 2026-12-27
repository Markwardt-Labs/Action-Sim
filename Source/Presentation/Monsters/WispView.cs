namespace Markwardt.LingeringSky;

/// <summary>A wisp: a floating bell of pale light with a ring around it and ribbons below, which casts from afar.</summary>
internal sealed partial class WispView : EnemyView
{
    /// <summary>Builds the wisp.</summary>
    /// <param name="definition">What kind of monster it is.</param>
    /// <param name="model">Its body, made by <see cref="Toymaker" />.</param>
    public WispView(EnemyDefinition definition, PaintedModel model)
        : base(definition)
    {
        figure = new Figure(model);
        AddChild(figure);
        body = figure.Joint(null, new Vector3(0, 0.5f, 0));
        ring = figure.Joint(body, Vector3.Zero);
        figure.Add(body, 0);
        figure.Add(ring, 1);

        for (int index = 0; index < 3; index++)
        {
            float angle = MathF.Tau * index / 3;
            Node3D hinge = figure.Joint(body, new Vector3(MathF.Cos(angle) * 0.2f, -0.2f, MathF.Sin(angle) * 0.2f));
            hinge.Rotation = new Vector3(0, -angle + (MathF.PI * 0.5f), 0);
            figure.Add(hinge, 2);
            tails.Add(new Streamer(hinge, 0.1f, 0.12f, 2 + index));
        }
    }

    private readonly Figure figure;
    private readonly Node3D body;
    private readonly Node3D ring;
    private readonly List<Streamer> tails = [];
    private float turn;

    /// <inheritdoc />
    protected override void Pose(EnemyState state, float time, float span, float delta)
    {
        float share = Math.Clamp(time / span, 0, 1);
        float size = 1;
        float lean = 0;
        float speed = 1.6f;
        EnemyAttackDefinition? attack = AttackOf(state);

        switch (state.Action)
        {
            case EnemyAction.Windup when attack?.Style == EnemyAttackStyle.Blink:
                size = 1 - (0.5f * Ease(share));
                speed = 9;
                break;

            case EnemyAction.Windup:
                lean = -0.35f * Ease(share);
                speed = 1.6f + (share * 12);
                size = 1 + (0.12f * share);
                break;

            case EnemyAction.Strike when attack?.Style == EnemyAttackStyle.Blink:
                size = MathF.Abs((share * 2) - 1) * 0.5f;
                speed = 14;
                break;

            case EnemyAction.Strike:
                lean = 0.45f * (1 - share);
                size = 1.15f - (0.15f * share);
                break;

            case EnemyAction.Recover when attack?.Style == EnemyAttackStyle.Blink:
                size = Mathf.Lerp(0.5f, 1, Ease(share));
                break;

            case EnemyAction.Stagger:
                lean = -0.6f * (1 - share);
                break;

            case EnemyAction.Launched:
                lean = -time * 0.25f;
                break;

            case EnemyAction.Down:
                lean = -1.4f * (1 - Ease((share - 0.6f) * 2.5f));
                break;

            case EnemyAction.Dying:
                size = 1 - share;
                speed = 12;
                break;

            case EnemyAction.Spawn:
                size = Ease(share);
                speed = 8;
                break;
        }

        turn += delta * speed;
        body.Position = new Vector3(0, 0.5f + (MathF.Sin(Clock * 2.2f) * 0.07f), 0);
        body.Basis = new Basis(Vector3.Right, lean) * Basis.FromScale(Vector3.One * MathF.Max(size, 0.01f));
        ring.Basis = new Basis(Vector3.Up, turn) * new Basis(Vector3.Right, 0.5f);
        float pace = Heading.Flat(Velocity).Length();

        foreach (Streamer tail in tails)
        {
            tail.Update(pace, Velocity.Y, Clock, delta);
        }
    }

    /// <inheritdoc />
    protected override void Tint(Color flash, float fade)
    {
        figure.Flash(flash);
        figure.Fade(fade);
    }
}
