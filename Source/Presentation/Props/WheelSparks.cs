namespace Markwardt.LingeringSky;

/// <summary>
/// What flies from the wheels of the train once they turn on nothing: sparks in every color that are flung back and aside, a glow
/// around each wheel, and the wake of light that they leave behind. Where each spark is follows from the moment alone, so that
/// everybody sees the same.
/// </summary>
/// <param name="kit">The shapes and materials.</param>
/// <param name="run">The way the train takes.</param>
/// <param name="wheels">Where the wheels touch the ground on one side, as X outward and Z along the part.</param>
/// <param name="behind">How far the part is behind the engine.</param>
internal sealed partial class WheelSparks(IModelKit kit, TrainRun run, IReadOnlyList<Vector2> wheels, float behind) : Node3D
{
    private readonly int alive = 26;
    private readonly float life = 0.95f;
    private readonly float swell = 0.9f;
    private readonly float wake = 3.4f;
    private readonly float gauge = 0.98f;
    private readonly Color[] colors = [new(1, 0.72f, 0.24f), new(1, 0.32f, 0.62f), new(0.26f, 0.76f, 1), new(0.62f, 0.38f, 1), new(0.3f, 0.95f, 0.7f), new(1, 0.92f, 0.7f)];
    private readonly ImmediateMesh ribbon = new();
    private ShaderMaterial? light;
    private Motes? motes;
    private OmniLight3D? lamp;

    /// <summary>Tells how strongly the wheels spark: not at all at first, then in fits and starts, and from then on without a break.</summary>
    /// <param name="seconds">How long ago the train began to move.</param>
    /// <returns>From nothing at zero to all they can at one.</returns>
    public float Force(float seconds)
    {
        float age = seconds - run.SparkTime;
        float grown = Math.Clamp(age / swell, 0, 1);
        return age <= 0 ? 0 : grown * (grown >= 1 ? 1 : 0.55f + (0.45f * MathF.Sin(age * 41)));
    }

    /// <summary>Shows the sparks of a moment.</summary>
    /// <param name="at">Where the part of the train is, as seen from here.</param>
    /// <param name="back">Turns places in the world into places as seen from here.</param>
    /// <param name="seconds">How long ago the train began to move.</param>
    public void Show(Transform3D at, Transform3D back, float seconds)
    {
        if (motes is null)
        {
            Build();
        }

        float force = Force(seconds);
        Visible = seconds > run.SparkTime;

        if (!Visible)
        {
            return;
        }

        // They hang on the train, or the engine would take them for out of sight as soon as it is far from where it set out.
        motes!.Clear();
        motes.Position = at.Origin;
        Transform3D from = at with { Origin = Vector3.Zero };

        for (int wheel = 0; wheel < wheels.Count * 2; wheel++)
        {
            int side = wheel % 2 == 0 ? 1 : -1;
            Vector2 spot = wheels[wheel / 2];
            Fling(from, new Vector3(side * spot.X, 0.03f, spot.Y), side, wheel, seconds, force);
        }

        motes.Finish();
        Trail(back, seconds);
        float flicker = 0.75f + (0.25f * MathF.Sin((seconds * 23) + behind) * MathF.Sin(seconds * 37));
        lamp!.Transform = new Transform3D(Basis.Identity, at * new Vector3(0, -0.3f, 0));
        lamp.LightEnergy = 1.5f * force * flicker;
        lamp.LightColor = Hue((seconds * 0.7f) + (behind * 0.13f)).Lerp(Colors.White, 0.25f);
    }

    private void Build()
    {
        motes = new Motes(kit, wheels.Count * 2 * (alive + 3), 60);
        AddChild(motes);
        light = new ShaderMaterial { Shader = kit.Shader("Wake") };
        light.SetShaderParameter("noise", kit.Noise);
        AddChild(new MeshInstance3D { Mesh = ribbon, CastShadow = GeometryInstance3D.ShadowCastingSetting.Off, CustomAabb = new Aabb(Vector3.One * -900, Vector3.One * 1800) });
        lamp = new OmniLight3D { OmniRange = 9, OmniAttenuation = 1.2f, LightSpecular = 0 };
        AddChild(lamp);
    }

    // The sparks of one wheel. Each has its number, from which everything about it follows.
    private void Fling(Transform3D at, Vector3 wheel, int side, int number, float seconds, float force)
    {
        float rate = alive / life;
        float phase = Chance(number, 7, 3);
        int newest = (int)MathF.Floor((seconds * rate) + phase);

        for (int index = 0; index < alive; index++)
        {
            int spark = newest - index;
            float born = (spark - phase) / rate;
            float age = seconds - born;

            if (born < run.SparkTime || Chance(spark, number, 1) > Force(born))
            {
                continue;
            }

            float own = life * (0.45f + (0.55f * Chance(spark, number, 2)));
            float share = age / own;

            if (share >= 1)
            {
                continue;
            }

            // Flung off against the turn of the wheel, and then left behind by the train.
            float up = Chance(spark, number, 4);
            Vector3 way = new(side * (0.3f + (2.6f * Chance(spark, number, 5))), (up * up * 4.2f) - 0.9f, -1.6f - (4.4f * Chance(spark, number, 6)));
            Vector3 place = wheel + (way * age) + (new Vector3(0, -1.5f, -7.5f) * age * age * 0.5f);
            place += new Vector3(MathF.Sin((age * 19) + spark), MathF.Cos((age * 23) + spark), 0) * 0.05f;
            bool isStar = spark % 4 == 0;
            Color color = colors[(int)(Chance(spark, number, 8) * colors.Length) % colors.Length];
            float bright = MathF.Pow(1 - share, 0.7f) * Math.Clamp(age * 40, 0, 1);
            motes!.Add(at * place, (isStar ? 0.34f : 0.13f) * (1.15f - (0.6f * share)), color with { A = bright }, isStar ? SparkShape.Star : SparkShape.Soft, spark);
        }

        float throb = force * (0.7f + (0.3f * MathF.Sin((seconds * 31) + (number * 2.3f))));
        Color halo = Hue((seconds * 0.9f) + (number * 0.17f));
        motes!.Add(at * wheel, 0.95f, halo with { A = 0.6f * throb }, SparkShape.Glow);
        motes.Add(at * (wheel + new Vector3(0, 0.02f, 0)), 0.36f, new Color(1, 0.98f, 0.92f, 0.95f * throb), SparkShape.Star, seconds * 5);
    }

    // Two bands of light run from the last wheels of the part along the way it came, and fray as they are left behind.
    private void Trail(Transform3D back, float seconds)
    {
        ribbon.ClearSurfaces();
        float last = seconds + (wheels[^1].Y / run.Speed);
        float tail = MathF.Max(run.SparkTime, last - wake);

        if (last - tail < 0.05f)
        {
            return;
        }

        int count = 44;

        foreach (int side in new[] { -1, 1 })
        {
            foreach (float turn in new[] { 0, MathF.PI * 0.5f })
            {
                ribbon.SurfaceBegin(Mesh.PrimitiveType.TriangleStrip, light);

                for (int index = 0; index <= count; index++)
                {
                    float share = (float)index / count;
                    float then = Mathf.Lerp(tail, last, share);
                    float age = last - then;
                    Transform3D at = back * run.At(then, behind);
                    float loose = age * age * 0.055f;
                    float bright = MathF.Pow(share, 1.6f) * Math.Clamp((1 - share) * 12, 0, 1) * Math.Clamp((then - run.SparkTime) * 2.5f, 0, 1);
                    Vector3 middle = at * new Vector3((side * gauge) + (loose * MathF.Sin((then * 5.1f) + side)), 0.02f + (loose * MathF.Sin((then * 3.7f) + (side * 2) + behind)), 0);
                    float wide = 0.24f + (age * 0.13f);
                    Vector3 half = at.Basis * new Vector3(MathF.Cos(turn) * wide, MathF.Sin(turn) * wide, 0);
                    ribbon.SurfaceSetColor(Hue((then * 0.55f) + (side * 0.12f)) with { A = bright });
                    ribbon.SurfaceSetUV(new Vector2(then * 1.6f, 0));
                    ribbon.SurfaceAddVertex(middle - half);
                    ribbon.SurfaceSetUV(new Vector2(then * 1.6f, 1));
                    ribbon.SurfaceAddVertex(middle + half);
                }

                ribbon.SurfaceEnd();
            }
        }
    }

    private Color Hue(float at)
    {
        float place = Mathf.PosMod(at, 1) * colors.Length;
        int from = (int)place % colors.Length;
        return colors[from].Lerp(colors[(from + 1) % colors.Length], place - MathF.Floor(place));
    }

    // A number between zero and one that belongs to a spark and to one thing about it.
    private float Chance(int spark, int wheel, int about)
    {
        uint mixed = unchecked(((uint)spark * 374761393) + ((uint)wheel * 668265263) + ((uint)about * 2246822519));
        mixed = (mixed ^ (mixed >> 13)) * 1274126177;
        return ((mixed ^ (mixed >> 16)) & 0xFFFFFF) / 16777216f;
    }
}
