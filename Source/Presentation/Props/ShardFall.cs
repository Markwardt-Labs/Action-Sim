namespace Markwardt.LingeringSky;

/// <summary>The sky coming down in pieces where something has broken through it: those from the middle are thrown far over the land, those from the rim only come loose and fall. Every piece is where it is by the moment alone.</summary>
internal sealed partial class ShardFall : MultiMeshInstance3D
{
    /// <summary>Cuts the pieces.</summary>
    /// <param name="kit">The shapes and materials.</param>
    /// <param name="breaking">Knows when each comes loose.</param>
    /// <param name="way">The direction in which the sky is struck.</param>
    /// <param name="floor">How far below the middle of the hole the pieces end.</param>
    public ShardFall(IModelKit kit, SkyBreak breaking, Vector3 way, float floor)
    {
        this.floor = floor;
        Random random = new(17);
        Vector3 side = way.Cross(Vector3.Up).Normalized();
        Vector3 rise = side.Cross(way);
        shards = new Shard[count];
        Multimesh = new MultiMesh { TransformFormat = MultiMesh.TransformFormatEnum.Transform3D, UseCustomData = true, Mesh = Plate(), InstanceCount = count, VisibleInstanceCount = 0 };
        MaterialOverride = kit.Effect("Shard");
        CastShadow = ShadowCastingSetting.Off;
        CustomAabb = new Aabb(Vector3.One * -260, Vector3.One * 520);

        for (int index = 0; index < count; index++)
        {
            // Evenly over the whole hole, the way seeds lie in a sunflower, and smaller toward the middle, where the blow fell.
            float share = MathF.Sqrt((index + 0.5f) / count);
            float turn = index * 2.39996f;
            Vector3 outward = (side * MathF.Cos(turn)) + (rise * MathF.Sin(turn));
            float thrown = MathF.Pow(1 - share, 1.1f);
            float large = Between(0, 1);
            Vector3 speed = (way * ((78 * thrown) + 7) * Between(0.55f, 1.25f)) + (outward * Between(6, 20) * (0.4f + share)) + new Vector3(0, Between(0, 9), 0);
            Basis lies = new(side, rise, -way);
            Vector3 axis = new Vector3(Between(-1, 1), Between(-1, 1), Between(-1, 1)).Normalized();
            shards[index] = new Shard((outward * share * radius) + (side * Between(-2.5f, 2.5f)) + (rise * Between(-2.5f, 2.5f)), speed, lies * new Basis(Vector3.Back, Between(0, MathF.Tau)), axis, Between(0.8f, 4.6f) * (1.3f - (0.7f * share)), 0.6f + (large * large * large * 4.4f) + (1.3f * share * Between(0.4f, 1)), breaking.Falls(share) + Between(0, 0.05f));
            Multimesh.SetInstanceCustomData(index, new Color(Between(0, 1), Between(0, 1), Between(0, 1), Between(0, 1)));
        }

        float Between(float low, float high)
            => low + ((float)random.NextDouble() * (high - low));
    }

    private readonly record struct Shard(Vector3 Start, Vector3 Speed, Basis Lies, Vector3 Axis, float Spin, float Size, float Loose);

    private readonly int count = 340;
    private readonly float radius = 31;
    private readonly float drag = 0.75f;
    private readonly float weight = 8.5f;
    private readonly float lasting = 6.8f;
    private readonly int corners = 7;
    private readonly float thickness = 0.022f;
    private readonly float floor;
    private readonly Shard[] shards;

    /// <summary>Shows the pieces at a moment.</summary>
    /// <param name="age">The seconds since the sky burst.</param>
    public void Show(float age)
    {
        Visible = age >= 0 && age < lasting;

        if (!Visible)
        {
            Multimesh.VisibleInstanceCount = 0;
            return;
        }

        Multimesh.VisibleInstanceCount = count;

        for (int index = 0; index < count; index++)
        {
            Shard shard = shards[index];
            float time = MathF.Max(0, age - shard.Loose);
            Vector3 place = shard.Start + (shard.Speed * ((1 - MathF.Exp(-drag * time)) / drag)) - new Vector3(0, weight * 0.5f * time * time, 0);

            // Until it comes loose a piece is still the sky itself, and in the end it melts away or is gone in the water.
            float size = age < shard.Loose || place.Y < -floor ? 0 : shard.Size * Math.Clamp((lasting - 0.4f - age) / 1.4f, 0, 1);
            Multimesh.SetInstanceTransform(index, new Transform3D((new Basis(shard.Axis, shard.Spin * time) * shard.Lies).Scaled(Vector3.One * MathF.Max(size, 0.0001f)), place));
        }
    }

    // A thin plate, whose corners the shader moves to make each piece another. The first coordinate counts the corners, the second goes from the middle to the edge.
    private ArrayMesh Plate()
    {
        List<Vector3> places = [];
        List<Vector3> ways = [];
        List<Vector2> marks = [];

        for (int corner = 0; corner < corners; corner++)
        {
            foreach (int face in new[] { 1, -1 })
            {
                Vector3 up = new(0, 0, face);
                (int first, int second) = face > 0 ? (corner + 1, corner) : (corner, corner + 1);
                Add(up * thickness, up, 0, 0);
                Add(Corner(first) + (up * thickness), up, first % corners, 1);
                Add(Corner(second) + (up * thickness), up, second % corners, 1);
            }

            Vector3 back = new(0, 0, -thickness);
            Vector3 front = new(0, 0, thickness);
            Vector3 outward = Corner(corner + 0.5f);

            foreach ((int at, Vector3 off) in new[] { (corner, back), (corner, front), (corner + 1, front), (corner, back), (corner + 1, front), (corner + 1, back) })
            {
                Add(Corner(at) + off, outward, at % corners, 1);
            }
        }

        Godot.Collections.Array arrays = [];
        arrays.Resize((int)Mesh.ArrayType.Max);
        arrays[(int)Mesh.ArrayType.Vertex] = places.ToArray();
        arrays[(int)Mesh.ArrayType.Normal] = ways.ToArray();
        arrays[(int)Mesh.ArrayType.TexUV] = marks.ToArray();
        ArrayMesh mesh = new();
        mesh.AddSurfaceFromArrays(Mesh.PrimitiveType.Triangles, arrays);
        return mesh;

        void Add(Vector3 place, Vector3 way, int corner, float edge)
        {
            places.Add(place);
            ways.Add(way);
            marks.Add(new Vector2(corner, edge));
        }

        Vector3 Corner(float number)
            => new(MathF.Cos(number / corners * MathF.Tau), MathF.Sin(number / corners * MathF.Tau), 0);
    }
}
