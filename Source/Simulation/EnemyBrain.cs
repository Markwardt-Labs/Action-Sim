namespace Markwardt.ActionSim;

/// <summary>Thinks and moves for the enemies.</summary>
internal sealed class EnemyBrain(World world)
{
    private readonly float delta = SimTime.Delta;
    private readonly float gravity = 22;
    private readonly float roamTurn = 6;
    private readonly float windupTurn = 4.5f;
    private readonly float strikeTurn = 2.2f;
    private readonly float chargeTurn = 0.5f;
    private readonly float acceleration = 22;
    private readonly float floatSpeed = 3;
    private readonly int landTicks = 14;
    private readonly int downTicks = 40;
    private readonly int toppledTicks = 190;
    private readonly int healTicks = 90;
    private readonly int chaseTicks = SimTime.Ticks(3);
    private readonly float wanderPace = 0.45f;
    private readonly float climb = 0.5f;
    private readonly float haunt = 6;
    private readonly float spillSpread = 1.3f;
    private readonly float spillReach = 0.7f;
    private int busy;
    private int limit;

    /// <summary>Advances every enemy by one tick.</summary>
    public void Step()
    {
        busy = world.Enemies.Count(enemy => enemy.State.Action is EnemyAction.Windup or EnemyAction.Strike);
        limit = 1 + world.Standing.Count();

        for (int index = world.Enemies.Count - 1; index >= 0; index--)
        {
            Enemy enemy = world.Enemies[index];

            if (enemy.State.Action == EnemyAction.Dying && world.Tick >= enemy.State.ActionEnd)
            {
                world.Remove(enemy);
                continue;
            }

            Vector3 root = enemy.State.Position;
            Step(enemy);

            if (enemy.Definition.IsRooted)
            {
                enemy.State.Position = root;
                enemy.Velocity = Vector3.Zero;
            }

            Contain(enemy);
            StateCodec<EnemyState>.Round(enemy.State);
        }
    }

    private void Step(Enemy enemy)
    {
        EnemyState state = enemy.State;
        int tick = world.Tick;

        if (enemy.Revenge > 0 && tick - enemy.HurtTick > 90)
        {
            enemy.Revenge = MathF.Max(0, enemy.Revenge - (4 * delta));
        }

        switch (state.Action)
        {
            case EnemyAction.Spawn:
                if (tick >= state.ActionEnd)
                {
                    Free(enemy, 0);
                }

                break;

            case EnemyAction.Roam:
                Roam(enemy);
                break;

            case EnemyAction.Windup:
                Windup(enemy);
                break;

            case EnemyAction.Strike:
                Strike(enemy);
                break;

            case EnemyAction.Recover:
                Slow(enemy, 0.8f);
                Move(enemy, true);

                if (tick >= state.ActionEnd)
                {
                    Free(enemy, world.Random.Next(16, 50));
                }

                break;

            case EnemyAction.Stagger:
                Slow(enemy, 0.86f);
                Move(enemy, false);

                if (tick >= state.ActionEnd)
                {
                    Free(enemy, world.Random.Next(8, 30));
                }

                break;

            case EnemyAction.Launched:
                Fly(enemy);
                break;

            case EnemyAction.Down:
                Slow(enemy, 0.8f);
                Move(enemy, false);

                if (tick >= state.ActionEnd)
                {
                    enemy.IsToppled = false;
                    enemy.IsSlammed = false;
                    Free(enemy, world.Random.Next(20, 40));
                }

                break;

            case EnemyAction.Dying:
                Slow(enemy, 0.9f);
                Move(enemy, false);
                break;
        }
    }

    private void Free(Enemy enemy, int rest)
    {
        EnemyState state = enemy.State;
        state.Action = EnemyAction.Roam;
        state.ActionStart = world.Tick;
        state.ActionEnd = world.Tick;
        enemy.NextThink = Math.Max(enemy.NextThink, world.Tick + (enemy.IsDesperate ? rest / 2 : rest));
    }

    private Player? Pick(Enemy enemy)
    {
        Player? best = null;
        float bestScore = float.MaxValue;

        foreach (Player player in world.Players)
        {
            if (!player.State.IsAlive)
            {
                continue;
            }

            float score = Heading.FlatDistance(enemy.State.Position, player.State.Position);
            score -= player.Id == enemy.State.Target ? 3 : 0;
            score -= player.Id == enemy.HurtBy && world.Tick - enemy.HurtTick < 240 ? 4 : 0;

            if (score < bestScore)
            {
                bestScore = score;
                best = player;
            }
        }

        return best;
    }

    private void Roam(Enemy enemy)
    {
        EnemyState state = enemy.State;
        EnemyDefinition definition = enemy.Definition;
        Player? target = Pick(enemy);
        state.Target = target?.Id ?? 0;

        if (!definition.IsFoe)
        {
            if (state.Health < state.MaxHealth && world.Tick - enemy.HurtTick > healTicks)
            {
                state.Health = state.MaxHealth;
            }

            if (!definition.IsPlayful)
            {
                Slow(enemy, 0.8f);
                Move(enemy, true);
                return;
            }
        }

        Vector3 path = target is null ? Vector3.Zero : Heading.Flat(target.State.Position - state.Position);
        float distance = path.Length();

        // Behind a fence nobody is overlooked, or the last ones would never find each other.
        if (target is not null && (distance <= definition.Sight || (world.Fence > 0 && definition.IsFoe)))
        {
            enemy.AlertUntil = Math.Max(enemy.AlertUntil, world.Tick + chaseTicks);
        }

        // A monster that has noticed no one and was struck by no one just wanders the plaza.
        if (target is null || world.Tick >= enemy.AlertUntil)
        {
            state.Target = 0;
            Wander(enemy);
            return;
        }

        // Never less than nothing: someone pressing against a monster, or standing right under one that floats, is as close as an attack can ask for, not too close for all of them.
        float gap = MathF.Max(distance - definition.Radius - Tuning.PlayerRadius, 0);
        Vector3 toward = distance > 0.001f ? path / distance : Heading.Forward(state.Yaw);
        Vector3 side = new Vector3(toward.Z, 0, -toward.X) * enemy.StrafeSign;
        bool isBoss = definition.Weight == EnemyWeight.Boss;
        bool mayAttack = isBoss || busy < limit;
        float hold = definition.Range + (mayAttack ? 0 : 2.2f);
        Vector3 wish = gap > hold + 0.4f ? toward + (side * 0.25f)
            : gap < hold * 0.55f ? (toward * -0.7f) + (side * 0.4f)
            : side * 0.45f;

        foreach (Enemy other in world.Enemies)
        {
            if (other == enemy || other.State.Action == EnemyAction.Dying)
            {
                continue;
            }

            Vector3 apart = Heading.Flat(state.Position - other.State.Position);
            float room = apart.Length() - definition.Radius - other.Definition.Radius;

            if (room < 0.9f && apart.LengthSquared() > 0.0001f)
            {
                wish += apart.Normalized() * (0.9f - room);
            }
        }

        Vector3 goal = wish.LimitLength(1) * definition.Speed * (enemy.IsDesperate && isBoss ? 1.25f : 1);
        Vector3 flat = Heading.Flat(enemy.Velocity).MoveToward(goal, acceleration * delta);
        enemy.Velocity = new Vector3(flat.X, enemy.Velocity.Y, flat.Z);
        state.Yaw = Heading.Turn(state.Yaw, Heading.Of(toward), roamTurn * delta);
        Move(enemy, true);

        if (world.Tick < enemy.NextThink)
        {
            return;
        }

        if (world.Random.Next(4) == 0)
        {
            enemy.StrafeSign = -enemy.StrafeSign;
        }

        if (mayAttack && Choose(enemy, gap) is { } attack)
        {
            Begin(enemy, attack);
        }
        else
        {
            enemy.NextThink = world.Tick + world.Random.Next(10, 34);
        }
    }

    private void Wander(Enemy enemy)
    {
        EnemyState state = enemy.State;

        if (world.Tick >= enemy.WanderAt || Heading.FlatDistance(state.Position, enemy.Home) < 0.8f)
        {
            float angle = world.Random.NextSingle() * MathF.Tau;
            float radius = MathF.Sqrt(world.Random.NextSingle()) * (world.Ground.Radius > 0 ? world.Ground.Radius - 3 : haunt);
            enemy.Home = (world.Ground.Radius > 0 ? Vector3.Zero : enemy.Haunt) + new Vector3(MathF.Sin(angle) * radius, 0, MathF.Cos(angle) * radius);
            enemy.WanderAt = world.Tick + world.Random.Next(120, 420);
        }

        Vector3 toward = Heading.Toward(state.Position, enemy.Home, Heading.Forward(state.Yaw));
        Vector3 flat = Heading.Flat(enemy.Velocity).MoveToward(toward * enemy.Definition.Speed * wanderPace, acceleration * delta);
        enemy.Velocity = new Vector3(flat.X, enemy.Velocity.Y, flat.Z);
        state.Yaw = Heading.Turn(state.Yaw, Heading.Of(toward), roamTurn * 0.5f * delta);
        Move(enemy, true);
    }

    private int? Choose(Enemy enemy, float gap)
    {
        IReadOnlyList<EnemyAttackDefinition> attacks = enemy.Definition.Attacks;
        float total = 0;

        for (int index = 0; index < attacks.Count; index++)
        {
            total += Fits(enemy, index, gap) ? attacks[index].Weight : 0;
        }

        if (total <= 0)
        {
            return null;
        }

        float roll = world.Random.NextSingle() * total;

        for (int index = 0; index < attacks.Count; index++)
        {
            if (!Fits(enemy, index, gap))
            {
                continue;
            }

            roll -= attacks[index].Weight;

            if (roll <= 0)
            {
                return index;
            }
        }

        return null;
    }

    private bool Fits(Enemy enemy, int index, float gap)
    {
        EnemyAttackDefinition attack = enemy.Definition.Attacks[index];
        return attack.Weight > 0 && world.Tick >= enemy.ReadyAt[index] && (!attack.IsDesperate || enemy.IsDesperate) && gap >= attack.MinRange && gap <= attack.MaxRange && (attack.Spawns is not { } kind || Room(kind, attack) > 0);
    }

    // How many more of a kind an attack may let out.
    private int Room(EnemyKind kind, EnemyAttackDefinition attack)
        => attack.SpawnCap - world.Enemies.Count(other => other.Definition.Kind == kind && other.State.Action != EnemyAction.Dying);

    private void Begin(Enemy enemy, int index)
    {
        EnemyState state = enemy.State;
        EnemyAttackDefinition attack = enemy.Definition.Attacks[index];
        float haste = enemy.IsDesperate && enemy.Definition.Weight == EnemyWeight.Boss ? 0.6f : 1;
        state.Action = EnemyAction.Windup;
        state.Attack = index;
        state.ActionStart = world.Tick;
        state.ActionEnd = world.Tick + attack.Windup;
        enemy.AttackStart = world.Tick;
        enemy.ReadyAt[index] = world.Tick + attack.Duration + (int)(attack.Cooldown * haste * (0.8f + (world.Random.NextSingle() * 0.4f)));
        busy++;
    }

    private void Windup(Enemy enemy)
    {
        EnemyState state = enemy.State;

        if (enemy.Attack is not { } attack)
        {
            Free(enemy, 20);
            return;
        }

        Player? target = world.FindPlayer(state.Target);
        Slow(enemy, 0.8f);
        Move(enemy, true);

        if (target is not null && world.Tick < state.ActionEnd - 5)
        {
            state.Yaw = Heading.Turn(state.Yaw, Heading.Of(Heading.Toward(state.Position, target.State.Position, Heading.Forward(state.Yaw))), windupTurn * delta);
        }

        if (world.Tick < state.ActionEnd)
        {
            return;
        }

        state.Action = EnemyAction.Strike;
        state.ActionStart = world.Tick;
        state.ActionEnd = world.Tick + attack.Strike;
        enemy.ChargeYaw = state.Yaw;
        enemy.LeapFrom = state.Position;
        enemy.LeapTo = state.Position;
        Vector3 aim = target?.State.Position ?? (state.Position + (Heading.Forward(state.Yaw) * 4));

        if (attack.Style == EnemyAttackStyle.Leap)
        {
            Vector3 toward = Heading.Toward(state.Position, aim, Heading.Forward(state.Yaw));
            Vector3 landing = Heading.Flat(aim) - (toward * (enemy.Definition.Radius + 0.6f));
            Vector3 path = landing - Heading.Flat(state.Position);
            enemy.LeapTo = Reachable(enemy, path.LimitLength(attack.MaxRange + 2));
        }
        else if (attack.Style == EnemyAttackStyle.Blink)
        {
            float angle = world.Random.NextSingle() * MathF.Tau;
            Vector3 away = Heading.Flat(aim) + (new Vector3(MathF.Sin(angle), 0, MathF.Cos(angle)) * (8 + (world.Random.NextSingle() * 3)));
            enemy.LeapTo = world.Ground.Radius > 0 ? away.LimitLength(world.Ground.Radius - 2) : Reachable(enemy, away - Heading.Flat(state.Position));
            enemy.SafeUntil = state.ActionEnd;
        }

        // The strike begins on this very tick: left to the next one, whatever an attack does on its first tick would never happen.
        Strike(enemy);
    }

    private void Strike(Enemy enemy)
    {
        EnemyState state = enemy.State;

        if (enemy.Attack is not { } attack)
        {
            Free(enemy, 20);
            return;
        }

        int time = world.Tick - state.ActionStart;
        Player? target = world.FindPlayer(state.Target);
        Vector3 forward = Heading.Forward(state.Yaw);
        Vector3 toward = target is null ? forward : Heading.Toward(state.Position, target.State.Position, forward);

        switch (attack.Style)
        {
            case EnemyAttackStyle.Charge:
                if (time < attack.MoveTicks)
                {
                    enemy.ChargeYaw = Heading.Turn(enemy.ChargeYaw, Heading.Of(toward), chargeTurn * delta);
                    state.Yaw = enemy.ChargeYaw;
                    enemy.Velocity = Heading.Forward(enemy.ChargeYaw) * attack.MoveSpeed;
                }
                else
                {
                    Slow(enemy, 0.82f);
                }

                Move(enemy, true);
                break;

            case EnemyAttackStyle.Leap:
                if (time <= attack.MoveTicks)
                {
                    (float along, float height) = attack.Flight(time);
                    Vector3 place = enemy.LeapFrom.Lerp(enemy.LeapTo, along);
                    enemy.Velocity = Heading.Flat(enemy.LeapTo - enemy.LeapFrom) / (attack.MoveTicks * delta);
                    float level = Mathf.Lerp(enemy.LeapFrom.Y - enemy.Definition.Hover, enemy.LeapTo.Y, along);
                    state.Position = new Vector3(place.X, level + enemy.Definition.Hover + height, place.Z);
                }
                else
                {
                    enemy.Velocity = Vector3.Zero;
                }

                break;

            case EnemyAttackStyle.Shot:
                state.Yaw = Heading.Turn(state.Yaw, Heading.Of(toward), windupTurn * delta);
                Slow(enemy, 0.8f);
                Move(enemy, true);
                break;

            case EnemyAttackStyle.Blink:
                enemy.Velocity = Vector3.Zero;

                if (time == attack.Strike / 2)
                {
                    state.Position = new Vector3(enemy.LeapTo.X, state.Position.Y - Below(enemy) + enemy.LeapTo.Y, enemy.LeapTo.Z);
                }

                break;

            default:
                state.Yaw = Heading.Turn(state.Yaw, Heading.Of(toward), strikeTurn * delta);
                bool isClose = target is not null && Heading.FlatDistance(state.Position, target.State.Position) < enemy.Definition.Radius + Tuning.PlayerRadius + 0.5f;

                if (time < attack.MoveTicks && !isClose)
                {
                    enemy.Velocity = Heading.Forward(state.Yaw) * attack.MoveSpeed;
                }
                else
                {
                    Slow(enemy, 0.7f);
                }

                Move(enemy, true);
                break;
        }

        foreach (ShotDefinition shot in attack.Shots)
        {
            if (time == shot.Tick)
            {
                Vector3 muzzle = enemy.Center + (Heading.Forward(state.Yaw) * (enemy.Definition.Radius + 0.3f));
                Vector3 aim = target is null ? Heading.Forward(state.Yaw) : target.State.Center - muzzle;
                world.SpawnProjectiles(shot, muzzle, aim, enemy.Id, true, state.Target);
            }
        }

        if (attack.Zone is { } zone && time == attack.ZoneTick)
        {
            Vector3 ground = world.Foot(state.Position);
            world.SpawnZone(zone, ground, enemy.Id, true);
            world.Emit(GameEventKind.Quake, enemy.Id, position: ground);
        }

        if (attack.Spawns is { } kind && time == attack.SpawnTick)
        {
            Spill(enemy, kind, Math.Min(attack.SpawnCount, Room(kind, attack)));
        }

        if (world.Tick >= state.ActionEnd && attack.FollowedBy is { } next)
        {
            Begin(enemy, enemy.Definition.Attacks.TakeWhile(other => other.Name != next).Count());
        }
        else if (world.Tick >= state.ActionEnd)
        {
            state.Action = EnemyAction.Recover;
            state.ActionStart = world.Tick;
            state.ActionEnd = world.Tick + attack.Recover;
        }
    }

    // Lets smaller ones out side by side in front of a large one.
    private void Spill(Enemy enemy, EnemyKind kind, int count)
    {
        for (int index = 0; index < count; index++)
        {
            float turn = (index - ((count - 1) * 0.5f)) * spillSpread;
            Vector3 way = Heading.Forward(enemy.State.Yaw + turn);
            world.SpawnEnemy(kind, enemy.State.Position + (way * (enemy.Definition.Radius + spillReach)));
        }
    }

    private void Fly(Enemy enemy)
    {
        EnemyState state = enemy.State;
        Vector3 velocity = enemy.Velocity;
        velocity.Y -= gravity * delta;
        Vector3 flat = Heading.Flat(velocity) * 0.985f;
        velocity = new Vector3(flat.X, velocity.Y, flat.Z);
        Vector3 position = Carry(enemy, velocity, !enemy.Definition.IsPlayful);
        bool floats = enemy.Definition.Hover > 0;
        float floor = world.Ground.Floor(position with { Y = MathF.Max(position.Y, state.Position.Y) }, climb);

        if (position.Y <= floor)
        {
            position.Y = floor;
            bool isHard = enemy.IsSlammed || enemy.IsToppled || velocity.Y < -11;
            velocity = Vector3.Zero;
            state.Action = isHard ? EnemyAction.Down : EnemyAction.Stagger;
            state.ActionStart = world.Tick;
            state.ActionEnd = world.Tick + (enemy.IsToppled ? toppledTicks : isHard ? downTicks : landTicks);

            if (enemy.IsSlammed || enemy.IsToppled)
            {
                world.Emit(GameEventKind.Quake, enemy.Id, position: position);
            }
        }
        else if (floats && world.Tick >= state.ActionEnd && !enemy.IsSlammed)
        {
            Free(enemy, world.Random.Next(8, 30));
        }

        state.Position = position;
        enemy.Velocity = velocity;
    }

    private void Slow(Enemy enemy, float keep)
        => enemy.Velocity = new Vector3(enemy.Velocity.X * keep, enemy.Velocity.Y, enemy.Velocity.Z * keep);

    // Those that walk fall to the ground, and those that float drift back to their height when nothing holds them down.
    private void Move(Enemy enemy, bool isAble)
    {
        EnemyState state = enemy.State;
        Vector3 velocity = enemy.Velocity;
        float below = Below(enemy);

        if (enemy.Definition.Hover > 0 && isAble)
        {
            velocity.Y = Math.Clamp((below + enemy.Definition.Hover - state.Position.Y) / delta, -floatSpeed, floatSpeed);
        }
        else if (enemy.Definition.Hover > 0)
        {
            velocity.Y = 0;
        }
        else
        {
            velocity.Y = state.Position.Y > below ? velocity.Y - (gravity * delta) : 0;
        }

        bool stands = enemy.Definition.Hover <= 0 && state.Position.Y <= below;
        Vector3 position = Carry(enemy, velocity, isAble || !enemy.Definition.IsPlayful);
        float floor = world.Ground.Floor(position with { Y = MathF.Max(position.Y, state.Position.Y) }, climb);

        // Whoever walks stays on the ground down a slope or a step instead of falling a little with every tick.
        if (position.Y < floor || (stands && position.Y - floor < climb))
        {
            position.Y = floor;
            velocity.Y = 0;
        }

        state.Position = position;
        enemy.Velocity = velocity;
    }

    // A shore that slopes into the water has no edge to stop at, so whoever is careful stays where it was before the step that would drown it.
    private Vector3 Carry(Enemy enemy, Vector3 velocity, bool isCareful)
    {
        Vector3 before = enemy.State.Position;
        Vector3 after = world.Ground.Move(before, before + (velocity * delta), enemy.Definition.Radius, enemy.Definition.Height, climb, isCareful, world.Fence);
        return isCareful && world.Ground.Drowns(before, after) ? before with { Y = after.Y } : after;
    }

    // Out over the water or the mist whoever floats keeps to the height it has.
    private float Below(Enemy enemy)
        => enemy.Definition.Hover > 0 && world.Ground.IsDeep(enemy.State.Position) ? enemy.State.Position.Y - enemy.Definition.Hover : world.Ground.Floor(enemy.State.Position, climb);

    // As far along a way as an enemy can come without ending in the water, in a wall or beyond the fence.
    private Vector3 Reachable(Enemy enemy, Vector3 path)
    {
        Vector3 from = enemy.State.Position with { Y = Below(enemy) };

        if (world.Ground.Radius > 0)
        {
            return from + path;
        }

        for (float share = 1; share > 0.1f; share -= 0.15f)
        {
            Vector3 place = world.Ground.Settle(from + (path * share) + new Vector3(0, 1, 0));
            Vector3 kept = world.Ground.Move(place, place, enemy.Definition.Radius, enemy.Definition.Height, climb, false, world.Fence);

            if (!world.Ground.IsDeep(place) && MathF.Abs(place.Y - from.Y) < 2 && Heading.FlatDistance(place, kept) < 0.3f)
            {
                return kept;
            }
        }

        return from;
    }

    private void Contain(Enemy enemy)
    {
        EnemyState state = enemy.State;
        state.Position = world.Ground.Move(state.Position, state.Position, enemy.Definition.Radius, enemy.Definition.Height, climb, false, world.Fence);
    }
}
