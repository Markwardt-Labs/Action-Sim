namespace Markwardt.LingeringSky;

/// <summary>Makes what the creatures throw: the rings a toller hurls and the pieces the Magpie can spare. Each is made around its own middle.</summary>
internal sealed class ScrapMaker
{
    private readonly Paint rose = new(new Color(1, 0.42f, 0.6f), 0.3f, 0.75f);
    private readonly Paint verdigris = new(new Color(0.42f, 0.78f, 0.68f), 0.35f, 0.2f);

    /// <summary>How many different pieces there are.</summary>
    public int ScrapCount => 4;

    /// <summary>Gets a ring of sound.</summary>
    /// <param name="kit">The shapes and materials.</param>
    /// <returns>The model, which flies ahead along Z.</returns>
    public PaintedModel Ring(IModelKit kit)
        => kit.Painted("TollRing", Ring, 256);

    /// <summary>Gets a piece out of the hoard.</summary>
    /// <param name="kit">The shapes and materials.</param>
    /// <param name="number">Which one.</param>
    /// <returns>The model.</returns>
    public PaintedModel Scrap(IModelKit kit, int number)
        => kit.Painted($"Scrap{number}", sculpt => Scrap(sculpt, number), 256);

    // A clang one can see: a rim that still trembles, with a rim of the bell's own metal inside of it.
    private void Ring(Sculpt sculpt)
    {
        foreach ((Paint paint, float radius, float girth, float wave, float ahead) in new[] { (rose, 0.47f, 0.05f, 0.035f, 0f), (verdigris, 0.36f, 0.026f, -0.02f, -0.07f) })
        {
            Limb rim = new(
                (along, turn, ease) =>
                {
                    float angle = along * MathF.Tau;
                    float around = turn * MathF.Tau;
                    float thick = (girth * (1 + (0.35f * MathF.Cos(angle * 9)))) + ease;
                    float far = radius + (wave * MathF.Cos(angle * 9)) + (MathF.Cos(around) * thick);
                    return new Vector3(MathF.Sin(angle) * far, MathF.Cos(angle) * far, ahead + (MathF.Sin(around) * thick));
                },
                (_, _) => Bind.To(0));
            sculpt.Wrap(new Shell(rim, 0, 1, 90, 12, paint)).Light((_, along, turn) => (0.4f * MathF.Cos(turn * MathF.Tau)) + (0.25f * MathF.Cos(along * MathF.Tau * 9)));
        }
    }

    private void Scrap(Sculpt sculpt, int number)
    {
        Hoard hoard = new(sculpt);
        Bind bind = Bind.To(0);

        switch (number)
        {
            case 0:
                hoard.Shard(bind, new Vector3(0, 0.3f, 0), 0.6f, 0);
                break;

            case 1:
                hoard.Coin(bind, new Vector3(0, 0.17f, 0), 0.17f, 0);
                break;

            case 2:
                hoard.Spoon(bind, new Vector3(0, 0.29f, 0), 0.58f, 0);
                break;

            default:
                hoard.Key(bind, new Vector3(0, 0.26f, 0), 0.52f, 0);
                break;
        }
    }
}
