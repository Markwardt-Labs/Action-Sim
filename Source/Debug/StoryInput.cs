namespace Markwardt.LingeringSky;

/// <summary>Plays a hero through the story by itself, with what its client knows of it.</summary>
/// <param name="content">The game content.</param>
/// <param name="tool">The tool it takes.</param>
/// <param name="skill">The skill it learns.</param>
internal sealed class StoryInput(IGameContent content, WeaponId tool, SkillId skill) : IInputSource
{
    private readonly Dictionary<int, FolkState> folk = [];
    private readonly Dictionary<int, PropState> props = [];
    private readonly Dictionary<int, EnemyState> foes = [];
    private readonly List<PlayerState> friends = [];
    private StoryPilot? pilot;
    private int readTick = -1;
    private StoryState? story;

    /// <summary>The connection it plays through, once there is one.</summary>
    public GameClient? Client { get; set; }

    /// <summary>What it presses instead of what it would, given its hero, for as long as this gives something, or null to leave it alone.</summary>
    public Func<PlayerState, PlayerInput?>? Instead { get; set; }

    /// <summary>Whether it watches the dramas to their end.</summary>
    public bool IsPatient { get; init; }

    /// <summary>What it is up to.</summary>
    public string Aim => pilot?.Aim ?? "";

    /// <inheritdoc />
    public PlayerInput Sample()
    {
        if (Client is not { Prediction.State: { } self } client)
        {
            return default;
        }

        Read(client);

        if (story is null)
        {
            return default;
        }

        if (story.Shot == ShotId.None && self.Action != PlayerAction.Talk && Instead?.Invoke(self) is { } input)
        {
            return input;
        }

        pilot ??= new StoryPilot(content, client.Ask) { Tool = tool, Skill = skill, IsPatient = IsPatient };
        return pilot.Decide(new StorySight(self, story, folk, props, foes, friends, client.Prediction.Tick));
    }

    private void Read(GameClient client)
    {
        WorldFrame frame = client.Frames.Latest;

        if (frame.Tick == readTick)
        {
            return;
        }

        readTick = frame.Tick;
        folk.Clear();
        props.Clear();
        foes.Clear();
        friends.Clear();

        foreach ((int id, EntityRecord record) in frame.Entities)
        {
            switch (record.Type)
            {
                case EntityType.Story:
                    story = StateCodec<StoryState>.Read(record.Values);
                    break;

                case EntityType.Folk:
                    folk.Add(id, StateCodec<FolkState>.Read(record.Values));
                    break;

                case EntityType.Prop:
                    props.Add(id, StateCodec<PropState>.Read(record.Values));
                    break;

                case EntityType.Enemy:
                    foes.Add(id, StateCodec<EnemyState>.Read(record.Values));
                    break;

                case EntityType.Player when id != client.PlayerId:
                    friends.Add(StateCodec<PlayerState>.Read(record.Values));
                    break;
            }
        }
    }
}
