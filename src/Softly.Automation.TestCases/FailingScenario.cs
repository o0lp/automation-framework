using Fetchly;
using Fetchly.Extensions;
using Softly.Extensions;
using System.Net;
using System.Text;
using Waitr;

namespace Softly.Automation.TestCases;

/// <summary>What a test does before it fails: it sends requests, waits, and checks an answer.</summary>
internal static class FailingScenario
{
    /// <summary>The steps that a log has after this, without a line of code in the test.</summary>
    public static readonly string[] Steps =
    [
        "Send `GET https://shop.test/orders/42`. The answer is 200 OK.",
        "Wait for order 42 to ship. This times out.",
        "Send `POST https://shop.test/orders`. The answer is 500 Internal Server Error.",
    ];

    public static async Task RunAsync() => (await SendAsync()).IsCreated("the order is accepted");

    public static async Task<HttpStatusCode> SendAsync()
    {
        using var http = new HttpClient(new Shop()) { BaseAddress = new Uri("https://shop.test/") };
        var client = new FetchlyClient(http);
        var waiter = new Waiter(TimeSpan.FromMilliseconds(500), TimeSpan.FromMilliseconds(20)) { Description = "order 42 to ship" };
        try
        {
            await waiter.UntilValueAsync(async _ =>
            {
                // Without the token, so that the end of the wait never cancels a request and adds a step.
                using var order = await new ServiceRequest { Client = client, Route = "orders/42" }.ExecuteAsync(CancellationToken.None);
                return order.Content;
            }, content => content.Contains("Shipped", StringComparison.Ordinal));
        } catch (TimeoutException)
        {
            // The scenario goes on, so that the report has a wait and a request.
        }

        using var response = await new ServiceRequest { Client = client, Route = "orders", Method = HttpMethod.Post }
            .WithBearerToken("hidden-token")
            .WithJsonBody(new { item = "chair", password = "hidden-password" })
            .ExecuteAsync();
        return response.HttpStatusCode;
    }

    private sealed class Shop : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) => Task.FromResult(request.Method == HttpMethod.Get
            ? Answer(HttpStatusCode.OK, "{\"status\":\"Packed\"}")
            : Answer(HttpStatusCode.InternalServerError, "{\"error\":\"no stock\"}"));

        private static HttpResponseMessage Answer(HttpStatusCode status, string json) => new(status) { Content = new StringContent(json, Encoding.UTF8, "application/json") };
    }
}
