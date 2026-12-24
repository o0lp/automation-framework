using Fetchly;
using Softly.Extensions;
using System.Net;

namespace QA.Automation.TestCases;

internal static class BrowserApiScenario
{
    public static async Task RunAsync()
    {
        using var http = new HttpClient(new TestHandler()) { BaseAddress = new Uri("https://example.test/") };
        var request = new ServiceRequest { Client = new FetchlyClient(http), Route = "items/42" };
        using var response = await request.ExecuteAsync();
        response.HttpStatusCode.IsEqualTo(HttpStatusCode.OK);
        response.Content.ContainsText("ready");
    }

    private sealed class TestHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("ready") });
        }
    }
}
