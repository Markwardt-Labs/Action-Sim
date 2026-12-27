namespace Markwardt.LingeringSky;

/// <summary>A globe of water that hangs in the air, with a fish in some that has not noticed.</summary>
internal sealed partial class GlobeView : Node3D, IStagePiece
{
    private readonly Node3D? fish;
    private readonly float size;
    private readonly float phase;

    /// <summary>Makes the globe.</summary>
    /// <param name="fixture">Where it hangs, how large it is, and whether something swims in it.</param>
    /// <param name="kit">The shapes and materials.</param>
    /// <param name="paints">What it is shown with.</param>
    public GlobeView(Fixture fixture, IModelKit kit, PlacePaints paints)
    {
        size = fixture.Size;
        phase = (fixture.Place.X * 1.7f) + fixture.Place.Z;
        AddChild(new MeshInstance3D { Mesh = kit.Ball, MaterialOverride = paints.Globe, Scale = Vector3.One * size, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off });

        if (fixture.Variant % 5 is 0 or 2 or 3)
        {
            StreetBook book = new();
            Carver carver = new(Transform3D.Identity, kit.Places.Extents);
            book.Fish(carver, new[] { new Color(0.92f, 0.5f, 0.24f), new Color(0.86f, 0.74f, 0.42f), new Color(0.7f, 0.36f, 0.36f) }[(int)MathF.Abs(phase) % 3]);
            ArrayMesh mesh = new();
            carver.Solid.Commit(mesh, paints.Scenery);
            fish = new Node3D();
            fish.AddChild(new MeshInstance3D { Mesh = mesh, Scale = Vector3.One * Math.Clamp(size * 0.42f, 0.24f, 1.3f), CastShadow = GeometryInstance3D.ShadowCastingSetting.Off });
            AddChild(fish);
        }
    }

    /// <inheritdoc />
    public void Show(StoryState state, float tick)
    {
        if (fish is null)
        {
            return;
        }

        float turn = (tick * 0.0085f / MathF.Sqrt(size)) + phase;
        float round = size * 0.46f;
        fish.Transform = new Transform3D(new Basis(Vector3.Up, turn + (MathF.PI * 0.5f)) * new Basis(Vector3.Up, 0.16f * MathF.Sin(tick * 0.16f)), new Vector3(MathF.Sin(turn) * round, size * 0.22f * MathF.Sin(turn * 0.7f), MathF.Cos(turn) * round));
    }
}
