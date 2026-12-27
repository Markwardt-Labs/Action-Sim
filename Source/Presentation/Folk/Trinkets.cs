namespace Markwardt.LingeringSky;

/// <summary>What people of the story wear besides what the wardrobe has: spectacles, a belt with tools and what their work leaves on their hands.</summary>
/// <param name="kit">The shapes and materials.</param>
internal sealed class Trinkets(IModelKit kit)
{
    private readonly Tinker things = new();
    private readonly MeasureBook measures = new();

    /// <summary>Gets everything somebody wears besides their clothes.</summary>
    /// <param name="person">Who it is.</param>
    /// <returns>The bone each thing goes along with, at whose joint it is hung, and the thing.</returns>
    public IEnumerable<(BodyBone Bone, PaintedModel Model)> Of(FolkDefinition person)
    {
        bool isWoman = person.Look[LookPart.Body] % 2 == 1;
        BodyMeasures body = isWoman ? measures.Woman : measures.Man;
        string name = isWoman ? "Woman" : "Man";
        Vector3 head = body.Joints[BodyBone.Head];
        float eye = body.Face.Eye.Y / body.HeadHeight;

        if (person.Smudge is { } smudge)
        {
            foreach (int side in new[] { 1, -1 })
            {
                yield return (side > 0 ? BodyBone.LeftHand : BodyBone.RightHand, kit.Painted($"Smudge{smudge}{side}", sculpt => things.Smudges(sculpt, side, new Paint(smudge, 0.1f)), 128));
            }
        }

        if (person.HasSpectacles)
        {
            yield return (BodyBone.Head, kit.Painted($"Spectacles{name}", sculpt => things.Spectacles(sculpt, new Vector3(body.Face.Eye.X, body.Face.Chin + body.Face.Eye.Y - 0.006f, body.SkullAxis + body.SkullFront[eye] + 0.007f) - head)));
        }

        if (person.HasTools)
        {
            yield return (BodyBone.Head, kit.Painted($"Pencil{name}", sculpt => things.Pencil(sculpt, new Vector3(body.SkullWide[eye] + 0.016f, body.Face.Chin + body.Face.Eye.Y + 0.022f, body.SkullAxis + 0.02f) - head)));
            yield return (BodyBone.Hips, kit.Painted($"ToolBelt{name}", sculpt => things.ToolBelt(sculpt, body.TrunkWide[body.Belt - 0.04f] + 0.03f, ((body.TrunkFront[body.Belt - 0.04f] - body.TrunkBack[body.Belt - 0.04f]) * 0.5f) + 0.034f)));
        }
    }

    /// <summary>Hangs all of it on a body that was just dressed.</summary>
    /// <param name="puppet">The body.</param>
    /// <param name="person">Who it is.</param>
    public void Hang(Puppet puppet, FolkDefinition person)
    {
        foreach ((BodyBone bone, PaintedModel model) in Of(person))
        {
            puppet.Hang(puppet.Mount(bone, new Transform3D(Basis.Identity, puppet.Joint(bone))), model);
        }
    }
}
