namespace Markwardt.LingeringSky;

/// <summary>Everything one sees of a place, made from the same plan as the ground one walks on.</summary>
internal sealed partial class SceneView : Node3D
{
    private readonly ScenePlan plan;
    private readonly IModelKit kit;
    private readonly SceneBuilder builder;
    private readonly List<(Node3D Node, Fixture Fixture)> pieces = [];
    private readonly Dictionary<string, Node3D> groups = [];
    private readonly Dictionary<(Facets Faces, PaintKind Paint), ArrayMesh> shapes = [];
    private readonly DayTrack track = new(new DayBook());
    private readonly double patience = 0.0045;
    private readonly IReadOnlyList<Fixture> globes;
    private readonly IReadOnlyList<Fixture> regulators;
    private readonly Horizon horizon;
    private readonly Clearing clearing;
    private readonly List<(OmniLight3D Light, float ByDay, float ByNight)> lights = [];
    private readonly IGraphics graphics;
    private readonly List<(GeometryInstance3D Shown, float Reach, Vector3 Span, bool IsNear, float Room)> ranged = [];
    private readonly PassingLights? flying;
    private int seen;
    private PlacePaints? paints;
    private bool hasMaps;
    private bool isFolded;
    private Vector3 lateEye;
    private float ringsFrom;

    /// <summary>Starts to build a place beside the game.</summary>
    /// <param name="plan">The place.</param>
    /// <param name="kit">The shapes and materials.</param>
    /// <param name="makers">Who makes the set pieces, asked one after the other.</param>
    /// <param name="graphics">How fine the picture is drawn.</param>
    public SceneView(ScenePlan plan, IModelKit kit, IReadOnlyList<IPieceMaker> makers, IGraphics graphics)
    {
        this.graphics = graphics;
        seen = graphics.Revision;
        this.plan = plan;
        this.kit = kit;
        kit.Places.Prepare();
        List<Fixture> stands = [];

        foreach (Fixture fixture in plan.Fixtures)
        {
            // What the street maker knows is merged with the rest of the scene instead of standing for itself.
            if (makers.Where(maker => maker is not StreetMaker).Select(maker => maker.Make(fixture)).FirstOrDefault(made => made is not null) is { } piece)
            {
                piece.Transform = Stand(fixture);
                AddChild(piece);
                pieces.Add((piece, fixture));
            }
            else
            {
                stands.Add(fixture);
            }
        }

        globes = [.. stands.Where(fixture => fixture.Kind == FixtureKind.Globe)];
        regulators = [.. stands.Where(fixture => fixture.Kind == FixtureKind.Regulator)];
        horizon = new Horizon(plan);
        clearing = new Clearing(plan.Rails);

        if (plan.Id == SceneId.Train)
        {
            flying = new PassingLights(kit);
            AddChild(flying);
        }

        builder = new SceneBuilder(plan, kit.Places, stands);
        builder.Start();
    }

    /// <summary>Whether everything is built and in the tree.</summary>
    public bool IsReady { get; private set; }

    /// <summary>What went wrong while it was built, or null when nothing did.</summary>
    public Exception? Failure => builder.Failure;

    /// <summary>How many triangles it has.</summary>
    public long Triangles => builder.Triangles;

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        if (seen != graphics.Revision)
        {
            seen = graphics.Revision;

            foreach ((GeometryInstance3D shown, float reach, Vector3 span, bool isNear, float room) in ranged)
            {
                Range(shown, reach, span, isNear, room);
            }
        }

        TakeOver();
    }

    /// <summary>Brings everything up to a moment of the story. To be called each frame.</summary>
    /// <param name="state">How far the story is.</param>
    /// <param name="tick">The tick that is shown, with its fraction.</param>
    /// <param name="step">The seconds since the last frame.</param>
    /// <param name="eye">Where the camera is.</param>
    public void Show(StoryState state, float tick, float step, Vector3 eye)
    {
        DayLight light = track.Follow(state, tick, step);

        // Seen from the void, the town is no more than the glow that the sky has for it.
        Visible = plan.Id == SceneId.Train || light.Void < 0.9f;

        if (paints is null)
        {
            return;
        }

        float line = MathF.Min(30, eye.X - 62);
        paints.Show(light, plan.Water ?? 0, line, eye);
        paints.Open(clearing.At(state, tick), plan.Id == SceneId.Train ? 0 : light.Void);
        lateEye = lateEye.DistanceTo(eye) > 30 ? eye : lateEye.Lerp(eye, 1 - MathF.Exp(-step * 0.8f));
        ringsFrom = light.Rings < 0.01f ? tick : ringsFrom;
        paints.Mere.SetShaderParameter("late_eye", lateEye);
        paints.Mere.SetShaderParameter("lateness", light.Lateness);

        // What breaks the sky sends one great ring over the water, from the moment it is through.
        bool isStruck = light.Tremor > 0 && light.Break > 0;
        paints.Mere.SetShaderParameter("rings", new Vector3(78, -22, isStruck ? 2.6f * MathF.Exp(-light.Wave * 0.2f) : light.Rings));
        paints.Mere.SetShaderParameter("ring_age", isStruck ? light.Wave : Mathf.PosMod((tick - ringsFrom) / (float)SimTime.TicksPerSecond, 11));

        foreach ((Node3D piece, Fixture fixture) in pieces)
        {
            // Set pieces have shaders of their own, which know nothing of the world being left behind.
            piece.Visible = true;
            (piece as IStagePiece)?.Show(state, tick);
            piece.Visible &= plan.Id == SceneId.Train || light.Void < 0.2f;

            if (light.Folding > 0 || isFolded)
            {
                Fold(piece, fixture, light.Folding, line);
            }
        }

        isFolded = light.Folding > 0;

        Put("fair", state.Mood is TownMood.Fair or TownMood.Broken);
        Put("door", !state.Signs.HasFlag(Signs.NoDoor));

        for (int index = 0; groups.TryGetValue($"passing{index}", out Node3D? passing); index++)
        {
            passing.Position = new Vector3(0, 0.6f * MathF.Sin((tick * 0.006f) + index), horizon.Passed(index, tick));
        }

        flying?.Show(tick);

        foreach ((OmniLight3D lamp, float byDay, float byNight) in lights)
        {
            float strength = Mathf.Lerp(byDay, byNight, light.Lamps);
            lamp.Visible = strength > 0.02f;
            lamp.LightEnergy = strength;
        }
    }

    // A set piece has shaders of its own, so it is carried along whole with the land that the shaders of the scene roll up.
    private void Fold(Node3D piece, Fixture fixture, float folding, float line)
    {
        Transform3D stand = Stand(fixture);
        float beyond = MathF.Min(line - fixture.Place.X, 135);

        if (beyond <= 0 || folding < 0.001f)
        {
            piece.Transform = stand;
            return;
        }

        float radius = 66 / ((folding * (1 + (0.3f * MathF.Sin((fixture.Place.Z * 0.052f) + 0.8f)))) + 0.02f);
        float rolled = beyond * beyond / (beyond + 46);
        float turn = rolled / radius;
        (float sine, float cosine) = MathF.SinCos(turn);
        Vector3 place = new(line - (sine * (radius - fixture.Place.Y)) - ((beyond - rolled) * MathF.Cos(turn * 0.5f)), radius - (cosine * (radius - fixture.Place.Y)), fixture.Place.Z);
        piece.Transform = new Transform3D(new Basis(Vector3.Back, -turn) * stand.Basis, place);
    }

    private Transform3D Stand(Fixture fixture)
        => new(new Basis(Vector3.Up, fixture.Yaw) * Basis.FromEuler(new Vector3(fixture.Lean.X, 0, fixture.Lean.Y)), fixture.Place);

    private void Put(string group, bool isShown)
    {
        if (groups.TryGetValue(group, out Node3D? node))
        {
            node.Visible = isShown;
        }
    }

    // Takes over what is built, as much of it as does not hold the picture up.
    private void TakeOver()
    {
        if (IsReady || !kit.Places.IsReady)
        {
            return;
        }

        if (paints is null)
        {
            paints = kit.Places.Mix();

            // Where there is no land there is no end of it to hide.
            paints.Enclose(plan.Terrain is null ? plan.Bounds.Grow(2000) : plan.Haze ?? plan.Bounds, plan.Bounds.Size.X > 200 ? 46 : 26);
            Light();

            foreach (Fixture globe in globes)
            {
                GlobeView view = new(globe, kit, paints) { Position = globe.Place };
                AddChild(view);
                pieces.Add((view, globe));
            }

            foreach (Fixture regulator in regulators)
            {
                RegulatorView view = new(kit, paints) { Transform = Stand(regulator) };
                AddChild(view);
                pieces.Add((view, regulator));
            }
        }

        long start = Stopwatch.GetTimestamp();

        while (Stopwatch.GetElapsedTime(start).TotalSeconds < patience)
        {
            if (!hasMaps && builder.Maps is { } maps)
            {
                Lay(maps);
            }
            else if (builder.Take() is { } part)
            {
                Take(part);
            }
            else
            {
                IsReady = builder.IsDone && (hasMaps || plan.Terrain is null || builder.Failure is not null);
                break;
            }
        }
    }

    // Lamps, doors and rooms throw a warm light on what is around them.
    private void Light()
    {
        foreach (Fixture lamp in plan.Fixtures.Where(fixture => fixture is { Kind: FixtureKind.Lamp, IsDistant: false }))
        {
            Hang(lamp.Place + new Vector3(0, 3, 0), 9, 0, 1.5f);
        }

        foreach (Building house in plan.Buildings.Where(house => !house.IsDistant && house.Use != HouseUse.Shed))
        {
            Hang(house.Doorstep(0.5f, house.Front * -0.95f) + new Vector3(0, 1.8f, 0), 5, 0, 0.9f);

            foreach (Vector2 lamp in house.Interior?.Lamps ?? [])
            {
                Hang(house.Set(lamp.X, house.LampAt + 0.05f, lamp.Y), 6.5f, 0.42f, 0.85f);
            }

            // By day it is the windows that light a room.
            foreach (Opening window in house.Interior?.Windows ?? [])
            {
                Hang(house.Within(window.Side, window.X, window.Y, 0.7f), 3.2f, 0.4f, 0, new Color(0.86f, 0.92f, 1));
            }
        }

        if (plan.Id == SceneId.Town)
        {
            foreach ((Vector3 from, Vector3 to, float sag) in new Decorator(plan).Ropes())
            {
                Hang(((from + to) * 0.5f) - new Vector3(0, sag + 0.4f, 0), 7, 0, 1.1f, null, "fair");
            }
        }
    }

    private void Hang(Vector3 place, float reach, float byDay, float byNight, Color? tint = null, string? group = null)
    {
        OmniLight3D light = new()
        {
            Position = place,
            OmniRange = reach,
            OmniAttenuation = 1.1f,
            LightColor = tint ?? new Color(1, 0.7f, 0.38f),
            LightSpecular = 0,
            DistanceFadeEnabled = true,
            DistanceFadeBegin = 55,
            DistanceFadeLength = 25
        };
        GroupOf(group).AddChild(light);
        lights.Add((light, byDay, byNight));
    }

    private void Lay(LandMaps maps)
    {
        hasMaps = true;
        Terrain terrain = plan.Terrain!;
        Vector4 area = new(terrain.Corner.X, terrain.Corner.Y, (terrain.Columns - 1) * terrain.Cell, (terrain.Rows - 1) * terrain.Cell);
        paints!.Ground.SetShaderParameter("cover", Drawn(maps.Columns, maps.Rows, maps.Cover));
        paints.Ground.SetShaderParameter("growth", Drawn(maps.Columns, maps.Rows, maps.Growth));
        paints.Ground.SetShaderParameter("area", area);
        paints.Ground.SetShaderParameter("bed", plan.Id == SceneId.DryMere ? 1f : 0f);
        paints.Mere.SetShaderParameter("shapes", Drawn(maps.Wide, maps.Tall, maps.Shapes));
        paints.Mere.SetShaderParameter("shapes_area", new Vector4(terrain.Corner.X, terrain.Corner.Y, maps.Wide, maps.Tall));
        paints.Mere.SetShaderParameter("has_shapes", 1f);
    }

    private ImageTexture Drawn(int wide, int tall, byte[] pixels)
        => ImageTexture.CreateFromImage(Image.CreateFromData(wide, tall, false, Image.Format.Rgba8, pixels));

    private void Take(ScenePart part)
    {
        // Many crowds are made of the same shape.
        if (!shapes.TryGetValue((part.Faces, part.Paint), out ArrayMesh? mesh))
        {
            mesh = new ArrayMesh();
            part.Faces.Commit(mesh, Paint(part.Paint));

            if (part.Crowd is not null)
            {
                shapes.Add((part.Faces, part.Paint), mesh);
            }
        }

        GeometryInstance3D shown = part.Crowd is { } crowd
            ? new MultiMeshInstance3D { Multimesh = new MultiMesh { TransformFormat = MultiMesh.TransformFormatEnum.Transform3D, UseColors = true, UseCustomData = true, Mesh = mesh, InstanceCount = crowd.Count, Buffer = crowd.Numbers() } }
            : new MeshInstance3D { Mesh = mesh };
        shown.CastShadow = part.HasShadow ? GeometryInstance3D.ShadowCastingSetting.On : GeometryInstance3D.ShadowCastingSetting.Off;
        float room = (part.Crowd?.Extent ?? 0) + 3;

        if (part.Span.Z > 0)
        {
            shown.SetInstanceShaderParameter("span", part.Span);
        }

        if (part.Span.Z > 0 || part.Reach > 0)
        {
            // Only what is left out by distance has to be told again when the player wants to see further.
            ranged.Add((shown, part.Reach, part.Span, part.IsNear, room));
            Range(shown, part.Reach, part.Span, part.IsNear, room);
        }

        if (part.Paint == PaintKind.Crowns)
        {
            shown.ExtraCullMargin = 8;
        }

        if (part.Paint == PaintKind.Mist)
        {
            shown.ExtraCullMargin = 60;
        }

        GroupOf(part.Group).AddChild(shown);
    }

    // Each one of a crowd comes and goes by its own distance. The crowd as a whole is only left out where all of them are.
    private void Range(GeometryInstance3D shown, float reach, Vector3 span, bool isNear, float room)
    {
        float further = graphics.SceneryReach;
        shown.VisibilityRangeEnd = reach * further;

        if (span.Z > 0)
        {
            shown.VisibilityRangeBegin = isNear ? 0 : MathF.Max(((span.X - span.Z) * further) - room, 0);
            shown.VisibilityRangeEnd = span.Y > 0 ? (span.Y * further) + room : 0;
        }
    }

    private Node3D GroupOf(string? name)
    {
        if (name is null)
        {
            return this;
        }

        if (!groups.TryGetValue(name, out Node3D? group))
        {
            group = new Node3D { Name = name };
            groups.Add(name, group);
            AddChild(group);
        }

        return group;
    }

    private ShaderMaterial Paint(PaintKind kind)
        => kind switch
        {
            PaintKind.Ground => paints!.Ground,
            PaintKind.Soil => paints!.Soil,
            PaintKind.Foliage => paints!.Foliage,
            PaintKind.Grass => paints!.Grass,
            PaintKind.Crowns => paints!.Crowns,
            PaintKind.Mere => paints!.Mere,
            PaintKind.Stream => paints!.Stream,
            PaintKind.Globe => paints!.Globe,
            PaintKind.Mist => paints!.Mist,
            PaintKind.Smoke => paints!.Smoke,
            _ => paints!.Scenery
        };
}
