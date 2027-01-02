namespace Markwardt.LingeringSky;

/// <summary>What a test does to a running scene: lets frames pass, waits for something, and presses keys, buttons and sticks the way the engine reports them.</summary>
/// <param name="scene">The scene the test runs in.</param>
internal sealed class SceneDriver(Node scene)
{
    private readonly HashSet<Key> held = [];
    private readonly HashSet<JoyAxis> pushed = [];

    /// <summary>How many times as long as it says every wait for something may take. One that ends in time takes no longer for it, and a coverage run on the few cores of CI is many times slower.</summary>
    public double Patience { get; } = TestEnvironment.From(OS.GetCmdlineArgs()).Coverage ? 6 : 1;

    /// <summary>What is done after every frame, such as letting a simulated match keep up, or nothing.</summary>
    public Action? EachFrame { get; set; }

    /// <summary>Lets frames pass.</summary>
    /// <param name="count">How many.</param>
    /// <returns>A task that ends after the last of them.</returns>
    public async Task Frames(int count = 1)
    {
        for (int frame = 0; frame < count; frame++)
        {
            await scene.ToSignal(scene.GetTree(), SceneTree.SignalName.ProcessFrame);
            EachFrame?.Invoke();
        }
    }

    /// <summary>Lets frames pass until something is true.</summary>
    /// <param name="condition">What to wait for.</param>
    /// <param name="seconds">The longest to wait, which is several times as long in a coverage run.</param>
    /// <returns>Whether it became true in time.</returns>
    public async Task<bool> Until(Func<bool> condition, double seconds = 5)
    {
        Stopwatch time = Stopwatch.StartNew();

        while (!condition() && time.Elapsed.TotalSeconds < seconds * Patience)
        {
            await Frames();
        }

        return condition();
    }

    /// <summary>Lets real time pass.</summary>
    /// <param name="seconds">How long.</param>
    /// <returns>A task that ends afterwards.</returns>
    public async Task Wait(double seconds)
    {
        Stopwatch time = Stopwatch.StartNew();

        while (time.Elapsed.TotalSeconds < seconds)
        {
            await Frames();
        }
    }

    /// <summary>Presses a key and keeps it down.</summary>
    /// <param name="key">The key, by where it sits on the keyboard.</param>
    public void Hold(Key key)
    {
        held.Add(key);
        Input.ParseInputEvent(new InputEventKey { PhysicalKeycode = key, Keycode = key, Pressed = true });
    }

    /// <summary>Lets go of a key.</summary>
    /// <param name="key">The key.</param>
    public void Release(Key key)
    {
        held.Remove(key);
        Input.ParseInputEvent(new InputEventKey { PhysicalKeycode = key, Keycode = key, Pressed = false });
    }

    /// <summary>Presses a key and lets go of it a few frames later.</summary>
    /// <param name="key">The key.</param>
    /// <returns>A task that ends once the key is up again.</returns>
    public async Task Tap(Key key)
    {
        Hold(key);
        await Frames(3);
        Release(key);
        await Frames(2);
    }

    /// <summary>Presses a mouse button, or turns the wheel a notch, and lets go a few frames later.</summary>
    /// <param name="button">The button.</param>
    /// <returns>A task that ends once the button is up again.</returns>
    public async Task Click(MouseButton button)
    {
        Input.ParseInputEvent(new InputEventMouseButton { ButtonIndex = button, Pressed = true, Position = new Vector2(800, 450) });
        await Frames(3);
        Input.ParseInputEvent(new InputEventMouseButton { ButtonIndex = button, Pressed = false, Position = new Vector2(800, 450) });
        await Frames(2);
    }

    /// <summary>Clicks on a place of the interface, as the engine reports a click there.</summary>
    /// <param name="on">What is clicked on.</param>
    /// <param name="at">Where on it, seen from its upper left corner.</param>
    /// <param name="button">The button of the mouse.</param>
    /// <returns>A task that ends once the button is up again.</returns>
    public async Task Click(Control on, Vector2 at, MouseButton button = MouseButton.Left)
    {
        // The engine reports the mouse in pixels of the window, which the picture is stretched to.
        Vector2 place = on.GetViewport().GetFinalTransform() * (on.GetGlobalTransformWithCanvas() * at);
        Input.ParseInputEvent(new InputEventMouseMotion { Position = place, GlobalPosition = place });
        await Frames();
        Input.ParseInputEvent(new InputEventMouseButton { ButtonIndex = button, Pressed = true, Position = place, GlobalPosition = place });
        await Frames(3);
        Input.ParseInputEvent(new InputEventMouseButton { ButtonIndex = button, Pressed = false, Position = place, GlobalPosition = place });
        await Frames(2);
    }

    /// <summary>Presses a button of a gamepad and lets go of it a few frames later.</summary>
    /// <param name="button">The button.</param>
    /// <returns>A task that ends once the button is up again.</returns>
    public async Task Tap(JoyButton button)
    {
        Input.ParseInputEvent(new InputEventJoypadButton { ButtonIndex = button, Pressed = true });
        await Frames(3);
        Input.ParseInputEvent(new InputEventJoypadButton { ButtonIndex = button, Pressed = false });
        await Frames(2);
    }

    /// <summary>Pushes a stick of a gamepad along one of its axes, or lets it come back with zero.</summary>
    /// <param name="axis">The axis.</param>
    /// <param name="value">How far, from minus one to one.</param>
    public void Push(JoyAxis axis, float value)
    {
        if (value == 0)
        {
            pushed.Remove(axis);
        }
        else
        {
            pushed.Add(axis);
        }

        Input.ParseInputEvent(new InputEventJoypadMotion { Axis = axis, AxisValue = value });
    }

    /// <summary>Moves the mouse.</summary>
    /// <param name="by">How far, in pixels of the screen.</param>
    public void Move(Vector2 by)
        => Input.ParseInputEvent(new InputEventMouseMotion { Relative = by, ScreenRelative = by, Position = new Vector2(800, 450) });

    /// <summary>Lets go of every key and stick that is still held, so that nothing stays pressed for the next test.</summary>
    /// <returns>A task that ends once the engine has taken note.</returns>
    public async Task LetGo()
    {
        foreach (Key key in held.ToArray())
        {
            Release(key);
        }

        foreach (JoyAxis axis in pushed.ToArray())
        {
            Push(axis, 0);
        }

        await Frames(2);
    }

    /// <summary>Presses a button of the interface.</summary>
    /// <param name="screen">What the button is somewhere in.</param>
    /// <param name="text">What is written on the button.</param>
    public void Press(Node screen, string text)
        => Below(screen).OfType<Button>().Single(button => button.Text == text).EmitSignal(BaseButton.SignalName.Pressed);

    /// <summary>Lists a node and everything below it.</summary>
    /// <param name="node">The node.</param>
    /// <returns>The nodes, parents before their children.</returns>
    public IEnumerable<Node> Below(Node node)
    {
        yield return node;

        foreach (Node child in node.GetChildren())
        {
            foreach (Node deeper in Below(child))
            {
                yield return deeper;
            }
        }
    }
}
