namespace Markwardt.ActionSim;

/// <summary>
/// Plays a hero by itself for scripted scenarios: it runs at whoever is nearest, strikes, guards now and then, and uses spells and
/// forms when it can afford them.
/// </summary>
/// <param name="seed">What makes one bot play differently from another.</param>
internal sealed class BotInput(int seed) : IInputSource
{
    private readonly Random random = new(seed);
    private int tick;
    private int guardUntil;
    private int jumpUntil;

    /// <summary>What the bot sees of its match, once there is one.</summary>
    public IBattleSight? World { get; set; }

    /// <summary>Whether the bot goes for other players as well as for monsters.</summary>
    public bool FightsPlayers { get; set; } = true;

    /// <summary>Whether the bot has nothing but its weapon and its guard: no spells and no forms.</summary>
    public bool IsPlain { get; set; }

    /// <summary>A command the bot gives at the next chance, for scenarios that want to show one.</summary>
    public CommandCode Wanted { get; set; }

    /// <summary>Whether the bot stands still and does nothing but what is wanted of it.</summary>
    public bool IsIdle { get; set; }

    /// <inheritdoc />
    public PlayerInput Sample()
    {
        tick++;

        CommandCode command = Wanted;
        Wanted = CommandCode.None;

        // The host tells whoever looks on most about the one they follow.
        if (World is WorldView { Self.IsWatching: true } view)
        {
            return PlayerInput.From(InputButtons.None, Vector3.Zero, view.Watched);
        }

        if (World?.Self is not { IsAlive: true } self || IsIdle)
        {
            return PlayerInput.From(InputButtons.None, Vector3.Zero, 0, command);
        }

        Vector3 place = World.SelfPosition;
        TargetInfo? goal = null;
        float nearest = float.MaxValue;

        foreach (TargetInfo target in World.Targets)
        {
            float far = Heading.FlatDistance(place, target.Center) + (target.IsPlayer ? 4 : 0);

            if ((FightsPlayers || !target.IsPlayer) && far < nearest)
            {
                nearest = far;
                goal = target;
            }
        }

        if (goal is not { } found)
        {
            Vector3 home = Heading.Flat(-place);
            return PlayerInput.From(InputButtons.None, home.Length() > 4 ? home.Normalized() : Vector3.Zero, 0, command);
        }

        Vector3 toward = Heading.Toward(place, found.Center, Vector3.Back);
        float gap = Heading.FlatDistance(place, found.Center);
        InputButtons buttons = InputButtons.None;

        if (self.Reaction != ReactionKind.None)
        {
            buttons |= InputButtons.Reaction;
        }

        if (tick < guardUntil)
        {
            return PlayerInput.From(buttons | InputButtons.Guard, Vector3.Zero, found.Id, command);
        }

        if (gap < 7 && tick % 3 == 0)
        {
            buttons |= InputButtons.Attack;
        }

        if (found.Center.Y > place.Y + 2.2f && tick > jumpUntil + 40)
        {
            jumpUntil = tick + 12;
        }

        if (tick < jumpUntil)
        {
            buttons |= InputButtons.Jump;
        }

        if (random.Next(260) == 0)
        {
            guardUntil = tick + 14;
        }

        if (!IsPlain && command == CommandCode.None && random.Next(240) == 0)
        {
            command = self.Health < 50 ? CommandCode.Mend : self.Surge >= 300 && self.Form == FormId.Base ? (random.Next(2) == 0 ? CommandCode.Ember : CommandCode.Tide) : (CommandCode)random.Next(1, 4);
        }

        return PlayerInput.From(buttons, gap > 1.6f ? toward : Vector3.Zero, found.Id, command);
    }
}
