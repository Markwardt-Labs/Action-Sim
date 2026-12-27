namespace Markwardt.LingeringSky;

/// <summary>
/// Helps a player to design a hero for a journey: knows what may be picked, which is one of the basic outfits and any way to wear the hair but the
/// headwear that comes with another outfit, both made for the body the hero has unless the player wants them mixed.
/// </summary>
internal sealed class Outfitter
{
    /// <summary>Begins with a look.</summary>
    /// <param name="wardrobe">What players pick their looks from.</param>
    /// <param name="look">The look so far.</param>
    /// <param name="isNew">Whether the hero has not been on any journey yet, and is dressed in what one begins with. One who has keeps what it wears.</param>
    public Outfitter(IWardrobe wardrobe, Appearance look, bool isNew)
    {
        this.wardrobe = wardrobe;
        Look = look;

        if (isNew)
        {
            Tidy();
        }
        else
        {
            kept = look;
            IsMixed = !mixed.All(part => Suits(look, part, look[part] % wardrobe.Count(part)));
        }
    }

    private readonly IWardrobe wardrobe;
    private readonly LookPart[] mixed = [LookPart.Hair, LookPart.Outfit];
    private readonly LookPart[] rolled = [LookPart.Body, LookPart.Face, LookPart.Eyes, LookPart.Skin, LookPart.HairColor, LookPart.Hair, LookPart.Outfit];
    private readonly Dictionary<Fashion, Appearance> worn = [];
    private readonly Appearance? kept;

    /// <summary>What the hero looks like.</summary>
    public Appearance Look { get; private set; }

    /// <summary>Whether hair and outfits made for one body are offered to the other as well.</summary>
    public bool IsMixed { get; private set; }

    /// <summary>Tells what may be picked for a part.</summary>
    /// <param name="part">The part.</param>
    /// <returns>The numbers of the choices, in order.</returns>
    public IReadOnlyList<int> Choices(LookPart part)
        => [.. wardrobe.Offered(part).Where(choice => IsKept(part, choice) || IsOwned(part, choice)).Where(choice => IsMixed || Suits(Look, part, choice))];

    /// <summary>Makes a choice. With another body the hero also changes into hair and an outfit made for it, those it had last when there are any.</summary>
    /// <param name="part">The part chosen for.</param>
    /// <param name="choice">The number chosen.</param>
    public void Pick(LookPart part, int choice)
    {
        worn[wardrobe.BodyOf(Look)] = Look;
        Look = wardrobe.Pick(Look, part, choice);
        Tidy();
    }

    /// <summary>Allows any hair and outfit on any body, or only what is made for the body the hero has.</summary>
    /// <param name="isMixed">Whether they may be mixed.</param>
    public void Mix(bool isMixed)
    {
        IsMixed = isMixed;
        Tidy();
    }

    /// <summary>Makes every choice by chance, out of what may be picked.</summary>
    /// <param name="random">Where the chance comes from.</param>
    public void Roll(Random random)
    {
        Appearance chance = wardrobe.Shuffle(random);

        foreach (LookPart part in rolled)
        {
            Look = wardrobe.Pick(Look, part, chance[part]);

            if (mixed.Contains(part))
            {
                IReadOnlyList<int> choices = Choices(part);
                Look = wardrobe.Pick(Look, part, choices[random.Next(choices.Count)]);
            }
        }

        // About every other part is dyed anew.
        foreach (LookPart part in Enum.GetValues<LookPart>().Where(part => IsDye(part) && random.Next(2) == 0))
        {
            Look = wardrobe.Pick(Look, part, random.Next(wardrobe.Count(part)));
        }
    }

    /// <summary>Goes back to the look a hero begins with, on the body the hero has.</summary>
    public void Restart()
    {
        Look = wardrobe.Starter.With(LookPart.Body, (int)wardrobe.BodyOf(Look));
        worn.Clear();
        Tidy();
    }

    // Changes whatever may not be worn into what was worn on this body before, or else into the first that may be.
    private void Tidy()
    {
        Appearance? before = worn.GetValueOrDefault(wardrobe.BodyOf(Look));

        foreach (LookPart part in mixed)
        {
            IReadOnlyList<int> choices = Choices(part);

            if (choices.Contains(Look[part] % wardrobe.Count(part)))
            {
                continue;
            }

            if (before is not null && choices.Contains(before[part] % wardrobe.Count(part)))
            {
                Look = Look.With(part, before[part]);

                foreach (LookPart color in Enum.GetValues<LookPart>().Where(color => IsDye(color) && color < LookPart.OutfitFirst == (part == LookPart.Hair)))
                {
                    Look = Look.With(color, before[color]);
                }
            }
            else
            {
                Look = wardrobe.Pick(Look, part, choices[0]);
            }
        }
    }

    private bool IsDye(LookPart part)
        => part is >= LookPart.HeadFirst and <= LookPart.HeadThird or >= LookPart.OutfitFirst;

    private bool IsKept(LookPart part, int choice)
        => kept is not null && kept[part] % wardrobe.Count(part) == choice;

    // Headwear that belongs to an outfit is had by whoever has that outfit.
    private bool IsOwned(LookPart part, int choice)
        => part switch
        {
            LookPart.Outfit => wardrobe.Outfits[choice].IsBasic,
            LookPart.Hair => wardrobe.Hairs[choice].Outfit is not { } outfit || (kept is not null && wardrobe.Outfit(kept).Name == outfit),
            _ => true
        };

    private bool Suits(Appearance look, LookPart part, int choice)
        => wardrobe.MadeFor(part, choice) is not { } fashion || fashion == wardrobe.BodyOf(look);
}
