namespace Markwardt.LingeringSky;

/// <summary>Dresses a puppet as a kind of humanoid monster.</summary>
internal interface IFoeLook
{
    /// <summary>Has everything the look consists of built beside the game.</summary>
    /// <param name="rig">The skeleton of the puppets that will wear it.</param>
    /// <param name="kit">The shapes and materials.</param>
    void Prepare(BodyRig rig, IModelKit kit);

    /// <summary>Puts the look on a puppet.</summary>
    /// <param name="puppet">The puppet.</param>
    /// <returns>The weapon and the cloth, for whoever animates them.</returns>
    PuppetGear Dress(Puppet puppet);
}
