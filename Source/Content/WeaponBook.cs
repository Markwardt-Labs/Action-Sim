namespace Markwardt.LingeringSky;

/// <summary>Every weapon.</summary>
internal sealed class WeaponBook
{
    /// <summary>Writes the weapons.</summary>
    public WeaponBook()
        => All =
        [
            new() { Id = WeaponId.Blade, Name = "Blade", Text = "The blade of battle mode. Three cuts and a finisher, on the ground and in the air." },
            new()
            {
                Id = WeaponId.Bare,
                Name = "Bare Hands",
                GuardStrength = 80,
                Style = Style("Bare Hands", [], MoveId.None, MoveId.None, [])
            },
            new()
            {
                Id = WeaponId.Knife,
                Name = "Reed Knife",
                Class = WeaponClass.Duelist,
                Text = "Dive in and cut one foe down before it can answer: five quick cuts, a short reach, a light side step.",
                BattleScale = 1.35f,
                Style = Style("Reed Knife", [MoveId.Knife1, MoveId.Knife2, MoveId.KnifeStab, MoveId.KnifeCross], MoveId.Knife3, MoveId.None, [MoveId.KnifeAir]),
                GuardStrength = 85,
                StepTicks = 20,
                StepSpeed = 16,
                StepSafeTicks = 14
            },
            new()
            {
                Id = WeaponId.Pole,
                Name = "Punt Pole",
                Class = WeaponClass.Vanguard,
                Text = "Long thrusts, strongest at the tip, and sweeps that drive off whatever stands before you. Safe, but its blows are light.",
                BattleScale = 1.7f,
                Style = Style("Punt Pole", [MoveId.Pole1, MoveId.Pole2], MoveId.PoleFan, MoveId.PoleLunge, [MoveId.PoleAir]),
                StepTicks = 24,
                StepSpeed = 13.5f
            },
            new()
            {
                Id = WeaponId.Mallet,
                Name = "Boat Mallet",
                Class = WeaponClass.Breaker,
                Text = "One great blow at the right moment. Hold the swing back to let it build, and small blows will not stop it.",
                BattleScale = 1.3f,
                Style = Style("Boat Mallet", [MoveId.Mallet1], MoveId.Mallet2, MoveId.None, [MoveId.MalletAir]) with { SpeedScale = 0.94f },
                GuardStrength = 130,
                StepTicks = 27,
                StepSpeed = 12,
                ChargeFrom = MoveId.Mallet1,
                ChargeStart = 14,
                ChargeTicks = 48,
                ChargeHalf = MoveId.MalletHalf,
                ChargeFull = MoveId.MalletSmash
            }
        ];

    /// <summary>All weapons in the order of their numbers.</summary>
    public IReadOnlyList<WeaponDefinition> All { get; }

    /// <summary>Gets a weapon.</summary>
    /// <param name="id">Which weapon, which may be a number off the network.</param>
    /// <returns>The weapon, or bare hands when there is no such weapon.</returns>
    public WeaponDefinition this[WeaponId id] => (int)id >= 0 && (int)id < All.Count ? All[(int)id] : All[(int)WeaponId.Bare];

    private FormDefinition Style(string name, IReadOnlyList<MoveId> ground, MoveId finisher, MoveId far, IReadOnlyList<MoveId> air)
        => new()
        {
            Id = FormId.Base,
            Name = name,
            GroundChain = ground,
            AirChain = air,
            GroundFinisher = finisher,
            CrowdFinisher = finisher,
            AirFinisher = MoveId.None,
            FarOpener = far
        };
}
