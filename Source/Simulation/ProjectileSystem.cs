namespace Markwardt.LingeringSky;

/// <summary>Flies the projectiles and lets them strike.</summary>
internal sealed class ProjectileSystem(World world)
{
    private readonly float delta = SimTime.Delta;
    private readonly float reflectedSpeed = 1.8f;
    private readonly float reflectedStrength = 2.5f;
    private readonly float reflectedTurn = 4;

    /// <summary>Advances every projectile by one tick.</summary>
    public void Step()
    {
        for (int index = 0; index < world.Projectiles.Count; index++)
        {
            Projectile projectile = world.Projectiles[index];

            if (!projectile.IsSpent)
            {
                Step(projectile);
                StateCodec<ProjectileState>.Round(projectile.State);
            }
        }
    }

    /// <summary>Turns a hostile projectile back on the one who sent it.</summary>
    /// <param name="projectile">The projectile.</param>
    /// <param name="player">The player who turns it.</param>
    public void Reflect(Projectile projectile, Player player)
    {
        ProjectileState state = projectile.State;
        int sender = state.Owner;
        Vector3 back = world.CenterOf(sender) is { } middle ? middle - state.Position : -state.Velocity;
        state.Velocity = (back.LengthSquared() > 0.0001f ? back.Normalized() : Vector3.Up) * state.Velocity.Length() * reflectedSpeed;
        state.IsHostile = false;
        state.IsReflected = true;
        state.Owner = player.Id;
        state.StartTick = world.Tick;
        projectile.Target = sender;
        projectile.Strength = reflectedStrength;
        projectile.Struck.Clear();
        StateCodec<ProjectileState>.Round(state);
        world.Emit(GameEventKind.Reflected, player.Id, sender, position: state.Position);
    }

    /// <summary>Tells whether a projectile could strike a player, who could then send it back.</summary>
    /// <param name="projectile">The projectile.</param>
    /// <param name="player">The player.</param>
    /// <returns>Whether it is still in the air, meant for the player and can be sent back.</returns>
    public bool Threatens(Projectile projectile, Player player)
        => !projectile.IsSpent && projectile.Definition.IsReflectable && IsMeantFor(projectile.State, player);

    private void Step(Projectile projectile)
    {
        ProjectileState state = projectile.State;
        ProjectileDefinition definition = projectile.Definition;

        if (world.Tick - state.StartTick >= definition.Lifetime)
        {
            projectile.IsSpent = true;
            return;
        }

        Vector3 velocity = state.Velocity;
        float speed = velocity.Length();
        float turn = definition.TurnRate * (state.IsReflected ? reflectedTurn : 1) * delta;

        if (speed > 0.01f && turn > 0 && Aim(projectile) is { } point && (point - state.Position).LengthSquared() > 0.01f)
        {
            Vector3 heading = velocity / speed;
            Vector3 wanted = (point - state.Position).Normalized();
            float angle = heading.AngleTo(wanted);
            heading = angle <= turn ? wanted : heading.Slerp(wanted, turn / angle).Normalized();
            velocity = heading * speed;
        }

        Vector3 position = state.Position + (velocity * delta);
        state.Velocity = velocity;
        state.Position = position;

        if (world.Ground.Holds(position, 0.05f) || (world.Ground.Radius > 0 && Heading.Flat(position).Length() > world.Ground.Radius + 3))
        {
            projectile.IsSpent = true;
            return;
        }

        Vector3 from = position - (speed > 0.01f ? velocity / speed * 2 : Vector3.Zero);

        // What a monster sends strikes players. What a player sends strikes monsters and rivals.
        if (!state.IsHostile)
        {
            StrikeEnemies(projectile, from);
        }

        if (!projectile.IsSpent)
        {
            StrikePlayers(projectile, from);
        }
    }

    private bool IsMeantFor(ProjectileState state, Player player)
        => player.Id != state.Owner && (state.IsHostile || world.AreRivals(world.FindPlayer(state.Owner), player));

    private Vector3? Aim(Projectile projectile)
        => projectile.Target == 0 ? null : world.CenterOf(projectile.Target);

    private void StrikePlayers(Projectile projectile, Vector3 from)
    {
        ProjectileState state = projectile.State;
        HitDefinition hit = projectile.Definition.Hit;

        foreach (Player player in world.Players)
        {
            PlayerState victim = player.State;

            if (!victim.IsAlive
                || !IsMeantFor(state, player)
                || projectile.Struck.Contains(player.Id)
                || !world.Combat.Touches(state.Position, hit.Radius, victim.Position, Tuning.PlayerRadius, Tuning.PlayerHeight, out Vector3 contact))
            {
                continue;
            }

            switch (world.Combat.StrikePlayer(player, hit, hit.Power * projectile.Strength, state.Owner, from, contact))
            {
                case StrikeOutcome.Parried or StrikeOutcome.Absorbed when projectile.Definition.IsReflectable:
                    Reflect(projectile, player);
                    return;

                case StrikeOutcome.Evaded:
                    projectile.Struck.Add(player.Id);
                    break;

                case StrikeOutcome.Missed:
                    break;

                case StrikeOutcome.Landed when !state.IsHostile:
                    projectile.Struck.Add(player.Id);

                    if (projectile.Struck.Count > projectile.Definition.Pierce)
                    {
                        projectile.IsSpent = true;
                        return;
                    }

                    break;

                default:
                    projectile.IsSpent = true;
                    return;
            }
        }
    }

    private void StrikeEnemies(Projectile projectile, Vector3 from)
    {
        ProjectileState state = projectile.State;
        HitDefinition hit = projectile.Definition.Hit;
        Player? owner = world.FindPlayer(state.Owner);

        foreach (Enemy enemy in world.Enemies)
        {
            if (projectile.Struck.Contains(enemy.Id)
                || !world.Combat.Touches(state.Position, hit.Radius, enemy.State.Position, enemy.Definition.Radius, enemy.Definition.Height, out Vector3 contact)
                || world.Combat.StrikeEnemy(enemy, hit, hit.Power * projectile.Strength, owner, from, contact) != StrikeOutcome.Landed)
            {
                continue;
            }

            projectile.Struck.Add(enemy.Id);

            if (projectile.Struck.Count > projectile.Definition.Pierce)
            {
                projectile.IsSpent = true;
                return;
            }
        }
    }
}
