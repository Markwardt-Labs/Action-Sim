namespace Markwardt.LingeringSky;

/// <summary>
/// Tells the story on the host: plays the scripts of its parts one after the other, and keeps the people and things in them. The
/// scripts say what happens, this class keeps it going, whoever joins, leaves or falls meanwhile.
/// </summary>
internal sealed class StoryDirector
{
    /// <summary>Makes a teller.</summary>
    /// <param name="world">The world the story happens in.</param>
    /// <param name="journey">How far the story has come.</param>
    /// <param name="gathers">Whether the story waits until everyone who has come has made a hero.</param>
    public StoryDirector(World world, JourneyRecord journey, bool gathers = false)
    {
        this.world = world;
        this.journey = journey.Sanitize();
        Talks = new Conversation(world, this);
        Rescue = new Rescue(world, this);
        focus = new FocusFinder(world, this);
        Stage = new Stage(world, this);
        Life = new TownLife(world, this);
        acts = [new FirstDayAct(Stage), new SecondDayAct(Stage), new BreachAct(Stage), new HollowAct(Stage), new LeavingAct(Stage)];
        State.Beat = this.journey.Beat;
        State.TrainColor = this.journey.TrainColor;
        State.TrainName = this.journey.TrainName;
        State.IsGathering = gathers;
        Errands = this.journey.Errands;
    }

    private readonly World world;
    private readonly JourneyRecord journey;
    private readonly FocusFinder focus;
    private readonly IReadOnlyList<Act> acts;
    private readonly List<Folk> folk = [];
    private readonly List<Prop> props = [];
    private readonly Stack<IEnumerator<Cue>> scripts = new();
    private readonly Shortcut shortcut = new();
    private readonly int stepsPerTick = 64;
    private readonly int lostTicks = 130;
    private readonly int fadeTicks = 34;
    private readonly float clearedShare = 0.5f;
    private readonly int blindTicks = 36;
    private readonly int silentTicks = SimTime.Ticks(12);
    private readonly int longestTicks = SimTime.Ticks(30);
    private readonly int gatheredTicks = SimTime.Ticks(3);
    private Cue? cue;
    private int lostSince;
    private bool isBegun;
    private bool isLit;
    private bool isSkipped;
    private int arrived;
    private int seen;

    /// <summary>What every player is told of the story.</summary>
    public StoryState State { get; } = new();

    /// <summary>What the scripts set scenes with.</summary>
    public Stage Stage { get; }

    /// <summary>Runs the talks.</summary>
    public Conversation Talks { get; }

    /// <summary>Looks after the heroes.</summary>
    public Rescue Rescue { get; }

    /// <summary>Moves the people who only live in the town.</summary>
    public TownLife Life { get; }

    /// <summary>The errands that are done.</summary>
    public Errands Errands { get; private set; }

    /// <summary>The place in the current part that the party returns to when all of it has fallen.</summary>
    public int Mark { get; set; }

    /// <summary>Everybody on the stage.</summary>
    public IReadOnlyList<Folk> Folk => folk;

    /// <summary>Everything on the stage.</summary>
    public IReadOnlyList<Prop> Props => props;

    /// <summary>Whether nothing can hurt anyone, as it is until the sky breaks.</summary>
    public bool IsHarmless => !State.Signs.HasFlag(Signs.Gauges);

    /// <summary>Whether the party goes on when all of it has fallen, because it was meant to.</summary>
    public bool IsLossMeant { get; set; }

    /// <summary>Whether tools and charms can be changed right now.</summary>
    public bool CanChangeGear => !IsHarmless && !world.Enemies.Any(enemy => enemy.Definition.IsFoe && enemy.State.Action != EnemyAction.Dying);

    /// <summary>Advances the story by one tick, before anyone moves.</summary>
    public void Step()
    {
        if (world.Players.Count == 0)
        {
            return;
        }

        foreach (Player player in world.Players)
        {
            player.Pressed = player.Input.Sanitize().Buttons & ~player.State.Held;
        }

        if (State.IsGathering)
        {
            Gather();
            return;
        }

        if (!isBegun)
        {
            isBegun = true;
            Begin(journey.Beat, 0);
        }

        Talks.Step();
        focus.Step();
        Lose();
        Play();
        Life.Step();

        foreach (Folk somebody in folk)
        {
            somebody.Step(world.Ground, world.Tick);
        }

        folk.RemoveAll(somebody => somebody.LeavesAt != 0 && (!somebody.IsWalking || world.Tick >= somebody.LeavesAt));

        // Whoever comes along without a hero makes one while the others play on, and nothing can happen to it meanwhile.
        foreach (Player player in world.Players.Where(player => State.IsDesigning(player.Id)))
        {
            Stage.Hold(player);
        }
    }

    /// <summary>Looks after the heroes, once everyone has moved.</summary>
    public void Follow()
    {
        Rescue.Step();

        foreach (Prop prop in props)
        {
            StateCodec<PropState>.Round(prop.State);
        }

        StateCodec<StoryState>.Round(State);
    }

    /// <summary>Goes to a part of the story and plays it.</summary>
    /// <param name="beat">Which part.</param>
    /// <param name="mark">The place in it.</param>
    public void Begin(StoryBeat beat, int mark)
    {
        Talks.Stop();
        cue = null;

        while (scripts.TryPop(out IEnumerator<Cue>? script))
        {
            script.Dispose();
        }

        State.Beat = beat;
        Mark = mark;
        lostSince = 0;
        IsLossMeant = false;

        foreach (Act act in acts)
        {
            if (act.Play(beat, mark) is { } script)
            {
                scripts.Push(script.GetEnumerator());
                return;
            }
        }
    }

    /// <summary>
    /// Jumps to the beginning of any part, for testing. Nothing of where the story was is left, and every hero has what one would
    /// have found by then. Nothing is kept from then on. This is for the host alone and is never asked for over the network.
    /// </summary>
    /// <param name="beat">Which part, which may be the one being told or one before it.</param>
    public void Skip(StoryBeat beat)
    {
        if (State.IsGathering || !Enum.IsDefined(beat))
        {
            return;
        }

        isBegun = true;
        arrived = 0;
        Talks.Stop();
        world.Clear();
        world.Enclose(0);
        folk.Clear();
        props.Clear();
        Life.Reset();
        Rescue.Reset();
        Stage.Reset();
        Errands = (beat > StoryBeat.FoldedPlanks ? Errands.Planks : Errands.None) | (beat > StoryBeat.DryMere ? Errands.Mere : Errands.None) | (beat > StoryBeat.LongRise ? Errands.Rise : Errands.None);
        isSkipped = true;

        // So that the place counts as a new one, and the script waits in the dark for the party to see it, as after loading.
        State.SceneStart = 0;
        State.Signs = Signs.None;
        State.Objective = ObjectiveId.None;
        State.Count = 0;
        State.Goal = 0;
        State.HasMarker = false;
        State.Shot = ShotId.None;
        State.Title = TitleId.None;
        State.Hint = HintId.None;
        State.DarkFrom = 0;
        State.DarkUntil = 0;
        State.Boss = 0;
        State.IsDuel = false;
        State.IsHidden = false;

        foreach (Player player in world.Players)
        {
            Outfit(player, beat);
        }

        Begin(beat, 0);
    }

    /// <summary>Jumps to the part of the story a drama belongs to, puts its place together and plays nothing but the drama, to look at it.</summary>
    /// <param name="talk">What is said in it.</param>
    public void Rehearse(TalkId talk)
    {
        if (State.IsGathering || world.Content.Dramas.Find(talk) is not { } drama)
        {
            return;
        }

        Skip(drama.Beat);

        if (scripts.TryPop(out IEnumerator<Cue>? act))
        {
            scripts.Push(Rehearsal(talk, act).GetEnumerator());
        }
    }

    /// <summary>Lets a player into the story.</summary>
    /// <param name="player">The player.</param>
    /// <param name="hero">What the player's hero brings.</param>
    /// <param name="designs">Whether the player still has to make that hero. While the party gathers, everybody can go over theirs.</param>
    public void Admit(Player player, HeroRecord hero, bool designs = false)
    {
        State.Design(player.Id, designs || State.IsGathering);
        PlayerState state = player.State;
        hero.Sanitize().Equip(state);
        state.IsTrial = isSkipped;
        state.Scene = world.Scene;
        state.Fence = world.Fence;
        state.Magic = 0;
        state.Surge = 0;
        state.Tonics = 0;
        state.Ethers = 0;
        Provide(state);
        player.Own = state.Weapon;
        Refit(state);
        state.Health = state.MaxHealth;
        Stage.Arm(player);

        if (world.Players.Where(friend => friend != player).MaxBy(friend => friend.State.IsAlive) is { } near)
        {
            Rescue.Bring(player, near);
        }
        else if (world.Content.Places.Plan(world.Scene) is { } plan)
        {
            Rescue.Put(player, plan.Arrival, plan.ArrivalYaw);
        }
    }

    /// <summary>Takes note that a player has left the story.</summary>
    /// <param name="player">The player.</param>
    public void Release(Player player)
        => State.Design(player.Id, false);

    /// <summary>Changes what a hero looks like, which only its player can ask for and only while they still make it.</summary>
    /// <param name="player">The player.</param>
    /// <param name="look">The look.</param>
    public void Dress(Player player, Appearance look)
    {
        if (State.IsDesigning(player.Id))
        {
            player.Look = look;
        }
    }

    /// <summary>Carries out what a player asks for.</summary>
    /// <param name="player">The player.</param>
    /// <param name="kind">What.</param>
    /// <param name="value">A number whose meaning depends on that, off the network.</param>
    public void Obey(Player player, RequestKind kind, int value)
    {
        PlayerState state = player.State;

        switch (kind)
        {
            case RequestKind.See:
                player.CanSee = value != 0;
                break;

            case RequestKind.Ready when value != 0 && State.IsDesigning(player.Id):
                State.Design(player.Id, false);
                Equip(player);
                Stage.Free(player);
                break;

            case RequestKind.Ready when value == 0 && State.IsGathering:
                State.Design(player.Id, true);
                break;

            case RequestKind.Choose:
                Talks.Answer(player.Id, value);
                break;

            case RequestKind.Hold when CanChangeGear && value > (int)WeaponId.Bare && state.Kit.Holds((WeaponId)value) && state.Action == PlayerAction.Idle:
                state.Weapon = (WeaponId)value;
                player.Own = state.Weapon;
                state.ComboStep = 0;
                break;

            case RequestKind.Wear when CanChangeGear && state.Kit.Holds((CharmId)value):
                Wear(state, (CharmId)value);
                break;

            case RequestKind.Dress when Enum.IsDefined((Dress)value) && state.Kit.Holds((Dress)value):
                state.Dress = (Dress)value;
                break;
        }

        StateCodec<PlayerState>.Round(state);
    }

    /// <summary>Works out what a hero can bear and do from what the hero carries and has learned.</summary>
    /// <param name="state">The hero, which is changed in place.</param>
    public void Refit(PlayerState state)
    {
        state.MaxHealth = Tuning.StoryHealth + (state.Wears(CharmId.BakersButton) ? Tuning.ButtonHealth : 0);
        state.Health = Math.Min(state.Health, state.MaxHealth);
        state.Talents = state.Skill switch
        {
            SkillId.Roll => Talents.Roll,
            SkillId.Riposte => Talents.Riposte,
            SkillId.SpringUp => Talents.SpringUp,
            _ => Talents.None
        };
    }

    /// <summary>Notes that an errand is done.</summary>
    /// <param name="errand">Which.</param>
    public void Finish(Errands errand)
        => Errands |= errand;

    /// <summary>Lets the blow of a player fall on the things of the story.</summary>
    /// <param name="player">Who strikes.</param>
    /// <param name="move">The move.</param>
    /// <param name="start">When it began.</param>
    /// <param name="index">Which of its hits.</param>
    public void Strike(Player player, MoveDefinition move, int start, int index)
    {
        foreach (Prop prop in props.ToArray())
        {
            if (world.Content.Props.BodyOf(prop.Id, prop.State) is not { IsTargetable: true } body
                || !world.Combat.Reaches(player.State.Position, player.State.Yaw, move.Hits[index], body.Position, body.Radius, body.Height, out Vector3 contact)
                || !player.Hits.Mark(start, move.BlowOf(index), prop.Id))
            {
                continue;
            }

            prop.Suffer(prop.Harm?.Invoke(player, move) ?? 1, world.Content.Props[prop.State.Kind].Stages, world.Tick);
            world.Emit(GameEventKind.Struck, player.Id, prop.Id, prop.State.Health, (int)prop.State.Kind, contact);

            if (prop.State.Health == 0)
            {
                prop.Broken?.Invoke(player);
            }
        }
    }

    /// <summary>Tells every motor of the people and things in the way.</summary>
    /// <param name="bodies">The list they are added to.</param>
    public void Survey(List<BodyInfo> bodies)
    {
        foreach (Prop prop in props)
        {
            if (world.Content.Props.BodyOf(prop.Id, prop.State) is { } body)
            {
                bodies.Add(body);
            }
        }

        foreach (Folk somebody in folk)
        {
            bodies.Add(BodyOf(somebody.Id, somebody.State));
        }
    }

    /// <summary>Tells how somebody of the story stands in the way.</summary>
    /// <param name="id">The entity.</param>
    /// <param name="state">Who.</param>
    /// <returns>The body, which nobody can strike and which is not in the way once nothing is left to be seen of it.</returns>
    public static BodyInfo BodyOf(int id, FolkState state)
        => new(id, BodyKind.Folk, state.Position, 0.32f, 1.6f, false, state.Faint < 100 && state.Gesture is not (FolkGesture.Lie or FolkGesture.Climb), default, state.Position.Y);

    /// <summary>Adds everything of the story to what the network carries.</summary>
    /// <param name="entities">The entities of the frame.</param>
    public void Capture(Dictionary<int, EntityRecord> entities)
    {
        entities[World.StoryId] = new EntityRecord(EntityType.Story, StateCodec<StoryState>.Write(State));

        foreach (Folk somebody in folk)
        {
            entities[somebody.Id] = new EntityRecord(EntityType.Folk, StateCodec<FolkState>.Write(somebody.State));
        }

        foreach (Prop prop in props)
        {
            entities[prop.Id] = new EntityRecord(EntityType.Prop, StateCodec<PropState>.Write(prop.State));
        }
    }

    /// <summary>Finds somebody.</summary>
    /// <param name="who">Who.</param>
    /// <returns>Them, or null when they are not on the stage.</returns>
    public Folk? Find(Townsfolk who)
        => folk.FirstOrDefault(somebody => somebody.State.Who == who);

    /// <summary>Finds a thing.</summary>
    /// <param name="id">The entity.</param>
    /// <returns>The thing, or null when it is not on the stage.</returns>
    public Prop? FindProp(int id)
        => props.FirstOrDefault(prop => prop.Id == id);

    /// <summary>Finds where somebody or something is.</summary>
    /// <param name="id">The entity.</param>
    /// <returns>The place, or null.</returns>
    public Vector3? PlaceOf(int id)
        => folk.FirstOrDefault(somebody => somebody.Id == id)?.State.Position ?? FindProp(id)?.State.Position ?? world.FindEnemy(id)?.State.Position;

    /// <summary>Puts somebody on the stage.</summary>
    /// <param name="somebody">Who.</param>
    public void Add(Folk somebody)
        => folk.Add(somebody);

    /// <summary>Puts a thing on the stage.</summary>
    /// <param name="prop">What.</param>
    public void Add(Prop prop)
        => props.Add(prop);

    /// <summary>Takes a thing off the stage.</summary>
    /// <param name="prop">What.</param>
    public void Remove(Prop prop)
        => props.Remove(prop);

    /// <summary>Takes somebody off the stage.</summary>
    /// <param name="who">Who.</param>
    public void Remove(Townsfolk who)
        => folk.RemoveAll(somebody => somebody.State.Who == who);

    /// <summary>Takes somebody off the stage.</summary>
    /// <param name="somebody">Who.</param>
    public void Remove(Folk somebody)
        => folk.Remove(somebody);

    /// <summary>Has people leave the stage once they are where they are going.</summary>
    /// <param name="tick">When they leave it at the latest.</param>
    /// <param name="who">Who.</param>
    public void Leave(int tick, IReadOnlyList<Townsfolk> who)
    {
        foreach (Folk somebody in folk.Where(somebody => who.Contains(somebody.State.Who)))
        {
            somebody.LeavesAt = tick;
        }
    }

    /// <summary>Marks everybody and everything as left over from before, until they are used again. Whoever only lives in the town belongs to no scene.</summary>
    public void Age()
    {
        foreach (Folk somebody in folk.Where(somebody => !somebody.IsPasserby))
        {
            somebody.IsStale = true;
        }

        foreach (Prop prop in props)
        {
            prop.IsStale = true;
        }
    }

    /// <summary>Takes off the stage whatever was not used again.</summary>
    public void Sweep()
    {
        folk.RemoveAll(somebody => somebody.IsStale);
        props.RemoveAll(prop => prop.IsStale);
    }

    /// <summary>Helps up everyone who has fallen, as the end of a fight does.</summary>
    public void Restore()
    {
        foreach (Player player in world.Players)
        {
            Rescue.Lift(player, clearedShare);
        }
    }

    // Nothing is told until everyone who has come has made a hero. The moment that is left then is for whoever wants to go over theirs once more, or comes just in time.
    private void Gather()
    {
        Stage.Freeze();

        if (State.Designing != 0)
        {
            State.GatheredAt = 0;
        }
        else if (State.GatheredAt == 0)
        {
            State.GatheredAt = world.Tick + gatheredTicks;
        }
        else if (world.Tick >= State.GatheredAt)
        {
            State.GatheredAt = 0;
            State.IsGathering = false;
        }
    }

    // The others may have found their tools while a late friend was still making their hero.
    private void Equip(Player player)
    {
        if (State.IsGathering || player.Own is not (null or WeaponId.Bare))
        {
            return;
        }

        player.State.Weapon = WeaponId.Bare;
        Provide(player.State);
        player.Own = player.State.Weapon;
        Stage.Arm(player);
    }

    // Whoever comes along later in the story than they have been themselves is not left without a tool, or without anything to learn from.
    private void Provide(PlayerState state)
    {
        Kit tools = Kit.Knife | Kit.Pole | Kit.Mallet;
        StoryBeat beat = isBegun ? State.Beat : journey.Beat;

        if (beat > StoryBeat.Breach || (isBegun && beat == StoryBeat.Breach && Mark > 0))
        {
            state.Kit |= tools;
        }

        if (beat > StoryBeat.Magpie)
        {
            state.Energy = Math.Max(state.Energy, Tuning.MythGift);
        }

        if (state.Weapon == WeaponId.Bare)
        {
            state.Weapon = state.Kit.HasFlag(Kit.Knife) ? WeaponId.Knife : state.Kit.HasFlag(Kit.Pole) ? WeaponId.Pole : state.Kit.HasFlag(Kit.Mallet) ? WeaponId.Mallet : WeaponId.Bare;
        }
    }

    // What a hero who is skipped to a part has and holds there, on their feet and whole.
    private void Outfit(Player player, StoryBeat beat)
    {
        PlayerState state = player.State;
        state.IsTrial = true;
        WeaponId tool = player.Own is { } own and not WeaponId.Bare ? own : WeaponId.Knife;
        SkillId skill = state.Skill != SkillId.None ? state.Skill : beat > StoryBeat.Memories ? SkillId.Roll : SkillId.None;
        HeroRecord hero = shortcut.To(beat, tool).Hero with { Skill = skill, Dress = beat > StoryBeat.Departure ? LingeringSky.Dress.TravelingCoat : LingeringSky.Dress.Own };
        hero.Sanitize().Equip(state);
        player.Own = state.Weapon;
        player.WetSince = 0;
        state.Riding = 0;
        state.Carry = PropKind.None;
        state.Velocity = Vector3.Zero;
        state.Buffered = BufferedKind.None;
        state.ComboStep = 0;

        if (!State.IsDesigning(player.Id))
        {
            state.Action = PlayerAction.Idle;
        }

        Refit(state);
        state.Health = state.MaxHealth;
        StateCodec<PlayerState>.Round(state);
    }

    private void Wear(PlayerState state, CharmId charm)
    {
        (CharmId first, CharmId second) = (state.FirstCharm, state.SecondCharm);

        if (first == charm)
        {
            (first, second) = (second, CharmId.None);
        }
        else if (second == charm)
        {
            second = CharmId.None;
        }
        else if (first == CharmId.None)
        {
            first = charm;
        }
        else
        {
            second = charm;
        }

        state.Charms = (int)first | ((int)second << 8);
        int before = state.MaxHealth;
        Refit(state);
        state.Health = Math.Clamp(state.Health + Math.Max(state.MaxHealth - before, 0), 1, state.MaxHealth);
    }

    // A new place takes a moment to be built on every machine. The script waits in the dark until all of the party can see it, though not for long, so that nobody misses what it begins with.
    private bool IsUnseen()
    {
        if (seen == State.SceneStart)
        {
            return false;
        }

        if (arrived != State.SceneStart)
        {
            arrived = State.SceneStart;
            isLit = State.DarkFrom == 0 || State.DarkUntil != 0;
        }

        int waited = world.Tick - arrived;

        // On the first arrival a slow machine may take a while to say anything at all.
        if (waited < blindTicks || (waited < longestTicks && world.Players.Any(player => player.CanSee == false)) || (seen == 0 && waited < silentTicks && world.Players.Any(player => player.CanSee is null)))
        {
            Stage.Freeze();
            // Zero would mean that it is light.
            State.DarkFrom = arrived == blindTicks ? -1 : arrived - blindTicks;
            State.DarkUntil = 0;
            State.TitleStart = State.TitleStart >= arrived ? world.Tick + blindTicks : State.TitleStart;
            return true;
        }

        seen = arrived;
        Stage.Thaw();

        if (isLit)
        {
            Stage.Lighten();
        }

        return false;
    }

    private void Play()
    {
        for (int step = 0; step < stepsPerTick; step++)
        {
            if (IsUnseen())
            {
                return;
            }

            if (cue is { IsOver: { } isOver })
            {
                if (!isOver())
                {
                    return;
                }

                cue = null;
            }

            if (!scripts.TryPeek(out IEnumerator<Cue>? script))
            {
                if (State.Beat == StoryBeat.End)
                {
                    return;
                }

                Begin(State.Beat + 1, 0);
                continue;
            }

            // A script may go to another part of the story itself, and is no longer on top then.
            bool goesOn = script.MoveNext();

            if (!scripts.TryPeek(out IEnumerator<Cue>? top) || top != script)
            {
                continue;
            }

            if (!goesOn)
            {
                scripts.Pop().Dispose();
            }
            else if (script.Current.Scenes is { } scenes)
            {
                scripts.Push(scenes.GetEnumerator());
            }
            else
            {
                cue = script.Current;
            }
        }
    }

    // Plays the script of a part only until everybody and everything is in place.
    private IEnumerable<Cue> Rehearsal(TalkId talk, IEnumerator<Cue> act)
    {
        Stack<IEnumerator<Cue>> open = new([act]);

        while (folk.Count + props.Count == 0 && open.TryPeek(out IEnumerator<Cue>? script))
        {
            if (!script.MoveNext())
            {
                open.Pop().Dispose();
            }
            else if (script.Current.Scenes is { } scenes)
            {
                open.Push(scenes.GetEnumerator());
            }
            else if (folk.Count + props.Count == 0)
            {
                yield return script.Current;
            }
        }

        foreach (IEnumerator<Cue> script in open)
        {
            script.Dispose();
        }

        State.Shot = ShotId.None;
        State.Title = TitleId.None;
        State.Objective = ObjectiveId.None;
        yield return Stage.Talk(talk);
        Stage.Lighten();
        yield return Stage.Until(() => false);
    }

    // When all have fallen the picture goes dark, and the party finds itself where the fight began.
    private void Lose()
    {
        if (world.Players.Any(player => player.State.IsAlive && !State.IsDesigning(player.Id)) || world.Players.All(player => State.IsDesigning(player.Id)))
        {
            lostSince = 0;
            return;
        }

        if (IsLossMeant)
        {
            return;
        }

        if (lostSince == 0)
        {
            lostSince = world.Tick;
        }

        if (world.Tick == lostSince + lostTicks - fadeTicks)
        {
            Stage.Darken();
        }
        else if (world.Tick >= lostSince + lostTicks)
        {
            world.Clear();
            world.Enclose(0);

            foreach (Player player in world.Players)
            {
                Rescue.Lift(player, 1);
                player.State.Bread = Math.Max(player.State.Bread, 2);
            }

            Begin(State.Beat, Mark);
            Stage.Lighten();
        }
    }
}
