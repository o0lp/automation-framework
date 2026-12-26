using System.Net;
using System.Net.Sockets;
using System.Text;

namespace Company.Tests;

/// <summary>A tiny site on this computer, so that the sample tests pass right away. Delete it when you test your own site.</summary>
internal static class SampleSite
{
    public static string Start()
    {
        using var probe = new TcpListener(IPAddress.Loopback, 0);
        probe.Start();
        var url = $"http://localhost:{((IPEndPoint)probe.LocalEndpoint).Port}/";
        probe.Stop();

        var listener = new HttpListener();
        listener.Prefixes.Add(url);
        listener.Start();
        _ = Task.Run(() => ServeAsync(listener));
        return url;
    }

    private static async Task ServeAsync(HttpListener listener)
    {
        while (true)
        {
            var context = await listener.GetContextAsync();
            var (status, type, body) = context.Request.Url?.AbsolutePath switch
            {
                "/api/orders/42" => (200, "application/json", """{"id":42,"status":"Shipped"}"""),
                "/orders/42" => (200, "text/html", """
                    <!doctype html><title>Order 42</title>
                    <h1 data-testid="order-title">Order 42</h1><p data-testid="order-status">Shipped</p>
                    """),
                _ => (404, "text/plain", "Not found"),
            };
            var bytes = Encoding.UTF8.GetBytes(body);
            context.Response.StatusCode = status;
            context.Response.ContentType = type;
            await context.Response.OutputStream.WriteAsync(bytes);
            context.Response.Close();
        }
    }
}
