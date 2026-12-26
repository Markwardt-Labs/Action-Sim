namespace Markwardt.ActionSim;

/// <summary>The body of the engine or of a car, with wheels that turn, lamps that can be lit, a coat of paint and a name.</summary>
internal sealed partial class TrainBody : Node3D
{
    /// <summary>Puts a part of the train together.</summary>
    /// <param name="fitter">Puts models on nodes.</param>
    /// <param name="models">The models.</param>
    /// <param name="builder">Knows where on the train everything belongs.</param>
    /// <param name="ui">The font its name is written in.</param>
    /// <param name="part">Which part it is.</param>
    public TrainBody(Fitter fitter, Storeroom models, Trainwright builder, IUiKit ui, TrainPart part)
    {
        (this.fitter, this.models, this.builder, this.ui, this.part) = (fitter, models, builder, ui, part);
        model = part switch { TrainPart.Engine => models.Engine, TrainPart.Coach => models.Coach, _ => models.Van };
        AddChild(cradle);
        shell = fitter.Fit(cradle, model);
        lid = part == TrainPart.Engine ? fitter.Fit(cradle, model, 1) : null;

        foreach (float along in part == TrainPart.Engine ? builder.EngineWheels : builder.CarWheels)
        {
            foreach (int side in new[] { -1, 1 })
            {
                wheels.Add((fitter.Fit(Axle(side, 0.98f, builder.WheelRadius, along), models.Wheel), side));
            }
        }

        foreach (int side in part == TrainPart.Engine ? new[] { -1, 1 } : [])
        {
            foreach (float along in builder.Drivers)
            {
                drivers.Add((fitter.Fit(Axle(side, 1.1f, builder.DriverRadius, along), models.Driver), side));
            }

            rods.Add((fitter.Fit(this, models.Rods), fitter.Fit(this, models.Rods, 1), side));
        }

        foreach (int side in new[] { -1, 1 })
        {
            Vector3 place = part == TrainPart.Engine ? builder.EngineBoard : builder.CarBoard;
            Node3D board = new() { Position = place with { X = place.X * side }, Rotation = new Vector3(0, side * MathF.PI * 0.5f, 0) };
            cradle.AddChild(board);
            boards.Add(board);
        }

        if (part == TrainPart.Engine)
        {
            motes = new Motes(fitter.Kit, 26, 4) { Position = builder.EngineLights[2] };
            cradle.AddChild(motes);
        }

        Roll(0);
    }

    private readonly Fitter fitter;
    private readonly Storeroom models;
    private readonly Trainwright builder;
    private readonly IUiKit ui;
    private readonly TrainPart part;
    private readonly PaintedModel model;
    private readonly Node3D cradle = new();
    private readonly MeshInstance3D shell;
    private readonly MeshInstance3D? lid;
    private readonly Motes? motes;
    private readonly List<(MeshInstance3D Wheel, int Side)> wheels = [];
    private readonly List<(MeshInstance3D Wheel, int Side)> drivers = [];
    private readonly List<(MeshInstance3D Joint, MeshInstance3D Reach, int Side)> rods = [];
    private readonly List<Node3D> boards = [];
    private readonly List<GeometryInstance3D> lights = [];
    private readonly List<(OmniLight3D Light, float Energy)> lamps = [];
    private readonly Color glow = new(1, 0.78f, 0.42f);
    private readonly string[] names = ["", "The Tomorrow", "The Long Way Round", "The Lamplighter", "The Gray Heron", "The Thirteenth Turn", "The Warm Loaf"];
    private (int Color, int Name)? dress;

    /// <summary>Whether the lid lies over the core under the floor of the cab.</summary>
    public bool HasLid
    {
        get => lid?.Visible ?? false;
        set
        {
            if (lid is not null)
            {
                lid.Visible = value;
            }
        }
    }

    /// <summary>Paints it and writes its name on it.</summary>
    /// <param name="color">The color, as a place in the list of them. The first is the paint it was found in.</param>
    /// <param name="name">The name, as a place in the list of them. The first is none.</param>
    public void Dress(int color, int name)
    {
        color = Math.Clamp(color, 0, builder.Colors.Count - 1);
        name = Math.Clamp(name, 0, names.Length - 1);

        if (dress == (color, name))
        {
            return;
        }

        shell.MaterialOverride = fitter.Glaze(model, builder.Colors[color]);

        foreach ((MeshInstance3D wheel, _) in wheels)
        {
            wheel.MaterialOverride = fitter.Glaze(models.Wheel, builder.Colors[color]);
        }

        foreach ((MeshInstance3D wheel, _) in drivers)
        {
            wheel.MaterialOverride = fitter.Glaze(models.Driver, builder.Colors[color]);
        }

        if (dress?.Name != name)
        {
            foreach (Node3D board in boards)
            {
                foreach (Node old in board.GetChildren())
                {
                    board.RemoveChild(old);
                    old.QueueFree();
                }

                Write(board, name);
            }
        }

        dress = (color, name);
    }

    /// <summary>Lights its lamps.</summary>
    /// <param name="amount">How bright they are, from zero to one.</param>
    /// <param name="tick">The tick that is shown, with its fraction.</param>
    public void Shine(float amount, float tick)
    {
        float time = tick * SimTime.Delta;
        float breath = amount * (0.88f + (0.12f * MathF.Sin(time * 2.1f)));
        shell.SetInstanceShaderParameter("lamps", breath);

        if (amount > 0 && lamps.Count == 0)
        {
            Kindle();
        }

        foreach (GeometryInstance3D light in lights)
        {
            light.Visible = amount > 0;
            light.SetInstanceShaderParameter("strength", 0.55f * breath);
        }

        foreach ((OmniLight3D lamp, float energy) in lamps)
        {
            lamp.Visible = amount > 0;
            lamp.LightEnergy = energy * breath;
        }

        // An engine that is awake is never quite still.
        cradle.Position = new Vector3(0, amount * 0.008f * MathF.Sin(time * 9), 0);

        if (motes is null)
        {
            return;
        }

        motes.Clear();

        for (int index = 0; index < 26 && amount > 0; index++)
        {
            float age = ((time * 0.34f) + (index * 0.618f)) % 1;
            float turn = (index * 2.4f) + (age * 2.6f);
            float reach = 0.12f + (0.75f * age * age) + (0.05f * index % 0.2f);
            motes.Add(new Vector3(MathF.Sin(turn) * reach, age * 3.2f, (MathF.Cos(turn) * reach) - (age * age * 0.7f)), (0.035f + (0.03f * (index % 3))) * (1 - (age * 0.6f)), glow with { A = breath * MathF.Sin(age * MathF.PI) }, index % 4 == 0 ? SparkShape.Star : SparkShape.Soft);
        }

        motes.Finish();
    }

    /// <summary>Turns its wheels.</summary>
    /// <param name="distance">How far it has come, in meters.</param>
    public void Roll(float distance)
    {
        foreach ((MeshInstance3D wheel, int side) in wheels)
        {
            wheel.Rotation = new Vector3(side * distance / builder.WheelRadius % MathF.Tau, 0, 0);
        }

        foreach ((MeshInstance3D wheel, int side) in drivers)
        {
            wheel.Rotation = new Vector3(side * Crank(side, distance), 0, 0);
        }

        foreach ((MeshInstance3D joint, MeshInstance3D reach, int side) in rods)
        {
            float angle = Crank(side, distance);
            Vector3 pin = new(side * 1.2f, builder.DriverRadius + (builder.Crank * MathF.Cos(angle)), builder.Crank * MathF.Sin(angle));
            joint.Position = pin + new Vector3(0, 0, builder.Drivers[0]);

            // The other rod keeps its length, so its far end goes back and forth on the line of the piston.
            float length = builder.Piston - builder.Drivers[1];
            reach.Position = pin + new Vector3(side * 0.06f, 0, builder.Drivers[1]);
            reach.Rotation = new Vector3(MathF.Asin(builder.Crank * MathF.Cos(angle) / length), 0, 0);
        }
    }

    // The two sides of an engine are a quarter turn apart, or it might not get going.
    private float Crank(int side, float distance)
        => ((distance / builder.DriverRadius) + 2.4f + (side < 0 ? MathF.PI * 0.5f : 0)) % MathF.Tau;

    private Node3D Axle(int side, float aside, float height, float along)
    {
        Node3D axle = new() { Position = new Vector3(side * aside, height, along), Rotation = new Vector3(0, side > 0 ? 0 : MathF.PI, 0) };
        AddChild(axle);
        return axle;
    }

    private void Kindle()
    {
        if (part == TrainPart.Engine)
        {
            lights.Add(fitter.Halo(cradle, glow, 0.85f, builder.EngineLights[0] + new Vector3(0, 0.2f, 0)));
            lights.Add(fitter.Halo(cradle, glow, 1.1f, builder.EngineLights[1] - new Vector3(0, 0, 0.3f)));
            lights.Add(fitter.Halo(cradle, glow, 0.8f, builder.EngineLights[2] + new Vector3(0, 0.2f, 0)));
            lamps.Add((fitter.Lamp(cradle, glow, 0, 9, builder.EngineLights[1] + new Vector3(0, 0.4f, 1.1f)), 1.3f));
            lamps.Add((fitter.Lamp(cradle, glow, 0, 3.4f, new Vector3(0, 1.8f, -2.5f)), 1.5f));
        }
        else
        {
            lamps.Add((fitter.Lamp(cradle, glow, 0, 7, new Vector3(-2.6f, 2.6f, 0)), 0.7f));
        }
    }

    private void Write(Node3D board, int name)
    {
        fitter.Fit(board, models.Board(name));

        if (name == 0)
        {
            return;
        }

        float room = 1.44f;
        TextMesh letters = new() { Text = names[name], Font = ui.Title, FontSize = 32, PixelSize = 0.0062f, Depth = 0.02f, CurveStep = 4, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
        float wide = letters.GetAabb().Size.X;
        board.AddChild(new MeshInstance3D { Mesh = letters, MaterialOverride = fitter.Kit.Coat(new Color(0.98f, 0.82f, 0.46f), 0.5f, 0.12f, 0.1f), Position = new Vector3(0.16f, 0, 0.026f), Scale = Vector3.One * MathF.Min(room / wide, 1) });
    }
}
