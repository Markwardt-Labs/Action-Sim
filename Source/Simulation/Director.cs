namespace Markwardt.LingeringSky;

/// <summary>Runs the match: the lobby where the leader sets up a battle, the battle itself, and the scores at the end, after which the lobby opens again.</summary>
internal sealed class Director(World world)
{
    private readonly int resultsTicks = SimTime.Ticks(30);
    private readonly int restTicks = 30;
    private readonly int playersPerPost = 6;
    private readonly float postDistance = 8;
    private readonly Armory armory = new(world);
    private Battle? battle;

    private MatchState Match => world.Match;

    /// <summary>The kind of battle that is set up.</summary>
    public BattleDefinition Kind => world.Content.Battles[Match.Kind];

    /// <summary>The round of monsters being played, or null when there is none.</summary>
    public RoundDefinition? Round => Match.Kind == BattleKind.Rounds && Match.Round >= 1 && Match.Round <= world.Content.Rounds.All.Count ? world.Content.Rounds.All[Match.Round - 1] : null;

    /// <summary>Starts the battle out of the lobby, or returns to the lobby once it is over.</summary>
    /// <param name="player">The player who asks. Only the leader may.</param>
    /// <returns>Whether anything was started.</returns>
    public bool Start(int player)
    {
        if (player != Match.Leader)
        {
            return false;
        }

        switch (Match.Phase)
        {
            case MatchPhase.Lobby when Match.CanStart(Kind, [.. world.Players.Select(member => member.State)]):
                Begin();
                return true;

            case MatchPhase.Results:
                EnterLobby();
                return true;

            default:
                return false;
        }
    }

    /// <summary>Carries out what a player asks for. Battles are set up and gear is changed in the lobby only.</summary>
    /// <param name="player">The player.</param>
    /// <param name="kind">What.</param>
    /// <param name="value">A number whose meaning depends on that, off the network.</param>
    public void Obey(Player player, RequestKind kind, int value)
    {
        bool isLeader = player.Id == Match.Leader;

        if (kind == RequestKind.Stop && isLeader && Match.Phase is not (MatchPhase.Lobby or MatchPhase.Results))
        {
            EnterLobby();
            return;
        }

        if (Match.Phase != MatchPhase.Lobby)
        {
            return;
        }

        switch (kind)
        {
            case RequestKind.Hold or RequestKind.Learn or RequestKind.Dress:
                armory.Change(player.State, kind, value);
                break;

            case RequestKind.Team when Match.Kind == BattleKind.Teams && value >= 1 && value <= Match.Teams:
                player.State.Side = new Side(0, value).Code;
                break;

            default:
                if (isLeader && Set(kind, value))
                {
                    Settle();
                }

                break;
        }

        StateCodec<PlayerState>.Round(player.State);
    }

    /// <summary>Sets a match up from the outside, as a host without a leader does.</summary>
    /// <param name="kind">The kind of battle.</param>
    public void Prepare(BattleKind kind)
    {
        Set(RequestKind.Battle, (int)kind);
        Settle();
    }

    /// <summary>Lets a player in.</summary>
    /// <param name="player">The player.</param>
    /// <param name="hero">What the player's hero brings.</param>
    public void Admit(Player player, HeroRecord hero)
    {
        player.State.Scene = world.Scene;
        armory.Equip(player.State, hero);
        Join(player);

        if (Match.Phase == MatchPhase.Results)
        {
            Bench(player);
        }
        else if (Match.Phase != MatchPhase.Lobby)
        {
            battle?.Admit(player);
        }

        StateCodec<PlayerState>.Round(player.State);
    }

    /// <summary>Goes on without a player.</summary>
    /// <param name="player">The player, who is no longer in the world.</param>
    public void Release(Player player)
    {
        if (Match.Phase is not (MatchPhase.Lobby or MatchPhase.Results))
        {
            battle?.Release(player);
        }
    }

    /// <summary>Advances the match by one tick.</summary>
    public void Step()
    {
        if (world.Players.Count == 0 && Match.Phase != MatchPhase.Lobby)
        {
            EnterLobby();
        }

        switch (Match.Phase)
        {
            case MatchPhase.Lobby:
                Rest();
                break;

            case MatchPhase.Results when world.Tick >= Match.PhaseEnd:
                EnterLobby();
                break;

            case not MatchPhase.Results:
                battle?.Step();
                break;
        }
    }

    /// <summary>Decides what comes of a player's fall.</summary>
    /// <param name="player">Who fell.</param>
    /// <param name="rival">The player who felled them, or null.</param>
    /// <returns>The score it was worth to the rival.</returns>
    public int Fell(Player player, Player? rival)
    {
        if (battle is not null)
        {
            return battle.Fell(player, rival);
        }

        player.State.RespawnAt = world.Tick + Tuning.RespawnTicks;
        return 0;
    }

    /// <summary>Picks where a fallen player comes back.</summary>
    /// <param name="player">The player.</param>
    /// <returns>The place.</returns>
    public Vector3 Rise(Player player)
        => battle?.Rise(player) ?? world.FreePlace(4, 4, 6, player);

    /// <summary>Adds what the battle has to tell to what the network carries.</summary>
    /// <param name="entities">The entities of the frame.</param>
    public void Capture(Dictionary<int, EntityRecord> entities)
        => battle?.Capture(entities);

    /// <summary>Goes on to a stage of the match.</summary>
    /// <param name="phase">The stage.</param>
    /// <param name="duration">How long it takes, in ticks, or zero when it does not end by itself.</param>
    public void Enter(MatchPhase phase, int duration)
    {
        Match.Phase = phase;
        Match.PhaseStart = world.Tick;
        Match.PhaseEnd = duration > 0 ? world.Tick + duration : 0;
    }

    /// <summary>Ends the battle and shows the scores.</summary>
    /// <param name="winner">Who won, a team or a player, or zero for nobody.</param>
    public void Finish(int winner)
    {
        Match.Winner = winner;
        Enter(MatchPhase.Results, resultsTicks);
    }

    /// <summary>Puts a player into the fight, on their feet and with everything they start with.</summary>
    /// <param name="player">The player.</param>
    /// <param name="place">Where.</param>
    /// <param name="yaw">The way the player faces.</param>
    /// <param name="side">Whom the player stands with.</param>
    /// <param name="court">The court the player cannot leave, counted from one, or zero.</param>
    /// <param name="wait">For how many ticks the player has to stand on that spot, so that nobody gets ahead before the fight begins.</param>
    public void Field(Player player, Vector3 place, float yaw, Side side, int court = 0, int wait = 0)
    {
        PlayerState state = player.State;
        state.Position = place;
        state.Yaw = yaw;
        state.Velocity = Vector3.Zero;
        state.Grounded = true;
        state.Side = side.Code;
        state.Fence = court;
        state.SafeUntil = 0;
        state.AirJumps = 0;
        state.AirSlides = 0;
        state.DoubleJumped = false;
        Calm(state, wait > 0 ? PlayerAction.Poise : PlayerAction.Idle);
        state.ActionEnd += wait;
        Refresh(state);
        StateCodec<PlayerState>.Round(state);
    }

    /// <summary>Takes a player out of the fight to look on.</summary>
    /// <param name="player">The player.</param>
    public void Bench(Player player)
    {
        PlayerState state = player.State;
        state.Velocity = Vector3.Zero;
        state.Side = new Side(0, Match.Kind == BattleKind.Teams ? Side.Of(state.Side).Team : 0).Code;
        state.Fence = 0;
        state.MaxHealth = Tuning.MaxHealth;
        Calm(state, PlayerAction.Watch);
        Refresh(state);
        StateCodec<PlayerState>.Round(state);
    }

    // The lobby is for practice: whatever is spent there comes back, and posts stand about to be struck.
    private void Rest()
    {
        Accommodate();

        for (int posts = world.Enemies.Count(enemy => enemy.Definition.Kind == EnemyKind.Dummy); posts < 1 + ((world.Players.Count - 1) / playersPerPost); posts++)
        {
            world.SpawnEnemy(EnemyKind.Dummy, posts == 0 ? Vector3.Zero : Heading.Forward(posts * MathF.Tau / 5) * postDistance);
        }

        if (world.Tick % restTicks != 0)
        {
            return;
        }

        foreach (Player member in world.Players)
        {
            PlayerState state = member.State;

            if (!state.IsAlive)
            {
                continue;
            }

            state.Health = Math.Min(state.MaxHealth, state.Health + 10);
            state.Surge = Math.Min(Tuning.MaxSurge, state.Surge + 10);
            state.Tonics = Kind.Tonics;
            state.Ethers = Kind.Ethers;

            if (!state.IsCharging)
            {
                state.Magic = Math.Min(Tuning.MaxMagic, state.Magic + 5);
            }
        }
    }

    // Takes everybody to the arena that was picked, or to a larger one when there are too many of them.
    private void Accommodate()
        => world.Settle(world.Content.Arenas.Pick(world.Players.Count, Match.Arena).Scene);

    private void Begin()
    {
        world.Clear();
        Accommodate();
        Match.Elapsed = 0;
        Match.Round = 0;
        Match.Winner = 0;

        for (int team = 1; team <= MatchState.MostTeams; team++)
        {
            Match.Credit(team, 0);
        }

        foreach (Player member in world.Players)
        {
            PlayerState state = member.State;
            state.Score = 0;
            state.Defeats = 0;
            state.Knockouts = 0;
            state.Falls = 0;
            state.Damage = 0;
            Refresh(state);
        }

        battle = Match.Kind switch
        {
            BattleKind.FreeForAll or BattleKind.Teams => new ScoreBattle(world),
            BattleKind.Tournament => new TournamentBattle(world),
            _ => new RoundsBattle(world)
        };
        battle.Begin();
    }

    private void EnterLobby()
    {
        world.Clear();
        battle = null;
        Match.Round = 0;
        Match.Remaining = 0;
        Match.Winner = 0;
        Enter(MatchPhase.Lobby, 0);

        foreach (Player member in world.Players)
        {
            armory.Fit(member.State);
            Field(member, member.State.IsAlive ? member.State.Position with { Y = 0 } : world.FreePlace(4, 4, 2), member.State.Yaw, new Side(0, Side.Of(member.State.Side).Team));
        }

        Settle();
    }

    // Changes one of the rules, if it can be changed to that.
    private bool Set(RequestKind kind, int value)
    {
        switch (kind)
        {
            case RequestKind.Battle when Enum.IsDefined((BattleKind)value):
                Match.Kind = (BattleKind)value;
                Match.Time = Kind.Times.FirstOrDefault();
                Match.Goal = Kind.Goals.FirstOrDefault();
                Match.HasMonsters = false;
                return true;

            case RequestKind.Time when Kind.Times.Contains(value):
                Match.Time = value;
                return true;

            case RequestKind.Goal when Kind.Goals.Contains(value):
                Match.Goal = value;
                return true;

            case RequestKind.Monsters when Kind.OffersMonsters:
                Match.HasMonsters = value != 0;
                return true;

            case RequestKind.Teams when value >= 2 && value <= MatchState.MostTeams:
                Match.Teams = value;
                Level();
                return true;

            case RequestKind.Partners when value is 1 or 2:
                Match.Partners = value;
                return true;

            case RequestKind.Open:
                Match.IsOpen = value != 0;
                return true;

            case RequestKind.Arena when value >= 0 && value < world.Content.Arenas.All.Count:
                Match.Arena = value;
                return true;

            default:
                return false;
        }
    }

    // Has everyone follow the rules as they are set now.
    private void Settle()
    {
        foreach (Player member in world.Players)
        {
            Join(member);
            armory.Fit(member.State);
            StateCodec<PlayerState>.Round(member.State);
        }
    }

    // Without teams nobody is in one, and with teams everybody is: whoever has none goes where the fewest are.
    private void Join(Player member)
    {
        int team = Side.Of(member.State.Side).Team;

        if (Match.Kind != BattleKind.Teams)
        {
            member.State.Side = 0;
        }
        else if (team < 1 || team > Match.Teams)
        {
            int smallest = Enumerable.Range(1, Match.Teams).MinBy(candidate => world.Players.Count(other => other != member && Side.Of(other.State.Side).Team == candidate));
            member.State.Side = new Side(0, smallest).Code;
        }
    }

    // Spreads everybody evenly over another number of teams, with as few as possible who have to change.
    private void Level()
    {
        foreach (Player member in world.Players)
        {
            Join(member);
        }

        while (Match.Kind == BattleKind.Teams)
        {
            Player[][] teams = [.. Enumerable.Range(1, Match.Teams).Select(team => world.Players.Where(member => Side.Of(member.State.Side).Team == team).ToArray()).OrderBy(team => team.Length)];

            if (teams[^1].Length - teams[0].Length < 2)
            {
                return;
            }

            Player moved = teams[^1][^1];
            moved.State.Side = 0;
            Join(moved);
        }
    }

    private void Calm(PlayerState state, PlayerAction action)
    {
        state.Action = action;
        state.Param = 0;
        state.ActionStart = world.Tick;
        state.ActionEnd = world.Tick;
        state.Target = 0;
        state.Gliding = false;
        state.Buffered = BufferedKind.None;
        state.ComboStep = 0;
        state.Reaction = ReactionKind.None;
        state.ReactionTarget = 0;
        state.RespawnAt = 0;
        state.HurtBy = 0;
        state.GuardedTick = 0;
        state.GuardWear = 0;
        state.FoughtTick = 0;
        state.StepFrom = 0;
    }

    private void Refresh(PlayerState state)
    {
        state.Health = state.MaxHealth;
        state.Magic = Tuning.MaxMagic;
        state.MagicChargeEnd = 0;
        state.Form = FormId.Base;
        state.FormEnd = 0;
        state.Surge = Tuning.StartSurge;
        state.Tonics = Kind.Tonics;
        state.Ethers = Kind.Ethers;
    }
}
