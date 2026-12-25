namespace Markwardt.ActionSim;

/// <summary>The sounds and the music, which are synthesized rather than loaded.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class SoundTests(Node testScene) : TestClass(testScene)
{
    /// <summary>Every kind of sound is there, can be heard, is not flattened against the limit and ends in silence so that it does not click.</summary>
    [Test]
    public void EverySoundIsMade()
    {
        SoundBank bank = new();

        foreach (SoundKind kind in Enum.GetValues<SoundKind>())
        {
            string name = kind.ToString();
            AudioStreamWav sound = bank.Get(kind);
            bank.Get(kind).ShouldBeSameAs(sound);
            sound.Format.ShouldBe(AudioStreamWav.FormatEnum.Format16Bits, name);
            sound.Stereo.ShouldBeFalse(name);
            sound.LoopMode.ShouldBe(AudioStreamWav.LoopModeEnum.Disabled, name);
            float[] samples = Samples(sound);
            (samples.Length / (float)sound.MixRate).ShouldBeInRange(0.04f, 2, name);
            samples.Max(MathF.Abs).ShouldBeInRange(0.08f, 1, name);
            MathF.Abs(samples[^1]).ShouldBeLessThan(0.02f, name);
            (samples.Count(sample => MathF.Abs(sample) > 0.999f) / (float)samples.Length).ShouldBeLessThan(0.01f, name);
        }
    }

    /// <summary>Both pieces of music are made once, loop over their whole length, and the end runs into the beginning no rougher than the piece is anywhere else.</summary>
    [Test]
    public void MusicLoopsWithoutASeam()
    {
        TuneBook tunes = new();
        tunes.Get(MusicTrack.None).ShouldBeNull();

        foreach (MusicTrack track in new[] { MusicTrack.Calm, MusicTrack.Battle })
        {
            string name = track.ToString();
            AudioStreamWav tune = tunes.Get(track).ShouldNotBeNull(name);
            tunes.Get(track).ShouldBeSameAs(tune);
            tune.Format.ShouldBe(AudioStreamWav.FormatEnum.Format16Bits, name);
            tune.LoopMode.ShouldBe(AudioStreamWav.LoopModeEnum.Forward, name);
            float[] samples = Samples(tune);
            tune.LoopBegin.ShouldBe(0, name);
            tune.LoopEnd.ShouldBe(samples.Length, name);
            (samples.Length / (float)tune.MixRate).ShouldBeInRange(8, 60, name);
            samples.Max(MathF.Abs).ShouldBeInRange(0.2f, 0.81f, name);
            float[] steps = [.. Enumerable.Range(0, samples.Length - 1).Select(index => MathF.Abs(samples[index + 1] - samples[index])).Order()];
            MathF.Abs(samples[0] - samples[^1]).ShouldBeLessThanOrEqualTo(steps[(int)(steps.Length * 0.99f)], name);
        }

        tunes.Get(MusicTrack.Calm).ShouldNotBeSameAs(tunes.Get(MusicTrack.Battle));
    }

    /// <summary>A stage that was hushed has let go of every sound and starts no new one, so that the engine holds none when the game ends a moment later, and it plays again once it is put back into the tree.</summary>
    /// <returns>A task that ends once the engine has let go of the sounds as well.</returns>
    [Test]
    public async Task AHushedStageStaysSilent()
    {
        SoundBank bank = new();
        TuneBook tunes = new();

        // The engine plays on while the test runs, so the longest sound is taken and the music is made beforehand: a short sound would be over by the time a piece of music is written.
        SoundKind sound = Enum.GetValues<SoundKind>().MaxBy(kind => bank.Get(kind).Data.Length);
        tunes.Get(MusicTrack.Calm).ShouldNotBeNull();
        tunes.Get(MusicTrack.Battle).ShouldNotBeNull();
        SoundStage stage = new(bank, tunes, new FakeSettings());
        TestScene.AddChild(stage);
        stage.Play(sound, Vector3.Zero);
        stage.Play(sound);
        stage.Music(MusicTrack.Calm);
        Players(stage, true).ShouldBe(3);

        stage.Hush();
        Players(stage, true).ShouldBe(0);
        Players(stage, false).ShouldBe(0);
        stage.Play(sound, Vector3.Zero);
        stage.Play(sound);
        stage.Music(MusicTrack.Battle);
        Players(stage, true).ShouldBe(0);
        Players(stage, false).ShouldBe(0);

        TestScene.RemoveChild(stage);
        TestScene.AddChild(stage);
        stage.Play(sound, Vector3.Zero);
        stage.Music(MusicTrack.Battle);
        Players(stage, true).ShouldBe(2);
        TestScene.RemoveChild(stage);
        Players(stage, true).ShouldBe(0);
        Players(stage, false).ShouldBe(0);
        await new SceneDriver(TestScene).Wait(0.2);
        stage.QueueFree();
    }

    // How many of a stage's players are playing, or else how many still hold a sound.
    private int Players(SoundStage stage, bool playing)
        => stage.GetChildren().Count(child => child switch
        {
            AudioStreamPlayer player => playing ? player.Playing : player.Stream is not null,
            AudioStreamPlayer3D player => playing ? player.Playing : player.Stream is not null,
            _ => false
        });

    private float[] Samples(AudioStreamWav sound)
    {
        byte[] data = sound.Data;
        float[] samples = new float[data.Length / 2];

        for (int index = 0; index < samples.Length; index++)
        {
            samples[index] = BitConverter.ToInt16(data, index * 2) / (float)short.MaxValue;
        }

        return samples;
    }
}
