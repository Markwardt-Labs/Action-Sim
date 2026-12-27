namespace Markwardt.LingeringSky;

/// <summary>One battle from its first announcement to its last blow. The director begins it, steps it and takes over once it is decided.</summary>
/// <param name="world">The world it is fought in.</param>
internal abstract class Battle(World world)
{
    /// <summary>The world it is fought in.</summary>
    protected World World => world;

    /// <summary>The state of the match.</summary>
    protected MatchState Match => world.Match;

    /// <summary>What began the battle.</summary>
    protected Director Director => world.Director;

    /// <summary>The arena it is fought in.</summary>
    protected ArenaDefinition Arena => world.Content.Arenas.Find(world.Scene) ?? world.Content.Arenas.All[0];

    /// <summary>Sets everybody up and announces the battle.</summary>
    public abstract void Begin();

    /// <summary>Advances the battle by one tick, before anyone moves.</summary>
    public abstract void Step();

    /// <summary>Lets in somebody who came while the battle is under way. Unless a battle has a use for them they look on.</summary>
    /// <param name="player">The player.</param>
    public virtual void Admit(Player player)
        => Director.Bench(player);

    /// <summary>Goes on without somebody who has left.</summary>
    /// <param name="player">The player, who is no longer in the world.</param>
    public virtual void Release(Player player)
    {
    }

    /// <summary>Decides what comes of a player's fall.</summary>
    /// <param name="player">Who fell.</param>
    /// <param name="rival">The player who felled them, or null.</param>
    /// <returns>The score it was worth to the rival.</returns>
    public abstract int Fell(Player player, Player? rival);

    /// <summary>Picks where a fallen player comes back.</summary>
    /// <param name="player">The player.</param>
    /// <returns>The place.</returns>
    public virtual Vector3 Rise(Player player)
        => World.FreePlace(4, 4, 6, player);

    /// <summary>Adds what the battle has to tell to what the network carries.</summary>
    /// <param name="entities">The entities of the frame.</param>
    public virtual void Capture(Dictionary<int, EntityRecord> entities)
    {
    }

    /// <summary>Lets a fallen player come back after the usual wait, and leaves behind what they drop.</summary>
    /// <param name="player">The player.</param>
    protected void Await(Player player)
    {
        player.State.RespawnAt = World.Tick + Tuning.RespawnTicks;

        foreach (OrbKind kind in Enum.GetValues<OrbKind>())
        {
            World.Combat.Drop(kind, Tuning.KnockoutOrbs, player.State.Center);
        }
    }
}
