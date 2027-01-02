namespace Markwardt.LingeringSky;

/// <summary>Looks after the heroes: helps them out of the water, brings them back when they leave town, and lets friends help each other up.</summary>
/// <param name="world">The world.</param>
/// <param name="story">The story.</param>
internal sealed class Rescue(World world, StoryDirector story)
{
    private readonly int wetTicks = 46;
    private readonly int riseTicks = 34;
    private readonly int markTicks = 12;
    private readonly float under = 0.3f;
    private readonly float raisedShare = 0.5f;
    private readonly int quietPace = 4;
    private readonly float tallest = 4;
    private readonly float deepest = 20;

    private readonly HashSet<string> closed = [];

    /// <summary>Somebody walked into a fold of the ground.</summary>
    public event Action<Player, Fold>? Folded;

    /// <summary>Opens every fold again and lets nobody wait for one any more, when the story jumps to another part.</summary>
    public void Reset()
    {
        closed.Clear();
        Folded = null;
    }

    /// <summary>Opens or closes a fold of the ground.</summary>
    /// <param name="name">Its name.</param>
    /// <param name="isOpen">Whether it leads elsewhere from now on.</param>
    public void Set(string name, bool isOpen)
    {
        if (isOpen)
        {
            closed.Remove(name);
        }
        else
        {
            closed.Add(name);
        }
    }

    /// <summary>Advances by one tick, after everyone has moved.</summary>
    public void Step()
    {
        foreach (Player player in world.Players)
        {
            if (player.State.Riding != 0)
            {
                Tow(player);
            }
            else
            {
                Dry(player);
            }

            if (player.State.Action == PlayerAction.Fallen)
            {
                Tend(player);
            }

            StateCodec<PlayerState>.Round(player.State);
        }
    }

    /// <summary>Sets a hero down somewhere.</summary>
    /// <param name="player">The hero.</param>
    /// <param name="place">Where. The hero is put on the ground below it.</param>
    /// <param name="yaw">Which way the hero looks.</param>
    public void Put(Player player, Vector3 place, float yaw)
    {
        PlayerState state = player.State;
        state.Riding = 0;
        state.Position = world.Ground.Settle(place + new Vector3(0, 0.6f, 0));
        state.Yaw = yaw;
        state.Velocity = Vector3.Zero;
        state.Grounded = true;
        state.Gliding = false;
        player.Dry = state.Position;
        player.WetSince = 0;
        StateCodec<PlayerState>.Round(state);
    }

    /// <summary>Sets a hero down at somebody's side, or where that one last stood when there is no ground to stand on beside them.</summary>
    /// <param name="player">The hero.</param>
    /// <param name="friend">The one to be brought to.</param>
    public void Bring(Player player, Player friend)
    {
        PlayerState near = friend.State;
        Vector3 beside = world.Ground.Settle(near.Position + (Heading.Right(near.Yaw) * 0.9f) + new Vector3(0, 0.6f, 0));
        bool isFirm = near is { Riding: 0, Grounded: true } && friend.WetSince == 0 && !world.Ground.IsDeep(beside) && MathF.Abs(beside.Y - near.Position.Y) < 0.6f;
        Put(player, isFirm ? beside : friend.Dry, near.Yaw);
    }

    /// <summary>Helps a fallen hero up.</summary>
    /// <param name="player">The hero.</param>
    /// <param name="share">How much of the hero's health comes back.</param>
    public void Lift(Player player, float share)
    {
        PlayerState state = player.State;

        if (state.IsAlive)
        {
            return;
        }

        Rise(state);
        state.Health = Math.Max((int)(state.MaxHealth * share), 1);
        state.SafeUntil = world.Tick + Tuning.RespawnSafeTicks;
        world.Emit(GameEventKind.Raised, target: player.Id, position: state.Position);
    }

    private void Rise(PlayerState state)
    {
        state.Action = PlayerAction.Down;
        state.Param = 1;
        state.ActionStart = world.Tick;
        state.ActionEnd = world.Tick + riseTicks;
        state.Velocity = Vector3.Zero;
        state.Buffered = BufferedKind.None;
    }

    private void Tend(Player player)
    {
        PlayerState state = player.State;
        bool isHelped = world.Standing.Any(friend => !friend.State.IsReeling && friend.State.Position.DistanceTo(state.Position) < Tuning.RaiseReach);

        // With nothing left to fight a fallen hero comes round alone, only slower, so that nobody has to wait for a friend who does not come.
        bool isQuiet = world.Enemies.All(enemy => !enemy.Definition.IsFoe || enemy.State.Action == EnemyAction.Dying);
        state.Param = isHelped ? state.Param + 1 : !isQuiet ? Math.Max(state.Param - 2, 0) : world.Tick % quietPace == 0 ? state.Param + 1 : state.Param;

        if (state.Param >= Tuning.RaiseTicks)
        {
            Lift(player, raisedShare);
        }
    }

    private void Dry(Player player)
    {
        PlayerState state = player.State;
        Ground ground = world.Ground;

        if (player.WetSince != 0)
        {
            if (world.Tick - player.WetSince >= wetTicks)
            {
                Put(player, player.Dry, state.Yaw);

                // Somebody who was struck down meanwhile is only brought ashore, where a friend can get at them.
                if (state.IsAlive)
                {
                    Rise(state);
                    state.SafeUntil = world.Tick + Tuning.RespawnSafeTicks;
                }
            }

            return;
        }

        // Where there is no water or mist, whoever is far below where they last stood has slipped out of the world.
        if (state.Position.Y < (ground.Sink ?? player.Dry.Y - deepest) - under && state.IsAlive)
        {
            player.WetSince = world.Tick;
            state.Action = PlayerAction.Tumble;
            state.ActionStart = world.Tick;
            state.ActionEnd = world.Tick;
            world.Emit(GameEventKind.Splashed, target: player.Id, flags: ground.IsWater ? 0 : 1, position: state.Position with { Y = ground.IsWater ? 0 : state.Position.Y });
        }
        else if (world.Tick % markTicks == 0 && state.Grounded && !ground.IsDeep(state.Position))
        {
            player.Dry = state.Position;
        }

        Return(player);
    }

    // Behind a fence nothing folds: a hero who was taken out of a fight could not come back to it.
    private void Return(Player player)
    {
        if (player.State.Fence > 0)
        {
            return;
        }

        foreach (Fold fold in world.Content.Places.Plan(world.Scene)?.Folds ?? [])
        {
            if (!closed.Contains(fold.Name) && Heading.FlatDistance(player.State.Position, fold.Middle) < fold.Radius && MathF.Abs(player.State.Position.Y - fold.Middle.Y) < tallest)
            {
                Put(player, fold.To, fold.Yaw);
                Folded?.Invoke(player, fold);
                return;
            }
        }
    }

    // The punt lies under whoever stands in it.
    private void Tow(Player player)
    {
        if (story.FindProp(player.State.Riding) is not { } punt)
        {
            player.State.Riding = 0;
            return;
        }

        Rect2 bounds = world.Ground.Bounds.Grow(-9);
        Vector3 place = player.State.Position;

        if (!bounds.HasPoint(new Vector2(place.X, place.Z)))
        {
            // Pushed out onto the open mere, a punt slides back in through the reeds.
            player.State.Position = new Vector3(-112, place.Y, 44);
            player.State.Yaw = 0.9f;
            player.State.Velocity = Vector3.Zero;
        }

        punt.State.Position = Heading.Flat(player.State.Position);
        punt.State.Yaw = player.State.Yaw;
    }
}
