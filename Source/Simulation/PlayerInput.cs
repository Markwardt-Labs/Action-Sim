namespace Markwardt.LingeringSky;

/// <summary>What a player asks for during one tick, already on the grid the network uses so that host and client simulate the same values.</summary>
internal readonly record struct PlayerInput
{
    /// <summary>Largest movement value on the wire.</summary>
    public static readonly int MoveSteps = 127;

    /// <summary>Builds an input from world values.</summary>
    /// <param name="buttons">The held buttons.</param>
    /// <param name="wish">The wanted world direction of movement.</param>
    /// <param name="target">The enemy locked on to, or zero.</param>
    /// <param name="command">The command confirmed in this tick.</param>
    /// <returns>The input on the network grid.</returns>
    public static PlayerInput From(InputButtons buttons, Vector3 wish, int target = 0, CommandCode command = CommandCode.None)
    {
        Vector3 flat = Heading.Flat(wish);
        flat = flat.LengthSquared() > 1 ? flat.Normalized() : flat;
        return new PlayerInput
        {
            Buttons = buttons,
            MoveX = (int)MathF.Round(flat.X * MoveSteps),
            MoveZ = (int)MathF.Round(flat.Z * MoveSteps),
            Target = target,
            Command = command
        };
    }

    /// <summary>The held buttons.</summary>
    public InputButtons Buttons { get; init; }

    /// <summary>Movement along the world's X axis, from -127 to 127.</summary>
    public int MoveX { get; init; }

    /// <summary>Movement along the world's Z axis, from -127 to 127.</summary>
    public int MoveZ { get; init; }

    /// <summary>The enemy locked on to, or zero.</summary>
    public int Target { get; init; }

    /// <summary>The command confirmed in this tick.</summary>
    public CommandCode Command { get; init; }

    /// <summary>The wanted world direction of movement, no longer than one.</summary>
    public Vector3 Wish
    {
        get
        {
            Vector3 wish = new Vector3(MoveX, 0, MoveZ) / MoveSteps;
            return wish.LengthSquared() > 1 ? wish.Normalized() : wish;
        }
    }

    /// <summary>The same input held for another tick. A command counts on the tick it was chosen and is not chosen again.</summary>
    public PlayerInput Repeated => this with { Command = CommandCode.None };

    /// <summary>Forces every value into its legal range, for input off the network.</summary>
    /// <returns>A legal input.</returns>
    public PlayerInput Sanitize()
        => new()
        {
            Buttons = Buttons & InputButtons.All,
            MoveX = Math.Clamp(MoveX, -MoveSteps, MoveSteps),
            MoveZ = Math.Clamp(MoveZ, -MoveSteps, MoveSteps),
            Target = Math.Max(Target, 0),
            Command = Enum.IsDefined(Command) ? Command : CommandCode.None
        };
}
