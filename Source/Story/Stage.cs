namespace Markwardt.LingeringSky;

/// <summary>What the scripts of the story set their scenes with: who stands where, what is asked of the party, and what it sees and hears.</summary>
/// <param name="world">The world the story happens in.</param>
/// <param name="story">The story.</param>
internal sealed class Stage(World world, StoryDirector story)
{
    private readonly int fadeTicks = 34;
    private readonly int skipTicks = 40;
    private readonly float spread = 1.3f;
    private readonly float room = 4.5f;
    private readonly int barkGap = SimTime.Ticks(2.5f);
    private readonly int remainder = 1;
    private readonly int longestWait = SimTime.Ticks(5);
    private readonly int lostTicks = SimTime.Ticks(5);
    private readonly float lostHeight = 2.4f;
    private readonly float lostDistance = 22;
    private readonly Dictionary<int, Trail> trails = [];
    private readonly Dictionary<int, int> lost = [];
    private WeaponId? tool;
    private int barkedAt = -1000;
    private int cutAt = -1;

    /// <summary>The world the story happens in.</summary>
    public World World => world;

    /// <summary>What every player is told of the story.</summary>
    public StoryState State => story.State;

    /// <summary>The errands that are done.</summary>
    public Errands Errands => story.Errands;

    /// <summary>The players.</summary>
    public IReadOnlyList<Player> Party => world.Players;

    /// <summary>Those of the party who take part, which somebody does not who came late and still makes their hero.</summary>
    public IEnumerable<Player> Heroes => world.Players.Where(player => !State.IsDesigning(player.Id));

    /// <summary>The tick.</summary>
    public int Tick => world.Tick;

    /// <summary>The plan of the place the party is in.</summary>
    public ScenePlan Plan => world.Content.Places.Plan(world.Scene) ?? throw new InvalidOperationException("The story never plays on the plaza.");

    /// <summary>How many heroes there are besides the first.</summary>
    public int Friends => Math.Max(world.Players.Count - 1, 0);

    /// <summary>Looks after the heroes.</summary>
    public Rescue Rescue => story.Rescue;

    /// <summary>Everything on the stage.</summary>
    public IReadOnlyList<Prop> Props => story.Props;

    /// <summary>Whether a scene has ended in this very tick with a cut to whatever comes next.</summary>
    public bool IsCut => cutAt == Tick;

    /// <summary>Whether nothing is to be seen of the picture right now.</summary>
    public bool IsDark => State.DarkFrom != 0 && Tick - State.DarkFrom >= fadeTicks && (State.DarkUntil == 0 || Tick <= State.DarkUntil);

    private Signs ErrandSigns => (Errands.HasFlag(Errands.Planks) ? Signs.ToolsBack : Signs.None) | (Errands.HasFlag(Errands.Mere) ? Signs.GlassBack : Signs.None) | (Errands.HasFlag(Errands.Rise) ? Signs.KeyBack : Signs.None);

    /// <summary>Forgets what the scripts have lent out and kept track of, when the story jumps to another part.</summary>
    public void Reset()
    {
        tool = null;
        barkedAt = -1000;
        cutAt = -1;
        trails.Clear();
        lost.Clear();
    }

    /// <summary>Waits until something is so.</summary>
    /// <param name="isOver">Whether it is.</param>
    /// <returns>The step.</returns>
    public Cue Until(Func<bool> isOver)
        => new(isOver);

    /// <summary>Waits a while.</summary>
    /// <param name="seconds">How long.</param>
    /// <returns>The step.</returns>
    public Cue Seconds(float seconds)
    {
        int until = Tick + SimTime.Ticks(seconds);
        return new Cue(() => Tick >= until);
    }

    /// <summary>Plays another script in between.</summary>
    /// <param name="scenes">The script.</param>
    /// <returns>The step.</returns>
    public Cue Run(IEnumerable<Cue> scenes)
        => new(null, scenes);

    /// <summary>Has the whole party listen to a talk, which is played as a drama when there is one of it.</summary>
    /// <param name="id">Which one.</param>
    /// <param name="done">What comes of the answer, or null.</param>
    /// <returns>The step.</returns>
    public Cue Talk(TalkId id, Action<int>? done = null)
    {
        if (world.Content.Dramas.Find(id) is { } drama)
        {
            DramaRun run = new(this, story.Talks, drama, done);
            return new Cue(run.Step);
        }

        bool isOver = false;
        bool isBegun = false;
        return new Cue(() =>
        {
            if (!isBegun)
            {
                isBegun = true;
                Land();
                story.Talks.Begin(id, null, 0, answer =>
                {
                    isOver = true;
                    done?.Invoke(answer);
                });
            }

            return isOver;
        });
    }

    /// <summary>Shows a course of the camera to the whole party, which a button cuts short when somebody keeps it pressed.</summary>
    /// <param name="id">Which one.</param>
    /// <param name="passes">What happens on the way, given the ticks since it began, or null for nothing. When the course is cut short, the rest of it does not happen.</param>
    /// <returns>The step.</returns>
    public Cue Shot(ShotId id, Action<int>? passes = null)
        => Shot(id, false, passes);

    /// <summary>Shows a course of the camera in which somebody speaks, line by line at the moments the course has for them. A button brings the next line sooner, and one kept pressed cuts all of it short.</summary>
    /// <param name="id">Which one.</param>
    /// <param name="talk">What is said.</param>
    /// <returns>The step.</returns>
    public Cue Shot(ShotId id, TalkId talk)
    {
        IReadOnlyList<int> lines = world.Content.Shots[id].Lines;
        OpenTalk? spoken = null;
        Cue shot = Shot(id, gone =>
        {
            int next = spoken is null ? 0 : spoken.Line + 1;

            if (spoken is { IsOver: true } || next >= lines.Count || gone < lines[next])
            {
                return;
            }

            if (spoken is null)
            {
                spoken = story.Talks.Perform(talk, _ => { });
            }
            else
            {
                story.Talks.Advance(spoken);
            }
        });
        return new Cue(() =>
        {
            if (!shot.IsOver!())
            {
                return false;
            }

            if (spoken is { IsOver: false })
            {
                story.Talks.Skip(spoken);
            }

            return true;
        });
    }

    // A shot that is on already goes on from where it is.
    private Cue Shot(ShotId id, bool isOn, Action<int>? passes)
    {
        int length = world.Content.Shots[id].Length;
        int held = 0;
        return new Cue(() =>
        {
            if (!isOn)
            {
                isOn = true;
                State.Shot = id;
                State.ShotStart = Tick;
            }

            Freeze();
            passes?.Invoke(Tick - State.ShotStart);
            held = Party.Any(player => (player.Input.Sanitize().Buttons & (InputButtons.Attack | InputButtons.Jump | InputButtons.Reaction)) != 0) ? held + 1 : 0;

            if (Tick - State.ShotStart < length && held < skipTicks)
            {
                return false;
            }

            State.Shot = ShotId.None;
            Thaw();
            Cut();
            return true;
        });
    }

    /// <summary>Has the whole party listen to a talk while the camera runs its own course. It is over when both are.</summary>
    /// <param name="shot">The course of the camera, which stays at its end until the talk is over.</param>
    /// <param name="talk">The talk.</param>
    /// <returns>The script.</returns>
    public IEnumerable<Cue> Listen(ShotId shot, TalkId talk)
    {
        State.Shot = shot;
        State.ShotStart = Tick;
        yield return Talk(talk);
        yield return Shot(shot, true, null);
    }

    /// <summary>Lets the picture go dark, changes something and lets it come back.</summary>
    /// <param name="change">What changes in the dark.</param>
    /// <returns>The script.</returns>
    public IEnumerable<Cue> Fade(Action change)
    {
        Darken();
        yield return Until(() =>
        {
            Freeze();
            return IsDark;
        });
        change();
        Thaw();
        Lighten();
        yield return Seconds(0.3f);
    }

    /// <summary>Lets the picture go dark and changes something, for a drama that begins in the dark afterwards.</summary>
    /// <param name="change">What changes in the dark.</param>
    /// <returns>The script.</returns>
    public IEnumerable<Cue> Dim(Action change)
    {
        Darken();
        yield return Until(() =>
        {
            Freeze();
            return IsDark;
        });
        change();
        Thaw();
        Darken();
    }

    /// <summary>Lets whatever comes next begin with a cut.</summary>
    public void Cut()
        => cutAt = Tick;

    /// <summary>Lets the picture go dark. One that is dark already stays so.</summary>
    public void Darken()
    {
        State.DarkFrom = IsDark ? State.DarkFrom : Tick;
        State.DarkUntil = 0;
    }

    /// <summary>Lets the picture come back.</summary>
    public void Lighten()
    {
        State.DarkFrom = State.DarkFrom == 0 ? Tick - fadeTicks : State.DarkFrom;
        State.DarkUntil = Tick + 6;
    }

    /// <summary>Keeps the whole party where it stands.</summary>
    public void Freeze()
    {
        foreach (Player player in Party)
        {
            Hold(player);
        }
    }

    /// <summary>Keeps one hero where it stands, for as long as this is said again on every tick.</summary>
    /// <param name="player">The hero.</param>
    public void Hold(Player player)
    {
        PlayerState state = player.State;

        if (state.IsAlive && state.Riding == 0 && state.Action != PlayerAction.Talk)
        {
            state.Action = PlayerAction.Talk;
            state.Param = 0;
            state.ActionStart = Tick;
            state.TalkLine = 0;
            state.Target = 0;
            state.Focus = 0;
        }

        state.SafeUntil = Math.Max(state.SafeUntil, Tick + 40);
    }

    /// <summary>Gives the party its feet back.</summary>
    public void Thaw()
    {
        foreach (Player player in Party.Where(player => !State.IsDesigning(player.Id)))
        {
            Free(player);
        }
    }

    /// <summary>Gives one hero its feet back.</summary>
    /// <param name="player">The hero.</param>
    public void Free(Player player)
    {
        if (player.State is { Action: PlayerAction.Talk, Param: 0 })
        {
            player.State.Action = PlayerAction.Idle;
            player.State.Held |= player.Input.Buttons;
        }
    }

    /// <summary>Takes the party to a place and takes everything of the last one away.</summary>
    /// <param name="scene">Which place.</param>
    /// <param name="place">Where in it, or null for where one arrives.</param>
    /// <param name="yaw">Which way the party looks there.</param>
    public void Go(SceneId scene, Vector3? place = null, float? yaw = null)
    {
        bool isElsewhere = world.Scene != scene || State.SceneStart == 0;
        world.Go(scene);
        State.Scene = scene;
        State.SceneStart = isElsewhere ? Math.Max(Tick, 1) : State.SceneStart;

        foreach (Player player in Party)
        {
            player.State.Scene = scene;
        }

        Gather(place ?? Plan.Arrival, yaw ?? Plan.ArrivalYaw);
    }

    /// <summary>Sets the party down side by side.</summary>
    /// <param name="place">Where its middle is.</param>
    /// <param name="yaw">Which way it looks.</param>
    public void Gather(Vector3 place, float yaw)
    {
        for (int index = 0; index < Party.Count; index++)
        {
            float aside = (index - ((Party.Count - 1) * 0.5f)) * spread;
            Party[index].State.Carry = PropKind.None;
            Rescue.Put(Party[index], place + (Heading.Right(yaw) * aside), yaw);

            if (Party[index].State.IsAlive)
            {
                Party[index].State.Action = PlayerAction.Idle;
            }
        }
    }

    /// <summary>Changes who and what is on the stage. Whoever is there before and after stays the same.</summary>
    /// <param name="set">Puts everybody and everything in place.</param>
    public void Set(Action set)
    {
        story.Age();
        set();
        story.Sweep();
    }

    /// <summary>Puts somebody somewhere.</summary>
    /// <param name="who">Who.</param>
    /// <param name="place">Where. They are put on the ground below it, except for who climbs or sits, who is put exactly there.</param>
    /// <param name="yaw">Which way they look.</param>
    /// <param name="habit">What they do.</param>
    /// <param name="talk">What they say when a player turns to them.</param>
    /// <param name="use">What happens instead when a player turns to them.</param>
    /// <param name="verb">What that is called.</param>
    /// <returns>Them.</returns>
    public Folk Cast(Townsfolk who, Vector3 place, float yaw, FolkGesture habit = FolkGesture.Stand, TalkId talk = TalkId.None, Action<Player>? use = null, Verb verb = Verb.Talk)
    {
        Folk? somebody = story.Find(who);
        bool isNew = somebody is null;

        if (somebody is null)
        {
            somebody = new Folk(world.NewId(), who);
            story.Add(somebody);
        }

        FolkState state = somebody.State;
        somebody.IsStale = false;
        somebody.Walk(0);
        somebody.LeavesAt = 0;
        somebody.Habit = habit;
        somebody.Facing = yaw;
        somebody.Can = null;
        somebody.Use = use ?? (talk == TalkId.None ? null : player => story.Talks.Begin(talk, player, somebody.Id));
        state.Scene = world.Scene;
        state.Position = habit is FolkGesture.Climb || habit.IsSeated ? place : world.Ground.Settle(place + new Vector3(0, 0.5f, 0));
        state.IsAboard = false;
        state.Yaw = isNew ? yaw : state.Yaw;
        state.Holds = PropKind.None;
        state.Faint = 0;
        state.Verb = somebody.Use is null ? Verb.None : verb;
        somebody.Do(habit, Tick);
        StateCodec<FolkState>.Round(state);
        return somebody;
    }

    /// <summary>Puts somebody on the engine, who goes wherever it goes.</summary>
    /// <param name="who">Who. Wherever they were before, they are gone from there.</param>
    /// <param name="place">Where, as seen from the engine: its front is along Z.</param>
    /// <param name="yaw">Which way they look, where zero is ahead.</param>
    /// <param name="habit">What they do.</param>
    /// <returns>Them.</returns>
    public Folk Seat(Townsfolk who, Vector3 place, float yaw, FolkGesture habit)
    {
        Dismiss(who);
        Folk somebody = Cast(who, Vector3.Zero, yaw, habit);
        somebody.State.Position = place;
        somebody.State.IsAboard = true;
        StateCodec<FolkState>.Round(somebody.State);
        return somebody;
    }

    /// <summary>Gives somebody something else to say.</summary>
    /// <param name="who">Who.</param>
    /// <param name="talk">What, or none for nothing.</param>
    public void Prompt(Townsfolk who, TalkId talk)
    {
        if (story.Find(who) is { } somebody)
        {
            somebody.Can = null;
            somebody.Use = talk == TalkId.None ? null : player => story.Talks.Begin(talk, player, somebody.Id);
            somebody.State.Verb = talk == TalkId.None ? Verb.None : Verb.Talk;
        }
    }

    /// <summary>Begins a talk with a single player.</summary>
    /// <param name="player">The player.</param>
    /// <param name="talk">Which talk.</param>
    /// <param name="with">Whom it is with, or null.</param>
    /// <param name="done">What comes of the answer, or null.</param>
    public void Tell(Player player, TalkId talk, Folk? with = null, Action<int>? done = null)
        => story.Talks.Begin(talk, player, with?.Id ?? 0, done);

    /// <summary>Has somebody wait for a player to turn to them, and then talk with the whole party.</summary>
    /// <param name="who">Who.</param>
    /// <param name="talk">What is said.</param>
    /// <param name="after">What they say to a player who turns to them again.</param>
    /// <param name="verb">What turning to them is called.</param>
    /// <returns>The script.</returns>
    public IEnumerable<Cue> Meet(Townsfolk who, TalkId talk, TalkId after = TalkId.None, Verb verb = Verb.Talk)
    {
        bool isMet = false;

        if (story.Find(who) is { } somebody)
        {
            somebody.Can = null;
            somebody.Use = _ => isMet = true;
            somebody.State.Verb = verb;
            yield return Until(() => isMet);
            Prompt(who, after);
        }

        yield return Talk(talk);
    }

    /// <summary>Puts a thing somewhere. One of the same kind that is already there is used again, so that nothing stands twice in one place.</summary>
    /// <param name="kind">What.</param>
    /// <param name="place">Where.</param>
    /// <param name="yaw">Which way it is turned.</param>
    /// <param name="verb">What using it is called.</param>
    /// <param name="use">What happens when a player uses it.</param>
    /// <param name="variant">Which of its kind.</param>
    /// <param name="health">How many blows it takes, or zero for a thing that nothing strikes.</param>
    /// <returns>The thing.</returns>
    public Prop Put(PropKind kind, Vector3 place, float yaw = 0, Verb verb = Verb.None, Action<Player>? use = null, int variant = 0, int health = 0)
    {
        Prop? prop = story.Props.FirstOrDefault(prop => prop.State.Kind == kind && prop.State.Position.DistanceTo(place) < (prop.IsStale ? 0.3f : 0.03f));

        if (prop is null)
        {
            prop = new Prop(world.NewId(), kind);
            story.Add(prop);
            prop.State.Since = Tick;
        }

        prop.IsStale = false;
        prop.Use = use;
        prop.Can = null;
        prop.Harm = null;
        prop.Broken = null;
        PropState state = prop.State;
        state.Scene = world.Scene;
        state.Position = place;
        state.Yaw = yaw;
        state.Verb = verb;
        state.Variant = variant;
        state.Health = health;
        state.Stage = 0;
        state.Shown = true;
        StateCodec<PropState>.Round(state);
        return prop;
    }

    /// <summary>Puts a thing somewhere that a look at it tells something about.</summary>
    /// <param name="kind">What.</param>
    /// <param name="place">Where.</param>
    /// <param name="talk">What is told.</param>
    /// <param name="yaw">Which way it is turned.</param>
    /// <returns>The thing.</returns>
    public Prop Show(PropKind kind, Vector3 place, TalkId talk, float yaw = 0)
    {
        Prop prop = Put(kind, place, yaw, Verb.Look);
        prop.Use = player => story.Talks.Begin(talk, player, prop.Id);
        return prop;
    }

    /// <summary>Lays out a small thing that whoever finds it keeps, once for each hero.</summary>
    /// <param name="place">Where.</param>
    /// <param name="find">What it is, or none for food.</param>
    /// <param name="bread">The loaves in it.</param>
    /// <param name="jam">The jars of jam in it.</param>
    public void Hide(Vector3 place, Kit find, int bread = 0, int jam = 0)
    {
        if (find != Kit.None && Party.Count > 0 && Party.All(player => player.State.Kit.HasFlag(find)))
        {
            return;
        }

        Prop glint = Put(PropKind.Glint, place, 0, Verb.Take);
        glint.Use = player =>
        {
            story.Remove(glint);

            // What one friend finds, all have: nobody has to race for the corners of town.
            foreach (Player friend in Party)
            {
                Give(friend, find);
                Feed(friend, bread, jam);
            }
        };
    }

    /// <summary>Lets a hero step into the nearest punt that nobody is in.</summary>
    /// <param name="player">The hero.</param>
    public void Board(Player player)
    {
        Prop? punt = story.Props.Where(prop => prop.State.Kind == PropKind.Punt && Party.All(friend => friend.State.Riding != prop.Id)).MinBy(prop => Heading.FlatDistance(prop.State.Position, player.State.Position));

        if (punt is null || Heading.FlatDistance(punt.State.Position, player.State.Position) > world.Content.Props[PropKind.Punt].Reach + 0.5f)
        {
            return;
        }

        player.State.Riding = punt.Id;
        player.State.Position = punt.State.Position + new Vector3(0, 0.3f, 0);
        player.State.Yaw = punt.State.Yaw;
        player.State.Velocity = Vector3.Zero;
        Sound(SoundKind.Paddle, punt.State.Position);
    }

    /// <summary>Has somebody keep up with the party without getting in its way.</summary>
    /// <param name="who">Who.</param>
    /// <param name="behind">How far behind they stay.</param>
    /// <param name="reach">How far the party gets before they set out after it.</param>
    public void Follow(Townsfolk who, float behind, float reach)
    {
        foreach (Player player in Party)
        {
            if (!trails.TryGetValue(player.Id, out Trail? trail))
            {
                trail = new Trail();
                trails.Add(player.Id, trail);
            }

            trail.Step(player.Dry);
        }

        if (story.Find(who) is not { IsWalking: false } somebody || Party.MinBy(player => Heading.FlatDistance(player.State.Position, somebody.State.Position)) is not { } near)
        {
            return;
        }

        Vector3 way = Heading.Flat(near.State.Position - somebody.State.Position);

        if (way.Length() > reach && near.State.Grounded)
        {
            Vector3 end = near.Dry - (way.Normalized() * behind);
            Vector3[] path = trails[near.Id].From(somebody.State.Position, behind);

            if (path.Length > 0 || IsDry(somebody.State.Position, end))
            {
                somebody.Walk(5.6f, path.Length > 0 ? path : [end]);
            }
        }
    }

    /// <summary>Waits until somebody who follows the party has caught up with it, but not for long.</summary>
    /// <param name="who">Who.</param>
    /// <returns>The script.</returns>
    public IEnumerable<Cue> Await(Townsfolk who)
    {
        int until = Tick + longestWait;
        yield return Until(() =>
        {
            Follow(who, 2, 3.4f);
            return Tick > until || story.Find(who) is not { } somebody || (!somebody.IsWalking && IsNear(somebody.State.Position, 3.6f));
        });
    }

    /// <summary>Takes a thing away.</summary>
    /// <param name="prop">What.</param>
    public void Take(Prop prop)
        => story.Remove(prop);

    /// <summary>Takes somebody away.</summary>
    /// <param name="who">Who.</param>
    public void Dismiss(Townsfolk who)
        => story.Remove(who);

    /// <summary>Takes people away after a while, or once they have got where they were going.</summary>
    /// <param name="ticks">How long that is at most.</param>
    /// <param name="who">Who.</param>
    public void Clear(int ticks, IReadOnlyList<Townsfolk> who)
        => story.Leave(Tick + ticks, who);

    /// <summary>Finds somebody on the stage.</summary>
    /// <param name="who">Who.</param>
    /// <returns>Them, or null.</returns>
    public Folk? Find(Townsfolk who)
        => story.Find(who);

    /// <summary>Asks something of the party.</summary>
    /// <param name="objective">What, or none to ask for nothing.</param>
    /// <param name="marker">Where it is, or null when that is for the party to find.</param>
    /// <param name="goal">How often it is to be done, or zero where nothing is counted.</param>
    public void Ask(ObjectiveId objective, Vector3? marker = null, int goal = 0)
    {
        if (State.Objective != objective)
        {
            State.ObjectiveStart = Tick;
        }

        State.Objective = objective;
        State.Count = 0;
        State.Goal = goal;
        Point(marker);
    }

    /// <summary>Points the party at a place.</summary>
    /// <param name="marker">Where, or null for nowhere.</param>
    public void Point(Vector3? marker)
    {
        State.Marker = marker ?? Vector3.Zero;
        State.HasMarker = marker is not null;
    }

    /// <summary>Tells the party that what it was asked for is done.</summary>
    public void Done()
    {
        world.Emit(GameEventKind.Finished, value: (int)State.Objective);
        State.Objective = ObjectiveId.None;
        State.HasMarker = false;
        State.Goal = 0;
        State.Hint = HintId.None;
    }

    /// <summary>Teaches the party something in a few words.</summary>
    /// <param name="hint">What.</param>
    public void Hint(HintId hint)
        => State.Hint = hint;

    /// <summary>Shows words over the picture.</summary>
    /// <param name="title">Which.</param>
    public void Title(TitleId title)
    {
        State.Title = title;
        State.TitleStart = Tick;
    }

    /// <summary>Changes the time of day and what lies in the air.</summary>
    /// <param name="hour">The hour.</param>
    /// <param name="mood">What lies in the air.</param>
    /// <param name="signs">What is to be seen that should not be.</param>
    public void Weather(float hour, TownMood mood, Signs signs)
    {
        State.Hour = hour;
        State.Mood = mood;
        State.Signs = signs | ErrandSigns;
    }

    /// <summary>Shows or hides one of the things that should not be.</summary>
    /// <param name="sign">Which.</param>
    /// <param name="isThere">Whether it is to be seen.</param>
    public void Sign(Signs sign, bool isThere = true)
        => State.Signs = isThere ? State.Signs | sign : State.Signs & ~sign;

    /// <summary>Changes what is to be heard.</summary>
    /// <param name="track">The music.</param>
    /// <param name="ambience">What lies under it.</param>
    public void Hear(MusicTrack track, AmbienceKind ambience)
    {
        State.Track = track;
        State.Ambience = ambience;
    }

    /// <summary>Has somebody say something in passing.</summary>
    /// <param name="who">Who.</param>
    /// <param name="bark">What.</param>
    /// <param name="isUrgent">Whether it is said even when something else has just been.</param>
    public void Bark(Townsfolk who, BarkId bark, bool isUrgent = false)
    {
        if (!isUrgent && Tick - barkedAt < barkGap)
        {
            return;
        }

        barkedAt = Tick;
        Folk? somebody = story.Find(who);
        world.Emit(GameEventKind.Barked, somebody?.Id ?? 0, value: (int)bark, flags: (int)who, position: somebody?.State.Position + new Vector3(0, 1.7f, 0) ?? Party.FirstOrDefault()?.State.Center ?? Vector3.Zero);
    }

    /// <summary>Lets something be heard.</summary>
    /// <param name="sound">What.</param>
    /// <param name="place">Where, or null for everywhere.</param>
    public void Sound(SoundKind sound, Vector3? place = null)
        => world.Emit(GameEventKind.Sounded, value: (int)sound, flags: place is null ? 1 : 0, position: place ?? Vector3.Zero);

    /// <summary>Gives a hero something to keep.</summary>
    /// <param name="player">The hero.</param>
    /// <param name="find">What.</param>
    public void Give(Player player, Kit find)
    {
        PlayerState state = player.State;

        if (find == Kit.None || state.Kit.HasFlag(find))
        {
            return;
        }

        state.Kit |= find;
        world.Emit(GameEventKind.Found, player.Id, player.Id, (int)find, position: state.Center);
        CharmId charm = Enum.GetValues<CharmId>().FirstOrDefault(charm => charm != CharmId.None && find.Holds(charm));

        // A charm found while there is room for one is simply carried from then on.
        if (charm != CharmId.None && state.SecondCharm == CharmId.None)
        {
            state.Charms = state.FirstCharm == CharmId.None ? (int)charm : (int)state.FirstCharm | ((int)charm << 8);
            story.Refit(state);
            state.Health = story.IsHarmless ? state.MaxHealth : state.Health;
        }
    }

    /// <summary>Gives every hero something to keep.</summary>
    /// <param name="find">What.</param>
    public void GiveAll(Kit find)
    {
        foreach (Player player in Party)
        {
            Give(player, find);
        }
    }

    /// <summary>Works out anew what a hero can bear and do.</summary>
    /// <param name="player">The hero.</param>
    public void Refit(Player player)
        => story.Refit(player.State);

    /// <summary>Puts food into a hero's bag.</summary>
    /// <param name="player">The hero.</param>
    /// <param name="bread">How many loaves.</param>
    /// <param name="jam">How many jars of jam.</param>
    public void Feed(Player player, int bread, int jam = 0)
    {
        if (bread + jam == 0)
        {
            return;
        }

        player.State.Bread = Math.Min(player.State.Bread + bread, 9);
        player.State.Jam = Math.Min(player.State.Jam + jam, 5);
        world.Emit(GameEventKind.Found, player.Id, player.Id, 0, jam > 0 ? 1 : 0, player.State.Center);
    }

    /// <summary>Puts food into every bag.</summary>
    /// <param name="bread">How many loaves.</param>
    /// <param name="jam">How many jars of jam.</param>
    public void FeedAll(int bread, int jam = 0)
    {
        foreach (Player player in Party)
        {
            Feed(player, bread, jam);
        }
    }

    /// <summary>Puts a tool into every hand, for as long as a chore asks for it.</summary>
    /// <param name="weapon">Which, or null to give the heroes back what is their own.</param>
    public void Lend(WeaponId? weapon)
    {
        tool = weapon;

        foreach (Player player in Party)
        {
            Arm(player);
        }
    }

    /// <summary>Puts into a hero's hand what the hero should have in it.</summary>
    /// <param name="player">The hero.</param>
    public void Arm(Player player)
    {
        WeaponId weapon = tool ?? (story.IsHarmless ? WeaponId.Bare : player.Own is { } own and not WeaponId.Bare ? own : WeaponId.Bare);

        if (player.State.Weapon != weapon)
        {
            player.State.Weapon = weapon;
            player.State.ComboStep = 0;
        }
    }

    /// <summary>Lets a hero take a tool for good.</summary>
    /// <param name="player">The hero.</param>
    /// <param name="weapon">Which.</param>
    public void Choose(Player player, WeaponId weapon)
    {
        player.Own = weapon;
        player.State.Weapon = weapon;
        player.State.ComboStep = 0;
    }

    /// <summary>Goes to the next place that the party returns to when all of it has fallen.</summary>
    /// <param name="mark">Its number.</param>
    public void Reach(int mark)
        => story.Mark = Math.Max(story.Mark, mark);

    /// <summary>Sets whether the party may fall without having to begin again.</summary>
    /// <param name="isMeant">Whether it may.</param>
    public void MeanLoss(bool isMeant)
        => story.IsLossMeant = isMeant;

    /// <summary>Goes on with another part of the story.</summary>
    /// <param name="beat">Which.</param>
    public void Turn(StoryBeat beat)
        => story.Begin(beat, 0);

    /// <summary>Notes that an errand is done.</summary>
    /// <param name="errand">Which.</param>
    public void Finish(Errands errand)
    {
        story.Finish(errand);
        State.Signs |= ErrandSigns;
    }

    /// <summary>Lets a monster in.</summary>
    /// <param name="kind">Which kind.</param>
    /// <param name="place">Where.</param>
    /// <returns>The monster.</returns>
    public Enemy Spawn(EnemyKind kind, Vector3 place)
        => world.SpawnEnemy(kind, place + new Vector3(0, 0.5f, 0));

    /// <summary>Counts the monsters that still fight.</summary>
    /// <returns>How many.</returns>
    public int Foes()
        => world.Enemies.Count(enemy => enemy.Definition.IsFoe && enemy.State.Action != EnemyAction.Dying);

    /// <summary>Holds the party in a stretch of the place. Whoever is still farther back is brought to those who are there, since a fence keeps bodies in and does not fetch them.</summary>
    /// <param name="fence">The stretch.</param>
    public void Enclose(string fence)
    {
        int number = Plan.FenceOf(fence);
        Fence area = Plan.Fences[number - 1];
        Vector3 middle = new(area.Middle.X, 0, area.Middle.Y);
        Player? first = Party.Where(IsInside).MinBy(player => Heading.FlatDistance(player.State.Position, middle));

        if (first is not null)
        {
            foreach (Player late in Party.Where(player => !IsInside(player) || MathF.Abs(player.State.Position.Y - first.State.Position.Y) > 5).ToArray())
            {
                story.Talks.Stop(late.Id);
                Rescue.Put(late, first.State.Position, first.State.Yaw);

                if (late.State.IsAlive)
                {
                    late.State.Action = PlayerAction.Idle;
                }
            }
        }

        world.Enclose(number);
        bool IsInside(Player player)
            => area.Holds(player.State.Position) && player.WetSince == 0 && !world.Ground.IsDeep(player.State.Position);
    }

    /// <summary>Holds the party in a stretch of the place until every wave of monsters there is beaten.</summary>
    /// <param name="fence">The stretch.</param>
    /// <param name="waves">The monsters of each wave for one hero. For every friend there are a few more.</param>
    /// <returns>The script.</returns>
    public IEnumerable<Cue> Fight(string fence, params EnemyKind[][] waves)
    {
        Enclose(fence);

        foreach (EnemyKind[] wave in waves)
        {
            Release(fence, wave);
            bool isLast = wave == waves[^1];
            yield return Until(() =>
            {
                Recall(fence);
                return Foes() <= (isLast ? 0 : remainder);
            });
        }

        world.Enclose(0);
        story.Restore();
    }

    /// <summary>Lets a wave of monsters into a stretch of the place.</summary>
    /// <param name="fence">The stretch.</param>
    /// <param name="wave">The monsters for one hero.</param>
    public void Release(string fence, params EnemyKind[] wave)
    {
        IEnumerable<EnemyKind> more = Enumerable.Range(0, Friends).SelectMany(_ => wave.Where(kind => world.Content.Enemies[kind].Weight == EnemyWeight.Light).Take(Math.Max(wave.Length / 2, 1)));

        foreach (EnemyKind kind in wave.Concat(more).ToArray())
        {
            Spawn(kind, Free(Plan.Fences[Plan.FenceOf(fence) - 1]));
        }
    }

    /// <summary>Helps up everyone who has fallen.</summary>
    public void Restore()
        => story.Restore();

    /// <summary>Gives every hero full health.</summary>
    public void Heal()
    {
        foreach (Player player in Party)
        {
            Rescue.Lift(player, 1);
            player.State.Health = player.State.MaxHealth;
        }
    }

    /// <summary>Tells whether any hero is near a place.</summary>
    /// <param name="place">The place.</param>
    /// <param name="distance">How near.</param>
    /// <returns>Whether one is.</returns>
    public bool IsNear(Vector3 place, float distance)
        => Party.Any(player => player.State.IsAlive && Heading.FlatDistance(player.State.Position, place) < distance && MathF.Abs(player.State.Position.Y - place.Y) < 6);

    /// <summary>Finds a place on the ground.</summary>
    /// <param name="x">Its place to the east.</param>
    /// <param name="z">Its place to the south.</param>
    /// <param name="height">A height above everything one could stand on there.</param>
    /// <returns>The highest ground below that height.</returns>
    public Vector3 On(float x, float z, float height = 60)
        => world.Ground.Settle(new Vector3(x, height, z));

    /// <summary>Puts everyone who is in a punt on dry ground.</summary>
    public void Land()
    {
        foreach (Player player in Party.Where(player => player.State.Riding != 0))
        {
            Rescue.Put(player, player.Dry, player.State.Yaw);
        }
    }

    /// <summary>Brings back whatever has ended up in the water, below a walkway or behind a wall, where no hero can get at it and it gets at no hero. To be called every tick of a fight.</summary>
    /// <param name="fence">The stretch the fight is held in.</param>
    public void Recall(string fence)
    {
        foreach (Enemy enemy in world.Enemies.Where(enemy => enemy.Definition.IsFoe && enemy.State.Action == EnemyAction.Roam).ToArray())
        {
            Vector3 feet = enemy.State.Position - new Vector3(0, enemy.Definition.Hover, 0);
            bool isLost = world.Ground.IsDeep(feet) || !Party.Any(player => player.State.IsAlive && MathF.Abs(player.State.Position.Y - feet.Y) < lostHeight && Heading.FlatDistance(player.State.Position, feet) < lostDistance && world.Ground.Sight(player.State.Center, enemy.State.Position + new Vector3(0, enemy.Definition.Height * 0.5f, 0)) >= 1);

            if (!isLost || !Party.Any(player => player.State is { IsAlive: true, Grounded: true }))
            {
                lost.Remove(enemy.Id);
            }
            else if (!lost.TryAdd(enemy.Id, Tick) && Tick - lost[enemy.Id] > lostTicks)
            {
                lost.Remove(enemy.Id);
                world.Place(enemy, Free(Plan.Fences[Plan.FenceOf(fence) - 1]));
            }
        }
    }

    // Whether nobody who walks straight from one place to another gets wet.
    private bool IsDry(Vector3 from, Vector3 to)
        => !Enumerable.Range(1, 12).Any(step => world.Ground.IsDeep(world.Ground.Settle(from.Lerp(to, step / 12f) + new Vector3(0, 1, 0))));

    // A place in a stretch that has nothing in it, is not in the water and is not right beside anyone.
    private Vector3 Free(Fence fence)
    {
        Vector3 best = Party.FirstOrDefault()?.State.Position ?? Vector3.Zero;
        float bestRoom = -1;

        for (int attempt = 0; attempt < 30; attempt++)
        {
            Vector2 spot = fence.At((world.Random.NextSingle() * 1.7f) - 0.85f, (world.Random.NextSingle() * 1.7f) - 0.85f);
            float height = Party.Where(player => player.State.IsAlive).Select(player => player.State.Position.Y).DefaultIfEmpty(0).Max() + 1.6f;
            Vector3 place = world.Ground.Settle(new Vector3(spot.X, height, spot.Y));

            if (world.Ground.IsDeep(place) || place.Y > height || world.Ground.Holds(place + new Vector3(0, 0.7f, 0), 0.5f))
            {
                continue;
            }

            float free = MathF.Min(Party.Select(player => Heading.FlatDistance(player.State.Position, place)).DefaultIfEmpty(room).Min(), world.Enemies.Select(enemy => Heading.FlatDistance(enemy.State.Position, place) * 2).DefaultIfEmpty(room).Min());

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
}
