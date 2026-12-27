namespace Markwardt.LingeringSky;

/// <summary>A row of the command menu.</summary>
/// <param name="Label">What it says.</param>
/// <param name="Detail">What stands beside it: a cost or a count.</param>
/// <param name="Code">The command it gives when confirmed, or none.</param>
/// <param name="Opens">The page it opens when confirmed, or the root page when it opens none.</param>
/// <param name="IsEnabled">Whether it can be confirmed right now.</param>
internal sealed record CommandRow(string Label, string Detail, CommandCode Code, MenuPage Opens, bool IsEnabled);
