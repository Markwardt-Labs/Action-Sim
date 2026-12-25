namespace Markwardt.ActionSim;

/// <summary>Offers each player the reaction command that fits the moment, if any does.</summary>
internal sealed class ReactionScout(World world)
{
    private readonly float highest = 3.5f;

    /// <summary>Decides what every player is offered on this tick.</summary>
    public void Step()
    {
        foreach (Player player in world.Players)
        {
            (ReactionKind kind, int target) = Offer(player);
            player.State.Reaction = kind;
            player.State.ReactionTarget = target;
        }
    }

    private (ReactionKind Kind, int Target) Offer(Player player)
    {
        PlayerState state = player.State;

        if (state.IsReeling || state.Action == PlayerAction.Transform || (state.Action == PlayerAction.Move && IsReaction((MoveId)state.Param)))
        {
            return (ReactionKind.None, 0);
        }

        ReactionKind best = ReactionKind.None;
        int bestTarget = 0;

        foreach (Enemy enemy in world.Enemies)
        {
            if (enemy.Attack is not { Reaction: not ReactionKind.None } attack || world.Tick < enemy.SafeUntil)
            {
                continue;
            }

            int time = world.Tick - enemy.AttackStart;
            float gap = Heading.FlatDistance(state.Position, enemy.State.Position) - enemy.Definition.Radius;

            if (time >= attack.ReactionStart
                && time < attack.ReactionEnd
                && gap <= world.Content.Reactions[attack.Reaction].Range
                && MathF.Abs(enemy.State.Position.Y - state.Position.Y) <= highest
                && Rank(attack.Reaction) > Rank(best))
            {
                best = attack.Reaction;
                bestTarget = enemy.Id;
            }
        }

        if (best != ReactionKind.None)
        {
            return (best, bestTarget);
        }

        float reboundRange = world.Content.Reactions[ReactionKind.Rebound].Range;

        foreach (Projectile projectile in world.Projectiles)
        {
            Vector3 path = state.Center - projectile.State.Position;

            if (projectile.State.Owner != player.Id && !projectile.IsSpent && projectile.Definition.IsReflectable && path.Length() <= reboundRange && path.Dot(projectile.State.Velocity) > 0)
            {
                return (ReactionKind.Rebound, 0);
            }
        }

        return (ReactionKind.None, 0);
    }

    private bool IsReaction(MoveId move)
        => world.Content.Reactions.All.Any(reaction => reaction.Kind != ReactionKind.None && reaction.Move == move);

    private int Rank(ReactionKind kind)
        => kind switch
        {
            ReactionKind.Clash => 4,
            ReactionKind.Vault => 3,
            ReactionKind.Topple => 2,
            ReactionKind.None => 0,
            _ => 1
        };
}
