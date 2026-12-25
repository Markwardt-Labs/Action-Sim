namespace Markwardt.ActionSim;

/// <summary>The sounds of the game, all of which are synthesized when the game starts rather than read from files.</summary>
internal interface ISoundBank
{
    /// <summary>Gets a sound.</summary>
    /// <param name="kind">Which.</param>
    /// <returns>The sound.</returns>
    AudioStreamWav Get(SoundKind kind);
}

/// <inheritdoc cref="ISoundBank" />
internal sealed class SoundBank : ISoundBank
{
    /// <summary>Synthesizes every sound.</summary>
    public SoundBank()
        => sounds = new Dictionary<SoundKind, AudioStreamWav>
        {
            [SoundKind.Swing] = Make(0.15f, time => Noise() * Hump(time, 0.15f) * 0.4f, 0.3f),
            [SoundKind.HeavySwing] = Make(0.3f, time => Noise() * Hump(time, 0.3f) * 0.55f, 0.14f),
            [SoundKind.Hit] = Make(0.16f, time => ((Noise() * 0.6f) + Tone(time, 210 - (700 * time)) + (Tone(time, 1400) * 0.25f)) * Fade(time, 26) * 0.7f, 0.6f),
            [SoundKind.HeavyHit] = Make(0.4f, time => ((Noise() * 0.6f) + (Tone(time, 110 - (170 * time)) * 1.3f) + (Tone(time, 880) * 0.3f * Fade(time, 30))) * Fade(time, 10) * 0.9f, 0.4f),
            [SoundKind.Guard] = Make(0.3f, time => (Tone(time, 990) + (Tone(time, 1480) * 0.7f) + (Tone(time, 2630) * 0.4f) + (Noise() * 0.3f * Fade(time, 60))) * Fade(time, 14) * 0.35f, 0.9f),
            [SoundKind.Deflect] = Make(0.2f, time => (Tone(time, 420) + (Tone(time, 633) * 0.6f) + (Noise() * 0.5f)) * Fade(time, 24) * 0.4f, 0.5f),
            [SoundKind.Whoosh] = Make(0.26f, time => Noise() * Hump(time, 0.26f) * 0.45f, 0.08f + 0.0f),
            [SoundKind.Jump] = Make(0.16f, time => (Tone(time, 300 + (900 * time)) * 0.5f + (Noise() * 0.2f)) * Hump(time, 0.16f) * 0.4f, 0.4f),
            [SoundKind.Fire] = Make(0.6f, time => ((Noise() * 0.8f) + (Tone(time, 90 + (40 * MathF.Sin(time * 50))) * 0.6f)) * Hump(time, 0.6f) * 0.6f, 0.16f),
            [SoundKind.Ice] = Make(0.5f, time => ((Tone(time, 1760 + (900 * time)) * 0.5f) + (Tone(time, 2640) * 0.3f) + (Noise() * 0.25f * Fade(time, 12))) * Fade(time, 7) * 0.4f, 0.95f),
            [SoundKind.Thunder] = Make(0.7f, time => ((Noise() * (0.5f + (0.5f * MathF.Sin(time * 160)))) + (Tone(time, 70) * 0.8f)) * Fade(time, 5) * 0.85f, 0.45f),
            [SoundKind.Heal] = Make(0.8f, time => ((Tone(time, 523) * Hump(time, 0.4f)) + (Tone(time, 659) * Hump(time - 0.12f, 0.4f)) + (Tone(time, 784) * Hump(time - 0.24f, 0.4f)) + (Tone(time, 1047) * Hump(time - 0.36f, 0.44f))) * 0.3f, 0.9f),
            [SoundKind.Vortex] = Make(0.9f, time => ((Tone(time, 70 + (60 * time)) * 0.8f) + (Noise() * 0.5f * (0.5f + (0.5f * MathF.Sin(time * 34))))) * Hump(time, 0.9f) * 0.6f, 0.12f),
            [SoundKind.Mirror] = Make(0.5f, time => ((Tone(time, 1319) * 0.5f) + (Tone(time, 1976) * 0.4f) + (Tone(time, 2637) * 0.25f)) * Fade(time, 7) * 0.35f, 1),
            [SoundKind.Shot] = Make(0.2f, time => ((Tone(time, 1500 - (5200 * time)) * 0.6f) + (Noise() * 0.2f)) * Fade(time, 18) * 0.4f, 0.8f),
            [SoundKind.Transform] = Make(1, time => ((Tone(time, 180 + (900 * time * time)) * 0.5f) + (Tone(time, 362 + (1800 * time * time)) * 0.3f) + (Noise() * 0.35f * time)) * Hump(time, 1) * 0.6f, 0.6f),
            [SoundKind.Orb] = Make(0.14f, time => ((Tone(time, 1400 + (2600 * time)) * 0.6f) + (Tone(time, 2800) * 0.2f)) * Fade(time, 20) * 0.28f, 1),
            [SoundKind.Defeat] = Make(0.5f, time => ((Noise() * 0.5f * Fade(time, 9)) + (Tone(time, 520 - (760 * time)) * 0.6f)) * Fade(time, 6) * 0.6f, 0.4f),
            [SoundKind.Fall] = Make(0.9f, time => ((Tone(time, 392 - (240 * time)) * 0.6f) + (Tone(time, 196 - (100 * time)) * 0.5f)) * Fade(time, 3) * 0.5f, 0.6f),
            [SoundKind.Revive] = Make(0.7f, time => ((Tone(time, 392) * Hump(time, 0.3f)) + (Tone(time, 587) * Hump(time - 0.14f, 0.3f)) + (Tone(time, 784) * Hump(time - 0.28f, 0.42f))) * 0.35f, 0.9f),
            [SoundKind.Spawn] = Make(0.6f, time => ((Noise() * 0.6f) + (Tone(time, 150 - (90 * time)) * 0.7f)) * Hump(time, 0.6f) * 0.5f, 0.1f),
            [SoundKind.Quake] = Make(0.7f, time => ((Tone(time, 62 - (26 * time)) * 1.4f) + (Noise() * 0.7f * Fade(time, 12))) * Fade(time, 5) * 0.95f, 0.2f),
            [SoundKind.Roar] = Make(1, time => ((Tone(time, 85 + (25 * MathF.Sin(time * 31))) * 0.9f) + (Tone(time, 171 + (40 * MathF.Sin(time * 23))) * 0.5f) + (Noise() * 0.5f)) * Hump(time, 1) * 0.8f, 0.2f),
            [SoundKind.Reaction] = Make(0.35f, time => ((Tone(time, 1568) * 0.5f) + (Tone(time, 2093) * 0.5f * Hump(time - 0.06f, 0.29f)) + (Tone(time, 3136) * 0.2f)) * Fade(time, 8) * 0.4f, 1),
            [SoundKind.MenuMove] = Make(0.06f, time => Tone(time, 1245) * Fade(time, 60) * 0.22f, 1),
            [SoundKind.MenuConfirm] = Make(0.16f, time => ((Tone(time, 988) * Fade(time, 30)) + (Tone(time, 1480) * Hump(time - 0.05f, 0.11f))) * 0.26f, 1),
            [SoundKind.MenuDeny] = Make(0.16f, time => ((Tone(time, 196) + (Tone(time, 207) * 0.8f)) * Fade(time, 16)) * 0.3f, 0.5f),
            [SoundKind.RoundStart] = Make(1.1f, time => ((Tone(time, 440) * Hump(time, 0.3f)) + (Tone(time, 554) * Hump(time - 0.16f, 0.3f)) + (Tone(time, 659) * Hump(time - 0.32f, 0.3f)) + ((Tone(time, 880) + (Tone(time, 1109) * 0.5f)) * Hump(time - 0.48f, 0.62f))) * 0.3f, 0.9f),
            [SoundKind.RoundClear] = Make(1.5f, time => ((Tone(time, 523) * Hump(time, 0.24f)) + (Tone(time, 659) * Hump(time - 0.14f, 0.24f)) + (Tone(time, 784) * Hump(time - 0.28f, 0.24f)) + ((Tone(time, 1047) + (Tone(time, 1319) * 0.6f) + (Tone(time, 1568) * 0.4f)) * Hump(time - 0.44f, 1.06f))) * 0.3f, 0.9f)
        };

    private readonly int rate = 22050;
    private readonly float knee = 0.7f;
    private readonly Random random = new(23);
    private readonly Dictionary<SoundKind, AudioStreamWav> sounds;

    /// <inheritdoc />
    public AudioStreamWav Get(SoundKind kind)
        => sounds[kind];

    // The last argument is a low pass filter: one lets everything through, small values only a dull rumble.
    private AudioStreamWav Make(float seconds, Func<float, float> wave, float brightness)
    {
        int count = (int)(seconds * rate);
        byte[] data = new byte[count * 2];
        float smooth = 0;

        for (int index = 0; index < count; index++)
        {
            float time = (float)index / rate;
            float edge = MathF.Min(1, (count - index) / (rate * 0.008f));
            smooth += ((wave(time) * edge) - smooth) * brightness;
            short sample = (short)(Limit(smooth) * short.MaxValue);
            data[index * 2] = (byte)(sample & 0xff);
            data[(index * 2) + 1] = (byte)((sample >> 8) & 0xff);
        }

        return new AudioStreamWav { Data = data, Format = AudioStreamWav.FormatEnum.Format16Bits, MixRate = rate };
    }

    // Loud peaks are pressed down softly rather than cut off, which would rasp.
    private float Limit(float sample)
    {
        float size = MathF.Abs(sample);
        return size <= knee ? sample : MathF.Sign(sample) * (knee + ((1 - knee) * MathF.Tanh((size - knee) / (1 - knee))));
    }

    private float Noise()
        => (random.NextSingle() * 2) - 1;

    private float Tone(float time, float frequency)
        => MathF.Sin(MathF.Tau * frequency * time);

    private float Fade(float time, float speed)
        => MathF.Exp(-speed * MathF.Max(time, 0));

    // Swells and ebbs once over a span, and is silent outside it.
    private float Hump(float time, float span)
        => time <= 0 || time >= span ? 0 : MathF.Sin(MathF.PI * time / span);
}
