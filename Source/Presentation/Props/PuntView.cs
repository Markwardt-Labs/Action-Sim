namespace Markwardt.LingeringSky;

/// <summary>A punt, which rocks on the water as long as there is any below it.</summary>
internal sealed partial class PuntView : PropView
{
    /// <summary>Puts the punt on the water.</summary>
    /// <param name="fitter">Puts models on nodes.</param>
    /// <param name="model">The punt.</param>
    public PuntView(Fitter fitter, PaintedModel model)
    {
        AddChild(body);
        glimmer = new Glimmer(body, fitter, new Vector3(0, 0.25f, 0), new Vector3(0.6f, 0.3f, 1.9f), fitter.Fit(body, model));

        for (int index = 0; index < 2; index++)
        {
            MeshInstance3D ring = new() { Mesh = fitter.Kit.Disc, MaterialOverride = fitter.Kit.Effect("Ring"), CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
            AddChild(ring);
            ring.SetInstanceShaderParameter("tint", foam);
            ring.SetInstanceShaderParameter("inner", 0.86f);
            rings.Add(ring);
        }
    }

    private readonly Node3D body = new();
    private readonly List<MeshInstance3D> rings = [];
    private readonly Glimmer glimmer;
    private readonly Color foam = new(0.85f, 0.95f, 1);
    private Vector3? last;
    private float speed;

    /// <inheritdoc />
    public override void Show(PropState state, StoryState story, float tick, float step)
    {
        Visible = state.Shown;
        float time = (tick * SimTime.Delta) + (state.Position.X * 0.3f);
        float moved = last is { } before && step > 0 ? new Vector2(state.Position.X - before.X, state.Position.Z - before.Z).Length() / step : 0;
        last = state.Position;
        speed = Mathf.Lerp(speed, MathF.Min(moved, 6), 1 - MathF.Exp(-step * 4));

        // It noses up when it is poled along.
        body.Position = new Vector3(0, 0.02f * MathF.Sin(time * 1.2f), 0);
        body.Rotation = new Vector3((0.012f * MathF.Sin(time * 0.9f)) - (0.012f * speed), 0, 0.022f * MathF.Sin((time * 1.4f) + 0.6f));

        for (int index = 0; index < rings.Count; index++)
        {
            float share = Mathf.PosMod((time * 0.21f) + (index * 0.5f), 1);
            float size = 1 + (1.1f * share);
            rings[index].Transform = new Transform3D(Basis.FromScale(new Vector3(size * 0.72f, 1, size * 1.75f)), new Vector3(0, 0.015f, 0));
            rings[index].SetInstanceShaderParameter("strength", 0.35f * MathF.Sin(share * MathF.PI) * (1 - share));
        }

        glimmer.Show(state.Verb != Verb.None, state.Position, tick);
    }
}
