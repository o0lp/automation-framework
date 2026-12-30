namespace Softly.Automation.MSTest;

/// <summary>
/// The base class for MSTest tests. It gives each test its own Softly log, and fails the test at the end when an assertion failed.
/// The failure is a bug report that can be pasted into a work item, with the steps, the last requests, and the environment.
/// </summary>
/// <remarks>Inherit it in a test class, or in an abstract class of your own that adds shared setup for a team.</remarks>
public abstract class SoftlyTest : Softly.MSTest.SoftlyMSTest
{
    private IDisposable? _recording;

    /// <summary>Starts to record the requests and waits of the test for its bug report.</summary>
    [TestInitialize]
    public void StartTestRecorder() => _recording = TestRecorder.Start(Logging);

    /// <summary>Stops the recording, before Softly checks for failures.</summary>
    [TestCleanup]
    public void StopTestRecorder() => _recording?.Dispose();
}
