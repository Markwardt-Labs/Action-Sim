namespace Markwardt.LingeringSky;

/// <summary>
/// Plays a drama on the host: puts everybody on their marks while the picture is dark, has them walk, turn and move as its lines go
/// by, and goes on from line to line by itself, sooner when somebody presses a button.
/// </summary>
/// <param name="stage">What scenes are set with.</param>
/// <param name="talks">Runs the talk.</param>
/// <param name="drama">What is played.</param>
/// <param name="done">What comes of the answer, or null.</param>
internal sealed class DramaRun(Stage stage, Conversation talks, Drama drama, Action<int>? done)
{
    private readonly float lettersPerSecond = 14.5f;
    private readonly float breath = 1.3f;
    private readonly float rest = 0.7f;
    private readonly int skipTicks = 40;
    private readonly float turnRate = 6;
    private readonly float stopping = 0.7f;
    private readonly float nearly = 0.05f;
    private readonly HashSet<Blocking> played = [];
    private readonly List<Before> before = [];
    private readonly Dictionary<Actor, FolkGesture> habits = [];
    private readonly Dictionary<Actor, (Queue<Vector3> Way, float Speed, float Facing, int Line)> walks = [];
    private readonly Dictionary<int, float> facings = [];
    private OpenTalk? talk;
    private int line = -1;
    private int darkUntil = -1;
    private int held;
    private bool isClosing;
    private Townsfolk? speaker;
    private Townsfolk? listener;

    private Player[] Heroes => [.. stage.Party.OrderBy(player => player.Id)];

    // The one after the last line stands for every reply.
    private int Line => Math.Min(talk?.Line ?? 0, talk?.Definition.Lines.Count ?? 0);

    /// <summary>Advances it by one tick.</summary>
    /// <returns>Whether it is over.</returns>
    public bool Step()
    {
        if (talk is null)
        {
            return Open();
        }

        if (isClosing || talk.IsOver)
        {
            return Close();
        }

        int since = stage.Tick - talk.Since;
        held = Heroes.Any(player => player.State.IsAlive && player.Input.Sanitize().Buttons.HasFlag(InputButtons.Guard)) ? held + 1 : 0;

        if (held >= skipTicks)
        {
            held = 0;
            talks.Skip(talk);
        }
        else if (!talk.IsAsking && since >= Length(talk))
        {
            talks.Advance(talk);
        }

        if (talk.IsOver)
        {
            return Close();
        }

        if (Line != line)
        {
            Turn(Line);
            since = 0;
        }

        foreach (Blocking blocking in drama.Blocking.Where(blocking => blocking.Line == line && since >= SimTime.Ticks(blocking.After) && !played.Contains(blocking)).ToArray())
        {
            Play(blocking, false);
        }

        Move();
        return false;
    }

    // The picture goes dark first, unless it is dark or has just cut.
    private bool Open()
    {
        if (stage.State.Shot == ShotId.None && !stage.IsCut && !stage.IsDark)
        {
            if (darkUntil < 0)
            {
                stage.Darken();
                darkUntil = stage.Tick;
            }

            stage.Freeze();
            return false;
        }

        if (stage.State.DarkFrom != 0)
        {
            stage.Lighten();
        }

        stage.Land();
        stage.Thaw();
        Set();
        talk = talks.Perform(drama.Talk, answer => done?.Invoke(answer));
        Turn(0);
        Move();
        return false;
    }

    private bool Close()
    {
        bool isCut = drama.IsLedOn || stage.State.Shot != ShotId.None;

        if (!isClosing && !isCut)
        {
            isClosing = true;
            stage.Darken();
        }

        if (!isCut && !stage.IsDark)
        {
            stage.Freeze();
            Move();
            return false;
        }

        Restore();
        stage.Thaw();

        if (isCut)
        {
            stage.Cut();
        }
        else
        {
            stage.Lighten();
        }

        return true;
    }

    // Everybody goes to where they are when it begins.
    private void Set()
    {
        Player[] heroes = Heroes;

        for (int index = 0; index < heroes.Length; index++)
        {
            stage.Rescue.Lift(heroes[index], 0.5f);
            Footmark mark = drama.MarkOf(index);
            stage.Rescue.Put(heroes[index], drama.Place(mark), drama.Facing(mark.Turn));
        }

        foreach (Entrance entrance in drama.Cast)
        {
            Folk? somebody = stage.Find(entrance.Who);
            before.Add(new Before(entrance.Who, somebody is not null, somebody?.State.Position ?? default, somebody?.Facing ?? 0, somebody?.Habit ?? default, somebody?.State.Holds ?? default));
            Vector3 place = drama.Place(entrance.Mark);
            float yaw = drama.Facing(entrance.Mark.Turn);
            somebody ??= stage.Cast(entrance.Who, place, yaw, entrance.Habit);
            somebody.Walk(0);
            somebody.State.Position = entrance.Habit.IsSeated ? place : stage.World.Ground.Settle(place + new Vector3(0, 0.5f, 0));
            somebody.State.Yaw = somebody.Facing = yaw;
            somebody.State.Holds = entrance.Holds;
            habits[entrance.Who] = somebody.Habit = entrance.Habit;
            somebody.SpeaksUntil = 0;
            somebody.Do(entrance.Habit, stage.Tick);
            StateCodec<FolkState>.Round(somebody.State);
        }
    }

    // Another line begins: whatever was still to happen in the last has happened, and everybody but the speaker is back to what they do anyway.
    private void Turn(int next)
    {
        foreach (Blocking late in drama.Blocking.Where(blocking => blocking.Line < next && !played.Contains(blocking)).ToArray())
        {
            Play(late, true);
        }

        // Whoever has not come to their mark when the picture cuts is there all the same.
        if (drama.Takes.Any(take => take.Line == next && take.After <= 0))
        {
            Arrive(next);
        }

        line = next;
        TalkLine? told = talk?.Definition.At(talk.Line);

        if (told?.Who is { } who && who != speaker)
        {
            (speaker, listener) = (who, speaker);
        }

        foreach ((Actor actor, FolkGesture habit) in habits)
        {
            if (stage.Find(actor.Who!.Value) is { } somebody)
            {
                bool isSpeaking = told?.Who == actor.Who;
                somebody.Habit = isSpeaking && !habit.IsSettled ? told!.Gesture : habit.IsSeated && isSpeaking ? FolkGesture.SitTalk : habit;
                somebody.State.Look = LookOf(told, isSpeaking);
            }
        }
    }

    // Listeners look at whoever speaks, who looks at the one who spoke before or at the first hero.
    private int LookOf(TalkLine? told, bool isSpeaking)
        => told?.Who is null ? 0 : isSpeaking ? (listener is { } other ? stage.Find(other)?.Id : null) ?? Heroes.FirstOrDefault()?.Id ?? 0 : stage.Find(told.Who.Value)?.Id ?? 0;

    private void Play(Blocking blocking, bool isLate)
    {
        played.Add(blocking);
        Actor who = blocking.Who;
        float? turn = blocking.Turn is { } degrees ? drama.Facing(degrees) : blocking.Toward is { } other && PlaceOf(who) is { } here && PlaceOf(other) is { } there ? Heading.Of(there - here) : null;

        if (blocking.Way.Count > 0)
        {
            walks[who] = (new Queue<Vector3>(blocking.Way.Select(drama.Place)), blocking.Speed, turn ?? drama.Facing(blocking.Way[^1].Turn), blocking.Line);

            if (who.Who is { } walker && stage.Find(walker) is { } moved)
            {
                moved.Gait = FolkGesture.Stand;
                moved.Walk(blocking.Speed, [.. walks[who].Way]);
            }
        }
        else if (turn is { } facing)
        {
            Face(who, facing);
        }

        if (blocking.Sound is { } sound && !isLate)
        {
            stage.Sound(sound, PlaceOf(who));
        }

        // What heroes do besides walking and turning is worked out where it is shown.
        if (who.Who is not { } name || stage.Find(name) is not { } somebody)
        {
            return;
        }

        somebody.State.Holds = blocking.Holds ?? somebody.State.Holds;

        if (blocking.Gesture is { } gesture)
        {
            habits[who] = blocking.Lasts ? gesture : habits.GetValueOrDefault(who);
            somebody.Habit = isLate ? habits[who] : gesture;
        }

        if (blocking.Look is { } look && !isLate)
        {
            somebody.State.Look = look.Who is { } seen ? stage.Find(seen)?.Id ?? 0 : Heroes.ElementAtOrDefault(look.Hero)?.Id ?? Heroes[0].Id;
        }
    }

    private void Move()
    {
        foreach ((Actor who, (Queue<Vector3> way, float speed, float facing, int _)) in walks.ToArray())
        {
            if (who.Who is { } name)
            {
                if (stage.Find(name) is not { HasArrived: false })
                {
                    walks.Remove(who);
                    Face(who, facing);
                }

                continue;
            }

            if (Heroes.ElementAtOrDefault(who.Hero) is not { } hero)
            {
                walks.Remove(who);
                continue;
            }

            float step = speed * SimTime.Delta;

            while (way.Count > 0 && Heading.FlatDistance(way.Peek(), hero.State.Position) < step + nearly)
            {
                way.Dequeue();
            }

            if (way.Count == 0)
            {
                walks.Remove(who);
                Face(who, facing);
                continue;
            }

            // The motor slows whoever only listens, which is made up for here.
            Vector3 ahead = Heading.Toward(hero.State.Position, way.Peek(), Vector3.Forward);
            hero.State.Velocity = new Vector3(ahead.X * speed / stopping, hero.State.Velocity.Y, ahead.Z * speed / stopping);
            hero.State.Yaw = Heading.Turn(hero.State.Yaw, Heading.Of(ahead), turnRate * 1.4f * SimTime.Delta);
            facings.Remove(who.Hero);
        }

        Player[] heroes = Heroes;

        foreach ((int index, float facing) in facings)
        {
            if (index < heroes.Length)
            {
                heroes[index].State.Yaw = Heading.Turn(heroes[index].State.Yaw, facing, turnRate * SimTime.Delta);
            }
        }
    }

    // Puts everybody at once where they were walking to since before a line.
    private void Arrive(int next)
    {
        foreach ((Actor who, (Queue<Vector3> way, float _, float facing, int since)) in walks.ToArray())
        {
            if (since >= next || way.Count == 0)
            {
                continue;
            }

            Vector3 end = way.Last();
            walks.Remove(who);

            if (who.Who is { } name && stage.Find(name) is { } somebody)
            {
                somebody.Walk(0);
                somebody.State.Position = stage.World.Ground.Settle(end + new Vector3(0, 0.5f, 0));
                somebody.State.Yaw = facing;
            }
            else if (who.IsHero && Heroes.ElementAtOrDefault(who.Hero) is { } hero)
            {
                stage.Rescue.Put(hero, end, facing);
            }

            Face(who, facing);
        }
    }

    // Everything there was still to be done is done, and those who only played a part are back where they were.
    private void Restore()
    {
        foreach (Blocking late in drama.Blocking.Where(blocking => blocking.Line < (talk?.Definition.Lines.Count ?? 0) && !played.Contains(blocking)).ToArray())
        {
            Play(late, true);
        }

        Arrive(int.MaxValue);

        foreach ((int index, float facing) in facings)
        {
            if (Heroes.ElementAtOrDefault(index) is { } hero)
            {
                hero.State.Yaw = facing;
            }
        }

        foreach (Before then in before)
        {
            bool isStaying = drama.Cast.Any(entrance => entrance.Who == then.Who && entrance.Stays);

            if (stage.Find(then.Who) is not { } somebody)
            {
                continue;
            }

            somebody.State.Look = 0;

            if (isStaying)
            {
                somebody.Habit = habits[then.Who];
                continue;
            }

            if (!then.WasThere)
            {
                stage.Dismiss(then.Who);
                continue;
            }

            somebody.Walk(0);
            somebody.State.Position = then.Place;
            somebody.State.Yaw = somebody.Facing = then.Facing;
            somebody.State.Holds = then.Holds;
            somebody.Habit = then.Habit;
            somebody.Do(then.Habit, stage.Tick);
            StateCodec<FolkState>.Round(somebody.State);
        }
    }

    private void Face(Actor who, float yaw)
    {
        if (who.Who is { } name)
        {
            stage.Find(name)?.Facing = yaw;
        }
        else
        {
            facings[who.Hero] = yaw;
        }
    }

    private Vector3? PlaceOf(Actor who)
        => who.Who is { } name ? stage.Find(name)?.State.Position : Heroes.ElementAtOrDefault(who.Hero)?.State.Position;

    // Long enough to be read without haste, and for everything that happens meanwhile.
    private int Length(OpenTalk told)
    {
        float reading = breath + ((told.Definition.At(told.Line)?.Text.Length ?? 0) / lettersPerSecond);
        float acting = drama.Blocking.Where(blocking => blocking.Line == line).Select(blocking => blocking.After + rest).DefaultIfEmpty(0).Max();
        float showing = drama.Takes.Where(take => take.Line == line).Select(take => take.After + (rest * 2)).DefaultIfEmpty(0).Max();
        return SimTime.Ticks(MathF.Max(reading, MathF.Max(acting, showing)));
    }

    // How somebody was before the drama began.
    private sealed record Before(Townsfolk Who, bool WasThere, Vector3 Place, float Facing, FolkGesture Habit, PropKind Holds);
}
