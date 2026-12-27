namespace Markwardt.LingeringSky;

/// <summary>Makes the sounds of the story: steps and tools, chores and voices, and what happens to the sky.</summary>
/// <param name="seed">What its noise is drawn from.</param>
internal sealed class StoryFoley(int seed) : Foley(seed)
{
    private readonly Struck comb = new() { Partials = [(1, 1, 2.2f), (2, 0.07f, 4), (3.01f, 0.05f, 6), (6.27f, 0.14f, 11)], Touch = 0.05f, Release = 0.4f };
    private readonly Struck wood = new() { Partials = [(1, 1, 11), (3.93f, 0.28f, 32), (9.2f, 0.08f, 60)], Touch = 0.06f, Slope = 0.4f };
    private readonly Struck glass = new() { Partials = [(1, 1, 7), (2.32f, 0.45f, 11), (4.25f, 0.2f, 17)], Slope = 0.4f, Release = 0.3f };
    private readonly Struck brass = new() { Partials = [(1, 1, 4.5f), (1.006f, 0.5f, 5), (2.76f, 0.4f, 7), (5.4f, 0.14f, 11)], Slope = 0, Touch = 0.08f, Release = 0.5f };
    private readonly Struck harp = new() { Partials = Struck.String(12, 0.3f, 1.4f, 3, 0.35f), Touch = 0.04f, Release = 0.3f };
    private readonly Struck rope = new() { Partials = Struck.String(14, 0.12f, 0.9f, 5.5f, 0.16f), Touch = 0.3f, Slope = 0 };
    private readonly Held cloud = new() { Tilt = 1.8f, Voices = [-9, 0, 8], Attack = 0.5f, Release = 0.9f };
    private readonly Held steam = new() { Tilt = 1.75f, Voices = [-4, 5], Body = [(950, 600, 0.5f)], Attack = 0.09f, Release = 0.22f, Scoop = 140, Vibrato = 5, Tremble = 0.05f, Breath = 0.3f };
    private readonly Held crowd = new() { Tilt = 1.15f, Body = [(700, 150, 1), (1250, 200, 0.55f), (2700, 400, 0.2f)], Rest = 0.04f, Attack = 0.07f, Release = 0.35f, Scoop = 260, Droop = 260, Vibrato = 22, Breath = 0.1f };

    /// <summary>Makes a sound.</summary>
    /// <param name="kind">Which.</param>
    /// <returns>The sound.</returns>
    /// <exception cref="ArgumentOutOfRangeException">It is not one of the story.</exception>
    public Recording Make(SoundKind kind)
        => kind switch
        {
            SoundKind.StepStone => Cut(0.11f, 0.34f,
                (Knock(95, 0.2f, 310, 870, 1650), 0, 0.8f),
                (Hiss(0.05f, 0.8f, _ => 2500, time => Pluck(time, 0.001f, 90)), 0, 0.7f),
                (Hiss(0.05f, 0.9f, _ => 3300, time => Hump(time, 0.05f)), 0.045f, 0.2f),
                (Glide(0.06f, time => 70 + (90 * Fade(time, 60)), time => Pluck(time, 0.002f, 55)), 0, 0.35f)),
            SoundKind.StepWood => Cut(0.15f, 0.36f,
                (Knock(42, 0.1f, 172, 318, 545, 910), 0, 1),
                (Hiss(0.04f, 0.8f, _ => 1200, time => Fade(time, 110)), 0, 0.4f),
                (Knock(60, 0, 235, 470), 0.045f, 0.22f)),
            SoundKind.StepGrass => Cut(0.18f, 0.19f,
                (Scatter(0.11f, 16, _ => Grain(2200, 5200), time => 0.5f + Hump(time, 0.11f)), 0, 0.9f),
                (Hiss(0.15f, 0.7f, _ => 2600, time => Hump(time, 0.15f)), 0, 0.35f),
                (Glide(0.08f, time => 60 + (50 * Fade(time, 40)), time => Pluck(time, 0.004f, 40)), 0, 0.5f)),
            SoundKind.StepWet => Cut(0.22f, 0.28f,
                (Hiss(0.13f, 0.8f, time => 700 + (1100 * Fade(time, 25)), time => Pluck(time, 0.005f, 32)), 0, 0.9f),
                (Glide(0.07f, time => 420 + (5200 * time), time => Hump(time, 0.07f)), 0.045f, 0.13f),
                (Glide(0.05f, time => 760 + (7000 * time), time => Hump(time, 0.05f)), 0.115f, 0.08f)),
            SoundKind.Splash => Cut(1.6f, 0.62f,
                (Glide(0.4f, time => 58 + (120 * Fade(time, 14)), time => Pluck(time, 0.004f, 9)), 0, 0.8f),
                (Hiss(1.3f, 0.6f, time => 800 + (2300 * Fade(time, 4)), time => Pluck(time, 0.025f, 3.8f)), 0.01f, 1.1f),
                (Scatter(1.1f, 26, _ => Bubble(), time => Fade(time, 1.4f)), 0.18f, 0.3f)),
            SoundKind.Paddle => Cut(0.95f, 0.36f,
                (Hiss(0.7f, 0.9f, time => 380 + (800 * Hump(time, 0.7f)), time => Hump(time, 0.7f)), 0, 0.9f),
                (Glide(0.22f, time => 120 - (160 * time), time => Hump(time, 0.22f)), 0, 0.35f),
                (Scatter(0.5f, 8, _ => Bubble(), _ => 1), 0.28f, 0.16f)),
            SoundKind.KnifeSwing => Cut(0.16f, 0.34f,
                (Hiss(0.16f, 2.2f, time => 1700 + (2300 * Hump(time, 0.16f)), time => MathF.Pow(Hump(time, 0.16f), 1.5f), true), 0, 1)),
            SoundKind.PoleSwing => Cut(0.36f, 0.42f,
                (Hiss(0.36f, 2.2f, time => 420 + (850 * Hump(time, 0.36f)), time => MathF.Pow(Hump(time, 0.36f), 1.5f)), 0, 1),
                (Glide(0.36f, time => 140 + (170 * Hump(time, 0.36f)), time => Hump(time, 0.36f) * (1 + (0.5f * Tone(time, 34)))), 0, 0.14f)),
            SoundKind.MalletSwing => Cut(0.48f, 0.5f,
                (Hiss(0.48f, 1.2f, time => 170 + (380 * Hump(time, 0.48f)), time => MathF.Pow(Hump(time, 0.48f), 2), true), 0, 1.6f),
                (Glide(0.48f, time => 62 + (44 * Hump(time, 0.48f)), time => MathF.Pow(Hump(time, 0.48f), 2)), 0, 0.4f)),
            SoundKind.ChargeUp => Cut(1.15f, 0.34f,
                (Glide(1.1f, time => 130 + (230 * time * time), time => time * MathF.Min(1, (1.1f - time) * 14) * (0.75f + (0.25f * Tone(time, 9 + (7 * time)))), 0.25f), 0, 0.7f),
                (Glide(1.1f, time => 197 + (348 * time * time), time => time * time * MathF.Min(1, (1.1f - time) * 14)), 0, 0.4f),
                (Hiss(1.1f, 3, time => 500 + (2200 * time * time), time => time * time * MathF.Min(1, (1.1f - time) * 14)), 0, 0.5f)),
            SoundKind.ChargeFull => Cut(0.6f, 0.42f,
                (Play(glass, 1318, 0.5f), 0, 0.8f),
                (Play(glass, 1976, 0.4f), 0.035f, 0.5f),
                (Hiss(0.12f, 1, _ => 4600, time => Pluck(time, 0.002f, 40)), 0, 0.25f),
                (Glide(0.25f, time => 196 + (190 * Fade(time, 30)), time => Pluck(time, 0.003f, 16)), 0, 0.4f)),
            SoundKind.MalletHit => Cut(0.55f, 0.72f,
                (Glide(0.5f, time => 46 + (95 * Fade(time, 22)), time => Pluck(time, 0.002f, 8)), 0, 1.1f),
                (Knock(30, 0.25f, 240, 505, 830, 1420), 0, 0.6f),
                (Hiss(0.2f, 0.7f, _ => 900, time => Fade(time, 26)), 0, 0.6f)),
            SoundKind.Knock => Cut(0.22f, 0.5f,
                (Knock(46, 0.18f, 440, 980, 1560, 2250), 0, 1),
                (Glide(0.06f, _ => 105, time => Hump(time, 0.06f)), 0, 0.3f)),
            SoundKind.ReedCut => Cut(0.45f, 0.36f,
                (Hiss(0.08f, 1.1f, time => 3400 + (2400 * Fade(time, 30)), time => Pluck(time, 0.002f, 42)), 0, 0.9f),
                (Knock(80, 0.1f, 720, 1310), 0, 0.3f),
                (Scatter(0.32f, 26, _ => Grain(2400, 6000), time => Fade(time, 6)), 0.05f, 0.55f)),
            SoundKind.Peg => Cut(0.28f, 0.5f,
                (Knock(34, 0.15f, 590, 1240, 1980), 0, 0.8f),
                (Glide(0.22f, time => 88 + (130 * Fade(time, 40)), time => Pluck(time, 0.002f, 20)), 0, 0.9f)),
            SoundKind.BoxWind => Wind(),
            SoundKind.BoxShut => Cut(0.6f, 0.42f,
                (Knock(38, 0.18f, 310, 640, 1120), 0, 1),
                (Glide(0.12f, time => 92 + (60 * Fade(time, 50)), time => Pluck(time, 0.002f, 30)), 0, 0.6f),
                (Knock(100, 0.15f, 2050, 3300), 0.06f, 0.16f),
                (Play(comb, Hertz(86), 0.3f), 0.012f, 0.05f),
                (Play(comb, Hertz(81), 0.3f), 0.02f, 0.045f),
                (Play(comb, Hertz(88), 0.3f), 0.03f, 0.035f)),
            SoundKind.FerrySong => Whistle(new Songbook().Ferry),
            SoundKind.TrainWhistle => Cut(2.3f, 0.5f, 1.3f, 0.3f,
                [.. new[] { 74, 78, 81, 83 }.SelectMany(pitch => new[] { (Play(steam, Hertz(pitch), 0.2f), 0, 0.5f), (Play(steam, Hertz(pitch), 1.15f), 0.42f, 0.6f) })]),
            SoundKind.EngineCatch => Catch(),
            SoundKind.SkyKnock => Cut(2.7f, 0.6f, 2.4f, 0.5f,
                [.. new[] { 0, 0.46f }.SelectMany(at => new[]
                {
                    (Glide(0.8f, time => 47 + (38 * Fade(time, 14)), time => Pluck(time, 0.006f, 6)), at, 0.8f),
                    (Knock(11, 0, 118, 187, 271, 402), at, 1.1f),
                    (Hiss(0.35f, 0.7f, _ => 260, time => Pluck(time, 0.004f, 11), true), at, 1.6f)
                })]),
            SoundKind.SkyCrack => Crack(),
            SoundKind.SkyBreak => Cut(3.9f, 0.76f, 2.6f, 0.3f,
                (Hiss(0.6f, 0.6f, time => 1500 + (2200 * Fade(time, 6)), time => Pluck(time, 0.001f, 7)), 0, 1.1f),
                (Glide(2.4f, time => 35 + (75 * Fade(time, 5)), time => Pluck(time, 0.004f, 1.7f)), 0, 1),
                (Scatter(0.25f, 26, _ => Shard(), _ => 1), 0, 0.7f),
                (Scatter(2.3f, 90, _ => Shard(), time => Fade(time, 0.9f)), 0.05f, 0.62f),
                (Hiss(3, 1.1f, time => 260 + (1300 * Fade(time, 1.3f)), time => MathF.Pow(Hump(time, 3), 0.7f), true), 0.15f, 0.55f)),
            SoundKind.SkyRam => Cut(2.4f, 0.72f, 2.4f, 0.4f,
                (Glide(1.3f, time => 38 + (70 * Fade(time, 12)), time => Pluck(time, 0.003f, 3.6f)), 0, 1.2f),
                (Knock(8, 0, 92, 141, 233, 377), 0, 1),
                (Hiss(0.6f, 0.7f, time => 240 + (900 * Fade(time, 18)), time => Pluck(time, 0.002f, 7), true), 0, 1.3f),
                (Scatter(0.7f, 24, _ => Shard(), time => Fade(time, 3)), 0.04f, 0.34f),
                (Creak(1.1f, time => 34 - (14 * time), time => Hump(time, 1.1f), 310, 720, 1480), 0.2f, 0.5f)),
            SoundKind.Earthquake => Cut(6, 0.7f,
                (Hiss(5.8f, 0.7f, time => 70 + (50 * Fade(time, 0.8f)), time => Swell(time) * (0.75f + (0.25f * Tone(time, 6.3f))), true), 0, 2.6f),
                (Glide(5.6f, time => 31 + (7 * Tone(time, 1.7f)), time => Swell(time) * (0.7f + (0.3f * Tone(time, 4.1f)))), 0, 0.8f),
                (Hiss(5, 0.6f, time => 420 + (160 * Tone(time, 2.3f)), time => Swell(time) * MathF.Pow(MathF.Abs(Tone(time, 5.7f)), 2)), 0.1f, 0.35f),
                (Scatter(4.6f, 130, _ => Grain(500, 2600), Swell), 0.1f, 0.4f),
                (Creak(3.6f, time => 26 + (9 * Tone(time, 0.9f)), time => Hump(time, 3.6f), 190, 420, 760), 0.4f, 0.7f)),
            SoundKind.Line => Cut(1.2f, 0.46f,
                (Hiss(0.5f, 2.2f, time => 2300 - (2900 * time), time => Hump(time, 0.5f)), 0, 0.4f),
                (Play(rope, 82, 0.6f), 0.47f, 1.3f),
                (Hiss(0.06f, 0.9f, _ => 1500, time => Fade(time, 60)), 0.47f, 0.5f),
                (Creak(0.4f, time => 70 + (45 * Hump(time, 0.4f)), time => Hump(time, 0.4f), 420, 980), 0.62f, 0.2f)),
            SoundKind.Door => Cut(1, 0.42f,
                (Knock(110, 0.15f, 1450, 2300), 0, 0.35f),
                (Creak(0.52f, time => 48 + (62 * Hump(time, 0.52f)), time => Hump(time, 0.52f), 520, 1080, 1730), 0.1f, 0.3f),
                (Knock(25, 0.25f, 118, 243, 410), 0.69f, 1),
                (Knock(100, 0.15f, 1250, 1900), 0.74f, 0.3f)),
            SoundKind.Bell => Cut(1.3f, 0.3f, 1, 0.12f,
                (Play(brass, 1975, 0.8f), 0, 1),
                (Play(brass, 1983, 0.7f), 0.1f, 0.6f),
                (Play(brass, 1975, 0.6f), 0.24f, 0.45f),
                (Play(brass, 1983, 0.5f), 0.41f, 0.25f)),
            SoundKind.Eat => Cut(0.5f, 0.3f,
                (Scatter(0.08f, 16, _ => Grain(900, 3000), _ => 1), 0, 1),
                (Hiss(0.1f, 0.9f, _ => 560, time => Hump(time, 0.1f)), 0, 0.5f),
                (Scatter(0.1f, 13, _ => Grain(700, 2300), _ => 1), 0.24f, 0.75f),
                (Hiss(0.12f, 0.9f, _ => 430, time => Hump(time, 0.12f)), 0.24f, 0.45f)),
            SoundKind.PickUp => Cut(0.32f, 0.34f,
                (Play(wood, 660, 0.2f), 0, 0.8f),
                (Play(wood, 990, 0.2f), 0.07f, 1),
                (Hiss(0.08f, 0.8f, _ => 2800, time => Hump(time, 0.08f)), 0, 0.12f)),
            SoundKind.HandOver => Cut(0.45f, 0.34f,
                (Hiss(0.24f, 0.7f, _ => 1700, time => Hump(time, 0.24f)), 0, 0.3f),
                (Play(wood, 784, 0.2f), 0.05f, 0.8f),
                (Play(wood, 587, 0.25f), 0.17f, 1)),
            SoundKind.Charm => Cut(1.8f, 0.36f, 1.5f, 0.3f,
                [.. new[] { 81, 86, 90, 93, 100 }.Select((pitch, index) => (Play(comb, Hertz(pitch), 0.9f), index * 0.085f, 0.9f - (index * 0.1f))), (Scatter(0.6f, 9, _ => Play(glass, Between(3400, 6200), 0.1f), time => Hump(time, 0.6f)), 0.35f, 0.1f)]),
            SoundKind.VoiceLow => Cut(0.15f, 0.42f,
                (Play(new Held { Tilt = 1.15f, Rest = 0.05f, Body = [(430, 110, 1), (830, 150, 0.5f), (2300, 300, 0.1f)], Attack = 0.018f, Release = 0.055f, Scoop = 70, Droop = 180, Breath = 0.03f }, 116, 0.09f), 0, 1)),
            SoundKind.VoiceMiddle => Cut(0.13f, 0.4f,
                (Play(new Held { Tilt = 1.2f, Rest = 0.05f, Body = [(610, 140, 1), (1150, 180, 0.5f), (2500, 350, 0.14f)], Attack = 0.016f, Release = 0.05f, Scoop = 70, Droop = 170, Breath = 0.03f }, 196, 0.075f), 0, 1)),
            SoundKind.VoiceHigh => Cut(0.115f, 0.36f,
                (Play(new Held { Tilt = 1.25f, Rest = 0.05f, Body = [(540, 170, 1), (1700, 260, 0.4f), (2800, 400, 0.15f)], Attack = 0.014f, Release = 0.045f, Scoop = 80, Droop = 120, Breath = 0.03f }, 311, 0.065f), 0, 1)),
            SoundKind.VoiceMask => Cut(0.16f, 0.4f,
                (Play(new Held { Tilt = 1.1f, Rest = 0.015f, Body = [(350, 60, 1.2f), (1030, 70, 0.4f)], Voices = [-22, 19], Attack = 0.02f, Release = 0.05f, Droop = 90, Breath = 0.2f }, 147, 0.095f), 0, 1),
                (Hiss(0.14f, 4, _ => 1030, time => Hump(time, 0.14f)), 0, 0.14f)),
            SoundKind.TalkNext => Cut(0.1f, 0.22f, (Play(wood, 880, 0.08f), 0, 1)),
            SoundKind.TaskDone => Cut(1.7f, 0.4f, 1.4f, 0.25f,
                [.. new[] { (69, 0), (74, 0.12f), (76, 0.24f), (81, 0.4f), (74, 0.4f), (78, 0.4f) }.SelectMany(note => new[] { (Play(harp, Hertz(note.Item1), 0.8f), note.Item2, 0.8f), (Play(wood, Hertz(note.Item1 + 12), 0.3f), note.Item2, 0.25f) })]),
            SoundKind.TaskNew => Cut(1.2f, 0.34f, 1.2f, 0.25f,
                (Play(harp, Hertz(71), 0.5f), 0, 0.8f),
                (Play(harp, Hertz(76), 0.6f), 0.16f, 1),
                (Play(cloud, Hertz(76), 0.15f), 0.05f, 0.1f),
                (Play(wood, Hertz(88), 0.2f), 0.16f, 0.2f)),
            SoundKind.Rustle => Cut(0.7f, 0.24f,
                (Scatter(0.55f, 70, _ => Grain(2000, 6200), time => Hump(time, 0.55f) * (0.55f + (0.45f * Tone(time, 4.3f)))), 0, 1),
                (Hiss(0.6f, 0.8f, _ => 3000, time => Hump(time, 0.6f)), 0, 0.12f)),
            SoundKind.Cheer => Cut(1.9f, 0.46f, 0.9f, 0.2f,
                [.. Enumerable.Range(0, 11).Select(_ => (Play(crowd, Between(150, 400), Between(0.45f, 0.85f)), Between(0, 0.25f), Between(0.25f, 0.45f))), (Scatter(1.1f, 24, _ => Clap(), time => 0.4f + Hump(time, 1.1f)), 0.2f, 0.35f)]),
            SoundKind.Sweep => Cut(0.5f, 0.26f,
                (Hiss(0.45f, 0.9f, time => 1700 + (1500 * Hump(time, 0.45f)), time => MathF.Pow(Hump(time, 0.45f), 1.4f)), 0, 0.8f),
                (Scatter(0.34f, 40, _ => Grain(1800, 4800), time => Hump(time, 0.34f)), 0.03f, 0.35f)),
            SoundKind.MillStop => Cut(3.5f, 0.62f, 1.6f, 0.2f,
                (Creak(2.5f, time => 30 - (10.5f * time), time => MathF.Min(1, time * 6) * (0.6f + (0.16f * time)), 240, 520, 910), 0, 2.2f),
                (Glide(2.5f, time => 66 - (11 * time), time => Hump(time, 2.5f) * (0.8f + (0.2f * Tone(time, 5))), 0.7f), 0, 0.35f),
                (Glide(0.8f, time => 44 + (60 * Fade(time, 16)), time => Pluck(time, 0.004f, 6)), 2.5f, 0.8f),
                (Knock(16, 0.2f, 98, 207, 341, 590), 2.5f, 1.4f),
                (Knock(24, 0.1f, 155, 320), 2.78f, 0.25f)),
            SoundKind.Caw => Cut(1.05f, 0.36f, 0.8f, 0.18f,
                [Chatter(0, 0.24f, 640), .. Enumerable.Range(0, 5).Select(index => Chatter(0.32f + (index * 0.088f), 0.066f, 830 - (index * 22)))]),
            SoundKind.Wings => Cut(1.35f, 0.55f,
                [.. new[] { (0, 1f), (0.58f, 0.8f) }.SelectMany(flap => new[]
                {
                    (Hiss(0.46f, 0.7f, time => 170 + (420 * Hump(time, 0.46f)), time => MathF.Pow(Hump(time, 0.46f), 2), true), flap.Item1, 2 * flap.Item2),
                    (Glide(0.34f, time => 84 - (70 * time), time => Hump(time, 0.34f)), flap.Item1 + 0.05f, 0.5f * flap.Item2),
                    (Hiss(0.36f, 0.8f, _ => 2400, time => MathF.Pow(Hump(time, 0.36f), 3)), flap.Item1 + 0.06f, 0.14f * flap.Item2)
                })]),
            SoundKind.Energy => Cut(2.1f, 0.4f, 1.8f, 0.35f,
                (Scatter(1.35f, 36, time => Play(glass, Hertz(74 + Five((int)((time * 7.5f) + Between(0, 2.4f)))), 0.35f), time => 0.3f + Hump(time, 1.35f)), 0, 0.4f),
                (Play(cloud, Hertz(62), 0.7f), 0, 0.08f),
                (Play(cloud, Hertz(69), 0.7f), 0.1f, 0.08f),
                (Hiss(1.5f, 5, time => 700 + (1700 * time), time => Hump(time, 1.5f)), 0, 0.1f)),
            SoundKind.Memory => Cut(3, 0.42f, 2.6f, 0.4f,
                (Backward(Play(comb, Hertz(78), 0.8f)), 0, 0.7f),
                (Backward(Play(comb, Hertz(69), 0.8f)), 0, 0.6f),
                (Play(comb, Hertz(78), 1), 1.2f, 0.8f),
                (Play(comb, Hertz(76), 0.8f), 1.62f, 0.55f),
                (Play(comb, Hertz(81), 1), 1.78f, 0.7f),
                (Play(cloud, Hertz(62), 1.1f), 0.5f, 0.07f),
                (Play(cloud, Hertz(69), 1), 0.7f, 0.06f),
                (Play(cloud, Hertz(76), 0.8f), 0.9f, 0.045f)),
            SoundKind.Fold => Cut(4, 0.72f, 2.4f, 0.25f,
                (Glide(3.5f, time => 94 - (17 * time), time => Hump(time, 3.5f) * (0.8f + (0.2f * Tone(time, 6.5f - time))), 0.8f), 0, 0.6f),
                (Glide(3.5f, time => 141 - (31 * time), time => MathF.Pow(Hump(time, 3.5f), 2), 0.6f), 0.1f, 0.36f),
                (Glide(3.7f, time => 46 - (4 * time), time => Hump(time, 3.7f)), 0, 0.5f),
                (Creak(2.9f, time => 17 + (9 * Tone(time, 0.45f)), time => Hump(time, 2.9f), 165, 330, 560), 0.4f, 1.8f),
                (Hiss(3.5f, 0.8f, time => 330 - (60 * time), time => Hump(time, 3.5f)), 0, 0.5f)),
            SoundKind.Toll => Cut(3.2f, 0.5f, 2.4f, 0.25f,
                [.. new[] { (0.5f, 0.5f, 0.8f), (1, 1, 1), (1.014f, 0.7f, 1.1f), (1.19f, 0.6f, 1.3f), (1.57f, 0.4f, 1.6f), (2.05f, 0.4f, 1.9f), (2.72f, 0.24f, 2.6f), (3.9f, 0.12f, 4) }.Select(partial => (Glide(2.9f, time => 185 * partial.Item1 * (1 - (0.022f * time * time * MathF.Sqrt(partial.Item1) / (1 + (0.4f * time)))), time => Pluck(time, 0.003f, partial.Item3)), 0, partial.Item2)), (Hiss(0.05f, 0.9f, _ => 1400, time => Fade(time, 70)), 0, 0.5f)]),
            SoundKind.Snap => Cut(0.38f, 0.66f,
                (Hiss(0.1f, 1.1f, time => 600 + (8000 * time), time => MathF.Pow(Hump(time, 0.11f), 2)), 0, 0.35f),
                (Knock(58, 0.35f, 760, 1480, 2350, 3300), 0.1f, 1),
                (Glide(0.18f, time => 82 + (120 * Fade(time, 50)), time => Pluck(time, 0.002f, 22)), 0.1f, 0.8f),
                (Knock(70, 0.2f, 690, 1320), 0.14f, 0.35f)),
            SoundKind.Spill => Cut(1.3f, 0.4f,
                (Scatter(0.85f, 34, _ => Knock(Between(90, 170), 0.15f, Between(1200, 2400), Between(2700, 4000)), time => 0.3f + Hump(time, 0.85f)), 0, 0.7f),
                (Hiss(1, 0.9f, time => 2300 - (1100 * time), time => Hump(time, 1)), 0.1f, 0.4f),
                (Glide(0.8f, time => 210 - (130 * time), time => Hump(time, 0.8f), 0.3f), 0.1f, 0.12f)),
            _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "Nobody has made this sound yet.")
        };

    // The key turned twice, click by click, against a spring that gets tighter.
    private Recording Wind()
    {
        List<(float[] Strip, float At, float Volume)> layers = [];

        for (int click = 0; click < 14; click++)
        {
            float at = (click / 7 * 0.66f) + (click % 7 * 0.056f) + Between(0, 0.006f);
            layers.Add((Knock(150, 0.25f, 1750 + (45 * click), 2900 + (60 * click), 4300), at, 0.7f + (0.05f * (click % 7))));
            layers.Add((Knock(70, 0, 260 + (6 * click), 540), at, 0.5f));
        }

        layers.Add((Creak(0.4f, time => 60 + (70 * time), time => Hump(time, 0.4f), 700, 1500), 0, 0.12f));
        layers.Add((Creak(0.4f, time => 74 + (90 * time), time => Hump(time, 0.4f), 780, 1650), 0.66f, 0.14f));
        return Cut(1.25f, 0.3f, [.. layers]);
    }

    // A few coughs that come closer together until they are a hum, with the glass of the core ringing along.
    private Recording Catch()
    {
        List<(float[] Strip, float At, float Volume)> layers = [];
        float[] coughs = [0, 0.52f, 0.9f, 1.15f, 1.33f, 1.47f, 1.6f, 1.72f, 1.83f, 1.94f, 2.05f];

        for (int cough = 0; cough < coughs.Length; cough++)
        {
            float force = cough < 3 ? 0.75f + (cough * 0.1f) : 0.9f - (cough * 0.03f);
            layers.Add((Hiss(0.22f, 0.8f, time => 380 + (800 * Fade(time, 16)), time => Pluck(time, 0.01f, 16)), coughs[cough], force * 1.3f));
            layers.Add((Glide(0.2f, time => 52 + (45 * Fade(time, 25)), time => Pluck(time, 0.004f, 15)), coughs[cough], force));
        }

        layers.Add((Glide(1.5f, time => 41 + (32 * MathF.Min(1, time)), time => MathF.Pow(Hump(time, 1.5f), 0.8f), 0.5f), 1.05f, 0.35f));
        layers.Add((Play(glass, Hertz(86), 0.6f), 1.33f, 0.12f));
        layers.Add((Play(glass, Hertz(93), 0.6f), 1.6f, 0.1f));
        return Cut(2.7f, 0.6f, 1, 0.12f, [.. layers]);
    }

    // Ice does this: every tick begins high and falls, because its high tones run ahead of its low ones.
    private Recording Crack()
    {
        List<(float[] Strip, float At, float Volume)> layers = [];

        for (int tick = 0; tick < 19; tick++)
        {
            float at = 0.95f * (1 - MathF.Pow(1 - (tick / 19f), 1.7f)) + Between(0, 0.012f);
            float high = Between(3600, 6200);
            layers.Add((Glide(0.045f, time => 1300 + (high * Fade(time, 130)), time => Pluck(time, 0.0006f, 85)), at, Between(0.35f, 0.9f)));
            layers.Add((Grain(3000, 6000), at, 0.5f));
        }

        layers.Add((Hiss(1, 1, time => 3000 + (1800 * time), time => Hump(time, 1)), 0, 0.05f));
        return Cut(1.5f, 0.34f, 1.1f, 0.22f, [.. layers]);
    }

    // One breath drawn through the lips, whose height never jumps but slides from note to note.
    private Recording Whistle(Melody song)
    {
        Scale scale = new(79);
        float beat = 0.278f;
        float end = song.Beats * beat;
        Sieve air = new();
        float[] strip = new float[(int)((end + 0.4f) * Tape.Rate)];
        float pitch = scale[song.Notes[0].Step] - 1.5f;
        float loudness = 0;
        float phase = 0;
        int place = 0;

        for (int index = 0; index < strip.Length; index++)
        {
            float time = (float)index / Tape.Rate;

            while (place + 1 < song.Notes.Count && song.Notes[place + 1].Beat * beat <= time)
            {
                place++;
            }

            MelodyNote note = song.Notes[place];
            float since = time - (note.Beat * beat);
            float left = ((note.Beat + note.Length) * beat) - time;
            pitch += (scale[note.Step] - pitch) * 0.0016f;
            float vibrato = note.Length >= 2 ? 0.2f * MathF.Min(1, MathF.Max(0, since - 0.16f) * 5) * Tone(time, 5.4f) : 0;
            float drift = 0.07f * Tone(time, 0.37f);
            bool isPull = note.Length >= 2;
            float swell = 0.62f + (0.28f * Hump(since, note.Length * beat * 1.15f)) + (isPull ? 0.12f : 0);
            float wanted = time >= end ? 0 : left < (isPull ? 0.03f : 0.055f) ? (isPull ? 0.45f : 0.1f) : swell * (0.86f + (0.14f * Tone(time, 0.145f)));
            loudness += (wanted - loudness) * 0.0045f;
            float frequency = Hertz(pitch + vibrato + drift);
            phase += frequency / Tape.Rate;
            phase -= MathF.Floor(phase);

            if (index % 32 == 0)
            {
                air.Tune(frequency * 1.15f, 2.2f);
            }

            float wave = Tone(phase, 1) + (0.07f * Tone(phase, 2)) + (0.025f * Tone(phase, 3));
            float sigh = time > end ? 0.5f * Hump(time - end, 0.36f) : 0;
            strip[index] = (wave * loudness) + (air.Pass(Noise()) * ((0.24f * loudness) + sigh));
        }

        return Cut(end + 0.4f, 0.3f, 1, 0.1f, (strip, 0, 1));
    }

    private (float[] Strip, float At, float Volume) Chatter(float at, float seconds, float height)
        => (Glide(seconds, time => height * (1 + (0.3f * Hump(time, seconds)) + (0.1f * Noise())), time => MathF.Pow(Hump(time, seconds), 0.6f) * (0.7f + (0.3f * Tone(time, 95))), 0.8f), at, 1);

    private float[] Bubble()
    {
        float low = Between(450, 1400);
        float seconds = Between(0.03f, 0.07f);
        return Glide(seconds, time => low * (1 + (9 * time)), time => Hump(time, seconds));
    }

    private float[] Grain(float lowest, float highest)
    {
        float height = Between(lowest, highest);
        float seconds = Between(0.008f, 0.024f);
        return Hiss(seconds, 1.2f, _ => height, time => Hump(time, seconds));
    }

    // Comes at once and rolls off over some seconds.
    private float Swell(float time)
        => MathF.Min(1, time * 14) * Fade(time, 0.55f) * Math.Clamp((5.6f - time) / 1.6f, 0, 1);

    private float[] Shard()
        => Play(glass, Between(1500, 5600), 0.25f);

    private float[] Clap()
    {
        float height = Between(1000, 1900);
        return Hiss(0.07f, 1.3f, _ => height, time => Pluck(time, 0.001f, 55));
    }

    // The five notes of a scale in which nothing clashes with anything.
    private int Five(int step)
        => (step / 5 * 12) + (step % 5) switch { 0 => 0, 1 => 2, 2 => 4, 3 => 7, _ => 9 };

    private Recording Cut(float seconds, float peak, params ReadOnlySpan<(float[] Strip, float At, float Volume)> layers)
        => Cut(seconds, peak, 0, 0, layers);

    // Lays strips over each other, in a room that rings for a while if it is given one.
    private Recording Cut(float seconds, float peak, float ring, float space, params ReadOnlySpan<(float[] Strip, float At, float Volume)> layers)
    {
        Tape tape = new(seconds);

        foreach ((float[] strip, float at, float volume) in layers)
        {
            tape.Lay(strip, at, volume, 0, space);
        }

        if (ring > 0)
        {
            tape.Ring(ring, 0.4f);
        }

        return tape.Peak(peak);
    }
}
