namespace Markwardt.LingeringSky;

/// <summary>Builds the body of a hero from what its player chose.</summary>
internal interface ICharacterForge
{
    /// <summary>Gets a body.</summary>
    /// <param name="look">What the player chose.</param>
    /// <returns>The body, shared by everyone who asks for the same. It is not built before it is prepared or needed.</returns>
    CharacterModel Forge(Appearance look);
}

/// <inheritdoc cref="ICharacterForge" />
internal sealed class CharacterForge(IClipLibrary clips, IWardrobe wardrobe) : ICharacterForge
{
    private readonly Dictionary<Appearance, CharacterModel> models = [];
    private readonly List<Appearance> asked = [];
    private readonly FacePainter painter = new();
    private readonly MeasureBook measures = new();
    private readonly float takesOn = 0.3f;
    private readonly int kept = 72;
    private Physique? man;
    private Physique? woman;

    /// <inheritdoc />
    public CharacterModel Forge(Appearance look)
    {
        if (!models.TryGetValue(look, out CharacterModel? model))
        {
            Physique body = look[LookPart.Body] % 2 == 1 ? woman ??= new Physique(clips.Rig, measures.Woman, true) : man ??= new Physique(clips.Rig, measures.Man);
            model = new CharacterModel(() => Build(look, body));
            models.Add(look, model);
        }

        asked.Remove(look);
        asked.Add(look);

        // One that is still being built is never let go: whoever waits for it would only order it again, and a crowd would wait forever.
        if (asked.Count > kept && asked.Find(old => old != look && models[old].IsReady) is { } forgotten)
        {
            asked.Remove(forgotten);
            models.Remove(forgotten);
        }

        return model;
    }

    // What the hands hold changes how the fingers bend but nothing of the picture, so one picture serves all of them.
    private CharacterDraft Build(Appearance look, Physique body)
    {
        Grip[] grips = Enum.GetValues<Grip>();
        Fitting[] fits = new Fitting[grips.Length];
        Lazy<ArrayMesh>[] meshes = new Lazy<ArrayMesh>[grips.Length];
        Picture? picture = null;
        (Picture? face, Picture? blink) = (null, null);
        Parallel.Invoke(
            Workshop.Spread,
            [
                () => (face, blink) = (Face(look, body, false), Face(look, body, true)),
                .. grips.Select<Grip, Action>((grip, index) => () =>
                {
                    fits[index] = Dress(look, body, grip);
                    meshes[index] = fits[index].Sculpt.Commit();

                    if (index == 0)
                    {
                        picture = fits[index].Sculpt.Canvas.Develop();
                    }
                })
            ]);
        return new CharacterDraft
        {
            Meshes = grips.Zip(meshes).ToDictionary(),
            Picture = picture!,
            Face = face!,
            Blink = blink!,
            Chains = fits[0].Sculpt.Chains,
            Joints = body.Joints,
            Triangles = fits[0].Sculpt.Triangles
        };
    }

    private Fitting Dress(Appearance look, Physique body, Grip grip)
    {
        OutfitStyle outfit = wardrobe.Outfit(look);
        HairStyle hair = wardrobe.Hair(look);
        Paint[] parts = [.. outfit.Parts.Select((_, index) => new Paint(wardrobe.Color(look, LookPart.OutfitFirst + index), Flare: index == outfit.Accent ? 1 : takesOn))];
        Paint[] trims = [.. hair.Parts.Select((_, index) => new Paint(wardrobe.Color(look, LookPart.HeadFirst + index)))];
        HashSet<int> closed = grip switch
        {
            Grip.None => [],
            Grip.Right => [-1],
            _ => [1, -1]
        };
        Fitting fit = new(body, new Sculpt(new Canvas()), new Paint(wardrobe.Color(look, LookPart.Skin)), new Paint(wardrobe.Color(look, LookPart.HairColor)), parts.Length > 0 ? parts : [new Paint(Colors.White)], trims.Length > 0 ? trims : [new Paint(Colors.White)], closed);
        Tailor tailor = new(fit, new Anatomy(fit));
        outfit.Cut(tailor);
        tailor.Finish();
        hair.Cut(new Hairdresser(fit));
        return fit;
    }

    private Picture Face(Appearance look, Physique body, bool isBlinking)
        => painter.Paint(wardrobe.Face(look), body.Face, wardrobe.Color(look, LookPart.Eyes), wardrobe.Color(look, LookPart.HairColor), wardrobe.Color(look, LookPart.Skin), body.IsFemale, isBlinking);
}
