namespace Markwardt.LingeringSky;

/// <summary>The sounds and the music, which are synthesized rather than loaded.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class SoundTests(Node testScene) : TestClass(testScene)
{
    private readonly SoundBank bank = new();
    private readonly TuneBook tunes = new();
    private readonly Composer composer = new(new Songbook());
    private readonly Songbook songs = new();

    /// <summary>Has all of the music made at once, beside the first tests, since every test hears the same pieces.</summary>
    [SetupAll]
    public void PrepareAll()
    {
        foreach (MusicTrack track in Enum.GetValues<MusicTrack>())
        {
            tunes.Prepare(track);
        }

        foreach (AmbienceKind kind in Enum.GetValues<AmbienceKind>())
        {
            bank.Ambiences.Prepare(kind);
        }
    }

    /// <summary>Every kind of sound is there, can be heard, is like no other, is not flattened against the limit and ends in silence so that it does not click.</summary>
    [Test]
    public void EverySoundIsMade()
    {
        HashSet<string> prints = [];

        foreach (SoundKind kind in Enum.GetValues<SoundKind>())
        {
            string name = kind.ToString();

            (float least, float most) = kind switch
            {
                SoundKind.StepStone or SoundKind.StepWood or SoundKind.StepGrass or SoundKind.StepWet => (0.05f, 0.25f),
                SoundKind.VoiceLow or SoundKind.VoiceMiddle or SoundKind.VoiceHigh or SoundKind.VoiceMask => (0.09f, 0.165f),
                SoundKind.SkyBreak or SoundKind.Fold => (2, 4),
                SoundKind.FerrySong => (6, 9),
                SoundKind.Earthquake => (4, 7),
                _ => (0.04f, 3.5f)
            };

            AudioStreamWav sound = bank.Get(kind);
            bank.Get(kind).ShouldBeSameAs(sound);
            sound.Format.ShouldBe(AudioStreamWav.FormatEnum.Format16Bits, name);
            sound.Stereo.ShouldBeFalse(name);
            sound.LoopMode.ShouldBe(AudioStreamWav.LoopModeEnum.Disabled, name);
            prints.Add(Convert.ToHexString(SHA256.HashData(sound.Data))).ShouldBeTrue(name);
            float[] samples = Samples(sound);
            (samples.Length / (float)sound.MixRate).ShouldBeInRange(least, most, name);
            samples.Max(MathF.Abs).ShouldBeInRange(0.08f, 1, name);
            MathF.Abs(samples[^1]).ShouldBeLessThan(0.02f, name);
            (samples.Count(sample => MathF.Abs(sample) > 0.999f) / (float)samples.Length).ShouldBeLessThan(0.01f, name);
        }
    }

    /// <summary>
    /// Every piece of music and everything that can be heard in a place is made once, is about as loud as the others, loops over its
    /// whole length, and its end runs into its beginning no rougher than it is anywhere else.
    /// </summary>
    [Test]
    public void EverythingLoopsWithoutASeam()
    {
        tunes.Get(MusicTrack.None).ShouldBeNull();
        bank.Ambiences.Get(AmbienceKind.None).ShouldBeNull();
        HashSet<string> prints = [];

        foreach (MusicTrack track in Enum.GetValues<MusicTrack>().Where(track => track != MusicTrack.None))
        {
            AudioStreamWav tune = tunes.Get(track).ShouldNotBeNull(track.ToString());
            tunes.Get(track).ShouldBeSameAs(tune);
            (float seconds, float loudness) = CheckLoop(tune, track.ToString());
            seconds.ShouldBeInRange(track is MusicTrack.Town or MusicTrack.Hollow ? 60 : 20, 95, track.ToString());
            loudness.ShouldBeInRange(0.07f, 0.17f, track.ToString());
            prints.Add(Convert.ToHexString(SHA256.HashData(tune.Data))).ShouldBeTrue(track.ToString());
        }

        foreach (AmbienceKind kind in Enum.GetValues<AmbienceKind>().Where(kind => kind != AmbienceKind.None))
        {
            AudioStreamWav place = bank.Ambiences.Get(kind).ShouldNotBeNull(kind.ToString());
            bank.Ambiences.Get(kind).ShouldBeSameAs(place);
            (float seconds, float loudness) = CheckLoop(place, kind.ToString());
            seconds.ShouldBeInRange(8, 14.1f, kind.ToString());
            loudness.ShouldBeInRange(0.025f, 0.065f, kind.ToString());
            prints.Add(Convert.ToHexString(SHA256.HashData(place.Data))).ShouldBeTrue(kind.ToString());
        }
    }

    /// <summary>The music of the story is the phrase of the box: whole where it is meant to be whole, with holes where something is off, and never finished where nobody can win.</summary>
    [Test]
    public void ThePhraseRunsThroughTheStory()
    {
        int all = songs.Phrase.Notes.Count;

        foreach (MusicTrack track in new[] { MusicTrack.Box, MusicTrack.Town, MusicTrack.Fair, MusicTrack.Departure, MusicTrack.Cars })
        {
            Quoted(track, songs.Phrase, false).InARow.ShouldBe(all, track.ToString());
        }

        foreach (MusicTrack track in new[] { MusicTrack.Breach, MusicTrack.Magpie })
        {
            Quoted(track, songs.Phrase.Driven(), true).InARow.ShouldBe(all, track.ToString());
        }

        Quoted(MusicTrack.Signs, songs.Phrase, false).InARow.ShouldBeLessThan(all);
        Quoted(MusicTrack.Signs, songs.Phrase, false).Together.ShouldBeInRange(all / 2, all - 2);
        Quoted(MusicTrack.Evening, songs.Phrase, false).InARow.ShouldBeLessThan(all / 2);
        Quoted(MusicTrack.Evening, songs.Phrase.From(18), false).InARow.ShouldBe(4);
        Quoted(MusicTrack.Outsiders, songs.Phrase.Driven().Stretched(0.5f), true).InARow.ShouldBe(all - 1);
        Quoted(MusicTrack.Hollow, songs.Phrase, false).InARow.ShouldBeLessThan(4);
        Quoted(MusicTrack.Departure, songs.Homecoming, false).InARow.ShouldBe(songs.Homecoming.Notes.Count);
        Quoted(MusicTrack.Departure, songs.Ferry.Stretched(0.5f), false).InARow.ShouldBe(songs.Ferry.Notes.Count);
    }

    /// <summary>What is written is also what is heard: at every note of the phrase the box rings at its height and not a half step beside it.</summary>
    [Test]
    public void TheBoxPlaysThePhrase()
    {
        float[] samples = Samples(tunes.Get(MusicTrack.Box).ShouldNotBeNull());
        float[] left = [.. samples.Where((_, index) => index % 2 == 0)];
        float beat = composer.Write(MusicTrack.Box).Beat;
        Scale scale = new(74);

        foreach (MelodyNote note in songs.Phrase.Notes)
        {
            float own = Strength(left, (note.Beat * beat) + 0.04f, 0.22f, scale[note.Step]);
            own.ShouldBeGreaterThan(Strength(left, (note.Beat * beat) + 0.04f, 0.22f, scale[note.Step] - 1) * 1.5f, note.ToString());
            own.ShouldBeGreaterThan(Strength(left, (note.Beat * beat) + 0.04f, 0.22f, scale[note.Step] + 1) * 1.5f, note.ToString());
        }
    }

    /// <summary>The ferry song is the same every time, and always breaks off in the middle of the same bar with only a breath after it.</summary>
    [Test]
    public void TheFerrySongBreaksOff()
    {
        AudioStreamWav song = bank.Get(SoundKind.FerrySong);
        new SoundBank().Get(SoundKind.FerrySong).Data.ShouldBe(song.Data);
        ((songs.Ferry.Beats - 1) % 6).ShouldBeInRange(1, 5);

        float[] samples = Samples(song);
        float whole = samples.Length / (float)song.MixRate;
        float beat = (whole - 0.4f) / songs.Ferry.Beats;
        int last = new Scale(79)[songs.Ferry.Notes[^1].Step];
        float held = Strength(samples, songs.Ferry.Notes[^1].Beat * beat, 0.18f, last);
        held.ShouldBeGreaterThan(Strength(samples, songs.Ferry.Notes[^1].Beat * beat, 0.18f, last + 2));
        Strength(samples, whole - 0.3f, 0.18f, last).ShouldBeLessThan(held * 0.15f);
    }

    /// <summary>A piece that nobody has asked for ahead of time does not hold the game up: the stage plays it as soon as it is made. What was prepared begins at once.</summary>
    /// <returns>A task that ends once the engine has let go of the sounds.</returns>
    [Test]
    public async Task MusicIsMadeBesideTheGame()
    {
        SceneDriver driver = new(TestScene);
        TuneBook fresh = new();
        SoundStage stage = new(bank, fresh, new FakeSettings());
        TestScene.AddChild(stage);
        stage.Music(MusicTrack.Town);
        fresh.IsReady(MusicTrack.Town).ShouldBeFalse();
        Players(stage, true).ShouldBe(0);
        (await driver.Until(() => Players(stage, true) == 1, 90)).ShouldBeTrue();

        stage.Prepare(MusicTrack.Box);
        (await driver.Until(() => fresh.IsReady(MusicTrack.Box), 90)).ShouldBeTrue();
        stage.Music(MusicTrack.Box);
        Players(stage, true).ShouldBe(2);
        (await driver.Until(() => Players(stage, true) == 1, 4)).ShouldBeTrue();
        stage.Music(MusicTrack.None);
        (await driver.Until(() => Players(stage, true) == 0, 4)).ShouldBeTrue();

        stage.Hush();
        await driver.Wait(0.2);
        stage.QueueFree();
    }

    /// <summary>Menus, voices and everything else each have a bus of their own, whose loudness the player sets.</summary>
    /// <returns>A task that ends once the engine has let go of the sounds.</returns>
    [Test]
    public async Task EveryKindIsHeardOnItsOwnBus()
    {
        SceneDriver driver = new(TestScene);
        FakeSettings settings = new() { Interface = 0.25f, Ambience = 0.5f, Voices = 0 };
        SoundStage stage = new(bank, tunes, settings);
        TestScene.AddChild(stage);

        foreach ((SoundKind kind, string bus) in new[] { (SoundKind.MenuMove, "Interface"), (SoundKind.VoiceLow, "Voices"), (SoundKind.Hit, "Effects") })
        {
            stage.Play(kind);
            stage.GetChildren().OfType<AudioStreamPlayer>().ShouldContain(player => player.Stream == bank.Get(kind) && player.Bus == bus, kind.ToString());
        }

        AudioServer.GetBusVolumeDb(AudioServer.GetBusIndex("Interface")).ShouldBe(Mathf.LinearToDb(0.25f), 0.01f);
        AudioServer.GetBusVolumeDb(AudioServer.GetBusIndex("Ambience")).ShouldBe(Mathf.LinearToDb(0.5f), 0.01f);
        AudioServer.GetBusVolumeDb(AudioServer.GetBusIndex("Voices")).ShouldBeLessThan(-60);

        settings.IsQuietInBackground = true;
        stage.Notification((int)Node.NotificationApplicationFocusOut);
        AudioServer.IsBusMute(0).ShouldBeTrue();
        stage.Notification((int)Node.NotificationApplicationFocusIn);
        AudioServer.IsBusMute(0).ShouldBeFalse();

        stage.Hush();
        await driver.Wait(0.2);
        stage.QueueFree();
    }

    /// <summary>A stage that was hushed has let go of every sound and starts no new one, so that the engine holds none when the game ends a moment later, and it plays again once it is put back into the tree.</summary>
    /// <returns>A task that ends once the engine has let go of the sounds as well.</returns>
    [Test]
    public async Task AHushedStageStaysSilent()
    {
        // The engine plays on while the test runs, so the longest sound is taken and the music is made beforehand: a short sound would be over by the time a piece of music is written.
        SoundKind sound = Enum.GetValues<SoundKind>().MaxBy(kind => bank.Get(kind).Data.Length);
        tunes.Get(MusicTrack.Calm).ShouldNotBeNull();
        tunes.Get(MusicTrack.Battle).ShouldNotBeNull();
        bank.Ambiences.Get(AmbienceKind.Shore).ShouldNotBeNull();
        SoundStage stage = new(bank, tunes, new FakeSettings());
        TestScene.AddChild(stage);
        stage.Play(sound, Vector3.Zero);
        stage.Play(sound);
        stage.Music(MusicTrack.Calm);
        stage.Ambience(AmbienceKind.Shore);
        Players(stage, true).ShouldBe(4);

        stage.Hush();
        Players(stage, true).ShouldBe(0);
        Players(stage, false).ShouldBe(0);
        stage.Play(sound, Vector3.Zero);
        stage.Play(sound);
        stage.Music(MusicTrack.Battle);
        stage.Ambience(AmbienceKind.Shore);
        Players(stage, true).ShouldBe(0);
        Players(stage, false).ShouldBe(0);

        TestScene.RemoveChild(stage);
        TestScene.AddChild(stage);
        stage.Play(sound, Vector3.Zero);
        stage.Music(MusicTrack.Battle);
        stage.Ambience(AmbienceKind.Shore);
        Players(stage, true).ShouldBe(3);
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

    // How long a loop is and how loud on the whole, once it was looked at.
    private (float Seconds, float Loudness) CheckLoop(AudioStreamWav loop, string name)
    {
        loop.Format.ShouldBe(AudioStreamWav.FormatEnum.Format16Bits, name);
        loop.LoopMode.ShouldBe(AudioStreamWav.LoopModeEnum.Forward, name);
        loop.LoopBegin.ShouldBe(0, name);
        float[] samples = Samples(loop);
        int sides = loop.Stereo ? 2 : 1;
        loop.LoopEnd.ShouldBe(samples.Length / sides, name);
        float highest = 0;
        double sum = 0;

        for (int side = 0; side < sides; side++)
        {
            float seam = MathF.Abs(samples[side] - samples[samples.Length - sides + side]);
            int rougher = 0;

            for (int index = side; index < samples.Length; index += sides)
            {
                highest = MathF.Max(highest, MathF.Abs(samples[index]));
                sum += samples[index] * samples[index];
                rougher += index >= sides && MathF.Abs(samples[index] - samples[index - sides]) >= seam ? 1 : 0;
            }

            (rougher / (float)(samples.Length / sides)).ShouldBeGreaterThan(0.01f, name);
        }

        highest.ShouldBeInRange(0.1f, 0.801f, name);
        return (samples.Length / (float)(sides * loop.MixRate), MathF.Sqrt((float)(sum / samples.Length)));
    }

    // How many notes of a tune are heard from one and the same instrument, in time and in whichever key: from the first one on without a gap, and with gaps.
    private (int InARow, int Together) Quoted(MusicTrack track, Melody tune, bool isMinor)
    {
        int inARow = 0;
        int together = 0;
        Scale scale = new(0, isMinor);

        foreach (IGrouping<Instrument, ScoreNote> part in composer.Write(track).Notes.GroupBy(note => note.Instrument))
        {
            HashSet<(int, int)> heard = [.. part.Select(note => Place(note.Beat, note.Pitch))];

            foreach (ScoreNote first in part)
            {
                float beat = first.Beat - tune.Notes[0].Beat;
                float key = first.Pitch - scale[tune.Notes[0].Step];
                bool[] found = [.. tune.Notes.Select(note => heard.Contains(Place(beat + note.Beat, key + scale[note.Step] + note.Shift)))];
                inARow = Math.Max(inARow, found.TakeWhile(isThere => isThere).Count());
                together = Math.Max(together, found.Count(isThere => isThere));
            }
        }

        return (inARow, together);
    }

    private (int Beat, int Pitch) Place(float beat, float pitch)
        => ((int)MathF.Round(beat * 100), (int)MathF.Round(pitch));

    // How strongly a stretch of sound rings at the height of a note.
    private float Strength(float[] samples, float from, float seconds, int pitch)
    {
        float step = MathF.Tau * 440 * MathF.Pow(2, (pitch - 69) / 12f) / Tape.Rate;
        int start = (int)(from * Tape.Rate);
        int count = Math.Min((int)(seconds * Tape.Rate), samples.Length - start);
        float across = 0;
        float along = 0;

        for (int index = 0; index < count; index++)
        {
            float sample = samples[start + index] * MathF.Sin(MathF.PI * index / count);
            across += sample * MathF.Sin(step * index);
            along += sample * MathF.Cos(step * index);
        }

        return MathF.Sqrt((across * across) + (along * along)) / count;
    }

    private float[] Samples(AudioStreamWav sound)
    {
        ReadOnlySpan<short> data = MemoryMarshal.Cast<byte, short>(sound.Data);
        float[] samples = new float[data.Length];

        for (int index = 0; index < samples.Length; index++)
        {
            samples[index] = data[index] / (float)short.MaxValue;
        }

        return samples;
    }
}
