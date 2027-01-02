namespace Markwardt.LingeringSky;

/// <summary>
/// Shows a match as a client knows it. Everything but the client's own player is shown a few ticks in the past, blended between the
/// two snapshots around that moment; the own player is shown where it is predicted to be right now.
/// </summary>
/// <param name="views">Makes the bodies.</param>
/// <param name="content">The game content.</param>
/// <param name="wardrobe">What the clothes that the story hands out are picked from.</param>
/// <param name="effects">Where sparks go.</param>
internal sealed partial class WorldView(IWorldViews views, IGameContent content, IWardrobe wardrobe, EffectLayer effects) : Node3D, IBattleSight
{
    private readonly FrameReader reader = new();
    private readonly Dictionary<int, PlayerView> players = [];
    private readonly Dictionary<int, EnemyView> enemies = [];
    private readonly Dictionary<int, ProjectileView> projectiles = [];
    private readonly Dictionary<int, ZoneView> zones = [];
    private readonly Dictionary<int, OrbView> orbs = [];
    private readonly Dictionary<int, FolkView> people = [];
    private readonly Dictionary<int, PropView> things = [];
    private readonly Dictionary<int, FolkState> folk = [];
    private readonly Dictionary<(Appearance Look, Dress Dress), Appearance> dressed = [];
    private readonly Dictionary<int, PropState> props = [];
    private readonly Dictionary<int, (int Id, Vector3 Position, float Yaw)> riders = [];
    private readonly Dictionary<int, Vector3> centers = [];
    private readonly List<TargetInfo> targets = [];
    private readonly List<ScoreLine> scores = [];
    private readonly List<NameTag> tags = [];
    private readonly List<BoutState> bouts = [];
    private readonly Dictionary<int, string> names = [];
    private readonly TeamPalette teams = new();
    private readonly int crowd = 8;
    private readonly float glideFrom = 11;
    private readonly float glideFull = 17;
    private readonly float readable = 30;
    private readonly float farthestStep = 6;
    private readonly float chestToEyes = 0.32f;
    private readonly float settledReach = 45;
    private readonly float strollFrom = 35;
    private readonly float strollRate = 7;
    private readonly float farthestLook = 90;
    private readonly int fittings = 2;

    // Nobody who only passes by walks through a drama.
    private readonly float clearing = 7;

    /// <summary>An orb reached whoever gathered it. The place is where.</summary>
    public event Action<Vector3>? Gathered;

    /// <summary>A monster let a projectile fly. The place is where it set out.</summary>
    public event Action<Vector3>? Fired;

    /// <summary>The client's own player was put somewhere else at once.</summary>
    public event Action? Displaced;

    /// <summary>A monster is heard doing something. The place is where its middle is.</summary>
    public event Action<Vector3, FoeCue>? Heard;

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

    /// <summary>The names of the other players, each above a head.</summary>
    public IReadOnlyList<NameTag> Tags => tags;

    /// <summary>The players, best score first.</summary>
    public IReadOnlyList<ScoreLine> Scores => scores;

    /// <summary>The bouts of a tournament, from the first stage to the last.</summary>
    public IReadOnlyList<BoutState> Bouts => bouts;

    /// <summary>The player who is followed while the own one looks on, or zero.</summary>
    public int Watched { get; set; }

    /// <summary>The player the picture is about: the one who is followed by somebody who looks on, or else the own one.</summary>
    public int Viewed => Self is { IsWatching: true } ? Watched : SelfId;

    /// <summary>Where the player the picture is about is, or the middle of the arena when there is nobody to follow.</summary>
    public Vector3 Focus => Self is { IsWatching: true } ? players.TryGetValue(Watched, out PlayerView? view) ? view.Position : Vector3.Zero : SelfPosition;

    /// <summary>The bout that is fought by the player the picture is about, or null.</summary>
    public BoutState? Bout => bouts.Find(bout => bout.IsOn && bout.SideOf(Viewed) != 0);

    /// <summary>Whether there are so many players that not everything about all of them can be shown.</summary>
    public bool IsCrowded => Story is null && scores.Count > crowd;

    /// <summary>How far the story is at the moment that is shown, or null in a match.</summary>
    public StoryState? Story { get; private set; }

    /// <summary>The people of the story in the place that is shown, by entity.</summary>
    public IReadOnlyDictionary<int, FolkState> Folk => folk;

    /// <summary>The things of the story in the place that is shown, by entity, each where it is shown.</summary>
    public IReadOnlyDictionary<int, PropState> Props => props;

    /// <summary>Whether everyone near the own player is dressed, so that nobody appears out of nothing. Nobody waits for those who only live in the town.</summary>
    public bool IsSettled => players.Values.All(view => view.IsDressed) && people.All(entry => entry.Value.IsDressed || !entry.Value.Visible || entry.Value.Person.Who.IsResident || folk[entry.Key].Position.DistanceTo(SelfPosition) > settledReach);

    /// <summary>Whether the camera goes its own way, in a shot or in a staged talk, and the picture has bars above and below.</summary>
    public bool IsStaged => Drama is not null || Story is { Shot: not ShotId.None };

    /// <summary>The drama the own hero has a part in, or null.</summary>
    public Drama? Drama { get; private set; }

    /// <summary>The line of it that is said, where the one after the last stands for every answer, or a negative number once everything has been.</summary>
    public int DramaLine { get; private set; } = -1;

    /// <summary>The seconds since that line began.</summary>
    public float DramaSeconds { get; private set; }

    /// <summary>Who of the people of the story is speaking, or null.</summary>
    public Townsfolk? Speaker { get; set; }

    /// <summary>Gets the body of a player.</summary>
    /// <param name="id">The entity.</param>
    /// <returns>The body, or null when there is none.</returns>
    public PlayerView? Player(int id)
        => players.GetValueOrDefault(id);

    /// <summary>Gets the body of a hero by its place in the party.</summary>
    /// <param name="place">The place, counted from zero for the one who has been in the party longest.</param>
    /// <returns>The body, or null when there are not so many.</returns>
    public PlayerView? HeroAt(int place)
        => players.OrderBy(entry => entry.Key).Select(entry => entry.Value).ElementAtOrDefault(place);

    /// <summary>Gets the body of a monster.</summary>
    /// <param name="id">The entity.</param>
    /// <returns>The body, or null when there is none.</returns>
    public EnemyView? Enemy(int id)
        => enemies.GetValueOrDefault(id);

    /// <summary>Gets the body of one of the people of the story.</summary>
    /// <param name="who">Who.</param>
    /// <returns>The body, or null when they are not there.</returns>
    public FolkView? Person(Townsfolk who)
        => folk.FirstOrDefault(entry => entry.Value.Who == who) is { Key: > 0 } found ? people.GetValueOrDefault(found.Key) : null;

    /// <summary>Gets where the middle of someone's body is shown.</summary>
    /// <param name="id">The entity.</param>
    /// <returns>The place, or null when nobody like that is shown.</returns>
    public Vector3? CenterOf(int id)
        => centers.TryGetValue(id, out Vector3 center) ? center : null;

    /// <summary>Gets what a player is called.</summary>
    /// <param name="id">The entity.</param>
    /// <returns>The name, even of somebody who has left, or nothing when nobody like that was ever here.</returns>
    public string NameOf(int id)
        => names.GetValueOrDefault(id, "");

    /// <summary>Gets what one side of a bout is called.</summary>
    /// <param name="first">Its first player.</param>
    /// <param name="second">Its second player, or zero.</param>
    /// <returns>The names of both.</returns>
    public string NamesOf(int first, int second)
        => second == 0 ? NameOf(first) : first == 0 ? NameOf(second) : $"{NameOf(first)} & {NameOf(second)}";

    /// <summary>Gets the color a player's team is known by.</summary>
    /// <param name="state">The player.</param>
    /// <returns>The color, or null when there are no teams.</returns>
    public Color? ColorOf(PlayerState state)
        => Story is null && Match.Kind is BattleKind.Teams or BattleKind.Tournament ? teams.Color(Side.Of(state.Side).Team) : null;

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
        // What the story says is shown when its moment has come, in step with the bodies.
        Story = to.Tick <= tick ? to.Story : from.Story ?? to.Story;
        bouts.Clear();
        bouts.AddRange((to.Tick <= tick ? to : from).Bouts.OrderBy(entry => entry.Key).Select(entry => entry.Value));

        foreach ((int id, RosterName known) in client.Roster)
        {
            names[id] = known.Name;
        }

        centers.Clear();
        targets.Clear();
        scores.Clear();
        tags.Clear();
        riders.Clear();
        ShowPlayers(client, from, to, weight, tick, delta);
        ShowFolk(from, to, weight, tick, delta);
        ShowProps(from, to, weight, tick, delta);
        ShowEnemies(from, to, weight, tick, delta);
        ShowProjectiles(from, to, weight, delta);
        ShowZones(from, to, weight, tick, delta);
        ShowOrbs(to, tick, delta);
        scores.Sort((a, b) => b.State.Score != a.State.Score ? b.State.Score.CompareTo(a.State.Score) : a.Id.CompareTo(b.Id));
    }

    private void ShowPlayers(GameClient client, DecodedFrame from, DecodedFrame to, float weight, double tick, float delta)
    {
        bool isShown = Story is not { IsHidden: true };
        Vector3 focus = Focus;
        bool isCrowded = to.Players.Count > crowd && Story is null;
        Side side = Side.Of(to.Players.GetValueOrDefault(client.PlayerId)?.Side ?? 0);

        Follow(from.Players.GetValueOrDefault(client.PlayerId), to.Players.GetValueOrDefault(client.PlayerId), weight, tick);
        int[] party = [.. to.Players.Keys.Order()];

        foreach ((int id, PlayerState newest) in to.Players)
        {
            RosterName roster = client.Roster.GetValueOrDefault(id, new RosterName("Player", Appearance.Plain));
            PlayerView view = Find(players, id, () => views.Player());
            scores.Add(new ScoreLine(id, roster.Name, roster.Look, newest));

            view.Part = PartOf(Array.IndexOf(party, id), newest);

            // In a drama the host leads the own hero like everybody else, and all of them are shown at the same moment.
            if (id == client.PlayerId && client.Prediction is { } prediction && Drama is null)
            {
                double now = client.PredictedTick;
                float share = Math.Clamp((float)(now - (prediction.Tick - 1)), 0, 1);
                PlayerState shown = prediction.State.ActionStart <= now ? prediction.State : prediction.Previous;
                bool isJump = prediction.Previous.Position.DistanceTo(prediction.State.Position) > farthestStep;
                Vector3 place = (isJump ? prediction.State.Position : prediction.Previous.Position.Lerp(prediction.State.Position, share)) + prediction.Error;
                float yaw = prediction.Previous.Yaw + (Heading.Wrap(prediction.State.Yaw - prediction.Previous.Yaw) * share);
                view.Badge = ColorOf(shown);
                view.Show(shown, place, yaw, now, Wear(roster.Look, shown.Dress), "", delta);
                view.Visible = isShown && !shown.IsWatching;
                Fill(view.Hands, shown.Carry);
                bool isDisplaced = Self is not null && (Self.Scene != prediction.State.Scene || SelfPosition.DistanceTo(place) > farthestStep);
                Self = prediction.State;
                SelfPosition = place;
                centers[id] = view.Chest;
                Ride(id, shown, place, yaw);

                if (isDisplaced)
                {
                    Displaced?.Invoke();
                }

                continue;
            }

            (PlayerState state, Vector3 position, float facing) = Blend(from.Players.GetValueOrDefault(id), newest, weight, tick, state => state.Position, state => state.Yaw, state => state.ActionStart);
            position = isCrowded ? Glide(view, position, focus, delta) : position;
            view.Badge = ColorOf(state);
            view.Closeness = isCrowded ? Math.Clamp((readable - position.DistanceTo(focus)) / (readable * 0.4f), 0, 1) : 1;
            view.Show(state, position, facing, tick, Wear(roster.Look, state.Dress), Drama is null ? roster.Name : "", delta);
            view.Visible = isShown && !state.IsWatching;

            if (view is { Visible: true, Tag: { } tag })
            {
                tags.Add(tag);
            }

            if (id == client.PlayerId)
            {
                Self = state;
                SelfPosition = position;
            }

            Fill(view.Hands, state.Carry);
            centers[id] = view.Chest;
            Ride(id, state, position, facing);

            if (state.IsAlive && side.Opposes(Side.Of(state.Side)))
            {
                targets.Add(new TargetInfo(id, true, view.Chest, Tuning.PlayerHeight, roster.Name, state.Health, state.MaxHealth, 1, false, 1 - (state.WearAt((int)tick) / (float)Math.Max(content.Weapons[state.Wielded].GuardOf(state), 1)), state.Action is PlayerAction.Move or PlayerAction.Charge));
            }
        }

        Drop(players, to.Players, null);
    }

    // Tells whether the own hero has a part in a drama, and how far that is.
    private void Follow(PlayerState? before, PlayerState? newest, float weight, double tick)
    {
        PlayerState? self = newest is null ? null : Blend(before, newest, weight, tick, state => state.Position, state => state.Yaw, state => state.ActionStart).State;

        if (self is not { Action: PlayerAction.Talk } || Story is null)
        {
            Drama = null;
            DramaLine = -1;
        }
        else if (self.Param != 0)
        {
            Drama = content.Dramas.Find((TalkId)self.Param);
            DramaLine = Math.Min(self.TalkLine, content.Talks.Find((TalkId)self.Param)?.Lines.Count ?? 0);
            DramaSeconds = MathF.Max((float)(tick - self.ActionStart) * SimTime.Delta, 0);
        }
        else
        {
            // Everything has been said, and the picture goes dark. A shot that follows has a camera of its own.
            Drama = Story.Shot == ShotId.None ? Drama : null;
            DramaLine = -1;
        }
    }

    // What a hero does in a talk: looks at whoever speaks, unless a drama says otherwise.
    private HeroPart PartOf(int place, PlayerState state)
    {
        if (Story is null || state.Action != PlayerAction.Talk)
        {
            return default;
        }

        (FolkGesture gesture, Actor? look) = Drama is { } drama && DramaLine >= 0 ? drama.PartOf(place, DramaLine, DramaSeconds) : default;
        Vector3? crown = look is { } other ? other.Who is { } who ? Person(who)?.Crown : HeroAt(other.Hero)?.Crown : Speaker is { } speaker ? Person(speaker)?.Crown : null;
        return new HeroPart(crown - new Vector3(0, 0.17f, 0), gesture, Drama is { IsArmed: false });
    }

    private void ShowFolk(DecodedFrame from, DecodedFrame to, float weight, double tick, float delta)
    {
        folk.Clear();

        foreach ((int id, FolkState newest) in to.Folk.Where(entry => entry.Value.Scene == Story?.Scene))
        {
            FolkView view = Find(people, id, () => Welcome(newest));
            (FolkState state, Vector3 position, float facing) = Blend(from.Folk.GetValueOrDefault(id), newest, weight, tick, state => state.Position, state => state.Yaw, state => state.GestureStart);
            position = newest.Who.IsResident ? Stroll(view, position, delta) : position;
            view.IsRiding = newest.IsAboard;

            if (newest.IsAboard)
            {
                (position, facing) = Aboard(to, position, facing, tick);
            }

            view.IsTalking = Speaker == newest.Who;
            view.Show(state, position, facing, state.Look != 0 && centers.TryGetValue(state.Look, out Vector3 seen) ? seen + new Vector3(0, chestToEyes, 0) : null, delta);
            view.Visible &= !newest.Who.IsResident || Drama is not { } drama || Heading.FlatDistance(position, drama.At) > clearing;
            Fill(view.Hands, state.Holds);
            folk[id] = newest;
            centers[id] = view.Chest;
        }

        Drop(people, folk, null);
        Fit();
    }

    // Whoever is on the engine is told of as seen from there, and goes along with it.
    private (Vector3 Position, float Yaw) Aboard(DecodedFrame to, Vector3 position, float yaw, double tick)
    {
        Transform3D engine = content.Places.Departure.At((float)(tick - to.Props.Values.Where(prop => prop.Kind == PropKind.Engine).Select(prop => (double)prop.Since).DefaultIfEmpty(tick).First()) * SimTime.Delta);
        return (engine * position, Heading.Of(engine.Basis.Z) + yaw);
    }

    // Those who only live in the town are dressed one after the other, whoever is near and in sight first, and only once the people of the story are.
    private void Fit()
    {
        FolkView[] waiting = [.. people.Values.Where(view => !view.IsDressed && view.Person.Who.IsResident)];
        int busy = waiting.Count(view => view.IsAwaited);

        if (waiting.Length == 0 || busy >= fittings || people.Values.Any(view => view.Visible && !view.IsDressed && !view.Person.Who.IsResident))
        {
            return;
        }

        foreach (FolkView next in waiting.Where(view => !view.IsDue && view.Position.DistanceTo(SelfPosition) < farthestLook).OrderBy(view => view.Visible ? 0 : 1).ThenBy(view => view.Position.DistanceTo(SelfPosition)).Take(fittings - busy))
        {
            next.IsDue = true;
        }
    }

    private FolkView Welcome(FolkState state)
    {
        FolkView view = views.Folk(state);
        view.IsDue = !state.Who.IsResident;
        return view;
    }

    // The host tells less often of those who are far off, who glide from one word to the next.
    private Vector3 Stroll(FolkView view, Vector3 position, float delta)
        => position.DistanceTo(SelfPosition) < strollFrom || view.Position.DistanceTo(position) > farthestStep ? position : view.Position.Lerp(position, 1 - MathF.Exp(-strollRate * delta));

    private void ShowProps(DecodedFrame from, DecodedFrame to, float weight, double tick, float delta)
    {
        props.Clear();

        if (Story is { } story)
        {
            foreach ((int id, PropState newest) in to.Props.Where(entry => entry.Value.Scene == story.Scene))
            {
                PropView view = Find(things, id, () => views.Prop(newest.Kind));
                (PropState state, Vector3 position, float facing) = Blend(from.Props.GetValueOrDefault(id), newest, weight, tick, state => state.Position, state => state.Yaw, state => state.Since);

                // A punt lies under whoever stands in it, and that hero may be predicted ahead of what the host told.
                if (riders.TryGetValue(id, out (int Id, Vector3 Position, float Yaw) rider))
                {
                    position = Heading.Flat(rider.Position);
                    facing = rider.Yaw;
                }

                view.Position = position;
                view.Rotation = new Vector3(0, facing, 0);
                view.Visible = state.Shown;
                view.Show(state, story, (float)tick, delta);
                PropState shown = state.Clone();
                shown.Position = position;
                shown.Yaw = facing;
                props[id] = shown;
            }
        }

        Drop(things, props, null);
    }

    private void Ride(int id, PlayerState state, Vector3 position, float yaw)
    {
        if (state.Riding != 0)
        {
            riders[state.Riding] = (id, position, yaw);
        }
    }

    // What a hero looks like in what the story had them put on. It is asked for with every picture, so it is only made once.
    private Appearance Wear(Appearance look, Dress dress)
    {
        if (dress == Dress.Own)
        {
            return look;
        }

        if (!dressed.TryGetValue((look, dress), out Appearance? worn))
        {
            worn = wardrobe.Wear(look, dress);
            dressed.Add((look, dress), worn);
        }

        return worn;
    }

    // Puts what somebody carries into their arms.
    private void Fill(Node3D hands, PropKind kind)
    {
        Node? held = hands.GetChildCount() > 0 ? hands.GetChild(0) : null;
        string name = kind.ToString();

        if (held is null ? kind == PropKind.None : held.Name == name)
        {
            return;
        }

        if (held is not null)
        {
            hands.RemoveChild(held);
            held.QueueFree();
        }

        if (kind != PropKind.None)
        {
            Node3D thing = views.Carried(kind);
            thing.Name = name;
            hands.AddChild(thing);
        }
    }

    private void ShowEnemies(DecodedFrame from, DecodedFrame to, float weight, double tick, float delta)
    {
        Vector3 focus = Focus;

        foreach ((int id, EnemyState newest) in to.Enemies)
        {
            EnemyView view = Find(enemies, id, () => Meet(newest.Kind));
            (EnemyState state, Vector3 position, float facing) = Blend(from.Enemies.GetValueOrDefault(id), newest, weight, tick, state => state.Position, state => state.Yaw, state => state.ActionStart);
            view.Show(state, IsCrowded ? Glide(view, position, focus, delta) : position, facing, tick, delta);
            centers[id] = view.Center;

            if (state.IsTargetable)
            {
                targets.Add(new TargetInfo(id, false, view.Center, view.Definition.Height, view.Definition.Name, state.Health, state.MaxHealth, view.Definition.Bars, view.Definition.IsFoe, IsAttacking: state.Action is EnemyAction.Windup or EnemyAction.Strike));
            }
        }

        Drop(enemies, to.Enemies, null);
    }

    private EnemyView Meet(EnemyKind kind)
    {
        EnemyView view = views.Enemy(kind, effects);
        view.Heard += cue => Heard?.Invoke(view.Center, cue);
        return view;
    }

    private void ShowProjectiles(DecodedFrame from, DecodedFrame to, float weight, float delta)
    {
        foreach ((int id, ProjectileState newest) in to.Projectiles)
        {
            ProjectileView view = Find(projectiles, id, () =>
            {
                // A player's shot is heard with its move, a monster's when it appears, unless whoever throws it is heard throwing.
                if (newest.IsHostile && newest.Kind is not (ProjectileKind.TollRing or ProjectileKind.GlitterScrap))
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

    // In a full arena the host tells less often of what is far away. The further off a body is, the more it glides from one word to the next.
    private Vector3 Glide(Node3D view, Vector3 position, Vector3 focus, float delta)
    {
        float far = Math.Clamp((Heading.FlatDistance(position, focus) - glideFrom) / (glideFull - glideFrom), 0, 1);
        return far <= 0 || view.Position.DistanceTo(position) > farthestStep ? position : view.Position.Lerp(position, 1 - MathF.Exp(-Mathf.Lerp(60, 9, far) * delta));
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
