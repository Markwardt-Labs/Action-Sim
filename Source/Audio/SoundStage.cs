namespace Markwardt.LingeringSky;

/// <summary>Plays the sounds, the music and what can be heard all the time in a place, on buses whose loudness the player sets.</summary>
internal sealed partial class SoundStage : Node
{
    /// <summary>Builds the players.</summary>
    /// <param name="bank">The sounds.</param>
    /// <param name="tunes">The music.</param>
    /// <param name="settings">What the player has set.</param>
    public SoundStage(ISoundBank bank, ITuneBook tunes, ISettingsStore settings)
    {
        this.bank = bank;
        this.tunes = tunes;
        this.settings = settings;
        Bus(musicBus);
        Bus(effectsBus);
        Bus(ambienceBus);
        Bus(interfaceBus);
        Bus(voiceBus);

        for (int index = 0; index < 26; index++)
        {
            AudioStreamPlayer3D player = new() { Bus = effectsBus, UnitSize = 11, MaxDistance = 90, AttenuationModel = AudioStreamPlayer3D.AttenuationModelEnum.InverseDistance };
            placed.Add(player);
            AddChild(player);
        }

        for (int index = 0; index < 6; index++)
        {
            AudioStreamPlayer player = new() { Bus = effectsBus };
            flat.Add(player);
            AddChild(player);
        }

        music = new Decks<MusicTrack>(this, tunes, musicBus, 1.2f);
        ambience = new Decks<AmbienceKind>(this, bank.Ambiences, ambienceBus, 3);
        Apply();
    }

    private readonly ISoundBank bank;
    private readonly ITuneBook tunes;
    private readonly ISettingsStore settings;
    private readonly List<AudioStreamPlayer3D> placed = [];
    private readonly List<AudioStreamPlayer> flat = [];
    private readonly Decks<MusicTrack> music;
    private readonly Decks<AmbienceKind> ambience;
    private readonly StringName musicBus = "Music";
    private readonly StringName effectsBus = "Effects";
    private readonly StringName ambienceBus = "Ambience";
    private readonly StringName interfaceBus = "Interface";
    private readonly StringName voiceBus = "Voices";
    private int nextPlaced;
    private int nextFlat;
    private bool isHushed;

    /// <summary>Plays a sound somewhere in the world, never twice quite the same.</summary>
    /// <param name="kind">The sound.</param>
    /// <param name="place">Where.</param>
    /// <param name="volume">Its loudness in decibels.</param>
    /// <param name="pitch">How much higher or lower than usual it sounds.</param>
    public void Play(SoundKind kind, Vector3 place, float volume = 0, float pitch = 1)
    {
        if (isHushed)
        {
            return;
        }

        AudioStreamPlayer3D player = placed[nextPlaced];
        nextPlaced = (nextPlaced + 1) % placed.Count;
        player.Bus = BusOf(kind);
        player.Stream = bank.Get(kind);
        player.Position = place;
        player.VolumeDb = volume;
        player.PitchScale = pitch * (0.93f + (GD.Randf() * 0.14f));
        player.Play();
    }

    /// <summary>Plays a sound that comes from nowhere in particular, such as those of menus.</summary>
    /// <param name="kind">The sound.</param>
    /// <param name="volume">Its loudness in decibels.</param>
    /// <param name="pitch">A factor on its pitch.</param>
    public void Play(SoundKind kind, float volume = 0, float pitch = 1)
    {
        if (isHushed)
        {
            return;
        }

        AudioStreamPlayer player = flat[nextFlat];
        nextFlat = (nextFlat + 1) % flat.Count;
        player.Bus = BusOf(kind);
        player.Stream = bank.Get(kind);
        player.VolumeDb = volume;
        player.PitchScale = pitch;
        player.Play();
    }

    /// <summary>Changes the music, fading from one piece to the other. A piece that is not made yet begins a moment later instead of holding the game up.</summary>
    /// <param name="track">The piece to play.</param>
    public void Music(MusicTrack track)
    {
        if (!isHushed)
        {
            music.Turn(track);
        }
    }

    /// <summary>Changes what can be heard all the time, fading slowly from one place to the other.</summary>
    /// <param name="kind">What to hear.</param>
    public void Ambience(AmbienceKind kind)
    {
        if (!isHushed)
        {
            ambience.Turn(kind);
        }
    }

    /// <summary>Has a piece of music made beside the game, so that it can begin at once when its moment comes.</summary>
    /// <param name="track">The piece.</param>
    public void Prepare(MusicTrack track)
        => tunes.Prepare(track);

    /// <summary>Has what can be heard in a place made beside the game, so that it can begin at once when somebody gets there.</summary>
    /// <param name="kind">What can be heard there.</param>
    public void Prepare(AmbienceKind kind)
        => bank.Ambiences.Prepare(kind);

    /// <summary>Takes over a piece of music once it is made, so that turning to it costs nothing when its moment comes.</summary>
    /// <param name="track">The piece.</param>
    /// <returns>Whether it is there.</returns>
    public bool Fetch(MusicTrack track)
        => Fetch(tunes, track);

    /// <summary>Takes over what can be heard in a place once it is made, so that turning to it costs nothing when somebody gets there.</summary>
    /// <param name="kind">What can be heard there.</param>
    /// <returns>Whether it is there.</returns>
    public bool Fetch(AmbienceKind kind)
        => Fetch(bank.Ambiences, kind);

    /// <summary>Takes over the loudness the player has set.</summary>
    public void Apply()
    {
        AudioServer.SetBusVolumeDb(0, Level(settings.Master));
        AudioServer.SetBusVolumeDb(AudioServer.GetBusIndex(musicBus), Level(settings.Music * 0.7f));
        AudioServer.SetBusVolumeDb(AudioServer.GetBusIndex(effectsBus), Level(settings.Effects));
        AudioServer.SetBusVolumeDb(AudioServer.GetBusIndex(ambienceBus), Level(settings.Ambience));
        AudioServer.SetBusVolumeDb(AudioServer.GetBusIndex(interfaceBus), Level(settings.Interface));
        AudioServer.SetBusVolumeDb(AudioServer.GetBusIndex(voiceBus), Level(settings.Voices));
    }

    /// <inheritdoc />
    public override void _Notification(int what)
    {
        // The whole game falls silent, not only one kind of sound, so it is the bus everything goes through that is muted.
        if (what == NotificationApplicationFocusOut)
        {
            AudioServer.SetBusMute(0, settings.IsQuietInBackground);
        }
        else if (what == NotificationApplicationFocusIn)
        {
            AudioServer.SetBusMute(0, false);
        }
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        music.Pass((float)delta);
        ambience.Pass((float)delta);
    }

    /// <summary>
    /// Stops everything, lets go of the sounds and plays nothing more. The game does this a moment before it ends, since the engine
    /// only lets go of a sound that was stopped once its mixer has come around to it, and reports one it still holds at shutdown as
    /// a leak. A match that goes on during that moment must not start new ones.
    /// </summary>
    public void Hush()
    {
        isHushed = true;
        music.Hush();
        ambience.Hush();

        foreach (Node child in GetChildren())
        {
            switch (child)
            {
                case AudioStreamPlayer player:
                    player.Stop();
                    player.Stream = null;
                    break;

                case AudioStreamPlayer3D player:
                    player.Stop();
                    player.Stream = null;
                    break;
            }
        }
    }

    /// <inheritdoc />
    public override void _EnterTree()
        => isHushed = false;

    /// <inheritdoc />
    public override void _ExitTree()
    {
        AudioServer.SetBusMute(0, false);
        Hush();
    }

    private void Bus(StringName name)
    {
        if (AudioServer.GetBusIndex(name) < 0)
        {
            AudioServer.AddBus();
            AudioServer.SetBusName(AudioServer.BusCount - 1, name);
            AudioServer.SetBusSend(AudioServer.BusCount - 1, "Master");
        }
    }

    private bool Fetch<T>(ILoopBook<T> book, T kind)
        where T : struct, Enum
    {
        if (!book.IsReady(kind))
        {
            return false;
        }

        book.Get(kind);
        return true;
    }

    private StringName BusOf(SoundKind kind)
        => kind switch
        {
            SoundKind.MenuMove or SoundKind.MenuConfirm or SoundKind.MenuDeny or SoundKind.TalkNext => interfaceBus,
            SoundKind.VoiceLow or SoundKind.VoiceMiddle or SoundKind.VoiceHigh or SoundKind.VoiceMask => voiceBus,
            _ => effectsBus
        };

    private float Level(float share)
        => share <= 0.001f ? -80 : Mathf.LinearToDb(share);
}
