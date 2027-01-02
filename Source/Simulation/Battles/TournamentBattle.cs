namespace Markwardt.LingeringSky;

/// <summary>
/// Bouts until one is left. They are fought at the same time on courts of their own, as many as the arena has, and the next one
/// begins as soon as both sides and a court are free. Everyone else looks on, and the last bout has the arena to itself.
/// </summary>
internal sealed class TournamentBattle(World world) : Battle(world)
{
    private readonly int introTicks = SimTime.Ticks(5);
    private readonly int readyTicks = SimTime.Ticks(4.5f);
    private readonly int finalTicks = SimTime.Ticks(6);
    private readonly int overTicks = SimTime.Ticks(3.5f);
    private readonly int vigor = 2;
    private readonly float apart = 0.5f;
    private readonly float aside = 1.3f;
    private readonly List<Entrant> entrants = [];
    private readonly List<Bout> bouts = [];

    private Bout Final => bouts[^1];

    /// <inheritdoc />
    public override void Begin()
    {
        Player[] drawn = [.. World.Players];
        World.Random.Shuffle(drawn);

        // Two alone are opponents rather than partners.
        foreach (Player[] members in drawn.Chunk(drawn.Length > Match.Partners ? Match.Partners : 1))
        {
            entrants.Add(new Entrant(members));
        }

        foreach (Player player in drawn)
        {
            Director.Bench(player);
        }

        Draw();
        Director.Enter(MatchPhase.Intro, introTicks);
        Reckon();
    }

    /// <inheritdoc />
    public override void Step()
    {
        if (Match.Phase == MatchPhase.Intro && World.Tick >= Match.PhaseEnd)
        {
            Director.Enter(MatchPhase.Fight, 0);
        }

        if (Match.Phase != MatchPhase.Fight)
        {
            return;
        }

        Match.Elapsed++;

        foreach (Bout bout in bouts)
        {
            Step(bout);
        }

        foreach (Bout bout in bouts.Where(bout => bout.State.Phase == BoutPhase.Waiting))
        {
            Call(bout);
        }

        Reckon();

        if (Final.State.Phase == BoutPhase.Done)
        {
            Crown();
        }
    }

    /// <inheritdoc />
    public override void Release(Player player)
    {
        foreach (Entrant entrant in entrants)
        {
            entrant.Part(player);
        }

        foreach (Bout bout in bouts)
        {
            bout.Tell();
        }
    }

    /// <inheritdoc />
    public override int Fell(Player player, Player? rival)
        => 0;

    /// <inheritdoc />
    public override void Capture(Dictionary<int, EntityRecord> entities)
    {
        foreach (Bout bout in bouts)
        {
            entities[bout.Id] = new EntityRecord(EntityType.Bout, StateCodec<BoutState>.Write(bout.State));
        }
    }

    // Lays out every bout there will be. Where the entrants do not fill the first stage, some pass it without a fight, spread so that no two of them meet right after.
    private void Draw()
    {
        int size = 2;

        while (size < entrants.Count)
        {
            size *= 2;
        }

        List<int> seeds = [0];

        while (seeds.Count < size)
        {
            int next = seeds.Count * 2;
            seeds = [.. seeds.SelectMany(seed => new[] { seed, next - 1 - seed })];
        }

        for ((int stage, int count) = (1, size / 2); count > 0; stage++, count /= 2)
        {
            for (int number = 0; number < count; number++)
            {
                bouts.Add(new Bout(World.NewId(), stage, number));
            }
        }

        for (int index = 0; index < size / 2; index++)
        {
            bouts[index].Seat(1, entrants.ElementAtOrDefault(seeds[index * 2]));
            bouts[index].Seat(2, entrants.ElementAtOrDefault(seeds[(index * 2) + 1]));
        }
    }

    private void Step(Bout bout)
    {
        BoutState state = bout.State;

        switch (state.Phase)
        {
            case BoutPhase.Ready when World.Tick >= state.PhaseEnd || IsForfeit(bout):
                bout.Dealt = (bout.First?.Dealt ?? 0, bout.Second?.Dealt ?? 0);
                SetRing(bout, state.Court);
                Enter(bout, BoutPhase.Fight, SimTime.Ticks(Match.Time));
                break;

            case BoutPhase.Fight:
                bool isFirstUp = bout.First?.IsStanding == true;
                bool isSecondUp = bout.Second?.IsStanding == true;

                if (!isFirstUp || !isSecondUp || World.Tick >= state.PhaseEnd)
                {
                    Score(bout, isFirstUp != isSecondUp ? isFirstUp ? 1 : 2 : Ahead(bout));
                }

                break;

            case BoutPhase.Over when World.Tick >= state.PhaseEnd:
                World.Quench(bout.Fighters);

                if (state.Winner == 0)
                {
                    Prepare(bout);
                }
                else
                {
                    Close(bout);
                }

                break;
        }
    }

    // Has a bout fought once both sides are known and a court is free. The last one waits for all others and gets the middle.
    private void Call(Bout bout)
    {
        BoutState state = bout.State;
        bool isKnown = state.Stage == 1 || bouts.Where(before => before.State.Stage == state.Stage - 1 && before.State.Number / 2 == state.Number).All(before => before.State.Phase == BoutPhase.Done);

        if (!isKnown)
        {
            return;
        }

        if (IsForfeit(bout))
        {
            state.IsFree = true;
            state.Winner = bout.First is { IsGone: false } ? 1 : 2;
            Close(bout);
            return;
        }

        int court = bout == Final ? 1 : Enumerable.Range(2, Arena.Courts.Count - 1).FirstOrDefault(number => bouts.All(other => !other.State.IsOn || other.State.Court != number));

        if (court > 0)
        {
            state.Court = court;
            Prepare(bout);
        }
    }

    // Puts both sides on their marks, face to face and whole again. Everyone has more health than usual, or a single combo would decide a bout, and whoever has no partner against two has that of two.
    private void Prepare(Bout bout)
    {
        Court court = Arena.Courts[bout.State.Court - 1];
        int wait = bout == Final && bout.State is { FirstWins: 0, SecondWins: 0 } ? finalTicks : readyTicks;
        Vector3 across = court.Middle == Vector2.Zero ? Vector3.Right : Heading.Right(Heading.Of(court.Center));

        foreach ((Entrant? entrant, Entrant? other, int team, float sign) in new[] { (bout.First, bout.Second, 1, -1f), (bout.Second, bout.First, 2, 1f) })
        {
            for (int index = 0; index < (entrant?.Members.Count ?? 0); index++)
            {
                Player player = entrant!.Members[index];
                float yaw = Heading.Of(across * -sign);
                Vector3 place = court.Center + (across * sign * court.Radius * apart) + (Heading.Right(yaw) * (entrant.Members.Count > 1 ? (index * 2) - 1 : 0) * aside);
                player.State.MaxHealth = Tuning.MaxHealth * vigor * (entrant.Members.Count < other?.Members.Count ? 2 : 1);
                Director.Field(player, place, yaw, new Side(0, team), bout.State.Court, wait);
            }

            entrant?.Brace();
        }

        Enter(bout, BoutPhase.Ready, wait);
    }

    private void Score(Bout bout, int winner)
    {
        BoutState state = bout.State;
        state.FirstWins += winner == 1 ? 1 : 0;
        state.SecondWins += winner == 2 ? 1 : 0;
        int wins = winner == 1 ? state.FirstWins : state.SecondWins;
        state.Winner = wins >= Math.Max(Match.Goal, 1) || IsForfeit(bout) ? winner : 0;
        SetRing(bout, 0);
        Enter(bout, BoutPhase.Over, overTicks);
    }

    private void Close(Bout bout)
    {
        BoutState state = bout.State;
        state.Phase = BoutPhase.Done;

        if (bout == Final)
        {
            return;
        }

        foreach (Player player in bout.Fighters)
        {
            Director.Bench(player);
        }

        foreach (Player player in bout.Winner?.Members ?? [])
        {
            player.State.Score = state.Stage;
        }

        bouts.First(next => next.State.Stage == state.Stage + 1 && next.State.Number == state.Number / 2).Seat((state.Number % 2) + 1, bout.Winner);
    }

    // Whoever has the greater share of their health left is ahead, then whoever dealt more, and in the end the lot decides.
    private int Ahead(Bout bout)
    {
        float health = (bout.First?.Health ?? 0) - (bout.Second?.Health ?? 0);
        int dealt = (bout.First?.Dealt ?? 0) - bout.Dealt.First - ((bout.Second?.Dealt ?? 0) - bout.Dealt.Second);
        return MathF.Abs(health) > 0.001f ? health > 0 ? 1 : 2 : dealt != 0 ? dealt > 0 ? 1 : 2 : World.Random.Next(2) + 1;
    }

    private void Crown()
    {
        foreach (Player player in Final.Winner?.Members ?? [])
        {
            player.State.Score = Final.State.Stage;
        }

        Director.Finish(Final.Winner?.Members.FirstOrDefault()?.Id ?? 0);
    }

    private void Reckon()
    {
        Match.Remaining = bouts.Count(bout => bout.State.Phase != BoutPhase.Done && !(bout.State.Stage == 1 && IsForfeit(bout)));
        Match.Round = bouts.FirstOrDefault(bout => bout.State.Phase != BoutPhase.Done)?.State.Stage ?? Final.State.Stage;
    }

    private bool IsForfeit(Bout bout)
        => bout.First is null or { IsGone: true } || bout.Second is null or { IsGone: true };

    private void SetRing(Bout bout, int ring)
    {
        foreach (Player player in bout.Fighters)
        {
            player.State.Side = new Side(ring, Side.Of(player.State.Side).Team).Code;
        }
    }

    private void Enter(Bout bout, BoutPhase phase, int ticks)
    {
        bout.State.Phase = phase;
        bout.State.PhaseStart = World.Tick;
        bout.State.PhaseEnd = World.Tick + ticks;
    }
}
