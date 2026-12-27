namespace Markwardt.LingeringSky;

/// <summary>Remembers what the hero has come by that the player has not looked at yet.</summary>
internal sealed class HeroNews
{
    private Kit? known;
    private Kit unseen;

    /// <summary>Whether there is anything at all.</summary>
    public bool IsAny => unseen != Kit.None;

    /// <summary>Takes note of what the hero owns. Whatever they had to begin with is not new.</summary>
    /// <param name="kit">What they own.</param>
    public void Follow(Kit kit)
    {
        // A hero who is only just entering owns nothing yet.
        if (known is { } before && before != Kit.None)
        {
            unseen |= kit & ~before;
        }

        unseen &= kit;
        known = kit;
    }

    /// <summary>Tells whether something is new.</summary>
    /// <param name="bit">What stands for it in a kit.</param>
    /// <returns>Whether it is.</returns>
    public bool Has(Kit bit)
        => (unseen & bit) != Kit.None;

    /// <summary>Notes that the player has looked at something.</summary>
    /// <param name="bit">What stands for it in a kit.</param>
    public void See(Kit bit)
        => unseen &= ~bit;
}
