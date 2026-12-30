namespace WebsiteTests.Suites.Smoke;

/// <summary>Every page opens. New pages join by themselves.</summary>
[Category("Smoke")]
public sealed class SmokeTests : BrowserTest
{
    // Links with an address are followed by a test of their own. These are the parts that do something on the page.
    private const string Controls = "button, input, select, summary, .dropdown-toggle, .dropdown-item";

    [TestCase("/docs/")]
    [TestCase("/api/")]
    [TestCase("")]
    public async Task Pages_open_without_errors(string folder)
    {
        var problems = new List<string>();
        Page.PageError += (_, error) => problems.Add(error);
        Page.Console += (_, message) =>
        {
            // Firefox skips the fade between two pages in a tab that is not in front, and calls that an error.
            if (message.Type == "error" && !message.Text.Contains("Skipped ViewTransition due to document being hidden", StringComparison.Ordinal))
            {
                problems.Add(message.Text);
            }
        };

        var pages = (await Site.PagesAsync()).Where(page => folder.Length > 0 ? page.StartsWith(folder, StringComparison.Ordinal) : page.LastIndexOf('/') == 0).ToList();
        pages.IsNotEmpty("pages");
        foreach (var path in pages)
        {
            await OpenAsync(path);
            await Expect(Get("page-title")).ToBeVisibleAsync();
            await Expect(Get("github-sponsors")).ToHaveAttributeAsync("href", "https://github.com/sponsors/o0lp");
            await Expect(Get("contact-link")).ToHaveAttributeAsync("href", "https://o0lp.com/contact?about=automation-framework");
            await Expect(Get("copyright")).ToHaveTextAsync("© 2026 o0lp");
            foreach (var control in await Page.Locator(Controls).EvaluateAllAsync<string[]>("controls => controls.map((control) => control.dataset.testid ?? `without a test id: ${control.outerHTML.slice(0, 90)}`)"))
            {
                control.DoesNotContainText("without a test id", $"control on {path}");
                Evidence.Add("Controls on the pages", control);
            }

            Evidence.Add("Pages", path);
        }

        problems.IsEmpty("script errors");
    }

    [Test]
    public async Task A_visitor_goes_from_the_start_page_to_the_guide()
    {
        await OpenAsync("/index.html");
        await Get("guide-link").ClickAsync();
        await ReadyAsync();
        await Expect(Get("page-title")).ToHaveTextAsync("Getting started with test automation in C#, Python, TypeScript and Java");
        await Expect(Page.Locator("article pre").First).ToContainTextAsync("dotnet new install Softly.Automation.Templates");
    }
}
