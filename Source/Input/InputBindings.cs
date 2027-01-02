namespace Markwardt.LingeringSky;

/// <summary>The names of the game's input actions and the keys and buttons they start out on.</summary>
internal interface IInputBindings
{
    /// <summary>Run to the left.</summary>
    StringName MoveLeft { get; }

    /// <summary>Run to the right.</summary>
    StringName MoveRight { get; }

    /// <summary>Run away from the camera.</summary>
    StringName MoveForward { get; }

    /// <summary>Run toward the camera.</summary>
    StringName MoveBack { get; }

    /// <summary>Turn the camera to the left.</summary>
    StringName LookLeft { get; }

    /// <summary>Turn the camera to the right.</summary>
    StringName LookRight { get; }

    /// <summary>Tilt the camera up.</summary>
    StringName LookUp { get; }

    /// <summary>Tilt the camera down.</summary>
    StringName LookDown { get; }

    /// <summary>Attack, or confirm the chosen command.</summary>
    StringName Attack { get; }

    /// <summary>Jump and glide.</summary>
    StringName Jump { get; }

    /// <summary>Guard and dodge, in a fight or not.</summary>
    StringName Guard { get; }

    /// <summary>Guard and dodge in a fight, and sprint outside of one.</summary>
    StringName Dash { get; }

    /// <summary>Sprint and nothing else.</summary>
    StringName Sprint { get; }

    /// <summary>The reaction command.</summary>
    StringName Reaction { get; }

    /// <summary>Lock on to a target, or let go of it.</summary>
    StringName Lock { get; }

    /// <summary>Lock on to the next target.</summary>
    StringName Switch { get; }

    /// <summary>Move the cursor of the command menu up.</summary>
    StringName MenuUp { get; }

    /// <summary>Move the cursor of the command menu down.</summary>
    StringName MenuDown { get; }

    /// <summary>Confirm the chosen command without the attack button.</summary>
    StringName MenuConfirm { get; }

    /// <summary>Close the open page of the command menu.</summary>
    StringName MenuBack { get; }

    /// <summary>Start the match, or return to the lobby after one.</summary>
    StringName Start { get; }

    /// <summary>Open the pause menu.</summary>
    StringName Pause { get; }

    /// <summary>Show or hide the measurements of the connection.</summary>
    StringName Stats { get; }

    /// <summary>The actions that give a command at once, and the commands they give.</summary>
    IReadOnlyList<(StringName Action, CommandCode Code)> Shortcuts { get; }

    /// <summary>What the player can put on other keys and buttons, in the order it is listed.</summary>
    IReadOnlyList<Rebindable> Rebindables { get; }

    /// <summary>
    /// What the player has put on other keys and buttons, as text that can be kept. Empty when everything is as it came. What cannot
    /// be read of it is left out.
    /// </summary>
    string Overrides { get; set; }

    /// <summary>How far a stick has to be pushed before it counts, from zero to one.</summary>
    float DeadZone { get; set; }

    /// <summary>A line for each thing a player can do, with the keys and buttons for it, for the controls page.</summary>
    IReadOnlyList<(string What, string Keys, string Pad)> Help { get; }

    /// <summary>Whether the player last used a gamepad, so that hints name its buttons.</summary>
    bool IsPad { get; }

    /// <summary>Opens and closes the pages of the hero in the story, the rules in the lobby and the scores in a battle.</summary>
    StringName Pack { get; }

    /// <summary>Turn to the page before, in a menu that has several.</summary>
    StringName PageBack { get; }

    /// <summary>Turn to the next page.</summary>
    StringName PageOn { get; }

    /// <summary>
    /// Makes the actions known to the engine, and lets the keys the hero is walked with move the cursor of menus as the arrows do.
    /// Doing so twice changes nothing.
    /// </summary>
    void Install();

    /// <summary>Names what an action is on.</summary>
    /// <param name="action">The action.</param>
    /// <param name="isPad">Whether the gamepad's buttons are asked for rather than keys and mouse buttons.</param>
    /// <returns>The keys or buttons, or "none".</returns>
    string Label(StringName action, bool isPad);

    /// <summary>Whether an input can be given to an action. Those that the menus and the game itself need cannot.</summary>
    /// <param name="input">The key or button.</param>
    /// <returns>Whether it can.</returns>
    bool CanBind(InputEvent input);

    /// <summary>
    /// Puts an action on a key or button, in place of all it was on of the same kind. Whatever else was on it loses it, and takes
    /// over what the action had when nothing is left to it. An action that is on nothing cannot take the only key of another.
    /// </summary>
    /// <param name="action">One of <see cref="Rebindables"/>.</param>
    /// <param name="input">A key or mouse button, or a gamepad button or trigger.</param>
    /// <returns>Whether it was done.</returns>
    bool Rebind(StringName action, InputEvent input);

    /// <summary>Takes note of what the player uses.</summary>
    /// <param name="input">Something the player did.</param>
    void Notice(InputEvent input);

    /// <summary>Names a button the way it is written on what the player uses.</summary>
    /// <param name="token">What it does, as the hints write it.</param>
    /// <returns>The button.</returns>
    string Name(string token);

    /// <summary>Gets what is written on a button itself, for a picture of it.</summary>
    /// <param name="token">What it does in a menu.</param>
    /// <returns>A word or a letter.</returns>
    string Cap(string token);
}

/// <inheritdoc cref="IInputBindings" />
internal sealed class InputBindings : IInputBindings
{
    private readonly Dictionary<(string Action, bool IsPad), List<InputEvent>> changed = [];
    private readonly Dictionary<string, (string Key, string Pad)> caps = new()
    {
        ["before"] = ("Q", "LB"),
        ["next"] = ("E", "RB"),
        ["choose"] = ("Enter", "A"),
        ["back"] = ("Esc", "B"),
        ["turn"] = ("Drag", "R")
    };
    private readonly Dictionary<MouseButton, (string Short, string Long)> clicks = new()
    {
        [MouseButton.Left] = ("Left mouse", "the left mouse button"),
        [MouseButton.Right] = ("Right mouse", "the right mouse button"),
        [MouseButton.Middle] = ("Middle mouse", "the middle mouse button"),
        [MouseButton.WheelUp] = ("Wheel up", "the mouse wheel, up"),
        [MouseButton.WheelDown] = ("Wheel down", "the mouse wheel, down"),
        [MouseButton.WheelLeft] = ("Wheel left", "the mouse wheel, left"),
        [MouseButton.WheelRight] = ("Wheel right", "the mouse wheel, right"),
        [MouseButton.Xbutton1] = ("Mouse 4", "mouse button 4"),
        [MouseButton.Xbutton2] = ("Mouse 5", "mouse button 5")
    };
    private readonly Dictionary<JoyButton, (string Short, string Long)> buttons = new()
    {
        [JoyButton.A] = ("A", "A"),
        [JoyButton.B] = ("B", "B"),
        [JoyButton.X] = ("X", "X"),
        [JoyButton.Y] = ("Y", "Y"),
        [JoyButton.Back] = ("Back", "Back"),
        [JoyButton.Start] = ("Start", "Start"),
        [JoyButton.LeftStick] = ("Left stick press", "the left stick press"),
        [JoyButton.RightStick] = ("Right stick press", "the right stick press"),
        [JoyButton.LeftShoulder] = ("Left bumper", "the left bumper"),
        [JoyButton.RightShoulder] = ("Right bumper", "the right bumper"),
        [JoyButton.DpadUp] = ("D-pad up", "D-pad up"),
        [JoyButton.DpadDown] = ("D-pad down", "D-pad down"),
        [JoyButton.DpadLeft] = ("D-pad left", "D-pad left"),
        [JoyButton.DpadRight] = ("D-pad right", "D-pad right")
    };
    private readonly List<(StringName Action, InputEvent Key)> steering = [];
    private float deadZone = 0.25f;

    /// <inheritdoc />
    public StringName MoveLeft { get; } = "move_left";

    /// <inheritdoc />
    public StringName MoveRight { get; } = "move_right";

    /// <inheritdoc />
    public StringName MoveForward { get; } = "move_forward";

    /// <inheritdoc />
    public StringName MoveBack { get; } = "move_back";

    /// <inheritdoc />
    public StringName LookLeft { get; } = "look_left";

    /// <inheritdoc />
    public StringName LookRight { get; } = "look_right";

    /// <inheritdoc />
    public StringName LookUp { get; } = "look_up";

    /// <inheritdoc />
    public StringName LookDown { get; } = "look_down";

    /// <inheritdoc />
    public StringName Attack { get; } = "attack";

    /// <inheritdoc />
    public StringName Jump { get; } = "jump";

    /// <inheritdoc />
    public StringName Guard { get; } = "guard";

    /// <inheritdoc />
    public StringName Dash { get; } = "guard_or_sprint";

    /// <inheritdoc />
    public StringName Sprint { get; } = "sprint";

    /// <inheritdoc />
    public StringName Reaction { get; } = "reaction";

    /// <inheritdoc />
    public StringName Lock { get; } = "lock_on";

    /// <inheritdoc />
    public StringName Switch { get; } = "switch_target";

    /// <inheritdoc />
    public StringName MenuUp { get; } = "menu_up";

    /// <inheritdoc />
    public StringName MenuDown { get; } = "menu_down";

    /// <inheritdoc />
    public StringName MenuConfirm { get; } = "menu_confirm";

    /// <inheritdoc />
    public StringName MenuBack { get; } = "menu_back";

    /// <inheritdoc />
    public StringName Start { get; } = "start_match";

    /// <inheritdoc />
    public StringName Pack { get; } = "open_pack";

    /// <inheritdoc />
    public StringName PageBack { get; } = "page_back";

    /// <inheritdoc />
    public StringName PageOn { get; } = "page_on";

    /// <inheritdoc />
    public bool IsPad { get; private set; }

    /// <inheritdoc />
    public StringName Pause { get; } = "pause";

    /// <inheritdoc />
    public StringName Stats { get; } = "net_stats";

    /// <inheritdoc />
    public IReadOnlyList<(StringName Action, CommandCode Code)> Shortcuts { get; } =
    [
        ("spell_flare", CommandCode.Flare),
        ("spell_frost", CommandCode.Frost),
        ("spell_volt", CommandCode.Volt),
        ("spell_mend", CommandCode.Mend),
        ("spell_pull", CommandCode.Pull),
        ("spell_mirror", CommandCode.Mirror),
        ("item_tonic", CommandCode.Tonic),
        ("item_ether", CommandCode.Ether),
        ("form_ember", CommandCode.Ember),
        ("form_tide", CommandCode.Tide),
        ("form_revert", CommandCode.Revert)
    ];

    /// <inheritdoc />
    public IReadOnlyList<Rebindable> Rebindables => field ??=
    [
        new(MoveForward, "Run forward", false),
        new(MoveBack, "Run back", false),
        new(MoveLeft, "Run left", false),
        new(MoveRight, "Run right", false),
        new(Attack, "Attack / confirm command"),
        new(Jump, "Jump and glide"),
        new(Dash, "Guard, dodge and sprint"),
        new(Guard, "Guard and dodge only"),
        new(Sprint, "Sprint only"),
        new(Reaction, "Reaction command"),
        new(Lock, "Lock on / let go"),
        new(Switch, "Next target"),
        new(Pack, "Hero, rules and scores"),
        new(MenuUp, "Command menu up"),
        new(MenuDown, "Command menu down"),
        new(MenuConfirm, "Command menu confirm"),
        new(MenuBack, "Command menu back"),
        .. Shortcuts.Zip(["Flare", "Frost", "Volt", "Mend", "Pull", "Mirror", "Tonic / bread", "Ether / jam", "Ember form", "Tide form", "Revert form"], (shortcut, what) => new Rebindable(shortcut.Action, what))
    ];

    /// <inheritdoc />
    public string Overrides
    {
        get => string.Join(';', changed.OrderBy(entry => entry.Key.Action, StringComparer.Ordinal).ThenBy(entry => entry.Key.IsPad).Select(entry => $"{entry.Key.Action}/{(entry.Key.IsPad ? 'p' : 'b')}={string.Join('+', entry.Value.Select(Code))}"));
        set
        {
            changed.Clear();

            foreach (string entry in value.Split(';', StringSplitOptions.RemoveEmptyEntries))
            {
                string[] parts = entry.Split('=');
                string[] place = parts[0].Split('/');

                if (parts.Length == 2 && place is [string action, "b" or "p"] && Rebindables.Any(rebindable => rebindable.Action == action && (rebindable.HasPad || place[1] == "b")))
                {
                    bool isPad = place[1] == "p";
                    changed[(action, isPad)] = [.. parts[1].Split('+', StringSplitOptions.RemoveEmptyEntries).Select(Read).OfType<InputEvent>().Where(input => IsPadInput(input) == isPad && CanBind(input))];
                }
            }

            foreach (Rebindable rebindable in Rebindables)
            {
                Put(rebindable.Action);
            }
        }
    }

    /// <inheritdoc />
    public float DeadZone
    {
        get => deadZone;
        set
        {
            deadZone = value;

            foreach (StringName action in new[] { MoveLeft, MoveRight, MoveForward, MoveBack, LookLeft, LookRight, LookUp, LookDown })
            {
                if (InputMap.HasAction(action))
                {
                    InputMap.ActionSetDeadzone(action, value);
                }
            }
        }
    }

    /// <inheritdoc />
    public IReadOnlyList<(string What, string Keys, string Pad)> Help =>
    [
        ("Run", Running(), "Left stick"),
        ("Camera", "Mouse", "Right stick"),
        ("Attack / confirm command", Label(Attack, false), Label(Attack, true)),
        ("Jump, again in the air, hold to glide", Label(Jump, false), Label(Jump, true)),
        ("Guard (hold, still) / dodge (running) / air slide", Listed(false, Dash, Guard), Listed(true, Dash, Guard)),
        ("Sprint (hold, running, out of a fight)", Listed(false, Dash, Sprint), Listed(true, Dash, Sprint)),
        ("Reaction command", Label(Reaction, false), Label(Reaction, true)),
        ("Lock on / let go", Label(Lock, false), Label(Lock, true)),
        ("Next target", Label(Switch, false), Label(Switch, true)),
        ("Command menu up / down", Moved(false) ? $"{Label(MenuUp, false)} / {Label(MenuDown, false)}" : "Arrows, mouse wheel", Moved(true) ? $"{Label(MenuUp, true)} / {Label(MenuDown, true)}" : "D-pad"),
        ("Command menu confirm / back", $"{Label(MenuConfirm, false)} / {Label(MenuBack, false)}", $"{Label(MenuConfirm, true)} / {Label(MenuBack, true)}"),
        ("Spells: Flare, Frost, Volt, Mend, Pull, Mirror", string.Join(' ', Shortcuts.Take(6).Select(shortcut => Label(shortcut.Action, false))), "Command menu"),
        ("Tonic / Ether", $"{Label(Shortcuts[6].Action, false)} / {Label(Shortcuts[7].Action, false)}", "Command menu"),
        ("Ember / Tide / revert", string.Join(" / ", Shortcuts.Skip(8).Select(shortcut => Label(shortcut.Action, false))), "Command menu"),
        ("Bread / jam, in the story", $"{Label(Shortcuts[6].Action, false)} / {Label(Shortcuts[7].Action, false)}", "Command menu"),
        ("Your hero in the story, rules in the lobby, scores", Label(Pack, false), Label(Pack, true)),
        ("Next / previous fighter, while you look on", "Attack / guard", $"{Label(Attack, true)} / {Label(Dash, true)}"),
        ("Start the battle (leader)", "Enter", "Start"),
        ("Pause", "Escape", "Back"),
        ("Connection figures", "F3", "")
    ];

    /// <inheritdoc />
    public void Install()
    {
        foreach ((StringName action, InputEvent[] events) in Usual())
        {
            if (!InputMap.HasAction(action))
            {
                InputMap.AddAction(action, deadZone);
                Array.ForEach(events, input => InputMap.ActionAddEvent(action, input));
            }
        }

        foreach (Rebindable rebindable in Rebindables)
        {
            Put(rebindable.Action);
        }

        DeadZone = deadZone;

        // The engine moves the cursor of its menus with a gamepad, but binds no button to choose or to go back.
        Lend("ui_accept", Pad(JoyButton.A));
        Lend("ui_cancel", Pad(JoyButton.B));
        Steer();
    }

    /// <inheritdoc />
    public string Label(StringName action, bool isPad)
        => Listed(isPad, action);

    /// <inheritdoc />
    public bool CanBind(InputEvent input)
        => input switch
        {
            InputEventKey key => key.PhysicalKeycode is not (Godot.Key.None or Godot.Key.Escape or Godot.Key.Enter or Godot.Key.KpEnter or Godot.Key.F3),
            InputEventMouseButton click => click.ButtonIndex != MouseButton.None,
            InputEventJoypadButton button => button.ButtonIndex is not (JoyButton.Back or JoyButton.Start or JoyButton.Guide or JoyButton.Invalid),
            InputEventJoypadMotion motion => motion.Axis is JoyAxis.TriggerLeft or JoyAxis.TriggerRight,
            _ => false
        };

    /// <inheritdoc />
    public bool Rebind(StringName action, InputEvent input)
    {
        if (!CanBind(input) || Read(Code(input)) is not { } given)
        {
            return false;
        }

        bool isPad = IsPadInput(given);
        List<InputEvent> had = Held(action, isPad);
        had.RemoveAll(held => Code(held) == Code(given));
        (StringName Action, List<InputEvent> Left)[] others = [.. Rebindables.Where(rebindable => rebindable.Action != action && (rebindable.HasPad || !isPad) && Held(rebindable.Action, isPad).Exists(held => Code(held) == Code(given))).Select(rebindable => (rebindable.Action, Held(rebindable.Action, isPad).FindAll(held => Code(held) != Code(given))))];

        // An action that is on nothing yet has nothing to hand over, and would leave the other one without any key.
        if (had.Count == 0 && others.Any(other => other.Left.Count == 0))
        {
            return false;
        }

        foreach ((StringName other, List<InputEvent> left) in others)
        {
            changed[(other.ToString(), isPad)] = left.Count > 0 ? left : had;
            Put(other);
        }

        changed[(action.ToString(), isPad)] = [given];
        Put(action);
        return true;
    }

    /// <inheritdoc />
    public void Notice(InputEvent input)
        => IsPad = input switch
        {
            InputEventJoypadButton => true,
            InputEventJoypadMotion { AxisValue: > 0.5f or < -0.5f } => true,
            InputEventKey or InputEventMouseButton => false,
            _ => IsPad
        };

    /// <inheritdoc />
    public string Name(string token)
        => token switch
        {
            "move" => IsPad ? "the left stick" : Running(),
            "look" => IsPad ? "the right stick" : "the mouse",
            "attack" => First(Attack),
            "jump" => First(Jump),
            "guard" or "sprint" => First(Dash),
            "reaction" => First(Reaction),
            "lock" => First(Lock),
            "menu" => !Moved(IsPad) ? IsPad ? "the D-pad" : "the arrow keys" : $"{First(MenuUp)} and {First(MenuDown)}",
            "pack" => First(Pack),
            "start" => IsPad ? "Start" : "Enter",
            "bread" => IsPad ? "Items" : First(Shortcuts[6].Action),
            "jam" => IsPad ? "Items" : First(Shortcuts[7].Action),
            _ => token
        };

    /// <inheritdoc />
    public string Cap(string token)
        => token == "close" ? IsPad ? "B" : Held(Pack, false) is [InputEvent first, ..] ? Short(first) : "Esc"
            : caps.TryGetValue(token, out (string Key, string Pad) cap) ? IsPad ? cap.Pad : cap.Key : token;

    // The keys and buttons every action starts out on.
    private IEnumerable<(StringName Action, InputEvent[] Events)> Usual()
    {
        yield return (MoveLeft, [Key(Godot.Key.A), Axis(JoyAxis.LeftX, -1)]);
        yield return (MoveRight, [Key(Godot.Key.D), Axis(JoyAxis.LeftX, 1)]);
        yield return (MoveForward, [Key(Godot.Key.W), Axis(JoyAxis.LeftY, -1)]);
        yield return (MoveBack, [Key(Godot.Key.S), Axis(JoyAxis.LeftY, 1)]);
        yield return (LookLeft, [Axis(JoyAxis.RightX, -1)]);
        yield return (LookRight, [Axis(JoyAxis.RightX, 1)]);
        yield return (LookUp, [Axis(JoyAxis.RightY, -1)]);
        yield return (LookDown, [Axis(JoyAxis.RightY, 1)]);
        yield return (Attack, [Mouse(MouseButton.Left), Key(Godot.Key.J), Pad(JoyButton.A)]);
        yield return (Jump, [Key(Godot.Key.Space), Pad(JoyButton.B)]);
        yield return (Guard, [Mouse(MouseButton.Right)]);
        yield return (Dash, [Key(Godot.Key.Shift), Pad(JoyButton.X)]);
        yield return (Sprint, [Pad(JoyButton.LeftStick)]);
        yield return (Reaction, [Key(Godot.Key.E), Pad(JoyButton.Y)]);
        yield return (Lock, [Key(Godot.Key.Q), Mouse(MouseButton.Middle), Pad(JoyButton.RightShoulder)]);
        yield return (Switch, [Key(Godot.Key.R), Pad(JoyButton.RightStick)]);
        yield return (MenuUp, [Key(Godot.Key.Up), Mouse(MouseButton.WheelUp), Pad(JoyButton.DpadUp)]);
        yield return (MenuDown, [Key(Godot.Key.Down), Mouse(MouseButton.WheelDown), Pad(JoyButton.DpadDown)]);
        yield return (MenuConfirm, [Key(Godot.Key.Right), Pad(JoyButton.DpadRight)]);
        yield return (MenuBack, [Key(Godot.Key.C), Key(Godot.Key.Left), Pad(JoyButton.DpadLeft)]);
        yield return (Start, [Key(Godot.Key.Enter), Key(Godot.Key.KpEnter), Pad(JoyButton.Start)]);
        yield return (Pause, [Key(Godot.Key.Escape), Pad(JoyButton.Back)]);
        yield return (Pack, [Key(Godot.Key.Tab), Key(Godot.Key.I), Pad(JoyButton.LeftShoulder)]);
        yield return (PageBack, [Key(Godot.Key.Q), Pad(JoyButton.LeftShoulder)]);
        yield return (PageOn, [Key(Godot.Key.E), Pad(JoyButton.RightShoulder)]);
        yield return (Stats, [Key(Godot.Key.F3)]);
        Key[] keys = [Godot.Key.Key1, Godot.Key.Key2, Godot.Key.Key3, Godot.Key.Key4, Godot.Key.Key5, Godot.Key.Key6, Godot.Key.Z, Godot.Key.X, Godot.Key.F, Godot.Key.G, Godot.Key.V];

        for (int index = 0; index < Shortcuts.Count; index++)
        {
            yield return (Shortcuts[index].Action, [Key(keys[index])]);
        }
    }

    // What an action is on, of one of the two kinds: what the player put there, or else what it started out on. Sticks are left out.
    private List<InputEvent> Held(StringName action, bool isPad)
        => changed.TryGetValue((action.ToString(), isPad), out List<InputEvent>? mine)
            ? [.. mine]
            : [.. Usual().Where(usual => usual.Action == action).SelectMany(usual => usual.Events).Where(input => IsPadInput(input) == isPad && CanBindOrFixed(input))];

    private bool CanBindOrFixed(InputEvent input)
        => input is not InputEventJoypadMotion motion || motion.Axis is JoyAxis.TriggerLeft or JoyAxis.TriggerRight;

    // Tells the engine what a rebindable action is on now. The sticks stay on what they steer.
    private void Put(StringName action)
    {
        if (!InputMap.HasAction(action))
        {
            return;
        }

        InputMap.ActionEraseEvents(action);
        IEnumerable<InputEvent> sticks = Usual().Where(usual => usual.Action == action).SelectMany(usual => usual.Events).Where(input => !CanBindOrFixed(input));

        foreach (InputEvent input in Held(action, false).Concat(Held(action, true)).Concat(sticks))
        {
            InputMap.ActionAddEvent(action, input);
        }

        Steer();
    }

    // Gives the directions of the engine's menus the keys that movement is on now, and takes back those it had from here before.
    private void Steer()
    {
        foreach ((StringName action, InputEvent key) in steering)
        {
            InputMap.ActionEraseEvent(action, key);
        }

        steering.Clear();
        StringName[] pages = [PageBack, PageOn];

        foreach ((StringName walk, StringName step) in new (StringName, StringName)[] { (MoveLeft, "ui_left"), (MoveRight, "ui_right"), (MoveForward, "ui_up"), (MoveBack, "ui_down") })
        {
            // A key that turns the pages of a menu keeps doing that.
            foreach (InputEvent key in Held(walk, false).Where(input => input is InputEventKey && !pages.Any(page => InputMap.HasAction(page) && InputMap.ActionHasEvent(page, input))))
            {
                if (!InputMap.ActionHasEvent(step, key))
                {
                    InputMap.ActionAddEvent(step, key);
                    steering.Add((step, key));
                }
            }
        }
    }

    private bool Moved(bool isPad)
        => changed.ContainsKey((MenuUp.ToString(), isPad)) || changed.ContainsKey((MenuDown.ToString(), isPad));

    private string Running()
        => string.Join(' ', new[] { MoveForward, MoveLeft, MoveBack, MoveRight }.Select(action => Held(action, false) is [InputEvent first, ..] ? Short(first) : "none"));

    private string Listed(bool isPad, params StringName[] actions)
    {
        string[] names = [.. actions.SelectMany(action => Held(action, isPad)).Select(Short).Distinct()];
        return names.Length > 0 ? string.Join(", ", names) : "none";
    }

    // What a hint calls an action: by the first of what it is on, in whatever is in use.
    private string First(StringName action)
        => Held(action, IsPad) is [InputEvent first, ..] ? Long(first) : IsPad ? "no button" : "no key";

    private string Short(InputEvent input)
        => input switch
        {
            InputEventKey key => KeyName(key.PhysicalKeycode),
            InputEventMouseButton click => clicks.TryGetValue(click.ButtonIndex, out (string Short, string Long) name) ? name.Short : $"Mouse {(int)click.ButtonIndex}",
            InputEventJoypadButton button => buttons.TryGetValue(button.ButtonIndex, out (string Short, string Long) name) ? name.Short : $"Button {(int)button.ButtonIndex}",
            InputEventJoypadMotion motion => motion.Axis == JoyAxis.TriggerLeft ? "Left trigger" : "Right trigger",
            _ => "none"
        };

    private string Long(InputEvent input)
        => input switch
        {
            InputEventMouseButton click => clicks.TryGetValue(click.ButtonIndex, out (string Short, string Long) name) ? name.Long : $"mouse button {(int)click.ButtonIndex}",
            InputEventJoypadButton button => buttons.TryGetValue(button.ButtonIndex, out (string Short, string Long) name) ? name.Long : $"button {(int)button.ButtonIndex}",
            InputEventJoypadMotion motion => motion.Axis == JoyAxis.TriggerLeft ? "the left trigger" : "the right trigger",
            _ => Short(input)
        };

    // Keys are bound by where they are and named by what is printed on them in the player's layout.
    private string KeyName(Key physical)
    {
        Key printed = DisplayServer.GetName() == "headless" ? physical : DisplayServer.KeyboardGetKeycodeFromPhysical(physical);
        string name = OS.GetKeycodeString(printed);
        return printed is Godot.Key.Up or Godot.Key.Down or Godot.Key.Left or Godot.Key.Right ? $"{name} arrow" : name;
    }

    private bool IsPadInput(InputEvent input)
        => input is InputEventJoypadButton or InputEventJoypadMotion;

    // The text a key or button is kept as.
    private string Code(InputEvent input)
        => input switch
        {
            InputEventKey key => $"k{(long)key.PhysicalKeycode}",
            InputEventMouseButton click => $"m{(long)click.ButtonIndex}",
            InputEventJoypadButton button => $"p{(long)button.ButtonIndex}",
            InputEventJoypadMotion motion => $"a{(long)motion.Axis}",
            _ => ""
        };

    private InputEvent? Read(string code)
        => code.Length > 1 && long.TryParse(code.AsSpan(1), NumberStyles.None, CultureInfo.InvariantCulture, out long number)
            ? code[0] switch
            {
                'k' => Key((Key)number),
                'm' => Mouse((MouseButton)number),
                'p' => Pad((JoyButton)number),
                'a' => Axis((JoyAxis)number, 1),
                _ => null
            }
            : null;

    private void Lend(StringName action, InputEvent input)
    {
        if (!InputMap.ActionHasEvent(action, input))
        {
            InputMap.ActionAddEvent(action, input);
        }
    }

    private InputEventKey Key(Key key)
        => new() { PhysicalKeycode = key };

    private InputEventMouseButton Mouse(MouseButton button)
        => new() { ButtonIndex = button };

    private InputEventJoypadButton Pad(JoyButton button)
        => new() { ButtonIndex = button };

    private InputEventJoypadMotion Axis(JoyAxis axis, float value)
        => new() { Axis = axis, AxisValue = value };
}
