namespace Markwardt.ActionSim;

/// <summary>Plays the sounds and the music, on buses whose loudness the player sets.</summary>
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

        for (int index = 0; index < decks.Length; index++)
        {
            decks[index] = new AudioStreamPlayer { Bus = musicBus, VolumeDb = silent };
            AddChild(decks[index]);
        }

        Apply();
    }

    private readonly ISoundBank bank;
    private readonly ITuneBook tunes;
    private readonly ISettingsStore settings;
    private readonly List<AudioStreamPlayer3D> placed = [];
    private readonly List<AudioStreamPlayer> flat = [];
    private readonly AudioStreamPlayer[] decks = new AudioStreamPlayer[2];
    private readonly StringName musicBus = "Music";
    private readonly StringName effectsBus = "Effects";
    private readonly float silent = -60;
    private readonly float fadeSeconds = 1.2f;
    private MusicTrack playing;
    private int deck;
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
        player.Stream = bank.Get(kind);
        player.Position = place;
        player.VolumeDb = volume;
        player.PitchScale = pitch * (0.93f + (GD.Randf() * 0.14f));
        player.Play();
    }

    /// <summary>Plays a sound that comes from nowhere in particular, such as those of menus.</summary>
    /// <param name="kind">The sound.</param>
    /// <param name="volume">Its loudness in decibels.</param>
    public void Play(SoundKind kind, float volume = 0)
    {
        if (isHushed)
        {
            return;
        }

        AudioStreamPlayer player = flat[nextFlat];
        nextFlat = (nextFlat + 1) % flat.Count;
        player.Stream = bank.Get(kind);
        player.VolumeDb = volume;
        player.Play();
    }

    /// <summary>Changes the music, fading from one piece to the other.</summary>
    /// <param name="track">The piece to play.</param>
    public void Music(MusicTrack track)
    {
        if (isHushed || track == playing)
        {
            return;
        }

        playing = track;
        deck = 1 - deck;
        decks[deck].Stream = tunes.Get(track);

        if (decks[deck].Stream is not null)
        {
            decks[deck].VolumeDb = silent;
            decks[deck].Play();
        }
    }

    /// <summary>Takes over the loudness the player has set.</summary>
    public void Apply()
    {
        AudioServer.SetBusVolumeDb(0, Level(settings.Master));
        AudioServer.SetBusVolumeDb(AudioServer.GetBusIndex(musicBus), Level(settings.Music * 0.7f));
        AudioServer.SetBusVolumeDb(AudioServer.GetBusIndex(effectsBus), Level(settings.Effects));
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        float step = (float)delta * -silent / fadeSeconds;

        for (int index = 0; index < decks.Length; index++)
        {
            bool isOn = index == deck && playing != MusicTrack.None;
            decks[index].VolumeDb = Mathf.MoveToward(decks[index].VolumeDb, isOn ? 0 : silent, step);

            if (!isOn && decks[index].Playing && decks[index].VolumeDb <= silent + 0.5f)
            {
                decks[index].Stop();
            }
        }
    }

    /// <summary>
    /// Stops everything, lets go of the sounds and plays nothing more. The game does this a moment before it ends, since the engine
    /// only lets go of a sound that was stopped once its mixer has come around to it, and reports one it still holds at shutdown as
    /// a leak. A match that goes on during that moment must not start new ones.
    /// </summary>
    public void Hush()
    {
        isHushed = true;
        playing = MusicTrack.None;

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
        => Hush();

    private void Bus(StringName name)
    {
        if (AudioServer.GetBusIndex(name) < 0)
        {
            AudioServer.AddBus();
            AudioServer.SetBusName(AudioServer.BusCount - 1, name);
            AudioServer.SetBusSend(AudioServer.BusCount - 1, "Master");
        }
    }

    private float Level(float share)
        => share <= 0.001f ? -80 : Mathf.LinearToDb(share);
}
