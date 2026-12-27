namespace Markwardt.LingeringSky;

/// <summary>A tool that one can fight with. It lies on its side, or stands on a barrel in a shaft of light for as long as heroes are to choose one.</summary>
/// <param name="fitter">Puts models on nodes.</param>
/// <param name="lying">The tool as it lies.</param>
/// <param name="pick">Gets the models of the tool and of the barrel.</param>
/// <param name="standing">How the tool stands on the barrel.</param>
internal sealed partial class ToolView(Fitter fitter, ThingView lying, Func<(PaintedModel Tool, PaintedModel Barrel)> pick, Transform3D standing) : PropView
{
    private readonly PropBook book = new();
    private readonly Color glow = new(1, 0.84f, 0.5f);
    private readonly float shaft = 1.9f;
    private Node3D? stand;
    private Node3D? tool;
    private Glimmer? glimmer;
    private GroundRing? ring;
    private MeshInstance3D? beam;
    private float lit;

    /// <inheritdoc />
    public override void Show(PropState state, StoryState story, float tick, float step)
    {
        Visible = state.Shown;

        if (!Visible)
        {
            return;
        }

        bool isLying = state.Stage == 0;

        if (isLying)
        {
            if (lying.GetParent() is null)
            {
                AddChild(lying);
            }

            lying.Show(state, story, tick, step);
        }

        lying.Visible = isLying;

        if (stand is null && !isLying)
        {
            Build();
        }

        if (stand is null)
        {
            return;
        }

        bool isOffered = book.IsOffered(state);
        stand.Visible = !isLying;
        tool!.Visible = state.Stage != book.Taken;
        glimmer!.Show(isOffered && !isLying, state.Position, tick);
        lit = Mathf.MoveToward(lit, isOffered ? 1 : 0, step * 2);
        float time = (tick * SimTime.Delta) + state.Position.Z;
        float breath = lit * (0.85f + (0.15f * MathF.Sin(time * 2.2f)));
        ring!.Shine(glow, 0.8f, 0.78f, breath * 0.8f);
        beam!.Visible = lit > 0.01f;
        beam.SetInstanceShaderParameter("strength", breath * 0.5f);
    }

    /// <inheritdoc />
    protected override void Dispose(bool disposing)
    {
        if (disposing && IsInstanceValid(lying) && lying.GetParent() is null)
        {
            lying.Free();
        }

        base.Dispose(disposing);
    }

    private void Build()
    {
        (PaintedModel wanted, PaintedModel barrel) = pick();
        stand = new Node3D();
        AddChild(stand);
        MeshInstance3D foot = fitter.Fit(stand, barrel);
        tool = new Node3D();
        stand.AddChild(tool);
        fitter.Fit(tool, wanted).Transform = standing;
        glimmer = new Glimmer(stand, fitter, new Vector3(0, 1.1f, 0), new Vector3(0.3f, 0.8f, 0.3f), foot);
        ring = new GroundRing(fitter.Kit) { Position = new Vector3(0, 0.03f, 0) };
        stand.AddChild(ring);
        beam = new MeshInstance3D { Mesh = fitter.Kit.Tube(0.36f, shaft), MaterialOverride = fitter.Kit.Effect("Beam"), Position = new Vector3(0, book.BarrelHeight - 0.05f, 0), CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
        stand.AddChild(beam);
        beam.SetInstanceShaderParameter("tint", glow);
        beam.SetInstanceShaderParameter("jag", 0f);
    }
}
