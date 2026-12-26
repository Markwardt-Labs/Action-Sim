namespace Markwardt.ActionSim;

/// <summary>Makes up a journey that stands at some part of the story, with what a hero would have found on the way.</summary>
internal sealed class Shortcut
{
    /// <summary>Gets a journey.</summary>
    /// <param name="beat">The part of the story it stands at.</param>
    /// <param name="tool">The tool its hero holds, once there are tools.</param>
    /// <returns>The journey.</returns>
    public JourneyRecord To(StoryBeat beat, WeaponId tool)
    {
        Kit kit = Kit.None;
        kit |= beat > StoryBeat.Parcels ? Kit.BakersButton | Kit.Apron | Kit.CorkFloat : Kit.None;
        kit |= beat > StoryBeat.Reeds ? Kit.TwineKnot : Kit.None;
        kit |= beat > StoryBeat.Tipping ? Kit.Oilskin : Kit.None;
        kit |= beat > StoryBeat.Breach ? HoldOf(tool) : Kit.None;
        kit |= beat > StoryBeat.Halt ? Kit.Knife | Kit.Pole | Kit.Mallet : Kit.None;
        kit |= beat > StoryBeat.LongRise ? Kit.BentNail | Kit.HeronFeather | Kit.GlassChip | Kit.Top | Kit.OarBlade | Kit.Doll : Kit.None;
        kit |= beat > StoryBeat.Departure ? Kit.TravelingCoat : Kit.None;
        HeroRecord hero = new()
        {
            Kit = kit,
            FirstCharm = CharmId.BakersButton,
            SecondCharm = beat > StoryBeat.LongRise ? CharmId.BentNail : CharmId.TwineKnot,
            Weapon = beat > StoryBeat.Breach ? tool : WeaponId.Bare,
            Bread = beat > StoryBeat.Parcels ? 3 : 0,
            Jam = beat > StoryBeat.Parcels ? 1 : 0,
            Energy = beat > StoryBeat.Magpie ? Tuning.MythGift : 0
        };
        return new JourneyRecord { Beat = beat, Errands = beat > StoryBeat.LongRise ? Errands.All : Errands.None, Hero = hero }.Sanitize();
    }

    private Kit HoldOf(WeaponId tool)
        => tool switch
        {
            WeaponId.Pole => Kit.Pole,
            WeaponId.Mallet => Kit.Mallet,
            _ => Kit.Knife
        };
}
