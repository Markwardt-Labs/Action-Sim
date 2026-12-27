namespace Markwardt.LingeringSky;

/// <summary>Knows what light an hour has and what the story does to it.</summary>
internal sealed class DayBook
{
    private readonly (float Hour, DayLight Light)[] hours =
    [
        (0, Night),
        (5, Night),
        (6.6f, new DayLight { Top = new(0.44f, 0.55f, 0.74f), Middle = new(0.74f, 0.75f, 0.81f), Low = new(0.97f, 0.82f, 0.74f), Mist = new(0.84f, 0.8f, 0.83f), Glow = new(1, 0.82f, 0.66f), CloudLight = new(1, 0.87f, 0.78f), CloudShade = new(0.64f, 0.65f, 0.78f), Light = new(1, 0.88f, 0.78f), Energy = 0.96f, LightWay = new(0.78f, 0.5f, 0.42f), SunWay = new(0.9f, 0.12f, 0.3f), Sun = 1, Moon = 0.1f, Clouds = 0.45f, Reach = 112, Depth = 12, Banks = 1, Lamps = 0.3f, Deep = new(0.24f, 0.36f, 0.44f), Shallow = new(0.5f, 0.6f, 0.56f), Wind = 0.6f }),
        (9, new DayLight { Top = new(0.38f, 0.58f, 0.8f), Middle = new(0.66f, 0.8f, 0.87f), Low = new(0.94f, 0.91f, 0.83f), Mist = new(0.84f, 0.87f, 0.88f), Glow = new(1, 0.93f, 0.78f), CloudLight = new(1, 0.97f, 0.9f), CloudShade = new(0.68f, 0.74f, 0.85f), Light = new(1, 0.95f, 0.86f), Energy = 1.1f, LightWay = new(0.62f, 0.68f, 0.46f), SunWay = new(0.72f, 0.42f, 0.4f), Sun = 1, Clouds = 0.5f, Reach = 200, Depth = 16, Banks = 0.7f, Deep = new(0.19f, 0.35f, 0.43f), Shallow = new(0.44f, 0.6f, 0.55f), Wind = 0.8f }),
        (12, new DayLight { Top = new(0.28f, 0.53f, 0.79f), Middle = new(0.56f, 0.77f, 0.87f), Low = new(0.92f, 0.93f, 0.84f), Mist = new(0.79f, 0.87f, 0.89f), Glow = new(1, 0.95f, 0.8f), CloudLight = new(1, 0.99f, 0.94f), CloudShade = new(0.68f, 0.77f, 0.88f), Light = new(1, 0.98f, 0.91f), Energy = 1.17f, LightWay = new(0.34f, 0.84f, 0.42f), SunWay = new(0.22f, 0.78f, 0.55f), Sun = 1, Clouds = 0.55f, Reach = 290, Depth = 20, Banks = 0.45f, Deep = new(0.15f, 0.35f, 0.46f), Shallow = new(0.42f, 0.62f, 0.56f) }),
        (15.5f, new DayLight { Top = new(0.35f, 0.54f, 0.75f), Middle = new(0.74f, 0.79f, 0.77f), Low = new(0.99f, 0.87f, 0.62f), Mist = new(0.9f, 0.85f, 0.74f), Glow = new(1, 0.85f, 0.52f), CloudLight = new(1, 0.94f, 0.76f), CloudShade = new(0.71f, 0.7f, 0.76f), Light = new(1, 0.91f, 0.7f), Energy = 1.17f, LightWay = new(-0.52f, 0.66f, 0.5f), SunWay = new(-0.7f, 0.36f, 0.42f), Sun = 1, Clouds = 0.6f, Reach = 250, Depth = 20, Banks = 0.45f, Deep = new(0.19f, 0.34f, 0.41f), Shallow = new(0.5f, 0.6f, 0.47f) }),
        (17.4f, new DayLight { Top = new(0.35f, 0.42f, 0.67f), Middle = new(0.84f, 0.67f, 0.65f), Low = new(1, 0.76f, 0.46f), Mist = new(0.92f, 0.75f, 0.65f), Glow = new(1, 0.7f, 0.38f), CloudLight = new(1, 0.79f, 0.55f), CloudShade = new(0.62f, 0.5f, 0.66f), Light = new(1, 0.79f, 0.54f), Energy = 1.1f, LightWay = new(-0.7f, 0.48f, 0.46f), SunWay = new(-0.86f, 0.17f, 0.22f), Sun = 1, Moon = 0.25f, Clouds = 0.62f, Reach = 190, Depth = 18, Banks = 0.6f, Lamps = 0.55f, Deep = new(0.24f, 0.28f, 0.4f), Shallow = new(0.56f, 0.5f, 0.45f) }),
        (18.8f, new DayLight { Top = new(0.21f, 0.23f, 0.48f), Middle = new(0.56f, 0.4f, 0.62f), Low = new(0.95f, 0.58f, 0.5f), Mist = new(0.66f, 0.51f, 0.64f), Glow = new(1, 0.58f, 0.42f), CloudLight = new(0.97f, 0.58f, 0.55f), CloudShade = new(0.38f, 0.32f, 0.54f), Light = new(0.84f, 0.67f, 0.79f), Energy = 0.86f, LightWay = new(-0.6f, 0.6f, 0.5f), SunWay = new(-0.92f, 0.03f, 0.2f), Sun = 0.9f, Moon = 0.7f, Stars = 0.4f, Clouds = 0.55f, Reach = 165, Depth = 16, Banks = 0.7f, Lamps = 1, Deep = new(0.17f, 0.17f, 0.32f), Shallow = new(0.4f, 0.34f, 0.42f), Wind = 0.8f }),
        (20.4f, Night),
        (24, Night)
    ];

    private static DayLight Night => new() { Top = new(0.07f, 0.1f, 0.28f), Middle = new(0.15f, 0.2f, 0.42f), Low = new(0.3f, 0.34f, 0.56f), Mist = new(0.25f, 0.29f, 0.48f), Glow = new(0.4f, 0.42f, 0.6f), CloudLight = new(0.42f, 0.47f, 0.7f), CloudShade = new(0.12f, 0.15f, 0.33f), Light = new(0.56f, 0.66f, 1), Energy = 0.74f, LightWay = new(-0.42f, 0.72f, 0.5f), SunWay = new(-0.9f, -0.3f, 0.2f), Moon = 1, Stars = 1, Clouds = 0.42f, Reach = 180, Depth = 15, Banks = 0.55f, Lamps = 1, Deep = new(0.08f, 0.12f, 0.28f), Shallow = new(0.2f, 0.27f, 0.42f), Wind = 0.6f };

    /// <summary>Gets the light of a moment of the story.</summary>
    /// <param name="state">How far the story is.</param>
    /// <returns>The light.</returns>
    public DayLight Of(StoryState state)
    {
        DayLight light = At(state.Hour);
        light = state.Mood switch
        {
            // The fair lights its lanterns before it is dark, and its evening is warmer than others.
            TownMood.Fair => light with { Lamps = MathF.Max(light.Lamps, 0.85f), Mist = light.Mist.Lerp(new Color(0.96f, 0.72f, 0.6f), 0.3f), Clouds = 0.42f },
            TownMood.Broken => light with
            {
                Top = new(0.15f, 0.13f, 0.36f),
                Middle = new(0.4f, 0.28f, 0.56f),
                Low = new(0.78f, 0.48f, 0.58f),
                Mist = new(0.5f, 0.38f, 0.58f),
                Glow = new(0.88f, 0.5f, 0.55f),
                CloudLight = new(0.76f, 0.5f, 0.68f),
                CloudShade = new(0.24f, 0.2f, 0.42f),
                Light = new(0.82f, 0.7f, 0.98f),
                Energy = 0.86f,
                Reach = 175,
                Pour = 1,
                Lamps = 1,
                Wind = 2,
                Clouds = 0.5f,
                Deep = new(0.13f, 0.12f, 0.29f),
                Shallow = new(0.34f, 0.28f, 0.42f),
                Moon = 0.35f
            },
            TownMood.Hollow => light with
            {
                Top = new(0.5f, 0.5f, 0.64f),
                Middle = new(0.68f, 0.67f, 0.75f),
                Low = new(0.82f, 0.82f, 0.8f),
                Mist = new(0.73f, 0.72f, 0.78f),
                Glow = new(0.86f, 0.85f, 0.84f),
                CloudLight = new(0.86f, 0.86f, 0.86f),
                CloudShade = new(0.6f, 0.59f, 0.69f),
                Light = new(0.88f, 0.86f, 0.98f),
                Energy = 0.98f,
                LightWay = new Vector3(-0.35f, 0.75f, 0.52f),
                SunWay = new Vector3(-0.5f, 0.45f, 0.5f),
                Sun = 0.35f,
                Moon = 0.3f,
                Stars = 0.35f,
                Clouds = 0.35f,
                Reach = 150,
                Depth = 17,
                Banks = 0.9f,
                Lamps = 0.4f,
                Drain = 0.66f,
                Hollow = 1,
                Wind = 0.45f,
                Pour = 0.25f,
                Deep = new(0.3f, 0.34f, 0.42f),
                Shallow = new(0.55f, 0.58f, 0.58f)
            },
            TownMood.Void => light with
            {
                Top = new(0.03f, 0.02f, 0.08f),
                Middle = new(0.05f, 0.03f, 0.11f),
                Low = new(0.08f, 0.05f, 0.16f),
                Mist = new(0.09f, 0.055f, 0.17f),
                Glow = new(0.12f, 0.07f, 0.22f),
                CloudLight = new(0.4f, 0.28f, 0.6f),
                CloudShade = new(0.05f, 0.03f, 0.1f),
                Light = new(0.72f, 0.68f, 1),
                Energy = 0.72f,
                LightWay = new Vector3(-0.4f, 0.7f, 0.45f),
                Sun = 0,
                Moon = 0,
                Stars = 1,
                Clouds = 0,
                Reach = 260,
                Depth = 200,
                Banks = 0.8f,
                Lamps = 1,
                Void = 1,
                Wind = 0.6f
            },
            _ => light
        };
        Signs signs = state.Signs;
        light = light with
        {
            Cracks = signs.HasFlag(Signs.Cracks) || signs.HasFlag(Signs.Break) ? 1 : 0,
            Break = signs.HasFlag(Signs.Break) && state.Mood != TownMood.Void ? 1 : 0,
            Folding = signs.HasFlag(Signs.Folding) && state.Scene == SceneId.Town ? 1 : 0,
            Lateness = signs.HasFlag(Signs.LateReflections) ? 1 : 0,
            Rings = signs.HasFlag(Signs.Rings) ? 1 : 0,
            Shimmer = signs.HasFlag(Signs.BoxPlays) ? 1 : 0
        };
        return Placed(light, state.Scene);
    }

    // The three parts of town that have gone wrong each have an air of their own.
    private DayLight Placed(DayLight light, SceneId scene)
        => scene switch
        {
            SceneId.FoldedPlanks => light with { Reach = 78, Depth = 60, Mist = light.Mist.Lerp(new Color(0.74f, 0.7f, 0.8f), 0.6f), Low = light.Low.Lerp(new Color(0.8f, 0.76f, 0.84f), 0.6f), Banks = 1, Break = 0, Lamps = 0.9f, Drain = light.Drain * 0.72f },
            SceneId.DryMere => light with { Drowned = 1, Reach = 84, Depth = 70, Top = new(0.2f, 0.4f, 0.46f), Middle = new(0.42f, 0.6f, 0.62f), Low = new(0.68f, 0.78f, 0.74f), Mist = new(0.6f, 0.71f, 0.7f), Glow = new(0.78f, 0.86f, 0.78f), Light = new(0.84f, 0.97f, 0.94f), Energy = 1.02f, Drain = light.Drain * 0.4f, Clouds = 0.1f, Stars = 0, Break = 0, Cracks = 0, Banks = 0.7f, Lamps = 0.6f },
            SceneId.LongRise => light with { Reach = 128, Depth = 26, Break = 0, Drain = light.Drain * 0.62f, Top = new(0.44f, 0.46f, 0.66f), Middle = new(0.7f, 0.66f, 0.76f), Low = new(0.9f, 0.84f, 0.78f), Glow = new(0.96f, 0.88f, 0.76f), Light = new(0.97f, 0.9f, 0.92f), Energy = 1.05f, Sun = 0.6f, Banks = 1, Lamps = 0.75f, Clouds = 0.5f },
            _ => light
        };

    private DayLight At(float hour)
    {
        float kept = Mathf.PosMod(hour, 24);

        for (int index = 1; index < hours.Length; index++)
        {
            if (kept <= hours[index].Hour)
            {
                (float from, DayLight before) = hours[index - 1];
                (float to, DayLight after) = hours[index];
                return before.Toward(after, (kept - from) / (to - from));
            }
        }

        return hours[^1].Light;
    }
}
