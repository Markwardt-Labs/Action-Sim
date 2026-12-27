namespace Markwardt.LingeringSky;

/// <summary>Every zone.</summary>
internal sealed class ZoneBook
{
    /// <summary>All zones.</summary>
    public IReadOnlyList<ZoneDefinition> All { get; } =
    [
        new()
        {
            Kind = ZoneKind.FlareRing,
            Duration = 42,
            FollowsOwner = true,
            FirstHit = 4,
            Interval = 9,
            Count = 4,
            Hit = new() { Start = 0, End = 0, Reach = 0, Radius = 3.1f, Power = 8, Push = 2.5f, Stun = 24, Flags = HitFlags.Magic | HitFlags.Around }
        },
        new()
        {
            Kind = ZoneKind.VoltStorm,
            Duration = 44,
            FirstHit = 10,
            Interval = 9,
            Count = 3,
            IsColumn = true,
            Hit = new() { Start = 0, End = 0, Reach = 0, Radius = 3.4f, Power = 15, Push = 1.5f, Lift = 6, Stun = 30, Flags = HitFlags.Magic | HitFlags.Launch | HitFlags.Around }
        },
        new() { Kind = ZoneKind.MendBloom, Duration = 40, FollowsOwner = true, Range = 8, Heal = 0.6f },
        new()
        {
            Kind = ZoneKind.PullVortex,
            Duration = 170,
            FirstHit = 20,
            Interval = 18,
            Count = 8,
            PullSpeed = 9,
            Range = 9,
            Hit = new() { Start = 0, End = 0, Reach = 0, Radius = 2.8f, Power = 5, Stun = 20, Flags = HitFlags.Magic | HitFlags.Pull | HitFlags.Around }
        },
        new() { Kind = ZoneKind.MirrorDome, Duration = 44, FollowsOwner = true },
        new()
        {
            Kind = ZoneKind.MirrorBurst,
            Duration = 22,
            FirstHit = 1,
            Hit = new() { Start = 0, End = 0, Reach = 0, Radius = 4.4f, Power = 26, Push = 9, Lift = 5, Stun = 44, Flags = HitFlags.Magic | HitFlags.Launch | HitFlags.Finisher | HitFlags.Around }
        },
        new()
        {
            Kind = ZoneKind.Shockwave,
            Duration = 42,
            WaveSpeed = 12,
            Hit = new() { Start = 0, End = 0, Reach = 0, Radius = 0.7f, Power = 16, Push = 8, Lift = 8, Stun = 24, Flags = HitFlags.Tumble }
        },
        new()
        {
            Kind = ZoneKind.SurgeBurst,
            Duration = 24,
            FirstHit = 1,
            Hit = new() { Start = 0, End = 0, Reach = 0, Radius = 5, Power = 18, Push = 10, Lift = 6, Stun = 44, Flags = HitFlags.Magic | HitFlags.Launch | HitFlags.Around }
        },
        new()
        {
            Kind = ZoneKind.RevengeBurst,
            Duration = 24,
            FirstHit = 5,
            Hit = new() { Start = 0, End = 0, Reach = 0, Radius = 4.6f, Power = 14, Push = 12, Lift = 7, Stun = 24, Flags = HitFlags.Tumble | HitFlags.Unblockable | HitFlags.Around }
        },
        new()
        {
            Kind = ZoneKind.Crash,
            Duration = 24,
            FirstHit = 1,
            Hit = new() { Start = 0, End = 0, Reach = 0, Radius = 5.5f, Power = 32, Push = 8, Lift = 8, Stun = 50, Flags = HitFlags.Magic | HitFlags.Launch | HitFlags.Around }
        },
        new()
        {
            Kind = ZoneKind.TollWave,
            Duration = 60,
            WaveSpeed = 7.5f,
            Hit = new() { Start = 0, End = 0, Reach = 0, Radius = 0.35f, Power = 6, Push = 5, Lift = 5, Stun = 20, Flags = HitFlags.Tumble }
        },
        new()
        {
            Kind = ZoneKind.ShineWave,
            Duration = 54,
            WaveSpeed = 9,
            Hit = new() { Start = 0, End = 0, Reach = 0, Radius = 0.35f, Power = 8, Push = 6, Lift = 6, Stun = 20, Flags = HitFlags.Tumble }
        },
        new()
        {
            Kind = ZoneKind.WingBurst,
            Duration = 24,
            FirstHit = 5,
            Hit = new() { Start = 0, End = 0, Reach = 0, Radius = 4.2f, Power = 5, Push = 11, Lift = 6, Stun = 22, Flags = HitFlags.Tumble | HitFlags.Unblockable | HitFlags.Around }
        }
    ];

    /// <summary>Gets a zone.</summary>
    /// <param name="kind">Which zone, which may be a number off the network.</param>
    /// <returns>The zone, or the first one when there is none.</returns>
    public ZoneDefinition this[ZoneKind kind] => (int)kind >= 0 && (int)kind < All.Count ? All[(int)kind] : All[0];
}
