namespace Markwardt.LingeringSky;

/// <summary>The music box, on its shelf or in somebody's arms: a lid that opens, a figure that comes up and turns, works that run, and a little light.</summary>
internal sealed partial class MusicBoxBody : Node3D
{
    /// <summary>Puts the box together.</summary>
    /// <param name="fitter">Puts models on nodes.</param>
    /// <param name="model">The box and its moving parts.</param>
    /// <param name="builder">Knows where in the box everything belongs.</param>
    public MusicBoxBody(Fitter fitter, PaintedModel model, Clockmaker builder)
    {
        this.builder = builder;
        box = fitter.Fit(this, model);
        lid = fitter.Fit(this, model, 1, builder.Hinge);
        figure = fitter.Fit(this, model, 2, builder.Figure);
        barrel = fitter.Fit(this, model, 3, builder.Barrel);
        key = fitter.Fit(this, model, 4, builder.Winder);
        halo = fitter.Halo(this, glow, 0.3f, builder.Figure + new Vector3(0.02f, 0.12f, 0));
        lamp = fitter.Lamp(this, glow, 0.8f, 1.6f, builder.Figure + new Vector3(0, 0.34f, 0.3f));
        ring = new MeshInstance3D { Mesh = fitter.Kit.Disc, MaterialOverride = fitter.Kit.Effect("Ring"), CastShadow = GeometryInstance3D.ShadowCastingSetting.Off };
        AddChild(ring);
        ring.SetInstanceShaderParameter("tint", glow);
        ring.SetInstanceShaderParameter("inner", 0.55f);
        motes = new Motes(fitter.Kit, 46, 3);
        AddChild(motes);
        Play(0, 0);
    }

    private readonly Clockmaker builder;
    private readonly MeshInstance3D box;
    private readonly MeshInstance3D lid;
    private readonly MeshInstance3D figure;
    private readonly MeshInstance3D barrel;
    private readonly MeshInstance3D key;
    private readonly MeshInstance3D halo;
    private readonly MeshInstance3D ring;
    private readonly OmniLight3D lamp;
    private readonly Motes motes;
    private readonly Color glow = new(1, 0.85f, 0.55f);
    private readonly Color dusk = new(0.72f, 0.86f, 1);

    /// <summary>What a gleam can run over.</summary>
    public MeshInstance3D[] Shell => [box, lid];

    /// <summary>Shows it at a moment of its tune.</summary>
    /// <param name="open">How far the lid is open, from zero to one. A little more is a lid that swings past its rest.</param>
    /// <param name="seconds">For how long the box has played, by which the works and the figure turn.</param>
    public void Play(float open, float seconds)
    {
        float lit = Math.Clamp((open - 0.25f) / 0.75f, 0, 1);
        lid.Rotation = new Vector3(open * -1.86f, 0, 0);

        // The figure folds down under the lid and rises when there is room for it.
        float up = Mathf.SmoothStep(0.35f, 0.95f, open);
        figure.Visible = open > 0.3f;
        figure.Position = builder.Figure + new Vector3(0, (up - 1) * 0.09f, 0);
        figure.Rotation = new Vector3(0, seconds * 0.9f % MathF.Tau, 0);
        figure.Scale = Vector3.One * Mathf.Lerp(0.5f, 1, up);
        barrel.Rotation = new Vector3(seconds * 0.7f % MathF.Tau, 0, 0);
        key.Rotation = new Vector3(0.4f - (seconds * 0.35f % MathF.Tau), 0, 0);
        halo.Visible = lamp.Visible = lit > 0;
        halo.SetInstanceShaderParameter("strength", lit * (0.2f + (0.03f * MathF.Sin(seconds * 2.2f))));
        lamp.LightEnergy = lit * 0.4f;
        Send(lit, seconds);
    }

    // The tune, as far as it can be seen: motes wind upward around the figure and a faint ring goes out with each phrase.
    private void Send(float lit, float seconds)
    {
        motes.Clear();

        for (int index = 0; index < 40 && lit > 0; index++)
        {
            float share = Mathf.PosMod((seconds * 0.16f) + (index / 40f), 1);

            // None can be higher than there was time to rise since the box was opened.
            if (share > seconds * 0.16f)
            {
                continue;
            }

            float angle = (index * 2.4f) + (seconds * 0.35f) + (share * 3.4f);
            float reach = 0.045f + (0.34f * MathF.Pow(share, 1.5f));
            Vector3 place = builder.Figure + new Vector3(MathF.Sin(angle) * reach, 0.03f + (share * 0.85f), MathF.Cos(angle) * reach);
            float bright = MathF.Sin(MathF.Pow(share, 0.6f) * MathF.PI) * lit;
            motes.Add(place, 0.011f + (0.007f * (index % 3)), glow.Lerp(dusk, share) with { A = bright * 0.9f }, index % 5 == 0 ? SparkShape.Star : SparkShape.Soft, index);
        }

        motes.Finish();
        float wave = seconds / 3.2f % 1;
        ring.Visible = lit > 0 && seconds > 0.6f;
        ring.Transform = new Transform3D(Basis.FromScale(Vector3.One * (0.25f + (1.15f * wave))), builder.Figure + new Vector3(0, 0.055f, 0));
        ring.SetInstanceShaderParameter("strength", lit * 0.34f * MathF.Pow(1 - wave, 1.6f) * Math.Clamp(wave * 8, 0, 1));
    }
}
