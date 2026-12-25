namespace Markwardt.ActionSim;

/// <summary>Dresses a puppet as the hero of a player: the body, the face, the hair and the outfit the player chose, and a broad blade in its hand.</summary>
internal interface IHeroLook
{
    /// <summary>Has a look built beside the game, unless that was asked for already.</summary>
    /// <param name="look">What the player chose.</param>
    /// <returns>Whether it is ready, so that a puppet can be dressed in it, in every form, without anybody having to wait.</returns>
    bool Prepare(Appearance look);

    /// <summary>Puts the look on a puppet, replacing what it wore. The game stands still meanwhile if it is not ready.</summary>
    /// <param name="puppet">The puppet.</param>
    /// <param name="look">What the player chose.</param>
    /// <param name="form">The form the hero has taken.</param>
    /// <returns>The blades and the pictures of the face, for whoever animates them.</returns>
    PuppetGear Dress(Puppet puppet, Appearance look, FormId form);
}

/// <inheritdoc cref="IHeroLook" />
internal sealed class HeroLook(ICharacterForge forge, IModelKit kit) : IHeroLook
{
    private readonly Bladesmith smith = new();
    private readonly Color ember = new(1, 0.42f, 0.12f);
    private readonly Color tide = new(0.25f, 0.85f, 1);
    private readonly Color plain = new(0.75f, 0.95f, 1);
    private readonly float manSize = 0.9f;
    private readonly float womanSize = 0.875f;
    private readonly float manSpread = 0.05f;
    private readonly float womanSpread = 0.1f;
    private readonly float roll = 0.6f;

    private PaintedModel Sword => kit.Painted("Sword", smith.Sword, 1024);

    /// <inheritdoc />
    public bool Prepare(Appearance look)
    {
        CharacterModel model = forge.Forge(look);
        model.Prepare();
        Sword.Prepare();
        return model.IsReady && Sword.IsReady;
    }

    /// <inheritdoc />
    public PuppetGear Dress(Puppet puppet, Appearance look, FormId form)
    {
        puppet.Strip();
        Color? flare = form == FormId.Ember ? ember : form == FormId.Tide ? tide : null;
        CharacterModel model = forge.Forge(look);
        bool isWoman = look[LookPart.Body] % 2 == 1;
        puppet.Scale = Vector3.One * (isWoman ? womanSize : manSize);
        puppet.Spread = isWoman ? womanSpread : manSpread;
        puppet.Wear(model.Mesh(form == FormId.Ember ? Grip.Both : form == FormId.Tide ? Grip.None : Grip.Right), kit.Skin(model.Picture, flare, model.Face), model.Chains, model.Joints);
        Node3D? blade = null;
        Node3D? offBlade = null;

        if (form == FormId.Tide)
        {
            Arm(puppet, puppet.Mount(BodyBone.UpperChest, new Transform3D(new Basis(Vector3.Back, 2.6f), new Vector3(0.05f, 1.72f, -0.3f))), flare);
        }
        else
        {
            blade = Hold(puppet, -1);
            Arm(puppet, blade, flare);

            if (form == FormId.Ember)
            {
                offBlade = Hold(puppet, 1);
                Arm(puppet, offBlade, flare);
            }
        }

        return new PuppetGear(blade, offBlade, smith.SwordLength, flare ?? plain, null, model.Face, model.Blink);
    }

    // Where a closed hand holds a hilt: under the palm, across the fingers. The blade is turned a little about its length, so that the guard passes in front of the thigh while the arm hangs down.
    private Node3D Hold(Puppet puppet, int side)
    {
        Vector3 wrist = puppet.Joint(side > 0 ? BodyBone.LeftHand : BodyBone.RightHand);
        return puppet.Mount(side > 0 ? BodyBone.LeftHand : BodyBone.RightHand, new Transform3D(new Basis(Vector3.Up, Vector3.Back, Vector3.Right) * new Basis(Vector3.Up, side * roll), wrist + new Vector3(side * 0.074f, -0.03f, 0.002f)));
    }

    private void Arm(Puppet puppet, Node3D mount, Color? flare)
        => puppet.Hang(mount, Sword, kit.Skin(Sword.Picture, flare));
}
