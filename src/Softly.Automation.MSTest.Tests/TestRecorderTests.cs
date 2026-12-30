using Fetchly;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Softly.Automation.MSTest;
using Softly.Automation.TestCases;
using Softly.Extensions;
using Softly.Logging;
using System.Net;

namespace Softly.Automation.MSTest.Tests;

[TestClass]
[DoNotParallelize] // One test switches the recorder off for the whole process.
public sealed class TestRecorderTests : SoftlyTest
{
    [TestMethod]
    public async Task ABugReportHasTheWaitTheRequestAndNoSecret()
    {
        string report;
        using (var scope = TestLogs.BeginScope(TextWriter.Null))
        {
            using (TestRecorder.Start(scope.Log))
            {
                await FailingScenario.RunAsync();
            }

            await FailingScenario.SendAsync();
            scope.Log.GetSteps().Count.IsEqualTo(FailingScenario.Steps.Length, "nothing is recorded after the end");
            report = BugReport.Create(scope.Log).ReplaceLineEndings("\n");
        }

        report.ContainsText("## Waits that failed\n\n```text\nWaited for order 42 to ship: timed out after ");
        report.ContainsText("Last value: {\"status\":\"Packed\"}");
        report.ContainsText("## Last request and its response\n\n```text\n> POST https://shop.test/orders\n");
        report.ContainsText("## Command that repeats the last request\n\n```text\ncurl 'https://shop.test/orders'");
        report.ContainsText("## Second to last request\n\n```text\n> GET https://shop.test/orders/42\n");
        report.Contains("Third to last", StringComparison.Ordinal).IsFalse("polling counts as one request");
        report.Contains("hidden-", StringComparison.Ordinal).IsFalse("no secret");
    }

    [TestMethod]
    public async Task OnlyTheLastThreeRequestsAreInTheReport()
    {
        using var http = new HttpClient(new Ok()) { BaseAddress = new Uri("https://shop.test/") };
        var client = new FetchlyClient(http);
        string report;
        using (var scope = TestLogs.BeginScope(TextWriter.Null))
        {
            using (TestRecorder.Start(scope.Log))
            {
                foreach (var route in new[] { "1", "2", "3", "4" })
                {
                    using var response = await new ServiceRequest { Client = client, Route = route }.ExecuteAsync();
                    await ((Func<Task>)(() => Waitr.Wait.UntilAsync(() => false, TimeSpan.Zero, TimeSpan.FromMilliseconds(1)))).ThrowsExactlyAsync<TimeoutException>();
                }
            }

            report = BugReport.Create(scope.Log).ReplaceLineEndings("\n");
        }

        report.ContainsText("## Third to last request\n\n```text\n> GET https://shop.test/2\n");
        report.Contains("> GET https://shop.test/1\n", StringComparison.Ordinal).IsFalse("an older request is only a step");
        report.ContainsText("Send `GET https://shop.test/1`");
        (report.Split("Waited for the condition").Length - 1).IsEqualTo(3, "the last three waits");
    }

    [TestMethod]
    public async Task RecordingCanBeSwitchedOff()
    {
        TestRecorder.Enabled = false;
        try
        {
            using var scope = TestLogs.BeginScope(TextWriter.Null);
            using var recording = TestRecorder.Start(scope.Log);
            using var http = new HttpClient(new Ok());
            using var response = await new ServiceRequest { Client = new FetchlyClient(http), Route = "https://shop.test/" }.ExecuteAsync();
            scope.Log.GetSteps().Count.IsEqualTo(0);
        } finally
        {
            TestRecorder.Enabled = null;
        }

        ((Action)(() => TestRecorder.Start(null!))).ThrowsExactly<ArgumentNullException>();
    }

    private sealed class Ok : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
    }
}
