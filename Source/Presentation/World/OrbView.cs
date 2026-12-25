namespace Markwardt.ActionSim;

/// <summary>An orb a monster left behind: a small light that bursts out, waits and flies to whoever comes near.</summary>
internal sealed partial class OrbView : Node3D
{
    /// <summary>Builds the orb.</summary>
    /// <param name="kind">What it gives.</param>
    /// <param name="kit">The shapes and materials.</param>
    /// <param name="effects">Where its sparks go.</param>
    public OrbView(OrbKind kind, IModelKit kit, EffectLayer effects)
    {
        this.effects = effects;
        Tint = kind switch
        {
            OrbKind.Health => new Color(0.4f, 1, 0.5f),
            OrbKind.Magic => new Color(0.4f, 0.65f, 1),
            _ => new Color(1, 0.85f, 0.3f)
        };
        AddChild(new MeshInstance3D { Mesh = kit.Ball, MaterialOverride = kit.Toon(Colors.White.Lerp(Tint, 0.55f), 0, 2.4f, false), Scale = Vector3.One * 0.1f, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off });
        MeshInstance3D halo = new() { Mesh = kit.Ball, MaterialOverride = kit.Effect("Aura"), Scale = Vector3.One * 0.24f, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
        AddChild(halo);
        halo.SetInstanceShaderParameter("tint", Tint);
        halo.SetInstanceShaderParameter("fill", 0.35f);
        halo.SetInstanceShaderParameter("edge", 1.2f);
        halo.SetInstanceShaderParameter("strength", 1f);
    }

    private readonly EffectLayer effects;
    private readonly float hover = 0.4f;
    private float owed;

    /// <summary>The color of the orb.</summary>
    public Color Tint { get; }

    /// <summary>Shows the orb as it is at this moment.</summary>
    /// <param name="state">What it does.</param>
    /// <param name="tick">The tick shown, which may lie between two whole ticks.</param>
    /// <param name="collector">Where the player who collects it is, or null while nobody does.</param>
    /// <param name="delta">The seconds since the last call.</param>
    public void Show(OrbState state, double tick, Vector3? collector, float delta)
    {
        float age = (float)(tick - state.StartTick);
        float settled = Math.Clamp(age / OrbSystem.SettleTicks, 0, 1);
        float eased = 1 - ((1 - settled) * (1 - settled));
        Vector3 rest = state.Position + new Vector3(0, hover + (MathF.Sin((age * 0.07f) + state.Position.X) * 0.08f), 0);
        Vector3 place = state.Origin.Lerp(rest, eased) + new Vector3(0, MathF.Sin(MathF.PI * settled) * 1.3f, 0);

        if (state.Collector != 0 && collector is { } goal)
        {
            float flown = Math.Clamp((float)(tick - state.CollectTick) / OrbSystem.FlightTicks, 0, 1);
            place = place.Lerp(goal, flown * flown);
            owed += delta * 40;

            while (owed >= 1)
            {
                owed -= 1;
                effects.Emit(place, Vector3.Zero, Tint, 0.2f, 0.07f);
            }
        }

        Position = place;
    }
}
