using NUnit.Framework;

namespace Softly.Automation.NUnit;

/// <summary>
/// The base class for NUnit tests. It gives each test its own Softly log, and fails the test at the end when an assertion failed.
/// The failure is a bug report that can be pasted into a work item, with the steps, the last requests, and the environment.
/// </summary>
/// <remarks>Inherit it in a test class, or in an abstract class of your own that adds shared setup for a team.</remarks>
public abstract class SoftlyTest : Softly.NUnit.SoftlyNUnitTest
{
    private IDisposable? _recording;

    /// <summary>Starts to record the requests and waits of the test for its bug report.</summary>
    [SetUp]
    public void StartTestRecorder() => _recording = TestRecorder.Start(Logging);

    /// <summary>Stops the recording, before Softly checks for failures.</summary>
    [TearDown]
    public void StopTestRecorder() => _recording?.Dispose();
}
