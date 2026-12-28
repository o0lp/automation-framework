namespace WebsiteTests.Suites;

/// <summary>Keeps one browser for the whole run. Tests get a context each, which is quick and shares nothing.</summary>
[SetUpFixture]
public sealed class SharedBrowser
{
    private static readonly Lazy<Task<(IPlaywright Playwright, IBrowser Browser)>> Started = new(StartAsync);

    /// <summary>The browser to test in: <c>chromium</c>, <c>firefox</c> or <c>webkit</c>, from <c>SITE_BROWSER</c>.</summary>
    public static string Name { get; } = Environment.GetEnvironmentVariable("SITE_BROWSER") is { Length: > 0 } name ? name : "chromium";

    /// <summary>Starts the browser for the first test that needs it, so the HTTP tests run without one.</summary>
    public static async Task<IBrowser> GetAsync() => (await Started.Value).Browser;

    [OneTimeTearDown]
    public static async Task StopAsync()
    {
        if (Started is { IsValueCreated: true, Value.IsCompletedSuccessfully: true })
        {
            var (playwright, browser) = await Started.Value;
            await browser.DisposeAsync();
            playwright.Dispose();
        }
    }

    private static async Task<(IPlaywright, IBrowser)> StartAsync()
    {
        var playwright = await Playwright.CreateAsync();
        var executable = Name == "chromium" && Environment.GetEnvironmentVariable("CHROMIUM_PATH") is { Length: > 0 } path ? path : null;
        return (playwright, await playwright[Name].LaunchAsync(new() { ExecutablePath = executable }));
    }
}
