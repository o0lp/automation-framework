using Deque.AxeCore.Commons;
using Deque.AxeCore.Playwright;

namespace WebsiteTests.Suites.Regression;

/// <summary>What a visitor can do on the pages.</summary>
[Category("Ui")]
public sealed class PageTests : BrowserTest
{
    private const string Guide = "/docs/getting-started.html";

    [Test]
    public async Task Pages_fit_every_screen([Values(320, 768, 1440)] int width)
    {
        await Page.SetViewportSizeAsync(width, 800);
        foreach (var path in await Site.PagesAsync())
        {
            await OpenAsync(path);
            var tooWide = await Page.EvaluateAsync<int>("document.documentElement.scrollWidth - innerWidth");
            Math.Max(tooWide, 0).IsEqualTo(0, $"pixels that {path} is too wide at {width}");
        }
    }

    [Test]
    public async Task Guides_are_accessible([Values(ColorScheme.Light, ColorScheme.Dark)] ColorScheme theme)
    {
        // Without reduced motion, the colors fade in, and the check can see one that is halfway.
        await Page.EmulateMediaAsync(new() { ColorScheme = theme, ReducedMotion = ReducedMotion.Reduce });
        foreach (var path in (await Site.PagesAsync()).Where(path => !path.StartsWith("/api/", StringComparison.Ordinal)))
        {
            await OpenAsync(path);
            await Expect(Page.Locator("html")).ToHaveAttributeAsync("data-bs-theme", theme == ColorScheme.Dark ? "dark" : "light");
            var result = await Page.RunAxe(new AxeRunOptions());
            result.Violations.Select(violation => $"{violation.Id}: {violation.Nodes[0].Html}").IsEmpty($"accessibility problems on {path} in {theme}");
        }
    }

    [Test]
    public async Task Search_finds_a_guide()
    {
        await OpenAsync(Guide);
        await Get("search").PressSequentiallyAsync("flaky");
        var result = Get("search-result").Filter(new() { HasText = "Running programs and reporting" });
        await Expect(result).ToBeVisibleAsync();
        var opened = await Context.RunAndWaitForPageAsync(() => result.ClickAsync());
        await Expect(opened).ToHaveURLAsync(new Regex("/docs/running-and-reporting\\.html"));
    }

    [Test]
    public async Task The_theme_changes_and_is_remembered()
    {
        await OpenAsync(Guide);
        foreach (var theme in new[] { "dark", "light" })
        {
            await ChooseAsync(theme);
            await Expect(Page.Locator("html")).ToHaveAttributeAsync("data-bs-theme", theme);
            await Expect(Page.Locator("#logo")).ToHaveCSSAsync("background-image", new Regex(theme == "dark" ? "/logo-dark\\.svg" : "^none$"));
            await Page.ReloadAsync();
            await ReadyAsync();
            await Expect(Page.Locator("html")).ToHaveAttributeAsync("data-bs-theme", theme);
        }

        await Page.EmulateMediaAsync(new() { ColorScheme = ColorScheme.Dark });
        await ChooseAsync("auto");
        await Expect(Page.Locator("html")).ToHaveAttributeAsync("data-bs-theme", "dark");
    }

    [Test]
    public async Task The_theme_can_be_chosen_with_the_keyboard()
    {
        await OpenAsync(Guide);
        await Get("theme-toggle").FocusAsync();
        await Page.Keyboard.PressAsync("Enter");
        await Expect(Get("theme-dark")).ToBeVisibleAsync();
        await Get("theme-dark").FocusAsync();
        await Page.Keyboard.PressAsync("Enter");
        await Expect(Page.Locator("html")).ToHaveAttributeAsync("data-bs-theme", "dark");
    }

    [Test]
    public async Task The_list_of_guides_can_be_filtered()
    {
        await OpenAsync(Guide);
        await Get("contents-filter").PressSequentiallyAsync("browser");
        await Expect(Get("contents-extending-the-base-class")).ToHaveCountAsync(0);
        await Get("contents-browser-testing").ClickAsync();
        await Expect(Page).ToHaveURLAsync($"{Site.BaseUrl}/docs/browser-testing.html");
    }

    [Test]
    public async Task Code_can_be_copied()
    {
        // Chromium needs a permission for this in a test. The other browsers don't know the permission, and copy after a click.
        if (SharedBrowser.Name == "chromium")
        {
            await Context.GrantPermissionsAsync(["clipboard-read", "clipboard-write"]);
        }

        await OpenAsync(Guide);
        var code = Page.Locator("article pre").First;
        await code.HoverAsync();
        await code.GetByTestId("copy-code").ClickAsync();
        // Only Chromium lets a test read the clipboard, so paste it, as a visitor would.
        await Get("search").FocusAsync();
        await Page.Keyboard.PressAsync("ControlOrMeta+V");
        await Expect(Get("search")).ToHaveValueAsync(new Regex("dotnet new softly-tests -n Shop\\.Tests"));
    }

    [Test]
    public async Task The_dropdown_switches_the_programming_language([Values(Guide, "/index.html")] string path)
    {
        await OpenAsync(path);
        var csharp = Page.Locator("article pre", new() { HasText = "NUnit.Framework" }).First;
        var others = new Dictionary<string, ILocator>
        {
            ["python"] = Page.Locator("article pre", new() { HasText = "from softly import verify" }),
            ["typescript"] = Page.Locator("article pre", new() { HasText = "from \"@o0lp/softly\"" }),
            ["java"] = Page.Locator("article pre", new() { HasText = "import static com.o0lp.softly" }),
        };
        await Expect(Get("language-select").Locator("option")).ToHaveTextAsync(["C#", "Python", "TypeScript", "Java"]);
        await Expect(csharp).ToBeVisibleAsync();
        foreach (var (language, code) in others)
        {
            await Expect(code).ToBeHiddenAsync();
            await Get("language-select").SelectOptionAsync(language);
            await Expect(code).ToBeVisibleAsync();
            await Expect(csharp).ToBeHiddenAsync();

            await Page.ReloadAsync();
            await ReadyAsync();
            await Expect(code).ToBeVisibleAsync();
        }
    }

    [Test]
    public async Task The_list_of_headings_has_those_of_the_chosen_language()
    {
        await Page.SetViewportSizeAsync(1440, 900);
        await OpenAsync(Guide);
        await Expect(Get("on-this-page-an-existing-test-project")).ToBeVisibleAsync();
        await Expect(Get("on-this-page-install-it-for-python")).ToBeHiddenAsync();

        await Get("language-select").SelectOptionAsync("python");
        await Expect(Get("on-this-page-install-it-for-python")).ToBeVisibleAsync();
        await Expect(Get("on-this-page-an-existing-test-project")).ToBeHiddenAsync();
        await Expect(Get("on-this-page-next-steps")).ToBeVisibleAsync();
    }

    [Test]
    public async Task There_is_no_dropdown_with_one_language()
    {
        await OpenAsync("/docs/browser-testing.html");
        await Expect(Get("language-select")).ToHaveCountAsync(0);
    }

    [Test]
    public async Task A_first_visit_offers_a_tour_once()
    {
        // The site never asks an automated browser, so say that this is none.
        await Page.AddInitScriptAsync("Object.defineProperty(Navigator.prototype, 'webdriver', { get: () => false })");
        await OpenAsync("/");
        await Expect(Get("tour-question")).ToBeVisibleAsync();
        await Get("tour-no").ClickAsync();
        await Expect(Get("tour-question")).ToHaveCountAsync(0);
        await Page.EvaluateAsync("localStorage.clear()");
        await Page.ReloadAsync();
        await Get("tour-yes").ClickAsync();
        await Page.SetViewportSizeAsync(390, 700);
        string[] titles = ["Watch a failed test", "Install it", "Read the guide"];
        for (var step = 0; step < titles.Length; step++)
        {
            await Expect(Get("tour-title")).ToHaveTextAsync(titles[step]);
            await Expect(Get("tour-count")).ToBeInViewportAsync();
            if (step == 1)
            {
                await Get("tour-back").ClickAsync();
                await Get("tour-next").ClickAsync();
            }

            await Get(step == titles.Length - 1 ? "tour-close" : "tour-next").ClickAsync();
        }

        await Expect(Get("tour")).ToHaveCountAsync(0);
        await Page.ReloadAsync();
        await ReadyAsync();
        await Page.WaitForTimeoutAsync(1500);
        await Expect(Get("tour-question")).ToHaveCountAsync(0);
    }

    [Test]
    public async Task The_tour_starts_when_somebody_asks_for_it()
    {
        await OpenAsync("/");
        await Expect(Get("tour-question")).ToHaveCountAsync(0);
        await Get("tour-start").ClickAsync();
        while (await Get("tour-next").CountAsync() > 0)
        {
            await Get("tour-next").ClickAsync();
        }

        await Get("tour-done").ClickAsync();
        await Expect(Get("tour")).ToHaveCountAsync(0);
    }

    [Test]
    public async Task On_a_phone_both_menus_open()
    {
        await Page.SetViewportSizeAsync(390, 800);
        await OpenAsync(Guide);
        await Expect(Get("nav-changelog")).ToBeHiddenAsync();
        await Get("menu-toggle").ClickAsync();
        await Expect(Get("nav-changelog")).ToBeVisibleAsync();
        // A click while the menu is still opening does nothing.
        await Expect(Page.Locator("#navpanel")).ToHaveClassAsync(new Regex("\\bshow\\b"));
        await Get("menu-toggle").ClickAsync();
        await Expect(Get("nav-changelog")).ToBeHiddenAsync();

        await Get("contents-open").ClickAsync();
        await Expect(Get("contents-browser-testing")).ToBeInViewportAsync();
        await Get("contents-close").ClickAsync();
        await Expect(Get("contents-browser-testing")).Not.ToBeInViewportAsync();
    }

    [Test]
    public async Task The_page_lists_its_own_parts()
    {
        await OpenAsync(Guide);
        await Get("on-this-page-examples").ClickAsync();
        await Expect(Page).ToHaveURLAsync($"{Site.BaseUrl}{Guide}#examples");
        await Expect(Page.Locator("#examples")).ToBeInViewportAsync();
    }

    [Test]
    public async Task Visitors_can_change_their_privacy_choice()
    {
        await OpenAsync(Guide);
        var choices = Get("privacy-choices");
        if (await choices.CountAsync() == 0)
        {
            Assert.Ignore("Only a website that is built for a subdomain of o0lp.com has privacy choices.");
        }

        await choices.ClickAsync();
        await Expect(Get("privacy-message")).ToBeVisibleAsync();
        await Get("privacy-denied").ClickAsync();
        await Expect(Get("privacy-message")).ToBeHiddenAsync();
    }

    [Test]
    public async Task The_demo_plays_and_each_chapter_jumps_to_its_moment()
    {
        // Otherwise it starts by itself.
        await Page.EmulateMediaAsync(new() { ReducedMotion = ReducedMotion.Reduce });
        await OpenAsync("/index.html");
        await Get("demo-tour-play").ClickAsync();
        // Playwright's WebKit for Linux doesn't play these files. Safari on a Mac and an iPhone does.
        var plays = SharedBrowser.Name != "webkit" || !OperatingSystem.IsLinux();
        if (plays)
        {
            await Expect(Get("demo-tour")).ToHaveAttributeAsync("data-state", "playing");
            await Expect(Get("demo-tour-play")).ToBeHiddenAsync();
        }

        var count = await Get("demo-tour").Locator("[data-at]").CountAsync();
        (count >= 2).IsTrue("a demo has chapters");
        for (var number = count; number > 0; number--)
        {
            var chapter = Get($"demo-tour-chapter-{number}");
            await chapter.ClickAsync();
            if (plays)
            {
                await Expect(chapter).ToHaveAttributeAsync("aria-current", "");
                // The demo already plays, and once stayed at "loading" after this.
                await Expect(Get("demo-tour")).ToHaveAttributeAsync("data-state", "playing");
            }
        }
    }

    private async Task ChooseAsync(string theme)
    {
        await Get("theme-toggle").ClickAsync();
        await Get($"theme-{theme}").ClickAsync();
    }
}
