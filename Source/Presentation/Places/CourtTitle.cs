namespace Markwardt.LingeringSky;

/// <summary>The title of battle mode: the largest arena above the clouds with its courts lit and nobody in it, only the weapons that somebody has left standing in its floor.</summary>
internal sealed partial class CourtTitle : TitleScene
{
    /// <summary>Builds the arena, and has the weapons made beside the game.</summary>
    /// <param name="kit">The shapes and materials.</param>
    /// <param name="views">Makes the sky.</param>
    /// <param name="arenas">The arenas.</param>
    public CourtTitle(IModelKit kit, IWorldViews views, ArenaBook arenas)
    {
        this.views = views;
        arena = new ArenaView(kit, arenas.All[^1]);
        AddChild(arena);
        Bladesmith smith = new();
        weapons =
        [
            (kit.Painted("Sword", smith.Sword, 1024), new Vector3(1.05f, 0.86f, 25.4f), 0.45f, new Vector2(0.08f, -0.15f)),
            (kit.Painted("Greatsword", smith.Greatsword, 1024), new Vector3(3.6f, 1.36f, 19), -0.3f, new Vector2(-0.12f, 0.14f)),
            (kit.Painted("Lance", smith.Lance, 1024), new Vector3(0.4f, 1.5f, 15.2f), 1.1f, new Vector2(0.08f, 0.12f)),
            (kit.Painted("Sword", smith.Sword, 1024), new Vector3(10, 0.86f, 13), -0.7f, new Vector2(0.16f, 0.1f))
        ];
        Prepare();
    }

    private readonly IWorldViews views;
    private readonly ArenaView arena;
    private readonly (PaintedModel Model, Vector3 Place, float Yaw, Vector2 Lean)[] weapons;
    private readonly BoutState[] bouts = [new() { Phase = BoutPhase.Fight, Court = 2 }, new() { Phase = BoutPhase.Fight, Court = 5 }, new() { Phase = BoutPhase.Fight, Court = 7 }];
    private readonly float drift = 90;
    private Atmosphere? air;
    private int asked;
    private bool isArmed;

    /// <inheritdoc />
    public override bool IsBuilt => isArmed;

    /// <inheritdoc />
    protected override void Begin()
    {
        air = views.Dusk();
        AddChild(air);
        arena.Follow(MatchPhase.Fight, bouts);
    }

    /// <inheritdoc />
    protected override void End()
    {
        if (air is not null)
        {
            // Taken out at once, since the engine only knows one sky at a time and the next scene brings its own.
            RemoveChild(air);
            air.QueueFree();
            air = null;
        }
    }

    /// <inheritdoc />
    protected override void Prepare()
    {
        if (isArmed)
        {
            return;
        }

        // The second time says that somebody waits for them.
        for (; asked < 2; asked++)
        {
            foreach ((PaintedModel model, _, _, _) in weapons)
            {
                model.Prepare();
            }
        }

        if (weapons.All(weapon => weapon.Model.IsReady))
        {
            isArmed = true;

            foreach ((PaintedModel model, Vector3 place, float yaw, Vector2 lean) in weapons)
            {
                AddChild(new MeshInstance3D { Mesh = model.Part(), MaterialOverride = model.Material, Position = place, Basis = Basis.FromEuler(new Vector3(lean.X, 0, lean.Y)) * new Basis(Vector3.Up, yaw) * new Basis(Vector3.Right, MathF.PI) });
            }
        }
    }

    /// <inheritdoc />
    protected override (Vector3 Eye, Vector3 Goal) Look(float clock)
    {
        float along = MathF.Sin(clock * MathF.Tau / drift);
        return (new Vector3(-1 + (0.6f * along), 1.15f + (0.04f * MathF.Sin(clock * 0.4f)), 27.8f), new Vector3(6, 4.7f, 0));
    }

    /// <inheritdoc />
    protected override void Follow(float clock, float step, Vector3 eye)
        => Prepare();
}
