namespace Markwardt.LingeringSky;

/// <summary>The arenas battles are fought in, and who is against whom in them.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class ArenaTests(Node testScene) : TestClass(testScene)
{
    private readonly IGameContent content = TestWorld.Content;

    /// <summary>The arenas go from small to large. Their courts lie within them and apart from each other, all but the first, which has the middle to itself, and there are enough of them for the players an arena is meant for.</summary>
    [Test]
    public void TheArenasHoldTogether()
    {
        IReadOnlyList<ArenaDefinition> arenas = content.Arenas.All;
        arenas[^1].Room.ShouldBe(Tuning.MaxPlayers);
        arenas.Select(arena => arena.Name).ShouldBeUnique();

        foreach (ArenaDefinition arena in arenas)
        {
            content.Arenas.Find(arena.Scene).ShouldBe(arena);
            content.Places.Ground(arena.Scene).Radius.ShouldBe(arena.Radius, arena.Name);
            arena.Courts[0].Center.ShouldBe(Vector3.Zero, arena.Name);
            (arena.Courts.Count - 1).ShouldBeGreaterThanOrEqualTo(Math.Min(arena.Room / 4, 8), arena.Name);

            foreach (Court court in arena.Courts)
            {
                (court.Center.Length() + court.Radius).ShouldBeLessThanOrEqualTo(arena.Radius + 0.01f, arena.Name);
                court.Radius.ShouldBeGreaterThanOrEqualTo(9, arena.Name);
            }

            foreach ((Court court, Court other) in arena.Courts.Skip(1).SelectMany(court => arena.Courts.Skip(1).Where(other => other != court), (court, other) => (court, other)))
            {
                court.Center.DistanceTo(other.Center).ShouldBeGreaterThan(court.Radius + other.Radius, arena.Name);
            }
        }

        foreach ((ArenaDefinition arena, ArenaDefinition next) in arenas.Zip(arenas.Skip(1)))
        {
            next.Radius.ShouldBeGreaterThan(arena.Radius);
            next.Room.ShouldBeGreaterThan(arena.Room);
            next.Monsters.ShouldBeGreaterThan(arena.Monsters);
        }

        content.Arenas.Find(SceneId.Town).ShouldBeNull();
    }

    /// <summary>The arena grows with the players, and a larger one can be asked for but no smaller one than there is room for. Whoever stands outside when it shrinks is moved in.</summary>
    [Test]
    public void TheArenaFitsThePlayers()
    {
        foreach ((int players, int wanted, SceneId scene) in new[] { (1, 0, SceneId.Plaza), (8, 0, SceneId.Plaza), (9, 0, SceneId.Forecourt), (16, 0, SceneId.Forecourt), (17, 0, SceneId.GreatCourt), (32, 0, SceneId.GreatCourt), (2, 1, SceneId.Forecourt), (2, 2, SceneId.GreatCourt), (20, 1, SceneId.GreatCourt), (90, -4, SceneId.GreatCourt), (3, 70, SceneId.GreatCourt) })
        {
            content.Arenas.Pick(players, wanted).Scene.ShouldBe(scene);
        }

        TestWorld test = new(false);
        Player leader = test.Join();
        test.Run(2);
        test.World.Scene.ShouldBe(SceneId.Plaza);
        test.World.Director.Obey(leader, RequestKind.Arena, 2);
        test.Run(2);
        test.World.Scene.ShouldBe(SceneId.GreatCourt);
        leader.State.Scene.ShouldBe(SceneId.GreatCourt);
        test.Place(leader, new Vector3(30, 0, 0));
        test.Run(2);
        leader.State.Position.X.ShouldBe(30);
        test.World.Director.Obey(leader, RequestKind.Arena, 0);
        test.Run(2);
        leader.State.Scene.ShouldBe(SceneId.Plaza);
        Heading.Flat(leader.State.Position).Length().ShouldBeLessThan(Tuning.ArenaRadius);

        while (test.World.Players.Count < 32)
        {
            test.Join($"Player {test.World.Players.Count}");
        }

        test.Run(2);
        test.World.Scene.ShouldBe(SceneId.GreatCourt);
        test.World.Players.ShouldAllBe(player => player.State.Scene == SceneId.GreatCourt);
        test.World.Players.Select(player => player.State.Position).ShouldBeUnique();
        test.World.Enemies.Count(enemy => enemy.Definition.Kind == EnemyKind.Dummy).ShouldBe(6);

        // Once a battle has begun the arena stays, whoever leaves.
        test.World.Director.Start(leader.Id);

        while (test.World.Players.Count > 3)
        {
            test.World.Remove(test.World.Players[^1].Id);
        }

        test.Run(30);
        test.World.Scene.ShouldBe(SceneId.GreatCourt);
    }

    /// <summary>A court keeps whoever fights on it inside and leaves everything within alone.</summary>
    [Test]
    public void ACourtKeepsItsFighters()
    {
        Court court = new(new Vector2(10, -4), 6);
        court.Center.ShouldBe(new Vector3(10, 0, -4));
        Vector3 within = new(12, 3, -5);
        court.Keep(within, 0.4f).ShouldBe(within);
        Vector3 kept = court.Keep(new Vector3(30, 2, -4), 0.4f);
        kept.X.ShouldBe(15.6f, 0.001f);
        kept.Y.ShouldBe(2);
        kept.Z.ShouldBe(-4, 0.001f);
    }

    /// <summary>A side is sent as a single number. Only those of one ring and different teams are against each other.</summary>
    [Test]
    public void SidesAreToldApart()
    {
        foreach (Side side in new[] { default, new Side(0, 3), new Side(1, 0), new Side(1, 33), new Side(8, 2) })
        {
            Side.Of(side.Code).ShouldBe(side);
            side.Opposes(side).ShouldBeFalse();
        }

        new Side(1, 1).Opposes(new Side(1, 2)).ShouldBeTrue();
        new Side(0, 1).Opposes(new Side(0, 2)).ShouldBeFalse();
        new Side(1, 1).Opposes(new Side(2, 2)).ShouldBeFalse();
        default(Side).Opposes(new Side(1, 2)).ShouldBeFalse();
    }
}
