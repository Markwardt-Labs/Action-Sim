namespace Markwardt.LingeringSky;

/// <summary>What a tool and two charms make of a hero, in numbers a player can compare.</summary>
internal sealed record HeroMeasures
{
    /// <summary>The most health.</summary>
    public int Health { get; init; }

    /// <summary>The damage of the strongest blow.</summary>
    public int Blow { get; init; }

    /// <summary>How many blows fall in a second while the hero keeps striking.</summary>
    public float Pace { get; init; }

    /// <summary>How far the longest blow of the combo reaches, in meters, without what a charged one shakes around it.</summary>
    public float Reach { get; init; }

    /// <summary>How much a block takes before it breaks.</summary>
    public int Block { get; init; }

    /// <summary>How far a side step goes, in meters.</summary>
    public float Step { get; init; }

    /// <summary>How much of a loaf's worth food does, in hundredths.</summary>
    public int Food { get; init; }

    /// <summary>How much of a blow is felt, in hundredths.</summary>
    public int Harm { get; init; }

    /// <summary>The measures as lines of a table: what is measured, how it is written, how much of a bar it fills, and whether less of it is better.</summary>
    public IReadOnlyList<(string Name, string Value, float Share, bool IsLessBetter)> Lines =>
    [
        ("Health", Whole(Health), Health / 90f, false),
        ("Block", Whole(Block), Block / 170f, false),
        ("Strongest blow", Whole(Blow), Blow / 84f, false),
        ("Blows a second", Broken(Pace), Pace / 3.6f, false),
        ("Reach", $"{Broken(Reach)} m", Reach / 3.8f, false),
        ("Side step", $"{Broken(Step)} m", Step / 4.6f, false),
        ("Food heals", $"{Food}%", Food / 160f, false),
        ("Blows felt", $"{Harm}%", Harm / 100f, true)
    ];

    /// <summary>Takes the measures of a hero.</summary>
    /// <param name="content">The game content.</param>
    /// <param name="tool">The tool in hand.</param>
    /// <param name="first">One charm.</param>
    /// <param name="second">The other charm.</param>
    /// <returns>The measures.</returns>
    public static HeroMeasures Of(IGameContent content, WeaponId tool, CharmId first, CharmId second)
    {
        PlayerState hero = new() { Weapon = tool, Charms = (int)first | ((int)second << 8) };
        WeaponDefinition weapon = content.Weapons[tool];
        MoveId[] chain = weapon.Style is { GroundChain.Count: > 0 } style ? [.. style.GroundChain, style.GroundFinisher] : [];
        MoveDefinition[] moves = [.. chain.Append(weapon.ChargeFull).Where(move => move != MoveId.None).Select(move => content.Moves[move])];
        int beat = chain.Sum(move => content.Moves[move].Cancel);
        HitDefinition[] hits = [.. moves.SelectMany(move => move.Hits)];

        // A step goes at its full speed for a third of its time and then comes nearly to a stop.
        float step = weapon.StepSpeed * (hero.Wears(CharmId.HeronFeather) ? Tuning.FeatherPace : 1) * 0.626f * weapon.StepTicks * SimTime.Delta;
        return new HeroMeasures
        {
            Health = Tuning.StoryHealth + (hero.Wears(CharmId.BakersButton) ? Tuning.ButtonHealth : 0),
            Blow = (int)MathF.Round(hits.Select(hit => hit.Power).DefaultIfEmpty(0).Max() * (hero.Wears(CharmId.BentNail) ? Tuning.NailPower : 1)),
            Pace = beat > 0 ? chain.Length * SimTime.TicksPerSecond / (float)beat : 0,
            Reach = chain.SelectMany(move => content.Moves[move].Hits).Select(hit => hit.Reach + hit.Radius).DefaultIfEmpty(0).Max(),
            Block = weapon.GuardOf(hero),
            Step = step,
            Food = hero.Wears(CharmId.CorkFloat) ? Tuning.FloatShare : 100,
            Harm = (int)MathF.Round(100 * (hero.Wears(CharmId.GlassChip) ? Tuning.ChipHarm : 1))
        };
    }

    private string Whole(int number)
        => number > 0 ? number.ToString(CultureInfo.InvariantCulture) : "none";

    private string Broken(float number)
        => number.ToString("0.0", CultureInfo.InvariantCulture);
}
