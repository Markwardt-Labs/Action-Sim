namespace Markwardt.LingeringSky;

/// <summary>Covers roofs of any shape: lays courses on each of their slopes, caps the edges where slopes meet, and trims those where they end.</summary>
internal sealed class Tiler
{
    private readonly PlaceColors colors = new();
    private readonly Weave weave = new(19);
    private readonly float course = 0.275f;
    private readonly float sharp = 0.84f;

    /// <summary>Covers a roof.</summary>
    /// <param name="site">The frame of the house, with its front toward positive Z.</param>
    /// <param name="form">The shape of the roof.</param>
    /// <param name="foot">How far its lowest edge is above the origin.</param>
    /// <param name="style">What the house is like.</param>
    /// <param name="random">What chance is taken from.</param>
    public void Lay(Site site, RoofForm form, float foot, HouseStyle style, Random random)
    {
        RoofFace[] faces = [.. form.Faces()];
        float rise = MathF.Max(form.Rise, 0.01f);
        float phase = random.NextSingle() * 50;

        // How far below its slope the roof has settled at a place, less where it is held by walls.
        float Sag(Vector2 at, float high)
            => -0.05f * MathF.Min(form.Area.Size.X / 7, 1) * (1 - MathF.Pow(at.X / (form.Area.Size.X * 0.5f), 2)) * MathF.Sin(Math.Clamp(high / rise, 0, 1) * MathF.PI * 0.62f);

        Vector3 On(RoofFace face, Vector2 at)
            => new(at.X, foot + face.At(at) + Sag(at, face.At(at)), at.Y);

        for (int index = 0; index < faces.Length; index++)
        {
            Cover(site, faces[index], On, style, random, phase + (index * 7));
            Below(site, faces[index], On);
        }

        for (int index = 0; index < faces.Length; index++)
        {
            RoofFace face = faces[index];

            for (int corner = 0; corner < face.Corners.Count; corner++)
            {
                Vector2 from = face.Corners[corner];
                Vector2 to = face.Corners[(corner + 1) % face.Corners.Count];

                if (from.DistanceTo(to) < 0.05f)
                {
                    continue;
                }

                int beyond = Array.FindIndex(faces, other => other != face && MathF.Abs(other.At(from) - face.At(from)) < 0.006f && MathF.Abs(other.At(to) - face.At(to)) < 0.006f);

                if (beyond < 0)
                {
                    Trim(site, face, On(face, from), On(face, to), style, random);
                }
                else if (beyond > index && face.Away.Dot(faces[beyond].Away) < sharp)
                {
                    Cap(site, On(face, from), On(face, to), (face.Away + faces[beyond].Away).Normalized(), style, random);
                }
            }
        }
    }

    // Lays courses from the lower edge of a slope to its upper one, each as wide as the slope is there.
    private void Cover(Site site, RoofFace face, Func<RoofFace, Vector2, Vector3> on, HouseStyle style, Random random, float phase)
    {
        Vector2 rising = new(face.Slope.X, face.Slope.Z);
        float steep = rising.Length();
        rising = steep > 0.01f ? rising / steep : new Vector2(0, -1);
        Vector2 across = new(-rising.Y, rising.X);
        float least = face.Corners.Min(corner => corner.Dot(rising));
        float most = face.Corners.Max(corner => corner.Dot(rising));
        float slope = (most - least) * MathF.Sqrt(1 + (steep * steep));
        bool isSmooth = style.Cover is RoofCover.Turf or RoofCover.Copper;
        float high = style.Cover switch { RoofCover.Thatch => 0.5f, RoofCover.Planks => 0.24f, RoofCover.Turf or RoofCover.Copper => 0.8f, _ => course };
        int courses = Math.Max((int)MathF.Round(slope / high), 1);
        float lift = style.Cover switch { RoofCover.Thatch => 0.03f, RoofCover.Turf => 0.05f, RoofCover.Copper => 0.02f, _ => 0.05f };
        Vector3 away = face.Away;
        Vector3 up = new Vector3(rising.X, steep, rising.Y).Normalized();

        for (int row = 0; row < courses; row++)
        {
            int number = row;
            float from = row / (float)courses;
            float to = MathF.Min((row + (isSmooth ? 1 : 1.12f)) / courses, 1);
            (float left, float right) = Span(least + ((most - least) * from));
            int columns = Math.Max((int)((right - left) / 0.95f), 1);

            Vector3 At(float u, float v)
            {
                float along = least + ((most - least) * Mathf.Lerp(from, to, v));
                (float start, float end) = Span(along);
                float side = Mathf.Lerp(start, end, u);
                float stray = weave.At((side * 0.9f) + phase, isSmooth ? (along * 0.9f) + phase : number + phase, 64, 64);
                float raised = isSmooth ? lift + (style.Cover == RoofCover.Turf ? 0.03f * stray : 0) : Mathf.Lerp(lift, 0.004f, v) + (0.012f * stray);
                float ragged = v < 0.5f && !isSmooth ? 0.018f * weave.At((side * 2.1f) + 9, number * 3.7f, 64, 64) : 0;
                return on(face, (rising * along) + (across * side)) + (away * raised) - (up * ragged);
            }

            Vector2 Coord(float u, float v)
                => new((Mathf.Lerp(left, right, u) * 1f) + (number * 3.1f), ((courses - number) - v) * slope / courses * (high / course > 1.2f ? 1 : course * courses / slope));

            float Light(float u, float v)
                => (row == 0 ? -0.1f : 0) + (0.12f * weave.At((u * (right - left) * 0.6f) + phase, number * 0.6f, 64, 64)) + (0.05f * from) - (v * 0.03f);

            switch (style.Cover)
            {
                case RoofCover.Patchwork:
                    for (int column = 0; column < columns; column++)
                    {
                        (Coating coating, Color tint) = colors.Roofs[random.Next(colors.Roofs.Count)];
                        Brush brush = new Brush(coating, tint.Lerp(new Color(0.58f, 0.47f, 0.41f), 0.4f)).Varied(random, 0.12f);
                        int own = column;
                        site.Main.Sheet(brush, 1, 1, (u, v) => At((own + u) / columns, v), away, (u, v) => Coord((own + u) / columns, v), (u, v) => Light((own + u) / columns, v));
                        site.Main.Sheet(brush.Lit(-0.3f), 1, 1, (u, v) => At((own + u) / columns, 0) - (away * v * 0.05f), -up);
                    }

                    break;

                case RoofCover.Planks:
                    Brush plank = style.Roof.Varied(random, 0.12f) with { IsTurned = true };
                    site.Main.Sheet(plank, columns, 1, At, away, (u, v) => new Vector2((Mathf.Lerp(left, right, u) / 2.2f) + (number * 0.37f), (number + v) * 0.22f) * new Vector2(2.6f, 1), Light);
                    site.Main.Sheet(plank.Lit(-0.4f), columns, 1, (u, v) => At(u, 0) - (away * v * 0.045f), -up);
                    break;

                case RoofCover.Thatch:
                    site.Main.Sheet(style.Roof.Varied(random, 0.05f), Math.Max(columns, 3), 1, At, away, (u, v) => new Vector2(Mathf.Lerp(left, right, u) + (number * 0.7f), v * 0.62f), Light);
                    site.Main.Sheet(style.Roof.Lit(-0.08f), Math.Max(columns, 3), 1, (u, v) => At(u, 0) - (away * v * 0.03f), -up);
                    break;

                default:
                    site.Main.Sheet(style.Roof, columns, 1, At, away, Coord, Light);

                    if (!isSmooth)
                    {
                        site.Main.Sheet(style.Roof.Lit(-0.3f), columns, 1, (u, v) => At(u, 0) - (away * v * 0.05f), -up, (u, v) => new Vector2(Mathf.Lerp(left, right, u) + (number * 3.1f), 0.02f + (v * 0.05f)));
                    }

                    break;
            }
        }

        (float first, float last) = Span((least + most) * 0.5f);

        if (style.Cover == RoofCover.Copper)
        {
            for (float side = face.Corners.Min(corner => corner.Dot(across)) + 0.12f; side < face.Corners.Max(corner => corner.Dot(across)); side += 0.56f)
            {
                Seam(side);
            }
        }
        else if (style.Cover == RoofCover.Turf)
        {
            for (int tuft = 0; tuft < (int)((last - first) * slope * 2.6f); tuft++)
            {
                float along = Mathf.Lerp(least, most, random.NextSingle());
                (float start, float end) = Span(along);
                Vector3 place = on(face, (rising * along) + (across * Mathf.Lerp(start, end, random.NextSingle())));
                float turn = random.NextSingle() * MathF.PI;
                float size = 0.14f + (random.NextSingle() * 0.09f);
                site.Fine.Card(random.NextSingle() < 0.6f ? Spray.Tuft : random.NextSingle() < 0.6f ? Spray.Seeds : Spray.Flowers, new Color(0.56f, 0.6f, 0.3f), place + new Vector3(0, size + 0.02f, 0), new Vector3(MathF.Cos(turn), 0, MathF.Sin(turn)) * size * 1.2f, new Vector3(0, size, 0), Vector3.Up, 0.12f, 0, 0.03f, 0.35f);
            }
        }

        void Seam(float side)
        {
            float low = float.PositiveInfinity;
            float top = float.NegativeInfinity;

            for (int step = 0; step <= 24; step++)
            {
                float along = Mathf.Lerp(least, most, step / 24f);
                (float start, float end) = Span(along);

                if (side > start && side < end)
                {
                    (low, top) = (MathF.Min(low, along), MathF.Max(top, along));
                }
            }

            if (top - low > 0.1f)
            {
                site.Main.Beam(style.Roof.Lit(0.12f), on(face, (rising * low) + (across * side)) + (away * 0.035f), on(face, (rising * top) + (across * side)) + (away * 0.035f), 0.035f, 0.05f, away, 0, 0, Hidden.Back);
            }
        }

        // Where a line across the slope enters and leaves it.
        (float Left, float Right) Span(float along)
        {
            along = Math.Clamp(along, least + 0.0002f, most - 0.0002f);
            float start = float.PositiveInfinity;
            float end = float.NegativeInfinity;

            for (int corner = 0; corner < face.Corners.Count; corner++)
            {
                Vector2 one = face.Corners[corner];
                Vector2 two = face.Corners[(corner + 1) % face.Corners.Count];
                (float here, float there) = (one.Dot(rising), two.Dot(rising));

                if ((here <= along && there >= along) || (here >= along && there <= along))
                {
                    float share = MathF.Abs(there - here) < 1e-6f ? 0 : (along - here) / (there - here);
                    float at = one.Lerp(two, share).Dot(across);
                    (start, end) = (MathF.Min(start, at), MathF.Max(end, at));
                }
            }

            return start > end ? (0, 0) : (start, end);
        }
    }

    // The underside is boarded.
    private void Below(Site site, RoofFace face, Func<RoofFace, Vector2, Vector3> on)
    {
        Brush brush = new(Coating.Boards, colors.Beam.Lightened(0.05f), 0, -0.42f);
        Vector3 down = face.Away * 0.06f;

        for (int corner = 1; corner + 1 < face.Corners.Count; corner++)
        {
            Vector3 last = on(face, face.Corners[corner + 1]) - down;
            site.Main.Plate(brush, on(face, face.Corners[0]) - down, on(face, face.Corners[corner]) - down, last, last, -face.Away, new Rect2(0, 0, 2, 2));
        }
    }

    // An edge that nothing joins: a board runs along it, or whatever the roof is thick of shows there.
    private void Trim(Site site, RoofFace face, Vector3 from, Vector3 to, HouseStyle style, Random random)
    {
        Vector3 middle = (from + to) * 0.5f;
        Vector3 along = Heading.Flat(to - from).Normalized();
        Vector3 outward = new(along.Z, 0, -along.X);
        outward = outward.Dot(Heading.Flat(middle)) < 0 ? -outward : outward;

        if (style.Cover is RoofCover.Thatch or RoofCover.Turf)
        {
            Brush brush = style.Cover == RoofCover.Thatch ? style.Roof.Lit(-0.12f) : new Brush(Coating.Earth, new Color(0.46f, 0.37f, 0.28f), 0, -0.1f);
            Vector3 lift = face.Away * (0.05f);
            Vector3 fall = (face.Away * -0.26f) - (outward * 0.03f);
            int columns = Math.Max((int)(from.DistanceTo(to) / 0.8f), 1);
            site.Main.Sheet(brush, columns, 2, (u, v) => from.Lerp(to, u) + lift + (fall * v) + (outward * 0.05f * MathF.Sin(v * MathF.PI)), outward, (u, v) => new Vector2(u * from.DistanceTo(to), v * 0.3f), (_, v) => 0.1f - (0.4f * v));
            site.Main.Sheet(brush.Lit(-0.5f), 1, 1, (u, v) => from.Lerp(to, u) + lift + fall - (outward * 0.3f * v), Vector3.Down);
            return;
        }

        Vector3 low = new(0, -0.075f, 0);
        site.Main.Beam(style.Beam.Varied(random, 0.05f), from + low - (outward * 0.012f), to + low - (outward * 0.012f), 0.17f, 0.05f, outward, random.Next(999), 0.016f);

        // The ends of the rafters show below level eaves.
        if (MathF.Abs(from.Y - to.Y) < 0.05f && from.DistanceTo(to) > 1.8f && face.Slope.Length() > 0.2f && face.Slope.X * outward.X + (face.Slope.Z * outward.Z) < 0)
        {
            float length = from.DistanceTo(to);
            Vector3 inward = (outward * -0.34f) + new Vector3(0, 0.34f * new Vector2(face.Slope.X, face.Slope.Z).Length(), 0);

            for (float at = 0.75f; at < length - 0.7f; at += 0.62f)
            {
                Vector3 end = from.Lerp(to, at / length) + new Vector3(0, -0.13f, 0) - (outward * 0.05f);
                site.Fine.Beam(style.Beam.Lit(-0.12f), end, end + inward, 0.09f, 0.1f, along, random.Next(999));
            }
        }
    }

    // Whatever keeps the rain out where two slopes meet, one piece over the end of the next.
    private void Cap(Site site, Vector3 from, Vector3 to, Vector3 away, HouseStyle style, Random random)
    {
        (from, to) = from.Y > to.Y ? (to, from) : (from, to);
        float length = from.DistanceTo(to);
        Vector3 along = (to - from) / length;

        if (style.Cover == RoofCover.Thatch)
        {
            // A roll of straw, tied down with twigs.
            site.Main.Rod(style.Roof.Lit(-0.05f), [from + (away * 0.03f), to + (away * 0.03f)], _ => 0.17f, 7);
            Vector3 aside = along.Cross(away).Normalized();

            for (float at = 0.25f; at < length; at += 0.5f)
            {
                Vector3 place = from + (along * at) + (away * 0.05f);
                site.Fine.Rod(new Brush(Coating.Bark, colors.Bark), [place + (aside * 0.24f) - (away * 0.06f), place + (away * 0.16f), place - (aside * 0.24f) - (away * 0.06f)], _ => 0.016f, 4, false);
            }

            return;
        }

        if (style.Cover == RoofCover.Turf)
        {
            site.Main.Rod(new Brush(Coating.Grass, style.Roof.Tint.Lightened(0.05f)), [from, to], _ => 0.1f, 6);
            return;
        }

        if (style.Cover is RoofCover.Planks or RoofCover.Copper)
        {
            site.Main.Beam(style.Roof.Lit(0.1f), from + (away * 0.04f), to + (away * 0.04f), 0.16f, 0.07f, away, random.Next(999), 0.02f);
            return;
        }

        int count = Math.Max((int)(length / 0.42f), 1);
        float girth = style.Roof.Coating == Coating.Slates ? 0.085f : 0.112f;

        for (int index = 0; index < count; index++)
        {
            Vector3 start = from + (along * length * (index - 0.06f) / count) + (away * (girth * -0.12f));
            Vector3 end = from + (along * length * (index + 1) / count) + (away * (girth * -0.3f));
            Brush tile = style.Cover == RoofCover.Patchwork ? new Brush(Coating.Plain, colors.Roofs[random.Next(colors.Roofs.Count)].Tint) : style.Roof with { Coating = Coating.Plain };
            site.Main.Rod(tile.Varied(random, 0.09f).Lit(0.06f), [start, end], share => Mathf.Lerp(girth, girth * 0.8f, share), 7, true, share => -0.1f * share);
        }
    }
}
