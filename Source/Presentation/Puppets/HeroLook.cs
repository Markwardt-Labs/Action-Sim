namespace Markwardt.LingeringSky;

/// <summary>Dresses a puppet as the hero of a player: the body, the face, the hair and the outfit the player chose, and a weapon in its hand.</summary>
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
    /// <param name="weapon">What the hero fights with.</param>
    /// <param name="isEating">Whether there is bread in the left hand.</param>
    /// <returns>The blades and the pictures of the face, for whoever animates them.</returns>
    PuppetGear Dress(Puppet puppet, Appearance look, FormId form, WeaponId weapon = WeaponId.Blade, bool isEating = false);

    /// <summary>Puts the look on a puppet without any weapon, replacing what it wore, for somebody who holds other things.</summary>
    /// <param name="puppet">The puppet.</param>
    /// <param name="look">What the body looks like.</param>
    /// <param name="grip">Which hands are closed around something.</param>
    /// <returns>The pictures of the face, for whoever animates them.</returns>
    PuppetGear Wear(Puppet puppet, Appearance look, Grip grip);

    /// <summary>Hangs an empty node on a closed hand, for what it is to hold: its middle in the hand, its point up along Y and the knuckles where Z is less than zero.</summary>
    /// <param name="puppet">The puppet.</param>
    /// <param name="side">One for the left hand, minus one for the right.</param>
    /// <returns>The node.</returns>
    Node3D Hand(Puppet puppet, int side);
}

/// <inheritdoc cref="IHeroLook" />
internal sealed class HeroLook(ICharacterForge forge, IModelKit kit) : IHeroLook
{
    private readonly Bladesmith smith = new();
    private readonly Toolsmith tools = new();
    private readonly Tinker things = new();
    private readonly Color ember = new(1, 0.42f, 0.12f);
    private readonly Color tide = new(0.25f, 0.85f, 1);
    private readonly Color plain = new(0.75f, 0.95f, 1);
    private readonly Color dust = new(1, 0.93f, 0.8f);
    private readonly float manSize = 0.9f;
    private readonly float womanSize = 0.875f;
    private readonly float manSpread = 0.05f;
    private readonly float womanSpread = 0.1f;
    private readonly float roll = 0.6f;

    private PaintedModel Sword => kit.Painted("Sword", smith.Sword, 1024);

    private PaintedModel Knife => kit.Painted("ReedKnife", tools.Knife);

    private PaintedModel Pole => kit.Painted("PuntPole", tools.Pole, 1024);

    private PaintedModel Mallet => kit.Painted("BoatMallet", tools.Mallet, 1024);

    private PaintedModel Bread => kit.Painted("Bread", things.Bread);

    /// <inheritdoc />
    public bool Prepare(Appearance look)
    {
        CharacterModel model = forge.Forge(look);
        model.Prepare();
        Sword.Prepare();
        Knife.Prepare();
        Pole.Prepare();
        Mallet.Prepare();
        Bread.Prepare();
        return model.IsReady && Sword.IsReady;
    }

    /// <inheritdoc />
    public PuppetGear Dress(Puppet puppet, Appearance look, FormId form, WeaponId weapon = WeaponId.Blade, bool isEating = false)
    {
        if (weapon != WeaponId.Blade)
        {
            PuppetGear tool = Equip(puppet, look, weapon, isEating);

            if (isEating)
            {
                puppet.Hang(Hand(puppet, 1), Bread);
            }

            return tool;
        }

        Color? flare = form == FormId.Ember ? ember : form == FormId.Tide ? tide : null;
        CharacterModel model = Clothe(puppet, look, form == FormId.Ember ? Grip.Both : form == FormId.Tide ? Grip.None : Grip.Right, flare);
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

    /// <inheritdoc />
    public PuppetGear Wear(Puppet puppet, Appearance look, Grip grip)
    {
        CharacterModel model = Clothe(puppet, look, grip, null);
        return new PuppetGear(null, null, 0, dust, null, model.Face, model.Blink);
    }

    /// <inheritdoc />
    public Node3D Hand(Puppet puppet, int side)
        => Hold(puppet, side, 0);

    private CharacterModel Clothe(Puppet puppet, Appearance look, Grip grip, Color? flare)
    {
        puppet.Strip();
        CharacterModel model = forge.Forge(look);
        bool isWoman = look[LookPart.Body] % 2 == 1;
        puppet.Scale = Vector3.One * (isWoman ? womanSize : manSize);
        puppet.Spread = isWoman ? womanSpread : manSpread;
        puppet.Wear(model.Mesh(grip), kit.Skin(model.Picture, flare, model.Face), model.Chains, model.Joints);
        return model;
    }

    // A tool strikes with the side the knuckles are on, so it is not turned in the hand as the blade is.
    private PuppetGear Equip(Puppet puppet, Appearance look, WeaponId weapon, bool isEating)
    {
        (PaintedModel Model, float Length, float Foot, float Butt)? tool = weapon switch
        {
            WeaponId.Knife => (Knife, tools.KnifeLength, 0.12f, 0.1f),
            WeaponId.Pole => (Pole, tools.PoleLength, tools.PoleLength - 0.75f, tools.PoleFoot),
            WeaponId.Mallet => (Mallet, tools.MalletLength, 0.42f, tools.MalletFoot),
            _ => null
        };
        PuppetGear bare = Wear(puppet, look, isEating ? Grip.Both : tool is null ? Grip.None : weapon == WeaponId.Knife ? Grip.Right : Grip.Both);

        if (tool is not { } taken)
        {
            return bare;
        }

        Node3D hand = Hand(puppet, -1);
        puppet.Hang(hand, taken.Model);
        return new PuppetGear(hand, null, taken.Length, dust, null, bare.Face, bare.Blink) { BladeFoot = taken.Foot, Butt = taken.Butt };
    }

    // Where a closed hand holds a hilt: under the palm, across the fingers. The blade is turned a little about its length, so that the guard passes in front of the thigh while the arm hangs down.
    private Node3D Hold(Puppet puppet, int side)
        => Hold(puppet, side, roll);

    private Node3D Hold(Puppet puppet, int side, float turn)
    {
        Vector3 wrist = puppet.Joint(side > 0 ? BodyBone.LeftHand : BodyBone.RightHand);
        return puppet.Mount(side > 0 ? BodyBone.LeftHand : BodyBone.RightHand, new Transform3D(new Basis(Vector3.Up, Vector3.Back, Vector3.Right) * new Basis(Vector3.Up, side * turn), wrist + new Vector3(side * 0.074f, -0.03f, 0.002f)));
    }

    private void Arm(Puppet puppet, Node3D mount, Color? flare)
        => puppet.Hang(mount, Sword, kit.Skin(Sword.Picture, flare));
}
