using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Softly.Automation.Appium.Tests;

/// <summary>Answers the few WebDriver requests that the tests make, and notes what it was asked.</summary>
internal sealed class StandInAppiumServer : IDisposable
{
    private readonly HttpListener _listener = new();
    private readonly int _failedSearches;

    /// <param name="failedSearches">How many searches for an element fail before one succeeds.</param>
    public StandInAppiumServer(int failedSearches)
    {
        _failedSearches = failedSearches;
        using var probe = new TcpListener(IPAddress.Loopback, 0);
        probe.Start();
        Url = new Uri($"http://localhost:{((IPEndPoint)probe.LocalEndpoint).Port}/");
        probe.Stop();
        _listener.Prefixes.Add(Url.AbsoluteUri);
        _listener.Start();
        _ = Task.Run(ServeAsync);
    }

    public Uri Url { get; }

    public string NewSession { get; private set; } = "";

    public string LastSearch { get; private set; } = "";

    public int Searches { get; private set; }

    public bool SessionEnded { get; private set; }

    public void Dispose() => _listener.Close();

    private async Task ServeAsync()
    {
        while (_listener.IsListening)
        {
            HttpListenerContext context;
            try
            {
                context = await _listener.GetContextAsync();
            } catch (Exception exception) when (exception is HttpListenerException or ObjectDisposedException)
            {
                return; // The test ended.
            }

            using var reader = new StreamReader(context.Request.InputStream);
            var (status, value) = Answer(context.Request.HttpMethod, context.Request.Url!.AbsolutePath, await reader.ReadToEndAsync());
            context.Response.StatusCode = status;
            context.Response.ContentType = "application/json; charset=utf-8";
            await context.Response.OutputStream.WriteAsync(Encoding.UTF8.GetBytes($$"""{"value":{{value}}}"""));
            context.Response.Close();
        }
    }

    private (int Status, string Value) Answer(string method, string path, string body)
    {
        switch (method, path)
        {
            case ("POST", "/session"):
                NewSession = body;
                return (200, """{"sessionId":"1","capabilities":{}}""");
            case ("POST", "/session/1/element"):
                LastSearch = body;
                return ++Searches > _failedSearches
                    ? (200, """{"element-6066-11e4-a52e-4f735466cecf":"2"}""")
                    : (404, """{"error":"no such element","message":"Not on the screen yet","stacktrace":""}""");
            case ("GET", "/session/1/element/2/text"):
                return (200, "\"Shipped\"");
            case ("GET", "/session/1/screenshot"):
                return (200, "\"AQID\"");
            case ("DELETE", "/session/1"):
                SessionEnded = true;
                return (200, "null");
            default:
                return (404, """{"error":"unknown command","message":"The stand-in does not know this request","stacktrace":""}""");
        }
    }
}
