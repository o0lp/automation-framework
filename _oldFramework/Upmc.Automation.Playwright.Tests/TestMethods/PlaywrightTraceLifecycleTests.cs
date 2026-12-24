using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using Upmc.Automation.Playwright.Settings;

namespace Upmc.Automation.Playwright.Tests.TestMethods;

[TestClass]
[DoNotParallelize]
public sealed class PlaywrightTraceLifecycleTests
{
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit)]
    public async Task Cleanup_BeforeInitialization_DoesNotMaskSetupFailure()
    {
        var test = new TestablePlaywrightBaseTest();
        await test.PlaywrightBaseTestCleanup();
    }

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Playwright)]
    public async Task BrowserClosedDuringTest_ReportsLifecycleAndTraceFailure()
    {
        var previousMode = PlaywrightSettings.TRACE_MODE;
        using var playwright = await Microsoft.Playwright.Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Channel = "msedge", Headless = true });
        await using var context = await browser.NewContextAsync();
        var page = await context.NewPageAsync();
        var testContext = new Mock<TestContext>();
        testContext.SetupGet(x => x.TestName).Returns(nameof(BrowserClosedDuringTest_ReportsLifecycleAndTraceFailure));
        testContext.SetupGet(x => x.FullyQualifiedTestClassName).Returns(typeof(PlaywrightTraceLifecycleTests).FullName);
        testContext.SetupGet(x => x.CurrentTestOutcome).Returns(UnitTestOutcome.Failed);
        var test = new TestablePlaywrightBaseTest { Page = page, EnableSharedStorageState = true };
        test.SetTestContext(testContext.Object);
        test.SetBrowserContext(context);
        try
        {
            PlaywrightSettings.TRACE_MODE = "on";
            await test.PlaywrightBaseTestTestInitialize();
            await browser.CloseAsync();
            await test.PlaywrightBaseTestCleanup();

            var messages = test.Logging.LogEntries.Select(x => x.Message).ToList();
            Assert.IsTrue(messages.Any(x => x.Contains("Browser disconnected (cleanup started: False)")));
            Assert.IsTrue(messages.Any(x => x.Contains("Browser context closed (cleanup started: False)")));
            Assert.IsTrue(messages.Any(x => x.Contains("Page closed (cleanup started: False)")));
            Assert.IsTrue(messages.Any(x => x.Contains("Unable to save Playwright trace")));
        } finally
        {
            PlaywrightSettings.TRACE_MODE = previousMode;
        }
    }

    [TestMethod]
    [DataRow(UnitTestOutcome.Failed, "on", false)]
    [DataRow(UnitTestOutcome.Failed, "on", true)]
    [DataRow(UnitTestOutcome.Inconclusive, "retain-on-failure", false)]
    [DataRow(UnitTestOutcome.Passed, "on", true)]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Playwright)]
    public async Task Cleanup_SavesAndAttachesRealTrace(UnitTestOutcome outcome, string traceMode, bool traceOnPass)
    {
        var previousMode = PlaywrightSettings.TRACE_MODE;
        var directory = Path.Combine(Path.GetTempPath(), $"playwright-trace-test-{Guid.NewGuid():N}");
        string attached = null;
        using var playwright = await Microsoft.Playwright.Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Channel = "msedge", Headless = true });
        await using var context = await browser.NewContextAsync();
        var page = await context.NewPageAsync();
        var testContext = new Mock<TestContext>();
        testContext.SetupGet(x => x.TestName).Returns("Trace:login/test");
        testContext.SetupGet(x => x.FullyQualifiedTestClassName).Returns(typeof(PlaywrightTraceLifecycleTests).FullName);
        testContext.SetupGet(x => x.TestResultsDirectory).Returns(directory);
        testContext.SetupGet(x => x.CurrentTestOutcome).Returns(outcome);
        testContext.Setup(x => x.AddResultFile(It.IsAny<string>())).Callback<string>(path =>
        {
            if (path.EndsWith(".zip", StringComparison.OrdinalIgnoreCase)) attached = path;
        });
        var test = new TestablePlaywrightBaseTest { Page = page, EnableSharedStorageState = true, TraceOnPass = traceOnPass };
        test.SetTestContext(testContext.Object);
        test.SetBrowserContext(context);

        try
        {
            PlaywrightSettings.TRACE_MODE = traceMode;
            await test.PlaywrightBaseTestTestInitialize();
            await page.SetContentAsync("<h1>Trace lifecycle test</h1>");
            await page.GetByRole(AriaRole.Heading).ClickAsync();
            if (outcome == UnitTestOutcome.Inconclusive)
            {
                await Assert.ThrowsExactlyAsync<AssertInconclusiveException>(() => test.PlaywrightBaseTestCleanup());
            } else
            {
                await test.PlaywrightBaseTestCleanup();
            }

            Assert.IsNotNull(attached, "The trace was not attached to the test result.");
            Assert.AreEqual(Upmc.Automation.Domain.Utilities.Helper.GetTracePath(), Path.GetDirectoryName(attached));
            Assert.IsTrue(File.Exists(attached), "The attached trace does not exist.");
            var expectedLog = string.Join(Environment.NewLine,
                "####################################################", "Trace Information",
                "Stopping Trace for Test: Trace:login/test", $"Trace Created at {attached}",
                "Load the trace at https://trace.playwright.dev/",
                "More information here https://playwright.dev/dotnet/docs/trace-viewer",
                "####################################################") + Environment.NewLine;
            Assert.IsTrue(test.Logging.LogEntries.Any(entry => entry.Message == expectedLog), "The trace information block was not logged.");
            using var archive = await ZipFile.OpenReadAsync(attached);
            Assert.IsTrue(archive.Entries.Any(e => e.FullName.EndsWith(".trace", StringComparison.Ordinal)), "The trace archive contains no trace data.");
        } finally
        {
            PlaywrightSettings.TRACE_MODE = previousMode;
            if (attached != null && File.Exists(attached)) File.Delete(attached);
        }
    }

    [TestMethod]
    [DataRow("on", false)]
    [DataRow("retain-on-failure", true)]
    [DataRow("off", true)]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit)]
    public async Task Cleanup_DoesNotSaveUnrequestedPassingTrace(string traceMode, bool traceOnPass)
    {
        var previousMode = PlaywrightSettings.TRACE_MODE;
        var tracing = new Mock<ITracing>();
        tracing.Setup(x => x.StartAsync(It.IsAny<TracingStartOptions>())).ReturnsAsync(Mock.Of<IAsyncDisposable>());
        tracing.Setup(x => x.StopAsync(It.IsAny<TracingStopOptions>())).Returns(Task.CompletedTask);
        var context = new Mock<IBrowserContext>();
        context.SetupGet(x => x.Tracing).Returns(tracing.Object);
        var testContext = new Mock<TestContext>();
        testContext.SetupGet(x => x.TestName).Returns("passing-test");
        testContext.SetupGet(x => x.CurrentTestOutcome).Returns(UnitTestOutcome.Passed);
        var page = new Mock<IPage>();
        page.Setup(x => x.Locator(It.IsAny<string>(), It.IsAny<PageLocatorOptions>())).Returns(Mock.Of<ILocator>());
        var test = new TestablePlaywrightBaseTest { Page = page.Object, EnableSharedStorageState = true, TraceOnPass = traceOnPass };
        test.SetTestContext(testContext.Object);
        test.SetBrowserContext(context.Object);
        try
        {
            PlaywrightSettings.TRACE_MODE = traceMode;
            await test.PlaywrightBaseTestTestInitialize();
            await test.PlaywrightBaseTestCleanup();

            tracing.Verify(x => x.StartAsync(It.IsAny<TracingStartOptions>()), traceMode == "off" ? Times.Never() : Times.Once());
            tracing.Verify(x => x.StopAsync(It.Is<TracingStopOptions>(options => options != null && options.Path != null)), Times.Never());
            testContext.Verify(x => x.AddResultFile(It.IsAny<string>()), Times.Never());
        } finally
        {
            PlaywrightSettings.TRACE_MODE = previousMode;
        }
    }

    [TestMethod]
    [DataRow(true)]
    [DataRow(false)]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit)]
    public async Task Cleanup_ReportsTraceSaveAndAttachmentFailures(bool createTrace)
    {
        var previousMode = PlaywrightSettings.TRACE_MODE;
        var directory = Path.Combine(Path.GetTempPath(), $"playwright-trace-test-{Guid.NewGuid():N}");
        string tracePath = null;
        var tracing = new Mock<ITracing>();
        tracing.Setup(x => x.StartAsync(It.IsAny<TracingStartOptions>())).ReturnsAsync(Mock.Of<IAsyncDisposable>());
        tracing.Setup(x => x.StopAsync(It.IsAny<TracingStopOptions>()))
            .Callback<TracingStopOptions>(options => { tracePath = options.Path; if (createTrace) File.WriteAllText(options.Path, "trace"); })
            .Returns(Task.CompletedTask);
        var context = new Mock<IBrowserContext>();
        context.SetupGet(x => x.Tracing).Returns(tracing.Object);
        var testContext = new Mock<TestContext>();
        testContext.SetupGet(x => x.TestName).Returns("trace-test");
        testContext.SetupGet(x => x.TestResultsDirectory).Returns(directory);
        testContext.SetupGet(x => x.CurrentTestOutcome).Returns(UnitTestOutcome.Passed);
        testContext.Setup(x => x.AddResultFile(It.IsAny<string>())).Throws(new InvalidOperationException("attachment failed"));
        var page = new Mock<IPage>();
        page.Setup(x => x.Locator(It.IsAny<string>(), It.IsAny<PageLocatorOptions>())).Returns(Mock.Of<ILocator>());
        var test = new TestablePlaywrightBaseTest { Page = page.Object, EnableSharedStorageState = true, TraceOnPass = true };
        test.SetTestContext(testContext.Object);
        test.SetBrowserContext(context.Object);
        try
        {
            PlaywrightSettings.TRACE_MODE = "on";
            await test.PlaywrightBaseTestTestInitialize();
            await test.PlaywrightBaseTestCleanup();

            var message = createTrace ? "could not be attached" : "did not create a non-empty trace file";
            Assert.IsTrue(test.Logging.LogEntries.Any(entry => entry.Message.Contains(message, StringComparison.Ordinal)));
            testContext.Verify(x => x.AddResultFile(It.IsAny<string>()), createTrace ? Times.Once() : Times.Never());
        } finally
        {
            PlaywrightSettings.TRACE_MODE = previousMode;
            if (tracePath != null && File.Exists(tracePath)) File.Delete(tracePath);
        }
    }
}

[TestClass]
[DoNotParallelize]
public sealed class PlaywrightTraceAttachmentTests : PlaywrightBaseTest
{
    [TestInitialize]
    public void EnableTraceOnPass() => TraceOnPass = true;

    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Playwright)]
    public async Task PassingTest_ProducesTraceAttachment()
    {
        await Page.SetContentAsync("<h1>Trace attachment test</h1>");
        await Page.GetByRole(AriaRole.Heading).ClickAsync();
    }
}
