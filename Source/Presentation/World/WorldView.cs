namespace Markwardt.ActionSim;

/// <summary>
/// Shows a match as a client knows it. Everything but the client's own player is shown a few ticks in the past, blended between the
/// two snapshots around that moment; the own player is shown where it is predicted to be right now.
/// </summary>
/// <param name="views">Makes the bodies.</param>
/// <param name="content">The game content.</param>
/// <param name="effects">Where sparks go.</param>
internal sealed partial class WorldView(IWorldViews views, IGameContent content, EffectLayer effects) : Node3D, IBattleSight
{
    private readonly FrameReader reader = new();
    private readonly Dictionary<int, PlayerView> players = [];
    private readonly Dictionary<int, EnemyView> enemies = [];
    private readonly Dictionary<int, ProjectileView> projectiles = [];
    private readonly Dictionary<int, ZoneView> zones = [];
    private readonly Dictionary<int, OrbView> orbs = [];
    private readonly Dictionary<int, Vector3> centers = [];
    private readonly List<TargetInfo> targets = [];
    private readonly List<ScoreLine> scores = [];
    private readonly float farthestStep = 6;

    /// <summary>An orb reached whoever gathered it. The place is where.</summary>
    public event Action<Vector3>? Gathered;

    /// <summary>A monster let a projectile fly. The place is where it set out.</summary>
    public event Action<Vector3>? Fired;

    /// <summary>The state of the match.</summary>
    public MatchState Match { get; private set; } = new();

    /// <inheritdoc />
    public PlayerState? Self { get; private set; }

    /// <summary>The entity of the client's own player.</summary>
    public int SelfId { get; private set; }

    /// <inheritdoc />
    public Vector3 SelfPosition { get; private set; }

    /// <summary>The moment the rest of the world is shown at, in ticks.</summary>
    public double Tick { get; private set; }

    /// <inheritdoc />
    public IReadOnlyList<TargetInfo> Targets => targets;

    /// <summary>The players, best score first.</summary>
    public IReadOnlyList<ScoreLine> Scores => scores;

    /// <summary>Gets the body of a player.</summary>
    /// <param name="id">The entity.</param>
    /// <returns>The body, or null when there is none.</returns>
    public PlayerView? Player(int id)
        => players.GetValueOrDefault(id);

    /// <summary>Gets the body of a monster.</summary>
    /// <param name="id">The entity.</param>
    /// <returns>The body, or null when there is none.</returns>
    public EnemyView? Enemy(int id)
        => enemies.GetValueOrDefault(id);

    /// <summary>Gets where the middle of someone's body is shown.</summary>
    /// <param name="id">The entity.</param>
    /// <returns>The place, or null when nobody like that is shown.</returns>
    public Vector3? CenterOf(int id)
        => centers.TryGetValue(id, out Vector3 center) ? center : null;

    /// <summary>Gets the color someone's effects are shown in.</summary>
    /// <param name="id">The entity.</param>
    /// <returns>The color of a player's blade, or white for anyone else.</returns>
    public Color EdgeOf(int id)
        => players.TryGetValue(id, out PlayerView? player) ? player.Edge : Colors.White;

    /// <summary>Shows the world as the client knows it at this moment.</summary>
    /// <param name="client">The client.</param>
    /// <param name="delta">The seconds since the last call.</param>
    public void Update(GameClient client, float delta)
    {
        (WorldFrame fromFrame, WorldFrame toFrame, float weight) = client.Frames.Around(client.Timeline.RenderTick);

        if (toFrame.Tick == 0)
        {
            return;
        }

        DecodedFrame from = reader.Read(fromFrame);
        DecodedFrame to = reader.Read(toFrame);
        double tick = from.Tick + ((to.Tick - from.Tick) * (double)weight);
        Tick = tick;
        Match = to.Match;
        SelfId = client.PlayerId;
        centers.Clear();
        targets.Clear();
        scores.Clear();
        ShowPlayers(client, from, to, weight, tick, delta);
        ShowEnemies(from, to, weight, tick, delta);
        ShowProjectiles(from, to, weight, delta);
        ShowZones(from, to, weight, tick, delta);
        ShowOrbs(to, tick, delta);
        scores.Sort((a, b) => b.State.Score != a.State.Score ? b.State.Score.CompareTo(a.State.Score) : a.Id.CompareTo(b.Id));
    }

    private void ShowPlayers(GameClient client, DecodedFrame from, DecodedFrame to, float weight, double tick, float delta)
    {
        foreach ((int id, PlayerState newest) in to.Players)
        {
            RosterName roster = client.Roster.GetValueOrDefault(id, new RosterName("Player", Appearance.Plain));
            PlayerView view = Find(players, id, () => views.Player());
            scores.Add(new ScoreLine(id, roster.Name, roster.Look, newest));

            if (id == client.PlayerId && client.Prediction is { } prediction)
            {
                double now = client.PredictedTick;
                float share = Math.Clamp((float)(now - (prediction.Tick - 1)), 0, 1);
                PlayerState shown = prediction.State.ActionStart <= now ? prediction.State : prediction.Previous;
                bool isJump = prediction.Previous.Position.DistanceTo(prediction.State.Position) > farthestStep;
                Vector3 place = (isJump ? prediction.State.Position : prediction.Previous.Position.Lerp(prediction.State.Position, share)) + prediction.Error;
                float yaw = prediction.Previous.Yaw + (Heading.Wrap(prediction.State.Yaw - prediction.Previous.Yaw) * share);
                view.Show(shown, place, yaw, now, roster.Look, "", delta);
                Self = prediction.State;
                SelfPosition = place;
                centers[id] = view.Chest;
                continue;
            }

            (PlayerState state, Vector3 position, float facing) = Blend(from.Players.GetValueOrDefault(id), newest, weight, tick, state => state.Position, state => state.Yaw, state => state.ActionStart);
            view.Show(state, position, facing, tick, roster.Look, roster.Name, delta);
            centers[id] = view.Chest;

            if (state.IsAlive)
            {
                targets.Add(new TargetInfo(id, true, view.Chest, Tuning.PlayerHeight, roster.Name, state.Health, Tuning.MaxHealth, 1, false));
            }
        }

        Drop(players, to.Players, null);
    }

    private void ShowEnemies(DecodedFrame from, DecodedFrame to, float weight, double tick, float delta)
    {
        foreach ((int id, EnemyState newest) in to.Enemies)
        {
            EnemyView view = Find(enemies, id, () => views.Enemy(newest.Kind));
            (EnemyState state, Vector3 position, float facing) = Blend(from.Enemies.GetValueOrDefault(id), newest, weight, tick, state => state.Position, state => state.Yaw, state => state.ActionStart);
            view.Show(state, position, facing, tick, delta);
            centers[id] = view.Center;

            if (state.IsTargetable)
            {
                targets.Add(new TargetInfo(id, false, view.Center, view.Definition.Height, view.Definition.Name, state.Health, state.MaxHealth, view.Definition.Bars, view.Definition.IsFoe));
            }
        }

        Drop(enemies, to.Enemies, null);
    }

    private void ShowProjectiles(DecodedFrame from, DecodedFrame to, float weight, float delta)
    {
        foreach ((int id, ProjectileState newest) in to.Projectiles)
        {
            ProjectileView view = Find(projectiles, id, () =>
            {
                // A player's shot is heard with its move, a monster's when it appears.
                if (newest.IsHostile)
                {
                    Fired?.Invoke(newest.Position);
                }

                return views.Projectile(newest.Kind, effects);
            });
            Vector3 position = from.Projectiles.TryGetValue(id, out ProjectileState? before) ? before.Position.Lerp(newest.Position, weight) : newest.Position;
            view.Show(newest, position, delta);
        }

        Drop(projectiles, to.Projectiles, gone => gone.Burst());
    }

    private void ShowZones(DecodedFrame from, DecodedFrame to, float weight, double tick, float delta)
    {
        foreach ((int id, ZoneState newest) in to.Zones)
        {
            ZoneView view = Find(zones, id, () => views.Zone(newest.Kind, effects));
            bool follows = content.Zones[newest.Kind].FollowsOwner && newest.Owner != 0 && centers.ContainsKey(newest.Owner);
            Vector3 position = from.Zones.TryGetValue(id, out ZoneState? before) ? before.Position.Lerp(newest.Position, weight) : newest.Position;

            // What goes along with a player is shown on the player, who may be predicted ahead of what the host told.
            if (follows && players.TryGetValue(newest.Owner, out PlayerView? owner))
            {
                position = owner.Position;
            }

            view.Show(newest, position, tick, delta);
        }

        Drop(zones, to.Zones, null);
    }

    private void ShowOrbs(DecodedFrame to, double tick, float delta)
    {
        foreach ((int id, OrbState state) in to.Orbs)
        {
            OrbView view = Find(orbs, id, () => views.Orb(state.Kind, effects));
            view.Show(state, tick, state.Collector != 0 ? CenterOf(state.Collector) : null, delta);
        }

        Drop(orbs, to.Orbs, gone =>
        {
            effects.Burst(gone.Position, gone.Tint, 5, 2.5f, 0.3f, 0.07f, SparkShape.Star);
            Gathered?.Invoke(gone.Position);
        });
    }

    // Where a body is between two snapshots, and which of the two says what it does: the later one from the moment its action began.
    private (T State, Vector3 Position, float Yaw) Blend<T>(T? before, T newest, float weight, double tick, Func<T, Vector3> place, Func<T, float> facing, Func<T, int> start)
        where T : class
    {
        if (before is null)
        {
            return (newest, place(newest), facing(newest));
        }

        T state = start(newest) <= tick ? newest : before;

        if (place(before).DistanceTo(place(newest)) > farthestStep)
        {
            return weight < 0.5f ? (before, place(before), facing(before)) : (newest, place(newest), facing(newest));
        }

        return (state, place(before).Lerp(place(newest), weight), facing(before) + (Heading.Wrap(facing(newest) - facing(before)) * weight));
    }

    private TView Find<TView>(Dictionary<int, TView> shown, int id, Func<TView> make)
        where TView : Node3D
    {
        if (!shown.TryGetValue(id, out TView? view))
        {
            view = make();
            shown.Add(id, view);
            AddChild(view);
        }

        return view;
    }

    private void Drop<TView, TState>(Dictionary<int, TView> shown, Dictionary<int, TState> known, Action<TView>? farewell)
        where TView : Node3D
    {
        foreach (int gone in shown.Keys.Where(id => !known.ContainsKey(id)).ToArray())
        {
            farewell?.Invoke(shown[gone]);
            shown[gone].QueueFree();
            shown.Remove(gone);
        }
    }
}
