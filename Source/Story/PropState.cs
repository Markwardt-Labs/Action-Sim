namespace Markwardt.LingeringSky;

/// <summary>Everything about a thing in the story that the network carries.</summary>
internal sealed class PropState : IEntityState
{
    /// <summary>What it is.</summary>
    public PropKind Kind { get; set; }

    /// <summary>The place it is in.</summary>
    public SceneId Scene { get; set; }

    /// <summary>Where it stands, lies or floats.</summary>
    public Vector3 Position { get; set; }

    /// <summary>Which way it is turned.</summary>
    public float Yaw { get; set; }

    /// <summary>How far along it is. What that means depends on the kind.</summary>
    public int Stage { get; set; }

    /// <summary>When it got there.</summary>
    public int Since { get; set; }

    /// <summary>A number that tells one of its kind from another: the look of a stand of reeds, or where a passage leads.</summary>
    public int Variant { get; set; }

    /// <summary>Whether it can be seen.</summary>
    public bool Shown { get; set; } = true;

    /// <summary>What a hero can do with it.</summary>
    public Verb Verb { get; set; }

    /// <summary>How many blows are left in it, or zero for a thing that nothing strikes.</summary>
    public int Health { get; set; }

    /// <inheritdoc />
    public void Pass(FieldStream stream)
    {
        Kind = (PropKind)stream.Whole((int)Kind);
        Scene = (SceneId)stream.Whole((int)Scene);
        Position = stream.Vector(Position, 128);
        Yaw = stream.Angle(Yaw);
        Stage = stream.Whole(Stage);
        Since = stream.Whole(Since);
        Variant = stream.Whole(Variant);
        Shown = stream.Truth(Shown);
        Verb = (Verb)stream.Whole((int)Verb);
        Health = stream.Whole(Health);
    }

    /// <summary>Copies the state.</summary>
    /// <returns>A copy that shares nothing with this one.</returns>
    public PropState Clone()
        => (PropState)MemberwiseClone();
}
