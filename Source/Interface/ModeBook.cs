namespace Markwardt.LingeringSky;

/// <summary>Every way to play the game, in the order the title screen offers them.</summary>
internal sealed class ModeBook
{
    /// <summary>All ways to play.</summary>
    public IReadOnlyList<ModeDefinition> All { get; } =
    [
        new(GameMode.Story, "Story Mode", "A town on the water, and what its sky keeps hidden", IconId.Journey, MusicTrack.Evening, AmbienceKind.Evening, [("Journeys", MenuTab.Story), ("Join a Friend", MenuTab.Company)]),
        new(GameMode.Battle, "Battle Mode", "Courts above the clouds, and whoever dares to enter", IconId.Blades, MusicTrack.Muster, AmbienceKind.Heights, [("Host a Match", MenuTab.Host), ("Join a Match", MenuTab.Join)])
    ];

    /// <summary>Gets a way to play.</summary>
    /// <param name="mode">Which.</param>
    /// <returns>What there is to it.</returns>
    public ModeDefinition this[GameMode mode] => All.First(definition => definition.Mode == mode);

    /// <summary>Gets the way to play that is offered some places beside another one, going round at the ends.</summary>
    /// <param name="mode">The one to start from.</param>
    /// <param name="step">How many places on, or back when less than zero.</param>
    /// <returns>The other one.</returns>
    public GameMode Beside(GameMode mode, int step)
        => All[Mathf.PosMod(All.TakeWhile(definition => definition.Mode != mode).Count() + step, All.Count)].Mode;
}
