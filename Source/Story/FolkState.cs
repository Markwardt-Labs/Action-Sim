namespace Markwardt.LingeringSky;

/// <summary>Everything about one of the townsfolk that the network carries.</summary>
internal sealed class FolkState : IEntityState
{
    /// <summary>Who it is.</summary>
    public Townsfolk Who { get; set; }

    /// <summary>The place they are in.</summary>
    public SceneId Scene { get; set; }

    /// <summary>The position of the feet, or of the seat's front edge on the ground while sitting.</summary>
    public Vector3 Position { get; set; }

    /// <summary>Where the body faces.</summary>
    public float Yaw { get; set; }

    /// <summary>What they are busy with while they do not walk.</summary>
    public FolkGesture Gesture { get; set; }

    /// <summary>When they began it.</summary>
    public int GestureStart { get; set; }

    /// <summary>The entity they look at, or zero.</summary>
    public int Look { get; set; }

    /// <summary>What they hold in both arms, or nothing.</summary>
    public PropKind Holds { get; set; }

    /// <summary>How faint they have grown, from none at zero to gone at a hundred.</summary>
    public int Faint { get; set; }

    /// <summary>What a hero can do with them.</summary>
    public Verb Verb { get; set; }

    /// <summary>Whether they are on the engine of the train. Then the position and the yaw are measured from it.</summary>
    public bool IsAboard { get; set; }

    /// <inheritdoc />
    public void Pass(FieldStream stream)
    {
        Who = (Townsfolk)stream.Whole((int)Who);
        Scene = (SceneId)stream.Whole((int)Scene);
        Position = stream.Vector(Position, 128);
        Yaw = stream.Angle(Yaw);
        Gesture = (FolkGesture)stream.Whole((int)Gesture);
        GestureStart = stream.Whole(GestureStart);
        Look = stream.Whole(Look);
        Holds = (PropKind)stream.Whole((int)Holds);
        Faint = stream.Whole(Faint);
        Verb = (Verb)stream.Whole((int)Verb);
        IsAboard = stream.Truth(IsAboard);
    }

    /// <summary>Copies the state.</summary>
    /// <returns>A copy that shares nothing with this one.</returns>
    public FolkState Clone()
        => (FolkState)MemberwiseClone();
}
