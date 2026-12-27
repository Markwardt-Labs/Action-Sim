namespace Markwardt.LingeringSky;

/// <summary>The choices a player makes about what their hero looks like. An appearance is sent as one byte for each, in this order.</summary>
internal enum LookPart
{
    /// <summary>A man's or a woman's body.</summary>
    Body,

    /// <summary>Which face.</summary>
    Face,

    /// <summary>The color of the eyes.</summary>
    Eyes,

    /// <summary>The color of the skin.</summary>
    Skin,

    /// <summary>How the hair is worn, with or without a hat or a helmet.</summary>
    Hair,

    /// <summary>The color of the hair.</summary>
    HairColor,

    /// <summary>The color of the first part of what is worn on the head.</summary>
    HeadFirst,

    /// <summary>The color of the second part of what is worn on the head.</summary>
    HeadSecond,

    /// <summary>The color of the third part of what is worn on the head.</summary>
    HeadThird,

    /// <summary>Which outfit.</summary>
    Outfit,

    /// <summary>The color of the first part of the outfit.</summary>
    OutfitFirst,

    /// <summary>The color of the second part of the outfit.</summary>
    OutfitSecond,

    /// <summary>The color of the third part of the outfit.</summary>
    OutfitThird,

    /// <summary>The color of the fourth part of the outfit.</summary>
    OutfitFourth,

    /// <summary>The color of the fifth part of the outfit.</summary>
    OutfitFifth
}
