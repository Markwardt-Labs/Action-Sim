namespace Markwardt.ActionSim;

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
                Style = Style("Bare Hands", [], MoveId.None, MoveId.None, [])
            },
            new()
            {
                Id = WeaponId.Knife,
                Name = "Reed Knife",
                Class = WeaponClass.Duelist,
                Text = "Three quick cuts, one after another. Short, light and easy to break off.",
                BattleScale = 1.55f,
                Style = Style("Reed Knife", [MoveId.Knife1, MoveId.Knife2], MoveId.Knife3, MoveId.None, [MoveId.KnifeAir]),
                GuardTicks = 26,
                GuardEnd = 18,
                StepTicks = 20,
                StepSpeed = 14.5f,
                StepSafeTicks = 14
            },
            new()
            {
                Id = WeaponId.Pole,
                Name = "Punt Pole",
                Class = WeaponClass.Vanguard,
                Text = "Reaches far, and lunges further. Strongest at the tip.",
                BattleScale = 1.36f,
                Style = Style("Punt Pole", [MoveId.Pole1, MoveId.Pole2], MoveId.PoleLunge, MoveId.PoleLunge, [MoveId.PoleAir]),
                StepTicks = 24,
                StepSpeed = 12.5f
            },
            new()
            {
                Id = WeaponId.Mallet,
                Name = "Boat Mallet",
                Class = WeaponClass.Breaker,
                Text = "Slow and heavy. Hold the swing back to let it build, and small blows will not stop it.",
                BattleScale = 1.1f,
                Style = Style("Boat Mallet", [MoveId.Mallet1], MoveId.Mallet2, MoveId.None, [MoveId.MalletAir]) with { SpeedScale = 0.94f },
                GuardTicks = 36,
                GuardEnd = 28,
                StepTicks = 27,
                StepSpeed = 11,
                ChargeFrom = MoveId.Mallet1,
                ChargeStart = 9,
                ChargeTicks = 46,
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
