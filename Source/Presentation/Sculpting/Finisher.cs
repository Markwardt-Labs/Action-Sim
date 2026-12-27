namespace Markwardt.LingeringSky;

/// <summary>Paints what things are made of onto their sheets: timber, boards, masonry, shingles, riveted plates, cloth, and the dirt and moss of the years.</summary>
internal sealed class Finisher
{
    private readonly Grain grain = new();

    /// <summary>Paints the grain of wood, which runs along the sheet.</summary>
    /// <param name="sheet">The sheet.</param>
    /// <param name="strength">How deep it is.</param>
    /// <param name="seed">A number that tells one piece from another.</param>
    /// <returns>The sheet.</returns>
    public Sheet Timber(Sheet sheet, float strength = 0.3f, int seed = 0)
        => sheet.Light((across, along, _) =>
        {
            float way = along * sheet.Pace;
            return strength * ((0.75f * grain.At((across * 30) + (seed * 7.3f), (way * 1.5f) + (seed * 3.1f))) + (0.4f * grain.At((across * 78) + seed, way * 4)));
        });

    /// <summary>Paints boards that lie side by side.</summary>
    /// <param name="sheet">The sheet.</param>
    /// <param name="width">How wide a board is, in meters.</param>
    /// <param name="isAcross">Whether they run across the sheet rather than along it.</param>
    /// <param name="strength">How deep the gaps between them are.</param>
    /// <param name="gap">How wide the gaps are, in meters.</param>
    /// <param name="length">How long a board is, in meters.</param>
    /// <param name="seed">A number that tells one piece from another.</param>
    /// <returns>The sheet.</returns>
    public Sheet Boards(Sheet sheet, float width, bool isAcross = false, float strength = 0.8f, float gap = 0.01f, float length = 2.6f, int seed = 0)
        => sheet.Light((across, along, _) =>
        {
            float side = isAcross ? along * sheet.Pace : across;
            float way = isAcross ? across : along * sheet.Pace;
            float number = MathF.Floor(side / width);
            float within = side - (number * width);
            int board = (int)number + 500 + (seed * 37);
            float joint = Mathf.PosMod(way + (grain.Roll(board) * length), length);
            float piece = MathF.Floor((way + (grain.Roll(board) * length)) / length);
            float tone = (grain.Roll(board + ((int)piece * 71)) - 0.5f) * 0.42f;
            float streak = 0.2f * grain.At((side * 32) + board, way * 1.7f);
            float edge = MathF.Min(within, width - within);
            float butt = MathF.Min(joint, length - joint);
            return tone + streak + (strength * ((0.3f * Bell((within - width + (gap * 2.6f)) / (gap * 1.3f))) - Bell(edge / gap) - (0.8f * Bell(butt / gap)) - (0.5f * Bell(new Vector2(MathF.Abs(butt - (gap * 4)), edge - (width * 0.25f)).Length() / (gap * 0.9f)))));
        });

    /// <summary>Paints courses of rough stones, none quite like the next.</summary>
    /// <param name="sheet">The sheet, which runs upward.</param>
    /// <param name="height">How tall a course is, in meters.</param>
    /// <param name="count">How many stones lie side by side across the sheet.</param>
    /// <param name="tones">Other paints that some of the stones have.</param>
    /// <param name="strength">How deep the joints are.</param>
    /// <param name="joint">How wide the joints are, in meters.</param>
    /// <returns>The sheet.</returns>
    public Sheet Masonry(Sheet sheet, float height, int count, IReadOnlyList<Paint> tones, float strength = 0.8f, float joint = 0.022f)
    {
        for (int tone = 0; tone < tones.Count; tone++)
        {
            float low = tone * 0.22f;
            sheet.Cover(tones[tone], (_, along, turn) =>
            {
                (int stone, float inside, _) = Stone(along * sheet.Pace, turn, sheet.Girth(along), height, count);
                float roll = grain.Roll(stone + 91);
                return roll >= low && roll < low + 0.22f ? inside : -1;
            }, joint);
        }

        return sheet.Light((across, along, turn) =>
        {
            float up = along * sheet.Pace;
            (int stone, float inside, float above) = Stone(up, turn, sheet.Girth(along), height, count);
            float rough = (0.16f * grain.At(across * 7, up * 7)) + (0.1f * grain.At(across * 19, up * 19));
            return ((grain.Roll(stone) - 0.5f) * 0.36f) + rough + (strength * ((0.34f * Bell((inside - (joint * 1.9f)) / joint) * Math.Clamp(0.4f + above, 0, 1)) - Bell(MathF.Max(inside, 0) / (joint * 0.8f)) - (0.22f * Math.Clamp(-above, 0, 1))));
        });
    }

    /// <summary>Paints rows of shingles, each of which lies over the one below.</summary>
    /// <param name="sheet">The sheet.</param>
    /// <param name="height">How much of a row is seen, in meters.</param>
    /// <param name="count">How many shingles lie side by side across the sheet.</param>
    /// <param name="tones">Other paints that some of the shingles have.</param>
    /// <param name="strength">How deep the shade between them is.</param>
    /// <param name="isDown">Whether the sheet runs downward.</param>
    /// <returns>The sheet.</returns>
    public Sheet Shingles(Sheet sheet, float height, int count, IReadOnlyList<Paint> tones, float strength = 0.8f, bool isDown = false)
    {
        (int Number, float Above, float Aside, float Below) At(float along, float turn)
        {
            float up = (isDown ? sheet.Along.From + sheet.Along.To - along : along) * sheet.Pace;
            (int Number, float Above, float Aside, float Below) found = default;

            // The row whose lower edge is next above lies on top, unless its edge hangs a little higher here.
            for (int row = (int)MathF.Floor(up / height) + 1; ; row--)
            {
                float place = (turn * count) + ((row & 1) * 0.5f);
                float number = MathF.Floor(place);
                float share = place - number;
                int shingle = (row * 131) + (int)Mathf.PosMod(number, count) + 7000;
                float edge = (row * height) + (height * ((0.5f * MathF.Pow(MathF.Abs((share * 2) - 1), 2.6f)) + (0.22f * (grain.Roll(shingle) - 0.5f))));

                if (up >= edge)
                {
                    return (shingle, up - edge, MathF.Min(share, 1 - share) * sheet.Girth(along) / count, found.Below);
                }

                found.Below = edge - up;
            }
        }

        for (int tone = 0; tone < tones.Count; tone++)
        {
            float low = tone * 0.24f;
            sheet.Cover(tones[tone], (_, along, turn) => grain.Roll(At(along, turn).Number + 17) is { } roll && roll >= low && roll < low + 0.24f ? 1 : -1);
        }

        return sheet.Light((across, along, turn) =>
        {
            (int number, float above, float aside, float below) = At(along, turn);
            float tint = (grain.Roll(number) - 0.5f) * 0.4f;
            float wood = 0.14f * grain.At(across * 26, along * sheet.Pace * 5);
            return tint + wood + (strength * ((0.4f * Bell((above - (height * 0.1f)) / (height * 0.12f))) - (0.75f * MathF.Exp(-below / (height * 0.2f))) - (0.5f * Bell(aside / (height * 0.05f)) * Math.Clamp(1.4f - (above / height), 0, 1)) - (0.6f * Bell(above / (height * 0.035f)))));
        });
    }

    /// <summary>Paints a row of rivets across the sheet.</summary>
    /// <param name="sheet">The sheet.</param>
    /// <param name="along">Where along the sheet the row is.</param>
    /// <param name="pitch">How far they are apart, in meters.</param>
    /// <param name="radius">How large they are, in meters.</param>
    /// <returns>The sheet.</returns>
    public Sheet Rivets(Sheet sheet, float along, float pitch = 0.12f, float radius = 0.014f)
        => sheet.Light(
            (across, at, _) => Rivet(Mathf.PosMod(across, pitch) - (pitch * 0.5f), (at - along) * sheet.Pace, radius),
            0,
            null,
            (along - (radius * 3 / sheet.Pace), along + (radius * 3 / sheet.Pace)));

    /// <summary>Paints a row of rivets that runs along the sheet.</summary>
    /// <param name="sheet">The sheet.</param>
    /// <param name="turn">Where around the surface the row is.</param>
    /// <param name="from">Where along the sheet it starts.</param>
    /// <param name="to">Where it ends.</param>
    /// <param name="pitch">How far they are apart, in meters.</param>
    /// <param name="radius">How large they are, in meters.</param>
    /// <returns>The sheet.</returns>
    public Sheet Studs(Sheet sheet, float turn, float from, float to, float pitch = 0.12f, float radius = 0.014f)
        => sheet.Light((across, at, _) => Rivet(across, Mathf.PosMod(at * sheet.Pace, pitch) - (pitch * 0.5f), radius), turn, (radius * -3, radius * 3), (from, to));

    /// <summary>Paints a seam between two plates across the sheet: a groove with a lit edge.</summary>
    /// <param name="sheet">The sheet.</param>
    /// <param name="along">Where along the sheet it is.</param>
    /// <param name="width">How wide it is, in meters.</param>
    /// <param name="strength">How deep it is.</param>
    /// <returns>The sheet.</returns>
    public Sheet Groove(Sheet sheet, float along, float width = 0.01f, float strength = 0.7f)
        => sheet.Light((_, at, _) => Cut((at - along) * sheet.Pace / width, strength), 0, null, (along - (width * 5 / sheet.Pace), along + (width * 5 / sheet.Pace)));

    /// <summary>Paints a seam between two plates that runs along the sheet.</summary>
    /// <param name="sheet">The sheet.</param>
    /// <param name="turn">Where around the surface it is.</param>
    /// <param name="width">How wide it is, in meters.</param>
    /// <param name="strength">How deep it is.</param>
    /// <returns>The sheet.</returns>
    public Sheet Split(Sheet sheet, float turn, float width = 0.01f, float strength = 0.7f)
        => sheet.Light((across, _, _) => Cut(across / width, strength), turn, (width * -5, width * 5));

    /// <summary>Lets the years show: broad stains, streaks that ran down and dirt that gathered at one end of the sheet.</summary>
    /// <param name="sheet">The sheet.</param>
    /// <param name="strength">How much there is of it.</param>
    /// <param name="foot">How dark the start of the sheet is.</param>
    /// <param name="reach">How far up the sheet the dirt goes, as a share of it.</param>
    /// <param name="seed">A number that tells one piece from another.</param>
    /// <returns>The sheet.</returns>
    public Sheet Weather(Sheet sheet, float strength = 0.2f, float foot = 0, float reach = 0.3f, int seed = 0)
        => sheet.Light((across, along, _) =>
        {
            float up = along * sheet.Pace;
            float broad = (0.7f * grain.At((across * 0.9f) + (seed * 5.7f), (up * 0.9f) + seed)) + (0.4f * grain.At((across * 2.7f) + seed, (up * 2.7f) + (seed * 2.3f)));
            return (strength * broad) - (foot * MathF.Pow(Math.Clamp(1 - (sheet.Share(along) / reach), 0, 1), 1.4f));
        });

    /// <summary>Lets something grow or spread in patches over the sheet, such as moss, rust or paint that has come off.</summary>
    /// <param name="sheet">The sheet.</param>
    /// <param name="paint">Its paint.</param>
    /// <param name="amount">How much of the sheet it covers, from zero to one, given how far along the sheet a place is and where around.</param>
    /// <param name="size">How large the patches are, in meters.</param>
    /// <param name="seed">A number that tells one piece from another.</param>
    /// <param name="soft">How soft their edges are, in meters.</param>
    /// <returns>The sheet.</returns>
    public Sheet Patches(Sheet sheet, Paint paint, Func<float, float, float> amount, float size = 0.5f, int seed = 0, float soft = 0.02f)
        => sheet.Cover(
            paint,
            (across, along, turn) =>
            {
                float up = along * sheet.Pace;
                float spread = (0.62f * grain.At((across / size) + (seed * 11.3f), (up / size) + (seed * 3.7f))) + (0.3f * grain.At((across / size * 2.9f) + seed, (up / size * 2.9f) + seed)) + (0.16f * grain.At(across / size * 8, up / size * 8));
                return (spread - 0.9f + (amount(sheet.Share(along), turn) * 1.8f)) * size * 0.4f;
            },
            soft);

    /// <summary>Paints the weave and the slack of cloth.</summary>
    /// <param name="sheet">The sheet.</param>
    /// <param name="strength">How strong it is.</param>
    /// <param name="seed">A number that tells one piece from another.</param>
    /// <returns>The sheet.</returns>
    public Sheet Cloth(Sheet sheet, float strength = 0.25f, int seed = 0)
        => sheet.Light((across, along, _) =>
        {
            float up = along * sheet.Pace;
            return strength * ((0.6f * grain.At((across * 3.1f) + seed, (up * 2.2f) + (seed * 2.9f))) + (0.45f * grain.At((across * 9) + (up * 5) + seed, (up * 7) - (across * 3))) + (0.2f * grain.At(across * 55, up * 55)));
        });

    /// <summary>Darkens the edges of a flat piece a little and lets light catch right beside them, as on anything with a rim.</summary>
    /// <param name="sheet">The sheet of a flat piece.</param>
    /// <param name="width">How far in it reaches, in meters.</param>
    /// <param name="strength">How strong it is.</param>
    /// <returns>The sheet.</returns>
    public Sheet Rimmed(Sheet sheet, float width = 0.03f, float strength = 0.6f)
        => sheet.Light((_, along, turn) =>
        {
            float inside = sheet.Inside(turn, along, Edges.All);
            return strength * ((0.4f * Bell((inside - width) / (width * 0.4f))) - Bell(inside / (width * 0.5f)));
        });

    /// <summary>Rolls a die that always falls the same way for the same throw.</summary>
    /// <param name="number">The number of the throw.</param>
    /// <returns>What it shows, from zero to one.</returns>
    public float Roll(int number)
        => grain.Roll(number);

    /// <summary>Gets a number that changes gently from place to place.</summary>
    /// <param name="x">Where across.</param>
    /// <param name="y">Where along.</param>
    /// <returns>The number, from minus one to one.</returns>
    public float Drift(float x, float y)
        => grain.At(x, y);

    // Which stone a place is on, how far inside of its edges and how far above its middle, as a share of half its height.
    private (int Number, float Inside, float Above) Stone(float up, float turn, float girth, float height, int count)
    {
        float course = MathF.Floor(up / height);
        float bottom = (course * height) + Uneven((int)course, height);
        float top = ((course + 1) * height) + Uneven((int)course + 1, height);

        if (up < bottom)
        {
            (top, course) = (bottom, course - 1);
            bottom = (course * height) + Uneven((int)course, height);
        }
        else if (up > top)
        {
            (bottom, course) = (top, course + 1);
            top = ((course + 1) * height) + Uneven((int)course + 1, height);
        }

        float place = (turn * count) + (grain.Roll(((int)course * 17) + 3000) * count);
        float left = MathF.Floor(place);
        float from = left + Shift((int)left, (int)course, count);
        float to = left + 1 + Shift((int)left + 1, (int)course, count);

        if (place < from)
        {
            (to, left) = (from, left - 1);
            from = left + Shift((int)left, (int)course, count);
        }
        else if (place > to)
        {
            (from, left) = (to, left + 1);
            to = left + 1 + Shift((int)left + 1, (int)course, count);
        }

        float wide = girth / count;
        float x = MathF.Min(place - from, to - place) * wide;
        float y = MathF.Min(up - bottom, top - up);

        // Where two edges meet, the stone is worn round.
        float round = height * 0.22f;
        float inside = x < round && y < round ? round - new Vector2(round - x, round - y).Length() : MathF.Min(x, y);
        return (((int)course * 211) + (int)Mathf.PosMod(left, count) + 40000, inside, ((up - bottom) / (top - bottom) * 2) - 1);
    }

    private float Uneven(int course, float height)
        => (grain.Roll(course + 1200) - 0.5f) * height * 0.34f;

    private float Shift(int stone, int course, int count)
        => (grain.Roll((course * 57) + (int)Mathf.PosMod(stone, count) + 9000) - 0.5f) * 0.56f;

    private float Rivet(float x, float y, float radius)
    {
        float away = new Vector2(x, y).Length() / radius;
        return away > 2.6f ? 0 : (0.75f * Bell(new Vector2((x / radius) - 0.2f, (y / radius) - 0.35f).Length() / 0.5f)) - (0.7f * Bell((away - 1.25f) / 0.35f));
    }

    private float Cut(float place, float strength)
        => strength * ((0.4f * Bell(place - 2.1f)) - Bell(place));

    private float Bell(float distance)
        => MathF.Exp(-distance * distance);
}
