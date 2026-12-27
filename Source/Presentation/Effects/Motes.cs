namespace Markwardt.LingeringSky;

/// <summary>A cloud of soft lights that belongs to a single thing: the motes over the music box, the mist of a passage, a sparkle. Whoever shows the thing says every frame where each of them is, so that the same moment always looks the same.</summary>
internal sealed partial class Motes : MultiMeshInstance3D
{
    /// <summary>Makes a cloud without any lights yet.</summary>
    /// <param name="kit">The shapes and materials.</param>
    /// <param name="count">How many lights it has at most.</param>
    /// <param name="reach">How far from its middle any of them is at most.</param>
    public Motes(IModelKit kit, int count, float reach)
    {
        Multimesh = new MultiMesh { TransformFormat = MultiMesh.TransformFormatEnum.Transform3D, UseColors = true, UseCustomData = true, Mesh = kit.Card, InstanceCount = count, VisibleInstanceCount = 0 };
        MaterialOverride = kit.Effect("Spark");
        CastShadow = ShadowCastingSetting.Off;
        CustomAabb = new Aabb(Vector3.One * -reach, Vector3.One * reach * 2);
    }

    /// <summary>How many lights are in it.</summary>
    public int Count { get; private set; }

    /// <summary>Takes all lights out, before the ones of the next frame are put in.</summary>
    public void Clear()
        => Count = 0;

    /// <summary>Puts a light in. Beyond the number the cloud was made for none are added.</summary>
    /// <param name="place">Where it is, as seen from the cloud.</param>
    /// <param name="size">Its radius.</param>
    /// <param name="color">Its color, whose alpha is its strength.</param>
    /// <param name="shape">What it looks like.</param>
    /// <param name="turn">How it is turned.</param>
    /// <param name="stretch">How much longer than wide it is.</param>
    public void Add(Vector3 place, float size, Color color, SparkShape shape = SparkShape.Soft, float turn = 0, float stretch = 0)
    {
        if (Count < Multimesh.InstanceCount && color.A > 0.004f && size > 0.0005f)
        {
            Multimesh.SetInstanceTransform(Count, new Transform3D(Basis.FromScale(Vector3.One * size), place));
            Multimesh.SetInstanceColor(Count, color);
            Multimesh.SetInstanceCustomData(Count, new Color(turn, (float)shape, stretch, 0));
            Count++;
        }
    }

    /// <summary>Shows what was put in.</summary>
    public void Finish()
        => Multimesh.VisibleInstanceCount = Count;
}
