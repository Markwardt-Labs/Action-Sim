namespace Markwardt.LingeringSky;

/// <summary>What the small things a hero comes by are called, and what they are good for.</summary>
internal sealed class GearWords
{
    private readonly Dictionary<CharmId, (string Name, string Text)> charms = new()
    {
        [CharmId.BakersButton] = ("Baker's button", "Off Dot's old coat. You take more before you fall."),
        [CharmId.TwineKnot] = ("Knot of net twine", "It holds. So does your block, against more."),
        [CharmId.CorkFloat] = ("Cork float", "Keeps you up. Food does you more good."),
        [CharmId.BentNail] = ("Bent nail", "Somebody hit it hard, once. You hit harder."),
        [CharmId.HeronFeather] = ("Heron's feather", "Gray and light. You step aside faster and further."),
        [CharmId.GlassChip] = ("Chip of lamp glass", "Worn smooth. Blows glance off a little.")
    };

    private readonly Dictionary<SkillId, (string Name, string Text)> skills = new()
    {
        [SkillId.Roll] = ("Roll", "The top spun away from every hand. Step aside to roll, and nothing touches you."),
        [SkillId.Riposte] = ("Riposte", "The oar broke a wave and gave it back. Strike right after a block to answer the blow."),
        [SkillId.SpringUp] = ("Spring up", "The doll never stayed down. Strike while you are on the ground to come up swinging.")
    };

    private readonly Dictionary<Dress, (string Name, string Text)> clothes = new()
    {
        [Dress.Own] = ("Your own clothes", "What you always wear."),
        [Dress.Apron] = ("Dot's spare apron", "There is flour in the seams that will never come out."),
        [Dress.Oilskin] = ("Oilskin", "Maud's, from when Maud was your size. Smells of tar and weather."),
        [Dress.TravelingCoat] = ("Traveling coat", "Out of a trunk on the train. It fits. Nobody measured.")
    };

    private readonly Dictionary<Kit, string> finds = new()
    {
        [Kit.Knife] = "Reed knife",
        [Kit.Pole] = "Punt pole",
        [Kit.Mallet] = "Boat mallet",
        [Kit.Top] = "Spinning top",
        [Kit.OarBlade] = "Split oar blade",
        [Kit.Doll] = "Tumbling doll"
    };

    private readonly Dictionary<Kit, string> keepsakes = new()
    {
        [Kit.Top] = "Off the shelf in the hulk. It spins for longer than it ought to, and never wanders.",
        [Kit.OarBlade] = "Off the shelf in the hulk. Split down the middle, and too good to burn.",
        [Kit.Doll] = "Off the shelf in the hulk. Push it over. It gets up."
    };

    /// <summary>What there is to say about bread.</summary>
    public (string Name, string Text) Bread { get; } = ("Bread", "Dot's. It was warm when you got it.");

    /// <summary>What there is to say about jam.</summary>
    public (string Name, string Text) Jam { get; } = ("Jam", "Cherry. The jar goes back when it is empty.");

    /// <summary>Gets a word about something that is only kept.</summary>
    /// <param name="find">The keepsake.</param>
    /// <returns>The words, or nothing for what is none.</returns>
    public string Keepsake(Kit find)
        => keepsakes.GetValueOrDefault(find, "");

    /// <summary>Gets the name and the use of a charm.</summary>
    /// <param name="id">The charm.</param>
    /// <returns>Both.</returns>
    public (string Name, string Text) Charm(CharmId id)
        => charms.GetValueOrDefault(id, ("Nothing", ""));

    /// <summary>Gets the name of a skill and what it does.</summary>
    /// <param name="id">The skill.</param>
    /// <returns>Both.</returns>
    public (string Name, string Text) Skill(SkillId id)
        => skills.GetValueOrDefault(id, ("Nothing yet", ""));

    /// <summary>Gets the name of a set of clothes and a word about it.</summary>
    /// <param name="id">The clothes.</param>
    /// <returns>Both.</returns>
    public (string Name, string Text) Clothes(Dress id)
        => clothes.GetValueOrDefault(id, clothes[Dress.Own]);

    /// <summary>Gets what something is called that a hero has just come by.</summary>
    /// <param name="find">What, or nothing for food.</param>
    /// <returns>Its name.</returns>
    public string Find(Kit find)
    {
        if (finds.TryGetValue(find, out string? name))
        {
            return name;
        }

        CharmId charm = Enum.GetValues<CharmId>().FirstOrDefault(charm => charm != CharmId.None && find.Holds(charm));
        Dress dress = Enum.GetValues<Dress>().FirstOrDefault(dress => dress != Dress.Own && find.Holds(dress));
        return charm != CharmId.None ? Charm(charm).Name : dress != Dress.Own ? Clothes(dress).Name : "";
    }
}
