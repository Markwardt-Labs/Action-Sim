namespace Markwardt.LingeringSky;

/// <summary>Everyone together against the rounds of monsters. Nobody loses: whoever falls comes back, and the scores are for bragging.</summary>
internal sealed class RoundsBattle(World world) : Battle(world)
{
    private readonly int introTicks = SimTime.Ticks(3);
    private readonly int clearedTicks = SimTime.Ticks(4.5f);
    private readonly int nextWaveAt = 1;
    private readonly float clearedHeal = 0.3f;
    private readonly MonsterWaves monsters = new(world);
    private readonly List<(IReadOnlyList<EnemyKind> Kinds, float Strength)> waiting = [];
    private bool hasBoss;

    /// <inheritdoc />
    public override void Begin()
        => Open(1);

    /// <inheritdoc />
    public override void Step()
    {
        switch (Match.Phase)
        {
            case MatchPhase.Intro when World.Tick >= Match.PhaseEnd:
                Director.Enter(MatchPhase.Fight, 0);

                if (Director.Round?.Boss is { } boss)
                {
                    monsters.Challenge(boss, World.Players);
                }
                else
                {
                    Release();
                }

                break;

            // When only those are left who came too late, the round begins anew with them.
            case MatchPhase.Fight when World.Players.Count > 0 && World.Players.All(player => player.State.IsWatching):
                Open(Match.Round);
                break;

            case MatchPhase.Fight:
                Fight();
                break;

            case MatchPhase.Cleared when World.Tick >= Match.PhaseEnd:
                if (Match.Round >= World.Content.Rounds.All.Count)
                {
                    Director.Finish(0);
                }
                else
                {
                    Open(Match.Round + 1);
                }

                break;
        }

        Match.Remaining = Living() + (hasBoss ? 0 : waiting.Sum(wave => wave.Kinds.Count));
    }

    /// <inheritdoc />
    public override void Admit(Player player)
    {
        if (Match.Phase == MatchPhase.Fight)
        {
            Director.Bench(player);
        }
    }

    /// <inheritdoc />
    public override int Fell(Player player, Player? rival)
    {
        Await(player);
        return 0;
    }

    private int Living()
        => World.Enemies.Count(enemy => enemy.Definition.IsFoe && enemy.State.Action != EnemyAction.Dying);

    private void Open(int round)
    {
        World.Clear();
        Match.Round = round;
        RoundDefinition definition = World.Content.Rounds.All[round - 1];
        hasBoss = definition.Boss is not null;
        waiting.Clear();

        // Whoever came while the last round was fought joins in now.
        foreach (Player late in World.Players.Where(player => player.State.IsWatching))
        {
            Director.Field(late, Rise(late), late.State.Yaw, default);
        }

        for (int wave = 0; wave < definition.Waves; wave++)
        {
            waiting.Add(monsters.Draw(definition, wave == 0, World.Players.Count, Arena.Monsters));
        }

        Director.Enter(MatchPhase.Intro, introTicks);
    }

    private void Fight()
    {
        Match.Elapsed++;
        int living = Living();
        bool isDue = hasBoss
            ? World.Enemies.Any(enemy => enemy.Definition.Weight == EnemyWeight.Boss && enemy.IsDesperate && enemy.State.Action != EnemyAction.Dying)
            : living <= nextWaveAt;

        if (waiting.Count > 0 && isDue)
        {
            Release();
            return;
        }

        if (living > 0 || (waiting.Count > 0 && !hasBoss) || World.Enemies.Any(enemy => enemy.Definition.IsFoe))
        {
            return;
        }

        waiting.Clear();
        Director.Enter(MatchPhase.Cleared, clearedTicks);

        foreach (Player member in World.Standing)
        {
            member.State.Health = Math.Min(member.State.MaxHealth, member.State.Health + (int)(member.State.MaxHealth * clearedHeal));
        }
    }

    private void Release()
    {
        if (waiting.Count > 0)
        {
            monsters.Release(waiting[0].Kinds, waiting[0].Strength);
            waiting.RemoveAt(0);
        }
    }
}
