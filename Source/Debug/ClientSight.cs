namespace Markwardt.LingeringSky;

/// <summary>What a client without a picture sees of its match, read straight from the newest snapshot. Bots that only fill a match look through it.</summary>
/// <param name="client">The client.</param>
/// <param name="content">The game content.</param>
internal sealed class ClientSight(GameClient client, IGameContent content) : IBattleSight
{
    private readonly List<TargetInfo> targets = [];
    private int readTick = -1;

    /// <inheritdoc />
    public PlayerState? Self => client.Prediction?.State;

    /// <inheritdoc />
    public Vector3 SelfPosition => client.Prediction?.State.Position ?? Vector3.Zero;

    /// <inheritdoc />
    public IReadOnlyList<TargetInfo> Targets
    {
        get
        {
            WorldFrame frame = client.Frames.Latest;

            if (frame.Tick != readTick)
            {
                readTick = frame.Tick;
                targets.Clear();
                Side side = Side.Of(Self?.Side ?? 0);

                foreach ((int id, EntityRecord record) in frame.Entities)
                {
                    if (record.Type == EntityType.Enemy && StateCodec<EnemyState>.Read(record.Values) is { IsTargetable: true } enemy)
                    {
                        EnemyDefinition definition = content.Enemies[enemy.Kind];
                        targets.Add(new TargetInfo(id, false, enemy.Position + new Vector3(0, definition.Height * 0.5f, 0), definition.Height, definition.Name, enemy.Health, enemy.MaxHealth, definition.Bars, definition.IsFoe, IsAttacking: enemy.Action is EnemyAction.Windup or EnemyAction.Strike));
                    }
                    else if (record.Type == EntityType.Player && id != client.PlayerId && StateCodec<PlayerState>.Read(record.Values) is { IsAlive: true } player && side.Opposes(Side.Of(player.Side)))
                    {
                        targets.Add(new TargetInfo(id, true, player.Center, Tuning.PlayerHeight, "", player.Health, player.MaxHealth, 1, false, IsAttacking: player.Action is PlayerAction.Move or PlayerAction.Charge));
                    }
                }
            }

            return targets;
        }
    }
}
