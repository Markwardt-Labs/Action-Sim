namespace Markwardt.LingeringSky;

/// <summary>The small lights between the worlds that fly past the windows of the train, the nearer the faster.</summary>
/// <param name="kit">The shapes and materials.</param>
internal sealed partial class PassingLights(IModelKit kit) : Node3D
{
    private readonly int count = 130;
    private readonly float loop = 210;
    private readonly Color[] colors = [new(1, 0.82f, 0.5f), new(1, 0.5f, 0.76f), new(0.5f, 0.86f, 1), new(0.74f, 0.58f, 1), new(0.52f, 1, 0.84f)];
    private Motes? motes;

    /// <summary>Shows them as they are at a moment.</summary>
    /// <param name="tick">The tick that is shown, with its fraction.</param>
    public void Show(float tick)
    {
        if (motes is null)
        {
            motes = new Motes(kit, count + (count / 9) + 1, loop);
            AddChild(motes);
        }

        motes.Clear();
        float seconds = tick * SimTime.Delta;

        for (int number = 0; number < count; number++)
        {
            Random random = new((number * 53) + 17);
            float side = number % 2 == 0 ? 1 : -1;
            float far = 4.5f + (MathF.Pow(random.NextSingle(), 1.7f) * 60);
            float high = (random.NextSingle() - 0.42f) * (3 + (far * 0.9f));
            float along = Mathf.PosMod((random.NextSingle() * loop) + (seconds * (9 + (random.NextSingle() * 8))), loop) - (loop * 0.5f);
            float size = (0.05f + (0.11f * random.NextSingle())) * (1 + (far * 0.045f));
            float swing = seconds * (0.4f + random.NextSingle());
            bool isStar = number % 3 == 0;
            Color color = colors[random.Next(colors.Length)];
            float bright = (0.7f + (0.3f * MathF.Sin((seconds * 3) + number))) * Math.Clamp(((loop * 0.5f) - MathF.Abs(along)) / 20, 0, 1);
            Vector3 place = new((side * far) + MathF.Sin(swing), high + (0.5f * MathF.Cos(swing * 1.3f)), along);
            motes.Add(place, size * (isStar ? 2.6f : 1), color with { A = bright }, isStar ? SparkShape.Star : SparkShape.Soft);

            if (number % 9 == 0)
            {
                motes.Add(place, size * 9, color with { A = 0.16f * bright }, SparkShape.Glow);
            }
        }

        motes.Finish();
    }
}
