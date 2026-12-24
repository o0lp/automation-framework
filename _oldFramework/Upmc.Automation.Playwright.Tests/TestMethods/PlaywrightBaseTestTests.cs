using AwesomeAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.IO;
using System.Linq;
using Upmc.Automation.Domain.Assertions;
using Upmc.Automation.Playwright.Settings;

namespace Upmc.Automation.Playwright.Tests.TestMethods;

[TestClass]
public sealed class PlaywrightBaseTestTests
{
    private TestablePlaywrightBaseTest _playwrightBaseTest;
    private Mock<BaseLog> _baseLogMock;
    private Mock<IPage> _pageMock;
    private Mock<TestContext> _testContextMock;

    [TestInitialize]
    public void Setup()
    {
        _playwrightBaseTest = new TestablePlaywrightBaseTest();
        _baseLogMock = new Mock<BaseLog>(new List<BaseConsoleLog>());
        _playwrightBaseTest.Logging = _baseLogMock.Object;

        // Mock IPage for screenshot
        _pageMock = new Mock<IPage>();
        _pageMock.Setup(p => p.ScreenshotAsync(It.IsAny<PageScreenshotOptions>())).ReturnsAsync([]);
        _pageMock.Setup(p => p.Url).Returns("http://localhost");
        _pageMock.Setup(p => p.Locator(It.IsAny<string>(), It.IsAny<PageLocatorOptions>()))
            .Returns(Mock.Of<ILocator>());

        // Set the Page property directly using the new setter
        _playwrightBaseTest.Page = _pageMock.Object;

        // Mock TestContext for AddResultFile
        _testContextMock = new Mock<TestContext>();
        _testContextMock.Setup(tc => tc.AddResultFile(It.IsAny<string>()));
        _testContextMock.Setup(tc => tc.TestName).Returns("TestCleanupPageBaseTest_ShouldRunCleanup");
        _testContextMock.Setup(tc => tc.FullyQualifiedTestClassName).Returns(typeof(PlaywrightBaseTestTests).FullName);
        _testContextMock.Setup(tc => tc.CurrentTestOutcome).Returns(UnitTestOutcome.Passed);
        _playwrightBaseTest.SetTestContext(_testContextMock.Object);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit)]
    public async Task TestCleanupPageBaseTest_ShouldRunCleanup()
    {
        await _playwrightBaseTest.PlaywrightBaseTestCleanup();
        // No exception means success
    }

    [TestMethod]
    [DataRow(UnitTestOutcome.Failed, false)]
    [DataRow(UnitTestOutcome.Failed, true)]
    [DataRow(UnitTestOutcome.Error, false)]
    [DataRow(UnitTestOutcome.Timeout, false)]
    [DataRow(UnitTestOutcome.Aborted, false)]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit)]
    public async Task Cleanup_ExistingFailure_DoesNotAddExceptionAndStillAttachesArtifacts(UnitTestOutcome outcome, bool loggedError)
    {
        _testContextMock.Setup(context => context.CurrentTestOutcome).Returns(outcome);
        if (loggedError)
        {
            _baseLogMock.Object.Error("Original navigation failure.");
        }
        var artifact = typeof(PlaywrightBaseTestTests).Assembly.Location;
        _baseLogMock.Object.AddResultFilePath(artifact);

        await _playwrightBaseTest.PlaywrightBaseTestCleanup();

        _pageMock.Verify(page => page.ScreenshotAsync(It.IsAny<PageScreenshotOptions>()), Times.Once);
        _testContextMock.Verify(context => context.AddResultFile(artifact), Times.Once);
    }

    [TestMethod]
    [DataRow(LogLevel.Error)]
    [DataRow(LogLevel.Fail)]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit)]
    public async Task Cleanup_PassingTestWithLoggedFailure_ReportsFailureDetails(LogLevel level)
    {
        const string reason = "Navigation failed with HTTP 503.";
        _baseLogMock.Object.LogEntries.Add(new BaseConsoleLog(reason, level));

        var exception = await Assert.ThrowsExactlyAsync<TestException>(() => _playwrightBaseTest.PlaywrightBaseTestCleanup());

        exception.Message.Should().Contain(reason);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit)]
    public async Task Cleanup_UnknownOutcome_ReportsContextInsteadOfEmptyMessage()
    {
        _testContextMock.Setup(context => context.CurrentTestOutcome).Returns(UnitTestOutcome.Unknown);

        var exception = await Assert.ThrowsExactlyAsync<TestException>(() => _playwrightBaseTest.PlaywrightBaseTestCleanup());

        exception.Message.Should().Contain("TestCleanupPageBaseTest_ShouldRunCleanup")
            .And.Contain("Unknown").And.Contain("No additional failure details");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit)]
    public async Task Trace_UsesDefaultContextDuringTestCleanup()
    {
        var directory = Path.Combine(Path.GetTempPath(), $"playwright-trace-test-{Guid.NewGuid():N}");
        string tracePath = null;
        var tracing = new Mock<ITracing>();
        tracing.Setup(x => x.StartAsync(It.IsAny<TracingStartOptions>())).ReturnsAsync(Mock.Of<IAsyncDisposable>());
        tracing.Setup(x => x.StopAsync(It.IsAny<TracingStopOptions>()))
            .Callback<TracingStopOptions>(options => { tracePath = options.Path; File.WriteAllText(options.Path, "trace"); })
            .Returns(Task.CompletedTask);
        var context = new Mock<IBrowserContext>();
        context.SetupGet(x => x.Tracing).Returns(tracing.Object);
        _playwrightBaseTest.SetBrowserContext(context.Object);
        _playwrightBaseTest.EnableSharedStorageState = true;
        _playwrightBaseTest.TraceOnPass = true;
        _testContextMock.Setup(x => x.TestResultsDirectory).Returns(directory);

        try
        {
            await _playwrightBaseTest.PlaywrightBaseTestTestInitialize();
            await _playwrightBaseTest.PlaywrightBaseTestCleanup();

            tracing.Verify(x => x.StartAsync(It.IsAny<TracingStartOptions>()), Times.Once);
            tracing.Verify(x => x.StopAsync(It.Is<TracingStopOptions>(options => options.Path.EndsWith(".zip"))), Times.Once);
            _testContextMock.Verify(x => x.AddResultFile(It.Is<string>(path => path.EndsWith(".zip"))), Times.Once);
            Assert.AreEqual(Upmc.Automation.Domain.Utilities.Helper.GetTracePath(), Path.GetDirectoryName(tracePath));
        } finally
        {
            if (tracePath != null && File.Exists(tracePath))
            {
                File.Delete(tracePath);
            }
        }
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit)]
    public async Task BrowserLifecycle_ReportsTestAndCleanupEventsWithoutUrlAndUnsubscribes()
    {
        var tracing = new Mock<ITracing>();
        tracing.Setup(x => x.StartAsync(It.IsAny<TracingStartOptions>())).ReturnsAsync(Mock.Of<IAsyncDisposable>());
        var context = new Mock<IBrowserContext>();
        var browser = new Mock<IBrowser>();
        context.SetupGet(x => x.Browser).Returns(browser.Object);
        context.SetupGet(x => x.Tracing).Returns(tracing.Object);
        tracing.Setup(x => x.StopAsync(It.IsAny<TracingStopOptions>())).Returns(Task.CompletedTask);
        _pageMock.SetupGet(x => x.Url).Returns("https://example.test/?password=secret#access_token=secret");
        _pageMock.Setup(x => x.ScreenshotAsync(It.IsAny<PageScreenshotOptions>())).Returns(() =>
        {
#pragma warning disable CA1849 // This event has void handlers; RaiseAsync returns no task.
            context.Raise(x => x.Close += null, context.Object, context.Object);
#pragma warning restore CA1849
            return Task.FromResult(Array.Empty<byte>());
        });
        _testContextMock.Setup(x => x.CurrentTestOutcome).Returns(UnitTestOutcome.Failed);
        _playwrightBaseTest.SetBrowserContext(context.Object);
        _playwrightBaseTest.EnableSharedStorageState = true;

        await _playwrightBaseTest.PlaywrightBaseTestTestInitialize();
#pragma warning disable CA1849 // These Playwright events have void handlers; RaiseAsync returns no task.
        _pageMock.Raise(x => x.Crash += null, _pageMock.Object, _pageMock.Object);
        _pageMock.Raise(x => x.Close += null, _pageMock.Object, _pageMock.Object);
        browser.Raise(x => x.Disconnected += null, browser.Object, browser.Object);
#pragma warning restore CA1849
        await _playwrightBaseTest.PlaywrightBaseTestCleanup();

        var entries = _playwrightBaseTest.Logging.LogEntries.Select(x => x.Message).Where(x => x.Contains("Playwright lifecycle:")).ToList();
        Assert.AreEqual(4, entries.Count);
        Assert.IsTrue(entries[0].Contains("Page crashed (cleanup started: False)"));
        Assert.IsTrue(entries[1].Contains("Page closed (cleanup started: False)"));
        Assert.IsTrue(entries[2].Contains("Browser disconnected (cleanup started: False)"));
        Assert.IsTrue(entries[3].Contains("Browser context closed (cleanup started: True)"));
        Assert.IsFalse(entries.Any(x => x.Contains("secret") || x.Contains("example.test")));
        _pageMock.VerifyRemove(x => x.Crash -= It.IsAny<EventHandler<IPage>>(), Times.Once);
        _pageMock.VerifyRemove(x => x.Close -= It.IsAny<EventHandler<IPage>>(), Times.Once);
        context.VerifyRemove(x => x.Close -= It.IsAny<EventHandler<IBrowserContext>>(), Times.Once);
        browser.VerifyRemove(x => x.Disconnected -= It.IsAny<EventHandler<IBrowser>>(), Times.Once);
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit)]
    public void SharedStorageState_UsesCleanBootstrapAndSeparateContextOptions()
    {
        const string state = "{\"cookies\":[],\"origins\":[]}";
        _playwrightBaseTest.EnableSharedStorageState = true;
        var bootstrap = _playwrightBaseTest.ContextOptions();
        _playwrightBaseTest.StorageStateForTest = state;
        var first = _playwrightBaseTest.ContextOptions();
        var second = _playwrightBaseTest.ContextOptions();

        bootstrap.StorageState.Should().BeNull();
        bootstrap.StorageStatePath.Should().BeNull();
        first.Should().NotBeSameAs(second);
        first.StorageState.Should().Be(state);
        first.StorageStatePath.Should().BeNull();
        _playwrightBaseTest.PersistentContextForTest.Should().BeFalse();
    }

    [TestMethod]
    [DoNotParallelize]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit)]
    public void ShareBrowser_OverridesLaunchPersistentContext_OnlyWhenEnabled()
    {
        var launch = PlaywrightSettings.LAUNCH_PERSISTENT_CONTEXT;
        var share = PlaywrightSettings.SHARE_BROWSER;
        try
        {
            PlaywrightSettings.LAUNCH_PERSISTENT_CONTEXT = true;
            PlaywrightSettings.SHARE_BROWSER = false;
            var legacy = _playwrightBaseTest.PersistentContextForTest;
            PlaywrightSettings.SHARE_BROWSER = true;

            _playwrightBaseTest.PersistentContextForTest.Should().BeFalse();
            legacy.Should().Be(!Upmc.Automation.Domain.Settings.DomainSettings.IS_AGENT);

            PlaywrightSettings.SHARE_BROWSER = false;
            PlaywrightSettings.SetPlaywrightSettings(new Dictionary<string, object> { ["SHARE_BROWSER"] = "true" });
            PlaywrightSettings.SHARE_BROWSER.Should().BeTrue();
        } finally
        {
            PlaywrightSettings.LAUNCH_PERSISTENT_CONTEXT = launch;
            PlaywrightSettings.SHARE_BROWSER = share;
        }
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit)]
    public void SharedStorageState_IsOptIn()
    {
        const string state = "{\"cookies\":[],\"origins\":[]}";
        var baseline = _playwrightBaseTest.ContextOptions();
        _playwrightBaseTest.StorageStateForTest = state;

        var options = _playwrightBaseTest.ContextOptions();

        options.StorageState.Should().Be(baseline.StorageState);
        options.StorageStatePath.Should().Be(baseline.StorageStatePath);
        options.Locale.Should().Be(baseline.Locale);
    }

    [TestMethod]
    [DataRow(true, false)]
    [DataRow(false, true)]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit)]
    public async Task SharedStorageState_RejectsConflictingContexts(bool persistent, bool custom)
    {
        _playwrightBaseTest.EnableSharedStorageState = true;
        _playwrightBaseTest.ForcePersistentContext = persistent;
        _playwrightBaseTest.CustomContextForTest = custom ? Mock.Of<IBrowserContext>() : null;

        var initialize = () => _playwrightBaseTest.PlaywrightBaseTestTestInitialize();

        await initialize.Should().ThrowAsync<TestException>()
            .WithMessage("*Shared storage state requires the isolated test context*");
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit)]
    public void VerifyBool_ShouldReturnAssertionsBool()
    {
        var result = _playwrightBaseTest.Verify(true);
        result.Should().BeOfType<AssertionsBool>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit)]
    public void VerifyString_ShouldReturnAssertionsStrings()
    {
        var result = _playwrightBaseTest.Verify("test");
        result.Should().BeOfType<AssertionsStrings>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit)]
    public void VerifyInt_ShouldReturnAssertionsIntegers()
    {
        var result = _playwrightBaseTest.Verify(42);
        result.Should().BeOfType<AssertionsIntegers>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit)]
    public void VerifyCollections_ShouldReturnAssertionsCollections()
    {
        var result = _playwrightBaseTest.Verify(new List<List<string>>());
        result.Should().BeOfType<AssertionsCollections>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit)]
    public void VerifyLists_ShouldReturnAssertionsLists()
    {
        var result = _playwrightBaseTest.Verify(new List<string>());
        result.Should().BeOfType<AssertionsLists>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit)]
    public void VerifyObjects_ShouldReturnAssertionsObjects()
    {
        dynamic obj = new { Name = "Test" };
        var result = _playwrightBaseTest.Verify(obj);
        result.Should().BeOfType<IAssertionsObjects>();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit)]
    public void VerifyStatusCodes_ShouldReturnAssertionsStatusCodes()
    {
        var result = _playwrightBaseTest.Verify(HttpStatusCode.OK);
        result.Should().BeOfType<AssertionsStatusCodes>();
    }
}