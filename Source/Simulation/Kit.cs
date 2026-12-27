namespace Markwardt.LingeringSky;

/// <summary>What a hero of the story owns. The bits are sent and saved, so new ones go at the end.</summary>
[Flags]
internal enum Kit
{
    /// <summary>Nothing.</summary>
    None = 0,

    /// <summary>The reed knife.</summary>
    Knife = 1,

    /// <summary>The punt pole.</summary>
    Pole = 2,

    /// <summary>The boat mallet.</summary>
    Mallet = 4,

    /// <summary>A baker's button.</summary>
    BakersButton = 8,

    /// <summary>A knot of net twine.</summary>
    TwineKnot = 16,

    /// <summary>A cork float.</summary>
    CorkFloat = 32,

    /// <summary>A bent boat nail.</summary>
    BentNail = 64,

    /// <summary>A heron's feather.</summary>
    HeronFeather = 128,

    /// <summary>A chip of lamp glass.</summary>
    GlassChip = 256,

    /// <summary>The apron.</summary>
    Apron = 512,

    /// <summary>The oilskin and its hat.</summary>
    Oilskin = 1024,

    /// <summary>The traveling coat.</summary>
    TravelingCoat = 2048,

    /// <summary>The spinning top from the shelf.</summary>
    Top = 4096,

    /// <summary>The split oar blade from the shelf.</summary>
    OarBlade = 8192,

    /// <summary>The tumbling doll from the shelf.</summary>
    Doll = 16384,

    /// <summary>Everything there is.</summary>
    All = 32767
}

/// <summary>Tells what a kit holds.</summary>
internal static class KitExtensions
{
    /// <summary>Gets the keepsake whose memory teaches a skill.</summary>
    /// <param name="skill">The skill.</param>
    /// <returns>The keepsake, or nothing for no skill.</returns>
    public static Kit KeepsakeOf(SkillId skill)
        => skill switch
        {
            SkillId.Roll => Kit.Top,
            SkillId.Riposte => Kit.OarBlade,
            SkillId.SpringUp => Kit.Doll,
            _ => Kit.None
        };

    extension(Kit kit)
    {
        /// <summary>Tells whether a tool is in it. The blade is not of the story, and bare hands always are.</summary>
        /// <param name="weapon">The tool.</param>
        /// <returns>Whether it is.</returns>
        public bool Holds(WeaponId weapon)
            => weapon switch
            {
                WeaponId.Bare => true,
                WeaponId.Knife => kit.HasFlag(Kit.Knife),
                WeaponId.Pole => kit.HasFlag(Kit.Pole),
                WeaponId.Mallet => kit.HasFlag(Kit.Mallet),
                _ => false
            };

        /// <summary>Tells whether a charm is in it.</summary>
        /// <param name="charm">The charm.</param>
        /// <returns>Whether it is.</returns>
        public bool Holds(CharmId charm)
            => charm is > CharmId.None and <= CharmId.GlassChip && kit.HasFlag((Kit)((int)Kit.BakersButton << ((int)charm - 1)));

        /// <summary>Tells whether the memory a skill is learned from is in it.</summary>
        /// <param name="skill">The skill.</param>
        /// <returns>Whether it is.</returns>
        public bool Teaches(SkillId skill)
            => KeepsakeOf(skill) is Kit keepsake && keepsake != Kit.None && kit.HasFlag(keepsake);

        /// <summary>Tells whether clothes are in it. What the player chose always is.</summary>
        /// <param name="dress">The clothes.</param>
        /// <returns>Whether they are.</returns>
        public bool Holds(Dress dress)
            => dress switch
            {
                Dress.Own => true,
                Dress.Apron => kit.HasFlag(Kit.Apron),
                Dress.Oilskin => kit.HasFlag(Kit.Oilskin),
                Dress.TravelingCoat => kit.HasFlag(Kit.TravelingCoat),
                _ => false
            };
    }
}
