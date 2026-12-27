namespace Markwardt.LingeringSky;

/// <summary>Works out how the sky gives way to the airship: the blows it takes before, the moment it bursts, and how the ground shakes with it. The sky, the glass that falls, the ship and the camera all go by it, so that they agree on the moment.</summary>
internal sealed class SkyBreak
{
    private readonly ShotCourse course = new ShotBook()[ShotId.SkyBreaks];
    private readonly float burst = 0.26f;
    private readonly float punched = 0.76f;
    private readonly float crumbling = 3.4f;
    private readonly float longest = 6;

    /// <summary>Finds how long ago the sky burst.</summary>
    /// <param name="story">How far the story is.</param>
    /// <param name="tick">The tick that is shown, with its fraction.</param>
    /// <returns>The seconds since, negative before it does, or null while none of it is shown.</returns>
    public float? Age(StoryState story, float tick)
        => story.Shot == ShotId.SkyBreaks ? (tick - story.ShotStart - course.Reveal) * SimTime.Delta : null;

    /// <summary>Tells how wide the sky stands open: most of the hole is punched at once, and its rim crumbles after.</summary>
    /// <param name="age">The seconds since it burst.</param>
    /// <returns>From nothing at zero to all of the hole at one.</returns>
    public float Open(float age)
        => age <= 0 ? 0 : age < burst ? punched * (1 - MathF.Pow(1 - (age / burst), 2)) : MathF.Min(1, punched + ((1 - punched) * (age - burst) / crumbling));

    /// <summary>Tells when a piece of the sky comes loose.</summary>
    /// <param name="share">How far from the middle of the hole it is, as a share of its radius.</param>
    /// <returns>The seconds after the sky burst.</returns>
    public float Falls(float share)
        => share < punched ? burst * (1 - MathF.Sqrt(1 - (share / punched))) : burst + ((share - punched) / (1 - punched) * crumbling);

    /// <summary>Tells how far the sky is pressed in by what is behind it. It gives with every blow and does not come all the way back.</summary>
    /// <param name="age">The seconds since it burst.</param>
    /// <returns>From not at all at zero to as far as it holds at one.</returns>
    public float Strain(float age)
        => age >= 0 ? 0 : MathF.Min(1, Blows(age).Select(blow => blow.Force * (0.45f + (0.55f * MathF.Exp(-blow.Since * 2.4f)))).DefaultIfEmpty().Max());

    /// <summary>Finds how long ago the sky was last struck.</summary>
    /// <param name="age">The seconds since it burst.</param>
    /// <returns>The seconds since, or null before the first blow and once it has burst.</returns>
    public float? Struck(float age)
        => age >= 0 ? null : Blows(age).Select(blow => (float?)blow.Since).Min();

    /// <summary>Tells how brightly it flashes as it bursts.</summary>
    /// <param name="age">The seconds since it burst.</param>
    /// <returns>From not at all at zero to blinding at one.</returns>
    public float Flash(float age)
        => age < 0 ? 0 : MathF.Exp(-age * 7);

    /// <summary>Tells how hard the ground shakes: a jolt with each blow, and a quake that rolls on after the sky has burst.</summary>
    /// <param name="age">The seconds since it burst.</param>
    /// <returns>From not at all at zero to as hard as it gets at one.</returns>
    public float Quake(float age)
        => age < 0
            ? Blows(age).Select(blow => 0.5f * blow.Force * MathF.Exp(-blow.Since * 4)).DefaultIfEmpty().Max()
            : MathF.Exp(-age * 0.5f) * Math.Clamp((longest - age) / 1.5f, 0, 1) * (0.85f + (0.15f * MathF.Cos(age * 3.1f)));

    // The blows that have fallen, each harder than the one before.
    private IEnumerable<(float Since, float Force)> Blows(float age)
        => course.Blows.Select((blow, index) => (Since: age + ((course.Reveal - blow) * SimTime.Delta), Force: (index + 1f) / course.Blows.Count)).Where(blow => blow.Since >= 0);
}
