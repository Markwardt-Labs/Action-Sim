namespace Markwardt.LingeringSky;

/// <summary>The journeys of the player, kept between runs of the game.</summary>
internal interface IJourneyStore
{
    /// <summary>How many journeys there is room for.</summary>
    int Count { get; }

    /// <summary>The journey last played.</summary>
    int Last { get; set; }

    /// <summary>Gets a journey.</summary>
    /// <param name="slot">Which, counted from zero.</param>
    /// <returns>How far it has come, which is nowhere for one that was never begun.</returns>
    JourneyRecord Read(int slot);

    /// <summary>Writes a journey to disk.</summary>
    /// <param name="slot">Which, counted from zero.</param>
    /// <param name="journey">How far it has come.</param>
    void Write(int slot, JourneyRecord journey);
}

/// <inheritdoc cref="IJourneyStore" />
[ExcludeFromCodeCoverage]
internal sealed class JourneyStore : IJourneyStore
{
    /// <summary>Reads the journeys, or starts without any when there are none.</summary>
    public JourneyStore()
    {
        file.Load(path);
        last = Math.Clamp(file.GetValue(section, "last", 0).AsInt32(), 0, Count - 1);
    }

    private readonly ConfigFile file = new();
    private readonly string path = "user://journeys.cfg";
    private readonly string spare = "user://journeys.new";
    private readonly string section = "journeys";
    private int last;

    /// <inheritdoc />
    public int Count => 3;

    /// <inheritdoc />
    public int Last
    {
        get => last;
        set
        {
            last = value;
            file.SetValue(section, "last", value);
            Save();
        }
    }

    /// <inheritdoc />
    public JourneyRecord Read(int slot)
        => JourneyRecord.Parse(file.GetValue(section, $"journey{slot}", "").AsString());

    /// <inheritdoc />
    public void Write(int slot, JourneyRecord journey)
    {
        file.SetValue(section, $"journey{slot}", journey.Code);
        Save();
    }

    // Written beside the old one first and then put in its place, so that a game that is cut off never leaves half a file behind.
    private void Save()
    {
        if (file.Save(spare) == Error.Ok)
        {
            DirAccess.RenameAbsolute(Godot.ProjectSettings.GlobalizePath(spare), Godot.ProjectSettings.GlobalizePath(path));
        }
    }
}
