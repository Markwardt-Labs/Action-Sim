namespace Markwardt.ActionSim;

/// <summary>Reads out of a frame everything that has a body, as a player's motor wants to be told of it.</summary>
internal sealed class BodyReader(IGameContent content)
{
    private readonly float fastestDrift = 40;
    private readonly float longestGap = 0.2f;

    /// <summary>Reads the bodies of a frame.</summary>
    /// <param name="frame">The frame.</param>
    /// <param name="before">An earlier frame, which tells how the bodies move.</param>
    /// <param name="self">The player whose motor asks, who is left out.</param>
    /// <returns>The monsters and the other players.</returns>
    public List<BodyInfo> Read(WorldFrame frame, WorldFrame before, int self)
    {
        List<BodyInfo> bodies = [];
        float seconds = (frame.Tick - before.Tick) * SimTime.Delta;

        foreach ((int id, EntityRecord record) in frame.Entities)
        {
            EntityRecord? earlier = seconds > 0 && seconds < longestGap && before.Entities.TryGetValue(id, out EntityRecord? found) && found.Type == record.Type ? found : null;

            if (record.Type == EntityType.Enemy)
            {
                EnemyState enemy = StateCodec<EnemyState>.Read(record.Values);
                EnemyDefinition definition = content.Enemies[enemy.Kind];
                Vector3 drift = earlier is null ? Vector3.Zero : (enemy.Position - StateCodec<EnemyState>.Read(earlier.Values).Position) / seconds;
                bodies.Add(new BodyInfo(id, BodyKind.Enemy, enemy.Position, definition.Radius, definition.Height, enemy.IsTargetable, enemy.IsTargetable, Steady(drift)));
            }
            else if (record.Type == EntityType.Player && id != self)
            {
                PlayerState other = StateCodec<PlayerState>.Read(record.Values);
                Vector3 drift = earlier is null ? Vector3.Zero : (other.Position - StateCodec<PlayerState>.Read(earlier.Values).Position) / seconds;
                bodies.Add(new BodyInfo(id, BodyKind.Player, other.Position, Tuning.PlayerRadius, Tuning.PlayerHeight, other.IsAlive, other.IsAlive, Steady(drift)));
            }
        }

        return bodies;
    }

    // How far a body really came since the frame before says more than any velocity, but a jump across the plaza is no movement to carry on.
    private Vector3 Steady(Vector3 drift)
        => drift.Length() < fastestDrift ? drift : Vector3.Zero;
}
