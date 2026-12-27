namespace Markwardt.LingeringSky;

/// <summary>Input that a test decides, tick by tick.</summary>
/// <param name="script">Gives the input for each tick the client predicts, counted from zero.</param>
internal sealed class ScriptedInput(Func<int, PlayerInput> script) : IInputSource
{
    private int calls;

    /// <inheritdoc />
    public PlayerInput Sample()
        => script(calls++);
}
