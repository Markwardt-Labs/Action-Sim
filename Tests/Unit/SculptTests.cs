namespace Markwardt.LingeringSky;

/// <summary>
/// The tools every body is made with: measures and bones, surfaces wrapped around limbs, the canvas and its sheets, what is sewn and
/// painted onto them, and how all of it is made beside the game.
/// </summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class SculptTests(Node testScene) : TestClass(testScene)
{
    private readonly MeshProbe probe = new();
    private readonly PaintProbe paints = new();
    private readonly ErrorWatch watch = new();
    private readonly Paint red = new(new Color(0.8f, 0.2f, 0.1f), 0.5f, 0.25f, 1);
    private readonly Paint blue = new(new Color(0.1f, 0.2f, 0.8f));
    private readonly Paint gray = new(new Color(0.5f, 0.5f, 0.5f));

    /// <summary>Listens for what the engine complains about.</summary>
    [Setup]
    public void Open()
    {
        watch.Found.Clear();
        OS.AddLogger(watch);
    }

    /// <summary>Stops listening.</summary>
    [Cleanup]
    public void Close()
        => OS.RemoveLogger(watch);

    /// <summary>A measure is what it was given as at each place, held beyond the first and the last one, and rounded between them without a jump.</summary>
    [Test]
    public void AMeasureIsRoundedBetweenItsPlaces()
    {
        Profile profile = new((0, 1), (1, 3), (2, 3), (4, -1));
        profile[0].ShouldBe(1);
        profile[1].ShouldBe(3, 0.0001f);
        profile[2].ShouldBe(3, 0.0001f);
        profile[4].ShouldBe(-1);
        profile[-5].ShouldBe(1);
        profile[9].ShouldBe(-1);
        profile[0.5f].ShouldBe(2.125f, 0.0001f);
        profile[1.5f].ShouldBeInRange(3, 3.4f);

        for (float at = 0; at < 4; at += 0.01f)
        {
            MathF.Abs(profile[at + 0.01f] - profile[at]).ShouldBeLessThan(0.06f, $"at {at}");
        }

        Profile line = new((0, 0), (1, 1), (2, 2), (3, 3));
        line[0.25f].ShouldBe(0.25f, 0.0001f);
        line[1.5f].ShouldBe(1.5f, 0.0001f);
        line[2.9f].ShouldBe(2.9f, 0.0001f);
        new Profile((0.5f, 2))[5].ShouldBe(2);
        new Profile((0.5f, 2))[0].ShouldBe(2);
    }

    /// <summary>Bindings are blended bone by bone: a bone on both sides counts once, the bone followed most comes first, and of more than four the least followed are dropped.</summary>
    [Test]
    public void BonesAreBlended()
    {
        Bind.To(3).ShouldBe(new Bind(3, 1));
        Bind.To(BodyBone.Head).ShouldBe(new Bind((int)BodyBone.Head, 1));
        Bind first = Bind.To(1);
        Bind second = Bind.To(2);
        first.Mix(second, 0).ShouldBe(first);
        first.Mix(second, 0.0005f).ShouldBe(first);
        first.Mix(second, 1).ShouldBe(second);
        first.Mix(second, 0.9995f).ShouldBe(second);

        Bind quarter = first.Mix(second, 0.25f);
        quarter.First.ShouldBe(1);
        quarter.FirstShare.ShouldBe(0.75f, 0.0001f);
        quarter.Second.ShouldBe(2);
        quarter.SecondShare.ShouldBe(0.25f, 0.0001f);
        quarter.ThirdShare.ShouldBe(0);
        quarter.FourthShare.ShouldBe(0);
        first.Mix(second, 0.75f).First.ShouldBe(2);

        Bind same = quarter.Mix(second, 0.5f);
        same.First.ShouldBe(2);
        same.FirstShare.ShouldBe(0.625f, 0.0001f);
        same.Second.ShouldBe(1);
        same.SecondShare.ShouldBe(0.375f, 0.0001f);
        same.ThirdShare.ShouldBe(0);

        Bind many = Bind.To(1).Mix(Bind.To(2), 0.4f).Mix(Bind.To(3), 0.3f).Mix(Bind.To(4), 0.2f).Mix(Bind.To(5), 0.1f);
        new[] { many.First, many.Second, many.Third, many.Fourth }.ShouldBe([1, 3, 2, 4]);
        many.FirstShare.ShouldBe(0.336f, 0.0001f);
        many.FourthShare.ShouldBe(0.2f, 0.0001f);
        (many.FirstShare + many.SecondShare + many.ThirdShare + many.FourthShare).ShouldBe(1, 0.0001f);
    }

    /// <summary>Paint in the shade grows deeper as well as darker, and paint in the light brighter, without a jump and without leaving what a color can be.</summary>
    [Test]
    public void PaintIsShadedByHand()
    {
        Paint cream = new(new Color(0.94f, 0.9f, 0.76f), 0.3f, 0.2f, 0.1f, 0.4f);
        cream.Lit(0).Color.ShouldBe(cream.Color);
        (cream.Lit(-0.7f) with { Color = cream.Color }).ShouldBe(cream);
        cream.Lit(-0.5f).Color.S.ShouldBeGreaterThan(cream.Color.S * 1.2f);
        cream.Lit(-1).Color.S.ShouldBeGreaterThan(cream.Lit(-0.5f).Color.S);
        cream.Lit(-9).ShouldBe(cream.Lit(-1));
        red.Toned(0.5f).ShouldBe(red with { Color = new Color(0.4f, 0.1f, 0.05f) });
        red.Toned(2).Color.ShouldBe(new Color(1, 0.4f, 0.2f));

        foreach (Paint paint in new[] { cream, red, blue, gray, new Paint(Colors.Black), new Paint(Colors.White) })
        {
            float before = paint.Lit(-1).Color.Luminance;

            for (float light = -0.95f; light <= 1; light += 0.05f)
            {
                Color color = paint.Lit(light).Color;
                (color.Luminance - before).ShouldBeInRange(-0.0001f, 0.09f, $"{paint.Color} at {light}");
                new[] { color.R, color.G, color.B }.ShouldAllBe(channel => channel >= 0 && channel <= 1);
                before = color.Luminance;
            }
        }
    }

    /// <summary>
    /// A surface wrapped around a limb is closed toward the outside and wound the way the engine's own shapes are, whichever way
    /// it was described. Its corners carry the gloss, the shelter and the glow of its paint, the light of its shape and the bones, and
    /// tell where on the canvas they are.
    /// </summary>
    [Test]
    public void ASurfaceIsWrappedAroundALimb()
    {
        float usual = probe.Winding(new BoxMesh());
        Limb post = Limb.Path(share => new Vector3(0, share * 2, 0), _ => 0.5f, share => Bind.To(share < 0.4f ? 3 : 4), Vector3.Back);
        post.At(0.5f, 0).DistanceTo(new Vector3(0, 1, 0.5f)).ShouldBeLessThan(0.0001f);
        post.At(0.5f, 0.25f).DistanceTo(new Vector3(0.5f, 1, 0)).ShouldBeLessThan(0.0001f);
        post.At(0.5f, 0.25f, 0.1f).DistanceTo(new Vector3(0.6f, 1, 0)).ShouldBeLessThan(0.0001f);
        post.Bind(0.2f, 0.7f).ShouldBe(Bind.To(3));

        foreach (bool isReversed in new[] { false, true })
        {
            Sculpt sculpt = new(new Canvas(256));
            Sheet sheet = sculpt.Wrap(new Shell(post, isReversed ? 1 : 0, isReversed ? 0 : 1, 4, 8, red) { IsClosedAtStart = true, IsClosedAtEnd = true });
            sheet.Ground.ShouldBe(red);
            sheet.Size.X.ShouldBe(MathF.PI, 0.02f);
            sheet.Size.Y.ShouldBe(2, 0.001f);
            sculpt.Triangles.ShouldBe((4 * 8 * 2) + (2 * 8));
            sculpt.Parts.ShouldBe([3, 4], ignoreOrder: true);
            ArrayMesh mesh = sculpt.Commit().Value;
            mesh.GetSurfaceCount().ShouldBe(1);
            probe.Winding(mesh).ShouldBe(usual, 0.001f);
            probe.Outward(mesh).ShouldBe(1, 0.001f);
            probe.Gaps(mesh).ShouldBe(0);
            probe.Holes(mesh).Share.ShouldBe(0);
            mesh.GetAabb().Position.DistanceTo(new Vector3(-0.5f, 0, -0.5f)).ShouldBeLessThan(0.001f);
            mesh.GetAabb().End.DistanceTo(new Vector3(0.5f, 2, 0.5f)).ShouldBeLessThan(0.001f);
            Godot.Collections.Array arrays = mesh.SurfaceGetArrays(0);
            Vector3[] corners = arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array();
            Vector3[] normals = arrays[(int)Mesh.ArrayType.Normal].AsVector3Array();
            Color[] colors = arrays[(int)Mesh.ArrayType.Color].AsColorArray();
            Vector2[] coords = arrays[(int)Mesh.ArrayType.TexUV].AsVector2Array();
            int[] bones = arrays[(int)Mesh.ArrayType.Bones].AsInt32Array();
            float[] weights = arrays[(int)Mesh.ArrayType.Weights].AsFloat32Array();
            corners.Length.ShouldBe((5 * 9) + 2);
            colors.ShouldAllBe(color => MathF.Abs(color.R - red.Gloss) < 0.005f && MathF.Abs(color.G - red.Shelter) < 0.005f && MathF.Abs(color.A - red.Glow) < 0.005f);
            coords.ShouldAllBe(coord => coord.X > 0 && coord.X < 1 && coord.Y > 0 && coord.Y < 1);
            coords.ShouldContain(coord => coord.DistanceTo(sculpt.Canvas.Coord(sheet, sheet.Place(0.25f, 0.5f))) < 0.001f);

            for (int corner = 0; corner < corners.Length; corner++)
            {
                bones[corner * 4].ShouldBe(corners[corner].Y < 0.8f ? 3 : 4, $"corner {corner}");
                weights[corner * 4].ShouldBe(1, 0.001f);
                weights[(corner * 4) + 1].ShouldBe(0);

                // Both edges of the seam behind are lit as one surface.
                for (int other = 0; other < corner; other++)
                {
                    if (corners[corner].DistanceTo(corners[other]) < 0.0001f)
                    {
                        normals[corner].DistanceTo(normals[other]).ShouldBeLessThan(0.001f, $"corners {corner} and {other}");
                    }
                }
            }

            // What looks up is lighter than the front of an upright surface, and its sides and whatever looks down are darker.
            float over = Form(colors, corners, new Vector3(0, 2, 0));
            float front = Form(colors, corners, new Vector3(0, 1, 0.5f));
            float side = Form(colors, corners, new Vector3(0.5f, 1, 0));
            float under = Form(colors, corners, Vector3.Zero);
            front.ShouldBe(0.5f, 0.005f);
            over.ShouldBeGreaterThan(front + 0.02f);
            side.ShouldBeLessThan(front - 0.05f);
            under.ShouldBeLessThan(front - 0.05f);
        }

        // Cloth with a thickness has an inner wall that faces the other way, in a paint of its own, and rims that close it.
        Sculpt walled = new(new Canvas(256));
        Sheet cloth = walled.Wrap(new Shell(post, 0, 1, 4, 8, red) { Thickness = 0.1f, Lining = blue });
        walled.Triangles.ShouldBe((4 * 8 * 2 * 2) + (8 * 2 * 2));
        ArrayMesh tube = walled.Commit().Value;
        probe.Winding(tube).ShouldBe(usual, 0.001f);
        probe.Outward(tube).ShouldBe(0.6f, 0.01f);
        probe.Holes(tube).Share.ShouldBe(0);
        walled.Canvas.Sheets.ShouldBe([walled.Swatch(blue), cloth], ignoreOrder: true);
        Color[] walls = paints.Seen(tube, walled.Canvas.Develop().Texture);
        walls.Count(color => color.B > color.R).ShouldBe(5 * 9);
        tube.GetAabb().Size.X.ShouldBe(1, 0.001f);

        // A surface that does not go all the way around is closed along its edges too, and lined in a darker tone of its own paint.
        Sculpt open = new(new Canvas(256));
        open.Wrap(new Shell(post, 0, 1, 2, 4, red) { Span = _ => (0, 0.5f), Thickness = 0.05f });
        open.Triangles.ShouldBe((2 * 4 * 2 * 2) + (4 * 2 * 2) + (2 * 2 * 2));
        ArrayMesh half = open.Commit().Value;
        half.GetAabb().Position.X.ShouldBe(0, 0.001f);
        half.GetAabb().End.X.ShouldBe(0.5f, 0.001f);
        probe.Gaps(half).ShouldBe(0);
        Color[] sides = paints.Seen(half, open.Canvas.Develop().Texture);
        sides.Min(color => color.R).ShouldBeLessThan(red.Color.R * 0.82f);
        sides.Max(color => color.R).ShouldBe(red.Color.R, 0.06f);
        Sculpt bare = new(new Canvas(256));
        bare.Wrap(new Shell(post, 0, 1, 2, 4, red) { Span = _ => (0, 0.5f) });
        bare.Triangles.ShouldBe(2 * 4 * 2);
        ArrayMesh thin = bare.Commit().Value;
        thin.SurfaceGetArrays(0)[(int)Mesh.ArrayType.Vertex].AsVector3Array().Length.ShouldBe(3 * 5);
        probe.Holes(thin).Share.ShouldBeGreaterThan(0.5f);

        // How even the rows are, how much light a place is given, where the picture of a face is laid on and which way the light is to find the surface can be said for every place.
        Sculpt told = new(new Canvas(256));
        told.Wrap(new Shell(post, 0, 1, 2, 4, red) { IsClosedAtStart = true, IsClosedAtEnd = true, Rows = share => share * share, Columns = share => share, Light = (along, _) => along, Feature = (along, turn) => new Vector2(turn, along), Facing = (_, _) => Vector3.Back });
        Godot.Collections.Array data = told.Commit().Value.SurfaceGetArrays(0);
        Vector3[] places = data[(int)Mesh.ArrayType.Vertex].AsVector3Array();
        Vector3[] facings = data[(int)Mesh.ArrayType.Normal].AsVector3Array();
        Color[] lights = data[(int)Mesh.ArrayType.Color].AsColorArray();
        data[(int)Mesh.ArrayType.TexUV2].AsVector2Array().ShouldContain(coord => coord.DistanceTo(new Vector2(0.25f, 0.25f)) < 0.0001f);
        Form(lights, places, new Vector3(0, 0.5f, 0.5f)).ShouldBe(0.625f, 0.005f);
        Form(lights, places, new Vector3(0, 2, 0.5f)).ShouldBe(1, 0.005f);

        for (int corner = 0; corner < places.Length; corner++)
        {
            bool isMiddle = MathF.Abs(places[corner].X) + MathF.Abs(places[corner].Z) < 0.0001f;
            Vector3 lit = !isMiddle ? Vector3.Back : places[corner].Y > 1 ? Vector3.Up : Vector3.Down;
            facings[corner].Dot(lit).ShouldBeGreaterThan(0.999f, $"corner {corner}");
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Faces put together by hand share their corners, and a body whose corners each follow a single bone falls into one rigid part for each of them.</summary>
    [Test]
    public void CornersAreSharedByFaces()
    {
        Sculpt sculpt = new(new Canvas(64));
        Sheet sheet = sculpt.Swatch(red);
        sculpt.Swatch(red).ShouldBeSameAs(sheet);
        sculpt.Swatch(blue).ShouldNotBeSameAs(sheet);
        Bind bend = Bind.To(0).Mix(Bind.To(2), 0.25f);
        int a = sculpt.Add(new Corner(Vector3.Zero, Bind.To(0), sheet, Vector2.Zero) { Light = -0.5f });
        int b = sculpt.Add(new Corner(new Vector3(1, 0, 0), Bind.To(0), sheet, Vector2.Right));
        int c = sculpt.Add(new Corner(new Vector3(1, 0, 1), bend, sheet, Vector2.One) { Feature = new Vector2(0.3f, 0.6f) });
        int d = sculpt.Add(new Corner(new Vector3(0, 0, 1), Bind.To(0), sheet, Vector2.Down) { Facing = Vector3.Right });
        new[] { a, b, c, d }.ShouldBe([0, 1, 2, 3]);
        sculpt.Quad(a, b, c, d);
        sculpt.Triangle(a, b, c);
        sculpt.Triangles.ShouldBe(3);
        sculpt.Parts.ShouldBeEmpty();
        Godot.Collections.Array arrays = sculpt.Commit().Value.SurfaceGetArrays(0);
        Vector3[] normals = arrays[(int)Mesh.ArrayType.Normal].AsVector3Array();
        Color[] colors = arrays[(int)Mesh.ArrayType.Color].AsColorArray();
        int[] bones = arrays[(int)Mesh.ArrayType.Bones].AsInt32Array();
        float[] weights = arrays[(int)Mesh.ArrayType.Weights].AsFloat32Array();
        arrays[(int)Mesh.ArrayType.Vertex].AsVector3Array().Length.ShouldBe(4);
        arrays[(int)Mesh.ArrayType.Index].AsInt32Array().ShouldBe([0, 1, 2, 0, 2, 3, 0, 1, 2]);
        arrays[(int)Mesh.ArrayType.TexUV2].AsVector2Array()[2].DistanceTo(new Vector2(0.3f, 0.6f)).ShouldBeLessThan(0.0001f);
        normals.Take(3).ShouldAllBe(normal => normal.Dot(Vector3.Up) > 0.999f);
        normals[3].Dot(Vector3.Right).ShouldBeGreaterThan(0.999f);
        colors[0].B.ShouldBeLessThan(colors[1].B - 0.2f);
        bones[c * 4].ShouldBe(0);
        weights[c * 4].ShouldBe(0.75f, 0.001f);
        bones[(c * 4) + 1].ShouldBe(2);
        weights[(c * 4) + 1].ShouldBe(0.25f, 0.001f);

        Sculpt toy = new(new Canvas(64));
        toy.Ball(red, Bind.To(0), Vector3.Zero, Vector3.One * 0.5f, null, 24);
        toy.Ball(blue, Bind.To(5), new Vector3(3, 0, 0), Vector3.One * 0.25f, null, 24);
        toy.Parts.ShouldBe([0, 5]);
        ArrayMesh first = toy.Commit(0).Value;
        ArrayMesh second = toy.Commit(5).Value;
        first.GetAabb().End.X.ShouldBe(0.5f, 0.001f);
        second.GetAabb().Position.X.ShouldBe(2.75f, 0.001f);
        (first.SurfaceGetArrays(0)[(int)Mesh.ArrayType.Index].AsInt32Array().Length + second.SurfaceGetArrays(0)[(int)Mesh.ArrayType.Index].AsInt32Array().Length).ShouldBe(toy.Triangles * 3);
        second.SurfaceGetArrays(0)[(int)Mesh.ArrayType.Bones].VariantType.ShouldBe(Variant.Type.Nil);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>Every tail has bones of its own after those of the skeleton: it starts between the bone it hangs on and its own first one, and passes from each of its bones to the next.</summary>
    [Test]
    public void TailsHaveBonesOfTheirOwn()
    {
        Sculpt sculpt = new(new Canvas(64));
        sculpt.Chains.ShouldBeEmpty();
        Vector3[] joints = [new(0, 2, 0), new(0, 1.8f, 0), new(0, 1.6f, 0), new(0, 1.4f, 0)];
        Func<float, Bind> first = sculpt.Tail(BodyBone.Head, joints, 0.5f, 0.3f, 0.2f);
        Func<float, Bind> second = sculpt.Tail(BodyBone.Hips, [Vector3.Zero, Vector3.Down]);
        sculpt.Chains.Count.ShouldBe(2);
        sculpt.Chains[0].ShouldBe(new SpringChain(BodyBone.Head, joints, 0.5f, 0.3f, 0.2f));
        sculpt.Chains[1].Root.ShouldBe(BodyBone.Hips);
        sculpt.Chains[1].Stiffness.ShouldBeGreaterThan(0);
        int tail = BodyRig.Count;
        first(0).ShouldBe(Bind.To(BodyBone.Head).Mix(Bind.To(tail), 0.5f));
        first(0).FirstShare.ShouldBe(0.5f, 0.001f);
        first(0).Second.ShouldBe(tail);
        first(-1).ShouldBe(first(0));
        first(0.5f / 3).ShouldBe(Bind.To(tail));
        first(0.99f / 3).First.ShouldBe(tail);
        first(0.99f / 3).Second.ShouldBe(tail + 1);
        first(1.01f / 3).First.ShouldBe(tail + 1);
        first(1.01f / 3).Second.ShouldBe(tail);
        first(1.5f / 3).ShouldBe(Bind.To(tail + 1));
        first(1).ShouldBe(Bind.To(tail + 2));
        first(7).ShouldBe(Bind.To(tail + 2));
        second(1).ShouldBe(Bind.To(tail + 3));
        second(0).First.ShouldBe((int)BodyBone.Hips);
        second(0).Second.ShouldBe(tail + 3);
    }

    /// <summary>Balls, turned solids, horns and hoops are as large as they were asked for, closed all around and wound the way the engine's own shapes are.</summary>
    [Test]
    public void ShapesAreClosed()
    {
        float usual = probe.Winding(new BoxMesh());
        Vector3[] way = [new(0.1f, 0, 0), new(0.3f, 0.2f, 0), new(0.4f, 0.6f, 0)];
        (string Name, Action<Sculpt> Build, Vector3 Low, Vector3 High)[] shapes =
        [
            ("ball", sculpt => sculpt.Ball(red, default, new Vector3(1, 2, 3), new Vector3(0.3f, 0.5f, 0.4f), null, 24), new Vector3(0.7f, 1.5f, 2.6f), new Vector3(1.3f, 2.5f, 3.4f)),
            ("turned ball", sculpt => sculpt.Ball(red, default, Vector3.Zero, new Vector3(0.2f, 0.6f, 0.2f), new Basis(Vector3.Back, MathF.PI / 2), 24), new Vector3(-0.6f, -0.2f, -0.2f), new Vector3(0.6f, 0.2f, 0.2f)),
            ("turned solid", sculpt => sculpt.Turned(red, default, Vector3.Zero, new Vector3(0, 1, 0), new Profile((0, 0.3f), (1, 0.3f)), null, 0.5f, 6, 32), new Vector3(-0.3f, 0, -0.15f), new Vector3(0.3f, 1, 0.15f)),
            ("horn", sculpt => sculpt.Horn(red, default, way, new Profile((0, 0.05f), (1, 0.001f)), null, 1, 14, 16), new Vector3(0.05f, -0.05f, -0.05f), new Vector3(0.402f, 0.602f, 0.05f)),
            ("hoop", sculpt => sculpt.Hoop(red, default, new Vector3(0, 1, 0), Vector3.Up, 0.5f, 0.1f, 2, 48, 16), new Vector3(-0.6f, 0.8f, -0.6f), new Vector3(0.6f, 1.2f, 0.6f)),
            ("upright hoop", sculpt => sculpt.Hoop(red, default, Vector3.Zero, Vector3.Back, 0.5f, 0.1f, 1, 48, 16), new Vector3(-0.6f, -0.6f, -0.1f), new Vector3(0.6f, 0.6f, 0.1f))
        ];

        foreach ((string name, Action<Sculpt> build, Vector3 low, Vector3 high) in shapes)
        {
            Sculpt sculpt = new(new Canvas(128));
            build(sculpt);
            ArrayMesh mesh = sculpt.Commit(0).Value;
            probe.Winding(mesh).ShouldBe(usual, 0.02f, name);
            probe.Gaps(mesh).ShouldBe(0, name);
            probe.Holes(mesh).Share.ShouldBeLessThan(0.0005f, name);
            mesh.GetAabb().Position.DistanceTo(low).ShouldBeLessThan(0.03f, name);
            mesh.GetAabb().End.DistanceTo(high).ShouldBeLessThan(0.03f, name);
        }

        // A pair shares one sheet, so that it is painted only once.
        Sculpt pair = new(new Canvas(128));
        Sheet horn = pair.Horn(red, default, way, new Profile((0, 0.05f), (1, 0.001f)));
        pair.Horn(red, default, [.. way.Select(point => point with { X = -point.X })], new Profile((0, 0.05f), (1, 0.001f)), sheet: horn).ShouldBeSameAs(horn);
        pair.Canvas.Sheets.Count(sheet => sheet == horn).ShouldBe(1);
        watch.Found.ShouldBeEmpty();
    }

    /// <summary>
    /// A canvas gives every sheet a place of its own, all in the same scale and as large as there is room for. It does so by itself once
    /// the first place is asked for, and takes no more sheets from then on.
    /// </summary>
    [Test]
    public void EverySheetHasAPlace()
    {
        Canvas canvas = new(256);
        canvas.Size.ShouldBe(256);
        (float Wide, float Tall)[] sizes = [(0.4f, 0.8f), (1, 0.3f), (0.2f, 0.2f), (0.6f, 0.6f), (0.05f, 0.9f), (0.3f, 0.1f), (0.8f, 0.4f), (0.02f, 0.02f)];
        Sheet[] sheets = [.. sizes.Select(size => canvas.Add(Flat(gray, size.Wide, size.Tall)))];
        Sheet fine = canvas.Add(new Sheet(gray, (0, 1), (0, 1), [0.1f], 0.1f, 2));
        canvas.Sheets.ShouldBe([.. sheets, fine]);
        Rect2[] places = [.. canvas.Sheets.Select(sheet => new Rect2(canvas.Coord(sheet, Vector2.Zero), Vector2.Zero).Expand(canvas.Coord(sheet, Vector2.One)))];
        places.ShouldAllBe(place => place.Position.X > 0 && place.Position.Y > 0 && place.End.X < 1 && place.End.Y < 1);

        for (int one = 0; one < places.Length; one++)
        {
            float fineness = canvas.Sheets[one].Fineness;
            (places[one].Size.X * 256 / canvas.Sheets[one].Size.X).ShouldBe(canvas.Scale * fineness, (canvas.Scale * 0.02f) + (2 / canvas.Sheets[one].Size.X), $"sheet {one}");

            for (int other = 0; other < one; other++)
            {
                places[one].Grow(3f / 256).Intersects(places[other].Grow(3f / 256)).ShouldBeFalse($"sheets {one} and {other}");
            }
        }

        places.Sum(place => place.Area).ShouldBeGreaterThan(0.4f);
        Should.Throw<InvalidOperationException>(() => canvas.Add(Flat(gray, 0.1f, 0.1f)));

        // Small things are not blown up beyond what anybody could see, and many are made as small as it takes.
        Canvas roomy = new(256);
        roomy.Add(Flat(gray, 0.01f, 0.01f));
        roomy.Scale.ShouldBe(1000, 1);
        Canvas crowded = new(128);
        Sheet[] crowd = [.. Enumerable.Range(0, 60).Select(_ => crowded.Add(Flat(gray, 1, 1)))];
        crowded.Scale.ShouldBeInRange(1, 128 / 7f);
        crowd.Select(sheet => crowded.Coord(sheet, Vector2.Zero)).Distinct().Count().ShouldBe(60);
    }

    /// <summary>What is painted onto a sheet is where it was put, across the seam of a surface that goes all the way around as well, over what was painted before and with the share a form colors it with.</summary>
    [Test]
    public void PaintIsWhereItWasPut()
    {
        Sheet Around(Action<Sheet> work)
        {
            Sheet sheet = new(gray, (-0.5f, 0.5f), (0, 1), [1, 1], 1) { Unevenness = 0 };
            work(sheet);
            return sheet;
        }

        Color Seen(Sheet sheet, float turn, float along)
            => paints.On(sheet, sheet.Place(turn, along));

        Paint flaring = blue with { Flare = 1 };
        Sheet band = Around(sheet => sheet.Band(flaring, 0.4f, 0.6f));
        paints.Near(Seen(band, 0, 0.2f), gray.Color).ShouldBeTrue();
        paints.Near(Seen(band, 0, 0.5f), blue.Color).ShouldBeTrue();
        paints.Near(Seen(band, 0.4f, 0.8f), gray.Color).ShouldBeTrue();
        Seen(band, 0, 0.5f).A.ShouldBe(1, 0.01f);
        Seen(band, 0, 0.2f).A.ShouldBe(0, 0.01f);

        // The softer its edge, the further paint fades into what is underneath.
        Sheet soft = Around(sheet => sheet.Band(blue, 0.4f, 0.6f, 0.2f));
        Seen(soft, 0, 0.4f).B.ShouldBeInRange(0.55f, 0.72f);
        paints.Near(Seen(soft, 0, 0.5f), blue.Color).ShouldBeTrue();

        // Something behind lies on both edges of the seam, and nothing in front.
        Sheet behind = Around(sheet => sheet.Stud(blue, 0.5f, new Vector2(0, 0.5f), 0.08f));

        foreach ((float turn, bool isBlue) in new[] { (0.47f, true), (-0.47f, true), (0.35f, false), (-0.35f, false), (0, false) })
        {
            (Seen(behind, turn, 0.5f).B > Seen(behind, turn, 0.5f).R + 0.2f).ShouldBe(isBlue, $"at {turn}");
        }

        Sheet area = Around(sheet => sheet.Area(blue, 0.1f, [new(-0.1f, 0.3f), new(0.1f, 0.3f), new(0.1f, 0.7f), new(-0.1f, 0.7f)]).Line(red, 0.1f, 0.04f, [new(-0.3f, 0.5f), new(0.3f, 0.5f)], false));
        paints.Near(Seen(area, 0.1f, 0.4f), blue.Color).ShouldBeTrue();
        paints.Near(Seen(area, 0.1f, 0.5f), red.Color).ShouldBeTrue();
        paints.Near(Seen(area, 0.35f, 0.5f), red.Color).ShouldBeTrue();
        paints.Near(Seen(area, 0.25f, 0.4f), gray.Color).ShouldBeTrue();
        paints.Near(Seen(area, 0.1f, 0.8f), gray.Color).ShouldBeTrue();
        paints.Near(Seen(area, 0.45f, 0.5f), gray.Color).ShouldBeTrue();

        // Light and shade lie over the paint, and what is painted on top of them covers most of them.
        Sheet dabbed = Around(sheet => sheet.Dab(0.8f, 0, new Vector2(-0.25f, 0.5f), new Vector2(0.15f, 0.2f)).Dab(-0.8f, 0, new Vector2(0.25f, 0.5f), new Vector2(0.15f, 0.2f)));
        Seen(dabbed, -0.25f, 0.5f).Luminance.ShouldBeGreaterThan(0.6f);
        Seen(dabbed, 0.25f, 0.5f).Luminance.ShouldBeLessThan(0.35f);
        paints.Near(Seen(dabbed, 0, 0.5f), gray.Color).ShouldBeTrue();
        Sheet covered = Around(sheet => sheet.Dab(-1, 0, new Vector2(0, 0.5f), new Vector2(0.2f, 0.2f)).Band(gray, 0, 1));
        Seen(covered, 0, 0.5f).Luminance.ShouldBeInRange(0.3f, 0.48f);

        // Borders follow the edges they are asked for, also those of cloth that stands open.
        Sheet hem = Around(sheet => sheet.Trim(blue, 0.1f, Edges.Start));
        (Seen(hem, 0, 0.05f).B > 0.6f).ShouldBeTrue();
        paints.Near(Seen(hem, 0, 0.5f), gray.Color).ShouldBeTrue();
        paints.Near(Seen(hem, 0, 0.95f), gray.Color).ShouldBeTrue();
        Sheet coat = new Sheet(gray, (0, 1), (0, 1), [1, 1], 1, 1, along => (0.2f + (0.1f * along), 0.9f)) { Unevenness = 0 }.Trim(blue, 0.1f, Edges.Sides | Edges.End);
        coat.Inside(0.5f, 0.5f, Edges.Sides).ShouldBe(0.25f, 0.001f);
        coat.Inside(0.5f, 0.5f, Edges.All).ShouldBe(0.25f, 0.001f);
        coat.Inside(0.5f, 0.1f, Edges.Start).ShouldBe(0.1f, 0.001f);
        coat.Inside(0.5f, 0.5f, Edges.None).ShouldBe(float.MaxValue);
        (Seen(coat, 0.3f, 0.5f).B > 0.6f).ShouldBeTrue();
        (Seen(coat, 0.85f, 0.5f).B > 0.6f).ShouldBeTrue();
        (Seen(coat, 0.6f, 0.95f).B > 0.6f).ShouldBeTrue();
        paints.Near(Seen(coat, 0.6f, 0.5f), gray.Color).ShouldBeTrue();
        paints.Near(Seen(coat, 0.6f, 0.05f), gray.Color).ShouldBeTrue();

        // A surface as wide as it is long at every place tells how far around it is where.
        Sheet cone = new(gray, (-0.5f, 0.5f), (2, 0), [1, 0.5f], 0.7f);
        cone.Girth(2).ShouldBe(1, 0.001f);
        cone.Girth(1).ShouldBe(0.75f, 0.001f);
        cone.Girth(-3).ShouldBe(0.5f, 0.001f);
        cone.Share(0.5f).ShouldBe(0.75f, 0.001f);
        cone.Size.DistanceTo(new Vector2(1, 1.4f)).ShouldBeLessThan(0.001f);
    }

    /// <summary>Whatever is sewn onto cloth or set into leather shows where it was put and leaves the rest of the sheet as it is.</summary>
    [Test]
    public void WhatIsSewnOnShowsWhereItIs()
    {
        Vector2 middle = new(0, 0.5f);
        Vector2[] line = [new(-0.05f, 0.45f), new(0.05f, 0.55f)];
        (string Name, Action<Sheet> Work, Rect2 Reach)[] works =
        [
            ("seam", sheet => sheet.Seam(0, line), new Rect2(-0.07f, 0.4f, 0.14f, 0.2f)),
            ("ring", sheet => sheet.Ring(0.5f), new Rect2(-0.5f, 0.45f, 1, 0.1f)),
            ("stitches", sheet => sheet.Stitches(blue, 0, 0.01f, line, false), new Rect2(-0.07f, 0.4f, 0.14f, 0.2f)),
            ("zip", sheet => sheet.Zip(blue, red, 0, line), new Rect2(-0.08f, 0.4f, 0.16f, 0.2f)),
            ("pocket", sheet => sheet.Pocket(0, middle, new Vector2(0.1f, 0.1f)), new Rect2(-0.08f, 0.4f, 0.16f, 0.2f)),
            ("pocket with a flap", sheet => sheet.Pocket(0, middle, new Vector2(0.1f, 0.1f), blue), new Rect2(-0.08f, 0.4f, 0.16f, 0.2f)),
            ("stud", sheet => sheet.Stud(blue, 0, middle, 0.02f), new Rect2(-0.05f, 0.45f, 0.1f, 0.1f)),
            ("buckle", sheet => sheet.Buckle(blue, 0, middle, new Vector2(0.08f, 0.06f)), new Rect2(-0.09f, 0.4f, 0.18f, 0.2f)),
            ("laces", sheet => sheet.Laces(blue, red, 0, new Vector2(0.03f, 0.42f), new Vector2(0.03f, 0.58f), 3), new Rect2(-0.06f, 0.38f, 0.12f, 0.24f)),
            ("ribs", sheet => sheet.Ribs(0.4f, 0.6f), new Rect2(-0.5f, 0.39f, 1, 0.22f)),
            ("gathers", sheet => sheet.Gathers(0.4f, 0.6f), new Rect2(-0.5f, 0.39f, 1, 0.22f)),
            ("chevrons", sheet => sheet.Chevrons(blue, 0, middle, 0.1f), new Rect2(-0.08f, 0.4f, 0.16f, 0.2f)),
            ("shadow", sheet => sheet.Shadow(0.4f, 0.6f), new Rect2(-0.5f, 0.39f, 1, 0.22f)),
            ("fold", sheet => sheet.Crease(0, line[0], line[1], 0.01f, 0.8f, 0.01f), new Rect2(-0.09f, 0.4f, 0.18f, 0.2f)),
            ("folds", sheet => sheet.Rumple(0, middle, new Vector2(0.03f, 0.04f), 4, 0.06f, 0.2f, 0.8f), new Rect2(-0.13f, 0.36f, 0.26f, 0.28f)),
            ("quilt", sheet => sheet.Quilt(), new Rect2(-0.5f, 0, 1, 1)),
            ("polish", sheet => sheet.Polish(), new Rect2(-0.5f, 0, 1, 1)),
            ("bandage", sheet => sheet.Wound(), new Rect2(-0.5f, 0, 1, 1))
        ];

        // A sheet half a meter wide and tall, once as it is and once with something on it.
        Sheet Plain(Action<Sheet>? work)
        {
            Sheet sheet = new(gray, (-0.5f, 0.5f), (0, 1), [1, 1], 1) { Unevenness = 0 };
            work?.Invoke(sheet);
            return sheet;
        }

        Color[,] bare = paints.Whole(Plain(null));

        foreach ((string name, Action<Sheet> work, Rect2 reach) in works)
        {
            Color[,] sewn = paints.Whole(Plain(work));
            int columns = sewn.GetLength(0);
            int rows = sewn.GetLength(1);
            int inside = 0;
            int outside = 0;

            for (int column = 0; column < columns; column++)
            {
                for (int row = 0; row < rows; row++)
                {
                    if (!paints.Near(sewn[column, row], bare[column, row]))
                    {
                        bool isWithin = reach.Grow(0.004f).HasPoint(new Vector2(((column + 0.5f) / columns) - 0.5f, (row + 0.5f) / rows));
                        inside += isWithin ? 1 : 0;
                        outside += isWithin ? 0 : 1;
                    }
                }
            }

            inside.ShouldBeGreaterThan(30, name);
            outside.ShouldBe(0, name);
        }

        // Teeth sit along the edges at which the cloth stands open.
        Sheet open = new Sheet(gray, (0, 1), (0, 1), [1, 1], 1, 1, _ => (0.2f, 0.8f)) { Unevenness = 0 }.Teeth(blue, red, 0.1f);
        Color[,] toothed = paints.Whole(open);
        Color Tooth(float turn, float along)
        {
            Vector2 spot = open.Place(turn, along);
            return toothed[(int)(spot.X * toothed.GetLength(0)), (int)(spot.Y * toothed.GetLength(1))];
        }

        Enumerable.Range(0, 200).Count(step => Tooth(0.24f, 0.3f + (step * 0.002f)) is { } color && color.B > color.R).ShouldBeInRange(60, 160);
        paints.Near(Tooth(0.5f, 0.5f), gray.Color).ShouldBeTrue();

        // Folds side by side differ from each other, and paint that lies unevenly is not of one tone.
        Sheet uneven = new(gray, (-0.5f, 0.5f), (0, 1), [1, 1], 1);
        Color[,] rough = paints.Whole(uneven);
        rough.Cast<Color>().Distinct().Count().ShouldBeGreaterThan(8);
        rough.Cast<Color>().Average(color => color.Luminance).ShouldBe(gray.Color.Luminance, 0.02f);
    }

    /// <summary>A line on a sheet knows how long it is, where on it the nearest place to a point is and on which side the point lies, and a closed one what is inside.</summary>
    [Test]
    public void ALineKnowsWhatIsBesideIt()
    {
        Track straight = new([new(0, 0), new(1, 0), new(1, 2)]);
        straight.Length.ShouldBe(3, 0.0001f);
        straight.Reach.ShouldBe(new Rect2(0, 0, 1, 2));
        straight.Nearest(0.4f, 0.3f).ShouldBe((0.3f, 0.4f));
        straight.Nearest(0.4f, -0.3f).ShouldBe((-0.3f, 0.4f));
        straight.Nearest(1.5f, 1).Along.ShouldBe(2, 0.0001f);
        straight.Nearest(1.5f, 1).Aside.ShouldBe(-0.5f, 0.0001f);
        straight.Nearest(1, 5).ShouldBe((3, 3));
        new Track([new(0, 0), new(0, 0), new(0, 1)]).Nearest(0.5f, 0.5f).Along.ShouldBe(0.5f, 0.0001f);

        // One that is rounded still goes through its points, but not straight from one to the next.
        Vector2[] points = [new(0, 0), new(1, 1), new(2, 0), new(3, 1)];
        Track round = new(points, true);
        points.ShouldAllBe(point => MathF.Abs(round.Nearest(point.X, point.Y).Aside) < 0.0001f);
        round.Length.ShouldBeGreaterThan(new Track(points).Length);
        MathF.Abs(round.Nearest(1.5f, 0.5f).Aside).ShouldBeLessThan(0.05f);
        new Track([new(0, 0), new(1, 0)], true).Length.ShouldBe(1, 0.0001f);

        Track square = new([new(0, 0), new(2, 0), new(2, 2), new(0, 2)], false, true);
        square.Length.ShouldBe(8, 0.0001f);
        square.Depth(1, 1).ShouldBe(1, 0.0001f);
        square.Depth(0.25f, 1).ShouldBe(0.25f, 0.0001f);
        square.Depth(-0.5f, 1).ShouldBe(-0.5f, 0.0001f);
        square.Depth(3, 3).ShouldBe(-MathF.Sqrt(2), 0.0001f);
        Track oval = new([new(0, 0), new(2, 0), new(2, 2), new(0, 2)], true, true);
        oval.Depth(1, 1).ShouldBeGreaterThan(1.1f);
        oval.Reach.Position.Y.ShouldBeLessThan(-0.1f);
    }

    /// <summary>Chance spread over a plane is the same whenever it is asked for, changes gently and leans to neither side, and a die falls the same way for the same throw.</summary>
    [Test]
    public void ChanceIsTheSameEveryTime()
    {
        Grain one = new();
        Grain other = new();
        float sum = 0;
        float widest = 0;

        for (int step = 0; step < 4000; step++)
        {
            (float x, float y) = ((step % 80 * 0.37f) - 11, (step / 80 * 0.41f) - 7);
            float at = one.At(x, y);
            other.At(x, y).ShouldBe(at);
            at.ShouldBeInRange(-1, 1);
            MathF.Abs(one.At(x + 0.01f, y) - at).ShouldBeLessThan(0.05f);
            sum += at;
            widest = MathF.Max(widest, MathF.Abs(at));
        }

        (sum / 4000).ShouldBe(0, 0.06f);
        widest.ShouldBeGreaterThan(0.7f);
        float[] rolls = [.. Enumerable.Range(0, 500).Select(one.Roll)];
        rolls.ShouldBe(Enumerable.Range(0, 500).Select(other.Roll));
        rolls.ShouldAllBe(roll => roll >= 0 && roll <= 1);
        rolls.Average().ShouldBe(0.5f, 0.05f);
        rolls.Distinct().Count().ShouldBeGreaterThan(490);
    }

    /// <summary>A picture is shown from afar by smaller copies of itself, each pixel of which is the middle of the four it stands for.</summary>
    [Test]
    public void PicturesHaveSmallerCopies()
    {
        byte[] pixels = new byte[4 * 4 * 4];

        for (int at = 0; at < pixels.Length; at++)
        {
            pixels[at] = (byte)(at * 3 % 251);
        }

        Picture picture = new(4, pixels);
        picture.Texture.ShouldBeSameAs(picture.Texture);
        Image image = picture.Texture.GetImage();
        image.GetWidth().ShouldBe(4);
        image.GetFormat().ShouldBe(Image.Format.Rgba8);
        image.HasMipmaps().ShouldBeTrue();
        byte[] data = image.GetData();
        data.Length.ShouldBe((16 + 4 + 1) * 4);
        data[..pixels.Length].ShouldBe(pixels);

        for (int channel = 0; channel < 4; channel++)
        {
            int corner = (pixels[channel] + pixels[channel + 4] + pixels[channel + 16] + pixels[channel + 20] + 2) / 4;
            data[64 + channel].ShouldBe((byte)corner);
            int last = (data[64 + channel] + data[68 + channel] + data[72 + channel] + data[76 + channel] + 2) / 4;
            data[80 + channel].ShouldBe((byte)last);
        }

        watch.Found.ShouldBeEmpty();
    }

    /// <summary>What is ordered ahead of time is made beside the game, once, however often it is asked for, and whoever needs it before it is ready waits. Never more is at work at once than leaves half of the processor to the game.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task WorkIsDoneBesideTheGame()
    {
        int game = System.Environment.CurrentManagedThreadId;
        int made = 0;
        int worker = 0;
        using ManualResetEventSlim begun = new();
        using ManualResetEventSlim gate = new();
        Order<string> order = new(() =>
        {
            begun.Set();
            gate.Wait();
            worker = System.Environment.CurrentManagedThreadId;
            Interlocked.Increment(ref made);
            return "done";
        });
        order.IsReady.ShouldBeFalse();
        order.Start();
        order.Start();
        begun.Wait();
        order.IsReady.ShouldBeFalse();
        gate.Set();
        order.Value.ShouldBe("done");
        order.IsReady.ShouldBeTrue();
        order.Start();
        order.Value.ShouldBe("done");
        made.ShouldBe(1);
        worker.ShouldNotBe(game);

        // Without having been ordered ahead of time it is made on the spot.
        int spot = 0;
        Order<int> late = new(() => spot = System.Environment.CurrentManagedThreadId);
        late.IsReady.ShouldBeFalse();
        late.Value.ShouldBe(game);
        spot.ShouldBe(game);
        late.IsReady.ShouldBeTrue();

        int working = 0;
        int most = 0;
        Order<int>[] orders = [.. Enumerable.Range(0, System.Environment.ProcessorCount * 3).Select(number => new Order<int>(() =>
        {
            int now = Interlocked.Increment(ref working);

            for (int seen = most; now > seen; seen = most)
            {
                Interlocked.CompareExchange(ref most, now, seen);
            }

            Thread.Sleep(5);
            Interlocked.Decrement(ref working);
            return number;
        }))];

        foreach (Order<int> item in orders)
        {
            item.Start();
        }

        for (int wait = 0; wait < 400 && orders.Any(item => !item.IsReady); wait++)
        {
            await Task.Delay(10);
        }

        orders.Select(item => item.Value).ShouldBe(Enumerable.Range(0, orders.Length));
        most.ShouldBeInRange(1, Math.Max(System.Environment.ProcessorCount / 2, 1));
    }

    /// <summary>What somebody waits for is made before what was only ordered ahead of time, in the order it was asked for.</summary>
    [Test]
    public void WhatIsAwaitedIsMadeFirst()
    {
        Crew crew = new(1);
        ConcurrentQueue<int> done = [];
        using ManualResetEventSlim begun = new();
        using ManualResetEventSlim gate = new();
        Task first = Hire(() =>
        {
            begun.Set();
            gate.Wait();
        }, false);
        begun.Wait();
        Task[] tasks = [.. new[] { (1, true), (2, true), (3, false), (4, false), (5, true) }.Select(job => Hire(() => done.Enqueue(job.Item1), job.Item2))];
        gate.Set();
        SpinWait.SpinUntil(() => first.IsCompleted && tasks.All(task => task.IsCompleted), 5000).ShouldBeTrue();
        done.ShouldBe([3, 4, 1, 2, 5]);

        Task Hire(Action work, bool isAhead)
            => Task.Factory.StartNew(work, CancellationToken.None, isAhead ? TaskCreationOptions.PreferFairness : TaskCreationOptions.None, crew);
    }

    /// <summary>
    /// A painted model is not built before it is needed or prepared. Every corner of it lies on the part of the picture that was painted
    /// for it, whether the model bends as a whole or falls into rigid parts.
    /// </summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task ModelsShowTheirPicture()
    {
        int built = 0;
        PaintedModel toy = new(
            sculpt =>
            {
                built++;
                sculpt.Ball(red, Bind.To(0), Vector3.Zero, Vector3.One * 0.4f);
                sculpt.Ball(blue, Bind.To(7), Vector3.Zero, Vector3.One * 0.2f);
            },
            128,
            picture => new ShaderMaterial { ResourceName = picture.GetWidth().ToString() });
        PaintedModel body = new(
            sculpt =>
            {
                Func<float, Bind> swing = sculpt.Tail(BodyBone.Head, [Vector3.Zero, Vector3.Down, Vector3.Down * 2]);
                sculpt.Wrap(new Shell(Limb.Path(along => Vector3.Down * along * 2, _ => 0.2f, swing, Vector3.Back), 0, 1, 12, 12, blue) { IsClosedAtStart = true, IsClosedAtEnd = true });
            },
            128,
            _ => new ShaderMaterial());
        toy.IsReady.ShouldBeFalse();
        built.ShouldBe(0);
        toy.Prepare();
        toy.Prepare();
        body.Prepare();

        for (int wait = 0; wait < 400 && !(toy.IsReady && body.IsReady); wait++)
        {
            await Task.Delay(10);
        }

        toy.IsReady.ShouldBeTrue();
        built.ShouldBe(1);
        toy.Material.ShouldBeSameAs(toy.Material);
        toy.Material.ResourceName.ShouldBe("128");
        toy.Chains.ShouldBeEmpty();
        toy.Part(0).ShouldBeSameAs(toy.Part());
        toy.Part(7).ShouldNotBeSameAs(toy.Part(0));
        Should.Throw<KeyNotFoundException>(() => toy.Part(3));
        paints.Seen(toy.Part(0), toy.Picture).ShouldAllBe(color => color.R > color.B * 2 && color.R > 0.3f);
        paints.Seen(toy.Part(7), toy.Picture).ShouldAllBe(color => color.B > color.R * 2 && color.B > 0.3f);
        body.Chains.Count.ShouldBe(1);
        paints.Seen(body.Part(), body.Picture).ShouldAllBe(color => color.B > color.R * 2 && color.B > 0.3f);
        built.ShouldBe(1);
        watch.Found.ShouldBeEmpty();
    }

    // A flat piece of cloth of a size in meters.
    private Sheet Flat(Paint paint, float wide, float tall)
        => new(paint, (0, 1), (0, 1), [wide], tall);

    // How much light its shape gives the corner of a mesh that is nearest to a place.
    private float Form(Color[] colors, Vector3[] corners, Vector3 place)
        => colors[Array.IndexOf(corners, corners.MinBy(corner => corner.DistanceTo(place)))].B;
}
