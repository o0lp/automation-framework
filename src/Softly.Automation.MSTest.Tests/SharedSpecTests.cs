using Fetchly;
using Fetchly.Extensions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Softly.Extensions;
using Softly.Logging;
using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using Waitr;

namespace Softly.Automation.MSTest.Tests;

/// <summary>Records the actions in the spec folder, which Softly.Automation of every language must describe in the same way.</summary>
[TestClass]
[DoNotParallelize] // Another test switches the recorder off for the whole process.
public sealed class SharedSpecTests : SoftlyTest
{
    [TestMethod]
    public async Task ATestIsRecordedAsDescribed()
    {
        using var document = JsonDocument.Parse(await File.ReadAllTextAsync(Find("recording.json")));
        var item = document.RootElement;
        string steps, report;
        using (var scope = TestLogs.BeginScope(TextWriter.Null))
        {
            using (TestRecorder.Start(scope.Log))
            {
                foreach (var action in item.GetProperty("actions").EnumerateArray())
                {
                    for (var time = action.TryGetProperty("times", out var times) ? times.GetInt32() : 1; time > 0; time--)
                    {
                        await ActAsync(action);
                    }
                }
            }

            steps = string.Join("\n", scope.Log.GetSteps());
            report = BugReport.Create(scope.Log).ReplaceLineEndings("\n");
        }

        steps.IsEqualTo(Lines(item.GetProperty("steps")));
        var sections = report[report.IndexOf("## Waits that failed", StringComparison.Ordinal)..report.IndexOf("## Environment", StringComparison.Ordinal)].Trim();
        sections = Regex.Replace(sections, "after [0-9.]+ m?s", "after {time}").Replace("KeyNotFoundException:", "{type}:", StringComparison.Ordinal);
        sections.IsEqualTo(Lines(item.GetProperty("sections")));
    }

    private static async Task ActAsync(JsonElement action)
    {
        if (action.TryGetProperty("send", out var send))
        {
            using var http = new HttpClient(new Shop(send.GetProperty("answer"))) { BaseAddress = new Uri("https://shop.test/") };
            var request = new ServiceRequest
            {
                Client = new FetchlyClient(http),
                Method = new HttpMethod(send.GetProperty("method").GetString()!),
                Route = send.GetProperty("path").GetString()!,
            };
            if (send.TryGetProperty("token", out var token))
            {
                request.WithBearerToken(token.GetString()!);
            }

            using var response = await request.ExecuteAsync();
            return;
        }

        var ends = action.GetProperty("ends").GetString();
        var value = action.TryGetProperty("value", out var seen) ? seen.GetString() : "";
        // Without time, a slow computer would sometimes stop before the first attempt has its value. The interval leaves time for one attempt.
        var limit = ends == "times out" ? TimeSpan.FromSeconds(0.5) : TimeSpan.FromSeconds(30);
        var waiter = new Waiter(limit, TimeSpan.FromSeconds(10)) { Description = action.GetProperty("wait").GetString() };
        try
        {
            await waiter.UntilValueAsync(
                _ => ends == "stops with an error" ? throw new KeyNotFoundException("broken") : Task.FromResult(value),
                _ => ends == "succeeds");
        } catch (Exception error) when (error is TimeoutException or KeyNotFoundException)
        {
            // The report says what happened.
        }
    }

    private static string Find(string file)
    {
        for (var folder = new DirectoryInfo(AppContext.BaseDirectory); folder is not null; folder = folder.Parent)
        {
            var path = Path.Combine(folder.FullName, "spec", file);
            if (File.Exists(path))
            {
                return path;
            }
        }

        throw new FileNotFoundException($"spec/{file} was not found above {AppContext.BaseDirectory}.");
    }

    private static string Lines(JsonElement lines) => string.Join("\n", lines.EnumerateArray().Select(line => line.GetString()));

    private sealed class Shop(JsonElement answer) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var content = new ByteArrayContent(Encoding.UTF8.GetBytes(answer.GetProperty("json").GetString()!));
            content.Headers.ContentType = new("application/json");
            return Task.FromResult(new HttpResponseMessage((HttpStatusCode)answer.GetProperty("status").GetInt32()) { Content = content });
        }
    }
}
