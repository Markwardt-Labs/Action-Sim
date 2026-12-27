namespace Markwardt.LingeringSky;

/// <summary>Finds what each player could turn to, and turns them to it when they ask.</summary>
/// <param name="world">The world.</param>
/// <param name="story">The story, which knows everybody and everything.</param>
internal sealed class FocusFinder(World world, StoryDirector story)
{
    private readonly float folkReach = 2.3f;
    private readonly float passing = 100;
    private readonly float highest = 1.8f;
    private readonly float highestLanding = 2.4f;
    private readonly float[] landingReaches = [1.6f, 2.1f, 2.6f, 3.1f];
    private readonly int landingDirections = 16;

    /// <summary>Advances by one tick.</summary>
    public void Step()
    {
        foreach (Player player in world.Players)
        {
            PlayerState state = player.State;
            state.Focus = 0;

            if (state.Action != PlayerAction.Idle || !state.Grounded || player.WetSince != 0)
            {
                continue;
            }

            bool isAsking = player.Pressed.HasFlag(InputButtons.Reaction);

            if (state.Riding != 0)
            {
                Ride(player, isAsking);
                continue;
            }

            (int id, Action<Player>? use) = Nearest(player);
            state.Focus = id;

            if (isAsking && use is not null)
            {
                state.Held |= player.Input.Buttons;
                use(player);
            }
        }
    }

    /// <summary>Finds dry ground beside a punt that somebody in it could step or climb onto.</summary>
    /// <param name="state">The hero in the punt.</param>
    /// <returns>The place, or null when there is none.</returns>
    public Vector3? Landing(PlayerState state)
    {
        Ground ground = world.Ground;

        foreach (float reach in landingReaches)
        {
            Vector3? best = null;
            float bestTurn = float.MaxValue;

            for (int index = 0; index < landingDirections; index++)
            {
                float yaw = state.Yaw + (index * MathF.Tau / landingDirections);
                Vector3 aside = state.Position + (Heading.Forward(yaw) * reach);
                float floor = ground.Floor(aside with { Y = highestLanding });
                Vector3 place = aside with { Y = floor };

                if (floor > 0.15f && !ground.Holds(place + new Vector3(0, 0.6f, 0), Tuning.PlayerRadius * 0.7f) && !ground.Holds(place + new Vector3(0, 1.4f, 0), Tuning.PlayerRadius * 0.7f) && MathF.Abs(Heading.Wrap(yaw - state.Yaw)) < bestTurn)
                {
                    best = place;
                    bestTurn = MathF.Abs(Heading.Wrap(yaw - state.Yaw));
                }
            }

            if (best is not null)
            {
                return best;
            }
        }

        return null;
    }

    private void Ride(Player player, bool isAsking)
    {
        PlayerState state = player.State;

        if (Landing(state) is not { } landing)
        {
            return;
        }

        state.Focus = state.Riding;

        if (isAsking)
        {
            state.Held |= player.Input.Buttons;
            state.Riding = 0;
            state.Position = landing;
            state.Velocity = Vector3.Zero;
            state.Focus = 0;
            StateCodec<PlayerState>.Round(state);
        }
    }

    private (int Id, Action<Player>? Use) Nearest(Player player)
    {
        PlayerState state = player.State;
        (int Id, Action<Player>? Use) best = default;
        float bestScore = float.MaxValue;

        foreach (Folk folk in story.Folk)
        {
            if (folk.Use is null || folk.State.Verb == Verb.None || !(folk.Can?.Invoke(player) ?? true) || Score(state, folk.State.Position, folkReach) is not { } score)
            {
                continue;
            }

            // Somebody who only comes by never stands between a hero and what the story is about.
            score += folk.IsPasserby ? passing : 0;

            if (score < bestScore)
            {
                bestScore = score;
                best = (folk.Id, folk.Use);
            }
        }

        foreach (Prop prop in story.Props)
        {
            if (prop.Use is not null && prop.State.Shown && prop.State.Verb != Verb.None && (prop.Can?.Invoke(player) ?? true) && Score(state, prop.State.Position, world.Content.Props[prop.State.Kind].Reach) is { } score && score < bestScore)
            {
                bestScore = score;
                best = (prop.Id, prop.Use);
            }
        }

        return best;
    }

    private float? Score(PlayerState state, Vector3 place, float reach)
    {
        float distance = Heading.FlatDistance(state.Position, place);

        if (distance > reach || MathF.Abs(place.Y - state.Position.Y) > highest)
        {
            return null;
        }

        float along = distance > 0.2f ? Heading.Flat(place - state.Position).Normalized().Dot(Heading.Forward(state.Yaw)) : 1;
        return along < -0.35f && distance > 0.9f ? null : distance * (1.5f - (along * 0.5f));
    }
}
