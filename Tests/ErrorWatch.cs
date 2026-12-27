namespace Markwardt.LingeringSky;

/// <summary>Collects what the engine reports as an error or a warning, which it otherwise only prints, so that a test can fail on it.</summary>
internal sealed partial class ErrorWatch : Logger
{
    /// <summary>What was reported so far.</summary>
    public ConcurrentQueue<string> Found { get; } = new();

    /// <inheritdoc />
    public override void _LogError(string function, string file, int line, string code, string rationale, bool editorNotify, int errorType, Godot.Collections.Array<ScriptBacktrace> scriptBacktraces)
        => Found.Enqueue($"{(rationale.Length > 0 ? rationale : code)} ({function} in {file}:{line})");
}
