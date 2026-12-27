namespace Markwardt.LingeringSky;

/// <summary>One of the people of the story: what they are called, what they look like and how they sound.</summary>
internal sealed record FolkDefinition
{
    /// <summary>Who it is.</summary>
    public required Townsfolk Who { get; init; }

    /// <summary>The name shown to players.</summary>
    public required string Name { get; init; }

    /// <summary>What they look like.</summary>
    public required Appearance Look { get; init; }

    /// <summary>How large they are, where one is as large as a hero of the same body.</summary>
    public float Scale { get; init; } = 1;

    /// <summary>How broad they are for their size.</summary>
    public float Breadth { get; init; } = 1;

    /// <summary>How far they stoop, in radians.</summary>
    public float Stoop { get; init; }

    /// <summary>The animation they walk with.</summary>
    public string Walk { get; init; } = "UAL1/Walk";

    /// <summary>The voice they speak with, one syllable of it.</summary>
    public required SoundKind Voice { get; init; }

    /// <summary>How high that voice is played, where one is as it was made.</summary>
    public float Pitch { get; init; } = 1;

    /// <summary>Whether they wear spectacles.</summary>
    public bool HasSpectacles { get; init; }

    /// <summary>Whether they wear a belt of tools and have a pencil stuck into their hair.</summary>
    public bool HasTools { get; init; }

    /// <summary>What their work leaves on the backs of their hands, or null for nothing.</summary>
    public Color? Smudge { get; init; }

    /// <summary>What they carry when nobody says what.</summary>
    public FolkThing Load { get; init; } = FolkThing.Basket;
}
