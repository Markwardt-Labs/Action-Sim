namespace Markwardt.LingeringSky;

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
    private readonly List<(Vector3 Hilt, Vector3 Tip, float Age, bool IsFirst)> samples = [];
    private readonly float life = 0.17f;
    private readonly float reach = 0.12f;
    private bool wasCutting;

    /// <summary>Tells the trail where the blade is.</summary>
    /// <param name="hilt">Where the blade starts.</param>
    /// <param name="tip">Where its point is.</param>
    /// <param name="isCutting">Whether the blade cuts right now.</param>
    /// <param name="delta">The seconds since the last call.</param>
    public void Feed(Vector3 hilt, Vector3 tip, bool isCutting, float delta)
    {
        for (int index = samples.Count - 1; index >= 0; index--)
        {
            (Vector3 Hilt, Vector3 Tip, float Age, bool IsFirst) sample = samples[index];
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
            samples.Add((hilt, tip, 0, !wasCutting));
        }

        wasCutting = isCutting;
        GlobalTransform = Transform3D.Identity;
        mesh.ClearSurfaces();
        int first = 0;

        // Each cut leaves a streak of its own, however soon the next one follows.
        for (int index = 1; index <= samples.Count; index++)
        {
            if (index == samples.Count || samples[index].IsFirst)
            {
                Draw(first, index - 1);
                first = index;
            }
        }
    }

    /// <summary>Forgets the streak, for a blade that jumped somewhere else.</summary>
    public void Clear()
        => samples.Clear();

    private void Draw(int first, int last)
    {
        if (last <= first)
        {
            return;
        }

        mesh.SurfaceBegin(Mesh.PrimitiveType.TriangleStrip, material);

        for (int index = first; index < last; index++)
        {
            (Vector3 Hilt, Vector3 Tip, float Age, bool IsFirst) before = samples[Math.Max(index - 1, first)];
            (Vector3 Hilt, Vector3 Tip, float Age, bool IsFirst) a = samples[index];
            (Vector3 Hilt, Vector3 Tip, float Age, bool IsFirst) b = samples[index + 1];
            (Vector3 Hilt, Vector3 Tip, float Age, bool IsFirst) after = samples[Math.Min(index + 2, last)];

            int pieces = Math.Clamp((int)(a.Tip.DistanceTo(b.Tip) / reach), 2, 16);

            for (int piece = 0; piece < pieces + (index + 1 == last ? 1 : 0); piece++)
            {
                float share = (float)piece / pieces;
                float strength = 1 - (Mathf.Lerp(a.Age, b.Age, share) / life);
                Vector3 hilt = Curve(before.Hilt, a.Hilt, b.Hilt, after.Hilt, share);
                Vector3 way = Curve(before.Tip, a.Tip, b.Tip, after.Tip, share) - hilt;
                mesh.SurfaceSetColor(new Color(1, 1, 1, strength * strength));
                mesh.SurfaceSetUV(new Vector2(share, 0));
                mesh.SurfaceAddVertex(hilt);
                mesh.SurfaceSetUV(new Vector2(share, 1));
                mesh.SurfaceAddVertex(hilt + (way.Normalized() * Mathf.Lerp(a.Hilt.DistanceTo(a.Tip), b.Hilt.DistanceTo(b.Tip), share)));
            }
        }

        mesh.SurfaceEnd();
    }

    // A smooth path through the samples, so that a fast swing draws an arc rather than corners. The blade keeps its length on the way, or the path would cut the arc short.
    private Vector3 Curve(Vector3 before, Vector3 a, Vector3 b, Vector3 after, float share)
    {
        float square = share * share;
        float cube = square * share;
        return 0.5f * ((2 * a) + ((b - before) * share) + (((2 * before) - (5 * a) + (4 * b) - after) * square) + ((-before + (3 * a) - (3 * b) + after) * cube));
    }
}
