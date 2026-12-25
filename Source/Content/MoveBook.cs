namespace Markwardt.ActionSim;

/// <summary>Every move a player can perform.</summary>
internal sealed class MoveBook
{
    /// <summary>Writes the moves.</summary>
    public MoveBook()
    {
        All =
        [
            .. Blade(),
            .. Twin(),
            .. Tide(),
            .. Reactions()
        ];
        byId = new MoveDefinition?[Enum.GetValues<MoveId>().Length];

        foreach (MoveDefinition move in All)
        {
            byId[(int)move.Id] = move;
        }
    }

    private readonly MoveDefinition?[] byId;

    /// <summary>All moves.</summary>
    public IReadOnlyList<MoveDefinition> All { get; }

    /// <summary>Gets a move.</summary>
    /// <param name="id">Which move.</param>
    /// <returns>The move.</returns>
    /// <exception cref="KeyNotFoundException">There is no such move.</exception>
    public MoveDefinition this[MoveId id] => Find(id) ?? throw new KeyNotFoundException($"There is no move '{id}'.");

    /// <summary>Looks for a move.</summary>
    /// <param name="id">Which move, which may be a number off the network.</param>
    /// <returns>The move, or null when there is none.</returns>
    public MoveDefinition? Find(MoveId id)
        => (int)id > 0 && (int)id < byId.Length ? byId[(int)id] : null;

    private IEnumerable<MoveDefinition> Blade()
        =>
        [
            new()
            {
                Id = MoveId.Slash1,
                Name = "Slash",
                Duration = 42,
                Cancel = 25,
                LungeStart = 3,
                LungeEnd = 12,
                LungeSpeed = 16,
                Advance = 3,
                TurnEnd = 12,
                Hits = [new() { Start = 11, End = 17, Power = 18, Push = 2.5f, Stun = 36 }]
            },
            new()
            {
                Id = MoveId.Slash2,
                Name = "Backhand",
                Duration = 44,
                Cancel = 26,
                LungeStart = 3,
                LungeEnd = 12,
                LungeSpeed = 16,
                Advance = 3,
                TurnEnd = 12,
                Hits = [new() { Start = 11, End = 17, Power = 18, Push = 2.5f, Stun = 36 }]
            },
            new()
            {
                Id = MoveId.Slash3,
                Name = "Thrust",
                Duration = 48,
                Cancel = 29,
                LungeStart = 4,
                LungeEnd = 14,
                LungeSpeed = 17,
                Advance = 4,
                TurnEnd = 14,
                Hits = [new() { Start = 13, End = 20, Reach = 1.3f, Power = 22, Push = 3.5f, Stun = 48 }]
            },
            new()
            {
                Id = MoveId.BreakFinish,
                Name = "Break Finish",
                Duration = 74,
                Cancel = 56,
                IsFinisher = true,
                LungeStart = 5,
                LungeEnd = 26,
                LungeSpeed = 14,
                Advance = 2.5f,
                TurnEnd = 26,
                Hits = [new() { Start = 26, End = 33, Reach = 1.3f, Radius = 1.9f, Power = 54, Push = 12, Lift = 6, Stun = 54, Flags = HitFlags.Finisher | HitFlags.Launch }]
            },
            new()
            {
                Id = MoveId.NovaFinish,
                Name = "Nova Finish",
                Duration = 82,
                Cancel = 64,
                IsFinisher = true,
                TurnEnd = 6,
                Hits =
                [
                    new() { Start = 20, End = 27, Reach = 0, Radius = 3.6f, Power = 22, Push = 2, Lift = 4, Stun = 40, Flags = HitFlags.Finisher | HitFlags.Around },
                    new() { Start = 40, End = 47, Reach = 0, Radius = 4.8f, Power = 36, Push = 11, Lift = 7, Stun = 54, Flags = HitFlags.Finisher | HitFlags.Around | HitFlags.Launch }
                ]
            },
            new()
            {
                Id = MoveId.Rush,
                Name = "Rush",
                Duration = 44,
                Cancel = 27,
                LungeStart = 4,
                LungeEnd = 18,
                LungeSpeed = 36,
                Advance = 12,
                TurnEnd = 18,
                Hits = [new() { Start = 9, End = 20, Reach = 1.2f, Radius = 1.6f, Power = 18, Push = 4, Stun = 38 }]
            },
            new()
            {
                Id = MoveId.Rising,
                Name = "Rising Sweep",
                Duration = 46,
                Cancel = 27,
                IsAerial = true,
                LungeStart = 4,
                LungeEnd = 18,
                LungeSpeed = 18,
                TracksHeight = true,
                RiseTick = 4,
                RiseSpeed = 9,
                TurnEnd = 18,
                Hits = [new() { Start = 12, End = 20, Radius = 1.9f, Power = 18, Push = 1, Lift = 5, Stun = 40 }]
            },
            new()
            {
                Id = MoveId.Launch,
                Name = "Skyward Cut",
                Duration = 46,
                Cancel = 28,
                LungeStart = 3,
                LungeEnd = 12,
                LungeSpeed = 14,
                TurnEnd = 12,
                Hits = [new() { Start = 12, End = 19, Power = 16, Push = 0.5f, Lift = 13.5f, Stun = 50, Flags = HitFlags.Launch }]
            },
            new()
            {
                Id = MoveId.Air1,
                Name = "Air Slash",
                Duration = 40,
                Cancel = 24,
                IsAerial = true,
                LungeStart = 2,
                LungeEnd = 11,
                LungeSpeed = 18,
                Advance = 3,
                TracksHeight = true,
                TurnEnd = 11,
                Hits = [new() { Start = 10, End = 17, Radius = 1.7f, Power = 17, Push = 1, Lift = 4.4f, Stun = 38 }]
            },
            new()
            {
                Id = MoveId.Air2,
                Name = "Air Backhand",
                Duration = 40,
                Cancel = 24,
                IsAerial = true,
                LungeStart = 2,
                LungeEnd = 11,
                LungeSpeed = 18,
                Advance = 3,
                TracksHeight = true,
                TurnEnd = 11,
                Hits = [new() { Start = 10, End = 17, Radius = 1.7f, Power = 17, Push = 1, Lift = 4.4f, Stun = 38 }]
            },
            new()
            {
                Id = MoveId.Air3,
                Name = "Air Spin",
                Duration = 44,
                Cancel = 27,
                IsAerial = true,
                LungeStart = 2,
                LungeEnd = 13,
                LungeSpeed = 18,
                Advance = 3,
                TracksHeight = true,
                TurnEnd = 13,
                Hits = [new() { Start = 11, End = 19, Radius = 1.8f, Power = 20, Push = 1.5f, Lift = 5, Stun = 44 }]
            },
            new()
            {
                Id = MoveId.AirFinish,
                Name = "Skyfall Finish",
                Duration = 72,
                Cancel = 56,
                IsAerial = true,
                IsFinisher = true,
                Hop = 3.2f,
                LungeStart = 2,
                LungeEnd = 36,
                LungeSpeed = 16,
                Advance = 2,
                TracksHeight = true,
                TurnEnd = 36,
                Hits =
                [
                    new() { Start = 11, End = 17, Radius = 1.8f, Power = 13, Lift = 3.2f, Stun = 36, Flags = HitFlags.Finisher },
                    new() { Start = 21, End = 27, Radius = 1.8f, Power = 13, Lift = 4, Stun = 40, Flags = HitFlags.Finisher },
                    new() { Start = 38, End = 46, Radius = 2.1f, Power = 42, Push = 5, Lift = -24, Stun = 60, Flags = HitFlags.Finisher | HitFlags.Slam }
                ]
            },
            new()
            {
                Id = MoveId.AirDash,
                Name = "Air Spiral",
                Duration = 44,
                Cancel = 27,
                IsAerial = true,
                LungeStart = 3,
                LungeEnd = 17,
                LungeSpeed = 34,
                Advance = 12,
                TracksHeight = true,
                TurnEnd = 17,
                Hits = [new() { Start = 8, End = 19, Radius = 1.7f, Power = 18, Push = 1, Lift = 4.6f, Stun = 38 }]
            },
            new()
            {
                Id = MoveId.AirSweep,
                Name = "Horizon Sweep",
                Duration = 48,
                Cancel = 29,
                IsAerial = true,
                TurnEnd = 6,
                Hits = [new() { Start = 12, End = 20, Reach = 0, Radius = 3.1f, Power = 21, Push = 5, Lift = 3.5f, Stun = 40, Flags = HitFlags.Around }]
            },
            new()
            {
                Id = MoveId.Counter,
                Name = "Counter",
                Duration = 54,
                Cancel = 35,
                SafeTicks = 22,
                TurnEnd = 8,
                Hits = [new() { Start = 8, End = 16, Reach = 0, Radius = 3.3f, Power = 32, Push = 9, Lift = 5, Stun = 48, Flags = HitFlags.Around | HitFlags.Finisher | HitFlags.Launch }]
            },
            new()
            {
                Id = MoveId.Retaliate,
                Name = "Retaliate",
                Duration = 52,
                Cancel = 34,
                IsAerial = true,
                SafeTicks = 25,
                LungeStart = 4,
                LungeEnd = 18,
                LungeSpeed = 28,
                TracksHeight = true,
                TurnEnd = 18,
                Hits = [new() { Start = 16, End = 24, Radius = 2.1f, Power = 24, Push = 6, Lift = 3.5f, Stun = 40 }]
            }
        ];

    private IEnumerable<MoveDefinition> Twin()
        =>
        [
            TwinStrike(MoveId.Twin1, "Twin Slash", false, 40, 25, 17),
            TwinStrike(MoveId.Twin2, "Twin Cross", false, 40, 25, 17),
            TwinStrike(MoveId.Twin3, "Twin Spin", false, 40, 25, 17),
            TwinStrike(MoveId.Twin4, "Twin Rend", false, 42, 27, 18),
            TwinStrike(MoveId.Twin5, "Twin Fang", false, 42, 27, 18),
            new()
            {
                Id = MoveId.BlazeFinish,
                Name = "Blaze Finish",
                Duration = 96,
                Cancel = 78,
                IsFinisher = true,
                LungeStart = 2,
                LungeEnd = 48,
                LungeSpeed = 16,
                Advance = 1.5f,
                TurnEnd = 48,
                Hits =
                [
                    new() { Start = 10, End = 14, Power = 15, Push = 0.5f, Stun = 36, Flags = HitFlags.Finisher },
                    new() { Start = 20, End = 24, Power = 15, Push = 0.5f, Stun = 36, Flags = HitFlags.Finisher },
                    new() { Start = 30, End = 34, Power = 15, Push = 0.5f, Stun = 36, Flags = HitFlags.Finisher },
                    new() { Start = 40, End = 44, Power = 15, Push = 0.5f, Stun = 36, Flags = HitFlags.Finisher },
                    new() { Start = 60, End = 68, Reach = 0, Radius = 4.4f, Power = 55, Push = 12, Lift = 8, Stun = 58, Flags = HitFlags.Finisher | HitFlags.Around | HitFlags.Launch }
                ]
            },
            TwinStrike(MoveId.TwinAir1, "Twin Air Slash", true, 40, 25, 17),
            TwinStrike(MoveId.TwinAir2, "Twin Air Cross", true, 40, 25, 17),
            TwinStrike(MoveId.TwinAir3, "Twin Air Spin", true, 40, 25, 17),
            TwinStrike(MoveId.TwinAir4, "Twin Air Rend", true, 42, 27, 18),
            new()
            {
                Id = MoveId.MeteorFinish,
                Name = "Meteor Finish",
                Duration = 84,
                Cancel = 68,
                IsAerial = true,
                IsFinisher = true,
                Hop = 3.2f,
                LungeStart = 2,
                LungeEnd = 46,
                LungeSpeed = 18,
                Advance = 1.5f,
                TracksHeight = true,
                TurnEnd = 46,
                Hits =
                [
                    new() { Start = 10, End = 14, Radius = 1.9f, Power = 14, Lift = 3, Stun = 36, Flags = HitFlags.Finisher },
                    new() { Start = 20, End = 24, Radius = 1.9f, Power = 14, Lift = 3, Stun = 36, Flags = HitFlags.Finisher },
                    new() { Start = 30, End = 34, Radius = 1.9f, Power = 14, Lift = 4, Stun = 40, Flags = HitFlags.Finisher },
                    new() { Start = 48, End = 56, Reach = 0, Radius = 3.4f, Power = 50, Push = 7, Lift = -26, Stun = 62, Flags = HitFlags.Finisher | HitFlags.Slam | HitFlags.Around }
                ]
            }
        ];

    private MoveDefinition TwinStrike(MoveId id, string name, bool aerial, int duration, int cancel, float power)
        => new()
        {
            Id = id,
            Name = name,
            Duration = duration,
            Cancel = cancel,
            IsAerial = aerial,
            LungeStart = 1,
            LungeEnd = 10,
            LungeSpeed = 20,
            Advance = 3,
            TracksHeight = aerial,
            TurnEnd = 10,
            Hits =
            [
                new() { Start = 8, End = 12, Radius = 1.7f, Power = power, Push = 1.2f, Lift = aerial ? 2.2f : 0, Stun = 36 },
                new() { Start = 17, End = 22, Radius = 1.7f, Power = power, Push = 1.2f, Lift = aerial ? 3.6f : 0, Stun = 40 }
            ]
        };

    private IEnumerable<MoveDefinition> Tide()
        =>
        [
            new()
            {
                Id = MoveId.Shot1,
                Name = "Tide Shot",
                Duration = 28,
                Cancel = 16,
                IsMobile = true,
                TurnEnd = 28,
                Shots = [new(7, ProjectileKind.TideBolt)]
            },
            new()
            {
                Id = MoveId.Shot2,
                Name = "Tide Shot",
                Duration = 28,
                Cancel = 16,
                IsMobile = true,
                TurnEnd = 28,
                Shots = [new(7, ProjectileKind.TideBolt)]
            },
            new()
            {
                Id = MoveId.Shot3,
                Name = "Tide Volley",
                Duration = 32,
                Cancel = 19,
                IsMobile = true,
                TurnEnd = 32,
                Shots = [new(8, ProjectileKind.TideBolt, 3, 0.2f)]
            },
            new()
            {
                Id = MoveId.TideFinish,
                Name = "Torrent Finish",
                Duration = 58,
                Cancel = 44,
                IsMobile = true,
                IsFinisher = true,
                TurnEnd = 58,
                Shots = [new(17, ProjectileKind.TideBurst, 5, 0.24f)]
            }
        ];

    private IEnumerable<MoveDefinition> Reactions()
        =>
        [
            new()
            {
                Id = MoveId.Vault,
                Name = "Vault",
                Duration = 60,
                Cancel = 46,
                PassesBodies = true,
                SafeTicks = 60,
                LungeStart = 2,
                LungeEnd = 34,
                LungeSpeed = 28,
                Behind = 1.6f,
                RiseTick = 2,
                RiseSpeed = 8,
                TurnEnd = 36,
                Hits = [new() { Start = 27, End = 35, Reach = 1.2f, Radius = 2.1f, Power = 40, Push = 2, Stun = 170, Flags = HitFlags.Reaction }]
            },
            new()
            {
                Id = MoveId.Topple,
                Name = "Topple",
                Duration = 66,
                Cancel = 50,
                SafeTicks = 66,
                LungeStart = 2,
                LungeEnd = 14,
                LungeSpeed = 26,
                Reach = 0.9f,
                TurnEnd = 16,
                Hits = [new() { Start = 16, End = 24, Reach = 1.3f, Radius = 2.5f, Power = 44, Lift = 15, Stun = 60, Flags = HitFlags.Reaction | HitFlags.Launch }]
            },
            new()
            {
                Id = MoveId.Rebound,
                Name = "Rebound",
                Duration = 38,
                Cancel = 25,
                SafeTicks = 38,
                TurnEnd = 6,
                Hits = [new() { Start = 4, End = 15, Reach = 0, Radius = 3.4f, Power = 0, Flags = HitFlags.Reaction | HitFlags.Around }]
            },
            new()
            {
                Id = MoveId.Clash,
                Name = "Clash",
                Duration = 86,
                Cancel = 70,
                SafeTicks = 86,
                PassesBodies = true,
                LungeEnd = 11,
                LungeSpeed = 34,
                Reach = 1.3f,
                TurnEnd = 62,
                Hits =
                [
                    new() { Start = 11, End = 18, Reach = 1.3f, Radius = 2.2f, Power = 18, Stun = 70, Flags = HitFlags.Reaction },
                    new() { Start = 55, End = 63, Reach = 1.3f, Radius = 2.4f, Power = 54, Push = 12, Stun = 120, Flags = HitFlags.Reaction | HitFlags.Finisher }
                ]
            }
        ];
}
