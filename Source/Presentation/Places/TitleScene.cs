namespace Markwardt.LingeringSky;

/// <summary>
/// What the title screen lies over for one way to play. The camera stands where it looks at the place, except when the game has just
/// begun: it then starts in the sky and comes down, as soon as the place stands.
/// </summary>
internal abstract partial class TitleScene : Node3D
{
    /// <summary>Sets up the camera of a scene that is at rest.</summary>
    protected TitleScene()
    {
        Visible = false;
        AddChild(lens);
    }

    private readonly Camera3D lens = new() { Fov = 54, Far = 1400 };
    private readonly float gaze = 0.94f;
    private readonly float seconds = 3.6f;
    private readonly float longestStep = 0.05f;
    private float clock;
    private float lowered;

    /// <summary>Whether it is what the title screen shows.</summary>
    public bool IsOpen { get; private set; }

    /// <summary>Whether the place stands and the camera has come down to it.</summary>
    public bool IsSettled => IsOpen && IsBuilt && lowered >= 1;

    /// <summary>Whether everything one sees when the camera has come down is there.</summary>
    public abstract bool IsBuilt { get; }

    /// <summary>Shows the scene.</summary>
    /// <param name="isArriving">Whether the camera begins in the sky and comes down, rather than standing where it ends.</param>
    public void Open(bool isArriving = false)
    {
        if (IsOpen)
        {
            return;
        }

        IsOpen = true;
        Visible = true;
        ProcessMode = ProcessModeEnum.Inherit;
        lowered = isArriving ? 0 : 1;
        Begin();
        Pass(0);
        lens.Current = true;
    }

    /// <summary>Sets the camera somewhere on its way down.</summary>
    /// <param name="share">How much of the way it has come, from zero in the sky to one where it stands.</param>
    public void Aim(float share)
    {
        lowered = share;
        Pass(0);
    }

    /// <summary>Puts the scene away, though what is built of it stays and what is not goes on being built.</summary>
    public void Rest()
    {
        if (IsOpen)
        {
            IsOpen = false;
            Visible = false;
            End();
        }
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        if (IsOpen)
        {
            Pass((float)delta);
        }
        else
        {
            Prepare();

            // A scene that is built and out of sight costs nothing, which it must not while a match is played.
            if (IsBuilt)
            {
                ProcessMode = ProcessModeEnum.Disabled;
            }
        }
    }

    /// <summary>Puts up what only one scene at a time can have, such as the sky.</summary>
    protected abstract void Begin();

    /// <summary>Takes down what <see cref="Begin"/> put up.</summary>
    protected abstract void End();

    /// <summary>Goes on building while the scene is at rest. Called each frame.</summary>
    protected abstract void Prepare();

    /// <summary>Tells where the camera is and what it looks at once it has come down.</summary>
    /// <param name="clock">The seconds the scene has been shown for.</param>
    /// <returns>Both places.</returns>
    protected abstract (Vector3 Eye, Vector3 Goal) Look(float clock);

    /// <summary>Brings the scene up to a moment. Called each frame while it is shown.</summary>
    /// <param name="clock">The seconds it has been shown for.</param>
    /// <param name="step">The seconds since the last frame.</param>
    /// <param name="eye">Where the camera is.</param>
    protected abstract void Follow(float clock, float step, Vector3 eye);

    private void Pass(float step)
    {
        clock += step;

        if (IsBuilt)
        {
            // A frame that took long must not let the camera leap.
            lowered = MathF.Min(1, lowered + (MathF.Min(step, longestStep) / seconds));
        }

        (Vector3 eye, Vector3 goal) = Look(clock);
        float ease = lowered * lowered * lowered * ((lowered * ((lowered * 6) - 15)) + 10);
        lens.LookAtFromPosition(eye, goal, Vector3.Up);
        float level = MathF.Asin((goal - eye).Normalized().Y);
        lens.RotateObjectLocal(Vector3.Right, (gaze - level) * (1 - ease));
        lens.RotateObjectLocal(Vector3.Back, 0.006f * MathF.Sin(clock * 0.7f));
        Follow(clock, step, eye);
    }
}
