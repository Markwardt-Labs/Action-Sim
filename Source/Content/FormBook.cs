namespace Markwardt.LingeringSky;

/// <summary>Every form.</summary>
internal sealed class FormBook
{
    /// <summary>All forms.</summary>
    public IReadOnlyList<FormDefinition> All { get; } =
    [
        new()
        {
            Id = FormId.Base,
            Name = "Warden",
            GroundChain = [MoveId.Slash1, MoveId.Slash2, MoveId.Slash3],
            AirChain = [MoveId.Air1, MoveId.Air2, MoveId.Air3],
            GroundFinisher = MoveId.BreakFinish,
            CrowdFinisher = MoveId.NovaFinish,
            AirFinisher = MoveId.AirFinish,
            FarOpener = MoveId.Rush,
            AirFarOpener = MoveId.AirDash,
            RisingOpener = MoveId.Rising,
            GroundBranch = MoveId.Launch,
            AirBranch = MoveId.AirSweep
        },
        new()
        {
            Id = FormId.Ember,
            Name = "Ember",
            Cost = 300,
            Duration = 1500,
            GroundChain = [MoveId.Twin1, MoveId.Twin2, MoveId.Twin3, MoveId.Twin4, MoveId.Twin5],
            AirChain = [MoveId.TwinAir1, MoveId.TwinAir2, MoveId.TwinAir3, MoveId.TwinAir4],
            GroundFinisher = MoveId.BlazeFinish,
            CrowdFinisher = MoveId.BlazeFinish,
            AirFinisher = MoveId.MeteorFinish,
            FarOpener = MoveId.Rush,
            AirFarOpener = MoveId.AirDash,
            RisingOpener = MoveId.Rising,
            GroundBranch = MoveId.Launch,
            AirBranch = MoveId.AirSweep,
            SpeedScale = 1.2f,
            JumpScale = 1.22f,
            PowerScale = 1.25f,
            HarmScale = 0.8f,
            CanCast = false
        },
        new()
        {
            Id = FormId.Tide,
            Name = "Tide",
            Cost = 300,
            Duration = 1500,
            GroundChain = [MoveId.Shot1, MoveId.Shot2, MoveId.Shot3],
            AirChain = [MoveId.Shot1, MoveId.Shot2, MoveId.Shot3],
            GroundFinisher = MoveId.TideFinish,
            CrowdFinisher = MoveId.TideFinish,
            AirFinisher = MoveId.TideFinish,
            SameChainEverywhere = true,
            SpeedScale = 1.3f,
            MagicScale = 1.5f,
            CostScale = 0.6f,
            HarmScale = 0.9f
        }
    ];

    /// <summary>Gets a form.</summary>
    /// <param name="id">Which form, which may be a number off the network.</param>
    /// <returns>The form, or the usual one when there is none.</returns>
    public FormDefinition this[FormId id] => (int)id >= 0 && (int)id < All.Count ? All[(int)id] : All[0];
}
