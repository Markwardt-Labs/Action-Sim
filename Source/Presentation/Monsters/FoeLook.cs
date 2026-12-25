namespace Markwardt.ActionSim;

/// <summary>Dresses a puppet as a kind of humanoid monster.</summary>
internal interface IFoeLook
{
    /// <summary>Puts the look on a puppet.</summary>
    /// <param name="puppet">The puppet.</param>
    /// <returns>The weapon and the cloth, for whoever animates them.</returns>
    PuppetGear Dress(Puppet puppet);
}
