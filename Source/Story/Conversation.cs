namespace Markwardt.LingeringSky;

/// <summary>Runs the talks: those between one player and somebody of the story, and those the whole party is in together.</summary>
/// <param name="world">The world.</param>
/// <param name="story">The story, which knows everybody.</param>
internal sealed class Conversation(World world, StoryDirector story)
{
    private readonly int leastTicks = 9;
    private readonly float turnRate = 7;
    private readonly List<OpenTalk> open = [];

    /// <summary>Whether the whole party is in a talk.</summary>
    public bool IsPartyTalking => open.Any(talk => talk.Player == 0);

    /// <summary>Begins a talk.</summary>
    /// <param name="id">Which one.</param>
    /// <param name="player">The player it is with, or null for the whole party.</param>
    /// <param name="partner">Whom the listeners look at while nobody in particular speaks, or zero.</param>
    /// <param name="done">What happens once it is over, given the answer or a negative number.</param>
    public void Begin(TalkId id, Player? player = null, int partner = 0, Action<int>? done = null)
        => Begin(id, player, partner, done, false);

    /// <summary>Begins a talk of the whole party that is played as a drama.</summary>
    /// <param name="id">Which one.</param>
    /// <param name="done">What happens once it is over, given the answer or a negative number.</param>
    /// <returns>The talk.</returns>
    public OpenTalk Perform(TalkId id, Action<int> done)
        => Begin(id, null, 0, done, true) ?? throw new InvalidOperationException($"Nothing is said in {id}.");

    /// <summary>Goes on to the next line of a talk without anybody having pressed a button.</summary>
    /// <param name="talk">The talk.</param>
    public void Advance(OpenTalk talk)
    {
        talk.Advance(world.Tick);
        Settle(talk);
    }

    /// <summary>Leaves out the rest of a talk, up to the question it may end with.</summary>
    /// <param name="talk">The talk.</param>
    public void Skip(OpenTalk talk)
    {
        talk.Skip(world.Tick);
        Settle(talk);
    }

    private OpenTalk? Begin(TalkId id, Player? player, int partner, Action<int>? done, bool isStaged)
    {
        if (world.Content.Talks.Find(id) is not { } definition)
        {
            done?.Invoke(-1);
            return null;
        }

        if (player is null)
        {
            // What the whole party is told breaks into whatever anybody is being told alone.
            Stop();
        }
        else if (IsTalking(player.Id))
        {
            return null;
        }

        OpenTalk talk = new(id, definition, player?.Id ?? 0, partner) { Done = done, IsStaged = isStaged };
        talk.Begin(world.Tick);
        open.Add(talk);
        Tell(talk);
        return talk;
    }

    /// <summary>Answers the talk a player is in.</summary>
    /// <param name="player">The player.</param>
    /// <param name="choice">Which answer.</param>
    public void Answer(int player, int choice)
        => open.FirstOrDefault(talk => talk.Player == player || talk.Player == 0)?.Answer(choice, world.Tick);

    /// <summary>Breaks off what somebody is being told alone.</summary>
    /// <param name="player">The hero.</param>
    public void Stop(int player)
    {
        foreach (OpenTalk talk in open.Where(talk => talk.Player == player).ToArray())
        {
            Release(talk);
            open.Remove(talk);
        }
    }

    /// <summary>Tells whether a player is in a talk.</summary>
    /// <param name="player">The player.</param>
    /// <returns>Whether they are.</returns>
    public bool IsTalking(int player)
        => open.Any(talk => talk.Player == player || talk.Player == 0);

    /// <summary>Breaks off every talk without anything coming of it.</summary>
    public void Stop()
    {
        foreach (OpenTalk talk in open)
        {
            Release(talk);
        }

        open.Clear();
    }

    /// <summary>Advances the talks by one tick.</summary>
    public void Step()
    {
        foreach (OpenTalk talk in open.ToArray())
        {
            Player[] listeners = [.. Listeners(talk)];

            if (listeners.Length == 0)
            {
                if (talk.Player != 0)
                {
                    open.Remove(talk);
                }

                continue;
            }

            if (world.Tick - talk.Since >= leastTicks && listeners.Any(player => (player.Pressed & (InputButtons.Attack | InputButtons.Jump | InputButtons.Reaction)) != 0))
            {
                talk.Advance(world.Tick);
            }

            Settle(talk);
        }
    }

    // Ends a talk in which everything has been said, or tells everybody where it is.
    private void Settle(OpenTalk talk)
    {
        if (talk.IsOver)
        {
            if (open.Remove(talk))
            {
                Release(talk);
                talk.Done?.Invoke(talk.Choice);
            }
        }
        else
        {
            Tell(talk);
        }
    }

    private IEnumerable<Player> Listeners(OpenTalk talk)
        => world.Players.Where(player => (talk.Player == 0 || talk.Player == player.Id) && player.State.IsAlive);

    private void Tell(OpenTalk talk)
    {
        TalkLine? line = talk.Definition.At(talk.Line);
        Folk? speaker = line?.Who is { } who ? story.Find(who) : null;
        int partner = speaker?.Id ?? talk.Partner;
        Player? nearest = null;

        foreach (Player player in Listeners(talk))
        {
            PlayerState state = player.State;

            if (state.Action != PlayerAction.Talk || state.Param != (int)talk.Id)
            {
                state.Action = PlayerAction.Talk;
                state.Param = (int)talk.Id;
                state.ActionEnd = world.Tick;
                state.ComboStep = 0;
                state.Focus = 0;
            }

            // The pictures of everybody's own game are timed by when the line began.
            state.ActionStart = talk.Since;
            state.TalkLine = talk.Line;
            state.Target = partner;
            state.SafeUntil = Math.Max(state.SafeUntil, world.Tick + 30);

            // While the camera shows something else, everybody goes on looking where they were told to.
            if (!talk.IsStaged && story.State.Shot == ShotId.None && story.PlaceOf(partner) is { } place && Heading.FlatDistance(place, state.Position) > 0.4f)
            {
                state.Yaw = Heading.Turn(state.Yaw, Heading.Of(place - state.Position), turnRate * SimTime.Delta);
            }

            if (speaker is not null && (nearest is null || Heading.FlatDistance(state.Position, speaker.State.Position) < Heading.FlatDistance(nearest.State.Position, speaker.State.Position)))
            {
                nearest = player;
            }

            StateCodec<PlayerState>.Round(state);
        }

        if (speaker is null || line is null || talk.IsStaged)
        {
            return;
        }

        speaker.SpeaksUntil = world.Tick + 2;

        if (!speaker.IsSettled && !speaker.IsWalking)
        {
            speaker.Do(line.Gesture, world.Tick);

            if (nearest is not null)
            {
                speaker.State.Yaw = Heading.Turn(speaker.State.Yaw, Heading.Of(nearest.State.Position - speaker.State.Position), turnRate * SimTime.Delta);
            }
        }
    }

    // The press that ends a talk is spent on it, and is no blow or jump as well.
    private void Release(OpenTalk talk)
    {
        foreach (Player player in Listeners(talk))
        {
            if (player.State.Action == PlayerAction.Talk)
            {
                player.State.Action = PlayerAction.Idle;
                player.State.Param = 0;
                player.State.TalkLine = 0;
                player.State.Target = 0;
                player.State.Held |= player.Input.Buttons;
            }
        }
    }
}
