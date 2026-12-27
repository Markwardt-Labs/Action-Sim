namespace Markwardt.LingeringSky;

/// <summary>Somebody with a part in a drama: one of the people of the story, or one of the heroes by their place in the party.</summary>
/// <param name="Who">Who of the people of the story it is, or null for a hero.</param>
/// <param name="Hero">Which hero, counted from zero.</param>
internal readonly record struct Actor(Townsfolk? Who, int Hero)
{
    /// <summary>The hero who has been in the party longest.</summary>
    public static Actor First { get; } = new(null, 0);

    /// <summary>The second hero, when there is one.</summary>
    public static Actor Second { get; } = new(null, 1);

    /// <summary>The third hero, when there is one.</summary>
    public static Actor Third { get; } = new(null, 2);

    /// <summary>Whether it is one of the heroes.</summary>
    public bool IsHero => Who is null;

    /// <summary>Gives a part to one of the people of the story.</summary>
    /// <param name="who">Who.</param>
    public static implicit operator Actor(Townsfolk who)
        => new(who, 0);
}
