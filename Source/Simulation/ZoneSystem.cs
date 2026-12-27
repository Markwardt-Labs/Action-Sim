namespace Markwardt.LingeringSky;

/// <summary>Runs the zones: bursts, storms, vortices, barriers and the waves that run along the ground.</summary>
internal sealed class ZoneSystem(World world)
{
    private readonly float delta = SimTime.Delta;
    private readonly float chestHeight = 0.9f;
    private readonly float waveHeight = 0.6f;
    private readonly float vortexHeight = 1.1f;
    private readonly int burstDelay = 6;
    private readonly float burstPerDamage = 1f / 40f;
    private readonly float burstLimit = 2.5f;

    /// <summary>Finds the barrier a player stands in.</summary>
    /// <param name="player">The player's entity.</param>
    /// <returns>The barrier, or null.</returns>
    public Zone? DomeOf(int player)
    {
        foreach (Zone zone in world.Zones)
        {
            if (zone.Definition.Kind == ZoneKind.MirrorDome && zone.State.Owner == player && !zone.State.IsHostile && world.Tick < zone.State.EndTick)
            {
                return zone;
            }
        }

        return null;
    }

    /// <summary>Advances every zone by one tick.</summary>
    public void Step()
    {
        int count = world.Zones.Count;

        for (int index = 0; index < count; index++)
        {
            Zone zone = world.Zones[index];

            if (world.Tick < zone.State.EndTick)
            {
                Step(zone);
                StateCodec<ZoneState>.Round(zone.State);
            }
        }
    }

    private void Step(Zone zone)
    {
        ZoneState state = zone.State;
        ZoneDefinition definition = zone.Definition;

        if (definition.FollowsOwner)
        {
            if (world.FindPlayer(state.Owner) is not { State.IsAlive: true } owner)
            {
                state.EndTick = world.Tick;
                return;
            }

            state.Position = owner.State.Position;
        }

        if (definition.Kind == ZoneKind.MirrorDome && zone.Absorbed > 0)
        {
            if (zone.BurstAt == 0)
            {
                zone.BurstAt = world.Tick + burstDelay;
            }
            else if (world.Tick >= zone.BurstAt)
            {
                world.SpawnZone(ZoneKind.MirrorBurst, world.Foot(state.Position), state.Owner, false, MathF.Min(1 + (zone.Absorbed * burstPerDamage), burstLimit));
                state.EndTick = world.Tick;
                return;
            }
        }

        if (definition.PullSpeed > 0)
        {
            Pull(zone);
        }

        if (definition.Hit is not { } hit)
        {
            return;
        }

        if (definition.WaveSpeed > 0)
        {
            Roll(zone, hit);
            return;
        }

        int since = world.Tick - state.StartTick - definition.FirstHit;

        if (definition.FirstHit >= 0 && since >= 0 && since % definition.Interval == 0 && since / definition.Interval < definition.Count)
        {
            Blow(zone, hit);
        }
    }

    private void Blow(Zone zone, HitDefinition hit)
    {
        ZoneState state = zone.State;
        float power = hit.Power * state.Strength / 100f;
        float height = state.Position.Y + chestHeight;

        if (!state.IsHostile)
        {
            Player? owner = world.FindPlayer(state.Owner);

            foreach (Enemy enemy in world.Enemies)
            {
                if (Reaches(zone, hit, enemy.State.Position, enemy.Definition.Radius, enemy.Center.Y - height, enemy.Definition.Height))
                {
                    world.Combat.StrikeEnemy(enemy, hit, power, owner, state.Position, enemy.Center);
                }
            }
        }

        // A vortex only gathers monsters. Everything else a player casts strikes the other players as well.
        if (zone.Definition.PullSpeed > 0)
        {
            return;
        }

        foreach (Player player in world.Players)
        {
            PlayerState victim = player.State;

            if (victim.IsAlive && player.Id != state.Owner && (state.IsHostile || world.AreRivals(world.FindPlayer(state.Owner), player)) && Reaches(zone, hit, victim.Position, Tuning.PlayerRadius, victim.Center.Y - height, Tuning.PlayerHeight))
            {
                world.Combat.StrikePlayer(player, hit, power, state.Owner, state.Position, victim.Center);
            }
        }
    }

    private bool Reaches(Zone zone, HitDefinition hit, Vector3 position, float radius, float above, float height)
        => Heading.FlatDistance(zone.State.Position, position) <= hit.Radius + radius
            && (zone.Definition.IsColumn || MathF.Abs(above) <= hit.Radius + (height * 0.5f));

    // A wave runs outward along the ground and strikes each player it passes once, unless the player is in the air above it.
    private void Roll(Zone zone, HitDefinition hit)
    {
        ZoneState state = zone.State;
        float radius = zone.Definition.WaveSpeed * (world.Tick - state.StartTick) * delta;
        float power = hit.Power * state.Strength / 100f;

        foreach (Player player in world.Players)
        {
            PlayerState victim = player.State;

            if (!victim.IsAlive
                || !state.IsHostile
                || zone.Struck.Contains(player.Id)
                || victim.Position.Y - state.Position.Y > waveHeight
                || MathF.Abs(Heading.FlatDistance(state.Position, victim.Position) - radius) > hit.Radius + Tuning.PlayerRadius)
            {
                continue;
            }

            zone.Struck.Add(player.Id);
            world.Combat.StrikePlayer(player, hit, power, state.Owner, state.Position, victim.Position);
        }
    }

    // A vortex gathers the lighter enemies in its middle and holds them off the ground, where they can do nothing.
    private void Pull(Zone zone)
    {
        ZoneState state = zone.State;
        ZoneDefinition definition = zone.Definition;

        foreach (Enemy enemy in world.Enemies)
        {
            EnemyState pulled = enemy.State;

            if (enemy.Definition.Weight >= EnemyWeight.Heavy
                || !pulled.IsTargetable
                || world.Tick < enemy.SafeUntil
                || Heading.FlatDistance(state.Position, pulled.Position) > definition.Range
                || (pulled.Action is EnemyAction.Windup or EnemyAction.Strike && enemy.Attack is { IsArmored: true }))
            {
                continue;
            }

            float angle = enemy.Id * 2.4f;
            Vector3 goal = state.Position + new Vector3(MathF.Sin(angle) * 0.9f, vortexHeight, MathF.Cos(angle) * 0.9f);
            pulled.Position = pulled.Position.MoveToward(goal, definition.PullSpeed * delta);
            enemy.Velocity = Vector3.Zero;

            if (pulled.Action != EnemyAction.Launched)
            {
                pulled.Action = EnemyAction.Launched;
                pulled.ActionStart = world.Tick;
                pulled.ActionEnd = world.Tick + 20;
            }

            StateCodec<EnemyState>.Round(pulled);
        }
    }
}
