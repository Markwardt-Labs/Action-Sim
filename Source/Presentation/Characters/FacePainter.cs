namespace Markwardt.ActionSim;

/// <summary>
/// Paints the picture of a face with a soft brush: eyes under a heavy line of lashes, dark on top and lighter at the bottom, thin brows,
/// a nose that is little more than a light on its tip and the shade under it, shaded lips and rosy cheeks. Nothing is painted where
/// there is no feature, so the skin of the head shows through.
/// </summary>
internal sealed class FacePainter
{
    private readonly int size = 512;
    private readonly float part = 0.011f;
    private readonly Color white = new(0.86f, 0.8f, 0.8f);
    private readonly Color teeth = new(0.94f, 0.92f, 0.89f);
    private readonly Color inside = new(0.36f, 0.11f, 0.1f);
    private readonly Color rose = new(0.88f, 0.36f, 0.32f);
    private readonly Profile lashes = new((-1.03f, 0), (-0.85f, 0.12f), (-0.4f, 0.27f), (0.2f, 0.38f), (0.65f, 0.41f), (0.92f, 0.28f), (1.08f, 0));
    private readonly Profile brows = new((-0.03f, 0), (0.06f, 0.62f), (0.22f, 1), (0.6f, 0.82f), (0.9f, 0.34f), (1.03f, 0));
    private readonly int[] sides = [1, -1];

    /// <summary>Paints a face.</summary>
    /// <param name="style">The measures of the face.</param>
    /// <param name="map">Where the features are.</param>
    /// <param name="eye">The color of the eyes.</param>
    /// <param name="hair">The color of the hair, which the brows take after.</param>
    /// <param name="skin">The color of the skin.</param>
    /// <param name="isFemale">Whether it is a woman's face, with longer lashes and more color on the lips.</param>
    /// <param name="isBlinking">Whether the eyes are shut.</param>
    /// <returns>The picture.</returns>
    public Picture Paint(FaceStyle style, FaceMap map, Color eye, Color hair, Color skin, bool isFemale, bool isBlinking)
    {
        FaceStyle face = isFemale ? style : style with
        {
            EyeHigh = style.EyeHigh * 0.92f,
            EyeLow = style.EyeLow * 0.9f,
            Iris = style.Iris * 0.94f,
            Tilt = style.Tilt + 0.05f,
            Lash = style.Lash * 0.88f,
            BrowLift = style.BrowLift - 0.0085f,
            BrowTilt = style.BrowTilt + 0.2f,
            BrowArch = style.BrowArch * 0.55f,
            BrowThick = style.BrowThick * 1.35f,
            MouthWide = style.MouthWide * 1.18f,
            Lips = style.Lips * 0.75f,
            Blush = style.Blush * 0.7f
        };
        Color deep = new(skin.R * 0.74f, skin.G * 0.57f, skin.B * 0.52f);
        Color line = new(skin.R * 0.36f, skin.G * 0.19f, skin.B * 0.17f);
        Color lash = new Color(0.1f, 0.07f, 0.07f).Lerp(hair, 0.1f);
        Color brow = new Paint(hair).Lit(hair.V > 0.8f ? -0.75f : -0.5f).Color.Lerp(line, 0.25f);
        byte[] data = new byte[size * size * 4];
        float pixel = map.Span / size;

        Parallel.For(0, size, Workshop.Spread, row =>
        {
            float y = map.Top - ((row + 0.5f) * pixel);

            for (int column = 0; column < size; column++)
            {
                float x = ((column + 0.5f) * pixel) - (map.Span * 0.5f);
                Color color = skin with { A = 0 };
                Tints(ref color, x, y, face, map, deep);

                if (MathF.Abs(MathF.Abs(x) - map.Eye.X) < 0.04f && y > map.Eye.Y - 0.03f && y < map.Eye.Y + 0.05f)
                {
                    float across = MathF.Abs(x) - map.Eye.X;
                    float up = y - map.Eye.Y;
                    Eye(ref color, across, up, x >= 0 ? 1 : -1, pixel, face, eye, lash, deep, line, skin, isFemale, isBlinking);
                    Brow(ref color, across, up, pixel, face, brow);
                }

                if (MathF.Abs(x) < 0.03f && MathF.Abs(y - map.Nose) < 0.04f)
                {
                    Nose(ref color, x, y, map, deep, line, skin, isFemale);
                }

                if (MathF.Abs(x) < 0.045f && MathF.Abs(y - map.Mouth) < 0.025f)
                {
                    Mouth(ref color, x, y - map.Mouth, pixel, face, deep, isFemale ? new Color(skin.R * 0.64f, skin.G * 0.29f, skin.B * 0.28f) : new Color(skin.R * 0.56f, skin.G * 0.34f, skin.B * 0.3f), skin, isFemale);
                }

                int at = ((row * size) + column) * 4;
                data[at] = (byte)Math.Clamp((int)MathF.Round(color.R * 255), 0, 255);
                data[at + 1] = (byte)Math.Clamp((int)MathF.Round(color.G * 255), 0, 255);
                data[at + 2] = (byte)Math.Clamp((int)MathF.Round(color.B * 255), 0, 255);
                data[at + 3] = (byte)Math.Clamp((int)MathF.Round(color.A * 255), 0, 255);
            }
        });

        return new Picture(size, data);
    }

    // The soft colors under the features: rosy cheeks and the shade around the eyes.
    private void Tints(ref Color color, float x, float y, FaceStyle face, FaceMap map, Color deep)
    {
        float aside = MathF.Abs(x);
        Over(ref color, rose, (0.1f + (0.34f * face.Blush)) * Soft(aside - (map.Eye.X * 1.3f), y - map.Eye.Y + (2.9f * part), 3.2f * part, 2.3f * part));
        Over(ref color, deep, 0.3f * Soft(aside - (map.Eye.X * 0.44f), y - map.Eye.Y - (0.7f * part), 1.2f * part, 2.8f * part));
        Over(ref color, deep, 0.3f * Soft(aside - map.Eye.X, y - map.Eye.Y - (0.5f * part), 2.9f * part, 2.4f * part));
    }

    private void Eye(ref Color color, float across, float up, int side, float pixel, FaceStyle face, Color eye, Color lash, Color deep, Color line, Color skin, bool isFemale, bool isBlinking)
    {
        float half = face.EyeWide * 0.5f;
        float reach = across / half;
        float level = face.Tilt * across;
        float inner = MathF.Min(MathF.Abs(reach), 1);
        float lower = level - (face.EyeLow * (1 - MathF.Pow(inner, 2.3f)));
        float upper = isBlinking ? lower + (0.35f * part) : level + (face.EyeHigh * MathF.Pow(1 - MathF.Pow(inner, face.Round), reach < 0 ? 0.92f : 0.8f));
        float swell = part * face.Lash * lashes[reach];

        if (!isBlinking)
        {
            float open = Cover(MathF.Min(MathF.Min(upper - up, up - lower), half - MathF.Abs(across)), pixel * 1.5f);

            if (open > 0)
            {
                Over(ref color, Ball(across, up, side, upper, lower, half, pixel, face, eye, level), open);
            }
        }
        else if (up > lower && up < upper + (2 * part) && inner < 1)
        {
            float lid = level + (face.EyeHigh * MathF.Pow(1 - MathF.Pow(inner, face.Round), 0.85f));
            Over(ref color, skin.Lerp(deep, 0.35f), Cover(MathF.Min(lid - up, up - lower), pixel * 3));
        }

        // A faint fold above the lid, a soft line under the eye that is strongest at the outer corner, and the shade beneath it.
        float fold = level + ((face.EyeHigh + (0.8f * part)) * MathF.Pow(1 - MathF.Pow(MathF.Min(MathF.Abs(reach) / 1.1f, 1), face.Round), 0.9f));
        Over(ref color, line, (isBlinking ? 0.25f : 0.5f) * Cover((0.05f * part) - MathF.Abs(up - fold), pixel * 2.6f) * Mathf.SmoothStep(1.05f, 0.6f, MathF.Abs(reach)));
        float rim = lower - (0.05f * part);
        Over(ref color, lash, 0.85f * Cover((0.085f * part) - MathF.Abs(up - rim), pixel * 2.2f) * Mathf.SmoothStep(-0.5f, 0.4f, reach) * Mathf.SmoothStep(1.06f, 0.92f, reach));
        Over(ref color, line, 0.5f * Cover((0.05f * part) - MathF.Abs(up - rim), pixel * 2.4f) * Mathf.SmoothStep(-1.05f, -0.8f, reach) * Mathf.SmoothStep(0.4f, -0.3f, reach));
        Over(ref color, deep, 0.4f * Soft(across - (0.3f * half), up - lower + (0.4f * part), 1.7f * part, 0.6f * part));
        Over(ref color, lash, Cover(MathF.Min(upper + swell - up, up - upper + (0.05f * part)), pixel * 1.9f) * Mathf.SmoothStep(1.1f, 1.02f, MathF.Abs(reach)));

        // The line of the lashes runs out into a point beyond the outer corner, a woman's into a few.
        float corner = face.Tilt * half;
        float length = part * face.Lash;
        Over(ref color, lash, Cover(Stroke(across, up, half * 0.74f, Lid(0.74f) + (0.16f * length), half + ((isFemale ? 0.62f : 0.42f) * length), corner + ((isFemale ? 0.2f : 0.02f) * length), 0.2f * length, 0), pixel * 2));

        if (isFemale)
        {
            Over(ref color, lash, 0.95f * Cover(Stroke(across, up, half * 0.62f, Lid(0.62f) + (0.2f * length), half + (0.38f * length), corner + (0.85f * length), 0.16f * length, 0), pixel * 2));
            Over(ref color, lash, 0.8f * Cover(Stroke(across, up, half * 0.4f, Lid(0.4f) + (0.24f * length), half + (0.02f * length), corner + (1.2f * length), 0.14f * length, 0), pixel * 2));
        }

        float Lid(float share)
            => isBlinking ? (face.Tilt * half * share) - (face.EyeLow * (1 - MathF.Pow(share, 2.3f))) + (0.35f * part) : (face.Tilt * half * share) + (face.EyeHigh * MathF.Pow(1 - MathF.Pow(share, face.Round), 0.8f));
    }

    // The ball of the eye: grayish and shaded by the lid, with an iris that is almost black on top and lighter at the bottom, and a small light in it.
    private Color Ball(float across, float up, int side, float upper, float lower, float half, float pixel, FaceStyle face, Color eye, float level)
    {
        Color shadow = new(0.48f, 0.4f, 0.43f);
        Color ball = white.Lerp(shadow, Math.Clamp((0.8f * Mathf.SmoothStep(upper - (0.95f * part), upper, up)) + (0.55f * Mathf.SmoothStep(0.55f, 1, MathF.Abs(across) / half)), 0, 1));
        float tall = face.Iris * 0.5f;
        float wide = tall * 0.97f;
        float middle = (level * 0.4f) + (tall * 0.9f) - face.EyeLow;
        float x = across + (0.12f * part);
        float y = up - middle;
        float ring = MathF.Sqrt((x * x / (wide * wide)) + (y * y / (tall * tall)));
        float rise = Math.Clamp((y / tall * 0.5f) + 0.5f, 0, 1);
        Color plain = new Paint(eye).Lit(-0.32f).Color;
        Color dark = new Paint(eye).Lit(-1).Color.Darkened(0.3f);
        Color bright = eye.Lerp(Colors.White, 0.2f);
        Color iris = bright.Lerp(plain, Mathf.SmoothStep(0.05f, 0.4f, rise)).Lerp(dark, 0.95f * Mathf.SmoothStep(0.38f, 0.86f, rise));
        iris = iris.Lerp(dark, 0.42f * MathF.Exp(-MathF.Pow((ring - 0.58f) / 0.08f, 2)));
        iris = iris.Lerp(bright, 0.3f * MathF.Exp(-MathF.Pow((ring - 0.72f) / 0.08f, 2)) * Mathf.SmoothStep(0.7f, 0.3f, rise));
        iris = iris.Lerp(dark.Darkened(0.4f), 0.9f * Mathf.SmoothStep(0.78f, 0.98f, ring));
        iris = iris.Lerp(dark.Darkened(0.75f), Mathf.SmoothStep(0.42f, 0.28f, ring));
        ball = ball.Lerp(iris, Cover((1 - ring) * wide, pixel * 2));
        ball = ball.Lerp(new Color(0.07f, 0.05f, 0.08f), 0.62f * Mathf.SmoothStep(upper - (0.55f * part), upper, up));
        float seen = side * (across + (0.12f * part));
        ball = ball.Lerp(new Color(0.94f, 0.96f, 1), Cover((1 - Oval(seen - (0.36f * wide), y - (0.33f * tall), 0.2f * wide, 0.2f * tall)) * wide * 0.2f, pixel * 2.4f));
        return ball.Lerp(Colors.White, 0.22f * Soft(seen + (0.4f * wide), y + (0.5f * tall), 0.3f * wide, 0.24f * tall));
    }

    private void Brow(ref Color color, float across, float up, float pixel, FaceStyle face, Color brow)
    {
        float from = -2.25f * part;
        float to = 2.3f * part;
        float share = Mathf.InverseLerp(from, to, across);

        if (share is < -0.08f or > 1.08f)
        {
            return;
        }

        float held = Math.Clamp(share, 0, 1);
        float middle = face.BrowLift + (face.BrowTilt * (across - from)) + (face.BrowArch * 4 * held * (1 - held) * (0.7f + (0.6f * held)));
        float thick = face.BrowThick * 0.56f * brows[share];
        Over(ref color, brow, 0.9f * Cover(thick - MathF.Abs(up - middle), pixel * 3.6f) * Mathf.SmoothStep(-0.05f, 0.12f, share) * Mathf.SmoothStep(1.06f, 0.9f, share));
    }

    // The nose is told by the light on its tip and the shade that runs around its underside, in which the nostrils are no more than two darker dabs.
    private void Nose(ref Color color, float x, float y, FaceMap map, Color deep, Color line, Color skin, bool isFemale)
    {
        float up = y - map.Nose;
        float strong = isFemale ? 0.8f : 1.1f;
        Over(ref color, skin.Lerp(Colors.White, 0.32f), 0.5f * Soft(x - (0.08f * part), up - (0.1f * part), 0.95f * part, 1.1f * part));
        Over(ref color, deep, 0.44f * strong * Soft(x, up + (1.1f * part), 1.7f * part, 0.75f * part));
        Over(ref color, deep, 0.75f * strong * Soft(x, up + part, 1.3f * part, 0.46f * part));

        foreach (int side in sides)
        {
            float aside = side * x;
            Over(ref color, deep, 0.26f * strong * Soft(aside - map.NoseWide, up - (0.3f * part), 1.1f * part, 2.1f * part));
            Over(ref color, deep, 0.42f * strong * Soft(aside - (1.22f * part), up + (0.55f * part), 0.5f * part, 0.8f * part));
            Over(ref color, deep.Lerp(line, 0.45f), 0.62f * Soft(aside - (0.58f * part), up + part - (0.25f * (aside - (0.58f * part))), 0.52f * part, 0.24f * part));
        }
    }

    // The line between the lips dips in the middle under the bow of the upper one, and is drawn strongest there and at the corners.
    private void Mouth(ref Color color, float x, float up, float pixel, FaceStyle face, Color deep, Color line, Color skin, bool isFemale)
    {
        float half = face.MouthWide * 0.5f;
        float reach = MathF.Abs(x) / half;
        float rest = face.Smile * ((reach * reach) - 0.35f);
        float lips = rest - (0.05f * part * MathF.Exp(-MathF.Pow(reach / 0.2f, 2))) + (0.035f * part * MathF.Exp(-MathF.Pow((reach - 0.42f) / 0.24f, 2)));
        Color upperLip = deep.Lerp(rose, isFemale ? 0.5f : 0.2f);
        Color lowerLip = skin.Lerp(rose, isFemale ? 0.45f : 0.2f);

        if (reach < 1)
        {
            float bow = (0.62f - (0.16f * MathF.Exp(-MathF.Pow(reach / 0.16f, 2)))) * part * face.Lips * MathF.Pow(1 - (reach * reach), 0.8f);
            float full = 0.92f * part * face.Lips * MathF.Pow(MathF.Max(1 - MathF.Pow(reach / 0.88f, 2.4f), 0), 0.7f);
            float floor = rest - (face.Open * (1 - (reach * reach)));
            Over(ref color, deep, 0.42f * Soft(x, up - floor + full + (0.3f * part), half * 0.66f, 0.7f * part));
            Over(ref color, upperLip, (isFemale ? 0.8f : 0.78f) * Cover(MathF.Min(lips + bow - up, up - lips), pixel * 4.5f));
            Over(ref color, lowerLip, (isFemale ? 0.7f : 0.45f) * Cover(MathF.Min(floor - up, up - floor + full), pixel * 5));
            Over(ref color, Colors.White, (isFemale ? 0.2f : 0.1f) * Soft(x, up - floor + (0.45f * part), half * 0.46f, 0.34f * part));

            if (face.Open > 0)
            {
                Over(ref color, inside, Cover(MathF.Min(lips - up, up - floor), pixel * 1.6f));
                Over(ref color, teeth, Cover(MathF.Min(MathF.Min(lips - up, up - lips + (0.26f * part)), up - floor), pixel * 1.6f) * Mathf.SmoothStep(0.85f, 0.7f, reach));
            }

            Over(ref color, line, (0.72f + (0.2f * MathF.Exp(-MathF.Pow(reach / 0.3f, 2)))) * Cover((part * Mathf.Lerp(0.12f, 0.06f, reach)) - MathF.Abs(up - lips), pixel * 3.4f));
        }

        Over(ref color, line, 0.45f * Soft(MathF.Abs(x) - (half * 0.95f), up - (face.Smile * 0.58f), 0.46f * part, 0.17f * part));
    }

    // How deep a place lies inside a stroke that narrows from one end to the other.
    private float Stroke(float x, float y, float fromX, float fromY, float toX, float toY, float fromHalf, float toHalf)
    {
        float wayX = toX - fromX;
        float wayY = toY - fromY;
        float share = Math.Clamp((((x - fromX) * wayX) + ((y - fromY) * wayY)) / ((wayX * wayX) + (wayY * wayY)), 0, 1);
        float missX = x - fromX - (wayX * share);
        float missY = y - fromY - (wayY * share);
        return Mathf.Lerp(fromHalf, toHalf, share) - MathF.Sqrt((missX * missX) + (missY * missY));
    }

    // How much of a pixel lies inside an edge that is a distance away, inward being positive.
    private float Cover(float distance, float pixel)
        => Math.Clamp((distance / pixel) + 0.5f, 0, 1);

    private float Soft(float x, float y, float wide, float tall)
    {
        float left = 1 - ((x * x) / (wide * wide)) - ((y * y) / (tall * tall));
        return left <= 0 ? 0 : left * left * (3 - (2 * left));
    }

    private float Oval(float x, float y, float wide, float tall)
        => MathF.Sqrt(((x / wide) * (x / wide)) + ((y / tall) * (y / tall)));

    private void Over(ref Color under, Color paint, float amount)
    {
        if (amount > 0)
        {
            float cover = MathF.Min(amount, 1);
            float alpha = cover + (under.A * (1 - cover));
            under = paint.Lerp(under, under.A * (1 - cover) / alpha) with { A = alpha };
        }
    }
}
