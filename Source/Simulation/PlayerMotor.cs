namespace Markwardt.LingeringSky;

/// <summary>
/// Moves one player by one tick. The host runs it and so does the client that predicts its own player, so it only depends on the
/// state, the input, the tick and what it is told about other bodies, and rounds its result to what the network carries.
/// </summary>
/// <param name="content">The game content.</param>
internal sealed class PlayerMotor(IGameContent content)
{
    private readonly float delta = SimTime.Delta;
    private readonly float tilt = 0.4f;
    private readonly float chestHeight = 0.9f;
    private readonly float highestTarget = 7;
    private readonly int hangRelease = 6;
    private readonly int settleTicks = 6;
    private readonly float climb = 0.2f;
    private readonly float highestClimb = 14;
    private readonly float strikeDepth = 1;
    private readonly float castHop = 1.8f;
    private readonly float climbStep = 0.5f;
    private readonly float puntRadius = 0.95f;
    private readonly float puntDraft = 0.35f;
    private readonly float puntSpeed = 5.2f;
    private readonly float puntDeck = 0.3f;
    private readonly float sinkSpeed = 1.6f;
    private readonly float sharpest = 0.2f;
    private readonly float farTurn = 0.7f;
    private readonly int turnMemory = 14;
    private readonly float stepTurnRate = 32;
    private readonly float stepBrake = 0.12f;

    /// <summary>Advances a player by one tick.</summary>
    /// <param name="state">The player, which is changed in place.</param>
    /// <param name="input">The player's input for the tick.</param>
    /// <param name="tick">The tick being simulated.</param>
    /// <param name="bodies">The other bodies as far as they are known.</param>
    public void Step(PlayerState state, PlayerInput input, int tick, IReadOnlyList<BodyInfo> bodies)
    {
        if (state.IsWatching)
        {
            state.Held = input.Buttons;
            state.Velocity = Vector3.Zero;
            StateCodec<PlayerState>.Round(state);
            return;
        }

        input = input.Sanitize();
        bool runs = Sprints(state, input, tick, bodies);
        InputButtons pressed = Pressed(state, input, runs);
        state.Held = input.Buttons;
        int wear = state.WearAt(tick);
        bool wasGuarding = state.Action == PlayerAction.Guard;
        Expire(state, tick);
        bool hangs = false;
        bool passes = false;

        if (state.Action != PlayerAction.Fallen)
        {
            Remember(state, pressed, input.Command, tick);
        }

        if (state.Riding != 0)
        {
            Punt(state, input);
            StateCodec<PlayerState>.Round(state);
            return;
        }

        FormDefinition form = StyleOf(state);

        switch (state.Action)
        {
            case PlayerAction.Idle:
                Walk(state, input, tick, form, state.Carry == PropKind.None ? 1 : Tuning.CarryPace, runs);

                if (!Act(state, input, tick, bodies, form))
                {
                    Jump(state, input, tick, form, runs);
                }

                // The key that also sprints is still held when a sprint ends, and must not raise a guard by itself then.
                if (!input.Buttons.HasFlag(InputButtons.Sprint))
                {
                    Keep(state, input, tick);
                }

                break;

            case PlayerAction.Move:
                (hangs, passes) = Perform(state, input, tick, bodies, form);
                break;

            case PlayerAction.Guard:
                Guard(state, input, tick, bodies, form, runs);
                break;

            case PlayerAction.Dodge:
                Roll(state, input, tick, bodies, form);
                break;

            case PlayerAction.Slide:
                hangs = Slide(state, tick);
                break;

            case PlayerAction.Cast:
                hangs = Cast(state, input, tick, bodies, form);
                break;

            case PlayerAction.Item:
                UseItem(state, tick);
                break;

            case PlayerAction.Transform:
                hangs = Transform(state, tick);
                break;

            case PlayerAction.Flinch:
                Slow(state, 0.86f);

                if (tick >= state.ActionEnd)
                {
                    Free(state);
                    Keep(state, input, tick);
                }

                break;

            case PlayerAction.Tumble:
                Tumble(state, tick);
                break;

            case PlayerAction.Down:
                Slow(state, 0.8f);

                if (state.Buffered == BufferedKind.Attack && Has(state, Talents.SpringUp) && state.Param == 0)
                {
                    state.ComboStep = 0;
                    Begin(state, content.Moves[MoveId.SpringUp], tick, 0);
                }
                else if (tick >= state.ActionEnd)
                {
                    Free(state);
                }

                break;

            case PlayerAction.Fallen:
                Slow(state, 0.8f);
                break;

            case PlayerAction.Charge:
                Hold(state, input, tick, bodies, form);
                break;

            case PlayerAction.Talk:
                Slow(state, 0.7f);
                state.Buffered = BufferedKind.None;
                break;

            case PlayerAction.Poise:
                Slow(state, 0.7f);

                if (tick >= state.ActionEnd)
                {
                    Free(state);
                }

                break;
        }

        if (wasGuarding != (state.Action == PlayerAction.Guard))
        {
            state.WearGuard(state.GuardWear > 0 ? wear : 0, tick);
            state.LoweredTick = wasGuarding ? tick : state.LoweredTick;
        }

        Integrate(state, bodies, hangs, passes);
        StateCodec<PlayerState>.Round(state);
    }

    /// <summary>Tells whether a player is in a fight: somebody to strike is near or locked on to, or a blow was given or taken a moment ago.</summary>
    /// <param name="state">The player.</param>
    /// <param name="input">The player's input.</param>
    /// <param name="tick">The tick being simulated.</param>
    /// <param name="bodies">The other bodies as far as they are known.</param>
    /// <returns>Whether it is a fight.</returns>
    public bool IsFighting(PlayerState state, PlayerInput input, int tick, IReadOnlyList<BodyInfo> bodies)
    {
        if (state.FoughtTick > 0 && tick - state.FoughtTick < Tuning.FightTicks)
        {
            return true;
        }

        foreach (BodyInfo body in bodies)
        {
            if (body.IsTargetable && body.Kind is BodyKind.Enemy or BodyKind.Player && (body.Id == input.Target || (Gap(state, body) <= Tuning.FightRange && MathF.Abs(body.Position.Y - state.Position.Y) <= highestTarget)))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Picks the enemy an attack goes for: the one locked on to, or else the nearest with a preference for where the player pushes.</summary>
    /// <param name="state">The player.</param>
    /// <param name="input">The player's input.</param>
    /// <param name="bodies">The other bodies.</param>
    /// <returns>The enemy, or null when none is in reach.</returns>
    public BodyInfo? PickTarget(PlayerState state, PlayerInput input, IReadOnlyList<BodyInfo> bodies)
    {
        Vector3 wish = input.Wish;
        Vector3 facing = wish.LengthSquared() > 0.09f ? wish.Normalized() : Heading.Forward(state.Yaw);
        BodyInfo? best = null;
        float bestScore = float.MaxValue;

        foreach (BodyInfo body in bodies)
        {
            if (!body.IsTargetable)
            {
                continue;
            }

            Vector3 flat = Heading.Flat(body.Position - state.Position);
            float distance = MathF.Max(flat.Length() - body.Radius, 0);

            if (body.Id == input.Target && distance <= Tuning.SeekRange * 1.6f)
            {
                return body;
            }

            if (distance > Tuning.SeekRange || MathF.Abs(body.Position.Y - state.Position.Y) > highestTarget)
            {
                continue;
            }

            float along = flat.LengthSquared() > 0.0001f ? flat.Normalized().Dot(facing) : 1;
            float score = (distance + 0.5f) * (1.6f - along);

            if (score < bestScore)
            {
                bestScore = score;
                best = body;
            }
        }

        return best;
    }

    /// <summary>Gets what the attack button of a player gives: the moves of the weapon held or, with the blade, those of the form taken.</summary>
    /// <param name="state">The player.</param>
    /// <returns>The style.</returns>
    public FormDefinition StyleOf(PlayerState state)
        => content.Weapons[state.Wielded].Style ?? content.Forms[state.Form];

    private bool Has(PlayerState state, Talents talent)
        => (state.Talents & talent) != 0;

    private bool Sprints(PlayerState state, PlayerInput input, int tick, IReadOnlyList<BodyInfo> bodies)
        => input.Buttons.HasFlag(InputButtons.Sprint) && input.Wish.Length() > tilt && state.Carry == PropKind.None && !IsFighting(state, input, tick, bodies);

    // On the ground the key that guards and sprints does one or the other. A guard asked for with a key of its own while that one is held is a press as well.
    private InputButtons Pressed(PlayerState state, PlayerInput input, bool runs)
    {
        InputButtons pressed = input.Buttons & ~state.Held;
        InputButtons both = InputButtons.Guard | InputButtons.Sprint;

        if ((input.Buttons & both) == InputButtons.Guard && (state.Held & both) == both)
        {
            pressed |= InputButtons.Guard;
        }

        return runs && state.Grounded ? pressed & ~InputButtons.Guard : pressed;
    }

    private void Expire(PlayerState state, int tick)
    {
        if (state.MagicChargeEnd != 0 && tick >= state.MagicChargeEnd)
        {
            state.Magic = Tuning.MaxMagic;
            state.MagicChargeEnd = 0;
        }

        if (state.Form != FormId.Base && tick >= state.FormEnd && state.Action != PlayerAction.Transform)
        {
            state.Form = FormId.Base;
        }

        if (state.Buffered != BufferedKind.None && tick - state.BufferedTick > Tuning.BufferTicks)
        {
            state.Buffered = BufferedKind.None;
        }

        if (state.Action != PlayerAction.Move && tick > state.ComboUntil)
        {
            state.ComboStep = 0;
        }
    }

    private void Remember(PlayerState state, InputButtons pressed, CommandCode command, int tick)
    {
        BufferedKind kind = command != CommandCode.None ? BufferedKind.Command
            : pressed.HasFlag(InputButtons.Reaction) ? BufferedKind.Reaction
            : pressed.HasFlag(InputButtons.Attack) ? BufferedKind.Attack
            : pressed.HasFlag(InputButtons.Guard) ? BufferedKind.Guard
            : pressed.HasFlag(InputButtons.Jump) ? BufferedKind.Jump
            : BufferedKind.None;

        if (kind != BufferedKind.None)
        {
            state.Buffered = kind;
            state.BufferedCommand = command;
            state.BufferedTick = tick;
        }
    }

    private void Walk(PlayerState state, PlayerInput input, int tick, FormDefinition form, float scale, bool runs = false)
    {
        Vector3 wish = input.Wish;

        // A direction is pressed a moment before the step into it. Where the hero faced until then is kept, or every step would go ahead.
        if (state.Action != PlayerAction.Move && wish.Length() > tilt && tick - state.TurnedTick > turnMemory && MathF.Abs(Heading.Wrap(Heading.Of(wish) - state.Yaw)) > farTurn)
        {
            state.MoveYaw = state.Yaw;
            state.TurnedTick = tick;
        }

        Vector3 flat = Heading.Flat(state.Velocity);
        float run = Tuning.RunSpeed * form.SpeedScale * scale;
        float pace = flat.Length();
        Vector3 goal = (runs ? wish.Normalized() : wish) * run;

        // A sprint is picked up from a run and ends in one, with a wider turn than either has. In the air it only keeps what it has.
        if (!state.Gliding && (runs ? pace > run * 0.9f : state.Grounded && pace > run) && pace <= (run * Tuning.SprintPace) + 0.1f && wish.Length() > tilt && flat.Dot(wish) > pace * wish.Length() * sharpest)
        {
            float top = !runs ? run * wish.Length() : state.Grounded ? run * Tuning.SprintPace : MathF.Max(run, pace);
            float course = Heading.Turn(Heading.Of(flat), Heading.Of(wish), (runs ? Tuning.SprintTurnRate : Tuning.TurnRate) * delta);
            flat = Heading.Forward(course) * Mathf.MoveToward(pace, top, Tuning.SprintAcceleration * delta);
            state.Yaw = Heading.Turn(state.Yaw, course, Tuning.TurnRate * delta);
            state.Velocity = new Vector3(flat.X, state.Velocity.Y, flat.Z);
            return;
        }

        if (state.Gliding)
        {
            Vector3 heading = wish.LengthSquared() > 0.04f ? wish.Normalized() : Heading.Forward(state.Yaw);
            goal = heading * Tuning.GlideSpeed;
        }

        flat = flat.MoveToward(goal, (state.Grounded ? Tuning.GroundAcceleration : Tuning.AirAcceleration) * delta);

        if (wish.LengthSquared() > 0.01f)
        {
            state.Yaw = Heading.Turn(state.Yaw, Heading.Of(wish), Tuning.TurnRate * delta);
        }

        state.Velocity = new Vector3(flat.X, state.Velocity.Y, flat.Z);
    }

    private void Jump(PlayerState state, PlayerInput input, int tick, FormDefinition form, bool runs = false)
    {
        bool held = input.Buttons.HasFlag(InputButtons.Jump);

        if (state.Buffered == BufferedKind.Jump)
        {
            if (state.Grounded)
            {
                state.Buffered = BufferedKind.None;
                state.Velocity = state.Velocity with { Y = Tuning.JumpSpeed * form.JumpScale * (state.Carry == PropKind.None ? 1 : Tuning.CarryPace) };
                state.Grounded = false;
                state.JumpTick = tick;
            }
            else if (state.AirJumps < 1 && Has(state, Talents.AirJump))
            {
                state.Buffered = BufferedKind.None;
                state.AirJumps++;
                state.DoubleJumped = true;
                state.JumpTick = tick;
                state.SafeUntil = Math.Max(state.SafeUntil, tick + 8);
                Vector3 wish = input.Wish;
                float run = Tuning.RunSpeed * form.SpeedScale;
                float pace = runs ? Math.Clamp(Heading.Flat(state.Velocity).Length(), run, run * Tuning.SprintPace) : run;
                Vector3 flat = wish.LengthSquared() > 0.04f ? wish * pace : Heading.Flat(state.Velocity);
                state.Velocity = new Vector3(flat.X, Tuning.AirJumpSpeed * form.JumpScale, flat.Z);
            }
        }

        if (!state.Grounded && !state.DoubleJumped && !held && state.Velocity.Y > Tuning.JumpCutSpeed)
        {
            state.Velocity = state.Velocity with { Y = Tuning.JumpCutSpeed };
        }

        state.Gliding = !state.Grounded && held && state.DoubleJumped && state.Velocity.Y < 0 && Has(state, Talents.Glide);
    }

    // Starts whatever waits, if it can be done now. A press that cannot be honored is dropped, so that it does not go off later.
    private bool Act(PlayerState state, PlayerInput input, int tick, IReadOnlyList<BodyInfo> bodies, FormDefinition form)
    {
        switch (state.Buffered)
        {
            case BufferedKind.Reaction:
                return React(state, tick, bodies);

            case BufferedKind.Command:
                state.Buffered = BufferedKind.None;
                return Obey(state, input, state.BufferedCommand, tick, bodies, form);

            case BufferedKind.Attack:
                return Attack(state, input, tick, bodies, form);

            case BufferedKind.Guard:
                state.Buffered = BufferedKind.None;
                return Defend(state, input, tick, bodies);

            default:
                return false;
        }
    }

    private bool React(PlayerState state, int tick, IReadOnlyList<BodyInfo> bodies)
    {
        state.Buffered = BufferedKind.None;
        ReactionDefinition reaction = content.Reactions[state.Reaction];

        if (reaction.Kind == ReactionKind.None || content.Moves.Find(reaction.Move) is not { } move)
        {
            return false;
        }

        if (Find(bodies, state.ReactionTarget) is { } body)
        {
            state.Yaw = Heading.Of(Heading.Toward(state.Position, body.Position, Heading.Forward(state.Yaw)));
        }

        Begin(state, move, tick, state.ReactionTarget);
        state.Reaction = ReactionKind.None;
        state.ComboStep = 0;
        return true;
    }

    private bool Obey(PlayerState state, PlayerInput input, CommandCode command, int tick, IReadOnlyList<BodyInfo> bodies, FormDefinition form)
    {
        switch (command)
        {
            case CommandCode.Bread when state.Bread > 0 && state.Health < state.MaxHealth:
                state.Bread--;
                Enter(state, PlayerAction.Item, (int)command, tick, Tuning.ItemTicks);
                return true;

            case CommandCode.Jam when state.Jam > 0 && state.Health < state.MaxHealth:
                state.Jam--;
                Enter(state, PlayerAction.Item, (int)command, tick, Tuning.ItemTicks);
                return true;

            case CommandCode.Tonic when state.Tonics > 0 && state.Health < state.MaxHealth:
                state.Tonics--;
                Enter(state, PlayerAction.Item, (int)command, tick, Tuning.ItemTicks);
                return true;

            case CommandCode.Ether when state.Ethers > 0 && (state.Magic < Tuning.MaxMagic || state.IsCharging):
                state.Ethers--;
                Enter(state, PlayerAction.Item, (int)command, tick, Tuning.ItemTicks);
                return true;

            case CommandCode.Ember or CommandCode.Tide when Has(state, Talents.Forms):
                FormDefinition next = content.Forms[command == CommandCode.Ember ? FormId.Ember : FormId.Tide];

                if (state.Form != FormId.Base || state.Surge < next.Cost)
                {
                    return false;
                }

                state.Surge -= next.Cost;
                state.SafeUntil = Math.Max(state.SafeUntil, tick + Tuning.TransformTicks + 12);
                Enter(state, PlayerAction.Transform, (int)next.Id, tick, Tuning.TransformTicks);
                return true;

            case CommandCode.Revert when state.Form != FormId.Base:
                state.Form = FormId.Base;
                state.FormEnd = tick;
                return false;

            default:
                return Has(state, Talents.Magic) && content.Spells.Find((SpellId)command) is { } spell && Conjure(state, input, spell, tick, bodies, form);
        }
    }

    private bool Conjure(PlayerState state, PlayerInput input, SpellDefinition spell, int tick, IReadOnlyList<BodyInfo> bodies, FormDefinition form)
    {
        int cost = spell.Cost < 0 ? state.Magic : (int)MathF.Ceiling(spell.Cost * form.CostScale);

        if (!form.CanCast || state.IsCharging || state.Magic <= 0 || state.Magic < cost)
        {
            return false;
        }

        state.Magic -= cost;

        if (state.Magic <= 0)
        {
            state.Magic = 0;
            state.MagicChargeEnd = tick + Tuning.MagicChargeTicks;
        }

        Enter(state, PlayerAction.Cast, (int)spell.Id, tick, spell.Duration);
        state.Target = PickTarget(state, input, bodies)?.Id ?? 0;
        return true;
    }

    private bool Attack(PlayerState state, PlayerInput input, int tick, IReadOnlyList<BodyInfo> bodies, FormDefinition form)
    {
        state.Buffered = BufferedKind.None;

        if (state.Carry != PropKind.None)
        {
            return false;
        }

        if (state.Grounded && Has(state, Talents.Counter | Talents.Riposte) && state.GuardedTick > 0 && tick - state.GuardedTick <= Tuning.CounterTicks)
        {
            state.GuardedTick = 0;
            state.ComboStep = 0;
            Begin(state, content.Moves[Has(state, Talents.Riposte) ? MoveId.Riposte : MoveId.Counter], tick, Has(state, Talents.Riposte) ? PickTarget(state, input, bodies)?.Id ?? 0 : 0);
            return true;
        }

        BodyInfo? target = PickTarget(state, input, bodies);
        bool aloft = !state.Grounded;
        IReadOnlyList<MoveId> chain = aloft ? form.AirChain : form.GroundChain;
        int step = state.ComboStep;
        MoveId id;

        // With a tool there is one blow to a jump, and bare hands have none at all.
        if (chain.Count == 0 || (aloft && form.AirFinisher == MoveId.None && state.AirSlides > 0))
        {
            return false;
        }

        if (aloft && form.AirFinisher == MoveId.None)
        {
            step = 0;
            state.AirSlides++;
        }

        if (step >= chain.Count)
        {
            id = aloft ? form.AirFinisher : IsCrowded(state, bodies) ? form.CrowdFinisher : form.GroundFinisher;
        }
        else if (step == 0 && target is { } far && Gap(state, far) > Tuning.FarRange && (aloft ? form.AirFarOpener : form.FarOpener) != MoveId.None)
        {
            id = aloft ? form.AirFarOpener : form.FarOpener;
        }
        else if (step == 0 && !aloft && form.RisingOpener != MoveId.None && target is { } high && high.Position.Y - state.Position.Y > 1.1f)
        {
            id = form.RisingOpener;
        }
        else
        {
            id = chain[step];
        }

        MoveDefinition move = content.Moves[id];
        Begin(state, move, tick, target?.Id ?? 0);
        state.ComboStep = move.IsFinisher ? 0 : step + 1;

        if (target is { } aimed && move.Behind > 0)
        {
            state.MoveYaw = Heading.Of(Heading.Toward(state.Position, aimed.Position, Heading.Forward(state.Yaw)));
        }

        return true;
    }

    private bool Defend(PlayerState state, PlayerInput input, int tick, IReadOnlyList<BodyInfo> bodies)
    {
        Vector3 wish = input.Wish;
        bool pushes = wish.Length() > tilt;

        if (state.Carry != PropKind.None)
        {
            return false;
        }

        WeaponDefinition weapon = content.Weapons[state.Wielded];

        if (state.Grounded && pushes)
        {
            if (tick < state.StepFrom)
            {
                return false;
            }

            bool rolls = weapon.Id == WeaponId.Blade || Has(state, Talents.Roll);
            float facing = Find(bodies, input.Target) is { IsTargetable: true } target ? Heading.Of(Heading.Toward(state.Position, target.Position, Heading.Forward(state.Yaw)))
                : state.TurnedTick > 0 && tick - state.TurnedTick <= turnMemory ? state.MoveYaw
                : state.Yaw;
            state.MoveYaw = Heading.Of(wish);
            state.Yaw = rolls ? state.MoveYaw : state.Yaw;
            state.SafeUntil = Math.Max(state.SafeUntil, tick + (rolls ? Math.Max(weapon.StepSafeTicks, Tuning.RollSafeTicks) : weapon.StepSafeTicks));
            state.StepFrom = tick + weapon.StepTicks + Tuning.DodgeRestTicks;
            Enter(state, PlayerAction.Dodge, rolls ? 1 : state.StepParam(state.MoveYaw - facing), tick, weapon.StepTicks);
            return true;
        }

        if (state.Grounded)
        {
            return Raise(state, tick, state.LoweredTick > 0 && tick - state.LoweredTick < Tuning.GuardRestTicks);
        }

        if (pushes && state.AirSlides < 1 && Has(state, Talents.AirSlide))
        {
            state.AirSlides++;
            state.MoveYaw = Heading.Of(wish);
            state.Yaw = state.MoveYaw;
            state.SafeUntil = Math.Max(state.SafeUntil, tick + 8);
            Enter(state, PlayerAction.Slide, 0, tick, Tuning.SlideTicks);
            return true;
        }

        return false;
    }

    private bool Raise(PlayerState state, int tick, bool isHasty)
    {
        if (state.IsGuardBroken(content.Weapons[state.Wielded].GuardOf(state), tick))
        {
            return false;
        }

        state.GuardedTick = 0;
        Enter(state, PlayerAction.Guard, (int)(isHasty ? GuardStance.Hasty : GuardStance.Ready), tick, 0);
        return true;
    }

    // Whoever still holds the button when something else is over goes on guarding, though not as if it had been timed.
    private void Keep(PlayerState state, PlayerInput input, int tick)
    {
        if (state.Action == PlayerAction.Idle && state.Buffered == BufferedKind.None && state.Grounded && state.Carry == PropKind.None && input.Buttons.HasFlag(InputButtons.Guard) && input.Wish.Length() <= tilt)
        {
            Raise(state, tick, true);
        }
    }

    private void Begin(PlayerState state, MoveDefinition move, int tick, int target)
    {
        Enter(state, PlayerAction.Move, (int)move.Id, tick, move.Duration);
        state.Target = target;
        state.ComboUntil = tick + move.Duration + Tuning.ComboTicks;
        state.MoveYaw = state.Yaw;

        if (move.SafeTicks > 0)
        {
            state.SafeUntil = Math.Max(state.SafeUntil, tick + move.SafeTicks);
        }
    }

    private void Enter(PlayerState state, PlayerAction action, int param, int tick, int duration)
    {
        state.Action = action;
        state.Param = param;
        state.ActionStart = tick;
        state.ActionEnd = tick + duration;
        state.Buffered = BufferedKind.None;
        state.Gliding = false;
        state.TurnedTick = 0;
    }

    private void Free(PlayerState state)
    {
        state.Action = PlayerAction.Idle;
        state.Param = 0;
    }

    private (bool Hangs, bool Passes) Perform(PlayerState state, PlayerInput input, int tick, IReadOnlyList<BodyInfo> bodies, FormDefinition form)
    {
        if (content.Moves.Find((MoveId)state.Param) is not { } move)
        {
            Free(state);
            return (false, false);
        }

        int time = tick - state.ActionStart;
        WeaponDefinition weapon = content.Weapons[state.Wielded];

        if (move.Id == weapon.ChargeFrom && time == weapon.ChargeStart && state.Grounded && input.Buttons.HasFlag(InputButtons.Attack))
        {
            Enter(state, PlayerAction.Charge, (int)move.Id, tick, weapon.ChargeTicks + Tuning.ChargeHeldTicks);
            return (false, false);
        }

        BodyInfo? target = Find(bodies, state.Target);
        bool hangs = move.IsAerial && time < move.Duration - hangRelease;

        if (move.IsMobile)
        {
            Walk(state, input, tick, form, 0.8f);

            if (target is { } aimed)
            {
                state.Yaw = Heading.Turn(state.Yaw, Heading.Of(aimed.Position - state.Position), 30 * delta);
            }

            if (state.Buffered == BufferedKind.Jump)
            {
                Jump(state, input, tick, form);
            }
        }
        else
        {
            Approach(state, input, move, time, target, hangs);
        }

        if (time == move.RiseTick)
        {
            state.Velocity = state.Velocity with { Y = move.RiseSpeed };
            state.Grounded = false;
            state.JumpTick = tick;
        }

        if (state.Buffered == BufferedKind.Reaction && move.SafeTicks == 0 && state.Reaction != ReactionKind.None)
        {
            React(state, tick, bodies);
            return (false, false);
        }

        if (time >= move.Cancel && Follow(state, input, move, tick, bodies, form))
        {
            return (false, false);
        }

        if (time >= move.Duration)
        {
            Free(state);
            return (false, false);
        }

        return (hangs, move.PassesBodies);
    }

    private void Approach(PlayerState state, PlayerInput input, MoveDefinition move, int time, BodyInfo? target, bool hangs)
    {
        Vector3 forward = Heading.Forward(state.Yaw);
        float rise = hangs && !state.Grounded ? Hop(move.Hop, time, move.Cancel) : state.Velocity.Y;
        Vector3 flat = Heading.Flat(state.Velocity) * (move.IsAerial && target is null ? 0.9f : 0.72f);

        if (time < move.TurnEnd)
        {
            if (target is { } faced)
            {
                state.Yaw = Heading.Turn(state.Yaw, Heading.Of(Heading.Toward(state.Position, faced.Position, forward)), 26 * delta);
            }
            else if (input.Wish.LengthSquared() > 0.09f)
            {
                state.Yaw = Heading.Turn(state.Yaw, Heading.Of(input.Wish), 12 * delta);
            }
        }

        if (time >= move.LungeStart && time < move.LungeEnd && move.LungeSpeed > 0)
        {
            if (target is { } body)
            {
                Vector3 goal = move.Behind > 0
                    ? body.Position + (Heading.Forward(state.MoveYaw) * (body.Radius + Tuning.PlayerRadius + move.Behind))
                    : body.Position - (Heading.Toward(state.Position, body.Position, forward) * (body.Radius + move.Reach));
                Vector3 path = Heading.Flat(goal - state.Position);
                float distance = path.Length();
                bool closing = move.Behind > 0 || Heading.FlatDistance(state.Position, body.Position) > body.Radius + move.Reach;
                flat = closing && distance > 0.01f ? path / distance * MathF.Min(distance / (Math.Min(move.LungeEnd - time, settleTicks) * delta), move.LungeSpeed) : flat;

                if (move.TracksHeight)
                {
                    // A blade reaches down but hardly up, so whoever fights from above stays above instead of being drawn to the ground.
                    float above = body.Center.Y - (state.Position.Y + chestHeight);
                    rise += Math.Clamp((above > 0 ? above : MathF.Min(above + strikeDepth, 0)) * climb / delta, -highestClimb, highestClimb);
                }
            }
            else if (flat.Length() < move.Advance)
            {
                flat = forward * move.Advance;
            }
        }

        state.Velocity = new Vector3(flat.X, rise, flat.Z);
    }

    // What may take over once a move lets go: the next attack of the combo, a branch on the guard button, a dodge, a jump or a command.
    private bool Follow(PlayerState state, PlayerInput input, MoveDefinition move, int tick, IReadOnlyList<BodyInfo> bodies, FormDefinition form)
    {
        switch (state.Buffered)
        {
            case BufferedKind.Attack:
                return Attack(state, input, tick, bodies, form);

            case BufferedKind.Command:
                state.Buffered = BufferedKind.None;
                return Obey(state, input, state.BufferedCommand, tick, bodies, form);

            case BufferedKind.Guard:
                MoveId branch = state.Grounded ? form.GroundBranch : form.AirBranch;
                bool chained = form.GroundChain.Contains(move.Id) || form.AirChain.Contains(move.Id) || move.Id == form.FarOpener || move.Id == form.AirFarOpener || move.Id == form.RisingOpener;

                if (branch != MoveId.None && chained && (input.Wish.Length() <= tilt || !state.Grounded))
                {
                    int combo = state.ComboStep;
                    Begin(state, content.Moves[branch], tick, state.Target);
                    state.ComboStep = combo;
                    return true;
                }

                state.Buffered = BufferedKind.None;
                return Defend(state, input, tick, bodies);

            case BufferedKind.Jump when state.Grounded || (state.AirJumps < 1 && Has(state, Talents.AirJump)):
                Free(state);
                Jump(state, input, tick, form);
                return true;

            default:
                return false;
        }
    }

    // A guard stands for as long as the button is held. What follows out of it: an answer to a blow it stopped, a dodge, and once its first moments are over whatever else is asked for.
    private void Guard(PlayerState state, PlayerInput input, int tick, IReadOnlyList<BodyInfo> bodies, FormDefinition form, bool runs)
    {
        int time = tick - state.ActionStart;
        bool isSettled = time >= Tuning.GuardFreshTicks;
        bool pushes = input.Wish.Length() > tilt;
        Slow(state, 0.6f);

        if (state.Buffered == BufferedKind.Reaction && state.Reaction != ReactionKind.None)
        {
            React(state, tick, bodies);
            return;
        }

        if (state.GuardedTick >= state.ActionStart && state.GuardedTick > 0 && state.Buffered == BufferedKind.Attack && Attack(state, input, tick, bodies, form))
        {
            return;
        }

        // Whoever takes the key for the sprint a moment before the direction means to sprint.
        if (!state.Grounded || (runs && state.IsGuarding))
        {
            Free(state);
            return;
        }

        if (state.IsGuarding && isSettled && !input.Buttons.HasFlag(InputButtons.Guard))
        {
            state.Param = (int)GuardStance.Lowered;
            state.ActionEnd = tick + Tuning.GuardLowerTicks;
            state.LoweredTick = tick;
        }

        if (state.IsGuarding)
        {
            Face(state, input, bodies);

            // It stands already, and pressing again does not make it a fresh one.
            state.Buffered = state.Buffered == BufferedKind.Guard && !pushes ? BufferedKind.None : state.Buffered;
        }

        if (state.Buffered == BufferedKind.Jump && isSettled)
        {
            Free(state);
            Jump(state, input, tick, form);
        }
        else if ((isSettled || (state.Buffered == BufferedKind.Guard && pushes)) && Act(state, input, tick, bodies, form))
        {
            return;
        }
        else if (!state.IsGuarding && tick >= state.ActionEnd)
        {
            Free(state);
        }
    }

    private void Face(PlayerState state, PlayerInput input, IReadOnlyList<BodyInfo> bodies)
    {
        if (Find(bodies, input.Target) is { IsTargetable: true } target)
        {
            state.Yaw = Heading.Turn(state.Yaw, Heading.Of(Heading.Toward(state.Position, target.Position, Heading.Forward(state.Yaw))), Tuning.GuardAimRate * delta);
        }
        else if (input.Wish.LengthSquared() > 0.09f)
        {
            state.Yaw = Heading.Turn(state.Yaw, Heading.Of(input.Wish), Tuning.GuardTurnRate * delta);
        }
    }

    private void Roll(PlayerState state, PlayerInput input, int tick, IReadOnlyList<BodyInfo> bodies, FormDefinition form)
    {
        int time = tick - state.ActionStart;
        WeaponDefinition weapon = content.Weapons[state.Wielded];
        bool rolls = state.Param == 1;
        float start = weapon.StepSpeed * (state.Wears(CharmId.HeronFeather) ? Tuning.FeatherPace : 1) * (rolls && weapon.Id != WeaponId.Blade ? Tuning.RollPace : 1);
        float share = (float)time / weapon.StepTicks;
        float speed = rolls ? Mathf.Lerp(start, start * 0.3f, share) : start * Mathf.Lerp(1, stepBrake, Mathf.SmoothStep(0.3f, 0.85f, share));
        Vector3 flat = Heading.Forward(state.MoveYaw) * speed;
        state.Velocity = new Vector3(flat.X, state.Velocity.Y, flat.Z);
        state.Yaw = rolls ? state.MoveYaw : Heading.Turn(state.Yaw, state.MoveYaw - state.StepAim, stepTurnRate * delta);

        if (time >= weapon.StepTicks - 5 && Act(state, input, tick, bodies, form))
        {
            return;
        }

        if (time >= weapon.StepTicks)
        {
            Free(state);
        }
    }

    // A blow that is held back builds up. Let go, it falls, and the longer it was held the harder.
    private void Hold(PlayerState state, PlayerInput input, int tick, IReadOnlyList<BodyInfo> bodies, FormDefinition form)
    {
        WeaponDefinition weapon = content.Weapons[state.Wielded];
        int time = tick - state.ActionStart;
        Walk(state, input, tick, form, Tuning.ChargePace);

        if (state.Buffered == BufferedKind.Guard)
        {
            state.Buffered = BufferedKind.None;
            Defend(state, input, tick, bodies);
            return;
        }

        state.Buffered = BufferedKind.None;

        if (input.Buttons.HasFlag(InputButtons.Attack) && time < weapon.ChargeTicks + Tuning.ChargeHeldTicks)
        {
            return;
        }

        state.ComboStep = 0;

        // Somebody may have been left with another weapon in the meantime, which has no such blow.
        if (content.Moves.Find(time >= weapon.ChargeTicks ? weapon.ChargeFull : weapon.ChargeHalf) is { } move)
        {
            Begin(state, move, tick, PickTarget(state, input, bodies)?.Id ?? 0);
        }
        else
        {
            Free(state);
        }
    }

    // Whoever stands in a punt poles it along: slow to start, slow to turn and slow to stop.
    private void Punt(PlayerState state, PlayerInput input)
    {
        state.Action = PlayerAction.Idle;
        state.Param = 0;
        state.Buffered = BufferedKind.None;
        state.Grounded = true;
        Vector3 wish = input.Wish;
        Vector3 flat = Heading.Flat(state.Velocity);
        float push = wish.Length();

        if (push > 0.1f)
        {
            state.Yaw = Heading.Turn(state.Yaw, Heading.Of(wish), 1.9f * delta);
        }

        float along = MathF.Max(wish.Dot(Heading.Forward(state.Yaw)), 0);
        flat = flat.MoveToward(Heading.Forward(state.Yaw) * puntSpeed * along, (push > 0.1f ? 4.5f : 2) * delta);
        Ground ground = content.Places.Ground(state.Scene);
        Vector3 place = ground.Float(state.Position, state.Position + (flat * delta), puntRadius, puntDraft);
        Vector3 moved = Heading.Flat(place - state.Position) / delta;
        state.Velocity = moved.Length() < flat.Length() ? moved : flat;
        state.Position = place with { Y = puntDeck };
    }

    private bool Slide(PlayerState state, int tick)
    {
        Vector3 flat = Heading.Forward(state.MoveYaw) * Tuning.SlideSpeed;
        state.Velocity = new Vector3(flat.X, 0, flat.Z);

        if (tick - state.ActionStart >= Tuning.SlideTicks)
        {
            Free(state);
            return false;
        }

        return true;
    }

    private bool Cast(PlayerState state, PlayerInput input, int tick, IReadOnlyList<BodyInfo> bodies, FormDefinition form)
    {
        if (content.Spells.Find((SpellId)state.Param) is not { } spell)
        {
            Free(state);
            return false;
        }

        int time = tick - state.ActionStart;
        bool hangs = !state.Grounded && time < spell.Release + 8;
        Vector3 flat = Heading.Flat(state.Velocity) * (hangs ? 0.9f : 0.7f);
        state.Velocity = new Vector3(flat.X, hangs ? Hop(castHop, time, spell.Release + 8) : state.Velocity.Y, flat.Z);

        if (time <= spell.Release && Find(bodies, state.Target) is { } target)
        {
            state.Yaw = Heading.Turn(state.Yaw, Heading.Of(Heading.Toward(state.Position, target.Position, Heading.Forward(state.Yaw))), 26 * delta);
        }

        if (state.Buffered == BufferedKind.Reaction && state.Reaction != ReactionKind.None)
        {
            React(state, tick, bodies);
            return false;
        }

        if (time >= spell.Cancel && Act(state, input, tick, bodies, form))
        {
            return false;
        }

        if (time >= spell.Duration)
        {
            Free(state);
            return false;
        }

        return hangs;
    }

    private void UseItem(PlayerState state, int tick)
    {
        int time = tick - state.ActionStart;
        Slow(state, 0.7f);

        if (time == Tuning.ItemTick)
        {
            int health = (CommandCode)state.Param switch
            {
                CommandCode.Tonic => Tuning.TonicHealth,
                CommandCode.Bread => state.MaxHealth * Tuning.BreadShare / 100,
                CommandCode.Jam => state.MaxHealth * Tuning.JamShare / 100,
                _ => 0
            };

            if (health > 0)
            {
                state.Health = Math.Min(state.MaxHealth, state.Health + (health * (state.Wears(CharmId.CorkFloat) ? Tuning.FloatShare : 100) / 100));
            }
            else
            {
                state.Magic = Tuning.MaxMagic;
                state.MagicChargeEnd = 0;
            }
        }

        if (time >= Tuning.ItemTicks)
        {
            Free(state);
        }
    }

    private bool Transform(PlayerState state, int tick)
    {
        int time = tick - state.ActionStart;
        state.Velocity = Vector3.Zero;

        if (time == Tuning.TransformTick)
        {
            FormDefinition next = content.Forms[(FormId)state.Param];
            state.Form = next.Id;
            state.FormEnd = tick + next.Duration;
            state.Health = state.MaxHealth;
            state.Magic = Tuning.MaxMagic;
            state.MagicChargeEnd = 0;
            state.GuardWear = 0;
            state.ComboStep = 0;
        }

        if (time >= Tuning.TransformTicks)
        {
            Free(state);
            return false;
        }

        return true;
    }

    private void Tumble(PlayerState state, int tick)
    {
        int time = tick - state.ActionStart;
        Vector3 flat = Heading.Flat(state.Velocity) * 0.985f;
        state.Velocity = new Vector3(flat.X, state.Velocity.Y, flat.Z);

        if (time >= Tuning.RecoverTicks && !state.Grounded && state.Buffered == BufferedKind.Jump && Has(state, Talents.Recover))
        {
            state.Buffered = BufferedKind.None;
            state.Velocity = new Vector3(flat.X * 0.3f, 6, flat.Z * 0.3f);
            state.SafeUntil = Math.Max(state.SafeUntil, tick + 20);
            state.JumpTick = tick;
            state.DoubleJumped = true;
            state.AirJumps = 1;
            Free(state);
        }
        else if (time >= Tuning.RecoverTicks && !state.Grounded && state.Buffered == BufferedKind.Attack && Has(state, Talents.Retaliate))
        {
            state.ComboStep = 0;
            Begin(state, content.Moves[MoveId.Retaliate], tick, state.HurtBy);
        }
        else if (state.Grounded && time > 2)
        {
            Enter(state, PlayerAction.Down, 0, tick, Tuning.DownTicks);
            state.SafeUntil = Math.Max(state.SafeUntil, tick + Tuning.DownTicks + 30);
        }
    }

    // The rise of a body thrown up gently that is back at its height after a span of ticks and goes on sinking.
    private float Hop(float speed, int time, int span)
        => speed * (1 - (2f * time / span));

    private void Slow(PlayerState state, float keep)
        => state.Velocity = new Vector3(state.Velocity.X * keep, state.Velocity.Y, state.Velocity.Z * keep);

    private void Integrate(PlayerState state, IReadOnlyList<BodyInfo> bodies, bool hangs, bool passes)
    {
        Vector3 velocity = state.Velocity;

        if (!hangs && !state.Grounded)
        {
            velocity.Y = MathF.Max(velocity.Y - (Tuning.Gravity * delta), -Tuning.FallSpeed);
        }

        if (state.Gliding)
        {
            velocity.Y = MathF.Max(velocity.Y, -Tuning.GlideFallSpeed);
        }

        Ground ground = content.Places.Ground(state.Scene);
        Vector3 position = state.Position + (velocity * delta);

        // Whoever walks stops at an edge above water or mist. Whoever jumps, or is thrown, goes over it, though never into deep water with nothing beyond it to land on.
        bool isCareful = state.Grounded && state.Action is not (PlayerAction.Flinch or PlayerAction.Tumble or PlayerAction.Down);
        position = ground.Move(state.Position, position, Tuning.PlayerRadius, Tuning.PlayerHeight, state.Grounded ? climbStep : climbStep * 0.5f, isCareful, state.Fence, true);

        if (velocity.Y > 0 && ground.Ceiling(state.Position, Tuning.PlayerHeight) is float ceiling && position.Y > ceiling)
        {
            position.Y = MathF.Max(ceiling, state.Position.Y);
            velocity.Y = 0;
        }

        // Going down a slope or a step, the feet stay on the ground instead of leaving it for a moment.
        float floor = ground.Floor(position with { Y = MathF.Max(position.Y, state.Position.Y) }, state.Grounded ? climbStep : climbStep * 0.5f);
        bool isFollowing = state.Grounded && velocity.Y <= 0 && !hangs && position.Y - floor < climbStep;

        if (position.Y <= floor || isFollowing)
        {
            position.Y = floor;
            velocity.Y = MathF.Max(velocity.Y, 0);
            state.Grounded = velocity.Y <= 0;

            if (state.Grounded)
            {
                state.AirJumps = 0;
                state.AirSlides = 0;
                state.DoubleJumped = false;
                state.Gliding = false;
            }
        }
        else
        {
            state.Grounded = false;
        }

        // In the water a body goes under slowly, until the host helps it out.
        if (ground.Sink is { } sink && position.Y < sink)
        {
            velocity = new Vector3(velocity.X * 0.8f, MathF.Max(velocity.Y, -sinkSpeed), velocity.Z * 0.8f);
        }

        Vector3 unpushed = position;

        if (!passes)
        {
            foreach (BodyInfo body in bodies)
            {
                if (!body.IsSolid || position.Y >= body.Position.Y + body.Height || position.Y + Tuning.PlayerHeight <= body.Position.Y)
                {
                    continue;
                }

                Vector3 away = Heading.Flat(position - body.Position);
                float distance = away.Length();
                float least = body.Radius + Tuning.PlayerRadius;

                if (distance < least)
                {
                    // Another player gives way by the same rule in the same tick, so each makes up for only half of what the two overlapped by before either moved. Made up for in full by both, they would be thrown apart and run into each other again, tick after tick.
                    float shared = body.Kind == BodyKind.Player ? MathF.Max(least - Heading.FlatDistance(state.Position, body.Position), 0) * 0.5f : 0;
                    Vector3 direction = distance > 0.001f ? away / distance : -Heading.Forward(state.Yaw);
                    position += direction * MathF.Max(least - distance - shared, 0);
                }
            }
        }

        state.Position = position == unpushed ? position : ground.Move(unpushed, position, Tuning.PlayerRadius, Tuning.PlayerHeight, climbStep, isCareful, state.Fence, true);
        state.Velocity = velocity;
    }

    private bool IsCrowded(PlayerState state, IReadOnlyList<BodyInfo> bodies)
    {
        int near = 0;

        foreach (BodyInfo body in bodies)
        {
            if (body.IsTargetable && Gap(state, body) <= Tuning.CrowdRange && MathF.Abs(body.Position.Y - state.Position.Y) < 2.5f)
            {
                near++;
            }
        }

        return near >= Tuning.CrowdSize;
    }

    private float Gap(PlayerState state, BodyInfo body)
        => Heading.FlatDistance(state.Position, body.Position) - body.Radius;

    private BodyInfo? Find(IReadOnlyList<BodyInfo> bodies, int id)
    {
        if (id == 0)
        {
            return null;
        }

        foreach (BodyInfo body in bodies)
        {
            if (body.Id == id)
            {
                return body;
            }
        }

        return null;
    }
}
