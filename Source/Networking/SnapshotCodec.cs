namespace Markwardt.LingeringSky;

/// <summary>Turns frames into snapshots that only say what changed, and back.</summary>
internal sealed class SnapshotCodec
{
    /// <summary>Tells how many fields an entity of a type has.</summary>
    /// <param name="type">The type.</param>
    /// <returns>The number of fields, or zero for a type that does not exist.</returns>
    public static int FieldCount(EntityType type)
        => type switch
        {
            EntityType.Match => StateCodec<MatchState>.FieldCount,
            EntityType.Player => StateCodec<PlayerState>.FieldCount,
            EntityType.Enemy => StateCodec<EnemyState>.FieldCount,
            EntityType.Projectile => StateCodec<ProjectileState>.FieldCount,
            EntityType.Zone => StateCodec<ZoneState>.FieldCount,
            EntityType.Orb => StateCodec<OrbState>.FieldCount,
            EntityType.Story => StateCodec<StoryState>.FieldCount,
            EntityType.Folk => StateCodec<FolkState>.FieldCount,
            EntityType.Prop => StateCodec<PropState>.FieldCount,
            EntityType.Bout => StateCodec<BoutState>.FieldCount,
            _ => 0
        };

    /// <summary>Writes what differs between two frames.</summary>
    /// <param name="snapshot">The snapshot to write into.</param>
    /// <param name="frame">The frame to tell of.</param>
    /// <param name="baseline">The frame the receiver is known to have.</param>
    /// <param name="owner">The player the receiver controls, who alone is told that player's private state.</param>
    public void Encode(Snapshot snapshot, WorldFrame frame, WorldFrame baseline, int owner)
    {
        foreach ((int id, EntityRecord record) in frame.Entities)
        {
            EntityRecord? known = Known(baseline, id, record.Type);
            int visible = record.Type == EntityType.Player && id != owner ? StateCodec<PlayerState>.PublicCount : record.Values.Length;
            EntityDelta delta = new() { Id = (uint)id, Type = (uint)record.Type };

            for (int index = 0; index < visible; index++)
            {
                int change = unchecked(record.Values[index] - (known?.Values[index] ?? 0));

                if (change != 0)
                {
                    delta.Changed |= 1UL << index;
                    delta.Values.Add(change);
                }
            }

            if (delta.Changed != 0 || known is null)
            {
                snapshot.Entities.Add(delta);
            }
        }

        snapshot.Removed.AddRange(baseline.Entities.Keys.Where(id => !frame.Entities.ContainsKey(id)).Select(id => (uint)id));
    }

    /// <summary>Applies a snapshot to the frame it was measured against.</summary>
    /// <param name="snapshot">The snapshot.</param>
    /// <param name="baseline">The frame it was measured against.</param>
    /// <returns>The frame it tells of, or null when the snapshot makes no sense.</returns>
    public WorldFrame? Decode(Snapshot snapshot, WorldFrame baseline)
    {
        Dictionary<int, EntityRecord> entities = new(baseline.Entities);

        foreach (uint removed in snapshot.Removed)
        {
            entities.Remove((int)removed);
        }

        foreach (EntityDelta delta in snapshot.Entities)
        {
            EntityType type = (EntityType)delta.Type;
            int length = FieldCount(type);

            if (length == 0 || (length < 64 && delta.Changed >> length != 0) || delta.Values.Count != BitOperations.PopCount(delta.Changed))
            {
                return null;
            }

            int[] values = Known(baseline, (int)delta.Id, type)?.Values.ToArray() ?? new int[length];
            int next = 0;

            for (int index = 0; index < length; index++)
            {
                if ((delta.Changed & (1UL << index)) != 0)
                {
                    values[index] = unchecked(values[index] + delta.Values[next++]);
                }
            }

            entities[(int)delta.Id] = new EntityRecord(type, values);
        }

        return new WorldFrame((int)snapshot.Tick, entities);
    }

    private EntityRecord? Known(WorldFrame baseline, int id, EntityType type)
        => baseline.Entities.TryGetValue(id, out EntityRecord? record) && record.Type == type ? record : null;
}
