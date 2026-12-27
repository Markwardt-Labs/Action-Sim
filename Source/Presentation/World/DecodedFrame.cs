namespace Markwardt.LingeringSky;

/// <summary>A frame with its integers read back into states, so that showing it does not read them again for every picture.</summary>
internal sealed class DecodedFrame
{
    /// <summary>Reads a frame.</summary>
    /// <param name="frame">The frame.</param>
    public DecodedFrame(WorldFrame frame)
    {
        Tick = frame.Tick;

        foreach ((int id, EntityRecord record) in frame.Entities)
        {
            switch (record.Type)
            {
                case EntityType.Match:
                    Match = StateCodec<MatchState>.Read(record.Values);
                    break;

                case EntityType.Player:
                    Players[id] = StateCodec<PlayerState>.Read(record.Values);
                    break;

                case EntityType.Enemy:
                    Enemies[id] = StateCodec<EnemyState>.Read(record.Values);
                    break;

                case EntityType.Projectile:
                    Projectiles[id] = StateCodec<ProjectileState>.Read(record.Values);
                    break;

                case EntityType.Zone:
                    Zones[id] = StateCodec<ZoneState>.Read(record.Values);
                    break;

                case EntityType.Orb:
                    Orbs[id] = StateCodec<OrbState>.Read(record.Values);
                    break;

                case EntityType.Bout:
                    Bouts[id] = StateCodec<BoutState>.Read(record.Values);
                    break;

                case EntityType.Story:
                    Story = StateCodec<StoryState>.Read(record.Values);
                    break;

                case EntityType.Prop:
                    Props[id] = StateCodec<PropState>.Read(record.Values);
                    break;

                case EntityType.Folk:
                    Folk[id] = StateCodec<FolkState>.Read(record.Values);
                    break;
            }
        }
    }

    /// <summary>The tick of the frame.</summary>
    public int Tick { get; }

    /// <summary>The state of the match.</summary>
    public MatchState Match { get; } = new();

    /// <summary>The players by entity.</summary>
    public Dictionary<int, PlayerState> Players { get; } = [];

    /// <summary>The enemies by entity.</summary>
    public Dictionary<int, EnemyState> Enemies { get; } = [];

    /// <summary>The projectiles by entity.</summary>
    public Dictionary<int, ProjectileState> Projectiles { get; } = [];

    /// <summary>The zones by entity.</summary>
    public Dictionary<int, ZoneState> Zones { get; } = [];

    /// <summary>The orbs by entity.</summary>
    public Dictionary<int, OrbState> Orbs { get; } = [];

    /// <summary>The bouts of a tournament by entity.</summary>
    public Dictionary<int, BoutState> Bouts { get; } = [];

    /// <summary>The story, or null in a match.</summary>
    public StoryState? Story { get; }

    /// <summary>The people of the story.</summary>
    public Dictionary<int, FolkState> Folk { get; } = [];

    /// <summary>The things of the story.</summary>
    public Dictionary<int, PropState> Props { get; } = [];
}
