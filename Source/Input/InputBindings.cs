namespace Markwardt.ActionSim;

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

    /// <summary>Makes the actions known to the engine. Doing so twice changes nothing.</summary>
    void Install();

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
    private readonly float deadzone = 0.25f;
    private readonly Dictionary<string, (string Key, string Pad)> names = new()
    {
        ["move"] = ("W A S D", "the left stick"),
        ["look"] = ("the mouse", "the right stick"),
        ["attack"] = ("the left mouse button", "A"),
        ["jump"] = ("Space", "B"),
        ["guard"] = ("Shift", "X"),
        ["sprint"] = ("Shift", "X"),
        ["reaction"] = ("E", "Y"),
        ["lock"] = ("Q", "the right bumper"),
        ["menu"] = ("the arrow keys", "the D-pad"),
        ["pack"] = ("Tab", "the left bumper"),
        ["start"] = ("Enter", "Start"),
        ["bread"] = ("Z", "Items"),
        ["jam"] = ("X", "Items")
    };

    private readonly Dictionary<string, (string Key, string Pad)> caps = new()
    {
        ["before"] = ("Q", "LB"),
        ["next"] = ("E", "RB"),
        ["choose"] = ("Enter", "A"),
        ["back"] = ("Esc", "B"),
        ["close"] = ("Tab", "B"),
        ["turn"] = ("Drag", "R")
    };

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
    public IReadOnlyList<(string What, string Keys, string Pad)> Help { get; } =
    [
        ("Run", "W A S D", "Left stick"),
        ("Camera", "Mouse", "Right stick"),
        ("Attack / confirm command", "Left mouse, J", "A"),
        ("Jump, again in the air, hold to glide", "Space", "B"),
        ("Guard (hold, still) / dodge (running) / air slide", "Shift, right mouse", "X"),
        ("Sprint (hold, running, out of a fight)", "Shift", "X, left stick press"),
        ("Reaction command", "E", "Y"),
        ("Lock on / let go", "Q, middle mouse", "Right bumper"),
        ("Next target", "R", "Right stick press"),
        ("Command menu up / down", "Arrows, mouse wheel", "D-pad"),
        ("Command menu confirm / back", "Right arrow / C, left arrow", "D-pad right / left"),
        ("Spells: Flare, Frost, Volt, Mend, Pull, Mirror", "1 2 3 4 5 6", "Command menu"),
        ("Tonic / Ether", "Z / X", "Command menu"),
        ("Ember / Tide / revert", "F / G / V", "Command menu"),
        ("Bread / jam, in the story", "Z / X", "Command menu"),
        ("Your hero in the story, rules in the lobby, scores", "Tab, I", "Left bumper"),
        ("Next / previous fighter, while you look on", "Attack / guard", "A / X"),
        ("Start the battle (leader)", "Enter", "Start"),
        ("Pause", "Escape", "Back"),
        ("Connection figures", "F3", "")
    ];

    /// <inheritdoc />
    public void Install()
    {
        Bind(MoveLeft, Key(Godot.Key.A), Axis(JoyAxis.LeftX, -1));
        Bind(MoveRight, Key(Godot.Key.D), Axis(JoyAxis.LeftX, 1));
        Bind(MoveForward, Key(Godot.Key.W), Axis(JoyAxis.LeftY, -1));
        Bind(MoveBack, Key(Godot.Key.S), Axis(JoyAxis.LeftY, 1));
        Bind(LookLeft, Axis(JoyAxis.RightX, -1));
        Bind(LookRight, Axis(JoyAxis.RightX, 1));
        Bind(LookUp, Axis(JoyAxis.RightY, -1));
        Bind(LookDown, Axis(JoyAxis.RightY, 1));
        Bind(Attack, Mouse(MouseButton.Left), Key(Godot.Key.J), Pad(JoyButton.A));
        Bind(Jump, Key(Godot.Key.Space), Pad(JoyButton.B));
        Bind(Guard, Mouse(MouseButton.Right));
        Bind(Dash, Key(Godot.Key.Shift), Pad(JoyButton.X));
        Bind(Sprint, Pad(JoyButton.LeftStick));
        Bind(Reaction, Key(Godot.Key.E), Pad(JoyButton.Y));
        Bind(Lock, Key(Godot.Key.Q), Mouse(MouseButton.Middle), Pad(JoyButton.RightShoulder));
        Bind(Switch, Key(Godot.Key.R), Pad(JoyButton.RightStick));
        Bind(MenuUp, Key(Godot.Key.Up), Mouse(MouseButton.WheelUp), Pad(JoyButton.DpadUp));
        Bind(MenuDown, Key(Godot.Key.Down), Mouse(MouseButton.WheelDown), Pad(JoyButton.DpadDown));
        Bind(MenuConfirm, Key(Godot.Key.Right), Pad(JoyButton.DpadRight));
        Bind(MenuBack, Key(Godot.Key.C), Key(Godot.Key.Left), Pad(JoyButton.DpadLeft));
        Bind(Start, Key(Godot.Key.Enter), Key(Godot.Key.KpEnter), Pad(JoyButton.Start));
        Bind(Pause, Key(Godot.Key.Escape), Pad(JoyButton.Back));
        Bind(Pack, Key(Godot.Key.Tab), Key(Godot.Key.I), Pad(JoyButton.LeftShoulder));
        Bind(PageBack, Key(Godot.Key.Q), Pad(JoyButton.LeftShoulder));
        Bind(PageOn, Key(Godot.Key.E), Pad(JoyButton.RightShoulder));
        Bind(Stats, Key(Godot.Key.F3));

        // The engine moves the cursor of its menus with a gamepad, but binds no button to choose or to go back.
        Lend("ui_accept", Pad(JoyButton.A));
        Lend("ui_cancel", Pad(JoyButton.B));
        Key[] keys = [Godot.Key.Key1, Godot.Key.Key2, Godot.Key.Key3, Godot.Key.Key4, Godot.Key.Key5, Godot.Key.Key6, Godot.Key.Z, Godot.Key.X, Godot.Key.F, Godot.Key.G, Godot.Key.V];

        for (int index = 0; index < Shortcuts.Count; index++)
        {
            Bind(Shortcuts[index].Action, Key(keys[index]));
        }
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
        => names.TryGetValue(token, out (string Key, string Pad) name) ? IsPad ? name.Pad : name.Key : token;

    /// <inheritdoc />
    public string Cap(string token)
        => caps.TryGetValue(token, out (string Key, string Pad) cap) ? IsPad ? cap.Pad : cap.Key : token;

    private void Bind(StringName action, params InputEvent[] events)
    {
        if (InputMap.HasAction(action))
        {
            return;
        }

        InputMap.AddAction(action, deadzone);

        foreach (InputEvent input in events)
        {
            InputMap.ActionAddEvent(action, input);
        }
    }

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
