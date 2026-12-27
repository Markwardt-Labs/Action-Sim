namespace Markwardt.LingeringSky;

/// <summary>Someone a player can aim at, as the camera, the controls and the display want to be told of it.</summary>
/// <param name="Id">The entity.</param>
/// <param name="IsPlayer">Whether it is another player rather than a monster.</param>
/// <param name="Center">The middle of the body as it is shown.</param>
/// <param name="Height">The height of the body.</param>
/// <param name="Name">What it is called.</param>
/// <param name="Health">Its remaining health.</param>
/// <param name="MaxHealth">Its full health.</param>
/// <param name="Bars">How many bars its health is shown in.</param>
/// <param name="IsFoe">Whether defeating it is what a round asks for.</param>
/// <param name="Guard">How much of its guard is left, from zero to one, when it is another player.</param>
/// <param name="IsAttacking">Whether it is about to strike or does so.</param>
internal readonly record struct TargetInfo(int Id, bool IsPlayer, Vector3 Center, float Height, string Name, int Health, int MaxHealth, int Bars, bool IsFoe, float Guard = 1, bool IsAttacking = false);
