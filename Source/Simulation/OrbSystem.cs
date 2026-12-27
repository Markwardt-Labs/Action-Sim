namespace Markwardt.LingeringSky;

/// <summary>Hands the orbs that enemies leave behind to the players who come near.</summary>
internal sealed class OrbSystem(World world)
{
    /// <summary>How long an orb takes to come to rest after it bursts out.</summary>
    public static readonly int SettleTicks = 36;

    /// <summary>How long an orb takes to fly to the player who collects it.</summary>
    public static readonly int FlightTicks = 14;

    private readonly int lifetime = SimTime.Ticks(25);
    private readonly float reach = 4.5f;
    private readonly int chargeTicksPerOrb = 45;

    /// <summary>Advances every orb by one tick.</summary>
    public void Step()
    {
        bool gathers = world.Match.Phase is MatchPhase.Cleared or MatchPhase.Results;

        for (int index = world.Orbs.Count - 1; index >= 0; index--)
        {
            Orb orb = world.Orbs[index];
            OrbState state = orb.State;
            int age = world.Tick - state.StartTick;

            if (state.Collector != 0)
            {
                if (world.Tick >= state.CollectTick + FlightTicks)
                {
                    Give(orb);
                    world.Remove(orb);
                }

                continue;
            }

            if (age >= lifetime)
            {
                world.Remove(orb);
            }
            else if (age >= SettleTicks && Nearest(state.Position, gathers ? float.MaxValue : reach) is { } player)
            {
                state.Collector = player.Id;
                state.CollectTick = world.Tick;
            }
        }
    }

    private Player? Nearest(Vector3 position, float within)
    {
        Player? best = null;
        float bestDistance = within;

        foreach (Player player in world.Players)
        {
            float distance = Heading.FlatDistance(position, player.State.Position);

            if (player.State.IsAlive && distance <= bestDistance)
            {
                bestDistance = distance;
                best = player;
            }
        }

        return best;
    }

    private void Give(Orb orb)
    {
        if (world.FindPlayer(orb.State.Collector) is not { State.IsAlive: true } player)
        {
            return;
        }

        PlayerState state = player.State;

        switch (orb.State.Kind)
        {
            case OrbKind.Health:
                state.Health = Math.Min(state.MaxHealth, state.Health + Tuning.HealthPerOrb);
                break;

            case OrbKind.Magic when state.IsCharging:
                state.MagicChargeEnd = Math.Max(world.Tick + 1, state.MagicChargeEnd - chargeTicksPerOrb);
                break;

            case OrbKind.Magic:
                state.Magic = Math.Min(Tuning.MaxMagic, state.Magic + Tuning.MagicPerOrb);
                break;

            case OrbKind.Surge when state.Form != FormId.Base:
                state.FormEnd += Tuning.FormTicksPerOrb;
                break;

            case OrbKind.Surge:
                state.Surge = Math.Min(Tuning.MaxSurge, state.Surge + Tuning.SurgePerOrb);
                break;
        }
    }
}
