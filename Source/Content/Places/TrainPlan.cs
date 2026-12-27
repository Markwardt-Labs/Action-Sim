namespace Markwardt.LingeringSky;

/// <summary>The inside of the first car, underway: seats along both sides, luggage nets, and a hook in the ceiling.</summary>
internal sealed class TrainPlan
{
    private readonly Vector2 half = new(2.3f, 6.8f);
    private readonly float ceiling = 2.95f;

    // The walls reach far outward, or friends who crowd each other at a seat would be squeezed through them.
    private readonly float thick = 1;

    /// <summary>Draws the plan.</summary>
    /// <returns>The place with everything in it.</returns>
    public ScenePlan Draw()
        => new()
        {
            Id = SceneId.Train,
            Name = "The train",
            Bounds = new Rect2(-3, -8, 6, 16),
            Fixtures = [new Fixture(FixtureKind.Cabin, Vector3.Zero)],
            Extras =
            [
                Box(0, 0, half.X, half.Y, -0.5f, 0), Box(0, 0, half.X, half.Y, ceiling, ceiling + 0.4f), Box(-half.X - thick, 0, thick + 0.12f, half.Y, 0, ceiling), Box(half.X + thick, 0, thick + 0.12f, half.Y, 0, ceiling),
                Box(0, -half.Y - thick, half.X, thick + 0.12f, 0, ceiling), Box(0, half.Y + thick, half.X, thick + 0.12f, 0, ceiling),
                Box(1.76f, -1.45f, 0.37f, 1, 0, 0.48f), Box(-1.66f, -1.7f, 0.36f, 0.5f, 0, 0.62f), Box(-1.66f, 0, 0.36f, 0.44f, 0, 0.51f), Box(-1.66f, 1.7f, 0.36f, 0.45f, 0, 0.62f), Box(1.86f, 6.3f, 0.26f, 0.28f, 0, 0.95f)
            ],
            Room = new Aabb(new Vector3(-1.5f, 0.7f, -6.4f), new Vector3(3, 1.75f, 12.8f)),
            Fences = [new("Car", Vector2.Zero, new Vector2(2.1f, 6.5f), 0)],
            Spots = new Dictionary<string, Vector3>
            {
                ["posy"] = new(1.37f, 0, -1.5f),
                ["orrin"] = new(-0.2f, 0, -6),
                ["top"] = new(-1.62f, 0.62f, -1.7f),
                ["oar"] = new(-1.62f, 0.62f, 0),
                ["doll"] = new(-1.62f, 0.62f, 1.7f),
                ["sack"] = new(0, 0, 0.4f)
            },
            Arrival = new Vector3(0, 0, 4.6f),
            ArrivalYaw = MathF.PI
        };

    private Solid Box(float x, float z, float halfX, float halfZ, float bottom, float top)
        => new() { Middle = new Vector2(x, z), Half = new Vector2(halfX, halfZ), Yaw = 0, Bottom = bottom, Top = top, Surface = Surface.Wood };
}
