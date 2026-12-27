namespace Markwardt.LingeringSky;

/// <summary>What the command line asks for, after the <c>--</c> that separates the game's options from the engine's.</summary>
internal sealed class LaunchOptions
{
    /// <summary>Reads options of the form <c>--name</c> or <c>--name=value</c>.</summary>
    /// <param name="arguments">The arguments.</param>
    public LaunchOptions(IEnumerable<string> arguments)
        => values = arguments
            .Where(argument => argument.StartsWith("--", StringComparison.Ordinal))
            .Select(argument => argument[2..].Split('=', 2))
            .GroupBy(parts => parts[0])
            .ToDictionary(group => group.Key, group => group.Last().Length > 1 ? group.Last()[1] : "");

    private readonly Dictionary<string, string> values;

    /// <summary>Whether to only host, without a player or a picture.</summary>
    public bool IsServer => values.ContainsKey("server");

    /// <summary>Whether to host a match and play in it at once, skipping the menu.</summary>
    public bool IsHost => values.ContainsKey("host");

    /// <summary>The kind of battle a match is set up for at first, or null for the usual one.</summary>
    public BattleKind? Battle => Enum.TryParse(values.GetValueOrDefault("battle"), true, out BattleKind battle) && Enum.IsDefined(battle) ? battle : null;

    /// <summary>The journey to go on with at once, counted from one, or null.</summary>
    public int? Story => values.ContainsKey("story") ? Number("story") ?? 1 : null;

    /// <summary>The part of the story a scripted scenario begins at, or null for the first.</summary>
    public StoryBeat? Beat => Enum.TryParse(values.GetValueOrDefault("beat"), true, out StoryBeat beat) && Enum.IsDefined(beat) ? beat : null;

    /// <summary>The tool a scripted hero of the story takes, or null for the first.</summary>
    public WeaponId? Tool => Enum.TryParse(values.GetValueOrDefault("tool"), true, out WeaponId tool) && Enum.IsDefined(tool) ? tool : null;

    /// <summary>The address of the match to join at once, or null.</summary>
    public string? Join => values.GetValueOrDefault("join");

    /// <summary>The port to host on, or null.</summary>
    public int? Port => Number("port");

    /// <summary>The seed of the match, or null for a random one.</summary>
    public int? Seed => Number("seed");

    /// <summary>The level the picture is drawn at, whatever the settings say, or null for what they say.</summary>
    public Detail? Quality => Enum.TryParse(values.GetValueOrDefault("quality"), true, out Detail detail) && Enum.IsDefined(detail) ? detail : null;

    /// <summary>The player's name, or null.</summary>
    public string? Name => values.GetValueOrDefault("name");

    /// <summary>What the player's hero looks like, given as the text settings keep it as, or null.</summary>
    public Appearance? Look => values.TryGetValue("look", out string? code) ? Appearance.Parse(code) : null;

    /// <summary>The scripted scenario to run, or null.</summary>
    public string? Auto => values.GetValueOrDefault("auto");

    /// <summary>How many bots a scripted scenario adds to its match, or null for none.</summary>
    public int? Bots => Number("bots");

    /// <summary>For the scripted match: how many teams there are, or how many fighters stand on each side in a tournament. Null for what a battle begins with.</summary>
    public int? Sides => Number("sides");

    /// <summary>How many seconds a scripted scenario plays, or null for its usual length.</summary>
    public int? Seconds => Number("seconds");

    /// <summary>The kind of monster a scripted scenario is about, or null for all of them.</summary>
    public EnemyKind? Foe => Enum.TryParse(values.GetValueOrDefault("foe"), true, out EnemyKind kind) && Enum.IsDefined(kind) ? kind : null;

    /// <summary>A part of the names of the pictures a scripted scenario is to take, for only a few of them, or null for all.</summary>
    public string? Only => values.GetValueOrDefault("only");

    /// <summary>The folder scripted scenarios write pictures to.</summary>
    public string Out => values.GetValueOrDefault("out") ?? "user://shots";

    private int? Number(string name)
        => int.TryParse(values.GetValueOrDefault(name), out int number) ? number : null;
}
