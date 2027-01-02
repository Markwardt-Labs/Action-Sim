namespace Markwardt.LingeringSky;

/// <summary>What the command line and the address field are read as.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class LaunchTests(Node testScene) : TestClass(testScene)
{
    /// <summary>Options are read by name, with or without a value, and anything else is passed over.</summary>
    [Test]
    public void OptionsAreRead()
    {
        LaunchOptions options = new(["--server", "stray", "--port=4000", "--name=Ann", "--seed=9", "--look=01020304", "--auto=match", "--bots=3", "--sides=2", "--seconds=20", "--out=/tmp/shots", "--only=_strip", "--join=10.0.0.5:4001", "-x"]);
        options.IsServer.ShouldBeTrue();
        options.IsHost.ShouldBeFalse();
        options.Port.ShouldBe(4000);
        options.Name.ShouldBe("Ann");
        options.Seed.ShouldBe(9);
        options.Look.ShouldBe(Appearance.Plain.With(LookPart.Body, 1).With(LookPart.Face, 2).With(LookPart.Eyes, 3).With(LookPart.Skin, 4));
        options.Auto.ShouldBe("match");
        options.Bots.ShouldBe(3);
        options.Sides.ShouldBe(2);
        options.Seconds.ShouldBe(20);
        options.Out.ShouldBe("/tmp/shots");
        options.Only.ShouldBe("_strip");
        options.Join.ShouldBe("10.0.0.5:4001");
    }

    /// <summary>What is not asked for is not there, and a number that is none counts as not given.</summary>
    [Test]
    public void MissingOptionsAreNull()
    {
        LaunchOptions options = new(["--host", "--port=many", "--name=a=b"]);
        options.IsHost.ShouldBeTrue();
        options.IsServer.ShouldBeFalse();
        options.Port.ShouldBeNull();
        options.Seed.ShouldBeNull();
        options.Look.ShouldBeNull();
        options.Join.ShouldBeNull();
        options.Auto.ShouldBeNull();
        options.Only.ShouldBeNull();
        options.Name.ShouldBe("a=b");
        options.Out.ShouldBe("user://shots");
        new LaunchOptions([]).IsHost.ShouldBeFalse();
        new LaunchOptions(["--look=who knows"]).Look.ShouldBe(Appearance.Plain);
        new LaunchOptions(["--look"]).Look.ShouldBe(Appearance.Plain);
    }

    /// <summary>A journey can be gone on with at once, and a scripted scenario told where to begin, with which tool and about which monster.</summary>
    [Test]
    public void TheStoryIsAskedFor()
    {
        LaunchOptions options = new(["--story=2", "--beat=magpie", "--tool=Mallet", "--foe=toller"]);
        options.Story.ShouldBe(2);
        options.Beat.ShouldBe(StoryBeat.Magpie);
        options.Tool.ShouldBe(WeaponId.Mallet);
        options.Foe.ShouldBe(EnemyKind.Toller);
        new LaunchOptions(["--story"]).Story.ShouldBe(1);
        LaunchOptions none = new(["--beat=nowhere", "--tool=99", "--foe=-1"]);
        none.Story.ShouldBeNull();
        none.Beat.ShouldBeNull();
        none.Tool.ShouldBeNull();
        none.Foe.ShouldBeNull();
    }

    /// <summary>A match can be set up for a kind of battle from the start.</summary>
    [Test]
    public void ABattleIsAskedFor()
    {
        new LaunchOptions(["--battle=freeforall"]).Battle.ShouldBe(BattleKind.FreeForAll);
        new LaunchOptions(["--battle=Tournament"]).Battle.ShouldBe(BattleKind.Tournament);
        new LaunchOptions(["--battle=77"]).Battle.ShouldBeNull();
        new LaunchOptions(["--battle=chess"]).Battle.ShouldBeNull();
        new LaunchOptions([]).Battle.ShouldBeNull();
    }

    /// <summary>An option given twice counts as given last.</summary>
    [Test]
    public void TheLastOneWins()
        => new LaunchOptions(["--port=1", "--port=2"]).Port.ShouldBe(2);

    /// <summary>An address is read with or without a port, and nonsense is turned down in words.</summary>
    /// <returns>A task that ends with the test.</returns>
    [Test]
    public async Task AddressesAreRead()
    {
        Matchmaker matchmaker = new(TestWorld.Content);
        (await matchmaker.Resolve("127.0.0.1")).ShouldBe((new IPEndPoint(IPAddress.Loopback, NetConfig.DefaultPort), ""));
        (await matchmaker.Resolve("  10.0.0.5:4000 ")).ShouldBe((new IPEndPoint(IPAddress.Parse("10.0.0.5"), 4000), ""));
        (await matchmaker.Resolve("localhost:1234")).Host.ShouldBe(new IPEndPoint(IPAddress.Loopback, 1234));

        foreach (string nonsense in (string[])["", "   ", "10.0.0.5:", "10.0.0.5:0", "10.0.0.5:70000", "10.0.0.5:-4", "10.0.0.5:port", "1:2:3", "::1"])
        {
            (IPEndPoint? host, string problem) = await matchmaker.Resolve(nonsense);
            host.ShouldBeNull(nonsense);
            problem.ShouldBe($"'{nonsense.Trim()}' is not an address a match can be found at.");
        }
    }

    /// <summary>Joining gives a ticket without a host of its own, under a name that is fit to show.</summary>
    [Test]
    public void ATicketNamesThePlayer()
    {
        Matchmaker matchmaker = new(TestWorld.Content);
        IPEndPoint host = new(IPAddress.Loopback, 4000);
        MatchTicket ticket = matchmaker.Join(host, "  Ada\tLovelace of the Long Name  ", Appearance.Plain.With(LookPart.Hair, 3));
        ticket.Host.ShouldBe(host);
        ticket.Name.Length.ShouldBeLessThanOrEqualTo(NetConfig.MaxName);
        ticket.Name.ShouldStartWith("Ada");
        ticket.Name.ShouldNotContain("\t");
        ticket.Look[LookPart.Hair].ShouldBe(3);
        ticket.Runner.ShouldBeNull();
        matchmaker.Join(host, " \n ", Appearance.Plain).Name.ShouldBe("Warden");
    }

    /// <summary>A port that does not exist is reported in words instead of thrown.</summary>
    [Test]
    public void APortThatDoesNotExistIsTurnedDown()
    {
        new Matchmaker(TestWorld.Content).Serve("Here", 70000, 1, out string problem).ShouldBeNull();
        problem.ShouldBe("There is no port 70000. The highest is 65535.");
    }
}
