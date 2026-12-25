namespace Markwardt.ActionSim;

/// <summary>Carries out what the actions of the players cause in the world: spells take effect and shots fly.</summary>
internal sealed class ActionWatcher(World world)
{
    private readonly float chestHeight = 1.05f;
    private readonly float pullReach = 9;

    /// <summary>Looks at what every player does on this tick.</summary>
    public void Step()
    {
        foreach (Player player in world.Players)
        {
            PlayerState state = player.State;
            int time = world.Tick - state.ActionStart;

            switch (state.Action)
            {
                case PlayerAction.Move when world.Content.Moves.Find((MoveId)state.Param) is { } move:
                    Perform(player, move, time);
                    break;

                case PlayerAction.Cast when world.Content.Spells.Find((SpellId)state.Param) is { } spell && time == spell.Release:
                    Release(player, spell);
                    break;

                case PlayerAction.Item when time == Tuning.ItemTick:
                    world.Emit(GameEventKind.Used, player.Id, value: state.Param, position: state.Center);
                    break;

                case PlayerAction.Transform when time == Tuning.TransformTick:
                    world.SpawnZone(ZoneKind.SurgeBurst, Heading.Flat(state.Position), player.Id, false);
                    world.Emit(GameEventKind.Transformed, player.Id, value: state.Param, position: state.Center);
                    break;
            }
        }
    }

    private void Perform(Player player, MoveDefinition move, int time)
    {
        PlayerState state = player.State;
        ReactionKind reaction = world.Content.Reactions.All.FirstOrDefault(candidate => candidate.Move == move.Id)?.Kind ?? ReactionKind.None;

        if (time == 0 && reaction != ReactionKind.None)
        {
            world.Emit(GameEventKind.Reacted, player.Id, state.Target, (int)reaction, position: state.Center);
        }

        foreach (ShotDefinition shot in move.Shots)
        {
            if (time != shot.Tick)
            {
                continue;
            }

            Vector3 muzzle = state.Position + new Vector3(0, chestHeight, 0) + (Heading.Forward(state.Yaw) * 0.7f);
            Vector3 aim = world.CenterOf(state.Target) is { } target ? target - muzzle : Heading.Forward(state.Yaw);
            world.SpawnProjectiles(shot, muzzle, aim, player.Id, false, state.Target, world.Content.Forms[state.Form].PowerScale);
        }
    }

    private void Release(Player player, SpellDefinition spell)
    {
        PlayerState state = player.State;
        float strength = world.Content.Forms[state.Form].MagicScale;
        Vector3? target = world.CenterOf(state.Target);
        Vector3 forward = Heading.Forward(state.Yaw);
        world.Emit(GameEventKind.Cast, player.Id, state.Target, (int)spell.Id, position: state.Center);

        if (spell.Projectile is { } projectile)
        {
            Vector3 muzzle = state.Position + new Vector3(0, chestHeight, 0) + (forward * 0.7f);
            Vector3 aim = target is { } middle ? middle - muzzle : forward;
            world.SpawnProjectiles(new ShotDefinition(0, projectile), muzzle, aim, player.Id, false, state.Target, strength);
        }

        if (spell.Zone is not { } kind)
        {
            return;
        }

        ZoneDefinition definition = world.Content.Zones[kind];
        Vector3 place = definition.FollowsOwner ? state.Position
            : spell.AtTarget && target is { } struck ? Heading.Flat(struck)
            : target is { } near && Heading.FlatDistance(state.Position, near) <= pullReach ? Heading.Flat(state.Position.Lerp(near, 0.6f))
            : Heading.Flat(state.Position + (forward * spell.Ahead));
        world.SpawnZone(kind, place, player.Id, false, strength);

        if (definition.Heal > 0)
        {
            int amount = (int)MathF.Round(Tuning.MaxHealth * definition.Heal * strength);
            state.Health = Math.Min(Tuning.MaxHealth, state.Health + amount);
            world.Emit(GameEventKind.Healed, player.Id, player.Id, amount, position: state.Center);
        }
    }
}
