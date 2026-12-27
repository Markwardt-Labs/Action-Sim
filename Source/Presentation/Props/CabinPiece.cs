namespace Markwardt.LingeringSky;

/// <summary>The inside of a car of the train under way. It rocks a little, and whatever hangs in it swings along.</summary>
internal sealed partial class CabinPiece : Node3D, IStagePiece
{
    /// <summary>Furnishes the car.</summary>
    /// <param name="fitter">Puts models on nodes.</param>
    /// <param name="model">The car, a lamp and a strap.</param>
    /// <param name="builder">Knows where in the car everything belongs.</param>
    /// <param name="colors">The colors the train can be painted in.</param>
    public CabinPiece(Fitter fitter, PaintedModel model, Haltwright builder, IReadOnlyList<Color> colors)
    {
        (this.fitter, this.model, this.colors) = (fitter, model, colors);
        AddChild(body);
        shell = fitter.Fit(body, model);

        foreach (Vector3 place in builder.CarLamps)
        {
            MeshInstance3D lamp = fitter.Fit(body, model, 1, place);
            lamps.Add(lamp);
            halos.Add(fitter.Halo(lamp, glow, 0.42f, new Vector3(0, -0.4f, 0)));
        }

        foreach (Vector3 place in builder.Straps)
        {
            straps.Add(fitter.Fit(body, model, 2, place));
        }

        // Two lights are enough for the whole car, and neither throws a shadow.
        lights = [fitter.Lamp(body, glow, 1.3f, 7, new Vector3(0, 2.2f, -3)), fitter.Lamp(body, glow, 1.3f, 7, new Vector3(0, 2.2f, 3.2f))];
        Vector3 window = builder.Window;

        foreach (float z in builder.Windows)
        {
            foreach (int side in new[] { -1, 1 })
            {
                MeshInstance3D pane = new() { Mesh = fitter.Kit.Card, MaterialOverride = fitter.Kit.Effect("Pane"), CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, Position = new Vector3(side * (builder.Wall + 0.01f), (window.Y + window.Z) * 0.5f, z), Rotation = new Vector3(0, side * MathF.PI * -0.5f, 0), Scale = new Vector3(window.X, (window.Z - window.Y) * 0.5f, 1) };
                body.AddChild(pane);
            }
        }
    }

    private readonly Fitter fitter;
    private readonly PaintedModel model;
    private readonly IReadOnlyList<Color> colors;
    private readonly Node3D body = new();
    private readonly MeshInstance3D shell;
    private readonly List<MeshInstance3D> lamps = [];
    private readonly List<MeshInstance3D> halos = [];
    private readonly List<MeshInstance3D> straps = [];
    private readonly OmniLight3D[] lights;
    private readonly Color glow = new(1, 0.8f, 0.5f);
    private int? color;

    /// <inheritdoc />
    public void Show(StoryState state, float tick)
    {
        int wanted = Math.Clamp(state.TrainColor, 0, colors.Count - 1);

        if (color != wanted)
        {
            shell.MaterialOverride = fitter.Glaze(model, colors[wanted]);
            color = wanted;
        }

        // So little that nobody seems to slide over the floor, while what hangs shows how the car leans.
        float time = tick * SimTime.Delta;
        float roll = (0.6f * MathF.Sin(time * 0.93f)) + (0.4f * MathF.Sin((time * 1.57f) + 1));
        body.Rotation = new Vector3(0.0012f * MathF.Sin(time * 0.71f), 0, 0.0045f * roll);

        for (int index = 0; index < lamps.Count; index++)
        {
            lamps[index].Rotation = new Vector3(0.05f * MathF.Sin((time * 1.3f) + index), 0, (-0.1f * roll) + (0.03f * MathF.Sin((time * 2.1f) + index)));
            float flicker = 0.93f + (0.05f * MathF.Sin((time * 5.3f) + (index * 2)));
            lamps[index].SetInstanceShaderParameter("lamps", flicker);
            halos[index].SetInstanceShaderParameter("strength", 0.42f * flicker);
        }

        for (int index = 0; index < straps.Count; index++)
        {
            straps[index].Rotation = new Vector3(0.09f * MathF.Sin((time * 1.5f) + (index * 0.7f)), 0, (-0.16f * roll) + (0.05f * MathF.Sin((time * 2.7f) + (index * 0.9f))));
        }

        foreach (OmniLight3D light in lights)
        {
            light.LightEnergy = 1.3f + (0.04f * MathF.Sin(time * 5.3f));
        }
    }
}
