namespace Markwardt.LingeringSky;

/// <summary>
/// Turns keys, buttons and sticks into what the simulation is told every tick. A press is remembered until the next tick takes it,
/// so that none is lost between two ticks, and the attack button is kept back while it confirms a row of the command menu.
/// </summary>
/// <param name="keys">The input actions.</param>
/// <param name="menu">The command menu.</param>
/// <param name="world">The world as it is shown, to lock on to what is in it.</param>
/// <param name="camera">The camera, which movement is relative to.</param>
internal sealed partial class PlayerControls(IInputBindings keys, CommandMenu menu, WorldView world, CameraRig camera) : Node, IInputSource
{
    private readonly float lockRange = 30;
    private readonly int skipFrom = 22;
    private readonly PlayerState nobody = new();
    private readonly Spectator spectator = new(world);
    private InputButtons latched;
    private CommandCode queued;
    private bool isAttackKept;
    private bool isPressKept;
    private bool isDodgeKept;
    private bool isSprinting;
    private int heldFor;
    private bool wasWatching;

    /// <summary>The cursor of the command menu moved or a page opened or closed.</summary>
    public event Action? Moved;

    /// <summary>A command was given.</summary>
    public event Action? Confirmed;

    /// <summary>A command was asked for that cannot be given right now.</summary>
    public event Action? Denied;

    /// <summary>Happens when the player goes up or down among the answers of a talk.</summary>
    public event Action<int>? Turned;

    /// <summary>Happens when the player gives the answer that is chosen.</summary>
    public event Action? Answered;

    /// <summary>Happens when the player does not want to wait for the rest of a line.</summary>
    public event Action? Hurried;

    /// <summary>Whether the player's hands are on the game rather than on a menu over it.</summary>
    public bool IsEnabled
    {
        get;
        set
        {
            // What closed the menu may still be held, and is not meant for the hero.
            isPressKept |= value && !field;
            isDodgeKept |= value && !field;
            field = value;
        }
    } = true;

    /// <summary>Whether somebody waits for the player's answer, so that the buttons choose one.</summary>
    public bool IsAsked { get; set; }

    /// <summary>Whether a line is still being written out, so that the next press only finishes it.</summary>
    public bool IsReading { get; set; }

    /// <summary>Whether the story is told rather than a match fought, where the keys for tonic and ether stand for bread and jam.</summary>
    public bool IsStory
    {
        get => menu.IsStory;
        set => menu.IsStory = value;
    }

    private bool IsListening => world.Self is { Action: PlayerAction.Talk };

    private bool IsWatching => world.Self is { IsWatching: true };

    /// <summary>The entity locked on to, or the one who is followed by somebody who only looks on, or zero.</summary>
    public int Target { get; private set; }

    /// <summary>Gives a command from a menu that lies over the game.</summary>
    /// <param name="code">The command.</param>
    public void Order(CommandCode code)
    {
        if (menu.IsAllowed(code))
        {
            queued = code;
        }
    }

    /// <inheritdoc />
    public PlayerInput Sample()
    {
        if (!IsEnabled || IsWatching)
        {
            CommandCode ordered = IsWatching ? CommandCode.None : queued;
            latched = InputButtons.None;
            queued = CommandCode.None;
            isSprinting = false;
            return PlayerInput.From(InputButtons.None, Vector3.Zero, Target, ordered);
        }

        InputButtons buttons = latched;
        latched = InputButtons.None;
        isAttackKept &= Input.IsActionPressed(keys.Attack);

        heldFor = Input.IsActionPressed(keys.Attack) || Input.IsActionPressed(keys.Jump) || Input.IsActionPressed(keys.Reaction) ? heldFor + 1 : 0;

        // Whoever keeps the button pressed does not want to see the scene, which the host is told with a button that means nothing else in a talk.
        if (world.Drama is not null && heldFor > skipFrom && !IsAsked)
        {
            queued = CommandCode.None;
            return PlayerInput.From(InputButtons.Guard, Vector3.Zero, Target);
        }

        if (IsListening && (IsAsked || IsReading))
        {
            queued = CommandCode.None;
            latched = InputButtons.None;
            return PlayerInput.From(InputButtons.None, Vector3.Zero, Target);
        }

        if (Input.IsActionPressed(keys.Attack) && !isAttackKept && (menu.IsAttackChosen || IsListening))
        {
            buttons |= InputButtons.Attack;
        }

        buttons |= Input.IsActionPressed(keys.Jump) ? InputButtons.Jump : InputButtons.None;
        buttons |= Input.IsActionPressed(keys.Dash) ? InputButtons.Guard | InputButtons.Sprint : InputButtons.None;
        buttons = Input.IsActionPressed(keys.Guard) ? (buttons | InputButtons.Guard) & ~InputButtons.Sprint : buttons;
        buttons |= Input.IsActionPressed(keys.Reaction) ? InputButtons.Reaction : InputButtons.None;

        // The press that finished a line or gave an answer is spent, for as long as it lasts.
        isPressKept &= Input.IsActionPressed(keys.Attack) || Input.IsActionPressed(keys.Jump) || Input.IsActionPressed(keys.Reaction);

        if (isPressKept)
        {
            buttons &= ~(InputButtons.Attack | InputButtons.Jump | InputButtons.Reaction);
        }

        // What closed a menu may be the button to dodge with as well. In a scene the same one would mean that it is to be skipped.
        isDodgeKept &= Input.IsActionPressed(keys.Guard) || Input.IsActionPressed(keys.Dash);

        if (isDodgeKept || world.Drama is not null)
        {
            buttons &= ~(InputButtons.Guard | InputButtons.Sprint);
        }

        Vector2 stick = Input.GetVector(keys.MoveLeft, keys.MoveRight, keys.MoveForward, keys.MoveBack);

        // A stick is hard to keep pressed while it is pushed, so one press lasts until it is let go.
        isSprinting &= stick.Length() > 0.3f;
        buttons |= isSprinting && !buttons.HasFlag(InputButtons.Guard) && world.Drama is null ? InputButtons.Sprint : InputButtons.None;
        Vector3 wish = (Heading.Right(camera.Yaw) * stick.X) - (Heading.Forward(camera.Yaw) * stick.Y);
        CommandCode command = queued;
        queued = CommandCode.None;
        return PlayerInput.From(buttons, wish, Target, command);
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        menu.Refresh(world.Self ?? nobody);

        if (IsWatching)
        {
            spectator.Refresh();
            Target = spectator.Watched;
            wasWatching = true;
            return;
        }

        if (wasWatching)
        {
            wasWatching = false;
            Target = 0;
        }

        if (Target != 0 && !world.Targets.Any(target => target.Id == Target && target.Center.DistanceTo(world.SelfPosition) < lockRange * 1.3f))
        {
            Target = 0;
        }
    }

    /// <inheritdoc />
    public override void _UnhandledInput(InputEvent @event)
    {
        if (!IsEnabled)
        {
            return;
        }

        if (IsListening && Listen(@event))
        {
            return;
        }

        if (IsWatching)
        {
            Watch(@event);
            return;
        }

        if (@event.IsActionPressed(keys.Attack))
        {
            if (menu.IsAttackChosen || IsListening)
            {
                latched |= InputButtons.Attack;
            }
            else
            {
                Confirm();
            }
        }
        else if (@event.IsActionPressed(keys.Jump))
        {
            latched |= InputButtons.Jump;
        }
        else if (@event.IsActionPressed(keys.Guard))
        {
            latched |= InputButtons.Guard;
        }
        else if (@event.IsActionPressed(keys.Dash))
        {
            latched |= InputButtons.Guard | InputButtons.Sprint;
        }
        else if (@event.IsActionPressed(keys.Sprint))
        {
            isSprinting = !isSprinting;
        }
        else if (@event.IsActionPressed(keys.Reaction))
        {
            latched |= InputButtons.Reaction;
        }
        else if (@event.IsActionPressed(keys.MenuUp))
        {
            menu.Move(-1);
            Moved?.Invoke();
        }
        else if (@event.IsActionPressed(keys.MenuDown))
        {
            menu.Move(1);
            Moved?.Invoke();
        }
        else if (@event.IsActionPressed(keys.MenuConfirm) && !menu.IsAttackChosen)
        {
            Confirm();
        }
        else if (@event.IsActionPressed(keys.MenuBack) && menu.Back())
        {
            Moved?.Invoke();
        }
        else if (@event.IsActionPressed(keys.Lock))
        {
            Target = Target != 0 ? 0 : Pick(0);
            Moved?.Invoke();
        }
        else if (@event.IsActionPressed(keys.Switch))
        {
            Target = Pick(Target);
            Moved?.Invoke();
        }
        else
        {
            foreach ((StringName action, CommandCode code) in keys.Shortcuts)
            {
                if (@event.IsActionPressed(action))
                {
                    Give(IsStory ? code switch { CommandCode.Tonic => CommandCode.Bread, CommandCode.Ether => CommandCode.Jam, _ => code } : code);
                }
            }
        }
    }

    // Whoever looks on goes from one fighter to the next.
    private void Watch(InputEvent input)
    {
        int step = input.IsActionPressed(keys.Attack) || input.IsActionPressed(keys.Switch) || input.IsActionPressed(keys.Lock) || input.IsActionPressed(keys.MenuDown) || input.IsActionPressed(keys.MenuConfirm) ? 1
            : input.IsActionPressed(keys.Guard) || input.IsActionPressed(keys.Dash) || input.IsActionPressed(keys.MenuUp) || input.IsActionPressed(keys.MenuBack) ? -1
            : 0;

        if (step != 0)
        {
            spectator.Turn(step);
            Target = spectator.Watched;
            Moved?.Invoke();
        }
    }

    // What the buttons mean while somebody speaks. Returns whether that was all they mean.
    private bool Listen(InputEvent input)
    {
        bool isGoing = input.IsActionPressed(keys.Attack) || input.IsActionPressed(keys.Reaction) || input.IsActionPressed(keys.Jump);

        if (IsReading && isGoing)
        {
            isPressKept = true;
            Hurried?.Invoke();
            return true;
        }

        if (!IsAsked)
        {
            return false;
        }

        if (isGoing || input.IsActionPressed(keys.MenuConfirm))
        {
            isPressKept = true;
            Answered?.Invoke();
        }
        else if (input.IsActionPressed(keys.MenuUp) || input.IsActionPressed(keys.MoveForward))
        {
            Turned?.Invoke(-1);
        }
        else if (input.IsActionPressed(keys.MenuDown) || input.IsActionPressed(keys.MoveBack))
        {
            Turned?.Invoke(1);
        }

        return true;
    }

    private void Confirm()
    {
        MenuPage before = menu.Page;
        int row = menu.Cursor;
        bool wasEnabled = row < menu.Rows.Count && menu.Rows[row].IsEnabled;
        CommandCode code = menu.Confirm();
        isAttackKept = true;

        if (code != CommandCode.None)
        {
            queued = code;
            Confirmed?.Invoke();
        }
        else if (menu.Page != before && wasEnabled)
        {
            Moved?.Invoke();
        }
        else
        {
            Denied?.Invoke();
        }
    }

    private void Give(CommandCode code)
    {
        if (menu.IsAllowed(code))
        {
            queued = code;
            Confirmed?.Invoke();
        }
        else
        {
            Denied?.Invoke();
        }
    }

    // The target nearest to the middle of the picture, or, when one is locked on to already, the next one to its right.
    private int Pick(int current)
    {
        Vector3 eye = camera.Lens.GlobalPosition;
        Vector3 ahead = -camera.Lens.GlobalBasis.Z;
        float currentAngle = 0;
        List<(int Id, float Angle, float Score)> found = [];

        foreach (TargetInfo target in world.Targets)
        {
            Vector3 away = target.Center - eye;
            float far = target.Center.DistanceTo(world.SelfPosition);

            if (far > lockRange || away.LengthSquared() < 0.01f)
            {
                continue;
            }

            float off = ahead.AngleTo(away.Normalized());
            float side = Heading.Wrap(Heading.Of(ahead) - Heading.Of(away));
            found.Add((target.Id, side, (off * 9) + (far * 0.3f) + (target.IsFoe ? 0 : 2)));

            if (target.Id == current)
            {
                currentAngle = side;
            }
        }

        if (found.Count == 0)
        {
            return 0;
        }

        if (current == 0 || found.All(entry => entry.Id != current))
        {
            return found.MinBy(entry => entry.Score).Id;
        }

        (int Id, float Angle, float Score)[] others = [.. found.Where(entry => entry.Id != current)];
        return others.Length == 0 ? current : others.MinBy(entry => Mathf.PosMod(entry.Angle - currentAngle, MathF.Tau)).Id;
    }
}
