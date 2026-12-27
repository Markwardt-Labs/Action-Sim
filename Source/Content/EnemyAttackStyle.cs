namespace Markwardt.LingeringSky;

/// <summary>How an enemy's attack moves it.</summary>
internal enum EnemyAttackStyle
{
    /// <summary>Strikes where it stands, with a short step toward the target.</summary>
    Strike,

    /// <summary>Runs straight ahead for the whole of the attack.</summary>
    Charge,

    /// <summary>Jumps to where the target is and comes down on it.</summary>
    Leap,

    /// <summary>Shoots.</summary>
    Shot,

    /// <summary>Vanishes and appears elsewhere.</summary>
    Blink
}
