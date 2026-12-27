namespace Markwardt.LingeringSky;

/// <summary>How one of the tools is held and swung.</summary>
internal abstract class ToolDraft
{
    /// <summary>The knees drawn up in the air.</summary>
    protected LegPose Gathered { get; } = new(56, 94, 25, 8);

    /// <summary>A leg raised high in the air.</summary>
    protected LegPose Raised { get; } = new(72, 92, 35, 10);

    /// <summary>A leg that trails behind in the air.</summary>
    protected LegPose Trailing { get; } = new(-30, 50, 45, 6);

    /// <summary>A leg thrown back in the air.</summary>
    protected LegPose Stretched { get; } = new(-22, 12, 60);

    /// <summary>A leg that is about to meet the ground.</summary>
    protected LegPose Hanging { get; } = new(10, 28, 35);

    /// <summary>Where the left foot is while the hero stands ready.</summary>
    protected Vector3 Fore { get; } = new(0.14f, 0, 0.22f);

    /// <summary>Where the right foot is while the hero stands ready.</summary>
    protected Vector3 Aft { get; } = new(-0.16f, 0, -0.2f);

    /// <summary>The right arm at rest, low with the point up.</summary>
    protected ArmPose Poised { get; } = new(new(-0.5f, -0.8f, 0.2f), new(-0.46f, -0.62f, 0.6f), new(-0.56f, 0.56f, 0.62f));

    /// <summary>The free hand held up before the chest.</summary>
    protected ArmPose Warding { get; } = new(new(-0.42f, -0.82f, 0.32f), new(0.1f, 0.16f, 0.95f), new(-0.1f, 0.95f, 0.2f), 0.8f);

    /// <summary>The free hand stretched out ahead, at whoever is about to be struck.</summary>
    protected ArmPose Reaching { get; } = new(new(-0.42f, -0.38f, 0.8f), new(0.04f, -0.02f, 1), new(0.3f, 0.9f, 0), 0);

    /// <summary>The free hand pulled back to the hip, against a cut.</summary>
    protected ArmPose Pulled { get; } = new(new(-0.56f, -0.66f, -0.5f), new(-0.24f, -0.1f, 0.96f), new(-0.4f, 0.75f, -0.5f), 0.8f);

    /// <summary>The free hand held low beside the hip.</summary>
    protected ArmPose Low { get; } = new(new(-0.62f, -0.72f, 0.06f), new(-0.5f, -0.42f, 0.74f), new(0, 0.86f, 0.4f), 0.8f);

    /// <summary>The free arm spread in the air.</summary>
    protected ArmPose Floating { get; } = new(new(-0.86f, -0.3f, 0.1f), new(-0.7f, 0, 0.66f), new(-0.1f, 0.9f, 0.2f), 0.5f);

    /// <summary>The left foot a step ahead.</summary>
    protected Vector3 LeftAhead { get; } = new(0.14f, 0, 0.32f);

    /// <summary>The left foot behind.</summary>
    protected Vector3 LeftBehind { get; } = new(0.19f, 0, -0.26f);

    /// <summary>The left foot far ahead.</summary>
    protected Vector3 LeftLunge { get; } = new(0.17f, 0, 0.52f);

    /// <summary>The right foot a step ahead.</summary>
    protected Vector3 RightAhead { get; } = new(-0.16f, 0, 0.34f);

    /// <summary>The right foot behind.</summary>
    protected Vector3 RightBehind { get; } = new(-0.17f, 0, -0.28f);

    /// <summary>The right foot far ahead.</summary>
    protected Vector3 RightLunge { get; } = new(-0.14f, 0, 0.56f);

    /// <summary>How the tool is held in everything that is not a blow, or null for one that the arms lead as they do a blade.</summary>
    public virtual ToolArt? Holds => null;

    /// <summary>How the moves are shown with the tool.</summary>
    public abstract IReadOnlyDictionary<MoveId, MoveArt> Moves { get; }

    /// <summary>Writes a move whose body goes its own way.</summary>
    /// <param name="body">The way of the body.</param>
    /// <returns>The move.</returns>
    protected MoveArt Move(params StanceBeat[] body)
        => new([], []) { Body = new Footwork(body) };

    /// <summary>Writes a moment of a body.</summary>
    /// <param name="tick">The tick.</param>
    /// <param name="place">Where the hips are.</param>
    /// <param name="hips">How they are turned.</param>
    /// <param name="chest">How the chest is turned.</param>
    /// <param name="left">Where the left foot is, or null for where it is while the hero stands ready.</param>
    /// <param name="right">Where the right foot is, or null likewise.</param>
    /// <param name="nod">How far the head is bent down.</param>
    /// <returns>The moment.</returns>
    protected StanceBeat Body(int tick, Vector3 place, Vector3 hips, Vector3 chest, Vector3? left = null, Vector3? right = null, float nod = 0)
        => new(tick, new Stance(place, hips, chest, left ?? Fore, right ?? Aft, 8, 34, nod));

    /// <summary>Writes a moment of a tool that is held in place no matter how the chest turns.</summary>
    /// <param name="tick">The tick.</param>
    /// <param name="grip">Where the right hand is, seen from the middle of the chest.</param>
    /// <param name="way">Where the point is.</param>
    /// <param name="face">Where the knuckles of the right hand point.</param>
    /// <param name="apart">How far toward the point the left hand is.</param>
    /// <param name="slide">How far the tool is pushed through the hands.</param>
    /// <returns>The moment.</returns>
    protected GraspBeat Hold(int tick, Vector3 grip, Vector3 way, Vector3 face, float apart, float slide = 0)
        => new(tick, new Grasp(grip, way, face, apart, 1, slide, 0));

    /// <summary>Writes a leap to the feet that spins once around with the tool held out.</summary>
    /// <param name="chest">How the chest is turned while it spins.</param>
    /// <param name="turns">How many turns it makes, to the left when greater than zero.</param>
    /// <returns>The move, which has yet to be told what the arms do.</returns>
    protected MoveArt Whirl(Vector3 chest, float turns)
        => new([], [new Twirl(2, 18, turns)])
        {
            Body = new Footwork(
                Body(0, new(0, -0.42f, 0), new(-8, 10, 0), new(-12, 34, 0), nod: 6),
                Body(6, new(0, -0.22f, 0), new(-10, 4, 0), chest + new Vector3(0, 12, 0), left: new(0.2f, 0, 0.22f), right: new(-0.2f, 0, -0.22f)),
                Body(16, new(0, -0.18f, 0), new(-10, 2, 0), chest + new Vector3(0, 8, 0), left: new(0.2f, 0, 0.22f), right: new(-0.2f, 0, -0.22f)),
                Body(26, new(0, -0.2f, 0.04f), new(-14, 4, 0), new(-14, 14, 0), left: new(0.18f, 0, 0.28f), right: new(-0.18f, 0, -0.24f)),
                Body(44, new(0, -0.1f, 0), new(-20, 0, 0), new(-18, 6, 0)))
        };
}
