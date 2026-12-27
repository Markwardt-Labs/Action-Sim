namespace Markwardt.LingeringSky;

/// <summary>
/// What one player is told of the world. In a full arena whatever is far from the player is told less often, and small things that
/// happen there not at all, or the traffic of a host would grow with the square of the players. The people who only live in the town of
/// the story are told of while the player is near enough to see them, and less often from afar. The player's differences are therefore measured against the frames this player was told, not against those of the world.
/// </summary>
/// <param name="world">The world.</param>
/// <param name="player">The player.</param>
internal sealed class PeerView(World world, Player player)
{
    private readonly SortedDictionary<int, WorldFrame> told = [];
    private readonly int historyLength = 90;
    private readonly int crowd = 8;
    private readonly float nearRange = 17;
    private readonly float hearRange = 26;
    private readonly int farInterval = 3;
    private readonly float strollRange = 40;
    private readonly int strollInterval = 6;
    private readonly float hold = 8;
    private WorldFrame last = WorldFrame.Empty;
    private int count;

    private bool IsCrowded => world.Story is null && world.Players.Count > crowd;

    // Whoever looks on is where the one they follow is.
    private Vector3 Focus => player.State.IsWatching && world.FindPlayer(player.Input.Target) is { } followed ? followed.State.Position : player.State.Position;

    /// <summary>Finds a frame the player was told.</summary>
    /// <param name="tick">Its tick.</param>
    /// <returns>The frame, or an empty one when it is too long ago.</returns>
    public WorldFrame Find(int tick)
        => told.GetValueOrDefault(tick) ?? WorldFrame.Empty;

    /// <summary>Picks what the player is told of a frame.</summary>
    /// <param name="frame">Everything there is.</param>
    /// <returns>The frame as the player is told it, in which some things may be as they were a moment before.</returns>
    public WorldFrame Tell(WorldFrame frame)
    {
        count++;
        last = world.Story is { } story ? Sift(frame, story) : IsCrowded ? new WorldFrame(frame.Tick, frame.Entities.ToDictionary(entry => entry.Key, entry => Pick(entry.Key, entry.Value))) : frame;
        told[frame.Tick] = last;

        while (told.Count > historyLength)
        {
            told.Remove(told.Keys.First());
        }

        return last;
    }

    /// <summary>Tells whether the player needs to know that something happened.</summary>
    /// <param name="happening">What happened.</param>
    /// <returns>Whether the player does.</returns>
    public bool Concerns(GameEvent happening)
        => !IsCrowded
            || happening.Source == player.Id
            || happening.Target == player.Id
            || happening.Kind is GameEventKind.Joined or GameEventKind.Left or GameEventKind.Downed or GameEventKind.Defeated or GameEventKind.Revived
            || Heading.FlatDistance(happening.Position, Focus) <= hearRange;

    // Whoever only lives in the town is left out from afar. Who is told of already goes on being so for a few steps more, or somebody at the edge would come and go.
    private WorldFrame Sift(WorldFrame frame, StoryDirector story)
    {
        Dictionary<int, EntityRecord> entities = new(frame.Entities);

        foreach (Folk somebody in story.Folk)
        {
            if (somebody.Reach is not { } reach || !entities.TryGetValue(somebody.Id, out EntityRecord? record))
            {
                continue;
            }

            EntityRecord? known = last.Entities.GetValueOrDefault(somebody.Id);
            float away = Heading.FlatDistance(somebody.State.Position, Focus);

            if (away > reach + (known is null ? 0 : hold))
            {
                entities.Remove(somebody.Id);
            }
            else if (known is not null && away > strollRange && (count + somebody.Id) % strollInterval != 0)
            {
                entities[somebody.Id] = known;
            }
        }

        return new WorldFrame(frame.Tick, entities);
    }

    private EntityRecord Pick(int id, EntityRecord record)
        => (count + id) % farInterval != 0
            && id != player.Id
            && id != player.State.Target
            && last.Entities.TryGetValue(id, out EntityRecord? known)
            && known.Type == record.Type
            && PlaceOf(id, record.Type) is { } place
            && Heading.FlatDistance(place, Focus) > nearRange
            ? known
            : record;

    private Vector3? PlaceOf(int id, EntityType type)
        => type switch
        {
            EntityType.Player => world.FindPlayer(id)?.State.Position,
            EntityType.Enemy => world.FindEnemy(id)?.State.Position,
            _ => null
        };
}
