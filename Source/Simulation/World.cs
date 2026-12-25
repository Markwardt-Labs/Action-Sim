namespace Markwardt.ActionSim;

/// <summary>The whole fight as the host simulates it, one tick at a time.</summary>
internal sealed class World
{
    /// <summary>The entity of the match itself.</summary>
    public static readonly int MatchId = 1;

    /// <summary>The entity of the first player. The others follow.</summary>
    public static readonly int FirstPlayerId = 2;

    /// <summary>The first entity that is neither the match nor a player.</summary>
    public static readonly int FirstFreeId = 16;

    /// <summary>Makes a world in its lobby.</summary>
    /// <param name="content">The game content.</param>
    /// <param name="seed">The seed of everything left to chance.</param>
    public World(IGameContent content, uint seed = 1)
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
    }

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

    /// <summary>The players still standing.</summary>
    public IEnumerable<Player> Standing => players.Where(player => player.State.IsAlive);

    /// <summary>Adds a player.</summary>
    /// <param name="name">The player's name.</param>
    /// <param name="look">What the player's hero looks like.</param>
    /// <returns>The player, or null when the match is full.</returns>
    public Player? Add(string name, Appearance look)
    {
        int id = Enumerable.Range(FirstPlayerId, Tuning.MaxPlayers).FirstOrDefault(candidate => players.All(player => player.Id != candidate));

        if (id == 0)
        {
            return null;
        }

        Player player = new(id, name, look);
        float angle = (id - FirstPlayerId) * MathF.Tau / Tuning.MaxPlayers;
        player.State.Position = new Vector3(MathF.Sin(angle), 0, MathF.Cos(angle)) * -4;
        player.State.Yaw = angle;
        player.State.SafeUntil = Tick + 120;
        StateCodec<PlayerState>.Round(player.State);
        players.Add(player);

        if (Match.Leader == 0)
        {
            Match.Leader = id;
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

        if (Match.Leader == id)
        {
            Match.Leader = players.Count > 0 ? players[0].Id : 0;
        }
    }

    /// <summary>Advances everything by one tick.</summary>
    public void Step()
    {
        Tick++;
        Director.Step();
        Scout.Step();

        // Every motor is told of the bodies as the last tick left them, whichever player moves first: a client that predicts its player knows them no later than that either.
        Survey();

        foreach (Player player in players)
        {
            motor.Step(player.State, player.Input, Tick, BodiesFor(player));
        }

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

        return new WorldFrame(Tick, entities);
    }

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
    /// <returns>The enemy.</returns>
    public Enemy SpawnEnemy(EnemyKind kind, Vector3 position)
    {
        EnemyDefinition definition = Content.Enemies[kind];
        Enemy enemy = new(nextId++, definition) { Home = Heading.Flat(position), NextThink = Tick + definition.SpawnTicks + Random.Next(10, 50), StrafeSign = Random.Next(2) == 0 ? 1 : -1 };
        float scale = 1 + ((definition.Weight == EnemyWeight.Boss ? 0.6f : 0.3f) * Math.Max(players.Count - 1, 0));
        EnemyState state = enemy.State;
        state.MaxHealth = (int)MathF.Round(definition.Health * (definition.IsFoe ? scale : 1));
        state.Health = state.MaxHealth;
        state.Position = position with { Y = definition.Hover };
        state.Yaw = Heading.Of(-position);
        state.Action = EnemyAction.Spawn;
        state.ActionStart = Tick;
        state.ActionEnd = Tick + definition.SpawnTicks;
        StateCodec<EnemyState>.Round(state);
        enemies.Add(enemy);
        Emit(GameEventKind.Spawned, enemy.Id, value: (int)kind, position: state.Position);
        return enemy;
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
        float edge = Tuning.ArenaRadius - 0.6f;
        rest = rest.Length() > edge ? rest.Normalized() * edge : rest;
        Orb orb = new(nextId++);
        OrbState state = orb.State;
        state.Kind = kind;
        state.Origin = origin;
        state.Position = rest with { Y = 0.45f };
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

    /// <summary>Picks a place on the plaza at random, as far from everyone as a few tries find.</summary>
    /// <param name="inner">The least distance from the middle of the plaza.</param>
    /// <param name="outer">The greatest distance from the middle of the plaza.</param>
    /// <param name="room">The distance from everyone that is good enough.</param>
    /// <returns>The place, on the ground.</returns>
    public Vector3 FreePlace(float inner, float outer, float room)
    {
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
                free = MathF.Min(free, Heading.FlatDistance(place, player.State.Position) * 0.5f);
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

        foreach (BodyInfo body in surveyed)
        {
            if (body.Id != player.Id)
            {
                bodies.Add(body);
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
            bool isThere = state.IsTargetable && Tick >= enemy.SafeUntil;
            surveyed.Add(new BodyInfo(enemy.Id, BodyKind.Enemy, state.Position, enemy.Definition.Radius, enemy.Definition.Height, isThere, isThere, enemy.Velocity));
        }

        foreach (Player player in players)
        {
            bool isThere = player.State.IsAlive;
            surveyed.Add(new BodyInfo(player.Id, BodyKind.Player, player.State.Position, Tuning.PlayerRadius, Tuning.PlayerHeight, isThere, isThere, player.State.Velocity));
        }
    }

    private void Sweep()
    {
        projectiles.RemoveAll(projectile => projectile.IsSpent);
        zones.RemoveAll(zone => Tick >= zone.State.EndTick);

        foreach (Player player in players)
        {
            PlayerState state = player.State;

            if (!state.IsAlive && Tick >= state.RespawnAt)
            {
                Combat.Respawn(player);
            }
        }
    }
}
