namespace Markwardt.ActionSim;

/// <summary>The streak a blade leaves in the air while it cuts.</summary>
internal sealed partial class BladeTrail : MeshInstance3D
{
    /// <summary>Makes a trail.</summary>
    /// <param name="kit">The shapes and materials.</param>
    /// <param name="tint">Its color.</param>
    public BladeTrail(IModelKit kit, Color tint)
    {
        material = new ShaderMaterial { Shader = kit.Shader("Trail") };
        material.SetShaderParameter("tint", tint);
        Mesh = mesh;
        TopLevel = true;
        CastShadow = ShadowCastingSetting.Off;
        ExtraCullMargin = 100;
    }

    private readonly ImmediateMesh mesh = new();
    private readonly ShaderMaterial material;
    private readonly List<(Vector3 Hilt, Vector3 Tip, float Age)> samples = [];
    private readonly float life = 0.17f;
    private readonly int pieces = 3;

    /// <summary>Tells the trail where the blade is.</summary>
    /// <param name="hilt">Where the blade starts.</param>
    /// <param name="tip">Where its point is.</param>
    /// <param name="isCutting">Whether the blade cuts right now.</param>
    /// <param name="delta">The seconds since the last call.</param>
    public void Feed(Vector3 hilt, Vector3 tip, bool isCutting, float delta)
    {
        for (int index = samples.Count - 1; index >= 0; index--)
        {
            (Vector3 Hilt, Vector3 Tip, float Age) sample = samples[index];
            sample.Age += delta;

            if (sample.Age > life)
            {
                samples.RemoveAt(index);
            }
            else
            {
                samples[index] = sample;
            }
        }

        if (isCutting)
        {
            samples.Add((hilt, tip, 0));
        }

        GlobalTransform = Transform3D.Identity;
        mesh.ClearSurfaces();

        if (samples.Count < 2)
        {
            return;
        }

        mesh.SurfaceBegin(Mesh.PrimitiveType.TriangleStrip, material);

        for (int index = 0; index + 1 < samples.Count; index++)
        {
            (Vector3 Hilt, Vector3 Tip, float Age) before = samples[Math.Max(index - 1, 0)];
            (Vector3 Hilt, Vector3 Tip, float Age) a = samples[index];
            (Vector3 Hilt, Vector3 Tip, float Age) b = samples[index + 1];
            (Vector3 Hilt, Vector3 Tip, float Age) after = samples[Math.Min(index + 2, samples.Count - 1)];

            for (int piece = 0; piece < pieces + (index + 2 == samples.Count ? 1 : 0); piece++)
            {
                float share = (float)piece / pieces;
                float strength = 1 - (Mathf.Lerp(a.Age, b.Age, share) / life);
                mesh.SurfaceSetColor(new Color(1, 1, 1, strength * strength));
                mesh.SurfaceSetUV(new Vector2(share, 0));
                mesh.SurfaceAddVertex(Curve(before.Hilt, a.Hilt, b.Hilt, after.Hilt, share));
                mesh.SurfaceSetUV(new Vector2(share, 1));
                mesh.SurfaceAddVertex(Curve(before.Tip, a.Tip, b.Tip, after.Tip, share));
            }
        }

        mesh.SurfaceEnd();
    }

    /// <summary>Forgets the streak, for a blade that jumped somewhere else.</summary>
    public void Clear()
        => samples.Clear();

    // A smooth path through the samples, so that a fast swing draws an arc rather than corners.
    private Vector3 Curve(Vector3 before, Vector3 a, Vector3 b, Vector3 after, float share)
    {
        float square = share * share;
        float cube = square * share;
        return 0.5f * ((2 * a) + ((b - before) * share) + (((2 * before) - (5 * a) + (4 * b) - after) * square) + ((-before + (3 * a) - (3 * b) + after) * cube));
    }
}
