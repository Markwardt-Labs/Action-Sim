namespace Markwardt.LingeringSky;

/// <summary>A single spark of the effect layer, which flies, fades and is gone.</summary>
/// <param name="position">Where it starts.</param>
/// <param name="velocity">Where it flies.</param>
/// <param name="color">Its color.</param>
/// <param name="life">How many seconds it lasts.</param>
/// <param name="size">Its radius.</param>
/// <param name="shape">What it looks like, as the shader counts the shapes.</param>
/// <param name="gravity">How fast it falls faster.</param>
/// <param name="drag">How fast it slows down.</param>
/// <param name="grow">How much its radius grows every second.</param>
/// <param name="stretch">How much longer than wide it is.</param>
/// <param name="turn">The angle it starts at.</param>
/// <param name="spin">How fast it turns.</param>
internal struct Spark(Vector3 position, Vector3 velocity, Color color, float life, float size, float shape, float gravity, float drag, float grow, float stretch, float turn, float spin)
{
    /// <summary>Where it is.</summary>
    public Vector3 Position { get; set; } = position;

    /// <summary>Where it flies.</summary>
    public Vector3 Velocity { get; set; } = velocity;

    /// <summary>Its color.</summary>
    public Color Color { get; } = color;

    /// <summary>How many seconds it has lasted.</summary>
    public float Age { get; set; }

    /// <summary>How many seconds it lasts.</summary>
    public float Life { get; } = life;

    /// <summary>Its radius at the start.</summary>
    public float Size { get; } = size;

    /// <summary>What it looks like, as the shader counts the shapes.</summary>
    public float Shape { get; } = shape;

    /// <summary>How fast it falls faster.</summary>
    public float Gravity { get; } = gravity;

    /// <summary>How fast it slows down.</summary>
    public float Drag { get; } = drag;

    /// <summary>How much its radius grows every second.</summary>
    public float Grow { get; } = grow;

    /// <summary>How much longer than wide it is.</summary>
    public float Stretch { get; } = stretch;

    /// <summary>The angle it starts at.</summary>
    public float Turn { get; } = turn;

    /// <summary>How fast it turns.</summary>
    public float Spin { get; } = spin;
}
