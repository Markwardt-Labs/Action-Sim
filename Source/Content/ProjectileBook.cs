namespace Markwardt.ActionSim;

/// <summary>Every projectile.</summary>
internal sealed class ProjectileBook
{
    /// <summary>All projectiles.</summary>
    public IReadOnlyList<ProjectileDefinition> All { get; } =
    [
        new()
        {
            Kind = ProjectileKind.FrostShard,
            Speed = 28,
            TurnRate = 2.5f,
            Lifetime = 60,
            Pierce = 2,
            Hit = new() { Start = 0, End = 0, Radius = 0.9f, Power = 24, Push = 5, Stun = 36, Flags = HitFlags.Magic }
        },
        new()
        {
            Kind = ProjectileKind.TideBolt,
            Speed = 30,
            TurnRate = 7,
            Lifetime = 50,
            Hit = new() { Start = 0, End = 0, Radius = 0.7f, Power = 15, Push = 1.5f, Lift = 2.2f, Stun = 24, Flags = HitFlags.Magic }
        },
        new()
        {
            Kind = ProjectileKind.TideBurst,
            Speed = 24,
            TurnRate = 5,
            Lifetime = 60,
            Pierce = 1,
            Hit = new() { Start = 0, End = 0, Radius = 1.2f, Power = 22, Push = 8, Lift = 5, Stun = 40, Flags = HitFlags.Magic | HitFlags.Finisher | HitFlags.Launch }
        },
        new()
        {
            Kind = ProjectileKind.WispBolt,
            Speed = 10.5f,
            TurnRate = 1.6f,
            Lifetime = 260,
            IsReflectable = true,
            Hit = new() { Start = 0, End = 0, Radius = 0.5f, Power = 10, Push = 4, Stun = 18 }
        },
        new()
        {
            Kind = ProjectileKind.RegentStar,
            Speed = 9,
            TurnRate = 1.2f,
            Lifetime = 300,
            IsReflectable = true,
            Hit = new() { Start = 0, End = 0, Radius = 0.6f, Power = 13, Push = 6, Stun = 20 }
        }
    ];

    /// <summary>Gets a projectile.</summary>
    /// <param name="kind">Which projectile, which may be a number off the network.</param>
    /// <returns>The projectile, or the first one when there is none.</returns>
    public ProjectileDefinition this[ProjectileKind kind] => (int)kind >= 0 && (int)kind < All.Count ? All[(int)kind] : All[0];
}
