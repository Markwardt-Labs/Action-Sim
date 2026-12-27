namespace Markwardt.LingeringSky;

/// <summary>Plays the story by itself: goes where it is sent, talks to whoever waits, does the chores and fights. It is what shows that the chapter can be finished.</summary>
/// <param name="content">The game content.</param>
/// <param name="ask">Asks the host for something: an answer, a tool, a charm.</param>
internal sealed class StoryPilot(IGameContent content, Action<RequestKind, int> ask)
{
    private readonly int planTicks = 45;
    private readonly int stuckTicks = 70;
    private readonly int patience = SimTime.Ticks(5);
    private readonly float corner = 0.55f;
    private readonly Dictionary<SceneId, PathFinder> finders = [];
    private readonly HashSet<int> greeted = [];
    private readonly Random random = new(5);
    private IReadOnlyList<(Vector3 Place, bool IsJump)> way = [];
    private int next;
    private int plannedAt = -1000;
    private Vector3 plannedTo;
    private Vector3 stuckAt;
    private int stuckSince;
    private int jumpUntil;
    private int askedAt;
    private int asked;
    private int guardUntil;
    private int chargeUntil;
    private int foldAt;
    private int roamUntil;
    private Vector3 roam;
    private StoryBeat beat;

    /// <summary>The tool it fights with once it may choose.</summary>
    public WeaponId Tool { get; init; } = WeaponId.Knife;

    /// <summary>The skill it learns.</summary>
    public SkillId Skill { get; init; } = SkillId.Roll;

    /// <summary>Whether it watches the dramas to their end, and only answers when it is asked.</summary>
    public bool IsPatient { get; init; }

    /// <summary>What it is up to, for a test that wants to say where it got stuck.</summary>
    public string Aim { get; private set; } = "";

    /// <summary>Decides what to press on the next tick.</summary>
    /// <param name="sight">What it sees.</param>
    /// <returns>The input.</returns>
    public PlayerInput Decide(StorySight sight)
    {
        PlayerState self = sight.Self;
        StoryState story = sight.Story;
        bool isOdd = sight.Tick % 2 == 0;

        if (story.Beat != beat)
        {
            beat = story.Beat;
            greeted.Clear();
        }

        if (self.Action == PlayerAction.Talk || story.Shot != ShotId.None)
        {
            return Listen(self, sight.Tick, content.Dramas.Find((TalkId)self.Param) is not null || content.Shots[story.Shot].Lines.Count > 0);
        }

        if (!self.IsAlive)
        {
            Aim = "down";
            return default;
        }

        if (sight.Friends.Where(friend => !friend.IsAlive).MinBy(friend => friend.Position.DistanceTo(self.Position)) is { } fallen && !sight.Foes.Values.Any(foe => IsFoe(foe) && Heading.FlatDistance(foe.Position, self.Position) < 5))
        {
            Aim = "help a friend up";
            return Follow(sight, fallen.Position, 1.1f, isOdd);
        }

        if (story.Objective == ObjectiveId.TipPosy || (self.Weapon != WeaponId.Bare && sight.Foes.Values.Any(foe => IsFoe(foe) && Heading.FlatDistance(foe.Position, self.Position) < 22 && MathF.Abs(foe.Position.Y - self.Position.Y) < 7)))
        {
            return Fight(sight, isOdd);
        }

        if (story.Objective is ObjectiveId.EatSomething or ObjectiveId.HoldWalk && self.Bread > 0 && self.Action == PlayerAction.Idle)
        {
            Aim = "eat";
            return PlayerInput.From(InputButtons.None, Vector3.Zero, 0, isOdd ? CommandCode.Bread : CommandCode.None);
        }

        if (story.Objective == ObjectiveId.TryIt)
        {
            return Try(sight);
        }

        if (Struck(sight) is { } prop)
        {
            return Knock(sight, prop, isOdd);
        }

        return self.Riding != 0 ? Pole(sight, isOdd) : Go(sight, isOdd);
    }

    private bool IsFoe(EnemyState foe)
        => content.Enemies[foe.Kind].IsFoe && foe.Action != EnemyAction.Dying;

    private PlayerInput Listen(PlayerState self, int tick, bool isTimed)
    {
        TalkId id = (TalkId)self.Param;
        Aim = $"listen {id} {self.TalkLine}";
        greeted.Add(asked);

        if (content.Talks.Find(id) is { HasChoice: true } talk && self.TalkLine == talk.Lines.Count - 1)
        {
            if (tick - askedAt > 20 && (!IsPatient || tick - self.ActionStart > patience))
            {
                askedAt = tick;
                ask(RequestKind.Choose, id == TalkId.ChooseMemory ? (int)Skill - 1 : id == TalkId.PaintTrain ? 1 : 0);
            }

            return default;
        }

        return PlayerInput.From(!(IsPatient && isTimed) && tick % 16 < 2 ? InputButtons.Attack : InputButtons.None, Vector3.Zero);
    }

    private PlayerInput Fight(StorySight sight, bool isOdd)
    {
        PlayerState self = sight.Self;
        EnemyState? foe = sight.Foes.Values.Where(IsTarget).MinBy(foe => foe.Position.DistanceTo(self.Position));
        bool IsTarget(EnemyState foe)
            => sight.Story.Objective == ObjectiveId.TipPosy || IsFoe(foe);

        if (foe is null)
        {
            Aim = "wait for a rival";
            return default;
        }

        Aim = $"fight {foe.Kind}";
        int id = sight.Foes.First(pair => pair.Value == foe).Key;
        EnemyDefinition definition = content.Enemies[foe.Kind];
        Vector3 toward = Heading.Toward(self.Position, foe.Position, Heading.Forward(self.Yaw));
        float gap = Heading.FlatDistance(self.Position, foe.Position) - definition.Radius;

        if (self.Health < self.MaxHealth * 0.45f && self.Bread + self.Jam > 0 && self.Action == PlayerAction.Idle && sight.Story.Objective != ObjectiveId.TipPosy)
        {
            return PlayerInput.From(InputButtons.None, -toward, 0, isOdd ? (self.Bread > 0 ? CommandCode.Bread : CommandCode.Jam) : CommandCode.None);
        }

        if (foe.Action == EnemyAction.Windup && gap < 6 && sight.Tick > guardUntil + 24)
        {
            guardUntil = sight.Tick + (random.Next(3) == 0 ? 45 : 0);
        }

        if (sight.Tick < guardUntil || (foe.Action == EnemyAction.Strike && gap < 4))
        {
            // Half the blows it stands up to and half it goes around, as a player who has listened to Maud would.
            bool steps = id % 2 == 0 && foe.Action == EnemyAction.Strike;
            return PlayerInput.From(isOdd || !steps ? InputButtons.Guard : InputButtons.None, steps ? toward.Rotated(Vector3.Up, 1.5f) : Vector3.Zero, id);
        }

        if (sight.Story.Objective == ObjectiveId.TipPosy)
        {
            return PlayerInput.From(gap < 2.6f && sight.Tick % 20 < 2 ? InputButtons.Attack : InputButtons.None, gap > 1.6f ? toward * 0.6f : Vector3.Zero, id);
        }

        if (gap > 3.4f)
        {
            return Follow(sight, foe.Position, 2.4f, isOdd) with { Target = id };
        }

        if (self.Weapon == WeaponId.Mallet)
        {
            // Held back while the other gathers itself, and only swung when there is no time to.
            if (sight.Tick > chargeUntil + 12)
            {
                chargeUntil = sight.Tick + (foe.Action is EnemyAction.Recover or EnemyAction.Stagger or EnemyAction.Launched or EnemyAction.Down ? 58 : 5);
            }

            return PlayerInput.From(sight.Tick < chargeUntil ? InputButtons.Attack : InputButtons.None, gap > 1 ? toward : Vector3.Zero, id);
        }

        // A pole is for staying out of reach: its bearer steps back from whoever comes close.
        (float near, float far) = self.Weapon == WeaponId.Pole ? (1.5f, 2.3f) : (0, 1);
        return PlayerInput.From(sight.Tick % 10 < 5 ? InputButtons.Attack : InputButtons.None, gap > far ? toward : gap < near ? -toward : Vector3.Zero, id);
    }

    private PlayerInput Try(StorySight sight)
    {
        PlayerState self = sight.Self;
        EnemyState? sack = sight.Foes.Values.FirstOrDefault();
        Aim = $"try {self.Skill}";

        if (sack is null)
        {
            return default;
        }

        Vector3 toward = Heading.Toward(self.Position, sack.Position, Vector3.Forward);
        float gap = Heading.FlatDistance(self.Position, sack.Position);

        switch (self.Skill)
        {
            case SkillId.Roll:
                return PlayerInput.From(sight.Tick % 30 < 2 ? InputButtons.Guard : InputButtons.None, toward);

            case SkillId.Riposte:
                return self.Action == PlayerAction.Guard && self.GuardedTick >= self.ActionStart && self.GuardedTick > 0
                    ? PlayerInput.From(sight.Tick % 4 < 2 ? InputButtons.Attack : InputButtons.None, Vector3.Zero)
                    : sack.Action is EnemyAction.Windup or EnemyAction.Strike && gap < 4 ? PlayerInput.From(InputButtons.Guard, Vector3.Zero) : PlayerInput.From(sight.Tick % 40 < 2 && gap < 2.4f ? InputButtons.Attack : InputButtons.None, gap > 1.8f ? toward : Vector3.Zero);

            default:
                return PlayerInput.From((self.Action == PlayerAction.Down && sight.Tick % 4 < 2) || (self.Action == PlayerAction.Idle && sight.Tick % 60 < 2 && gap < 2.4f) ? InputButtons.Attack : InputButtons.None, gap > 1.6f ? toward : Vector3.Zero);
        }
    }

    // A chore: something that is to be struck and has something left of it.
    private PropState? Struck(StorySight sight)
        => sight.Self.Weapon == WeaponId.Bare || sight.Story.Objective is not (ObjectiveId.CutReeds or ObjectiveId.KnockPegs or ObjectiveId.KnockFloats) ? null
            : sight.Props.Values.Where(prop => prop.Kind is PropKind.Reeds or PropKind.Peg or PropKind.Float && prop.Health > 0).MinBy(prop => prop.Position.DistanceTo(sight.Self.Position));

    private PlayerInput Knock(StorySight sight, PropState prop, bool isOdd)
    {
        PlayerState self = sight.Self;
        Aim = $"strike {prop.Kind}";
        float gap = Heading.FlatDistance(self.Position, prop.Position);

        if (gap > 1.5f)
        {
            return Follow(sight, prop.Position, 1.35f, isOdd);
        }

        bool isHeld = self.Weapon == WeaponId.Mallet;
        Vector3 toward = Heading.Toward(self.Position, prop.Position, Vector3.Back);
        return PlayerInput.From(isHeld ? (sight.Tick % 80 < 62 ? InputButtons.Attack : InputButtons.None) : (sight.Tick % 12 < 6 ? InputButtons.Attack : InputButtons.None), Heading.Forward(self.Yaw).Dot(toward) < 0.9f ? toward * 0.4f : Vector3.Zero);
    }

    private PlayerInput Pole(StorySight sight, bool isOdd)
    {
        PlayerState self = sight.Self;
        Vector3 goal = sight.Story.HasMarker ? sight.Story.Marker : self.Position;
        Aim = $"pole to {goal}";
        Vector3 toward = Heading.Toward(self.Position, goal, Heading.Forward(self.Yaw));

        // Round the outside of the Planks, as Maud said.
        if (goal.X < 0 && self.Position.X > -20 && self.Position.Z < 82)
        {
            toward = Heading.Toward(self.Position, new Vector3(self.Position.X > 16 ? 14 : -18, 0, 88), toward);
        }

        bool isThere = Heading.FlatDistance(self.Position, goal) < 5;
        return PlayerInput.From(self.Focus != 0 && isThere && isOdd ? InputButtons.Reaction : InputButtons.None, isThere && self.Focus != 0 ? Vector3.Zero : toward);
    }

    private PlayerInput Go(StorySight sight, bool isOdd)
    {
        PlayerState self = sight.Self;
        StoryState story = sight.Story;

        if (self.Focus != 0 && self.Action == PlayerAction.Idle && self.Grounded && Wants(sight, self.Focus))
        {
            Aim = $"use {self.Focus}";
            bool isOn = sight.Tick % 12 < 2;

            // One of the things from the shelf is only done with once it has said something.
            asked = IsKeepsake(sight, self.Focus) ? self.Focus : 0;

            if (isOn && asked == 0 && !IsGoal(sight, self.Focus))
            {
                greeted.Add(self.Focus);
            }

            return PlayerInput.From(isOn ? InputButtons.Reaction : InputButtons.None, Vector3.Zero);
        }

        Vector3? goal = Goal(sight);

        if (goal is not { } to)
        {
            Aim = $"nothing to do in {story.Beat} for {story.Objective}";
            return default;
        }

        Aim = $"go to {to} for {story.Objective}";
        return Follow(sight, to, 1.1f, isOdd);
    }

    // What it goes for: whatever offers itself and has not been turned to yet, and otherwise the marker.
    private Vector3? Goal(StorySight sight)
    {
        StoryState story = sight.Story;
        PlayerState self = sight.Self;

        switch (story.Objective)
        {
            case ObjectiveId.TakeTool:
                return sight.Props.Values.FirstOrDefault(prop => content.Props.IsOffered(prop) && content.Props[prop.Kind].Tool == Tool)?.Position;

            case ObjectiveId.EnjoyFair:
                return sight.Folk.Where(pair => pair.Value.Verb == Verb.Talk && !greeted.Contains(pair.Key)).Select(pair => (Vector3?)pair.Value.Position).MinBy(place => place!.Value.DistanceTo(self.Position));

            case ObjectiveId.LookAtShelf:
            case ObjectiveId.ListenToThings:
                return sight.Props.Where(pair => pair.Value.Verb is Verb.Look or Verb.Hold && pair.Value.Kind is PropKind.Top or PropKind.OarBlade or PropKind.Doll && (!greeted.Contains(pair.Key) || pair.Value.Stage == 1)).Select(pair => (Vector3?)pair.Value.Position).MinBy(place => place!.Value.DistanceTo(self.Position));

            case ObjectiveId.ThreeErrands:
                return sight.Props.Values.Where(prop => prop.Kind == PropKind.Passage && prop.Verb == Verb.Go).Select(prop => (Vector3?)prop.Position).FirstOrDefault();

            case ObjectiveId.CatchLantern:
                return sight.Props.Values.Where(prop => prop.Kind == PropKind.Lantern).Select(prop => (Vector3?)(prop.Position - new Vector3(0, 1, 0))).FirstOrDefault();

            case ObjectiveId.EndOfPlanks when !story.HasMarker:
                return content.Places.Plan(story.Scene)?.Spots["middle"];

            case ObjectiveId.ClimbRise or ObjectiveId.FindBoathouse when !story.HasMarker:
                return null;

            case ObjectiveId.PoleParcels:
                return sight.Props.Values.Where(prop => prop.Kind == PropKind.Punt).Select(prop => (Vector3?)prop.Position).MinBy(place => place!.Value.DistanceTo(self.Position));

            default:
                return story.HasMarker ? story.Marker : null;
        }
    }

    private bool Wants(StorySight sight, int focus)
    {
        if (sight.Folk.TryGetValue(focus, out FolkState? folk))
        {
            return folk.Verb == Verb.Give || !greeted.Contains(focus) || IsGoal(sight, focus);
        }

        return sight.Props.TryGetValue(focus, out PropState? prop) && prop.Kind switch
        {
            PropKind.Knife or PropKind.Pole or PropKind.Mallet => content.Props[prop.Kind].Tool == Tool,
            PropKind.Punt => sight.Story.Objective == ObjectiveId.PoleParcels,
            PropKind.Slate or PropKind.Door or PropKind.Drop or PropKind.None or PropKind.Paint => !greeted.Contains(focus),
            PropKind.Top or PropKind.OarBlade or PropKind.Doll => !greeted.Contains(focus) || prop.Stage == 1,
            _ => true
        };
    }

    private bool IsKeepsake(StorySight sight, int focus)
        => sight.Props.TryGetValue(focus, out PropState? prop) && (prop.Kind is PropKind.Top or PropKind.OarBlade or PropKind.Doll);

    private bool IsGoal(StorySight sight, int focus)
        => sight.Story.HasMarker && ((sight.Folk.TryGetValue(focus, out FolkState? folk) && folk.Position.DistanceTo(sight.Story.Marker) < 2.6f && sight.Folk.Values.All(other => other.Position.DistanceTo(sight.Story.Marker) >= folk.Position.DistanceTo(sight.Story.Marker))) || (sight.Props.TryGetValue(focus, out PropState? prop) && prop.Position.DistanceTo(sight.Story.Marker) < 1));

    private PlayerInput Follow(StorySight sight, Vector3 to, float near, bool isOdd)
    {
        PlayerState self = sight.Self;
        int tick = sight.Tick;
        Ground ground = content.Places.Ground(self.Scene);

        if (Heading.FlatDistance(self.Position, stuckAt) > 0.7f)
        {
            stuckAt = self.Position;
            stuckSince = tick;
        }
        else if (tick - stuckSince > stuckTicks && tick > roamUntil)
        {
            // It has run into something it does not understand, and tries somewhere else for a moment.
            roamUntil = tick + 26;
            float angle = random.NextSingle() * MathF.Tau;
            roam = new Vector3(MathF.Sin(angle), 0, MathF.Cos(angle));
            stuckSince = tick;
            plannedAt = -1000;
        }

        if (tick < roamUntil)
        {
            return PlayerInput.From(tick % 24 < 12 ? InputButtons.Jump : InputButtons.None, roam);
        }

        if (!finders.TryGetValue(self.Scene, out PathFinder? finder))
        {
            finder = new PathFinder(ground);
            finders.Add(self.Scene, finder);
        }

        if (self.Grounded && next >= way.Count && Heading.FlatDistance(self.Position, to) < 9 && finder.IsOpen(self.Position, to))
        {
            Vector3 path = Heading.Flat(to - self.Position);

            // It goes closer than it has to, since what lies side by side only offers itself to whoever stands right before it.
            return PlayerInput.From(InputButtons.None, path.Length() > near * 0.5f ? path.Normalized() * (path.Length() > near ? 1 : 0.5f) : Vector3.Zero);
        }

        if (self.Grounded && (tick - plannedAt > planTicks * (self.Scene == SceneId.Town ? 40 : 6) || next >= way.Count || plannedTo.DistanceTo(to) > 1.2f || tick - foldAt < 2) && tick - plannedAt > planTicks / 3)
        {
            way = finder.Find(self.Position, to, near);
            next = 0;
            plannedAt = tick;
            plannedTo = to;
        }

        while (next < way.Count && Heading.FlatDistance(self.Position, way[next].Place) < corner && MathF.Abs(self.Position.Y - way[next].Place.Y) < 1.1f)
        {
            next++;
        }

        if (next >= way.Count)
        {
            Vector3 rest = Heading.Flat(to - self.Position);
            return PlayerInput.From(InputButtons.None, rest.Length() > near ? rest.Normalized() * 0.7f : Vector3.Zero);
        }

        (Vector3 place, bool isJump) = way[next];

        // A place that is suddenly far off means that the ground has folded, and the way has to be found anew.
        if (Heading.FlatDistance(self.Position, place) > 8)
        {
            foldAt = tick;
            next = way.Count;
        }

        // It leaps from the edge and not before.
        Vector3 ahead = self.Position + (Heading.Toward(self.Position, place, Vector3.Zero) * 0.7f);
        bool isAtEdge = ground.Floor(ahead, 0.5f) < self.Position.Y - 0.4f || Heading.FlatDistance(self.Position, place) < 1.5f;

        if (isJump && isAtEdge && self.Grounded && tick > jumpUntil + 6)
        {
            jumpUntil = tick + 18;
        }

        Vector3 toward = Heading.Toward(self.Position, place, Heading.Forward(self.Yaw));

        // Where the way goes straight on for a while without a leap, it sprints.
        bool isStraight = next + 4 < way.Count && way.Skip(next).Take(5).All(step => !step.IsJump && Heading.Toward(self.Position, step.Place, toward).Dot(toward) > 0.9f);
        return PlayerInput.From(tick < jumpUntil ? InputButtons.Jump : isStraight ? InputButtons.Sprint : InputButtons.None, toward);
    }
}
