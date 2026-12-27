namespace Markwardt.LingeringSky;

/// <summary>
/// The creatures of the void that come through the break over Lullmere, made for heroes who have nothing but a tool in their hands.
/// Each warns for long, is open for long and teaches one thing. None of them is ever drawn for a round.
/// </summary>
internal sealed class BeastBook
{
    /// <summary>All of them.</summary>
    public IReadOnlyList<EnemyDefinition> All { get; } =
    [
        new()
        {
            Kind = EnemyKind.Darter,
            Name = "Darter",
            Health = 60,
            Radius = 0.42f,
            Height = 0.7f,
            Speed = 2.6f,
            Weight = EnemyWeight.Light,
            Range = 4.6f,
            HealthOrbs = 1,
            MagicOrbs = 1,
            SurgeOrbs = 1,
            Score = 12,
            Sight = 11,
            Attacks =
            [
                new()
                {
                    Name = "Dart",
                    Style = EnemyAttackStyle.Charge,
                    Windup = 40,
                    Strike = 26,
                    Recover = 72,
                    MaxRange = 6.4f,
                    Cooldown = 80,
                    MoveSpeed = 20,
                    MoveTicks = 18,
                    Hits = [new() { Start = 0, End = 18, Reach = 0.6f, Height = 0.45f, Radius = 0.65f, Power = 8, Push = 6, Stun = 20 }]
                }
            ]
        },
        new()
        {
            Kind = EnemyKind.Brood,
            Name = "Brood",
            Health = 420,
            Radius = 0.95f,
            Height = 2.3f,
            Speed = 1.9f,
            Weight = EnemyWeight.Heavy,
            Poise = 6,
            Range = 2.4f,
            Bars = 2,
            SpawnTicks = 60,
            HealthOrbs = 5,
            MagicOrbs = 4,
            SurgeOrbs = 5,
            Score = 90,
            Sight = 16,
            Attacks =
            [
                new()
                {
                    Name = "Spill",
                    Style = EnemyAttackStyle.Shot,
                    Windup = 52,
                    Strike = 34,
                    Recover = 56,
                    MaxRange = 14,
                    Cooldown = 420,
                    Weight = 1.6f,
                    Spawns = EnemyKind.Mote,
                    SpawnCount = 2,
                    SpawnCap = 4,
                    SpawnTick = 10
                },
                new()
                {
                    Name = "Shake Off",
                    Windup = 38,
                    Strike = 38,
                    Recover = 48,
                    MaxRange = 1.3f,
                    Cooldown = 200,
                    Hits =
                    [
                        new() { Start = 5, End = 13, Reach = 0, Height = 0.9f, Radius = 2.1f, Power = 6, Push = 4, Stun = 18, Flags = HitFlags.Around },
                        new() { Start = 23, End = 31, Reach = 0, Height = 0.9f, Radius = 2.2f, Power = 8, Push = 9, Stun = 22, Flags = HitFlags.Around }
                    ]
                },
                new()
                {
                    Name = "Lurch",
                    Windup = 46,
                    Strike = 24,
                    Recover = 66,
                    MaxRange = 3.4f,
                    Cooldown = 170,
                    MoveSpeed = 8,
                    MoveTicks = 11,
                    Hits = [new() { Start = 9, End = 16, Reach = 1.4f, Height = 0.8f, Radius = 1.4f, Power = 11, Push = 8, Lift = 5, Stun = 24, Flags = HitFlags.Tumble }]
                }
            ]
        },
        new()
        {
            Kind = EnemyKind.Longjaw,
            Name = "Longjaw",
            Health = 460,
            Radius = 0.8f,
            Height = 1,
            Speed = 3.1f,
            Weight = EnemyWeight.Heavy,
            Poise = 6,
            Range = 4,
            Bars = 2,
            SpawnTicks = 60,
            HealthOrbs = 5,
            MagicOrbs = 4,
            SurgeOrbs = 5,
            Score = 90,
            Sight = 18,
            Attacks =
            [
                new()
                {
                    Name = "Lunge",
                    Style = EnemyAttackStyle.Charge,
                    Windup = 50,
                    Strike = 46,
                    Recover = 74,
                    MinRange = 2.4f,
                    MaxRange = 11,
                    Cooldown = 190,
                    MoveSpeed = 20,
                    MoveTicks = 36,
                    IsArmored = true,
                    Weight = 1.4f,
                    Hits = [new() { Start = 0, End = 36, Reach = 1.2f, Height = 0.6f, Radius = 0.9f, Power = 12, Push = 9, Lift = 5, Stun = 24, Flags = HitFlags.Tumble }]
                },
                new()
                {
                    Name = "Double Lunge",
                    Style = EnemyAttackStyle.Charge,
                    Windup = 46,
                    Strike = 42,
                    Recover = 60,
                    MinRange = 2.4f,
                    MaxRange = 11,
                    Cooldown = 340,
                    MoveSpeed = 20,
                    MoveTicks = 32,
                    IsArmored = true,
                    IsDesperate = true,
                    Weight = 1.8f,
                    FollowedBy = "Second Lunge",
                    Hits = [new() { Start = 0, End = 32, Reach = 1.2f, Height = 0.6f, Radius = 0.9f, Power = 10, Push = 8, Lift = 5, Stun = 24, Flags = HitFlags.Tumble }]
                },
                new()
                {
                    Name = "Second Lunge",
                    Style = EnemyAttackStyle.Charge,
                    Windup = 46,
                    Strike = 46,
                    Recover = 90,
                    MaxRange = 20,
                    MoveSpeed = 21,
                    MoveTicks = 36,
                    IsArmored = true,
                    Weight = 0,
                    Hits = [new() { Start = 0, End = 36, Reach = 1.2f, Height = 0.6f, Radius = 0.9f, Power = 10, Push = 9, Lift = 5, Stun = 24, Flags = HitFlags.Tumble }]
                },
                new()
                {
                    Name = "Tail Sweep",
                    Windup = 40,
                    Strike = 24,
                    Recover = 46,
                    MaxRange = 1.7f,
                    Cooldown = 190,
                    Hits = [new() { Start = 6, End = 16, Reach = 0, Height = 0.7f, Radius = 2.6f, Power = 8, Push = 9, Stun = 24, Flags = HitFlags.Around }]
                },
                new()
                {
                    Name = "Snap",
                    Windup = 34,
                    Strike = 16,
                    Recover = 40,
                    MaxRange = 1.8f,
                    Cooldown = 100,
                    MoveSpeed = 5,
                    MoveTicks = 6,
                    Hits = [new() { Start = 4, End = 9, Reach = 1.5f, Height = 0.7f, Radius = 0.95f, Power = 9, Push = 5, Stun = 22 }]
                }
            ]
        },
        new()
        {
            Kind = EnemyKind.Toller,
            Name = "Toller",
            Health = 480,
            Radius = 0.9f,
            Height = 2.9f,
            Speed = 1.5f,
            Weight = EnemyWeight.Heavy,
            Poise = 6,
            Range = 4.5f,
            Bars = 2,
            SpawnTicks = 60,
            HealthOrbs = 5,
            MagicOrbs = 4,
            SurgeOrbs = 5,
            Score = 90,
            Sight = 20,
            Attacks =
            [
                new()
                {
                    Name = "Toll",
                    Style = EnemyAttackStyle.Shot,
                    Windup = 46,
                    Strike = 26,
                    Recover = 44,
                    MinRange = 1.6f,
                    MaxRange = 17,
                    Cooldown = 110,
                    Shots = [new(6, ProjectileKind.TollRing)]
                },
                new()
                {
                    Name = "Peal",
                    Style = EnemyAttackStyle.Shot,
                    Windup = 50,
                    Strike = 104,
                    Recover = 60,
                    MinRange = 1.6f,
                    MaxRange = 17,
                    Cooldown = 340,
                    IsDesperate = true,
                    Weight = 1.6f,
                    Shots = [new(6, ProjectileKind.TollRing), new(46, ProjectileKind.TollRing), new(86, ProjectileKind.TollRing)]
                },
                new()
                {
                    Name = "Drop",
                    Windup = 55,
                    Strike = 34,
                    Recover = 84,
                    MaxRange = 2.8f,
                    Cooldown = 220,
                    IsArmored = true,
                    Weight = 1.6f,
                    Zone = ZoneKind.TollWave,
                    ZoneTick = 18,
                    Hits = [new() { Start = 5, End = 10, Reach = 1.6f, Height = 0.8f, Radius = 1.5f, Power = 12, Push = 7, Lift = 5, Stun = 26, Flags = HitFlags.Tumble }]
                }
            ]
        },
        new()
        {
            Kind = EnemyKind.Magpie,
            Name = "The Magpie",
            Health = 1500,
            Radius = 0.9f,
            Height = 2.6f,
            Speed = 4,
            Weight = EnemyWeight.Boss,
            Poise = 5,
            Range = 2.8f,
            Bars = 4,
            SpawnTicks = 90,
            FallTicks = 200,
            Revenge = ZoneKind.WingBurst,
            HealthOrbs = 10,
            MagicOrbs = 10,
            SurgeOrbs = 10,
            Score = 700,
            Sight = 99,
            Attacks =
            [
                new()
                {
                    Name = "Peck",
                    Windup = 34,
                    Strike = 40,
                    Recover = 52,
                    MaxRange = 2.6f,
                    Cooldown = 110,
                    MoveSpeed = 4,
                    MoveTicks = 26,
                    Hits =
                    [
                        new() { Start = 5, End = 10, Reach = 1.9f, Height = 0.8f, Radius = 0.95f, Power = 6, Push = 2, Stun = 20 },
                        new() { Start = 25, End = 30, Reach = 2, Height = 0.8f, Radius = 0.95f, Power = 8, Push = 6, Stun = 22 }
                    ]
                },
                new()
                {
                    Name = "Wing Sweep",
                    Windup = 42,
                    Strike = 26,
                    Recover = 54,
                    MaxRange = 2.8f,
                    Cooldown = 180,
                    MoveSpeed = 3,
                    MoveTicks = 8,
                    Hits = [new() { Start = 6, End = 13, Reach = 1.2f, Height = 0.9f, Radius = 2.2f, Power = 10, Push = 9, Stun = 24 }]
                },
                new()
                {
                    Name = "Snatch",
                    Style = EnemyAttackStyle.Charge,
                    Windup = 50,
                    Strike = 40,
                    Recover = 66,
                    MaxRange = 11,
                    Cooldown = 260,
                    MoveSpeed = 19,
                    MoveTicks = 30,
                    IsArmored = true,
                    Hits = [new() { Start = 0, End = 30, Reach = 1.1f, Height = 0.8f, Radius = 1.05f, Power = 11, Push = 9, Lift = 5, Stun = 24, Flags = HitFlags.Tumble }]
                },
                new()
                {
                    Name = "Glitter",
                    Style = EnemyAttackStyle.Shot,
                    Windup = 42,
                    Strike = 24,
                    Recover = 48,
                    MinRange = 1.5f,
                    MaxRange = 18,
                    Cooldown = 240,
                    Shots = [new(4, ProjectileKind.GlitterScrap, 5, 0.2f)]
                },
                new()
                {
                    Name = "Gust",
                    Windup = 44,
                    Strike = 44,
                    Recover = 44,
                    MaxRange = 4.5f,
                    Cooldown = 420,
                    IsArmored = true,
                    Weight = 0.7f,
                    Hits =
                    [
                        new() { Start = 5, End = 12, Reach = 2.4f, Height = 1, Radius = 2.6f, Push = 13, Stun = 14 },
                        new() { Start = 27, End = 34, Reach = 2.4f, Height = 1, Radius = 2.8f, Push = 15, Stun = 14 }
                    ]
                },
                new()
                {
                    Name = "Shine Dive",
                    Style = EnemyAttackStyle.Leap,
                    Windup = 40,
                    Strike = 106,
                    Recover = 126,
                    MaxRange = 14,
                    Cooldown = 620,
                    MoveTicks = 90,
                    HangTicks = 44,
                    FallTicks = 12,
                    Arc = 5,
                    IsArmored = true,
                    IsDesperate = true,
                    Weight = 1.6f,
                    Zone = ZoneKind.ShineWave,
                    ZoneTick = 91,
                    Hits = [new() { Start = 86, End = 94, Reach = 0, Height = 0.8f, Radius = 1.5f, Power = 12, Push = 8, Lift = 6, Stun = 26, Flags = HitFlags.Tumble | HitFlags.Around }]
                },
                new()
                {
                    Name = "Glitter Storm",
                    Style = EnemyAttackStyle.Shot,
                    Windup = 48,
                    Strike = 100,
                    Recover = 70,
                    MinRange = 1.2f,
                    MaxRange = 18,
                    Cooldown = 520,
                    IsArmored = true,
                    IsDesperate = true,
                    Weight = 1.2f,
                    Shots =
                    [
                        new(4, ProjectileKind.GlitterScrap, 4, 0.26f),
                        new(28, ProjectileKind.GlitterScrap, 5, 0.26f),
                        new(52, ProjectileKind.GlitterScrap, 4, 0.26f),
                        new(76, ProjectileKind.GlitterScrap, 5, 0.26f)
                    ]
                }
            ]
        },
        new()
        {
            Kind = EnemyKind.Sack,
            Name = "Heavy Sack",
            Health = 9999,
            Radius = 0.45f,
            Height = 2.2f,
            Weight = EnemyWeight.Heavy,
            SpawnTicks = 20,
            Sight = 4,
            IsFoe = false,
            IsPlayful = true,
            IsRooted = true,
            Attacks =
            [
                new()
                {
                    Name = "Swing",
                    Windup = 58,
                    Strike = 30,
                    Recover = 80,
                    MaxRange = 1.3f,
                    Cooldown = 60,
                    Hits = [new() { Start = 9, End = 20, Reach = 1.3f, Height = 1, Radius = 0.75f, Power = 1, Push = 7, Lift = 5, Stun = 24, Flags = HitFlags.Tumble }]
                }
            ]
        }
    ];
}
