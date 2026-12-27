namespace Markwardt.LingeringSky;

/// <summary>What a hero owns and has learned. It is kept with the player, so what a host is sent of it is not to be trusted.</summary>
internal sealed record HeroRecord
{
    private static readonly int length = 14;
    private static readonly int mostBread = 9;
    private static readonly int mostJam = 5;
    private static readonly int mostEnergy = 9999;

    /// <summary>What the hero owns.</summary>
    public Kit Kit { get; init; }

    /// <summary>The first charm carried.</summary>
    public CharmId FirstCharm { get; init; }

    /// <summary>The second charm carried.</summary>
    public CharmId SecondCharm { get; init; }

    /// <summary>The tool in hand.</summary>
    public WeaponId Weapon { get; init; } = WeaponId.Bare;

    /// <summary>The loaves in the bag.</summary>
    public int Bread { get; init; }

    /// <summary>The jars of jam in the bag.</summary>
    public int Jam { get; init; }

    /// <summary>The echo energy held.</summary>
    public int Energy { get; init; }

    /// <summary>The skill learned.</summary>
    public SkillId Skill { get; init; }

    /// <summary>What the hero wears.</summary>
    public Dress Dress { get; init; }

    /// <summary>The record as it is saved and sent.</summary>
    public ReadOnlyMemory<byte> Bytes
    {
        get
        {
            byte[] bytes = new byte[length];
            BinaryPrimitives.WriteInt32LittleEndian(bytes, (int)Kit);
            bytes[4] = (byte)FirstCharm;
            bytes[5] = (byte)SecondCharm;
            bytes[6] = (byte)Weapon;
            bytes[7] = (byte)Bread;
            bytes[8] = (byte)Jam;
            BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(9), Energy);
            bytes[13] = (byte)(((int)Skill << 4) | (int)Dress);
            return bytes;
        }
    }

    /// <summary>Reads a record, and makes good whatever could not be.</summary>
    /// <param name="bytes">The record as it was saved or sent.</param>
    /// <returns>The record, or that of a new hero when the bytes are none.</returns>
    public static HeroRecord Read(ReadOnlySpan<byte> bytes)
        => bytes.Length != length ? new HeroRecord() : new HeroRecord
        {
            Kit = (Kit)BinaryPrimitives.ReadInt32LittleEndian(bytes),
            FirstCharm = (CharmId)bytes[4],
            SecondCharm = (CharmId)bytes[5],
            Weapon = (WeaponId)bytes[6],
            Bread = bytes[7],
            Jam = bytes[8],
            Energy = BinaryPrimitives.ReadInt32LittleEndian(bytes[9..]),
            Skill = (SkillId)(bytes[13] >> 4),
            Dress = (Dress)(bytes[13] & 0xF)
        }.Sanitize();

    /// <summary>Takes the record of a hero as it stands.</summary>
    /// <param name="state">The hero.</param>
    /// <returns>The record.</returns>
    public static HeroRecord Of(PlayerState state)
        => new HeroRecord { Kit = state.Kit, FirstCharm = state.FirstCharm, SecondCharm = state.SecondCharm, Weapon = state.Weapon, Bread = state.Bread, Jam = state.Jam, Energy = state.Energy, Skill = state.Skill, Dress = state.Dress }.Sanitize();

    /// <summary>Makes good whatever no hero can have: things not owned in hand, more food than a bag holds, a skill that does not exist.</summary>
    /// <returns>A record that can be.</returns>
    public HeroRecord Sanitize()
    {
        Kit kit = Kit & Kit.All;
        CharmId first = kit.Holds(FirstCharm) ? FirstCharm : CharmId.None;
        SkillId skill = Enum.IsDefined(Skill) && Energy > 0 ? Skill : SkillId.None;
        return this with
        {
            Kit = kit,
            FirstCharm = first,
            SecondCharm = kit.Holds(SecondCharm) && SecondCharm != first ? SecondCharm : CharmId.None,
            Weapon = kit.Holds(Weapon) ? Weapon : WeaponId.Bare,
            Bread = Math.Clamp(Bread, 0, mostBread),
            Jam = Math.Clamp(Jam, 0, mostJam),
            Energy = Math.Clamp(Energy, 0, mostEnergy),
            Skill = skill,
            Dress = kit.Holds(Dress) ? Dress : Dress.Own
        };
    }

    /// <summary>Hands everything on record to a hero.</summary>
    /// <param name="state">The hero, which is changed in place.</param>
    public void Equip(PlayerState state)
    {
        state.Kit = Kit;
        state.Charms = (int)FirstCharm | ((int)SecondCharm << 8);
        state.Weapon = Weapon;
        state.Bread = Bread;
        state.Jam = Jam;
        state.Energy = Energy;
        state.Skill = Skill;
        state.Dress = Dress;
    }
}
