namespace Markwardt.LingeringSky;

/// <summary>Everything the rules are made of: moves, spells, forms, enemies, battles and places.</summary>
internal interface IGameContent
{
    /// <summary>The moves of players.</summary>
    MoveBook Moves { get; }

    /// <summary>The spells.</summary>
    SpellBook Spells { get; }

    /// <summary>The forms.</summary>
    FormBook Forms { get; }

    /// <summary>The projectiles.</summary>
    ProjectileBook Projectiles { get; }

    /// <summary>The zones.</summary>
    ZoneBook Zones { get; }

    /// <summary>The kinds of enemy.</summary>
    EnemyBook Enemies { get; }

    /// <summary>The reaction commands.</summary>
    ReactionBook Reactions { get; }

    /// <summary>The rounds of monsters.</summary>
    RoundBook Rounds { get; }

    /// <summary>The kinds of battle.</summary>
    BattleBook Battles { get; }

    /// <summary>The arenas battles are fought in.</summary>
    ArenaBook Arenas { get; }

    /// <summary>The weapons.</summary>
    WeaponBook Weapons { get; }

    /// <summary>The places of the story and the arenas, with the ground of each.</summary>
    PlaceBook Places { get; }

    /// <summary>What is said in the story.</summary>
    TalkBook Talks { get; }

    /// <summary>The kinds of props.</summary>
    PropBook Props { get; }

    /// <summary>The courses the camera takes by itself.</summary>
    ShotBook Shots { get; }

    /// <summary>How the talks of the whole party are played.</summary>
    DramaBook Dramas { get; }
}

/// <summary>The content of the game as it ships.</summary>
internal sealed class GameContent : IGameContent
{
    /// <summary>Puts the content together.</summary>
    public GameContent()
        => Dramas = new DramaBook(Places);

    /// <inheritdoc />
    public MoveBook Moves { get; } = new();

    /// <inheritdoc />
    public SpellBook Spells { get; } = new();

    /// <inheritdoc />
    public FormBook Forms { get; } = new();

    /// <inheritdoc />
    public ProjectileBook Projectiles { get; } = new();

    /// <inheritdoc />
    public ZoneBook Zones { get; } = new();

    /// <inheritdoc />
    public EnemyBook Enemies { get; } = new();

    /// <inheritdoc />
    public ReactionBook Reactions { get; } = new();

    /// <inheritdoc />
    public RoundBook Rounds { get; } = new();

    /// <inheritdoc />
    public BattleBook Battles { get; } = new();

    /// <inheritdoc />
    public ArenaBook Arenas { get; } = new();

    /// <inheritdoc />
    public WeaponBook Weapons { get; } = new();

    /// <inheritdoc />
    public PlaceBook Places { get; } = new();

    /// <inheritdoc />
    public TalkBook Talks { get; } = new();

    /// <inheritdoc />
    public PropBook Props { get; } = new();

    /// <inheritdoc />
    public ShotBook Shots { get; } = new();

    /// <inheritdoc />
    public DramaBook Dramas { get; }
}
