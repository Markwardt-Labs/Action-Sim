namespace Markwardt.LingeringSky;

/// <summary>Draws the monsters that enter a battle, and the places they enter at.</summary>
internal sealed class MonsterWaves(World world)
{
    private readonly float threatPerPlayer = 0.5f;
    private readonly float strengthPerPlayer = 0.3f;
    private readonly float bossPerPlayer = 0.6f;
    private readonly int strengthenedPlayers = 6;
    private readonly int playersPerBoss = 8;
    private readonly float toughest = 3;
    private readonly float bossDistance = 7;

    /// <summary>
    /// Draws a wave at random until it holds as much threat as the round allows, which is more the more players there are. Past the
    /// number the arena has room for, the monsters get tougher instead of more.
    /// </summary>
    /// <param name="round">The round.</param>
    /// <param name="isFirst">Whether it is the first wave, which always holds the newest kind.</param>
    /// <param name="players">The number of players.</param>
    /// <param name="most">The most monsters there is room for.</param>
    /// <returns>The monsters and the factor on their health.</returns>
    public (IReadOnlyList<EnemyKind> Kinds, float Strength) Draw(RoundDefinition round, bool isFirst, int players, int most)
    {
        float wanted = round.Threat * (1 + (threatPerPlayer * Math.Max(players - 1, 0)));
        float threat = wanted;
        List<EnemyKind> drawn = [];

        if (isFirst && round.Pool.Count > 0)
        {
            drawn.Add(round.Pool[^1]);
            threat -= world.Content.Enemies[round.Pool[^1]].Threat;
        }

        while (drawn.Count < most)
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

        float crowd = 1 + (strengthPerPlayer * (Math.Clamp(players, 1, strengthenedPlayers) - 1));
        return (drawn, crowd * (drawn.Count < most ? 1 : Math.Clamp(wanted / (wanted - threat), 1, toughest)));
    }

    /// <summary>Tells how many of a boss there are for a number of players, and how tough each is.</summary>
    /// <param name="players">The number of players.</param>
    /// <returns>The number of bosses and the factor on their health.</returns>
    public (int Count, float Strength) Bosses(int players)
    {
        int count = 1 + ((Math.Max(players, 1) - 1) / playersPerBoss);
        return (count, 1 + (bossPerPlayer * (((float)Math.Max(players, 1) / count) - 1)));
    }

    /// <summary>Lets monsters enter at random places away from the players and from each other.</summary>
    /// <param name="kinds">The monsters.</param>
    /// <param name="strength">The factor on their health.</param>
    public void Release(IEnumerable<EnemyKind> kinds, float strength)
    {
        foreach (EnemyKind kind in kinds)
        {
            world.SpawnEnemy(kind, world.FreePlace(7, 3, 3), strength);
        }
    }

    /// <summary>Lets the bosses enter across the arena from the players, side by side.</summary>
    /// <param name="kind">The boss.</param>
    /// <param name="players">The players they are for.</param>
    public void Challenge(EnemyKind kind, IReadOnlyList<Player> players)
    {
        (int count, float strength) = Bosses(players.Count);
        Vector3 middle = Vector3.Zero;

        foreach (Player player in players)
        {
            middle += Heading.Flat(player.State.Position) / players.Count;
        }

        float yaw = Heading.Of(middle.Length() > 1 ? -middle : Vector3.Forward);

        for (int index = 0; index < count; index++)
        {
            world.SpawnEnemy(kind, Heading.Forward(yaw + ((index - ((count - 1) * 0.5f)) * 1.2f)) * (bossDistance + (count - 1)), strength);
        }
    }
}
