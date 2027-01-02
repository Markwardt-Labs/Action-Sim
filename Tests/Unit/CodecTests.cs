namespace Markwardt.LingeringSky;

/// <summary>What travels over the network is small and comes out as it went in.</summary>
/// <param name="testScene">The scene the tests run in.</param>
internal sealed class CodecTests(Node testScene) : TestClass(testScene)
{
    private readonly SnapshotCodec snapshots = new();

    /// <summary>A snapshot applied to the frame it was measured against gives the frame it tells of.</summary>
    [Test]
    public void SnapshotsRebuildTheFrame()
    {
        TestWorld test = new(false);
        Player owner = test.Join("Owner");
        Player other = test.Join("Other");
        test.Run(40);
        WorldFrame baseline = test.World.Capture();
        test.Hold(owner, 20, InputButtons.Attack, Vector3.Right);
        test.Hold(other, 10, InputButtons.Jump, Vector3.Left);
        WorldFrame frame = test.World.Capture();
        Snapshot full = new() { Tick = (uint)baseline.Tick };
        snapshots.Encode(full, baseline, WorldFrame.Empty, owner.Id);
        WorldFrame known = snapshots.Decode(Snapshot.Parser.ParseFrom(full.ToByteArray()), WorldFrame.Empty).ShouldNotBeNull();
        Snapshot delta = new() { Tick = (uint)frame.Tick, BaselineAge = (uint)(frame.Tick - baseline.Tick) };
        snapshots.Encode(delta, frame, baseline, owner.Id);
        WorldFrame rebuilt = snapshots.Decode(Snapshot.Parser.ParseFrom(delta.ToByteArray()), known).ShouldNotBeNull();
        rebuilt.Tick.ShouldBe(frame.Tick);
        rebuilt.Entities.Keys.Order().ShouldBe(frame.Entities.Keys.Order());
        rebuilt.Entities[owner.Id].Values.ShouldBe(frame.Entities[owner.Id].Values);
        rebuilt.Entities[World.MatchId].Values.ShouldBe(frame.Entities[World.MatchId].Values);
        rebuilt.Entities[test.Post.Id].Values.ShouldBe(frame.Entities[test.Post.Id].Values);
        int shown = StateCodec<PlayerState>.PublicCount;
        rebuilt.Entities[other.Id].Values[..shown].ShouldBe(frame.Entities[other.Id].Values[..shown]);
        rebuilt.Entities[other.Id].Values[shown..].ShouldAllBe(value => value == 0);
        delta.CalculateSize().ShouldBeLessThan(full.CalculateSize());
    }

    /// <summary>What did not change is not sent, and what is gone is told of.</summary>
    [Test]
    public void OnlyChangesAreSent()
    {
        TestWorld test = new(false);
        Player player = test.Join();
        test.Run(40);
        WorldFrame frame = test.World.Capture();
        Snapshot same = new();
        snapshots.Encode(same, frame, frame, player.Id);
        same.Entities.ShouldBeEmpty();
        same.Removed.ShouldBeEmpty();
        test.World.SpawnOrb(OrbKind.Health, new Vector3(9, 1, 9));
        WorldFrame more = test.World.Capture();
        Snapshot added = new();
        snapshots.Encode(added, more, frame, player.Id);
        added.Entities.Count.ShouldBe(1);
        added.Entities[0].Type.ShouldBe((uint)EntityType.Orb);
        Snapshot gone = new();
        snapshots.Encode(gone, frame, more, player.Id);
        gone.Entities.ShouldBeEmpty();
        gone.Removed.ShouldBe([added.Entities[0].Id]);
        snapshots.Decode(gone, more).ShouldNotBeNull().Entities.ContainsKey((int)added.Entities[0].Id).ShouldBeFalse();
    }

    /// <summary>A snapshot that makes no sense is refused whole.</summary>
    [Test]
    public void NonsenseIsRefused()
    {
        snapshots.Decode(new Snapshot { Entities = { new EntityDelta { Id = 5, Type = 99 } } }, WorldFrame.Empty).ShouldBeNull();
        snapshots.Decode(new Snapshot { Entities = { new EntityDelta { Id = 5, Type = (uint)EntityType.Orb, Changed = 3, Values = { 1 } } } }, WorldFrame.Empty).ShouldBeNull();
        snapshots.Decode(new Snapshot { Entities = { new EntityDelta { Id = 5, Type = (uint)EntityType.Orb, Changed = 1UL << 40, Values = { 1 } } } }, WorldFrame.Empty).ShouldBeNull();
        snapshots.Decode(new Snapshot { Entities = { new EntityDelta { Id = 5, Type = (uint)EntityType.Orb } } }, WorldFrame.Empty).ShouldNotBeNull();
        SnapshotCodec.FieldCount(EntityType.None).ShouldBe(0);
    }

    /// <summary>Inputs come out as they went in, and steady ones take a byte a column.</summary>
    [Test]
    public void InputsRoundTrip()
    {
        InputCodec codec = new();
        PlayerInput[] inputs =
        [
            PlayerInput.From(InputButtons.Attack, new Vector3(1, 0, 0), 17),
            PlayerInput.From(InputButtons.Attack | InputButtons.Jump, new Vector3(0.5f, 0, -0.5f), 17, CommandCode.Volt),
            PlayerInput.From(InputButtons.None, new Vector3(-1, 0, 1), 0),
            PlayerInput.From(InputButtons.Guard, default, 300, CommandCode.Revert)
        ];
        InputBatch batch = new();
        codec.Encode(batch, 90, inputs);
        InputBatch arrived = InputBatch.Parser.ParseFrom(batch.ToByteArray());
        arrived.FirstTick.ShouldBe(90u);
        codec.Decode(arrived).ShouldBe(inputs);
        InputBatch steady = new();
        codec.Encode(steady, 1, [.. Enumerable.Repeat(inputs[0], NetConfig.MaxInputs)]);
        steady.CalculateSize().ShouldBeLessThan(110);
        codec.Decode(steady).Count.ShouldBe(NetConfig.MaxInputs);
        InputBatch tooMany = new();
        codec.Encode(tooMany, 1, [.. Enumerable.Repeat(inputs[0], NetConfig.MaxInputs + 1)]);
        codec.Decode(tooMany).ShouldBeEmpty();
        steady.MoveZ.RemoveAt(0);
        codec.Decode(steady).ShouldBeEmpty();
        codec.Decode(new InputBatch { Buttons = { 255 }, MoveX = { 9999 }, MoveZ = { -9999 }, Target = { -5 }, Command = { 77 } })[0].ShouldBe(new PlayerInput { Buttons = InputButtons.All, MoveX = PlayerInput.MoveSteps, MoveZ = -PlayerInput.MoveSteps });
    }

    /// <summary>Events come out as they went in, placed in time by the snapshot that carries them.</summary>
    [Test]
    public void EventsRoundTrip()
    {
        EventCodec codec = new();
        GameEvent happening = new() { Id = 12, Tick = 480, Kind = GameEventKind.Hit, Source = 2, Target = 31, Value = 24, Flags = (int)(HitFlags.Finisher | HitFlags.Launch), Position = new Vector3(1.5f, 0.75f, -3.25f), Text = "Ada" };
        EventMessage message = EventMessage.Parser.ParseFrom(codec.Encode(happening, 486).ToByteArray());
        message.Age.ShouldBe(6u);
        codec.Decode(message, 486).ShouldBe(happening);
    }

    /// <summary>A long packet is split into datagrams and put back together, in any order, and a packet that lost a part is given up.</summary>
    [Test]
    public void FragmentsJoin()
    {
        FragmentAssembler sender = new();
        FragmentAssembler receiver = new();
        byte[] data = new byte[5000];
        new Random(4).NextBytes(data);
        IReadOnlyList<Fragment> parts = sender.Split(data);
        parts.Count.ShouldBeGreaterThan(4);
        parts.ShouldAllBe(part => new ServerPacket { Session = uint.MaxValue, Fragment = part }.CalculateSize() <= NetConfig.MaxDatagram);
        ReadOnlyMemory<byte>? whole = null;

        foreach (Fragment part in parts.Reverse())
        {
            whole.ShouldBeNull();
            whole = receiver.Join(part);
        }

        whole.ShouldNotBeNull().ToArray().ShouldBe(data);
        IReadOnlyList<Fragment> lost = sender.Split(data);
        receiver.Join(lost[0]).ShouldBeNull();
        byte[] next = [1, 2, 3];
        IReadOnlyList<Fragment> small = sender.Split(next);
        receiver.Join(small[0]).ShouldNotBeNull().ToArray().ShouldBe(next);
        receiver.Join(lost[1]).ShouldBeNull();
        receiver.Join(new Fragment { Group = 99, Index = 3, Count = 2 }).ShouldBeNull();
        receiver.Join(new Fragment { Group = 99, Index = 0, Count = 9999 }).ShouldBeNull();
    }

    /// <summary>Names from the network are made safe to show.</summary>
    [Test]
    public void NamesAreCleaned()
    {
        NetConfig.Clean("  Ada\n\tLovelace  ", 8).ShouldBe("AdaLovel");
        NetConfig.Clean("\u0007", 8).ShouldBe("");
        NetConfig.Clean("Short", 8).ShouldBe("Short");
        NetConfig.Clean("Sevenly\U0001F600", 8).ShouldBe("Sevenly");
        NetConfig.Clean("Sixfold\U0001F600", 9).ShouldBe("Sixfold\U0001F600");
    }
}
