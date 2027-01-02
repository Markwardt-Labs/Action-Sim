namespace Markwardt.LingeringSky;

/// <summary>
/// Composition root autoload. In Debug builds, launching with <c>--run-tests</c> runs the GoDotTest suite instead of building the
/// service container.
/// </summary>
internal sealed partial class GameServices : ServiceManager
{
#if DEBUG
    private static bool testsStarted;

    // A coverage run is ended from .NET so that the hits get written, and then at once: left to go on into the engine's teardown it crashes now and then, and hangs once a test has registered a logger.
    private static void Leave(Node node, int code)
    {
        if (!OperatingSystem.IsWindows())
        {
            AppDomain.CurrentDomain.ProcessExit += (_, _) => ExitNow(code);
        }

        Environment.Exit(code);
    }

    [DllImport("libc", EntryPoint = "_exit")]
    private static extern void ExitNow(int status);

    /// <inheritdoc />
    protected override bool IsTestLaunch()
        => TestEnvironment.From(OS.GetCmdlineArgs()).ShouldRunTests;

    /// <inheritdoc />
    protected override void OnTestLaunch()
    {
        if (!testsStarted)
        {
            testsStarted = true;
            GoTest.OnForceExit = Leave;
            TestEnvironment environment = TestEnvironment.From(OS.GetCmdlineArgs());
            GoTest.TimeoutMilliseconds = environment.Coverage ? 600000 : 120000;
            _ = GoTest.RunTests(Assembly.GetExecutingAssembly(), this, environment);
        }
    }
#endif
}
