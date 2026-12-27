namespace Markwardt.LingeringSky;

/// <summary>What there is to know about a guard, as the parameter of <see cref="PlayerAction.Guard"/>.</summary>
internal enum GuardStance
{
    /// <summary>It was raised in good time, so that a blow in its first moments is thrown back.</summary>
    Ready,

    /// <summary>It was raised on the heels of another one, or went up by itself, and only takes blows.</summary>
    Hasty,

    /// <summary>It is being lowered and stops nothing.</summary>
    Lowered
}
