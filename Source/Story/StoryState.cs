namespace Markwardt.LingeringSky;

/// <summary>Everything about how far the story is that the network carries.</summary>
internal sealed class StoryState : IEntityState
{
    /// <summary>The stretch being told.</summary>
    public StoryBeat Beat { get; set; }

    /// <summary>The time of day, in hours.</summary>
    public float Hour { get; set; } = 9;

    /// <summary>The state the place is in.</summary>
    public TownMood Mood { get; set; }

    /// <summary>What is off or has changed.</summary>
    public Signs Signs { get; set; }

    /// <summary>What the party is asked to do.</summary>
    public ObjectiveId Objective { get; set; }

    /// <summary>When it was asked to.</summary>
    public int ObjectiveStart { get; set; }

    /// <summary>How much of it is done.</summary>
    public int Count { get; set; }

    /// <summary>How much of it there is to do, or zero when it cannot be counted.</summary>
    public int Goal { get; set; }

    /// <summary>Where to go for it.</summary>
    public Vector3 Marker { get; set; }

    /// <summary>Whether that is shown.</summary>
    public bool HasMarker { get; set; }

    /// <summary>The course the camera takes by itself, or none.</summary>
    public ShotId Shot { get; set; }

    /// <summary>When it began.</summary>
    public int ShotStart { get; set; }

    /// <summary>The words shown over the picture, or none.</summary>
    public TitleId Title { get; set; }

    /// <summary>When they appeared.</summary>
    public int TitleStart { get; set; }

    /// <summary>What a hero is being taught, or nothing.</summary>
    public HintId Hint { get; set; }

    /// <summary>The music.</summary>
    public MusicTrack Track { get; set; }

    /// <summary>What can be heard below it.</summary>
    public AmbienceKind Ambience { get; set; }

    /// <summary>When the picture goes dark, or zero.</summary>
    public int DarkFrom { get; set; }

    /// <summary>When it comes back, or zero while it stays dark.</summary>
    public int DarkUntil { get; set; }

    /// <summary>The great foe whose health is shown, or zero.</summary>
    public int Boss { get; set; }

    /// <summary>Whether heroes strike each other, which they only do at play.</summary>
    public bool IsDuel { get; set; }

    /// <summary>The color of the train, as a place in the list of them.</summary>
    public int TrainColor { get; set; }

    /// <summary>The name of the train, as a place in the list of them. The first is no name yet.</summary>
    public int TrainName { get; set; }

    /// <summary>The place the party is in.</summary>
    public SceneId Scene { get; set; }

    /// <summary>When the party last came to another place or began another stretch.</summary>
    public int SceneStart { get; set; }

    /// <summary>Whether the heroes are out of the picture, because they are inside something that is shown from outside.</summary>
    public bool IsHidden { get; set; }

    /// <summary>Whether the party still gathers and makes its heroes, before anything of the story has been told.</summary>
    public bool IsGathering { get; set; }

    /// <summary>Which players are still making their heroes: one bit for each place in the party.</summary>
    public int Designing { get; set; }

    /// <summary>When the story begins, now that everybody who has gathered is ready, or zero.</summary>
    public int GatheredAt { get; set; }

    /// <inheritdoc />
    public void Pass(FieldStream stream)
    {
        Beat = (StoryBeat)stream.Whole((int)Beat);
        Hour = stream.Fraction(Hour, 60);
        Mood = (TownMood)stream.Whole((int)Mood);
        Signs = (Signs)stream.Whole((int)Signs);
        Objective = (ObjectiveId)stream.Whole((int)Objective);
        ObjectiveStart = stream.Whole(ObjectiveStart);
        Count = stream.Whole(Count);
        Goal = stream.Whole(Goal);
        Marker = stream.Vector(Marker, 16);
        HasMarker = stream.Truth(HasMarker);
        Shot = (ShotId)stream.Whole((int)Shot);
        ShotStart = stream.Whole(ShotStart);
        Title = (TitleId)stream.Whole((int)Title);
        TitleStart = stream.Whole(TitleStart);
        Hint = (HintId)stream.Whole((int)Hint);
        Track = (MusicTrack)stream.Whole((int)Track);
        Ambience = (AmbienceKind)stream.Whole((int)Ambience);
        DarkFrom = stream.Whole(DarkFrom);
        DarkUntil = stream.Whole(DarkUntil);
        Boss = stream.Whole(Boss);
        IsDuel = stream.Truth(IsDuel);
        TrainColor = stream.Whole(TrainColor);
        TrainName = stream.Whole(TrainName);
        Scene = (SceneId)stream.Whole((int)Scene);
        SceneStart = stream.Whole(SceneStart);
        IsHidden = stream.Truth(IsHidden);
        IsGathering = stream.Truth(IsGathering);
        Designing = stream.Whole(Designing);
        GatheredAt = stream.Whole(GatheredAt);
    }

    /// <summary>Copies the state.</summary>
    /// <returns>A copy that shares nothing with this one.</returns>
    public StoryState Clone()
        => (StoryState)MemberwiseClone();

    /// <summary>Tells whether a player still makes their hero.</summary>
    /// <param name="player">The player's entity.</param>
    /// <returns>Whether they do.</returns>
    public bool IsDesigning(int player)
        => (Designing & Place(player)) != 0;

    /// <summary>Notes whether a player still makes their hero.</summary>
    /// <param name="player">The player's entity.</param>
    /// <param name="isDesigning">Whether they do.</param>
    public void Design(int player, bool isDesigning)
        => Designing = isDesigning ? Designing | Place(player) : Designing & ~Place(player);

    /// <summary>Tells how dark the picture is.</summary>
    /// <param name="tick">The tick, with its fraction.</param>
    /// <param name="fade">How many ticks it takes to go dark or to come back.</param>
    /// <returns>From nothing at zero to black at one.</returns>
    public float Darkness(float tick, float fade)
        => DarkFrom == 0 ? 0 : MathF.Min(Math.Clamp((tick - DarkFrom) / fade, 0, 1), DarkUntil == 0 ? 1 : Math.Clamp((DarkUntil + fade - tick) / fade, 0, 1));

    private int Place(int player)
        => 1 << (player - World.FirstPlayerId);
}
