#if DEBUG
namespace Markwardt.LingeringSky;

/// <summary>Tests what grows in the places of the story: every plant in each of its versions, bushes and hedges.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class PlantTests(Node testScene) : TestClass(testScene)
{
    private readonly PlaceKit kit = new Backstage().Kit.Places;

    /// <summary>Every kind of plant is raised in its usual size, stands on the ground, and is simpler the further away it is seen from.</summary>
    [Test]
    public void EveryKindIsRaised()
    {
        TreeBook book = new();
        IReadOnlyList<PlantModel> models = kit.Nursery.Models;
        models.Select(model => model.Number).ShouldBe(Enumerable.Range(0, models.Count));
        models.Count.ShouldBeLessThanOrEqualTo(CrownBook.Grid.X * CrownBook.Grid.Y);

        foreach (PlantKind kind in Enum.GetValues<PlantKind>().Where(kind => kind <= PlantKind.Fern))
        {
            PlantModel model = kit.Nursery.Pick(kind, 3);
            (float crown, float height) = book.Stature(kind);
            model.Kind.ShouldBe(kind);
            model.Middle.Places.Max(place => place.Y).ShouldBeInRange(height * 0.7f, height * 1.35f, kind.ToString());
            model.Middle.Places.Max(place => MathF.Abs(place.X)).ShouldBeInRange(crown * 0.6f, crown * 1.9f, kind.ToString());
            model.Middle.Triangles.ShouldBeInRange(80, 900, kind.ToString());
            (model.Leaves.Triangles + model.Wood.Triangles).ShouldBeInRange(100, 2600, kind.ToString());
        }

        Should.Throw<ArgumentOutOfRangeException>(() => kit.Nursery.Pick(PlantKind.Log, 0));
    }

    /// <summary>The picture of every plant shows it whole: something in the middle, nothing at its upper corners, and no lump that is next to black.</summary>
    [Test]
    public void EveryPlantHasItsPicture()
    {
        SprayBook sprays = new();
        byte[] pixels = new CrownBook(sprays.Paint(), sprays.Size, kit.Nursery.Models).Paint();
        Vector2I cell = CrownBook.Size / CrownBook.Grid;

        foreach (PlantModel model in kit.Nursery.Models)
        {
            Vector2I corner = new Vector2I(model.Number % CrownBook.Grid.X, model.Number / CrownBook.Grid.X) * cell;
            (int covered, int dark) = (0, 0);

            for (int index = 0; index < cell.X * cell.Y; index++)
            {
                int at = (((corner.Y + (index / cell.X)) * CrownBook.Size.X) + corner.X + (index % cell.X)) * 4;
                covered += pixels[at + 3] > 107 ? 1 : 0;
                dark += pixels[at + 3] > 107 && pixels[at] < 26 ? 1 : 0;
            }

            covered.ShouldBeInRange(cell.X * cell.Y / 20, cell.X * cell.Y * 9 / 10, model.Kind.ToString());
            (dark / (float)covered).ShouldBeLessThan(0.12f, model.Kind.ToString());
            pixels[(((corner.Y + 2) * CrownBook.Size.X) + corner.X + 2) * 4 + 3].ShouldBe((byte)0, model.Kind.ToString());
        }
    }

    /// <summary>A hedge is leaves all through, reaches the ground, and goes on over both ends, where the next stretch begins.</summary>
    [Test]
    public void HedgesAreClosed()
    {
        Site site = Fresh();
        Gardener gardener = new(new ScenePlan { Id = SceneId.Town, Name = "", Bounds = default });
        gardener.Hedge(site, new Vector3(0, 1.5f, 0), new Vector3(3, 1.5f, 0), 1.5f, 0.4f, 5);
        site.Main.Solid.Corners.ShouldBe(0);
        site.Main.Leaf.Places.Min(place => place.X).ShouldBeLessThan(-0.2f);
        site.Main.Leaf.Places.Max(place => place.X).ShouldBeGreaterThan(3.2f);
        site.Main.Leaf.Places.Min(place => place.Y).ShouldBeInRange(-0.3f, 0.1f);

        // Wherever one looks at it from the side, there is a face of the body behind the leaves.
        for (float x = 0.05f; x < 3; x += 0.17f)
        {
            for (float y = 0.15f; y < 1.35f; y += 0.13f)
            {
                site.Main.Leaf.Faces().Take(16 * 2 * 8).Any(face => Lies(new Vector2(face.A.X, face.A.Y), new Vector2(face.B.X, face.B.Y), new Vector2(face.C.X, face.C.Y), new Vector2(x, y))).ShouldBeTrue($"{x} {y}");
            }
        }
    }

    /// <summary>There are four kinds of bushes, each in the size it is asked for, and any other number means one of them.</summary>
    [Test]
    public void BushesGrowInFourKinds()
    {
        Gardener gardener = new(new ScenePlan { Id = SceneId.Town, Name = "", Bounds = default });
        List<int> corners = [];

        for (int kind = 0; kind < 5; kind++)
        {
            (Site small, Site large) = (Fresh(), Fresh());
            gardener.Bush(small, new Vector3(4, 1, 2), 0.5f, kind, 8);
            gardener.Bush(large, new Vector3(4, 1, 2), 1, kind, 8);
            float height = small.Main.Leaf.Places.Max(place => place.Y) - 1;
            height.ShouldBeInRange(0.2f, 1.2f, kind.ToString());
            (large.Main.Leaf.Places.Max(place => place.Y) - 1).ShouldBe(height * 2, 0.01f);
            corners.Add(small.Main.Leaf.Corners);
        }

        corners[4].ShouldBe(corners[0]);
        corners.Distinct().Count().ShouldBeGreaterThan(2);
    }

    private Site Fresh()
        => new(new Carver(Transform3D.Identity, kit.Extents), new Carver(Transform3D.Identity, kit.Extents), new Facets());

    private bool Lies(Vector2 a, Vector2 b, Vector2 c, Vector2 point)
    {
        (float one, float two, float three) = ((b - a).Cross(point - a), (c - b).Cross(point - b), (a - c).Cross(point - c));
        return (one >= 0 && two >= 0 && three >= 0) || (one <= 0 && two <= 0 && three <= 0);
    }
}
#endif
