namespace Markwardt.ActionSim;

/// <summary>Runs the match: the lobby, the rounds with the monsters drawn for them, and the scores at the end.</summary>
internal sealed class Director(World world)
{
    private readonly int introTicks = SimTime.Ticks(3);
    private readonly int clearedTicks = SimTime.Ticks(4.5f);
    private readonly int resultsTicks = SimTime.Ticks(30);
    private readonly int restTicks = 30;
    private readonly int largestWave = 14;
    private readonly int nextWaveAt = 1;
    private readonly float clearedHeal = 0.3f;
    private readonly float threatPerPlayer = 0.5f;
    private readonly List<List<EnemyKind>> waiting = [];
    private bool hasBoss;

    private MatchState Match => world.Match;

    /// <summary>The round being played, or null in the lobby.</summary>
    public RoundDefinition? Round => Match.Round >= 1 && Match.Round <= world.Content.Rounds.All.Count ? world.Content.Rounds.All[Match.Round - 1] : null;

    /// <summary>Starts the match out of the lobby, or returns to the lobby once a match is over.</summary>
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
            case MatchPhase.Lobby:
                Match.Elapsed = 0;

                foreach (Player member in world.Players)
                {
                    Reset(member);
                }

                Open(1);
                return true;

            case MatchPhase.Results:
                EnterLobby();
                return true;

            default:
                return false;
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

            case MatchPhase.Intro when world.Tick >= Match.PhaseEnd:
                Enter(MatchPhase.Fight, 0);

                if (Round?.Boss is { } boss)
                {
                    world.SpawnEnemy(boss, Place(boss));
                }
                else
                {
                    Release();
                }

                break;

            case MatchPhase.Fight:
                Fight();
                break;

            case MatchPhase.Cleared when world.Tick >= Match.PhaseEnd:
                if (Match.Round >= world.Content.Rounds.All.Count)
                {
                    Enter(MatchPhase.Results, resultsTicks);
                }
                else
                {
                    Open(Match.Round + 1);
                }

                break;

            case MatchPhase.Results when world.Tick >= Match.PhaseEnd:
                EnterLobby();
                break;
        }

        Match.Remaining = Living() + (hasBoss ? 0 : waiting.Sum(wave => wave.Count));
    }

    private int Living()
        => world.Enemies.Count(enemy => enemy.Definition.IsFoe && enemy.State.Action != EnemyAction.Dying);

    private void Fight()
    {
        Match.Elapsed++;
        int living = Living();
        bool isDue = hasBoss
            ? world.Enemies.Any(enemy => enemy.Definition.Weight == EnemyWeight.Boss && enemy.IsDesperate && enemy.State.Action != EnemyAction.Dying)
            : living <= nextWaveAt;

        if (waiting.Count > 0 && isDue)
        {
            Release();
            return;
        }

        if (living > 0 || (waiting.Count > 0 && !hasBoss) || world.Enemies.Any(enemy => enemy.Definition.IsFoe))
        {
            return;
        }

        waiting.Clear();
        Enter(MatchPhase.Cleared, clearedTicks);

        foreach (Player member in world.Players)
        {
            if (member.State.IsAlive)
            {
                member.State.Health = Math.Min(Tuning.MaxHealth, member.State.Health + (int)(Tuning.MaxHealth * clearedHeal));
            }
        }
    }

    // The lobby is for practice: whatever is spent there comes back, and a post stands in the middle to be struck.
    private void Rest()
    {
        if (!world.Enemies.Any(enemy => enemy.Definition.Kind == EnemyKind.Dummy))
        {
            world.SpawnEnemy(EnemyKind.Dummy, Vector3.Zero);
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

            state.Health = Math.Min(Tuning.MaxHealth, state.Health + 10);
            state.Surge = Math.Min(Tuning.MaxSurge, state.Surge + 10);
            state.Tonics = Tuning.Tonics;
            state.Ethers = Tuning.Ethers;

            if (!state.IsCharging)
            {
                state.Magic = Math.Min(Tuning.MaxMagic, state.Magic + 5);
            }
        }
    }

    private void EnterLobby()
    {
        world.Clear();
        waiting.Clear();
        hasBoss = false;
        Match.Round = 0;
        Enter(MatchPhase.Lobby, 0);
    }

    private void Open(int round)
    {
        world.Clear();
        Match.Round = round;
        RoundDefinition definition = world.Content.Rounds.All[round - 1];
        hasBoss = definition.Boss is not null;
        waiting.Clear();

        for (int wave = 0; wave < definition.Waves; wave++)
        {
            waiting.Add(Draw(definition, wave == 0));
        }

        Enter(MatchPhase.Intro, introTicks);
    }

    private void Enter(MatchPhase phase, int duration)
    {
        Match.Phase = phase;
        Match.PhaseStart = world.Tick;
        Match.PhaseEnd = world.Tick + duration;
    }

    private void Reset(Player member)
    {
        PlayerState state = member.State;

        if (!state.IsAlive)
        {
            world.Combat.Respawn(member);
        }

        state.Health = Tuning.MaxHealth;
        state.Magic = Tuning.MaxMagic;
        state.MagicChargeEnd = 0;
        state.Form = FormId.Base;
        state.FormEnd = 0;
        state.Surge = Tuning.StartSurge;
        state.Tonics = Tuning.Tonics;
        state.Ethers = Tuning.Ethers;
        state.Score = 0;
        state.Defeats = 0;
        state.Knockouts = 0;
        state.Falls = 0;
        state.Damage = 0;
    }

    // Monsters are drawn at random until the wave holds as much threat as the round allows, which is more the more players there are.
    private List<EnemyKind> Draw(RoundDefinition round, bool isFirst)
    {
        float threat = round.Threat * (1 + (threatPerPlayer * Math.Max(world.Players.Count - 1, 0)));
        List<EnemyKind> drawn = [];

        if (isFirst && round.Pool.Count > 0)
        {
            drawn.Add(round.Pool[^1]);
            threat -= world.Content.Enemies[round.Pool[^1]].Threat;
        }

        while (drawn.Count < largestWave)
        {
            float room = threat;
            EnemyKind[] fitting = [.. round.Pool.Where(kind => world.Content.Enemies[kind].Threat is > 0 and float cost && cost <= room)];

            if (fitting.Length == 0)
            {
                break;
            }

            EnemyKind kind = fitting[world.Random.Next(fitting.Length)];
            drawn.Add(kind);
            threat -= world.Content.Enemies[kind].Threat;
        }

        return drawn;
    }

    private void Release()
    {
        if (waiting.Count == 0)
        {
            return;
        }

        foreach (EnemyKind kind in waiting[0])
        {
            world.SpawnEnemy(kind, Place(kind));
        }

        waiting.RemoveAt(0);
    }

    // Monsters enter at random places away from the players and from each other, and a boss enters across the plaza from them.
    private Vector3 Place(EnemyKind kind)
    {
        if (world.Content.Enemies[kind].Weight == EnemyWeight.Boss)
        {
            Vector3 middle = Vector3.Zero;

            foreach (Player member in world.Players)
            {
                middle += Heading.Flat(member.State.Position) / world.Players.Count;
            }

            return (middle.Length() > 1 ? -middle.Normalized() : Vector3.Forward) * 7;
        }

        return world.FreePlace(7, Tuning.ArenaRadius - 3, 3);
    }
}
