namespace Markwardt.LingeringSky;

/// <summary>Thistledown and leaves in the air around the eye, as many as the player wants to see.</summary>
internal sealed partial class DriftView : MultiMeshInstance3D
{
    /// <summary>Scatters them.</summary>
    /// <param name="paint">What they are drawn with.</param>
    public DriftView(ShaderMaterial paint)
    {
        Random random = new(3);
        Crowd crowd = new();

        for (int index = 0; index < most; index++)
        {
            crowd.Add(new Transform3D(Basis.Identity, new Vector3(random.NextSingle(), random.NextSingle(), random.NextSingle()) - (Vector3.One * 0.5f)), Colors.White, new Vector4(random.NextSingle(), random.NextSingle(), random.NextSingle(), random.NextSingle()));
        }

        QuadMesh card = new() { Size = new Vector2(2, 2), Material = paint };
        Multimesh = new MultiMesh { TransformFormat = MultiMesh.TransformFormatEnum.Transform3D, UseColors = true, UseCustomData = true, Mesh = card, InstanceCount = crowd.Count, Buffer = crowd.Numbers() };
        CastShadow = ShadowCastingSetting.Off;
        CustomAabb = new Aabb(new Vector3(-5000, -5000, -5000), new Vector3(10000, 10000, 10000));
    }

    private readonly int most = 380;

    /// <summary>Shows as many of them as are wanted.</summary>
    /// <param name="share">How many of all there can be, from zero to one.</param>
    public void Fill(float share)
        => Multimesh.VisibleInstanceCount = (int)(most * share);
}
