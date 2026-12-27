namespace Markwardt.LingeringSky;

/// <summary>What moves in a clock on a wall: its hands, which show the hour of the story, and its pendulum. The case is built with the rest of the room.</summary>
internal sealed partial class RegulatorView : Node3D, IStagePiece
{
    private readonly PlaceColors colors = new();
    private readonly Node3D hour;
    private readonly Node3D minute;
    private readonly Node3D pendulum;

    /// <summary>Makes its hands and its pendulum.</summary>
    /// <param name="kit">The shapes and materials.</param>
    /// <param name="paints">What they are shown with.</param>
    public RegulatorView(IModelKit kit, PlacePaints paints)
    {
        Brush ink = new(Coating.Plain, new Color(0.22f, 0.18f, 0.22f));
        Brush brass = new(Coating.Plain, colors.Brass, 0, 0.16f);
        Vector3 dial = new(0, 0.97f, 0.131f);
        hour = Part(kit, paints, dial, carver => carver.Slab(ink, new Vector3(0, 0.032f, 0), new Vector3(0.007f, 0.045f, 0.001f), 0));
        minute = Part(kit, paints, dial + new Vector3(0, 0, 0.003f), carver =>
        {
            carver.Slab(ink, new Vector3(0, 0.048f, 0), new Vector3(0.0045f, 0.07f, 0.001f), 0);
            carver.Turned(brass, Vector3.Zero, [new(0.012f, 0), new(0.01f, 0.005f), new(0, 0.006f)], 10, new Basis(Vector3.Right, MathF.PI * 0.5f));
        });
        pendulum = Part(kit, paints, new Vector3(0, 0.74f, 0.065f), carver =>
        {
            carver.Slab(brass, new Vector3(0, -0.24f, 0), new Vector3(0.006f, 0.24f, 0.003f), 0);
            carver.Turned(brass, new Vector3(0, -0.5f, 0), [new(0, -0.008f), new(0.06f, -0.004f), new(0.066f, 0.004f), new(0.05f, 0.012f), new(0, 0.016f)], 20, new Basis(Vector3.Right, MathF.PI * 0.5f));
        });
    }

    /// <inheritdoc />
    public void Show(StoryState state, float tick)
    {
        float seconds = tick / SimTime.TicksPerSecond;
        hour.Rotation = new Vector3(0, 0, -state.Hour * MathF.Tau / 12);
        minute.Rotation = new Vector3(0, 0, -state.Hour * MathF.Tau);
        pendulum.Rotation = new Vector3(0, 0, 0.1f * MathF.Sin(seconds * MathF.PI));
    }

    private Node3D Part(IModelKit kit, PlacePaints paints, Vector3 place, Action<Carver> work)
    {
        Carver carver = new(Transform3D.Identity, kit.Places.Extents);
        work(carver);
        ArrayMesh mesh = new();
        carver.Solid.Commit(mesh, paints.Scenery);
        MeshInstance3D part = new() { Mesh = mesh, Position = place, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, VisibilityRangeEnd = 45 };
        AddChild(part);
        return part;
    }
}
