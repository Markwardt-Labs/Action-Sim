namespace Markwardt.LingeringSky;

/// <summary>Lays roofs course by course on the very slopes one can stand on, a little crooked but never by more than a hand, and builds their chimneys.</summary>
internal sealed class Roofer
{
    private readonly PlaceColors colors = new();
    private readonly float course = 0.275f;
    private readonly Weave weave = new(17);

    /// <summary>Lays the roof of a house.</summary>
    /// <param name="site">The frame of the house, with its ridge along X.</param>
    /// <param name="house">The house.</param>
    /// <param name="style">What it is like.</param>
    /// <param name="random">What chance is taken from.</param>
    public void Lay(Site site, Building house, HouseStyle style, Random random)
    {
        float half = house.Half.X + house.Overhang;
        float deep = house.Half.Y + house.Overhang;
        float low = house.Eaves - 0.15f;
        float rise = house.Pitch + 0.25f;
        float slope = MathF.Sqrt((deep * deep) + (rise * rise));
        int courses = Math.Max((int)MathF.Round(slope / course), 6);
        int columns = Math.Max((int)(half * 2 / 0.95f), 5);
        float phase = random.NextSingle() * 50;

        foreach (int side in new[] { -1, 1 })
        {
            Vector3 away = new Vector3(0, deep, side * rise).Normalized();
            Vector3 up = new Vector3(0, rise, -side * deep).Normalized();

            for (int row = 0; row < courses; row++)
            {
                float from = row / (float)courses;
                float to = Math.Min((row + 1.12f) / courses, 1);
                int number = row;
                float stray = (random.NextSingle() - 0.5f) * 0.02f;
                float shade = row == 0 ? -0.1f : 0;

                // A course lies on the one below it with its lower edge, whose thickness throws a line of shade.
                Vector3 At(float u, float v)
                {
                    float x = ((u * 2) - 1) * (half + stray);
                    float share = Mathf.Lerp(from, to, v);
                    float lift = Mathf.Lerp(0.052f, 0.004f, v) + (0.012f * weave.At(x * 0.9f, number + phase + (side * 20), 64, 64));
                    float ragged = v < 0.5f ? 0.018f * weave.At((x * 2.1f) + 9, number * 3.7f, 64, 64) : 0;
                    return new Vector3(x, low + (rise * share), side * deep * (1 - share)) + (away * (lift + Sag(x / half, share))) - (up * ragged);
                }

                site.Main.Sheet(style.Roof, columns, 1, At, away, (u, v) => new Vector2((u * half * 2) + (number * 3.1f), ((courses - number) - v) * course), (u, v) => shade + (0.12f * weave.At((u * half * 1.3f) + phase, number * 0.6f, 64, 64)) + (0.05f * from) - (v * 0.03f));
                site.Main.Sheet(style.Roof.Lit(-0.3f), columns, 1, (u, v) => At(u, 0) - (away * v * 0.05f), -up, (u, v) => new Vector2((u * half * 2) + (number * 3.1f), 0.02f + (v * 0.05f)));
            }

            // The underside is boarded, and the ends of the rafters show below the eaves.
            site.Main.Sheet(new Brush(Coating.Boards, colors.Beam.Lightened(0.05f), 0, -0.42f), 2, 2, (u, v) => new Vector3(((u * 2) - 1) * (half - 0.03f), low + (rise * v), side * deep * (1 - v)) - (away * 0.06f), -away);
            site.Main.Beam(style.Beam.Lit(-0.05f), new Vector3(-half + 0.03f, low - 0.055f, side * (deep - 0.05f)), new Vector3(half - 0.03f, low - 0.055f, side * (deep - 0.05f)), 0.1f, 0.05f, new Vector3(0, 0, side), random.Next(999));

            for (float x = -house.Half.X + 0.25f; x < house.Half.X; x += 0.62f)
            {
                site.Fine.Beam(style.Beam.Lit(-0.12f), new Vector3(x, low - 0.1f, side * (deep - 0.08f)), new Vector3(x, low + (rise * house.Overhang / deep) - 0.06f, side * (house.Half.Y - 0.05f)), 0.09f, 0.11f, Vector3.Right, random.Next(999));
            }
        }

        Rake(site, house, style, random, half, deep, low, rise);
        Ridge(site, style, random, half, low + rise);
    }

    /// <summary>Builds a chimney through the ridge.</summary>
    /// <param name="site">The frame of the house.</param>
    /// <param name="house">The house.</param>
    /// <param name="at">Where along the ridge it stands.</param>
    /// <param name="random">What chance is taken from.</param>
    /// <returns>Its mouth, in the frame of the house.</returns>
    public Vector3 Chimney(Site site, Building house, float at, Random random)
    {
        float ridge = house.Eaves + house.Pitch;
        float tall = 0.75f + (random.NextSingle() * 0.55f);
        float lean = (random.NextSingle() - 0.5f) * 0.1f;
        Site here = site.In(new Transform3D(new Basis(Vector3.Back, lean), new Vector3(at, ridge, 0)));
        Brush stone = new Brush(random.NextSingle() < 0.5f ? Coating.Rubble : Coating.Stone, colors.Rubbles[random.Next(colors.Rubbles.Count)]).Varied(random);
        here.Main.Slab(stone, new Vector3(0, (tall - 1) * 0.5f, 0), new Vector3(0.34f, (tall + 1) * 0.5f, 0.3f), 0.045f, null, 0.025f, random.Next(999));
        here.Main.Slab(stone.Lit(0.08f), new Vector3(0, tall * 0.42f, 0), new Vector3(0.385f, 0.05f, 0.345f), 0.025f, null, 0.012f, random.Next(999));
        here.Main.Slab(stone.Lit(0.1f), new Vector3(0, tall + 0.05f, 0), new Vector3(0.43f, 0.075f, 0.39f), 0.03f, null, 0.015f, random.Next(999));
        Brush clay = new(Coating.Plain, new Color(0.74f, 0.42f, 0.3f), 0, -0.02f);
        int pots = random.Next(1, 3);

        for (int pot = 0; pot < pots; pot++)
        {
            float aside = pots == 1 ? 0 : (pot - 0.5f) * 0.36f;
            here.Main.Turned(clay.Varied(random), new Vector3(aside, tall + 0.1f, 0), [new(0.13f, 0), new(0.105f, 0.2f), new(0.1f, 0.3f), new(0.14f, 0.33f), new(0.135f, 0.4f), new(0.095f, 0.41f), new(0.085f, 0.3f)], 9);
        }

        return here.Main.Frame.Origin + (here.Main.Frame.Basis * new Vector3(0, tall + 0.5f, 0));
    }

    /// <summary>Sets a vane on the end of a ridge.</summary>
    /// <param name="site">The frame of the house.</param>
    /// <param name="foot">Where it stands.</param>
    /// <param name="random">What chance is taken from.</param>
    public void Vane(Site site, Vector3 foot, Random random)
    {
        Brush iron = new(Coating.Plain, colors.Iron, 0, 0.06f);
        Site here = site.In(foot, random.NextSingle() * MathF.Tau);
        here.Main.Rod(iron, [Vector3.Zero, new(0, 0.95f, 0)], share => 0.028f * (1 - (share * 0.4f)), 6);
        here.Main.Rod(iron, [new(-0.4f, 0.72f, 0), new(0.36f, 0.72f, 0)], _ => 0.014f, 5);
        here.Main.Lump(new Brush(Coating.Plain, colors.Brass), new Vector3(0, 0.98f, 0), new Vector3(0.05f, 0.05f, 0.05f), 0, 1, 7);

        // A fish swims against the wind.
        here.Main.Sheet(iron, 6, 1, (u, v) => new Vector3(0.36f - (u * 0.62f), 0.72f + ((v - 0.5f) * (0.02f + (0.2f * MathF.Sin(MathF.Min(u * 1.25f, 1) * MathF.PI)) + (u > 0.82f ? 0.2f : 0))), 0), Vector3.Back, null, null, true);
    }

    // Boards run up the slanting edges at both ends and cross at the top, where something small is carved.
    private void Rake(Site site, Building house, HouseStyle style, Random random, float half, float deep, float low, float rise)
    {
        foreach (int end in new[] { -1, 1 })
        {
            Vector3 face = new(end, 0, 0);
            float x = end * (half - 0.015f);

            foreach (int side in new[] { -1, 1 })
            {
                Vector3 foot = new(x, low - 0.1f, side * (deep + 0.05f));
                Vector3 middle = new(x, low + (rise * 0.5f) - 0.115f + Sag(end, 0.5f), side * deep * 0.5f);
                Vector3 top = new(x, low + rise - 0.04f, side * -0.04f);
                site.Main.Beam(style.Beam.Varied(random, 0.05f), foot, middle, 0.2f, 0.055f, face, random.Next(999), 0.018f);
                site.Main.Beam(style.Beam.Varied(random, 0.05f), middle, top, 0.2f, 0.055f, face, random.Next(999), 0.018f);
            }

            site.Main.Turned(style.Beam.Lit(0.08f), new Vector3(x, low + rise - 0.12f, 0), [new(0.05f, 0), new(0.055f, 0.2f), new(0.03f, 0.24f), new(0.065f, 0.32f), new(0.05f, 0.4f), new(0, 0.52f)], 7);
        }
    }

    // Tiles ride on the ridge, one over the end of the next.
    private void Ridge(Site site, HouseStyle style, Random random, float half, float high)
    {
        int count = Math.Max((int)(half * 2 / 0.42f), 4);

        for (int index = 0; index < count; index++)
        {
            float from = (((index - 0.06f) / count * 2) - 1) * half;
            float to = (((index + 1) / (float)count * 2) - 1) * half;
            float down = Sag((from + to) * 0.5f / half, 1);
            site.Main.Rod(style.Roof.Varied(random, 0.09f).Lit(0.06f) with { Coating = Coating.Plain }, [new(from, high + down - 0.045f, 0), new(to, high + down - 0.065f, 0)], share => Mathf.Lerp(0.125f, 0.1f, share), 8, true, share => -0.1f * share);
        }
    }

    // How far below its slope the roof has settled at a place.
    private float Sag(float along, float up)
        => -0.05f * (1 - (along * along)) * MathF.Sin(Math.Clamp(up, 0, 1) * MathF.PI * 0.62f);
}
