namespace Markwardt.LingeringSky;

/// <summary>Builds the train: an engine that is plump and dignified, and its cars. Each stands on the rails with the lower edge of its wheels at the origin and its front along Z.</summary>
internal sealed class Trainwright
{
    private readonly Finisher finish = new();

    // What is painted with this takes on the color the train is given. It is in the middle of light and dark, by which the shader tells how light or dark the new color is.
    private readonly Paint body = new(new Color(0.56f, 0.59f, 0.5f), 0.4f, 0, 0.5f, 1);
    private readonly Paint cream = new(new Color(0.94f, 0.87f, 0.7f), 0.25f);
    private readonly Paint brass = new(new Color(0.88f, 0.66f, 0.3f), 0.5f);
    private readonly Paint copper = new(new Color(0.76f, 0.46f, 0.3f), 0.45f);
    private readonly Paint iron = new(new Color(0.29f, 0.29f, 0.36f), 0.3f);
    private readonly Paint soot = new(new Color(0.2f, 0.19f, 0.25f), 0.15f);
    private readonly Paint roof = new(new Color(0.42f, 0.4f, 0.47f), 0.15f);
    private readonly Paint timber = new(new Color(0.56f, 0.39f, 0.27f), 0.15f);
    private readonly Paint dark = new(new Color(0.34f, 0.25f, 0.23f));
    private readonly Paint wine = new(new Color(0.62f, 0.25f, 0.27f));
    private readonly Paint rust = new(new Color(0.64f, 0.44f, 0.31f), 0, 0, 0.5f, 1);
    private readonly Paint pane = new(new Color(1, 0.8f, 0.45f), 0.3f, 0.75f);
    private readonly Paint lamp = new(new Color(1, 0.86f, 0.55f), 0, 1);
    private readonly Paint ember = new(new Color(1, 0.72f, 0.34f), 0, 1);

    /// <summary>How large the small wheels are, and how high above the rails they turn.</summary>
    public float WheelRadius { get; } = 0.52f;

    /// <summary>How large the great wheels are that drive the engine, and how high above the rails they turn.</summary>
    public float DriverRadius { get; } = 0.74f;

    /// <summary>How far to the side the small wheels are.</summary>
    public float WheelsOut { get; } = 0.98f;

    /// <summary>How far to the side the great wheels are.</summary>
    public float DriversOut { get; } = 1.1f;

    /// <summary>How far from the middle of a great wheel the rods hold on to it.</summary>
    public float Crank { get; } = 0.3f;

    /// <summary>Where along the engine its small wheels are.</summary>
    public IReadOnlyList<float> EngineWheels { get; } = [-3.6f, -2.5f, 2.8f, 3.85f];

    /// <summary>Where along the engine its great wheels are, the hindmost first.</summary>
    public IReadOnlyList<float> Drivers { get; } = [-0.6f, 1.12f];

    /// <summary>Where along the engine the middle of the way of the piston rod is.</summary>
    public float Piston { get; } = 2.3f;

    /// <summary>Where along a car its wheels are.</summary>
    public IReadOnlyList<float> CarWheels { get; } = [-3.5f, -2.3f, 2.3f, 3.5f];

    /// <summary>Where light comes out of the engine: its great lamp, its grille and its chimney.</summary>
    public IReadOnlyList<Vector3> EngineLights { get; } = [new(0, 2.62f, 4.72f), new(0, 1.86f, 4.75f), new(0, 4.04f, 3.16f)];

    /// <summary>Where the boards with the name hang on the engine, on its left side; those on its right side are across from them.</summary>
    public Vector3 EngineBoard { get; } = new(1.07f, 2.05f, 0.75f);

    /// <summary>Where the boards with the name hang on a car, on its left side.</summary>
    public Vector3 CarBoard { get; } = new(1.455f, 1.6f, 0);

    /// <summary>Where the cracked core lies under the floor of the cab.</summary>
    public Vector3 Core { get; } = new(0, 1.1f, -3);

    /// <summary>The colors the train can be painted in, as places in the list of them. The first is the paint it was found in.</summary>
    public IReadOnlyList<Color> Colors { get; } = [Godot.Colors.Transparent, new(0.5f, 0.65f, 0.42f), new(0.35f, 0.54f, 0.68f), new(0.74f, 0.36f, 0.29f), new(0.92f, 0.71f, 0.34f), new(0.62f, 0.66f, 0.72f), new(0.53f, 0.35f, 0.52f)];

    /// <summary>Builds the engine without its wheels.</summary>
    /// <param name="sculpt">What it is made of: part zero is the engine, part one the lid over its core.</param>
    public void Engine(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt) { Slight = 0.052f };
        Bind bind = Bind.To(0);
        Frame(carpenter, bind, 4.6f, 1.35f, true);
        Splashers(carpenter, bind);
        Catcher(carpenter, bind);
        Boiler(carpenter, bind);
        Face(carpenter, bind);
        Fittings(carpenter, bind);
        Cab(carpenter, bind);
        Hatch(carpenter, bind, Bind.To(1));
    }

    /// <summary>Builds the car for passengers without its wheels.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Coach(Sculpt sculpt)
        => Car(new Carpenter(sculpt) { Slight = 0.052f }, true);

    /// <summary>Builds the car whose one half is for goods, without its wheels.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Van(Sculpt sculpt)
        => Car(new Carpenter(sculpt) { Slight = 0.052f }, false);

    /// <summary>Builds a small wheel that turns around the X axis and looks along it.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Wheel(Sculpt sculpt)
        => Wheel(new Carpenter(sculpt) { Slight = 0.052f }, WheelRadius, 8);

    /// <summary>Builds a great wheel that turns around the X axis and looks along it, with the pin for the rods straight above its middle.</summary>
    /// <param name="sculpt">What it is made of.</param>
    public void Driver(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt) { Slight = 0.052f };
        Bind bind = Bind.To(0);
        Wheel(carpenter, DriverRadius, 12);

        // The weight that balances the rods.
        Section weight = new(new(DriverRadius - 0.28f, -0.03f), new(DriverRadius - 0.09f, -0.03f), new(DriverRadius - 0.09f, 0.055f), new(DriverRadius - 0.28f, 0.055f));
        Limb crescent = new(
            (along, turn, ease) =>
            {
                Vector2 at = weight.At(turn, ease);
                float angle = MathF.PI + ((along - 0.5f) * 1.5f);
                return new Vector3(at.Y, MathF.Cos(angle) * at.X, MathF.Sin(angle) * at.X);
            },
            (_, _) => bind);
        sculpt.Wrap(new Shell(crescent, 0, 1, 8, 4, body) { Columns = weight.Column, IsClosedAtStart = true, IsClosedAtEnd = true });
        carpenter.Stick(brass, bind, new Vector3(0, Crank, 0), new Vector3(0.16f, Crank, 0), 0.05f, null, 10);
    }

    /// <summary>Builds the rods of one side.</summary>
    /// <param name="sculpt">What they are made of: part zero joins the great wheels and starts at the hindmost pin, part one runs from the foremost pin to the piston and points along Z.</param>
    public void Rods(Sculpt sculpt)
    {
        Carpenter carpenter = new(sculpt) { Slight = 0.052f };

        foreach ((int part, float length, float girth) in new[] { (0, Drivers[1] - Drivers[0], 0.055f), (1, Piston - Drivers[1], 0.045f) })
        {
            Bind bind = Bind.To(part);
            carpenter.Beam(iron.Lit(0.45f), bind, new Vector3(0, 0, -0.02f), new Vector3(0, 0, length + 0.02f), 0.02f, girth, null, 0.01f).Light((_, along, _) => 0.4f * MathF.Sin(along * 9));

            foreach (float end in new[] { 0, length })
            {
                carpenter.Lathed(brass, bind, new Vector3(-0.03f, 0, end), new Vector3(0.035f, 0, end), new Profile((0, 0.09f), (0.7f, 0.09f), (1, 0.07f)), Vector3.Up, 1, 12);
            }
        }
    }

    private void Wheel(Carpenter carpenter, float radius, int spokes)
    {
        Sculpt sculpt = carpenter.Sculpt;
        Bind bind = Bind.To(0);
        Basis turn = new(Vector3.Back, MathF.PI * -0.5f);
        Section tire = new(new(radius - 0.1f, -0.06f), new(radius, -0.06f), new(radius, 0.035f), new(radius - 0.02f, 0.06f), new(radius - 0.1f, 0.06f));
        Limb ring = new(
            (along, side, ease) =>
            {
                Vector2 at = tire.At(side, ease);
                return new Vector3(at.Y, MathF.Cos(along * MathF.Tau) * at.X, MathF.Sin(along * MathF.Tau) * at.X);
            },
            (_, _) => bind);
        sculpt.Wrap(new Shell(ring, 0, 1, spokes * 2, tire.Count, iron) { Columns = tire.Column }).Light((_, along, _) => 0.18f * MathF.Sin(along * 37)).Cover(cream.Toned(0.96f), (_, _, turn) => (0.05f - MathF.Abs(turn - 0.115f)) * tire.Length, 0.004f);
        carpenter.Lathed(brass, bind, new Vector3(-0.05f, 0, 0), new Vector3(0.12f, 0, 0), new Profile((0, 0.09f), (0.5f, 0.1f), (0.8f, 0.075f), (1, 0.02f)), Vector3.Up, 1, 8);
        Sheet? spoke = null;

        for (int index = 0; index < spokes; index++)
        {
            Basis way = new(Vector3.Right, MathF.Tau * index / spokes);
            spoke = carpenter.Beam(body, bind, way * new Vector3(0, 0.07f, 0), way * new Vector3(0, radius - 0.09f, 0), 0.035f, 0.022f, Vector3.Right, 0.012f, spoke, 0.25f);
        }

        spoke!.Light((_, along, _) => -0.4f * (Bell(along / 0.2f) + Bell((along - 1) / 0.2f)));
        carpenter.Block(iron, bind, turn * new Vector3(0, 0, 0), new Vector3(0.03f, 0.05f, 0.05f), 0.01f);
    }

    /// <summary>Builds a board for the name of the train with a small picture beside where the letters go. It faces along Z and has its middle at the origin.</summary>
    /// <param name="sculpt">What it is made of.</param>
    /// <param name="name">The name, as a place in the list of them, or zero for a board nobody has written on yet.</param>
    public void Board(Sculpt sculpt, int name)
    {
        Carpenter carpenter = new(sculpt) { Slight = 0.052f };
        Bind bind = Bind.To(0);
        float half = 1.02f;
        float tall = 0.36f;
        Paint ground = name switch { 0 => cream.Toned(0.86f), 2 => new Paint(new Color(0.3f, 0.44f, 0.42f)), 3 => new Paint(new Color(0.26f, 0.27f, 0.42f)), 4 => new Paint(new Color(0.38f, 0.44f, 0.52f)), 5 => new Paint(new Color(0.42f, 0.28f, 0.42f)), 6 => new Paint(new Color(0.55f, 0.33f, 0.24f)), _ => new Paint(new Color(0.24f, 0.38f, 0.5f)) };
        Transform3D place = new(Basis.Identity, new Vector3(0, tall * -0.5f, 0));
        float Wide(float along)
            => half - (0.09f * MathF.Pow(MathF.Abs((along * 2) - 1), 2.2f));
        Sheet board = carpenter.Panel(ground, bind, place, tall, Wide, 0.035f, 6, 4, (across, _) => 0.02f - (0.02f * across * across));
        board.Trim(brass, 0.024f, Edges.All, 0.9f);
        board.Light((across, along, _) => (0.12f * finish.Drift(across * 6, along * 3)) + (0.18f * Bell((along - 0.75f) / 0.2f)));

        if (name == 0)
        {
            // Somebody ruled two lines in pencil and got no further.
            Paint pencil = new(new Color(0.5f, 0.45f, 0.42f));
            board.Line(pencil, 0, 0.006f, [new(-0.75f, 0.27f), new(0.7f, 0.29f)], false).Line(pencil, 0, 0.006f, [new(-0.72f, 0.71f), new(0.76f, 0.73f)], false).Line(pencil, 0, 0.008f, [new(-0.68f, 0.3f), new(-0.66f, 0.68f), new(-0.6f, 0.5f)], true, 0.5f);
            finish.Weather(board, 0.3f, 0.2f, 0.5f);
            return;
        }

        // The picture sits in a round field at one end.
        float middle = -0.8f;
        float Away(float across, float along)
            => new Vector2(across - middle, (along - 0.5f) * tall).Length();
        Vector2 In(float x, float y)
            => new(middle + (x * 0.135f), 0.5f + (y * 0.135f / tall));
        Paint field = name switch { 1 => new Paint(new Color(0.96f, 0.72f, 0.48f)), 2 => new Paint(new Color(0.62f, 0.72f, 0.5f)), 3 => new Paint(new Color(0.2f, 0.2f, 0.36f)), 4 => new Paint(new Color(0.8f, 0.82f, 0.78f)), 5 => new Paint(new Color(0.9f, 0.8f, 0.62f)), _ => new Paint(new Color(0.93f, 0.8f, 0.55f)) };
        Paint gold = new(new Color(1, 0.84f, 0.45f), 0.2f, 0.25f);
        board.Cover(field, (across, along, _) => 0.135f - Away(across, along));

        switch (name)
        {
            case 1:
                board.Cover(gold, (across, along, _) => MathF.Min(0.055f - new Vector2(across - middle, ((along - 0.5f) * tall) + 0.02f).Length(), ((along - 0.5f) * tall) + 0.02f));

                for (int ray = 0; ray < 7; ray++)
                {
                    float angle = MathF.PI * (ray + 0.5f) / 7;
                    board.Line(gold, 0, 0.011f, [In(MathF.Cos(angle) * 0.52f, -0.15f + (MathF.Sin(angle) * 0.52f)), In(MathF.Cos(angle) * 0.86f, -0.15f + (MathF.Sin(angle) * 0.82f))], false);
                }

                board.Cover(ground, (across, along, _) => MathF.Min(0.135f - Away(across, along), (-0.02f + (0.006f * MathF.Sin(across * 90))) - ((along - 0.5f) * tall)));
                break;

            case 2:
                board.Line(cream, 0, 0.022f, [In(-0.75f, -0.55f), In(0.35f, -0.6f), In(0.55f, -0.25f), In(-0.35f, -0.05f), In(-0.4f, 0.3f), In(0.2f, 0.4f), In(0.25f, 0.75f)], true, 0.6f);
                board.Area(new Paint(new Color(0.3f, 0.46f, 0.36f)), 0, [In(-0.8f, 0.05f), In(-0.62f, 0.6f), In(-0.44f, 0.05f)], false).Area(new Paint(new Color(0.3f, 0.46f, 0.36f)), 0, [In(0.42f, 0), In(0.62f, 0.55f), In(0.82f, 0)], false);
                break;

            case 3:
                board.Dab(1, 0, In(0, 0.15f), new Vector2(0.13f, 0.13f / tall)).Line(soot, 0, 0.012f, [In(0, -0.95f), In(0, -0.1f)], false).Area(gold with { Glow = 0.6f }, 0, [In(-0.2f, -0.12f), In(-0.27f, 0.35f), In(0.27f, 0.35f), In(0.2f, -0.12f)], false).Area(brass, 0, [In(-0.36f, 0.33f), In(0, 0.68f), In(0.36f, 0.33f)], false);
                break;

            case 4:
                Paint heron = new(new Color(0.42f, 0.48f, 0.58f));
                board.Area(heron, 0, [In(-0.5f, -0.05f), In(-0.1f, 0.24f), In(0.28f, 0.06f), In(0.1f, -0.22f)], true).Line(heron, 0, 0.018f, [In(0.18f, 0.04f), In(0.4f, 0.24f), In(0.14f, 0.5f), In(0.3f, 0.72f)], true).Line(gold, 0, 0.012f, [In(0.32f, 0.7f), In(0.78f, 0.6f)], false, 0.7f).Line(soot, 0, 0.007f, [In(-0.02f, -0.15f), In(0.02f, -0.9f)], false).Line(soot, 0, 0.007f, [In(0.1f, -0.15f), In(0.24f, -0.5f), In(0.06f, -0.62f)], false);
                break;

            case 5:
                board.Line(new Paint(new Color(0.5f, 0.3f, 0.42f)), 0, 0.016f, [.. Enumerable.Range(0, 27).Select(step => In(MathF.Sin(step * 0.62f) * (0.06f + (step * 0.029f)), MathF.Cos(step * 0.62f) * (0.06f + (step * 0.029f))))], true, 0.4f);
                break;

            default:
                board.Area(new Paint(new Color(0.76f, 0.48f, 0.25f)), 0, [In(-0.72f, -0.4f), In(-0.74f, 0.05f), In(-0.3f, 0.3f), In(0.3f, 0.3f), In(0.74f, 0.05f), In(0.72f, -0.4f)], true);

                foreach (float x in new[] { -0.32f, 0, 0.32f })
                {
                    board.Line(cream, 0, 0.013f, [In(x - 0.09f, -0.12f), In(x + 0.09f, 0.2f)], false);
                    board.Line(cream, 0, 0.008f, [In(x, 0.42f), In(x + 0.09f, 0.56f), In(x - 0.03f, 0.68f), In(x + 0.05f, 0.84f)], true, 0.5f);
                }

                break;
        }

        board.Light((across, along, _) => 0.9f * Bell((Away(across, along) - 0.142f) / 0.008f) * MathF.Sign(along - 0.45f) * 0.6f);
        board.Cover(brass, (across, along, _) => 0.007f - MathF.Abs(Away(across, along) - 0.142f));
    }

    private void Frame(Carpenter carpenter, Bind bind, float half, float wide, bool isEngine)
    {
        // The floor everything stands on, with a scalloped skirt that hides half of the wheels.
        Sheet floor = carpenter.Block(timber, bind, new Vector3(0, 1.0f, 0), new Vector3(wide, 0.1f, half), 0.03f);
        finish.Boards(floor, 0.24f, true, 0.7f, 0.012f, 9);

        foreach (int side in new[] { -1, 1 })
        {
            int scallops = 7;
            Transform3D place = new(new Basis(Vector3.Up, side * MathF.PI * 0.5f), new Vector3(side * (wide - 0.01f), 0.92f, 0));
            Limb skirt = new(
                (along, turn, ease) =>
                {
                    float across = turn * 2 * half;
                    float drop = 0.2f + (0.17f * MathF.Pow(MathF.Abs(MathF.Sin((turn + 0.5f) * scallops * MathF.PI)), 0.55f));

                    // It sweeps up over the great wheels.
                    foreach (float driver in isEngine ? Drivers : [])
                    {
                        drop = MathF.Min(drop, 0.05f + (0.5f * Mathf.SmoothStep(0.62f, 1.05f, MathF.Abs((-side * across) - driver))));
                    }

                    return place * new Vector3(across, -along * drop, 0.03f + (0.03f * along * along) + ease);
                },
                (_, _) => bind);
            Sheet cloth = carpenter.Sculpt.Wrap(new Shell(skirt, 0, 1, 1, scallops * 6, body) { Span = _ => (-0.5f, 0.5f), Thickness = 0.03f, Lining = soot });
            float pitch = half * 2 / scallops;
            cloth.Trim(brass, 0.028f, Edges.End, 0.7f).Shadow(0, 0.7f, 0.5f);
            finish.Weather(cloth, 0.2f, 0, 1, side + 3);
            finish.Rivets(cloth, 0.2f, pitch / 12, 0.013f);
            finish.Timber(carpenter.Beam(brass, bind, new Vector3(side * (wide + 0.02f), 1.02f, -half), new Vector3(side * (wide + 0.02f), 1.02f, half), 0.03f, 0.04f, null, 0.012f), 0.15f).Polish(0.2f);

            // A dark beam behind the wheels, so that nobody sees through between them.
            carpenter.Beam(soot, bind, new Vector3(side * 0.62f, 0.68f, -half + 0.12f), new Vector3(side * 0.62f, 0.68f, half - 0.12f), 0.06f, 0.24f, null, 0.03f);
        }

        foreach (int end in new[] { -1, 1 })
        {
            finish.Timber(carpenter.Block(end > 0 ? wine : dark, bind, new Vector3(0, 0.88f, end * (half + 0.03f)), new Vector3(wide - 0.02f, 0.17f, 0.07f), 0.03f), 0.3f, end);

            foreach (int side in new[] { -1, 1 })
            {
                Vector3 root = new(side * 0.86f, 0.88f, end * (half + 0.08f));
                carpenter.Lathed(iron, bind, root, root + new Vector3(0, 0, end * 0.2f), new Profile((0, 0.1f), (0.3f, 0.07f), (0.62f, 0.065f), (0.7f, 0.17f), (0.86f, 0.18f), (1, 0.12f)), Vector3.Up, 1, 10).Polish(0.25f, 0.6f);
            }
        }
    }

    // The boxes in which the great wheels reach up through the floor.
    private void Splashers(Carpenter carpenter, Bind bind)
    {
        float radius = DriverRadius + 0.09f;
        float level = 1.08f;
        float reach = MathF.Acos((level - DriverRadius) / radius);

        foreach (int side in new[] { -1, 1 })
        {
            foreach (float z in Drivers)
            {
                Limb arch = new(
                    (along, turn, ease) =>
                    {
                        float angle = turn * 2 * reach;
                        return new Vector3(side * Mathf.Lerp(0.8f, 1.36f, along), DriverRadius + (MathF.Cos(angle) * (radius + ease)), z + (MathF.Sin(angle) * (radius + ease)));
                    },
                    (_, _) => bind);
                carpenter.Sculpt.Wrap(new Shell(arch, 0, 1, 1, 14, body) { Span = _ => (-0.5f, 0.5f) }).Trim(brass, 0.03f, Edges.End).Light((_, _, turn) => 0.3f * MathF.Cos(turn * 7));
                float tall = DriverRadius + radius - level;
                Sheet face = carpenter.Panel(body, bind, new Transform3D(new Basis(Vector3.Up, side * MathF.PI * 0.5f), new Vector3(side * 1.335f, level, z)), tall, along => MathF.Sqrt(MathF.Max((radius * radius) - MathF.Pow(level - DriverRadius + (along * tall), 2), 0.0002f)), 0, 8, 2, null, share => MathF.Sin(share * MathF.PI * 0.5f));
                face.Trim(brass, 0.035f, Edges.Sides, 0.9f);

                // Rays of light, painted by hand.
                foreach (float lean in new[] { -0.9f, 0, 0.9f })
                {
                    face.Line(cream, 0, 0.022f, [new(MathF.Sin(lean) * 0.12f, 0.1f + (MathF.Cos(lean) * 0.2f)), new(MathF.Sin(lean) * 0.33f, 0.1f + (MathF.Cos(lean) * 0.56f))], false, 0.7f);
                }

                face.Cover(brass, (across, along, _) => 0.085f - new Vector2(across, along * tall).Length());
            }

            // The cylinder that drives the rods.
            carpenter.Lathed(body, bind, new Vector3(side * 1.18f, DriverRadius, Piston + 0.12f), new Vector3(side * 1.18f, DriverRadius, Piston + 0.72f), new Profile((0, 0.12f), (0.04f, 0.17f), (0.96f, 0.17f), (1, 0.12f)), Vector3.Up, 1, 12).Band(brass, 0.08f, 0.18f).Band(brass, 0.82f, 0.92f).Light((_, _, turn) => 0.4f * MathF.Cos(turn * MathF.Tau));
            carpenter.Stick(iron.Lit(0.4f), bind, new Vector3(side * 1.27f, DriverRadius, Piston - 0.4f), new Vector3(side * 1.27f, DriverRadius, Piston + 0.2f), 0.022f, null, 6);
        }
    }

    // What sweeps the rails in front, like a mustache.
    private void Catcher(Carpenter carpenter, Bind bind)
    {
        Vector3 At(float across, float down)
            => new(across * (1.04f - (0.1f * down)), 0.76f - (0.6f * down), 4.64f + (((0.1f + (0.5f * (1 - (across * across)))) * MathF.Pow(down, 0.8f)) + (0.05f * MathF.Sin(down * MathF.PI))));
        Sheet? slat = null;

        for (int index = -5; index <= 5; index++)
        {
            float across = index / 5f;
            slat = carpenter.Sculpt.Horn(wine, bind, [.. Enumerable.Range(0, 5).Select(step => At(across, step / 4f))], new Profile((0, 0.045f), (0.6f, 0.05f), (1, 0.04f)), Vector3.Back, 0.7f, 3, 5, slat);
        }

        slat!.Light((_, along, _) => -0.5f * along);

        foreach (float down in new[] { 0.06f, 1 })
        {
            carpenter.Sculpt.Horn(brass, bind, [.. Enumerable.Range(0, 9).Select(step => At((step / 4f) - 1, down))], new Profile((0, 0.045f), (1, 0.045f)), Vector3.Up, 1, 10, 5).Light((_, along, turn) => (0.4f * MathF.Cos(turn * MathF.Tau)) + (0.3f * Bell((along - 0.4f) / 0.08f)));
        }
    }

    // How plump the boiler is along its length, from the wall of the cab to the rim of its face.
    private float Plump(float z)
        => new Profile((-1.78f, 0.98f), (-1.4f, 1.03f), (0.4f, 1.08f), (2.4f, 1.05f), (3.7f, 0.98f), (4.2f, 0.94f), (4.36f, 0.88f), (4.42f, 0.8f))[z];

    private Vector3 OnBoiler(float z, float turn, float ease = 0)
    {
        Vector2 at = loaf.At(turn, 0) * Plump(z);
        Vector2 away = at.Normalized() * ease;
        return new Vector3(at.X + away.X, 1.98f + at.Y + away.Y, z);
    }

    private readonly Section loaf = Section.Loaf(0.93f, 0.93f, 2.35f, 32);

    private void Boiler(Carpenter carpenter, Bind bind)
    {
        Limb barrel = new((z, turn, ease) => OnBoiler(z, turn, ease), (_, _) => bind);
        float[] rows = [-1.78f, -1.4f, -0.6f, 0.4f, 1.4f, 2.4f, 3.2f, 3.8f, 4.15f, 4.3f, 4.37f, 4.42f];
        Sheet sheet = carpenter.Sculpt.Wrap(new Shell(barrel, -1.78f, 4.42f, rows.Length - 1, loaf.Count, body) { Rows = share => (rows[(int)MathF.Round(share * (rows.Length - 1))] + 1.78f) / 6.2f, IsClosedAtEnd = true });
        finish.Weather(sheet, 0.2f, 0, 1, 4);

        foreach (float seam in new[] { -0.72f, 0.52f, 1.86f, 3.1f })
        {
            finish.Groove(sheet, seam, 0.008f, 0.6f);
            finish.Rivets(finish.Rivets(sheet, seam - 0.055f, 0.115f, 0.015f), seam + 0.055f, 0.115f, 0.015f);
        }

        // Light from the sky on its shoulders and the shade of the ground below, as on anything round and polished.
        sheet.Light((_, _, turn) => (0.34f * Bell((MathF.Abs(turn) - 0.115f) / 0.035f)) + (0.12f * Bell((MathF.Abs(turn) - 0.2f) / 0.05f)) - (0.4f * Mathf.SmoothStep(0.27f, 0.42f, MathF.Abs(turn))));
        finish.Patches(sheet, rust, (_, turn) => MathF.Abs(turn) > 0.3f ? 0.36f : 0.2f, 0.3f, 8, 0.01f);

        // A pale line runs along each side and turns back at its ends.
        foreach (int side in new[] { -1, 1 })
        {
            foreach ((float inset, float width) in new[] { (0f, 0.028f), (0.07f, 0.012f) })
            {
                float reach = 0.36f - inset;
                sheet.Line(cream, side * 0.235f, width, [new(-reach, -0.55f + inset), new(-reach, 1.95f - inset), new(-reach + 0.1f, 2.05f - inset), new(reach - 0.1f, 2.05f - inset), new(reach, 1.95f - inset), new(reach, -0.55f + inset), new(reach - 0.1f, -0.65f + inset), new(-reach + 0.1f, -0.65f + inset), new(-reach, -0.55f + inset)], false);
            }
        }

        foreach ((float z, float girth) in new[] { (-1.1f, 0.05f), (2.45f, 0.05f), (4.02f, 0.065f) })
        {
            Limb band = new((along, turn, ease) => OnBoiler(z + ((along - 0.5f) * girth * 2.2f), turn, 0.012f + (0.018f * MathF.Sin(along * MathF.PI)) + ease), (_, _) => bind);
            carpenter.Sculpt.Wrap(new Shell(band, 0, 1, 2, loaf.Count, brass)).Light((_, _, turn) => (0.7f * Bell((MathF.Abs(turn) - 0.115f) / 0.03f)) - (0.5f * Bell((MathF.Abs(turn) - 0.2f) / 0.04f)) + (0.3f * Bell((MathF.Abs(turn) - 0.27f) / 0.03f)) - (0.4f * Mathf.SmoothStep(0.32f, 0.45f, MathF.Abs(turn))));
        }

        // The cradle the boiler rests in.
        foreach (float z in new[] { -0.7f, 1.1f, 2.9f })
        {
            finish.Rimmed(carpenter.Block(iron, bind, new Vector3(0, 1.2f, z), new Vector3(0.78f, 0.16f, 0.12f), 0.04f), 0.03f);
        }
    }

    private void Face(Carpenter carpenter, Bind bind)
    {
        // Seen from the front it has something of a face: one great eye, a round mouth of brass and two small lamps for cheeks.
        Vector3 middle = new(0, 1.86f, 4.4f);
        carpenter.Lathed(brass, bind, middle, middle + new Vector3(0, 0, 0.17f), new Profile((0, 0.68f), (0.25f, 0.72f), (0.6f, 0.7f), (0.85f, 0.62f), (1, 0.56f)), Vector3.Up, 1, 30).Light((_, along, turn) => (0.6f * MathF.Cos(turn * MathF.Tau)) + (0.3f * MathF.Sin(turn * MathF.Tau * 5)) - (0.6f * Bell(along / 0.16f)));
        carpenter.Lathed(ember, bind, middle + new Vector3(0, 0, 0.15f), middle + new Vector3(0, 0, 0.175f), new Profile((0, 0.57f), (1, 0.55f)), Vector3.Up, 1, 28).Light((across, _, _) => 0.1f * MathF.Sin(across * 9));
        carpenter.Disc(ember, bind, new Transform3D(Basis.Identity, middle + new Vector3(0, 0, 0.16f)), 0.57f, 0, 0.05f, 10).Light((across, along, _) => 0.2f - (1.1f * MathF.Pow(new Vector2(across / 0.57f, (along * 2) - 1.2f).Length(), 2)) + (0.2f * finish.Drift(across * 7, along * 5)));
        Sheet? bar = null;

        for (int index = -3; index <= 3; index++)
        {
            float x = index * 0.145f;
            float reach = MathF.Sqrt((0.57f * 0.57f) - (x * x));
            List<Vector3> way = [.. Enumerable.Range(0, 7).Select(step => (step / 3f) - 1).Select(share => middle + new Vector3(x * (1 + (0.1f * (1 - (share * share)))), share * reach, 0.17f + (0.09f * (1 - (share * share)))))];
            bar = carpenter.Sculpt.Horn(soot, bind, way, new Profile((0, 0.024f), (0.5f, 0.032f), (1, 0.024f)), Vector3.Back, 1, 5, 4, bar);
        }

        carpenter.Sculpt.Hoop(iron, bind, middle + new Vector3(0, 0, 0.21f), Vector3.Back, 0.31f, 0.024f, 1, 18, 4);
        carpenter.Sculpt.Ball(brass, bind, middle + new Vector3(0, 0, 0.29f), new Vector3(0.09f, 0.09f, 0.06f), null, 12);

        // Bolts around its face.
        for (int index = 0; index < 12; index++)
        {
            float turn = (index + 0.5f) / 12;
            Vector2 at = loaf.At(turn, 0) * 0.84f;
            carpenter.Knob(iron.Lit(0.2f), bind, new Vector3(at.X, 1.98f + at.Y, 4.42f), new Vector3(0.035f, 0.035f, 0.03f), null, 5);
        }

        Headlamp(carpenter, bind, new Vector3(0, 2.86f, 4.2f), 0.33f, true);
        Headlamp(carpenter, bind, new Vector3(0.98f, 1.33f, 4.42f), 0.17f, false);
        Headlamp(carpenter, bind, new Vector3(-0.98f, 1.33f, 4.42f), 0.17f, false);
    }

    private void Headlamp(Carpenter carpenter, Bind bind, Vector3 middle, float size, bool isGreat)
    {
        Sculpt sculpt = carpenter.Sculpt;
        carpenter.Lathed(brass, bind, middle - new Vector3(0, 0, size * 1.1f), middle + new Vector3(0, 0, size * 0.72f), new Profile((0, size * 0.18f), (0.12f, size * 0.55f), (0.4f, size * 0.92f), (0.72f, size), (0.8f, size * 1.13f), (0.93f, size * 1.13f), (1, size * 0.98f)), Vector3.Up, 1, isGreat ? 24 : 12).Light((_, along, turn) => (0.55f * Bell((turn - 0.08f) / 0.07f)) + (0.25f * Bell((turn + 0.2f) / 0.06f)) - (0.4f * Mathf.SmoothStep(0.25f, 0.5f, MathF.Abs(turn))) - (0.4f * Bell((along - 0.76f) / 0.03f)));
        carpenter.Disc(lamp, bind, new Transform3D(Basis.Identity, middle + new Vector3(0, 0, size * 0.7f)), size * 0.98f, 0, size * 0.34f, isGreat ? 10 : 6).Light((across, along, _) =>
        {
            // A mirror behind the glass, ring by ring, and the sky in the glass itself.
            Vector2 at = new(across / size, (along * 2) - 1);
            float away = at.Length();
            return (0.16f * MathF.Cos(away * 17)) - (0.75f * MathF.Pow(away, 5)) - (0.25f * Bell((away - 0.3f) / 0.1f)) + (0.7f * Bell((at - new Vector2(-0.3f, 0.42f)).Length() / 0.2f)) + (0.3f * Bell((at - new Vector2(0.36f, -0.44f)).Length() / 0.12f));
        });

        if (isGreat)
        {
            // A little roof of its own, like the brow over an eye, and a foot to stand on.
            Limb brow = new((along, turn, ease) => middle + new Vector3(MathF.Sin(turn * MathF.Tau) * ((size * 1.22f) + ease), MathF.Cos(turn * MathF.Tau) * ((size * 1.22f) + ease), size * (0.1f + (along * 1.02f))), (_, _) => bind);
            carpenter.Sculpt.Wrap(new Shell(brow, 0, 1, 2, 12, body) { Span = along => (-0.17f - (0.04f * along), 0.17f + (0.04f * along)), Thickness = 0.03f }).Trim(brass, 0.022f, Edges.All);
            finish.Rimmed(carpenter.Block(iron, bind, middle - new Vector3(0, size * 1.05f, size * 0.2f), new Vector3(0.12f, 0.12f, 0.14f), 0.03f), 0.03f);
        }
    }

    private void Fittings(Carpenter carpenter, Bind bind)
    {
        Sculpt sculpt = carpenter.Sculpt;

        // The chimney opens like a tulip and leans back a little, as if she were already on her way.
        Vector3 mouth = new(0, 4, 3.16f);
        Vector3 rise = (mouth - new Vector3(0, 2.78f, 3.4f)).Normalized();
        Sheet chimney = carpenter.Lathed(body, bind, new Vector3(0, 2.78f, 3.4f), mouth, new Profile((0, 0.54f), (0.07f, 0.42f), (0.18f, 0.27f), (0.38f, 0.21f), (0.56f, 0.24f), (0.74f, 0.38f), (0.9f, 0.53f), (0.97f, 0.55f), (1, 0.52f)), null, 1, 20, 0.12f);
        Around(finish.Rivets(chimney.Band(brass, 0.37f, 0.42f), 0.14f, 0.1f, 0.013f));
        carpenter.Lathed(ember.Toned(0.85f), bind, mouth - (rise * 0.04f), mouth + (rise * 0.015f), new Profile((0, 0.48f), (1, 0.48f)), null, 1, 14);
        sculpt.Hoop(brass, bind, mouth, rise, 0.51f, 0.05f, 1, 20, 5);

        // A dome like a bell, and a real bell in a yoke before the cab.
        Around(carpenter.Lathed(brass, bind, new Vector3(0, 2.82f, 1.65f), new Vector3(0, 3.62f, 1.65f), new Profile((0, 0.52f), (0.05f, 0.5f), (0.14f, 0.38f), (0.4f, 0.35f), (0.62f, 0.32f), (0.82f, 0.22f), (0.93f, 0.1f), (1, 0.04f)), null, 1, 20, 0.08f)).Polish(0.25f, 0.5f);
        sculpt.Ball(brass.Lit(0.1f), bind, new Vector3(0, 3.66f, 1.65f), Vector3.One * 0.07f, null, 10);

        foreach (int side in new[] { -1, 1 })
        {
            finish.Timber(carpenter.Beam(iron, bind, new Vector3(side * 0.24f, 2.84f, -0.2f), new Vector3(side * 0.2f, 3.42f, -0.2f), 0.028f, 0.05f, Vector3.Back, 0.012f), 0.1f);
        }

        carpenter.Stick(iron, bind, new Vector3(-0.27f, 3.4f, -0.2f), new Vector3(0.27f, 3.4f, -0.2f), 0.028f, null, 8);
        Around(carpenter.Lathed(brass, bind, new Vector3(0, 2.98f, -0.2f), new Vector3(0, 3.38f, -0.2f), new Profile((0, 0.2f), (0.06f, 0.2f), (0.2f, 0.155f), (0.6f, 0.125f), (0.86f, 0.09f), (1, 0.03f)), null, 1, 14));
        carpenter.Knob(iron, bind, new Vector3(0, 2.96f, -0.2f), Vector3.One * 0.045f);

        // Two whistles of different length, for she sings in thirds.
        foreach ((float x, float tall) in new[] { (0.13f, 0.44f), (-0.13f, 0.32f) })
        {
            carpenter.Lathed(copper, bind, new Vector3(x, 2.84f, -1.2f), new Vector3(x, 2.84f + tall, -1.2f), new Profile((0, 0.06f), (0.2f, 0.035f), (0.42f, 0.03f), (0.45f, 0.06f), (0.9f, 0.062f), (1, 0.025f)), null, 1, 8).Polish(0.4f, 0.6f);
        }

        foreach (int side in new[] { -1, 1 })
        {
            // A handrail on little knobs and a pipe that wanders along the boiler below it.
            Vector3[] rail = [.. new[] { -1.7f, -0.6f, 0.7f, 2, 3.2f, 3.9f }.Select(z => OnBoiler(z, side * 0.185f, 0.075f))];
            carpenter.Rope(brass, bind, rail, 0.02f, 8, 4);

            foreach (float z in new[] { -0.6f, 0.7f, 2f, 3.2f })
            {
                carpenter.Knob(brass, bind, OnBoiler(z, side * 0.185f, 0.05f), Vector3.One * 0.042f, null, 5);
            }

            Vector3[] pipe = [new(side * 0.3f, 2.95f, 1.85f), OnBoiler(2.02f, side * 0.13f, 0.06f), OnBoiler(2.16f, side * 0.2f, 0.06f), OnBoiler(2.2f, side * 0.27f, 0.06f), OnBoiler(2.2f, side * 0.33f, 0.06f), OnBoiler(2.2f, side * 0.38f, 0.05f)];
            sculpt.Horn(copper, bind, pipe, new Profile((0, 0.04f), (1, 0.04f)), Vector3.Right, 1, 13, 5).Light((_, along, turn) => (0.4f * MathF.Cos(turn * MathF.Tau)) - (0.5f * Bell((Mathf.PosMod(along * 6, 1) - 0.5f) / 0.07f)));

            // A chest for tools.
            finish.Boards(carpenter.Block(timber, bind, new Vector3(side * 1.16f, 1.25f, 2.6f), new Vector3(0.15f, 0.15f, 0.36f), 0.03f), 0.12f, true, 0.6f, 0.008f, 9);
            Steps(carpenter, bind, new Vector3(side * 1.36f, 1, -2.35f), side, 0.34f, 2);
        }

        Lantern(carpenter, bind, new Vector3(-1.12f, 1.1f, 3.4f), 0.9f);
        carpenter.Lathed(wine, bind, new Vector3(1.12f, 1.1f, 3.3f), new Vector3(1.12f, 1.4f, 3.3f), new Profile((0, 0.11f), (0.9f, 0.15f), (1, 0.16f)), null, 1, 10);
    }

    private void Cab(Carpenter carpenter, Bind bind)
    {
        float front = -1.72f;
        float back = -4.5f;

        // The wall between the boiler and the cab, with two round windows to look out ahead.
        Limb wall = Upright(bind, front, 1.28f, 1.1f, 3.5f, 1);
        Sheet sheet = carpenter.Sculpt.Wrap(new Shell(wall, 0, 1, 1, 2, body) { Span = _ => (-0.5f, 0.5f), Thickness = 0.09f, Lining = cream.Toned(0.86f) });
        Panels(sheet, 1.28f, 2.4f);

        Inside(carpenter, bind, new Transform3D(new Basis(Vector3.Up, MathF.PI), new Vector3(0, 1.1f, front - 0.094f)), 1.27f, 2.4f);

        foreach (int side in new[] { -1, 1 })
        {
            Porthole(carpenter, bind, new Transform3D(Basis.Identity, new Vector3(side * 0.98f, 3.0f, front + 0.02f)), 0.19f);
            Porthole(carpenter, bind, new Transform3D(new Basis(Vector3.Up, MathF.PI), new Vector3(side * 0.98f, 3.0f, front - 0.1f)), 0.19f);
        }

        // The wall behind, with an arched window in its middle.
        Limb rear = Upright(bind, back - 0.07f, 1.33f, 1.1f, 3.6f, -1);
        Sheet behind = carpenter.Sculpt.Wrap(new Shell(rear, 0, 1, 1, 2, body) { Span = _ => (-0.5f, 0.5f), Thickness = 0.13f, Lining = cream.Toned(0.86f) });
        Panels(behind, 1.33f, 2.5f);
        finish.Weather(behind, 0.2f, 0.2f, 0.3f, 3);

        Inside(carpenter, bind, new Transform3D(Basis.Identity, new Vector3(0, 1.1f, back + 0.064f)), 1.32f, 2.5f);

        foreach (float turn in new[] { 0, MathF.PI })
        {
            foreach (float x in new[] { -0.62f, 0.62f })
            {
                Window(carpenter, bind, new Transform3D(new Basis(Vector3.Up, turn), new Vector3(x, 2.12f, turn == 0 ? back + 0.075f : back - 0.085f)), 0.36f, 1.05f, 0.34f);
            }
        }

        foreach (int side in new[] { -1, 1 })
        {
            // Low sides with an opening between them, and turned posts that carry the roof.
            foreach ((float from, float to) in new[] { (-4.45f, -3.62f), (-2.02f, front) })
            {
                Sheet low = carpenter.Block(body, bind, new Vector3(side * 1.29f, 1.55f, (from + to) * 0.5f), new Vector3(0.05f, 0.46f, (to - from) * 0.5f), 0.025f);
                finish.Rimmed(low, 0.05f, 0.7f);
                finish.Timber(carpenter.Beam(brass, bind, new Vector3(side * 1.29f, 2.03f, from), new Vector3(side * 1.29f, 2.03f, to), 0.07f, 0.03f, null, 0.015f), 0.1f).Polish(0.2f);
            }

            foreach (float z in new[] { -4.38f, -3.62f, -2.02f, -1.8f })
            {
                bool isSlim = z is < -3 and > -4 or -2.02f;
                Pillar(carpenter, bind, new Vector3(side * 1.28f, 2.04f, z), 3.52f, isSlim ? 0.035f : 0.055f);
            }

            // Rails to hold on to, for whoever climbs in.
            foreach (float z in new[] { -3.66f, -1.98f })
            {
                carpenter.Sculpt.Horn(brass, bind, [new Vector3(side * 1.3f, 1.3f, z), new Vector3(side * 1.41f, 1.36f, z), new Vector3(side * 1.42f, 1.66f, z), new Vector3(side * 1.41f, 1.94f, z), new Vector3(side * 1.3f, 2, z)], new Profile((0, 0.02f), (1, 0.02f)), Vector3.Back, 1, 8, 5);
            }

            // A curtain is tied back beside the opening.
            Limb curtain = new(
                (along, turn, ease) =>
                {
                    float width = new Profile((0, 0.4f), (0.45f, 0.24f), (0.62f, 0.09f), (0.7f, 0.13f), (1, 0.2f))[along];
                    float fold = 0.03f * MathF.Cos(turn * MathF.Tau * 4);
                    return new Vector3(side * (1.24f + fold + ease), 3.42f - (along * 1.3f), -3.58f + ((turn + 0.5f) * width));
                },
                (_, _) => bind);
            carpenter.Sculpt.Wrap(new Shell(curtain, 0, 1, 5, 12, wine) { Span = _ => (-0.5f, 0.5f), Thickness = 0.012f, Lining = wine }).Light((_, along, turn) => (0.4f * MathF.Cos(turn * MathF.Tau * 4)) - (0.4f * Bell((along - 0.62f) / 0.06f))).Band(brass, 0.6f, 0.645f);
        }

        // Levers, a wheel to steer by, though there are rails, and dials nobody can read.
        carpenter.Sculpt.Hoop(timber, bind, new Vector3(0.52f, 2.2f, front - 0.3f), new Vector3(0, 0.3f, -1), 0.24f, 0.024f, 1, 16, 4);
        carpenter.Stick(brass, bind, new Vector3(0.52f, 2.14f, front - 0.1f), new Vector3(0.52f, 2.2f, front - 0.3f), 0.03f, null, 8);

        for (int spoke = 0; spoke < 3; spoke++)
        {
            Basis way = new Basis(Vector3.Right, -0.29f) * new Basis(Vector3.Back, MathF.PI * spoke / 3);
            carpenter.Stick(timber, bind, new Vector3(0.52f, 2.2f, front - 0.3f) + (way * new Vector3(0, -0.24f, 0)), new Vector3(0.52f, 2.2f, front - 0.3f) + (way * new Vector3(0, 0.24f, 0)), 0.014f, null, 5);
        }

        foreach ((float x, float y, float radius) in new[] { (-0.2f, 2.45f, 0.13f), (-0.5f, 2.52f, 0.1f), (0.08f, 2.62f, 0.09f) })
        {
            Dial(carpenter, bind, new Transform3D(new Basis(Vector3.Up, MathF.PI), new Vector3(x, y, front - 0.1f)), radius);
        }

        foreach ((float x, float lean) in new[] { (-0.62f, 0.12f), (-0.42f, -0.2f) })
        {
            Vector3 foot = new(x, 1.1f, front - 0.42f);
            Vector3 top = foot + new Vector3(0, 0.95f, lean);
            carpenter.Stick(iron, bind, foot, top, 0.022f, 0.016f, 6);
            carpenter.Sculpt.Ball(wine, bind, top, Vector3.One * 0.05f, null, 10);
        }

        // The fire door, behind which something glows once she is awake.
        carpenter.Lathed(iron, bind, new Vector3(-0.05f, 1.7f, front - 0.06f), new Vector3(-0.05f, 1.7f, front - 0.2f), new Profile((0, 0.4f), (0.7f, 0.38f), (1, 0.33f)), Vector3.Up, 1, 16);
        carpenter.Knob(ember, bind, new Vector3(-0.05f, 1.7f, front - 0.17f), new Vector3(0.28f, 0.28f, 0.05f), null, 14);

        for (int bar = -2; bar <= 2; bar++)
        {
            float reach = MathF.Sqrt((0.31f * 0.31f) - (bar * bar * 0.0121f));
            carpenter.Stick(soot, bind, new Vector3(-0.05f + (bar * 0.11f), 1.7f - reach, front - 0.225f), new Vector3(-0.05f + (bar * 0.11f), 1.7f + reach, front - 0.225f), 0.016f, null, 5);
        }

        CabRoof(carpenter, bind);
        Tail(carpenter, bind, back - 0.09f);

        void Pillar(Carpenter at, Bind part, Vector3 foot, float top, float girth)
            => at.Lathed(brass, part, foot, foot with { Y = top }, new Profile((0, girth * 1.5f), (0.05f, girth * 1.4f), (0.1f, girth * 0.8f), (0.5f, girth), (0.9f, girth * 0.8f), (0.95f, girth * 1.4f), (1, girth * 1.6f)), null, 1, 6);
    }

    // A wall as those in the cab see it: boards below, a rail of brass and plaster above that has seen much steam.
    private void Inside(Carpenter carpenter, Bind bind, Transform3D place, float half, float height)
    {
        Sheet wall = carpenter.Panel(cream.Toned(0.93f), bind, place, height, _ => half, 0, 1, 2);
        finish.Weather(wall, 0.22f, 0, 1, 11).Shadow(1, 0.72f, 0.6f);
        float rail = 0.9f / height;
        wall.Cover(timber, (_, along, _) => (rail - along) * height);
        wall.Light((across, along, _) => along < rail ? (0.12f * finish.Drift(across * 34, along * 6)) - (0.7f * Bell((Mathf.PosMod(across, 0.17f) - 0.085f) / 0.008f)) - (0.4f * Bell(along * height / 0.12f)) : 0);
        wall.Band(brass, rail - 0.015f, rail + 0.015f).Light((_, along, _) => -0.5f * Bell((along - rail + 0.03f) * height / 0.03f));
    }

    // The roof of the cab is bent like the lid of a chest and reaches out over everything below it.
    private void CabRoof(Carpenter carpenter, Bind bind)
        => Roof(carpenter, bind, -4.9f, -1.3f, 1.52f, 3.5f, 0.27f, 6);

    private void Roof(Carpenter carpenter, Bind bind, float from, float to, float half, float eaves, float rise, int seams)
    {
        Limb vault = new(
            (along, turn, ease) =>
            {
                float share = turn * 2;
                float bend = MathF.Pow(MathF.Max(1 - (share * share), 0), 0.5f);
                float end = 1 - (0.1f * MathF.Pow(MathF.Abs((along * 2) - 1), 8));

                // Its ends turn up a little.
                float z = Mathf.Lerp(from, to, along);
                float lift = 0.16f * MathF.Pow(Math.Clamp(1 - (MathF.Min(z - from, to - z) / 0.5f), 0, 1), 1.8f);
                return new Vector3(share * half * end, eaves + (rise * bend) + lift + ease, z);
            },
            (_, _) => bind);
        float near = 0.2f / (to - from);
        float[] rows = [0, near, near * 2.5f, 0.5f, 1 - (near * 2.5f), 1 - near, 1];
        Sheet sheet = carpenter.Sculpt.Wrap(new Shell(vault, 0, 1, 6, 16, roof) { Span = _ => (-0.5f, 0.5f), Thickness = 0.08f, Lining = cream.Toned(0.8f), Rows = share => rows[(int)MathF.Round(share * 6)], Columns = share => 0.5f - (0.5f * MathF.Cos(share * MathF.PI)) });
        finish.Weather(sheet, 0.3f, 0, 1, seams);

        for (int seam = 1; seam < seams; seam++)
        {
            finish.Rivets(finish.Groove(sheet, (float)seam / seams, 0.014f, 0.7f), ((float)seam / seams) + (0.06f / (to - from)), 0.14f, 0.014f);
        }

        finish.Patches(sheet, new Paint(new Color(0.45f, 0.52f, 0.33f)), (_, _) => 0.24f, 0.5f, seams, 0.03f);
        sheet.Trim(brass, 0.05f, Edges.All, 0.8f);
    }

    private void Tail(Carpenter carpenter, Bind bind, float back)
    {
        foreach (int side in new[] { -1, 1 })
        {
            Lantern(carpenter, bind, new Vector3(side * 1.12f, 1.3f, back - 0.1f), 0.75f);
        }
    }

    private void Hatch(Carpenter carpenter, Bind bind, Bind lid)
    {
        // The core lies in a hollow under the floor of the cab, below a lid with a ring in it.
        float half = 0.46f;
        carpenter.Sculpt.Hoop(brass, bind, Core + new Vector3(0, 0.005f, 0), Vector3.Up, half, 0.045f, 0.5f, 24, 5);
        carpenter.Lathed(soot, bind, Core + new Vector3(0, 0.002f, 0), Core + new Vector3(0, 0.006f, 0), new Profile((0, half), (1, half)), null, 1, 24);
        Sheet cover = carpenter.Lathed(iron, lid, Core + new Vector3(0, 0.004f, 0), Core + new Vector3(0, 0.035f, 0), new Profile((0, half - 0.03f), (0.7f, half - 0.03f), (1, half - 0.06f)), null, 1, 22);
        finish.Rivets(cover, 0.5f, 0.2f, 0.016f);
        carpenter.Sculpt.Hoop(brass, lid, Core + new Vector3(0, 0.05f, 0.22f), new Vector3(0, 1, 0.25f), 0.08f, 0.013f, 1, 14, 5);
    }

    private void Car(Carpenter carpenter, bool isCoach)
    {
        Bind bind = Bind.To(0);
        float half = 4.62f;
        Frame(carpenter, bind, 4.66f, 1.36f, false);

        foreach (int side in new[] { -1, 1 })
        {
            Side(carpenter, bind, side, half, isCoach);
            End(carpenter, bind, side, half);
        }

        Roof(carpenter, bind, -4.98f, 4.98f, 1.54f, 3.25f, 0.27f, 8);

        // A stove pipe with a hat, for there is tea on board.
        float at = isCoach ? -3.9f : -0.4f;
        carpenter.Stick(iron, bind, new Vector3(1, 3.3f, at), new Vector3(1.03f, 3.95f, at), 0.085f, 0.08f, 10);
        carpenter.Sculpt.Hoop(brass, bind, new Vector3(1.01f, 3.62f, at), Vector3.Up, 0.09f, 0.02f, 1, 14, 5);
        carpenter.Lathed(iron, bind, new Vector3(1.03f, 3.99f, at), new Vector3(1.05f, 4.14f, at), new Profile((0, 0.19f), (0.3f, 0.15f), (1, 0.03f)), null, 1, 10);
    }

    // How far a side of the car stands out at a height: it is a little pot bellied and draws in toward the roof.
    private float Belly(float y)
        => new Profile((1.05f, 1.32f), (1.4f, 1.4f), (1.9f, 1.43f), (2.5f, 1.41f), (3, 1.36f), (3.3f, 1.3f))[y];

    private void Side(Carpenter carpenter, Bind bind, int side, float half, bool isCoach)
    {
        Limb wall = new((y, turn, ease) => new Vector3(side * (Belly(y) + ease), y, side * turn * -2 * half), (_, _) => bind);
        Sheet sheet = carpenter.Sculpt.Wrap(new Shell(wall, 1.05f, 3.3f, 8, 2, body) { Span = _ => (-0.5f, 0.5f) });
        finish.Weather(sheet, 0.18f, 0.25f, 0.25f, side + 5);
        sheet.Light((_, y, _) => (0.2f * Bell((y - 1.95f) / 0.3f)) - (0.45f * Bell((y - 3.3f) / 0.22f)));
        sheet.Band(cream, 2.03f, 2.07f).Band(brass, 1.98f, 2.02f).Band(cream, 1.2f, 1.225f);
        finish.Rivets(finish.Rivets(sheet, 1.13f, 0.14f, 0.013f), 3.13f, 0.14f, 0.013f);
        finish.Patches(sheet, rust, (share, _) => 0.3f - (0.25f * share), 0.3f, side + 9, 0.01f);

        foreach (float seam in new[] { -2.9f, -1.45f, 0, 1.45f })
        {
            sheet.Follow(sheet.Draw([new(side * -seam, 1.05f), new(side * -seam, 1.98f)]), 0, 0.03f, (aside, _) => (0.3f * Bell((aside - 0.012f) / 0.007f)) - (0.7f * Bell(aside / 0.006f)));
        }

        Transform3D At(float z, float y)
            => new(new Basis(Vector3.Up, side * MathF.PI * 0.5f) * new Basis(Vector3.Right, 0.02f), new Vector3(side * (Belly(y + 0.4f) - 0.005f), y, z));

        // The door is where one gets in at the platform.
        Transform3D entry = At(3.35f, 1.12f);
        Sheet door = carpenter.Arched(body, bind, entry with { Origin = entry.Origin + new Vector3(side * 0.025f, 0, 0) }, 0.44f, 2.02f, 0.4f, 0.05f);
        finish.Rimmed(door, 0.05f, 0.7f);
        door.Line(cream, 0, 0.018f, [new(-0.33f, 0.06f), new(0.33f, 0.06f), new(0.33f, 0.36f), new(-0.33f, 0.36f), new(-0.33f, 0.06f)], false);
        Window(carpenter, bind, entry * new Transform3D(Basis.Identity, new Vector3(0, 0.92f, 0.06f)), 0.27f, 0.88f, 0.27f);
        finish.Timber(carpenter.Frame(brass, bind, entry, 0.47f, 2.06f, 0.43f, Section.Molding(0.042f, 0.055f), false), 0.1f);
        carpenter.Knob(brass, bind, entry * new Vector3(0.33f, 0.92f, 0.1f), Vector3.One * 0.04f);
        Steps(carpenter, bind, new Vector3(side * 1.36f, 1.05f, 3.35f), side, 0.42f, 2);

        foreach (float aside in new[] { -0.58f, 0.58f })
        {
            carpenter.Stick(brass, bind, entry * new Vector3(aside, 0.45f, 0.07f), entry * new Vector3(aside, 1.45f, 0.07f), 0.018f, null, 6);
        }

        if (isCoach)
        {
            foreach (float z in new[] { 1.95f, 0.65f, -0.65f, -1.95f, -3.4f })
            {
                Window(carpenter, bind, At(z, 2.14f), z < -3 ? 0.5f : 0.44f, 0.94f, 0.36f, true);
            }

            // A box of flowers below one window. Somebody rides here often.
            Transform3D sill = At(-3.4f, 1.98f);
            finish.Boards(carpenter.Block(timber, bind, sill * new Vector3(0, 0, 0.12f), new Vector3(0.1f, 0.08f, 0.46f), 0.02f), 0.09f, true, 0.5f, 0.006f, 9);

            for (int flower = 0; flower < 11; flower++)
            {
                float across = ((flower + 0.5f) / 11 * 0.86f) - 0.43f;
                Paint tint = (flower % 4) switch { 0 => wine.Lit(0.4f), 1 => cream, 2 => new Paint(new Color(0.93f, 0.68f, 0.34f)), _ => new Paint(new Color(0.42f, 0.56f, 0.32f)) };
                carpenter.Knob(tint, bind, sill * new Vector3(across, 0.12f + (0.07f * finish.Roll(flower)), 0.12f + (0.08f * (finish.Roll(flower + 30) - 0.5f))), Vector3.One * (0.05f + (0.025f * finish.Roll(flower + 60))));
            }
        }
        else
        {
            foreach (float z in new[] { 1.95f, 0.75f })
            {
                Porthole(carpenter, bind, At(z, 2.6f), 0.33f, true);
            }

            // The other half is for whatever has to come along: a wide door that slides.
            Transform3D gate = At(-1.9f, 1.14f);
            Sheet slide = carpenter.Panel(timber, bind, gate with { Origin = gate.Origin + new Vector3(side * 0.05f, 0, 0) }, 1.95f, _ => 1.02f, 0.06f, 4, 2);
            finish.Weather(finish.Boards(slide, 0.2f, false, 0.8f, 0.012f, 9), 0.25f, 0.2f, 0.3f, 4);
            slide.Line(body, 0, 0.1f, [new(-0.95f, 0.05f), new(0.95f, 0.95f)], false).Line(body, 0, 0.1f, [new(-0.95f, 0.95f), new(0.95f, 0.05f)], false).Trim(body, 0.1f, Edges.All, 0.8f);
            carpenter.Beam(iron, bind, gate * new Vector3(-1.4f, 2, 0.08f), gate * new Vector3(1.4f, 2, 0.08f), 0.035f, 0.03f, null, 0.01f);
            Porthole(carpenter, bind, At(-3.85f, 2.58f), 0.33f, true);
        }
    }

    private void End(Carpenter carpenter, Bind bind, int end, float half)
    {
        Limb wall = new((y, turn, ease) => new Vector3(end * turn * 2 * (Belly(y) + 0.002f), y, end * (half + (0.05f * (1 - MathF.Pow(turn * 2, 2))) + ease)), (_, _) => bind);
        Sheet sheet = carpenter.Sculpt.Wrap(new Shell(wall, 1.05f, 3.42f, 8, 6, body) { Span = _ => (-0.5f, 0.5f) });
        finish.Weather(sheet, 0.18f, 0.25f, 0.25f, end + 7).Shadow(3.42f, 3, 0.5f);
        sheet.Band(cream, 2.03f, 2.07f).Band(brass, 1.98f, 2.02f).Band(cream, 1.2f, 1.225f);
        Transform3D place = new(new Basis(Vector3.Up, end > 0 ? 0 : MathF.PI), new Vector3(0, 1.12f, end * (half + 0.05f)));
        Sheet door = carpenter.Arched(timber, bind, place, 0.42f, 2.05f, 0.4f, 0.05f);
        finish.Boards(door, 0.17f, false, 0.7f, 0.009f, 9);
        Window(carpenter, bind, place * new Transform3D(Basis.Identity, new Vector3(0, 1.02f, 0.03f)), 0.24f, 0.8f, 0.24f);
        finish.Timber(carpenter.Frame(brass, bind, place, 0.45f, 2.09f, 0.43f, Section.Molding(0.042f, 0.055f), false), 0.1f);

        foreach (int side in new[] { -1, 1 })
        {
            // Posts of brass at the corners hide where the walls meet.
            Vector3[] corner = [.. new[] { 1.05f, 1.4f, 1.9f, 2.5f, 3, 3.3f }.Select(y => new Vector3(side * (Belly(y) - 0.01f), y, end * (half - 0.005f)))];
            carpenter.Sculpt.Horn(brass, bind, corner, new Profile((0, 0.055f), (1, 0.055f)), Vector3.Back, 1, 5, 6);
            Lantern(carpenter, bind, new Vector3(side * 0.95f, 2.3f, end * (half + 0.14f)), 0.7f);
        }
    }

    private void Window(Carpenter carpenter, Bind bind, Transform3D place, float half, float height, float rise, bool hasBlind = false)
    {
        Sheet glass = carpenter.Arched(pane, bind, place * new Transform3D(Basis.Identity, new Vector3(0, 0, 0.006f)), half, height, rise, 0, 5);
        glass.Light((across, along, _) => (0.25f * Bell((across - 0.1f) / 0.2f) * (1 - along)) - (0.35f * along) + (0.3f * Bell((across + (along * height * 0.5f) - (half * 0.3f)) / 0.035f)));

        // Curtains drawn to the sides, with a scalloped one above.
        foreach (int side in new[] { -1, 1 })
        {
            glass.Cover(wine, (across, along, _) =>
            {
                float edge = half * new Profile((0, 0.72f), (0.3f, 0.82f), (0.42f, 0.74f), (1, 0.2f))[along];
                return (side * across) - edge;
            });
        }

        glass.Cover(cream, (across, along, _) => (along * height) - (height * 0.8f) + (0.05f * MathF.Abs(MathF.Sin(across * MathF.PI / (half * 0.5f)))));
        glass.Light((across, along, _) => (MathF.Abs(across) > half * 0.2f || along > 0.75f) ? 0.22f * MathF.Sin(across * 95) * Math.Clamp((MathF.Abs(across) / half) + along - 0.7f, 0, 1) : 0);

        if (hasBlind)
        {
            glass.Line(brass, 0, 0.02f, [new(-half, 0.62f), new(half, 0.62f)], false);
        }

        glass.Light((_, along, turn) => -0.5f * Bell(glass.Inside(turn, along, Edges.All) / 0.05f));
        finish.Timber(carpenter.Frame(brass, bind, place, half + 0.015f, height + 0.015f, rise, Section.Molding(0.034f, 0.045f), true, 4), 0.12f);
    }

    private void Porthole(Carpenter carpenter, Bind bind, Transform3D place, float radius, bool isLarge = false)
    {
        Vector3 facing = place.Basis.Z;
        place = isLarge ? place with { Origin = place.Origin + (facing * 0.035f) } : place;
        Sheet glass = carpenter.Disc(pane, bind, place * new Transform3D(Basis.Identity, new Vector3(0, 0, 0.02f)), radius, 0, 0.03f);
        glass.Light((across, along, _) => (0.35f * Bell((across + ((along - 0.5f) * radius) + (radius * 0.2f)) / (radius * 0.16f))) - (0.45f * MathF.Pow(new Vector2(across / radius, (along * 2) - 1).Length(), 4)) - (0.2f * along));
        carpenter.Sculpt.Hoop(brass, bind, place.Origin + (facing * 0.02f), facing, radius + 0.015f, isLarge ? 0.05f : 0.036f, 1, 16, 5);

        if (isLarge)
        {
            foreach (float turn in new[] { 0, MathF.PI * 0.5f })
            {
                Vector3 way = place.Basis * new Vector3(MathF.Cos(turn) * radius, MathF.Sin(turn) * radius, 0);
                Vector3 middle = place.Origin + (facing * 0.055f);
                carpenter.Stick(brass, bind, middle - way, middle + way, 0.014f, null, 5);
            }
        }
    }

    private void Dial(Carpenter carpenter, Bind bind, Transform3D place, float radius)
    {
        Vector3 facing = place.Basis.Z;
        Sheet face = carpenter.Disc(cream.Lit(0.2f), bind, place * new Transform3D(Basis.Identity, new Vector3(0, 0, 0.02f)), radius, 0);
        face.Line(soot, 0, radius * 0.09f, [new(0, 0.5f), new(radius * 0.4f, 0.78f)], false);
        carpenter.Sculpt.Hoop(brass, bind, place.Origin + (facing * 0.02f), facing, radius, radius * 0.16f, 1, 14, 4);
    }

    private void Steps(Carpenter carpenter, Bind bind, Vector3 top, int side, float half, int count)
    {
        for (int step = 0; step < count; step++)
        {
            Vector3 middle = top + new Vector3(side * (0.1f + (0.05f * step)), -0.3f - (step * 0.27f), 0);
            finish.Timber(carpenter.Block(timber, bind, middle, new Vector3(0.13f, 0.028f, half), 0.012f), 0.35f, step);
        }

        foreach (int end in new[] { -1, 1 })
        {
            carpenter.Beam(iron, bind, top + new Vector3(side * 0.04f, -0.04f, end * (half - 0.03f)), top + new Vector3(side * 0.19f, -0.58f, end * (half - 0.03f)), 0.02f, 0.05f, Vector3.Right, 0.01f);
        }
    }

    private void Lantern(Carpenter carpenter, Bind bind, Vector3 foot, float size)
    {
        carpenter.Lathed(iron, bind, foot, foot + new Vector3(0, 0.07f * size, 0), new Profile((0, 0.09f * size), (0.6f, 0.12f * size), (1, 0.09f * size)), null, 1, 8);
        carpenter.Lathed(lamp, bind, foot + new Vector3(0, 0.06f * size, 0), foot + new Vector3(0, 0.27f * size, 0), new Profile((0, 0.075f * size), (0.5f, 0.1f * size), (1, 0.07f * size)), null, 1, 8);
        carpenter.Lathed(brass, bind, foot + new Vector3(0, 0.26f * size, 0), foot + new Vector3(0, 0.42f * size, 0), new Profile((0, 0.14f * size), (0.3f, 0.1f * size), (0.7f, 0.05f * size), (1, 0.02f * size)), null, 1, 8);
    }

    // A wall that stands across the train, laid out upward and seen from the side it faces.
    private Limb Upright(Bind bind, float z, float half, float bottom, float top, int facing)
        => new((along, turn, ease) => new Vector3(facing * turn * 2 * half, Mathf.Lerp(bottom, top, along), z + (facing * ease)), (_, _) => bind);

    private void Panels(Sheet sheet, float half, float height)
    {
        finish.Rivets(finish.Rivets(sheet, 0.03f, 0.13f, 0.013f), 0.42f, 0.13f, 0.013f);
        finish.Weather(sheet, 0.2f);
        sheet.Line(cream, 0, 0.02f, [new(0.12f - half, 0.07f), new(half - 0.12f, 0.07f), new(half - 0.12f, 0.36f), new(0.12f - half, 0.36f), new(0.12f - half, 0.07f)], false);
        sheet.Light((_, along, _) => -0.4f * Bell((1 - along) * height / 0.25f));
    }

    private Sheet Around(Sheet sheet)
        => sheet.Light((_, _, turn) => (0.5f * Bell((turn - 0.1f) / 0.05f)) + (0.22f * Bell((turn + 0.3f) / 0.05f)) - (0.3f * Bell((turn + 0.08f) / 0.09f)) - (0.35f * Bell((MathF.Abs(turn) - 0.42f) / 0.12f)));

    private float Bell(float distance)
        => MathF.Exp(-distance * distance);
}
