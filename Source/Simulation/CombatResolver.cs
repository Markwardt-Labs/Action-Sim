namespace Markwardt.LingeringSky;

/// <summary>Decides which blows land and what they do to those they land on.</summary>
internal sealed class CombatResolver(World world)
{
    private readonly float juggleLift = 3;
    private readonly float revengeLimit = 10;
    private readonly int revengeSafeTicks = 50;
    private readonly int braceTicks = SimTime.Ticks(5);
    private readonly int riseTicks = 30;
    private readonly int recoilTicks = 44;
    private readonly int alertTicks = SimTime.Ticks(8);
    private readonly float guardArc = -0.25f;
    private readonly float frontArc = 0.2f;
    private readonly List<(Player Striker, Player Rival, MoveDefinition Move, HitDefinition Hit, float Power, Vector3 From, Vector3 Contact)> blows = [];

    /// <summary>Tests whether a ball touches an upright body.</summary>
    /// <param name="middle">The middle of the ball.</param>
    /// <param name="radius">The radius of the ball.</param>
    /// <param name="foot">Where the body stands.</param>
    /// <param name="bodyRadius">The radius of the body.</param>
    /// <param name="bodyHeight">The height of the body.</param>
    /// <param name="contact">Where on the body the ball touches it.</param>
    /// <returns>Whether they touch.</returns>
    public bool Touches(Vector3 middle, float radius, Vector3 foot, float bodyRadius, float bodyHeight, out Vector3 contact)
    {
        float low = foot.Y + MathF.Min(bodyRadius, bodyHeight * 0.5f);
        float high = foot.Y + MathF.Max(bodyHeight - bodyRadius, bodyHeight * 0.5f);
        Vector3 nearest = new(foot.X, Math.Clamp(middle.Y, low, high), foot.Z);
        contact = nearest.MoveToward(middle, bodyRadius);
        return middle.DistanceTo(nearest) <= radius + bodyRadius;
    }

    /// <summary>Tests whether a blow reaches an upright body from where the attacker stands.</summary>
    /// <param name="attacker">Where the attacker stands.</param>
    /// <param name="yaw">Where it faces.</param>
    /// <param name="hit">The blow.</param>
    /// <param name="foot">Where the body stands.</param>
    /// <param name="bodyRadius">The radius of the body.</param>
    /// <param name="bodyHeight">The height of the body.</param>
    /// <param name="contact">Where on the body it lands.</param>
    /// <returns>Whether it does.</returns>
    public bool Reaches(Vector3 attacker, float yaw, HitDefinition hit, Vector3 foot, float bodyRadius, float bodyHeight, out Vector3 contact)
    {
        Vector3 forward = Heading.Forward(yaw);

        if (!Touches(attacker + (forward * hit.Reach) + new Vector3(0, hit.Height, 0), hit.Radius, foot, bodyRadius, bodyHeight, out contact))
        {
            return false;
        }

        // A body that stands beside the slice still sticks into it with its side, the more of it the closer it is.
        Vector3 way = Heading.Flat(foot - attacker);
        float distance = way.Length();
        return hit.Spread >= 180 || distance <= bodyRadius || way.AngleTo(forward) - MathF.Asin(bodyRadius / distance) <= Mathf.DegToRad(hit.Spread);
    }

    /// <summary>Lets every attack under way strike whatever it reaches.</summary>
    public void Step()
    {
        foreach (Player player in world.Players)
        {
            if (player.State.Action == PlayerAction.Move)
            {
                Swing(player);
            }
        }

        // Between players every blow of a tick is found before the first one takes effect: two who strike each other at once both land, whoever joined first.
        foreach ((Player striker, Player rival, MoveDefinition move, HitDefinition hit, float power, Vector3 from, Vector3 contact) in blows)
        {
            // A blow that meets a fresh guard throws the one who struck it back, which is the opening a counter is made for.
            if (StrikePlayer(rival, hit, power, striker.Id, from, contact) == StrikeOutcome.Parried && move.SafeTicks == 0 && striker.State.IsAlive)
            {
                Recoil(striker.State, Heading.Toward(rival.State.Position, from, -Heading.Forward(striker.State.Yaw)));
            }
        }

        blows.Clear();

        foreach (Enemy enemy in world.Enemies)
        {
            if (enemy.State.Action == EnemyAction.Strike && enemy.Attack is { } attack)
            {
                Swing(enemy, attack);
            }
        }
    }

    /// <summary>Lets a blow fall on an enemy.</summary>
    /// <param name="enemy">The enemy.</param>
    /// <param name="hit">The blow.</param>
    /// <param name="power">The damage before the enemy's defenses.</param>
    /// <param name="attacker">The player the blow comes from, or null.</param>
    /// <param name="from">Where the blow comes from.</param>
    /// <param name="contact">Where it touches the enemy.</param>
    /// <returns>What came of it.</returns>
    public StrikeOutcome StrikeEnemy(Enemy enemy, HitDefinition hit, float power, Player? attacker, Vector3 from, Vector3 contact)
    {
        EnemyState state = enemy.State;
        EnemyDefinition definition = enemy.Definition;

        if (!state.IsTargetable || world.Tick < enemy.SafeUntil)
        {
            return StrikeOutcome.Missed;
        }

        HitFlags flags = hit.Flags;
        bool isReaction = flags.HasFlag(HitFlags.Reaction);
        bool isFinisher = flags.HasFlag(HitFlags.Finisher);
        bool isMagic = flags.HasFlag(HitFlags.Magic);
        bool isHelpless = state.Action is EnemyAction.Stagger or EnemyAction.Launched or EnemyAction.Down;
        Vector3 toward = Heading.Toward(state.Position, from, Heading.Forward(state.Yaw));
        bool isParried = definition.Parry > 0 && state.Action == EnemyAction.Roam && !isMagic && !isReaction && Heading.Forward(state.Yaw).Dot(toward) > frontArc && world.Random.NextSingle() < definition.Parry;
        bool isDeflected = definition.FrontArmor < 1 && !enemy.IsToppled && !isHelpless && !isMagic && !isReaction && Heading.Forward(state.Yaw).Dot(toward) > frontArc;
        float scale = !isDeflected ? 1 : isFinisher ? (definition.FrontArmor + 1) * 0.5f : definition.FrontArmor;
        int damage = power > 0 && !isParried ? Math.Max(1, (int)MathF.Round(power * scale)) : 0;

        // A boss only falls to a finisher, to magic or to a reaction, and the training post never falls.
        if ((definition.Weight == EnemyWeight.Boss && !(isFinisher || isMagic || isReaction)) || !definition.IsFoe || definition.IsUnbeatable)
        {
            damage = Math.Min(damage, state.Health - 1);
        }

        damage = Math.Min(damage, state.Health);
        state.Health -= damage;
        enemy.HurtTick = world.Tick;
        enemy.HurtBy = attacker?.Id ?? 0;
        enemy.AlertUntil = world.Tick + alertTicks;

        if (attacker is not null)
        {
            attacker.State.FoughtTick = world.Tick;
            enemy.DamageBy[attacker.Id] = enemy.DamageBy.GetValueOrDefault(attacker.Id) + damage;
            Credit(attacker, damage, flags);
        }

        world.Emit(isDeflected || isParried ? GameEventKind.Deflected : GameEventKind.Hit, attacker?.Id ?? 0, enemy.Id, damage, (int)flags, contact);

        if (state.Health <= 0)
        {
            Fell(enemy, attacker);
        }
        else if (!isParried)
        {
            Shake(enemy, hit, -toward, isHelpless, isDeflected);
        }

        StateCodec<EnemyState>.Round(state);
        return StrikeOutcome.Landed;
    }

    /// <summary>Lets a blow fall on a player.</summary>
    /// <param name="player">The player.</param>
    /// <param name="hit">The blow.</param>
    /// <param name="power">The damage before the player's defenses. A blow from another player only does a share of it.</param>
    /// <param name="source">The entity the blow comes from: a monster or another player.</param>
    /// <param name="from">Where the blow comes from.</param>
    /// <param name="contact">Where it touches the player.</param>
    /// <returns>What came of it.</returns>
    public StrikeOutcome StrikePlayer(Player player, HitDefinition hit, float power, int source, Vector3 from, Vector3 contact)
    {
        PlayerState state = player.State;

        if (!state.IsAlive)
        {
            return StrikeOutcome.Missed;
        }

        Player? rival = world.FindPlayer(source);
        state.FoughtTick = world.Tick;

        if (rival is not null)
        {
            rival.State.FoughtTick = world.Tick;
        }

        if (world.Tick < state.SafeUntil)
        {
            if (state.Action is PlayerAction.Dodge or PlayerAction.Slide or PlayerAction.Move)
            {
                world.Emit(GameEventKind.Evaded, source, player.Id, position: contact);
            }

            return StrikeOutcome.Evaded;
        }

        HitFlags flags = hit.Flags;
        bool isBlockable = !flags.HasFlag(HitFlags.Unblockable);
        power *= world.Story is { IsHarmless: true } ? 0 : rival is null ? 1 : Tuning.RivalHarm;

        if (isBlockable && world.Fields.DomeOf(player.Id) is { } dome)
        {
            dome.Absorbed += (int)MathF.Ceiling(power);
            world.Emit(GameEventKind.Reflected, player.Id, source, position: contact);
            return StrikeOutcome.Absorbed;
        }

        Vector3 toward = Heading.Toward(state.Position, from, Heading.Forward(state.Yaw));
        bool isBroken = false;

        if (isBlockable && state.IsGuarding && Heading.Forward(state.Yaw).Dot(toward) > guardArc)
        {
            bool isFresh = state.Param == (int)GuardStance.Ready && world.Tick - state.ActionStart < Tuning.GuardFreshTicks;
            int strength = world.Content.Weapons[state.Wielded].GuardOf(state);
            int wear = state.WearAt(world.Tick) + (isFresh ? 0 : Toll(state, power));

            if (wear < strength)
            {
                state.GuardedTick = world.Tick;
                state.Velocity = -toward * (isFresh ? 2.5f : 3.5f);

                if (!isFresh)
                {
                    state.WearGuard(wear, world.Tick + Tuning.GuardPauseTicks);
                }

                StateCodec<PlayerState>.Round(state);
                world.Emit(GameEventKind.Guarded, source, player.Id, isFresh ? 1 : 0, position: contact);
                return isFresh ? StrikeOutcome.Parried : StrikeOutcome.Guarded;
            }

            isBroken = true;
            state.GuardedTick = 0;
            state.WearGuard(strength, world.Tick + Tuning.GuardPauseTicks);
            world.Emit(GameEventKind.GuardBroken, source, player.Id, position: contact);
        }
        else if (state.Action == PlayerAction.Guard)
        {
            state.WearGuard(state.WearAt(world.Tick), world.Tick);
        }

        int damage = Math.Min(state.Health, power > 0 ? Math.Max(1, (int)MathF.Round(power * world.Content.Forms[state.Form].HarmScale * (state.Wears(CharmId.GlassChip) ? Tuning.ChipHarm : 1))) : 0);
        state.Health -= damage;
        state.HurtBy = source;
        world.Emit(GameEventKind.Hit, source, player.Id, damage, (int)flags, contact);

        if (rival is not null)
        {
            Credit(rival, damage, flags);
        }

        if (state.Health <= 0)
        {
            Fell(player, source, rival);
            return StrikeOutcome.Landed;
        }

        if ((hit.Stun <= 0 && !isBroken) || (IsBraced(state) && (flags & (HitFlags.Tumble | HitFlags.Launch | HitFlags.Slam)) == 0))
        {
            return StrikeOutcome.Landed;
        }

        state.Gliding = false;
        state.Buffered = BufferedKind.None;
        state.ComboStep = 0;
        state.Param = isBroken ? 1 : 0;
        state.ActionStart = world.Tick;

        if ((flags & (HitFlags.Tumble | HitFlags.Launch | HitFlags.Slam)) != 0 || !state.Grounded)
        {
            state.Action = PlayerAction.Tumble;
            state.ActionEnd = world.Tick;
            state.Velocity = (-toward * hit.Push) + (Vector3.Up * (flags.HasFlag(HitFlags.Slam) ? hit.Lift : MathF.Max(hit.Lift, 5)));
            state.Grounded = state.Grounded && state.Velocity.Y <= 0;
        }
        else
        {
            state.Action = PlayerAction.Flinch;
            state.ActionEnd = world.Tick + Math.Max(rival is null ? hit.Stun : Math.Min(hit.Stun, Tuning.RivalStun), isBroken ? Tuning.GuardBreakStun : 0);
            state.Velocity = -toward * hit.Push;
        }

        StateCodec<PlayerState>.Round(state);
        return StrikeOutcome.Landed;
    }

    /// <summary>Brings a fallen player back, at a place away from everyone who is after them.</summary>
    /// <param name="player">The player.</param>
    public void Respawn(Player player)
    {
        PlayerState state = player.State;

        if (state.IsAlive)
        {
            return;
        }

        state.Position = world.Director.Rise(player);
        state.Yaw = Heading.Of(-state.Position);
        state.Velocity = Vector3.Zero;
        state.Grounded = true;
        state.Action = PlayerAction.Down;
        state.Param = 1;
        state.ActionStart = world.Tick;
        state.ActionEnd = world.Tick + riseTicks;
        state.Health = state.MaxHealth;
        state.Magic = Tuning.MaxMagic;
        state.MagicChargeEnd = 0;
        state.RespawnAt = 0;
        state.SafeUntil = world.Tick + Tuning.RespawnSafeTicks;
        StateCodec<PlayerState>.Round(state);
        world.Emit(GameEventKind.Revived, target: player.Id, position: state.Position);
    }

    /// <summary>Throws an enemy off its attack after it struck a fresh guard.</summary>
    /// <param name="enemy">The enemy.</param>
    /// <param name="away">The direction it is thrown back in.</param>
    public void Recoil(Enemy enemy, Vector3 away)
    {
        EnemyState state = enemy.State;
        state.Action = EnemyAction.Stagger;
        state.ActionStart = world.Tick;
        state.ActionEnd = world.Tick + (enemy.Definition.Weight == EnemyWeight.Boss ? recoilTicks / 2 : recoilTicks);
        enemy.Velocity = away * (enemy.Definition.Weight >= EnemyWeight.Heavy ? 1.5f : 4);
    }

    // What a blow takes from a guard goes by the share of a whole hero's health it would have cost, so that a guard is worth as much in the story, where everyone has less of it, as in a battle.
    private int Toll(PlayerState state, float power)
        => Math.Max(Tuning.GuardToll + (int)MathF.Round(power * Tuning.GuardTollPerHealth / Math.Max(state.MaxHealth, 1)), Tuning.GuardLeastToll);

    // Small blows do not stop a blow that is being held back, nor the one it is let go as.
    private bool IsBraced(PlayerState state)
    {
        WeaponDefinition weapon = world.Content.Weapons[state.Wielded];
        return state.Action == PlayerAction.Charge || (state.Action == PlayerAction.Move && state.Param != 0 && ((MoveId)state.Param == weapon.ChargeHalf || (MoveId)state.Param == weapon.ChargeFull));
    }

    private void Credit(Player attacker, int damage, HitFlags flags)
    {
        PlayerState striker = attacker.State;
        striker.Damage += damage;

        if (!flags.HasFlag(HitFlags.Magic) && striker.Form == FormId.Base)
        {
            striker.Surge = Math.Min(Tuning.MaxSurge, striker.Surge + (flags.HasFlag(HitFlags.Finisher) ? Tuning.SurgePerHit * 2 : Tuning.SurgePerHit));
        }
    }

    private void Swing(Player player)
    {
        PlayerState state = player.State;

        if (!state.IsAlive || world.Content.Moves.Find((MoveId)state.Param) is not { } move)
        {
            return;
        }

        int time = world.Tick - state.ActionStart;
        int start = state.ActionStart;
        float scale = world.Content.Forms[state.Form].PowerScale * (state.Wears(CharmId.BentNail) ? Tuning.NailPower : 1) * (world.Story is null ? world.Content.Weapons[state.Wielded].BattleScale : 1);

        for (int index = 0; index < move.Hits.Count; index++)
        {
            HitDefinition hit = move.Hits[index];

            if (!hit.Covers(time))
            {
                continue;
            }

            if (move.Id == MoveId.Rebound)
            {
                Rebound(player, state.Position + (Heading.Forward(state.Yaw) * hit.Reach) + new Vector3(0, hit.Height, 0), hit.Radius);
                continue;
            }

            world.Story?.Strike(player, move, start, index);

            foreach (Enemy enemy in world.Enemies)
            {
                if (Reaches(state.Position, state.Yaw, hit, enemy.State.Position, enemy.Definition.Radius, enemy.Definition.Height, out Vector3 contact)
                    && enemy.State.IsTargetable
                    && world.Tick >= enemy.SafeUntil
                    && player.Hits.Mark(start, move.BlowOf(index), enemy.Id))
                {
                    StrikeEnemy(enemy, hit, hit.Power * scale, player, state.Position, contact);
                }
            }

            foreach (Player rival in world.Players)
            {
                if (world.AreRivals(player, rival)
                    && rival.State.IsAlive
                    && Reaches(state.Position, state.Yaw, hit, rival.State.Position, Tuning.PlayerRadius, Tuning.PlayerHeight, out Vector3 contact)
                    && player.Hits.Mark(start, move.BlowOf(index), rival.Id))
                {
                    blows.Add((player, rival, move, hit, hit.Power * scale, state.Position, contact));
                }
            }
        }
    }

    private void Recoil(PlayerState state, Vector3 away)
    {
        state.Action = PlayerAction.Flinch;
        state.Param = 0;
        state.ActionStart = world.Tick;
        state.ActionEnd = world.Tick + (recoilTicks / 2);
        state.ComboStep = 0;
        state.Buffered = BufferedKind.None;
        state.Velocity = away * 4;
        StateCodec<PlayerState>.Round(state);
    }

    private void Rebound(Player player, Vector3 middle, float radius)
    {
        foreach (Projectile projectile in world.Projectiles)
        {
            if (world.Shots.Threatens(projectile, player) && projectile.State.Position.DistanceTo(middle) <= radius)
            {
                world.Shots.Reflect(projectile, player);
            }
        }
    }

    private void Swing(Enemy enemy, EnemyAttackDefinition attack)
    {
        EnemyState state = enemy.State;
        int time = world.Tick - state.ActionStart;

        for (int index = 0; index < attack.Hits.Count; index++)
        {
            HitDefinition hit = attack.Hits[index];

            if (!hit.Covers(time))
            {
                continue;
            }

            foreach (Player player in world.Players)
            {
                PlayerState victim = player.State;

                if (!victim.IsAlive
                    || !Reaches(state.Position, state.Yaw, hit, victim.Position, Tuning.PlayerRadius, Tuning.PlayerHeight, out Vector3 contact)
                    || !enemy.Hits.Mark(enemy.AttackStart, index, player.Id))
                {
                    continue;
                }

                StrikeOutcome outcome = StrikePlayer(player, hit, hit.Power, enemy.Id, state.Position, contact);

                if (outcome == StrikeOutcome.Parried && !attack.IsArmored)
                {
                    Recoil(enemy, Heading.Toward(victim.Position, state.Position, -Heading.Forward(state.Yaw)));
                    StateCodec<EnemyState>.Round(state);
                    return;
                }
            }
        }
    }

    // How an enemy that survives a blow takes it depends on its weight: the light are thrown about, the heavy only yield to finishers.
    private void Shake(Enemy enemy, HitDefinition hit, Vector3 away, bool wasHelpless, bool isDeflected)
    {
        EnemyState state = enemy.State;
        EnemyDefinition definition = enemy.Definition;
        HitFlags flags = hit.Flags;
        bool isReaction = flags.HasFlag(HitFlags.Reaction);
        bool isFinisher = flags.HasFlag(HitFlags.Finisher);
        bool isArmored = state.Action is EnemyAction.Windup or EnemyAction.Strike && enemy.Attack is { IsArmored: true };

        if (definition.Weight == EnemyWeight.Boss)
        {
            enemy.Revenge += !wasHelpless ? 0 : flags.HasFlag(HitFlags.Magic) ? 0.5f : 1;

            if (enemy.Revenge >= (definition.Poise > 0 ? definition.Poise : revengeLimit))
            {
                enemy.Revenge = 0;
                enemy.BracedUntil = definition.Poise > 0 ? world.Tick + braceTicks : 0;
                enemy.SafeUntil = world.Tick + revengeSafeTicks;
                enemy.Velocity = Vector3.Zero;
                enemy.NextThink = world.Tick + 30;
                state.Action = EnemyAction.Roam;
                state.ActionStart = world.Tick;
                state.ActionEnd = world.Tick;
                world.SpawnZone(definition.Revenge, world.Foot(state.Position), enemy.Id, true);
                world.Emit(GameEventKind.Revenge, enemy.Id, position: enemy.Center);
                return;
            }
        }

        // A heavy one with poise shakes itself free when it is struck too often in a row, or a quick weapon could hold it helpless until it falls.
        if (definition.Weight == EnemyWeight.Heavy && definition.Poise > 0 && wasHelpless && !enemy.IsToppled && ++enemy.Revenge >= definition.Poise)
        {
            enemy.Revenge = 0;
            enemy.BracedUntil = world.Tick + braceTicks;
            enemy.Velocity = Vector3.Zero;
            enemy.NextThink = world.Tick + riseTicks;
            state.Action = EnemyAction.Roam;
            state.ActionStart = world.Tick;
            state.ActionEnd = world.Tick;
            world.Emit(GameEventKind.Revenge, enemy.Id, position: enemy.Center);
            return;
        }

        bool isBraced = world.Tick < enemy.BracedUntil && !isReaction;
        bool yields = !isBraced && (definition.Weight != EnemyWeight.Heavy || isFinisher || isReaction || enemy.IsToppled || wasHelpless);

        if (!yields || (isArmored && !isReaction) || (isDeflected && !isFinisher) || hit.Stun <= 0)
        {
            return;
        }

        float liftScale = definition.Weight switch
        {
            EnemyWeight.Light => 1,
            EnemyWeight.Medium => 0.9f,
            EnemyWeight.Heavy => isReaction || wasHelpless ? 1 : 0,
            _ => 0.7f
        };
        float pushScale = definition.Weight switch
        {
            EnemyWeight.Light => 1,
            EnemyWeight.Medium => 0.8f,
            EnemyWeight.Heavy => 0.3f,
            _ => 0.5f
        };
        float lift = hit.Lift * liftScale;
        bool isAloft = state.Position.Y > definition.Hover + 0.08f;
        enemy.IsSlammed = flags.HasFlag(HitFlags.Slam);

        int end = world.Tick + (definition.Weight == EnemyWeight.Boss ? hit.Stun * 4 / 5 : hit.Stun);

        if (isReaction && flags.HasFlag(HitFlags.Launch) && definition.Weight == EnemyWeight.Heavy)
        {
            enemy.IsToppled = true;
        }

        // Whoever lies open for longer than this blow would stop them is not woken by it: that time is what a reaction is rewarded with.
        if (wasHelpless && lift == 0 && !isAloft && state.ActionEnd > end)
        {
            enemy.Velocity = away * hit.Push * pushScale;
            return;
        }

        if (lift != 0 || isAloft)
        {
            state.Action = EnemyAction.Launched;
            enemy.Velocity = (away * hit.Push * pushScale) + (Vector3.Up * (lift != 0 ? lift : juggleLift));
        }
        else
        {
            state.Action = EnemyAction.Stagger;
            enemy.Velocity = away * hit.Push * pushScale;
        }

        state.ActionStart = world.Tick;
        state.ActionEnd = end;
    }

    private void Fell(Enemy enemy, Player? attacker)
    {
        EnemyDefinition definition = enemy.Definition;
        bool isBoss = definition.Weight == EnemyWeight.Boss;
        End(enemy, definition.FallTicks > 0 ? definition.FallTicks : isBoss ? 170 : 44);
        Reward(enemy, attacker);
        Drop(OrbKind.Health, definition.HealthOrbs, enemy.Center);

        // In the story nobody knows any magic or takes a form.
        if (world.Story is null)
        {
            Drop(OrbKind.Magic, definition.MagicOrbs, enemy.Center);
            Drop(OrbKind.Surge, definition.SurgeOrbs, enemy.Center);
        }

        world.Emit(GameEventKind.Defeated, attacker?.Id ?? 0, enemy.Id, definition.Score, (int)definition.Kind, enemy.Center);

        // With the last boss everything it brought along falls as well.
        if (!isBoss || (world.Story is null && world.Enemies.Any(other => other != enemy && other.Definition.Weight == EnemyWeight.Boss && other.State.Action != EnemyAction.Dying)))
        {
            return;
        }

        foreach (Enemy other in world.Enemies)
        {
            if (other != enemy && other.Definition.IsFoe && other.State.Action != EnemyAction.Dying)
            {
                End(other, 44);
                StateCodec<EnemyState>.Round(other.State);
                world.Emit(GameEventKind.Defeated, 0, other.Id, 0, (int)other.Definition.Kind, other.Center);
            }
        }
    }

    // A monster's score goes to whoever felled it. A boss takes everyone, so its score is shared by the damage each player did.
    private void Reward(Enemy enemy, Player? attacker)
    {
        EnemyDefinition definition = enemy.Definition;

        if (attacker is not null)
        {
            attacker.State.Defeats++;
        }

        int total = enemy.DamageBy.Values.Sum();

        if (definition.Weight != EnemyWeight.Boss || total <= 0)
        {
            if (attacker is not null)
            {
                attacker.State.Score += definition.Score;
            }

            return;
        }

        foreach ((int id, int damage) in enemy.DamageBy)
        {
            if (world.FindPlayer(id) is { } player)
            {
                player.State.Score += (int)((long)definition.Score * damage / total);
            }
        }
    }

    private void End(Enemy enemy, int ticks)
    {
        EnemyState state = enemy.State;
        state.Health = 0;
        state.Action = EnemyAction.Dying;
        state.ActionStart = world.Tick;
        state.ActionEnd = world.Tick + ticks;
        enemy.Velocity = Heading.Flat(enemy.Velocity) * 0.4f;
    }

    /// <summary>Lets orbs burst out of somebody who fell.</summary>
    /// <param name="kind">What they give.</param>
    /// <param name="count">How many.</param>
    /// <param name="origin">Where they burst out of.</param>
    public void Drop(OrbKind kind, int count, Vector3 origin)
    {
        for (int index = 0; index < count; index++)
        {
            world.SpawnOrb(kind, origin);
        }
    }

    private void Fell(Player player, int source, Player? rival)
    {
        PlayerState state = player.State;
        state.Action = PlayerAction.Fallen;
        state.Param = 0;
        state.ActionStart = world.Tick;
        state.ActionEnd = world.Tick;
        state.RespawnAt = 0;
        state.Falls++;
        state.GuardWear = 0;
        state.Form = FormId.Base;
        state.FormEnd = 0;
        state.Gliding = false;
        state.Buffered = BufferedKind.None;
        state.ComboStep = 0;
        state.Reaction = ReactionKind.None;
        state.ReactionTarget = 0;
        state.Velocity = new Vector3(state.Velocity.X * 0.3f, MathF.Min(state.Velocity.Y, 0), state.Velocity.Z * 0.3f);
        StateCodec<PlayerState>.Round(state);

        if (rival is not null)
        {
            rival.State.Knockouts++;
        }

        int score = world.Story is null ? world.Director.Fell(player, rival) : 0;
        world.Emit(GameEventKind.Downed, source, player.Id, score, position: state.Position);
    }
}
