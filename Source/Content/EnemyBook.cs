namespace Markwardt.ActionSim;

/// <summary>Every kind of enemy.</summary>
internal sealed class EnemyBook
{
    /// <summary>All kinds of enemy.</summary>
    public IReadOnlyList<EnemyDefinition> All { get; } =
    [
        new()
        {
            Kind = EnemyKind.Dummy,
            Name = "Training Post",
            Health = 9999,
            Radius = 0.5f,
            Height = 1.7f,
            Weight = EnemyWeight.Light,
            SpawnTicks = 20,
            IsFoe = false
        },
        new()
        {
            Kind = EnemyKind.Mote,
            Name = "Mote",
            Health = 55,
            Radius = 0.45f,
            Height = 0.95f,
            Speed = 4.6f,
            Weight = EnemyWeight.Light,
            Range = 1.6f,
            HealthOrbs = 1,
            MagicOrbs = 1,
            SurgeOrbs = 1,
            Score = 10,
            Threat = 1,
            Attacks =
            [
                new()
                {
                    Name = "Swipe",
                    Windup = 30,
                    Strike = 12,
                    Recover = 26,
                    MaxRange = 2.2f,
                    Cooldown = 70,
                    MoveSpeed = 6,
                    MoveTicks = 6,
                    Hits = [new() { Start = 3, End = 8, Reach = 0.8f, Height = 0.6f, Radius = 1, Power = 7, Push = 3, Stun = 16 }]
                },
                new()
                {
                    Name = "Pounce",
                    Style = EnemyAttackStyle.Leap,
                    Windup = 34,
                    Strike = 24,
                    Recover = 30,
                    MinRange = 3,
                    MaxRange = 7,
                    Cooldown = 200,
                    MoveTicks = 14,
                    Arc = 1.5f,
                    Weight = 0.6f,
                    Hits = [new() { Start = 12, End = 20, Reach = 0.4f, Height = 0.5f, Radius = 1.1f, Power = 9, Push = 5, Stun = 18 }]
                }
            ]
        },
        new()
        {
            Kind = EnemyKind.Lancer,
            Name = "Lancer",
            Health = 130,
            Radius = 0.5f,
            Height = 1.8f,
            Speed = 3.4f,
            Weight = EnemyWeight.Medium,
            Range = 2.4f,
            HealthOrbs = 2,
            MagicOrbs = 2,
            SurgeOrbs = 2,
            Score = 30,
            Threat = 2.5f,
            Attacks =
            [
                new()
                {
                    Name = "Thrust",
                    Windup = 32,
                    Strike = 34,
                    Recover = 30,
                    MaxRange = 3.2f,
                    Cooldown = 90,
                    MoveSpeed = 4,
                    MoveTicks = 10,
                    Hits =
                    [
                        new() { Start = 4, End = 9, Reach = 1.6f, Radius = 1, Power = 9, Push = 3, Stun = 16 },
                        new() { Start = 20, End = 26, Reach = 1.7f, Radius = 1.1f, Power = 11, Push = 7, Lift = 5, Stun = 20, Flags = HitFlags.Tumble }
                    ]
                },
                new()
                {
                    Name = "Charge",
                    Style = EnemyAttackStyle.Charge,
                    Windup = 48,
                    Strike = 44,
                    Recover = 50,
                    MinRange = 5,
                    MaxRange = 14,
                    Cooldown = 260,
                    MoveSpeed = 15,
                    MoveTicks = 40,
                    IsArmored = true,
                    Reaction = ReactionKind.Vault,
                    ReactionStart = 18,
                    ReactionEnd = 80,
                    Hits = [new() { Start = 0, End = 40, Reach = 1.2f, Radius = 1.1f, Power = 16, Push = 10, Lift = 6, Stun = 24, Flags = HitFlags.Tumble }]
                }
            ]
        },
        new()
        {
            Kind = EnemyKind.Wisp,
            Name = "Wisp",
            Health = 75,
            Radius = 0.45f,
            Height = 1,
            Speed = 3.6f,
            Hover = 1.7f,
            Weight = EnemyWeight.Light,
            Range = 10,
            HealthOrbs = 1,
            MagicOrbs = 3,
            SurgeOrbs = 1,
            Score = 25,
            Threat = 2,
            Sight = 17,
            Attacks =
            [
                new()
                {
                    Name = "Bolt",
                    Style = EnemyAttackStyle.Shot,
                    Windup = 34,
                    Strike = 10,
                    Recover = 30,
                    MinRange = 4,
                    MaxRange = 17,
                    Cooldown = 150,
                    Shots = [new(0, ProjectileKind.WispBolt)]
                },
                new()
                {
                    Name = "Blink",
                    Style = EnemyAttackStyle.Blink,
                    Windup = 14,
                    Strike = 20,
                    Recover = 14,
                    MaxRange = 3.5f,
                    Cooldown = 240
                }
            ]
        },
        new()
        {
            Kind = EnemyKind.Bulwark,
            Name = "Bulwark",
            Health = 340,
            Radius = 1.05f,
            Height = 2.3f,
            Speed = 2.3f,
            Weight = EnemyWeight.Heavy,
            FrontArmor = 0.3f,
            Range = 2.6f,
            Bars = 2,
            HealthOrbs = 4,
            MagicOrbs = 4,
            SurgeOrbs = 5,
            Score = 80,
            Threat = 5,
            Attacks =
            [
                new()
                {
                    Name = "Slam",
                    Windup = 46,
                    Strike = 14,
                    Recover = 80,
                    MaxRange = 3.8f,
                    Cooldown = 200,
                    IsArmored = true,
                    Zone = ZoneKind.Shockwave,
                    ZoneTick = 4,
                    Reaction = ReactionKind.Topple,
                    ReactionStart = 52,
                    ReactionEnd = 130,
                    Hits = [new() { Start = 2, End = 8, Reach = 1.6f, Height = 0.8f, Radius = 2.2f, Power = 20, Push = 8, Lift = 7, Stun = 24, Flags = HitFlags.Tumble }]
                },
                new()
                {
                    Name = "Roll",
                    Style = EnemyAttackStyle.Charge,
                    Windup = 40,
                    Strike = 50,
                    Recover = 60,
                    MinRange = 5,
                    MaxRange = 14,
                    Cooldown = 320,
                    MoveSpeed = 11,
                    MoveTicks = 46,
                    IsArmored = true,
                    Weight = 0.7f,
                    Reaction = ReactionKind.Topple,
                    ReactionStart = 90,
                    ReactionEnd = 140,
                    Hits = [new() { Start = 0, End = 46, Reach = 0.4f, Height = 1.1f, Radius = 1.6f, Power = 18, Push = 11, Lift = 6, Stun = 24, Flags = HitFlags.Tumble }]
                }
            ]
        },
        new()
        {
            Kind = EnemyKind.Regent,
            Name = "The Hollow Regent",
            Health = 2200,
            Radius = 0.75f,
            Height = 2.5f,
            Speed = 4.4f,
            Weight = EnemyWeight.Boss,
            Range = 3,
            Bars = 5,
            SpawnTicks = 90,
            HealthOrbs = 12,
            MagicOrbs = 12,
            SurgeOrbs = 12,
            Score = 1000,
            Sight = 99,
            Attacks =
            [
                new()
                {
                    Name = "Triple",
                    Windup = 34,
                    Strike = 80,
                    Recover = 40,
                    MaxRange = 4.4f,
                    Cooldown = 100,
                    MoveSpeed = 5,
                    MoveTicks = 62,
                    Hits =
                    [
                        new() { Start = 5, End = 11, Reach = 1.8f, Radius = 1.7f, Power = 10, Push = 3, Stun = 18 },
                        new() { Start = 27, End = 33, Reach = 1.8f, Radius = 1.7f, Power = 10, Push = 3, Stun = 18 },
                        new() { Start = 56, End = 64, Reach = 1.9f, Radius = 2, Power = 15, Push = 10, Lift = 7, Stun = 24, Flags = HitFlags.Tumble }
                    ]
                },
                new()
                {
                    Name = "Dash",
                    Style = EnemyAttackStyle.Charge,
                    Windup = 44,
                    Strike = 22,
                    Recover = 50,
                    MinRange = 5,
                    MaxRange = 17,
                    Cooldown = 240,
                    MoveSpeed = 30,
                    MoveTicks = 18,
                    IsArmored = true,
                    Reaction = ReactionKind.Clash,
                    ReactionStart = 22,
                    ReactionEnd = 58,
                    Hits = [new() { Start = 0, End = 18, Reach = 1.3f, Radius = 1.7f, Power = 22, Push = 12, Lift = 7, Stun = 24, Flags = HitFlags.Tumble }]
                },
                new()
                {
                    Name = "Skyfall",
                    Style = EnemyAttackStyle.Leap,
                    Windup = 36,
                    Strike = 40,
                    Recover = 56,
                    MinRange = 3,
                    MaxRange = 15,
                    Cooldown = 300,
                    MoveTicks = 30,
                    Arc = 5,
                    IsArmored = true,
                    Zone = ZoneKind.Shockwave,
                    ZoneTick = 31,
                    Hits = [new() { Start = 30, End = 37, Reach = 0, Height = 0.8f, Radius = 2.6f, Power = 22, Push = 9, Lift = 8, Stun = 24, Flags = HitFlags.Tumble | HitFlags.Around }]
                },
                new()
                {
                    Name = "Starfall",
                    Style = EnemyAttackStyle.Shot,
                    Windup = 40,
                    Strike = 30,
                    Recover = 40,
                    MinRange = 6,
                    MaxRange = 22,
                    Cooldown = 280,
                    Weight = 0.8f,
                    Shots = [new(0, ProjectileKind.RegentStar, 5, 0.3f)]
                },
                new()
                {
                    Name = "Cyclone",
                    Windup = 40,
                    Strike = 76,
                    Recover = 60,
                    MaxRange = 10,
                    Cooldown = 420,
                    MoveSpeed = 6.5f,
                    MoveTicks = 70,
                    IsArmored = true,
                    IsDesperate = true,
                    Weight = 1.4f,
                    Hits =
                    [
                        new() { Start = 2, End = 8, Reach = 0, Radius = 2.7f, Power = 8, Push = 2, Stun = 14, Flags = HitFlags.Around },
                        new() { Start = 16, End = 22, Reach = 0, Radius = 2.7f, Power = 8, Push = 2, Stun = 14, Flags = HitFlags.Around },
                        new() { Start = 30, End = 36, Reach = 0, Radius = 2.7f, Power = 8, Push = 2, Stun = 14, Flags = HitFlags.Around },
                        new() { Start = 44, End = 50, Reach = 0, Radius = 2.7f, Power = 8, Push = 2, Stun = 14, Flags = HitFlags.Around },
                        new() { Start = 62, End = 70, Reach = 0, Radius = 3.2f, Power = 16, Push = 11, Lift = 7, Stun = 24, Flags = HitFlags.Around | HitFlags.Tumble }
                    ]
                }
            ]
        }
    ];

    /// <summary>Gets a kind of enemy.</summary>
    /// <param name="kind">Which kind, which may be a number off the network.</param>
    /// <returns>The kind, or the training post when there is none.</returns>
    public EnemyDefinition this[EnemyKind kind] => (int)kind >= 0 && (int)kind < All.Count ? All[(int)kind] : All[0];
}
