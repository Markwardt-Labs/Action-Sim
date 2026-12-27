namespace Markwardt.LingeringSky;

/// <summary>Follows the light of the story: it changes over a few seconds, or at once when the party has come to another place.</summary>
/// <param name="book">Knows the light of every moment.</param>
internal sealed class DayTrack(DayBook book)
{
    private readonly float pace = 0.9f;
    private readonly float snap = 5;
    private readonly SkyBreak breaking = new();
    private DayLight calm = new();
    private int? scene;

    /// <summary>The light as it is.</summary>
    public DayLight Light { get; private set; } = new();

    /// <summary>Follows the story for a moment.</summary>
    /// <param name="state">How far the story is.</param>
    /// <param name="tick">The tick that is shown, with its fraction.</param>
    /// <param name="step">The seconds since the last time.</param>
    /// <returns>The light as it is now.</returns>
    public DayLight Follow(StoryState state, float tick, float step)
    {
        DayLight wanted = book.Of(state);
        calm = scene == state.SceneStart ? calm.Toward(wanted, 1 - MathF.Exp(-step * pace), 1 - MathF.Exp(-step * snap)) : wanted.Toward(wanted, 1);
        scene = state.SceneStart;

        if (breaking.Age(state, tick) is { } age)
        {
            // While the camera is on the sky, it opens to the tick instead of by and by.
            calm = calm with { Break = breaking.Open(age) };
            Light = Shaken(calm, age);
        }
        else
        {
            Light = calm;
        }

        return Light;
    }

    // What lasts only for the moment is laid over the light, which goes on beneath it. Lamps flicker as long as the ground shakes.
    private DayLight Shaken(DayLight light, float age)
    {
        float flash = breaking.Flash(age);
        float quake = breaking.Quake(age);
        float flicker = Math.Clamp(quake * 1.6f, 0, 1) * (0.5f + (0.5f * MathF.Sin(age * 47) * MathF.Sin(age * 29)));
        return light with
        {
            Strain = breaking.Strain(age),
            Wave = age >= 0 ? age : breaking.Struck(age) ?? -1,
            Flash = flash,
            Tremor = quake,
            Lamps = light.Lamps * (1 - (0.75f * flicker)),
            Light = light.Light.Lerp(new Color(0.95f, 0.9f, 1), flash),
            Energy = light.Energy + (0.55f * flash)
        };
    }
}
