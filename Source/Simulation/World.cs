namespace Markwardt.LingeringSky;

/// <summary>The whole fight as the host simulates it, one tick at a time.</summary>
internal sealed class World
{
    /// <summary>The entity of the match itself.</summary>
    public static readonly int MatchId = 1;

    /// <summary>The entity of the first player. The others follow.</summary>
    public static readonly int FirstPlayerId = 2;

    /// <summary>The entity of the story, where one is told.</summary>
    public static readonly int StoryId = FirstPlayerId + Tuning.MaxPlayers;

    /// <summary>The first entity that is neither the match nor a player.</summary>
    public static readonly int FirstFreeId = StoryId + 1;

    /// <summary>Makes a world in its lobby.</summary>
    /// <param name="content">The game content.</param>
    /// <param name="seed">The seed of everything left to chance.</param>
    /// <param name="journey">How far the story has come, to tell it from there, or null for a match.</param>
    /// <param name="gathers">Whether the story waits until everyone who has come has made a hero.</param>
    public World(IGameContent content, uint seed = 1, JourneyRecord? journey = null, bool gathers = false)
    {
        Content = content;
        Random = new Random((int)seed);
        motor = new PlayerMotor(content);
        Director = new Director(this);
        Combat = new CombatResolver(this);
        Brain = new EnemyBrain(this);
        Watcher = new ActionWatcher(this);
        Shots = new ProjectileSystem(this);
        Fields = new ZoneSystem(this);
        Prizes = new OrbSystem(this);
        Scout = new ReactionScout(this);
        Story = journey is null ? null : new StoryDirector(this, journey, gathers);
    }

    private readonly float goldenTurn = 2.39996f;
    private readonly PlayerMotor motor;
    private readonly List<Player> players = [];
    private readonly List<Enemy> enemies = [];
    private readonly List<Projectile> projectiles = [];
    private readonly List<Zone> zones = [];
    private readonly List<Orb> orbs = [];
    private readonly List<GameEvent> events = [];
    private readonly List<BodyInfo> bodies = [];
    private readonly List<BodyInfo> surveyed = [];
    private int nextId = FirstFreeId;
    private int nextEvent;

    /// <summary>The game content.</summary>
    public IGameContent Content { get; }

    /// <summary>Everything left to chance.</summary>
    public Random Random { get; }

    /// <summary>The tick simulated last.</summary>
    public int Tick { get; private set; }

    /// <summary>The state of the match.</summary>
    public MatchState Match { get; } = new();

    /// <summary>Runs the rounds.</summary>
    public Director Director { get; }

    /// <summary>Decides blows.</summary>
    public CombatResolver Combat { get; }

    /// <summary>Thinks for the enemies.</summary>
    public EnemyBrain Brain { get; }

    /// <summary>Carries out what the actions of players cause.</summary>
    public ActionWatcher Watcher { get; }

    /// <summary>Flies the projectiles.</summary>
    public ProjectileSystem Shots { get; }

    /// <summary>Runs the zones.</summary>
    public ZoneSystem Fields { get; }

    /// <summary>Hands out the orbs.</summary>
    public OrbSystem Prizes { get; }

    /// <summary>Offers reaction commands.</summary>
    public ReactionScout Scout { get; }

    /// <summary>Tells the story, or null in a match.</summary>
    public StoryDirector? Story { get; }

    /// <summary>The most players there is room for.</summary>
    public int Capacity => Story is null ? Tuning.MaxPlayers : Tuning.PartySize;

    /// <summary>The place the fight is in. Everyone is always in the same one.</summary>
    public SceneId Scene { get; private set; }

    /// <summary>The ground of the place.</summary>
    public Ground Ground => Content.Places.Ground(Scene);

    /// <summary>The stretch of the place nobody can leave, counted from one, or zero.</summary>
    public int Fence { get; private set; }

    /// <summary>The players.</summary>
    public IReadOnlyList<Player> Players => players;

    /// <summary>The enemies.</summary>
    public IReadOnlyList<Enemy> Enemies => enemies;

    /// <summary>The projectiles.</summary>
    public IReadOnlyList<Projectile> Projectiles => projectiles;

    /// <summary>The zones.</summary>
    public IReadOnlyList<Zone> Zones => zones;

    /// <summary>The orbs.</summary>
    public IReadOnlyList<Orb> Orbs => orbs;

    /// <summary>The players still standing, without whoever has yet to make the hero they join the story with.</summary>
    public IEnumerable<Player> Standing => players.Where(player => player.State.IsAlive && Story?.State.IsDesigning(player.Id) != true);

    /// <summary>Adds a player.</summary>
    /// <param name="name">The player's name.</param>
    /// <param name="look">What the player's hero looks like.</param>
    /// <param name="hero">What the player's hero brings.</param>
    /// <param name="designs">Whether the player still has to make that hero, which only matters to the story.</param>
    /// <returns>The player, or null when the match is full.</returns>
    public Player? Add(string name, Appearance look, HeroRecord? hero = null, bool designs = false)
    {
        int id = Enumerable.Range(FirstPlayerId, Capacity).FirstOrDefault(candidate => players.All(player => player.Id != candidate));

        if (id == 0)
        {
            return null;
        }

        Player player = new(id, name, look);

        // Each comes in a golden turn on from the one before and a little further out, which leaves room for a full lobby.
        float angle = (id - FirstPlayerId) * goldenTurn;
        player.State.Position = new Vector3(MathF.Sin(angle), 0, MathF.Cos(angle)) * -4 * MathF.Sqrt(1 + ((id - FirstPlayerId) * 0.2f));
        player.State.Yaw = angle;
        player.State.SafeUntil = Tick + 120;
        StateCodec<PlayerState>.Round(player.State);
        players.Add(player);

        if (Match.Leader == 0)
        {
            Match.Leader = id;
        }

        if (Story is null)
        {
            Director.Admit(player, hero ?? new HeroRecord());
        }
        else
        {
            Story.Admit(player, hero ?? new HeroRecord(), designs);
        }

        Emit(GameEventKind.Joined, id, text: name);
        return player;
    }

    /// <summary>Takes a player out.</summary>
    /// <param name="id">The player's entity.</param>
    public void Remove(int id)
    {
        if (FindPlayer(id) is not { } player)
        {
            return;
        }

        players.Remove(player);
        Emit(GameEventKind.Left, id, text: player.Name);

        if (Story is null)
        {
            Director.Release(player);
        }
        else
        {
            Story.Release(player);
        }

        if (Match.Leader == id)
        {
            Match.Leader = players.Count > 0 ? players[0].Id : 0;
        }
    }

    /// <summary>Advances everything by one tick.</summary>
    public void Step()
    {
        Tick++;

        if (Story is null)
        {
            Director.Step();
        }
        else
        {
            Story.Step();
        }

        Scout.Step();

        // Every motor is told of the bodies as the last tick left them, whichever player moves first: a client that predicts its player knows them no later than that either.
        Survey();

        foreach (Player player in players)
        {
            motor.Step(player.State, player.Input, Tick, BodiesFor(player));
        }

        Story?.Follow();
        Watcher.Step();
        Brain.Step();
        Shots.Step();
        Fields.Step();
        Combat.Step();
        Prizes.Step();
        Sweep();
    }

    /// <summary>Takes the events since the last call.</summary>
    /// <returns>The events in order.</returns>
    public IReadOnlyList<GameEvent> TakeEvents()
    {
        GameEvent[] taken = [.. events];
        events.Clear();
        return taken;
    }

    /// <summary>Captures everything as the integers the network carries.</summary>
    /// <returns>The frame of the current tick.</returns>
    public WorldFrame Capture()
    {
        Dictionary<int, EntityRecord> entities = new() { [MatchId] = new EntityRecord(EntityType.Match, StateCodec<MatchState>.Write(Match)) };

        foreach (Player player in players)
        {
            entities[player.Id] = new EntityRecord(EntityType.Player, StateCodec<PlayerState>.Write(player.State));
        }

        foreach (Enemy enemy in enemies)
        {
            entities[enemy.Id] = new EntityRecord(EntityType.Enemy, StateCodec<EnemyState>.Write(enemy.State));
        }

        foreach (Projectile projectile in projectiles)
        {
            entities[projectile.Id] = new EntityRecord(EntityType.Projectile, StateCodec<ProjectileState>.Write(projectile.State));
        }

        foreach (Zone zone in zones)
        {
            entities[zone.Id] = new EntityRecord(EntityType.Zone, StateCodec<ZoneState>.Write(zone.State));
        }

        foreach (Orb orb in orbs)
        {
            entities[orb.Id] = new EntityRecord(EntityType.Orb, StateCodec<OrbState>.Write(orb.State));
        }

        Director.Capture(entities);
        Story?.Capture(entities);
        return new WorldFrame(Tick, entities);
    }

    /// <summary>Takes a number for a new entity.</summary>
    /// <returns>A number that no other entity has had.</returns>
    public int NewId()
        => nextId++;

    /// <summary>Notes that something happened, for every player to be told.</summary>
    /// <param name="kind">What happened.</param>
    /// <param name="source">Who caused it, or zero.</param>
    /// <param name="target">Who it happened to, or zero.</param>
    /// <param name="value">A number whose meaning depends on the kind.</param>
    /// <param name="flags">Flags whose meaning depends on the kind.</param>
    /// <param name="position">Where it happened.</param>
    /// <param name="text">Words that belong to it.</param>
    public void Emit(GameEventKind kind, int source = 0, int target = 0, int value = 0, int flags = 0, Vector3 position = default, string text = "")
        => events.Add(new GameEvent { Id = ++nextEvent, Tick = Tick, Kind = kind, Source = source, Target = target, Value = value, Flags = flags, Position = position, Text = text });

    /// <summary>Finds a player.</summary>
    /// <param name="id">The entity.</param>
    /// <returns>The player, or null.</returns>
    public Player? FindPlayer(int id)
    {
        foreach (Player player in players)
        {
            if (player.Id == id)
            {
                return player;
            }
        }

        return null;
    }

    /// <summary>Finds an enemy.</summary>
    /// <param name="id">The entity.</param>
    /// <returns>The enemy, or null.</returns>
    public Enemy? FindEnemy(int id)
    {
        foreach (Enemy enemy in enemies)
        {
            if (enemy.Id == id)
            {
                return enemy;
            }
        }

        return null;
    }

    /// <summary>Lets an enemy enter.</summary>
    /// <param name="kind">Its kind.</param>
    /// <param name="position">Where it enters.</param>
    /// <param name="strength">The factor on its health, or null for one that fits the number of players.</param>
    /// <returns>The enemy.</returns>
    public Enemy SpawnEnemy(EnemyKind kind, Vector3 position, float? strength = null)
    {
        EnemyDefinition definition = Content.Enemies[kind];
        Enemy enemy = new(nextId++, definition) { Home = Heading.Flat(position), Haunt = Heading.Flat(position), NextThink = Tick + definition.SpawnTicks + Random.Next(10, 50), StrafeSign = Random.Next(2) == 0 ? 1 : -1 };
        float scale = strength ?? 1 + ((definition.Weight == EnemyWeight.Boss ? 0.6f : 0.3f) * Math.Max(players.Count - 1, 0));
        EnemyState state = enemy.State;
        state.MaxHealth = (int)MathF.Round(definition.Health * (definition.IsFoe ? scale : 1));
        state.Health = state.MaxHealth;
        enemies.Add(enemy);
        Place(enemy, position);
        return enemy;
    }

    /// <summary>Lets an enemy appear somewhere, a new one or one that was lost.</summary>
    /// <param name="enemy">The enemy.</param>
    /// <param name="position">Where.</param>
    public void Place(Enemy enemy, Vector3 position)
    {
        EnemyState state = enemy.State;
        enemy.Velocity = Vector3.Zero;
        state.Position = Foot(position) + new Vector3(0, enemy.Definition.Hover, 0);
        state.Yaw = Heading.Of(Story is not null && players.MinBy(player => Heading.FlatDistance(player.State.Position, position)) is { } near ? near.State.Position - position : -position);
        state.Action = EnemyAction.Spawn;
        state.ActionStart = Tick;
        state.ActionEnd = Tick + enemy.Definition.SpawnTicks;
        StateCodec<EnemyState>.Round(state);
        Emit(GameEventKind.Spawned, enemy.Id, value: (int)enemy.Definition.Kind, position: state.Position);
    }

    /// <summary>Lets projectiles fly in a fan.</summary>
    /// <param name="shot">What flies and how many.</param>
    /// <param name="from">Where they start.</param>
    /// <param name="toward">The direction of the middle one.</param>
    /// <param name="owner">Who lets them fly.</param>
    /// <param name="isHostile">Whether they strike players.</param>
    /// <param name="target">The entity they seek, or zero.</param>
    /// <param name="strength">The factor on their damage.</param>
    public void SpawnProjectiles(ShotDefinition shot, Vector3 from, Vector3 toward, int owner, bool isHostile, int target, float strength = 1)
    {
        ProjectileDefinition definition = Content.Projectiles[shot.Kind];
        Vector3 aim = toward.LengthSquared() > 0.0001f ? toward.Normalized() : Vector3.Back;

        for (int index = 0; index < shot.Count; index++)
        {
            float turn = (index - ((shot.Count - 1) * 0.5f)) * shot.Spread;
            Projectile projectile = new(nextId++, definition) { Target = target, Strength = strength };
            ProjectileState state = projectile.State;
            state.Position = from;
            state.Velocity = aim.Rotated(Vector3.Up, turn) * definition.Speed;
            state.Owner = owner;
            state.IsHostile = isHostile;
            state.StartTick = Tick;
            StateCodec<ProjectileState>.Round(state);
            projectiles.Add(projectile);
        }
    }

    /// <summary>Makes a zone.</summary>
    /// <param name="kind">Its kind.</param>
    /// <param name="position">Where its middle is.</param>
    /// <param name="owner">Who makes it.</param>
    /// <param name="isHostile">Whether it strikes players.</param>
    /// <param name="strength">The factor on its damage.</param>
    /// <returns>The zone.</returns>
    public Zone SpawnZone(ZoneKind kind, Vector3 position, int owner, bool isHostile, float strength = 1)
    {
        ZoneDefinition definition = Content.Zones[kind];
        Zone zone = new(nextId++, definition);
        ZoneState state = zone.State;
        state.Position = position;
        state.Owner = owner;
        state.IsHostile = isHostile;
        state.StartTick = Tick;
        state.EndTick = Tick + definition.Duration;
        state.Strength = (int)MathF.Round(strength * 100);
        StateCodec<ZoneState>.Round(state);
        zones.Add(zone);
        return zone;
    }

    /// <summary>Lets an orb burst out of a place.</summary>
    /// <param name="kind">What it gives.</param>
    /// <param name="origin">Where it bursts out of.</param>
    public void SpawnOrb(OrbKind kind, Vector3 origin)
    {
        float angle = Random.NextSingle() * MathF.Tau;
        Vector3 rest = Heading.Flat(origin) + (new Vector3(MathF.Sin(angle), 0, MathF.Cos(angle)) * (0.6f + (Random.NextSingle() * 1.6f)));
        rest = Foot(Ground.Move(Foot(origin), rest with { Y = Foot(origin).Y }, 0.6f, 0.6f, 0.5f, true, Fence));
        Orb orb = new(nextId++);
        OrbState state = orb.State;
        state.Kind = kind;
        state.Origin = origin;
        state.Position = rest with { Y = rest.Y + 0.45f };
        state.StartTick = Tick;
        StateCodec<OrbState>.Round(state);
        orbs.Add(orb);
    }

    /// <summary>Takes an enemy out at once.</summary>
    /// <param name="enemy">The enemy.</param>
    public void Remove(Enemy enemy)
        => enemies.Remove(enemy);

    /// <summary>Takes an orb out.</summary>
    /// <param name="orb">The orb.</param>
    public void Remove(Orb orb)
        => orbs.Remove(orb);

    /// <summary>Tells whether the blows of one player land on another.</summary>
    /// <param name="striker">Who strikes.</param>
    /// <param name="victim">Who might be struck.</param>
    /// <returns>Whether they do.</returns>
    public bool AreRivals(Player? striker, Player victim)
        => striker is not null && Side.Of(striker.State.Side).Opposes(Side.Of(victim.State.Side));

    /// <summary>Takes everyone to another place.</summary>
    /// <param name="scene">Which place.</param>
    public void Go(SceneId scene)
    {
        Clear();
        Scene = scene;
        Enclose(0);
    }

    /// <summary>Has the battle take place in another arena. Everyone stays where they are, as far as it reaches.</summary>
    /// <param name="scene">Which arena.</param>
    public void Settle(SceneId scene)
    {
        if (scene == Scene)
        {
            return;
        }

        Scene = scene;

        foreach (Player player in players)
        {
            player.State.Scene = scene;
            player.State.Position = Ground.Move(player.State.Position, player.State.Position, Tuning.PlayerRadius, Tuning.PlayerHeight, 0, false);
            StateCodec<PlayerState>.Round(player.State);
        }
    }

    /// <summary>Takes away whatever some players have cast or thrown.</summary>
    /// <param name="owners">The players.</param>
    public void Quench(IReadOnlyList<Player> owners)
    {
        projectiles.RemoveAll(projectile => owners.Any(owner => owner.Id == projectile.State.Owner));
        zones.RemoveAll(zone => owners.Any(owner => owner.Id == zone.State.Owner));
    }

    /// <summary>Raises or takes down the fence around a stretch of the place.</summary>
    /// <param name="fence">The stretch, counted from one, or zero for none.</param>
    public void Enclose(int fence)
    {
        Fence = fence;

        foreach (Player player in players)
        {
            player.State.Fence = fence;
        }
    }

    /// <summary>Finds the ground below a place.</summary>
    /// <param name="position">The place.</param>
    /// <returns>The nearest place on the ground below it, or as it was when there is no ground.</returns>
    public Vector3 Foot(Vector3 position)
        => Ground.Settle(position);

    /// <summary>Takes out every enemy, projectile, zone and orb.</summary>
    public void Clear()
    {
        enemies.Clear();
        projectiles.Clear();
        zones.Clear();
        orbs.Clear();
    }

    /// <summary>Finds the middle of whatever has a body.</summary>
    /// <param name="id">The entity.</param>
    /// <returns>The middle of the player or enemy, or null when there is none that can be struck.</returns>
    public Vector3? CenterOf(int id)
        => FindPlayer(id) is { State.IsAlive: true } player ? player.State.Center
            : FindEnemy(id) is { State.IsTargetable: true } enemy ? enemy.Center
            : null;

    /// <summary>Picks a place in the arena at random, as far from everyone as a few tries find.</summary>
    /// <param name="inner">The least distance from the middle of the arena.</param>
    /// <param name="edge">The least distance from its edge.</param>
    /// <param name="room">The distance from everyone that is good enough.</param>
    /// <param name="whom">Whom the place is for, who only keeps away from rivals, or null for somebody who keeps away from every player.</param>
    /// <returns>The place, on the ground.</returns>
    public Vector3 FreePlace(float inner, float edge, float room, Player? whom = null)
    {
        float outer = Ground.Radius - edge;
        Vector3 best = Vector3.Zero;
        float bestRoom = -1;

        for (int attempt = 0; attempt < 10; attempt++)
        {
            float angle = Random.NextSingle() * MathF.Tau;
            float radius = inner + (Random.NextSingle() * (outer - inner));
            Vector3 place = new(MathF.Sin(angle) * radius, 0, MathF.Cos(angle) * radius);
            float free = float.MaxValue;

            foreach (Player player in players)
            {
                if (!player.State.IsWatching && (whom is null || AreRivals(whom, player)))
                {
                    free = MathF.Min(free, Heading.FlatDistance(place, player.State.Position) * 0.5f);
                }
            }

            foreach (Enemy enemy in enemies)
            {
                free = MathF.Min(free, Heading.FlatDistance(place, enemy.State.Position));
            }

            if (free > bestRoom)
            {
                bestRoom = free;
                best = place;
            }

            if (free >= room)
            {
                break;
            }
        }

        return best;
    }

    private IReadOnlyList<BodyInfo> BodiesFor(Player player)
    {
        bodies.Clear();
        Side side = Side.Of(player.State.Side);

        foreach (BodyInfo body in surveyed)
        {
            if (body.Id != player.Id)
            {
                bodies.Add(body.SeenFrom(side));
            }
        }

        return bodies;
    }

    private void Survey()
    {
        surveyed.Clear();

        foreach (Enemy enemy in enemies)
        {
            EnemyState state = enemy.State;

            // One that cannot be harmed for a moment is there nevertheless: clients are not told of it, and would be put right at every step they take beside it.
            bool isThere = state.IsTargetable;
            surveyed.Add(new BodyInfo(enemy.Id, BodyKind.Enemy, state.Position, enemy.Definition.Radius, enemy.Definition.Height, isThere, isThere, enemy.Velocity, Ground.Floor(state.Position, 0.5f)));
        }

        foreach (Player player in players)
        {
            bool isThere = player.State.IsAlive;
            surveyed.Add(new BodyInfo(player.Id, BodyKind.Player, player.State.Position, Tuning.PlayerRadius, Tuning.PlayerHeight, isThere, isThere, player.State.Velocity, Ground.Floor(player.State.Position, 0.5f), Side.Of(player.State.Side)));
        }

        Story?.Survey(surveyed);
    }

    private void Sweep()
    {
        projectiles.RemoveAll(projectile => projectile.IsSpent);
        zones.RemoveAll(zone => Tick >= zone.State.EndTick);

        if (Story is not null)
        {
            return;
        }

        foreach (Player player in players)
        {
            PlayerState state = player.State;

            if (state.Action == PlayerAction.Fallen && state.RespawnAt != 0 && Tick >= state.RespawnAt)
            {
                Combat.Respawn(player);
            }
        }
    }
}
