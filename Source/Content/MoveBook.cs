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
                Duration = 24,
                Cancel = 12,
                LungeEnd = 6,
                LungeSpeed = 16,
                Advance = 3,
                TurnEnd = 6,
                Hits = [new() { Start = 6, End = 10, Power = 10, Push = 2.5f }]
            },
            new()
            {
                Id = MoveId.Slash2,
                Name = "Backhand",
                Duration = 24,
                Cancel = 12,
                LungeEnd = 6,
                LungeSpeed = 16,
                Advance = 3,
                TurnEnd = 6,
                Hits = [new() { Start = 6, End = 10, Power = 10, Push = 2.5f }]
            },
            new()
            {
                Id = MoveId.Slash3,
                Name = "Thrust",
                Duration = 26,
                Cancel = 14,
                LungeEnd = 7,
                LungeSpeed = 18,
                Advance = 4,
                TurnEnd = 7,
                Hits = [new() { Start = 7, End = 11, Reach = 1.3f, Power = 12, Push = 3.5f, Stun = 30 }]
            },
            new()
            {
                Id = MoveId.BreakFinish,
                Name = "Break Finish",
                Duration = 46,
                Cancel = 34,
                IsFinisher = true,
                LungeEnd = 13,
                LungeSpeed = 16,
                Advance = 3,
                TurnEnd = 13,
                Hits = [new() { Start = 14, End = 19, Reach = 1.3f, Radius = 1.9f, Power = 30, Push = 12, Lift = 6, Stun = 50, Flags = HitFlags.Finisher | HitFlags.Launch }]
            },
            new()
            {
                Id = MoveId.NovaFinish,
                Name = "Nova Finish",
                Duration = 54,
                Cancel = 42,
                IsFinisher = true,
                TurnEnd = 4,
                Hits =
                [
                    new() { Start = 13, End = 18, Reach = 0, Radius = 3.6f, Power = 13, Push = 2, Lift = 3, Flags = HitFlags.Finisher | HitFlags.Around },
                    new() { Start = 26, End = 31, Reach = 0, Radius = 4.8f, Power = 22, Push = 11, Lift = 7, Stun = 50, Flags = HitFlags.Finisher | HitFlags.Around | HitFlags.Launch }
                ]
            },
            new()
            {
                Id = MoveId.Rush,
                Name = "Rush",
                Duration = 28,
                Cancel = 15,
                LungeEnd = 10,
                LungeSpeed = 36,
                Advance = 14,
                TurnEnd = 10,
                Hits = [new() { Start = 5, End = 13, Reach = 1.2f, Radius = 1.6f, Power = 11, Push = 4 }]
            },
            new()
            {
                Id = MoveId.Rising,
                Name = "Rising Sweep",
                Duration = 30,
                Cancel = 15,
                IsAerial = true,
                LungeStart = 2,
                LungeEnd = 11,
                LungeSpeed = 18,
                TracksHeight = true,
                RiseTick = 1,
                RiseSpeed = 12,
                TurnEnd = 11,
                Hits = [new() { Start = 7, End = 13, Radius = 1.9f, Power = 11, Push = 1, Lift = 4.5f, Stun = 34 }]
            },
            new()
            {
                Id = MoveId.Launch,
                Name = "Skyward Cut",
                Duration = 30,
                Cancel = 15,
                LungeEnd = 6,
                LungeSpeed = 14,
                TurnEnd = 6,
                Hits = [new() { Start = 6, End = 11, Power = 9, Push = 0.5f, Lift = 13.5f, Stun = 44, Flags = HitFlags.Launch }]
            },
            new()
            {
                Id = MoveId.Air1,
                Name = "Air Slash",
                Duration = 22,
                Cancel = 11,
                IsAerial = true,
                LungeEnd = 6,
                LungeSpeed = 18,
                TracksHeight = true,
                TurnEnd = 6,
                Hits = [new() { Start = 5, End = 9, Radius = 1.7f, Power = 9, Push = 1, Lift = 3.4f, Stun = 30 }]
            },
            new()
            {
                Id = MoveId.Air2,
                Name = "Air Backhand",
                Duration = 22,
                Cancel = 11,
                IsAerial = true,
                LungeEnd = 6,
                LungeSpeed = 18,
                TracksHeight = true,
                TurnEnd = 6,
                Hits = [new() { Start = 5, End = 9, Radius = 1.7f, Power = 9, Push = 1, Lift = 3.4f, Stun = 30 }]
            },
            new()
            {
                Id = MoveId.Air3,
                Name = "Air Spin",
                Duration = 24,
                Cancel = 13,
                IsAerial = true,
                LungeEnd = 7,
                LungeSpeed = 18,
                TracksHeight = true,
                TurnEnd = 7,
                Hits = [new() { Start = 6, End = 11, Radius = 1.8f, Power = 11, Push = 1.5f, Lift = 3.6f, Stun = 32 }]
            },
            new()
            {
                Id = MoveId.AirFinish,
                Name = "Skyfall Finish",
                Duration = 44,
                Cancel = 34,
                IsAerial = true,
                IsFinisher = true,
                LungeEnd = 21,
                LungeSpeed = 16,
                TracksHeight = true,
                TurnEnd = 21,
                Hits =
                [
                    new() { Start = 7, End = 10, Radius = 1.8f, Power = 7, Lift = 3.4f, Flags = HitFlags.Finisher },
                    new() { Start = 13, End = 16, Radius = 1.8f, Power = 7, Lift = 3.4f, Flags = HitFlags.Finisher },
                    new() { Start = 22, End = 27, Radius = 2.1f, Power = 24, Push = 5, Lift = -24, Stun = 54, Flags = HitFlags.Finisher | HitFlags.Slam }
                ]
            },
            new()
            {
                Id = MoveId.AirDash,
                Name = "Air Spiral",
                Duration = 26,
                Cancel = 14,
                IsAerial = true,
                LungeEnd = 10,
                LungeSpeed = 34,
                Advance = 12,
                TracksHeight = true,
                TurnEnd = 10,
                Hits = [new() { Start = 4, End = 12, Radius = 1.7f, Power = 10, Push = 1, Lift = 3.4f, Stun = 30 }]
            },
            new()
            {
                Id = MoveId.AirSweep,
                Name = "Horizon Sweep",
                Duration = 28,
                Cancel = 16,
                IsAerial = true,
                TurnEnd = 4,
                Hits = [new() { Start = 7, End = 12, Reach = 0, Radius = 3.1f, Power = 12, Push = 5, Lift = 3, Stun = 34, Flags = HitFlags.Around }]
            },
            new()
            {
                Id = MoveId.Counter,
                Name = "Counter",
                Duration = 34,
                Cancel = 22,
                SafeTicks = 14,
                TurnEnd = 4,
                Hits = [new() { Start = 5, End = 11, Reach = 0, Radius = 3.3f, Power = 20, Push = 9, Lift = 5, Stun = 44, Flags = HitFlags.Around | HitFlags.Finisher | HitFlags.Launch }]
            },
            new()
            {
                Id = MoveId.Retaliate,
                Name = "Retaliate",
                Duration = 30,
                Cancel = 18,
                IsAerial = true,
                SafeTicks = 12,
                LungeEnd = 8,
                LungeSpeed = 28,
                TracksHeight = true,
                TurnEnd = 8,
                Hits = [new() { Start = 6, End = 12, Radius = 2.1f, Power = 14, Push = 6, Lift = 3, Stun = 34 }]
            }
        ];

    private IEnumerable<MoveDefinition> Twin()
        =>
        [
            TwinStrike(MoveId.Twin1, "Twin Slash", false, 20, 9, 7),
            TwinStrike(MoveId.Twin2, "Twin Cross", false, 20, 9, 7),
            TwinStrike(MoveId.Twin3, "Twin Spin", false, 20, 9, 7),
            TwinStrike(MoveId.Twin4, "Twin Rend", false, 22, 10, 8),
            TwinStrike(MoveId.Twin5, "Twin Fang", false, 22, 10, 8),
            new()
            {
                Id = MoveId.BlazeFinish,
                Name = "Blaze Finish",
                Duration = 58,
                Cancel = 46,
                IsFinisher = true,
                LungeEnd = 28,
                LungeSpeed = 16,
                Advance = 2,
                TurnEnd = 28,
                Hits =
                [
                    new() { Start = 8, End = 11, Power = 8, Push = 0.5f, Flags = HitFlags.Finisher },
                    new() { Start = 13, End = 16, Power = 8, Push = 0.5f, Flags = HitFlags.Finisher },
                    new() { Start = 18, End = 21, Power = 8, Push = 0.5f, Flags = HitFlags.Finisher },
                    new() { Start = 23, End = 26, Power = 8, Push = 0.5f, Flags = HitFlags.Finisher },
                    new() { Start = 36, End = 42, Reach = 0, Radius = 4.4f, Power = 30, Push = 12, Lift = 8, Stun = 54, Flags = HitFlags.Finisher | HitFlags.Around | HitFlags.Launch }
                ]
            },
            TwinStrike(MoveId.TwinAir1, "Twin Air Slash", true, 20, 9, 7),
            TwinStrike(MoveId.TwinAir2, "Twin Air Cross", true, 20, 9, 7),
            TwinStrike(MoveId.TwinAir3, "Twin Air Spin", true, 20, 9, 7),
            TwinStrike(MoveId.TwinAir4, "Twin Air Rend", true, 22, 10, 8),
            new()
            {
                Id = MoveId.MeteorFinish,
                Name = "Meteor Finish",
                Duration = 50,
                Cancel = 40,
                IsAerial = true,
                IsFinisher = true,
                LungeEnd = 24,
                LungeSpeed = 18,
                TracksHeight = true,
                TurnEnd = 24,
                Hits =
                [
                    new() { Start = 6, End = 9, Radius = 1.9f, Power = 7, Lift = 3.4f, Flags = HitFlags.Finisher },
                    new() { Start = 11, End = 14, Radius = 1.9f, Power = 7, Lift = 3.4f, Flags = HitFlags.Finisher },
                    new() { Start = 16, End = 19, Radius = 1.9f, Power = 7, Lift = 3.4f, Flags = HitFlags.Finisher },
                    new() { Start = 26, End = 32, Reach = 0, Radius = 3.4f, Power = 28, Push = 7, Lift = -26, Stun = 56, Flags = HitFlags.Finisher | HitFlags.Slam | HitFlags.Around }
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
            LungeEnd = 5,
            LungeSpeed = 20,
            Advance = aerial ? 0 : 3,
            TracksHeight = aerial,
            TurnEnd = 5,
            Hits =
            [
                new() { Start = 4, End = 7, Radius = 1.7f, Power = power, Push = 1.2f, Lift = aerial ? 3.4f : 0, Stun = 28 },
                new() { Start = 8, End = 11, Radius = 1.7f, Power = power, Push = 1.2f, Lift = aerial ? 3.4f : 0, Stun = 28 }
            ]
        };

    private IEnumerable<MoveDefinition> Tide()
        =>
        [
            new()
            {
                Id = MoveId.Shot1,
                Name = "Tide Shot",
                Duration = 18,
                Cancel = 9,
                IsMobile = true,
                TurnEnd = 18,
                Shots = [new(4, ProjectileKind.TideBolt)]
            },
            new()
            {
                Id = MoveId.Shot2,
                Name = "Tide Shot",
                Duration = 18,
                Cancel = 9,
                IsMobile = true,
                TurnEnd = 18,
                Shots = [new(4, ProjectileKind.TideBolt)]
            },
            new()
            {
                Id = MoveId.Shot3,
                Name = "Tide Volley",
                Duration = 20,
                Cancel = 11,
                IsMobile = true,
                TurnEnd = 20,
                Shots = [new(4, ProjectileKind.TideBolt, 3, 0.2f)]
            },
            new()
            {
                Id = MoveId.TideFinish,
                Name = "Torrent Finish",
                Duration = 40,
                Cancel = 30,
                IsMobile = true,
                IsFinisher = true,
                TurnEnd = 40,
                Shots = [new(10, ProjectileKind.TideBurst, 5, 0.24f)]
            }
        ];

    private IEnumerable<MoveDefinition> Reactions()
        =>
        [
            new()
            {
                Id = MoveId.Vault,
                Name = "Vault",
                Duration = 46,
                Cancel = 36,
                PassesBodies = true,
                SafeTicks = 46,
                LungeEnd = 16,
                LungeSpeed = 30,
                Behind = 1.6f,
                RiseTick = 0,
                RiseSpeed = 7,
                TurnEnd = 30,
                Hits = [new() { Start = 20, End = 27, Reach = 1.2f, Radius = 2.1f, Power = 26, Push = 2, Stun = 170, Flags = HitFlags.Reaction }]
            },
            new()
            {
                Id = MoveId.Topple,
                Name = "Topple",
                Duration = 50,
                Cancel = 38,
                SafeTicks = 50,
                LungeEnd = 9,
                LungeSpeed = 26,
                Reach = 0.9f,
                TurnEnd = 12,
                Hits = [new() { Start = 12, End = 18, Reach = 1.3f, Radius = 2.5f, Power = 30, Lift = 15, Stun = 60, Flags = HitFlags.Reaction | HitFlags.Launch }]
            },
            new()
            {
                Id = MoveId.Rebound,
                Name = "Rebound",
                Duration = 26,
                Cancel = 16,
                SafeTicks = 26,
                TurnEnd = 4,
                Hits = [new() { Start = 2, End = 10, Reach = 0, Radius = 3.4f, Power = 0, Flags = HitFlags.Reaction | HitFlags.Around }]
            },
            new()
            {
                Id = MoveId.Clash,
                Name = "Clash",
                Duration = 60,
                Cancel = 50,
                SafeTicks = 60,
                PassesBodies = true,
                LungeEnd = 8,
                LungeSpeed = 34,
                Reach = 1.3f,
                TurnEnd = 46,
                Hits =
                [
                    new() { Start = 8, End = 13, Reach = 1.3f, Radius = 2.2f, Power = 12, Stun = 60, Flags = HitFlags.Reaction },
                    new() { Start = 40, End = 46, Reach = 1.3f, Radius = 2.4f, Power = 34, Push = 12, Stun = 110, Flags = HitFlags.Reaction | HitFlags.Finisher }
                ]
            }
        ];
}
