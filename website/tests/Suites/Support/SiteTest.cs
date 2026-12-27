using Fetchly;
using NUnit.Framework.Interfaces;
using Softly.Automation.Execution;
using Softly.Automation.NUnit;
using Softly.Logging;
using Waitr.Playwright;

[assembly: Parallelizable(ParallelScope.All)]
[assembly: FixtureLifeCycle(LifeCycle.InstancePerTestCase)]
[assembly: LevelOfParallelism(6)]

namespace WebsiteTests.Suites.Support;

/// <summary>The base of every test: HTTP requests with Fetchly, and a record of what the test covered.</summary>
public abstract class SiteTest : SoftlyTest
{
    // A line for each check that passed is enough. Failures always come with their details.
    protected override AssertionOptions AssertionLogOptions => new() { LogDetailedPassingAssertions = false };

    protected CoverageEvidence Evidence { get; } = new();

    /// <summary>Whether this test failed so far. Softly reports its failures after this class's own clean-up, so ask it too.</summary>
    protected bool Failed => Logging.FailCount > 0 || TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed;

    [TearDown]
    public void SaveEvidence() => Evidence.Save(TestContext.CurrentContext.Test.FullName);

    /// <summary>Asks for a path, checks that it answers, and returns the text and its type.</summary>
    protected static async Task<(string Body, string Type)> RequestAsync(string path)
    {
        using var response = await new ServiceRequest { Route = Site.BaseUrl + path }.ExecuteAsync();
        response.HttpStatusCode.IsEqualTo(HttpStatusCode.OK, $"status of {path}");
        return (response.Content, response.RawResponse.Message.Content.Headers.ContentType?.MediaType ?? "");
    }
}

/// <summary>A test that uses the website in a browser.</summary>
public abstract class BrowserTest : SiteTest
{
    // Notes each control that is used, by its test id.
    private const string WatchControls = """
        for (const type of ['click', 'input', 'keydown'])
          window.addEventListener(type, (event) => {
            const id = event.composedPath().find((element) => element.dataset?.testid)?.dataset.testid;
            if (id) window.noteControl?.(id);
          }, { capture: true, passive: true });
        """;

    protected IBrowserContext Context { get; private set; } = null!;

    protected IPage Page { get; private set; } = null!;

    [SetUp]
    public async Task OpenBrowserAsync()
    {
        var browser = await SharedBrowser.GetAsync();
        Context = await browser.NewContextAsync(new()
        {
            ColorScheme = ColorScheme.Light,
            // Visitors in Europe get a question about cookies first. It would cover a part of each page.
            TimezoneId = "America/New_York",
        });
        Context.SetDefaultTimeout(10_000);
        await Context.ExposeFunctionAsync("noteControl", (string control) => Evidence.Add("Controls", control));
        await Context.AddInitScriptAsync(WatchControls);
        await Context.Tracing.StartAsync(new() { Screenshots = true, Snapshots = true });
        Page = await Context.NewPageAsync();
    }

    [TearDown]
    public async Task CloseBrowserAsync()
    {
        if (Context is null)
        {
            // The browser didn't start. That error is the one to show.
            return;
        }

        if (Failed)
        {
            var file = Path.Combine(TestContext.CurrentContext.WorkDirectory, "traces", $"{Guid.NewGuid():N}.zip");
            await Context.Tracing.StopAsync(new() { Path = file });
            TestContext.AddTestAttachment(file, "Playwright trace. Open it at https://trace.playwright.dev");
        }

        await Context.CloseAsync();
    }

    /// <summary>Opens a page and waits until its controls respond.</summary>
    protected async Task OpenAsync(string path)
    {
        var response = await Page.GotoAsync(Site.BaseUrl + path);
        (response?.Status ?? 0).IsEqualTo(200, $"status of {path}");
        await ReadyAsync();
    }

    /// <summary>Waits for the document with Waitr, and then for the website's own sign that DocFX has drawn its menus.</summary>
    protected async Task ReadyAsync()
    {
        await PlaywrightWait.ForPageReadyAsync(Page, TimeSpan.FromSeconds(15));
        await Expect(Page.Locator("html")).ToHaveAttributeAsync("data-ready", "true", new() { Timeout = 15_000 });
    }

    protected ILocator Get(string testId) => Page.GetByTestId(testId);
}
