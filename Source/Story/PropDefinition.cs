namespace Markwardt.LingeringSky;

/// <summary>What a kind of prop is to the hands and feet of a hero.</summary>
/// <param name="Reach">How near one has to come to use it.</param>
/// <param name="Radius">How wide it is to a blow, or zero for one that nothing strikes.</param>
/// <param name="Height">How tall it is to a blow.</param>
/// <param name="IsSolid">Whether nobody walks through it.</param>
/// <param name="Stages">Through how many stages blows take it until nothing is left of it.</param>
internal sealed record PropDefinition(float Reach, float Radius = 0, float Height = 0, bool IsSolid = false, int Stages = 1)
{
    /// <summary>What it is as a weapon, or bare hands for anything else.</summary>
    public WeaponId Tool { get; init; } = WeaponId.Bare;
}
