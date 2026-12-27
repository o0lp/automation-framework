# Set up a .NET test automation pipeline from scratch

This guide starts with an empty folder and ends with smoke and regression suites that run for every change, test the published site after a release, and show one report. It uses NUnit, Playwright, and GitHub Actions. The steps are the same for other test runners and other build systems.

You need the [.NET SDK](https://dotnet.microsoft.com/download), version 10 or later, and PowerShell 7 to install the browser.

## 1. Create the projects

One project holds the tests. The other one runs them and writes the report.

```shell
dotnet new install Softly.Automation.Templates
dotnet new softly-tests -n Shop.Tests --runner nunit --browser playwright
dotnet new console -n Shop.Checks
dotnet add Shop.Checks package Softly.Automation.Execution
dotnet new sln -n Shop
dotnet sln add Shop.Tests Shop.Checks
dotnet new gitignore
echo "results/" >> .gitignore
```

Build them, and install the browser once:

```shell
dotnet build -c Release
pwsh Shop.Tests/bin/Release/net10.0/playwright.ps1 install chromium
```

The sample tests run against a small site that they start themselves. Set the `BASE_URL` environment variable to test your own site, on your computer or anywhere else. Never write an address into a test, because the same tests must run everywhere.

## 2. Split smoke from regression

- **Smoke** answers one question in a few minutes: does the site work at all? Every page opens, the API answers, and the one or two things that people come for work.
- **Regression** checks everything else: each rule, each form, wrong input, small screens, and accessibility. It takes longer.

Use namespaces to tell them apart. In `Shop.Tests`, make the folders `Smoke` and `Regression`. Move `OrderApiTests.cs` and `OrderPageTests.cs` to `Smoke`, and change their namespace to `Shop.Tests.Smoke`. Then add a first regression test, `Regression/UnknownPageTests.cs`:

```csharp
using System.Net;
using Fetchly;
using NUnit.Framework;
using Softly.Extensions;

namespace Shop.Tests.Regression;

public sealed class UnknownPageTests : SiteTests
{
    [Test]
    public async Task AnUnknownPageIsNotFound()
    {
        var request = new ServiceRequest { Route = $"{BaseUrl}/no-such-page" };
        using var response = await request.ExecuteAsync();

        response.HttpStatusCode.IsEqualTo(HttpStatusCode.NotFound);
    }
}
```

Test the rules through the API where you can, because that is fast and precise. Use the browser for what only a browser shows. [Browser testing](browser-testing.md) explains waits, and how to keep a screenshot when a test fails. [Mobile testing](mobile-testing.md) covers phones and apps, with a workflow for emulators.

## 3. Run a suite with one command

Replace `Shop.Checks/Program.cs`:

```csharp
using Softly.Automation.Execution;

if (args is not [var suite] || suite is not ("smoke" or "regression"))
{
    Console.Error.WriteLine("Usage: dotnet run --project Shop.Checks -- smoke|regression");
    return 2;
}

// Both projects build into bin/<configuration>/<framework>.
var output = new DirectoryInfo(Path.TrimEndingDirectorySeparator(AppContext.BaseDirectory));
var root = output.Parent!.Parent!.Parent!.Parent!.FullName;
var tests = Path.Combine(root, "Shop.Tests", "bin", output.Parent.Name, output.Name, "Shop.Tests.dll");
var folder = Path.Combine(root, "results", suite);

var results = await DotNetTestRunner.RunAsync(new(tests, folder)
{
    Retries = 1,
    Timeout = TimeSpan.FromMinutes(20),
    // Regression runs the smoke tests too, so it is the full check.
    Select = name => suite == "regression" || name.StartsWith("Shop.Tests.Smoke.", StringComparison.Ordinal),
});

var report = new TestReport($"Shop {suite}", results);
ReportWriter.Write(report, folder);
Console.WriteLine(ReportWriter.ToMarkdown(report));
return report.ExitCode;
```

Try both suites:

```shell
dotnet build -c Release
dotnet run --project Shop.Checks -c Release --no-build -- smoke
dotnet run --project Shop.Checks -c Release --no-build -- regression
```

The command ends with 1 when a test failed, and also when no test ran. A test that passes only the second time is listed as flaky. `results/smoke/summary.md` holds the report. [Running and reporting](running-and-reporting.md) describes every option, such as splitting a slow suite over several processes.

## 4. Run it in the pipeline

Save this as `.github/workflows/tests.yml`:

```yaml
name: Tests

on:
  pull_request:
  push:
    branches: [main]
  schedule:
    - cron: '0 5 * * *'
  workflow_dispatch:

permissions:
  contents: read

jobs:
  test:
    name: Smoke & regression
    runs-on: ubuntu-latest
    timeout-minutes: 30
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-dotnet@v6
        with:
          dotnet-version: 10.0.x
      - run: dotnet build -c Release
      - run: pwsh Shop.Tests/bin/Release/net10.0/playwright.ps1 install --with-deps chromium
      - run: dotnet run --project Shop.Checks -c Release --no-build -- smoke
      - run: dotnet run --project Shop.Checks -c Release --no-build -- regression
      - run: cat results/*/summary.md >> "$GITHUB_STEP_SUMMARY"
        if: always()
      - uses: actions/upload-artifact@v7
        if: always()
        with:
          name: test-results
          path: results
```

Smoke runs first, so a broken site fails within minutes. The report shows on the page of the run, and the artifact keeps it with its attachments.

To test your own site instead of the sample, start it before the tests, wait until it answers, and set the address. For example, for a Node site:

```yaml
      - run: npm ci && npm run build
      - run: npm start &
      - run: curl --silent --show-error --fail --output /dev/null --retry 30 --retry-delay 1 --retry-all-errors http://localhost:3000
      - run: echo "BASE_URL=http://localhost:3000" >> "$GITHUB_ENV"
```

Then make the check count: in the repository settings, under Rules, require the status check `Smoke & regression` for `main`. Now a change that breaks a test cannot be merged.

Keep passwords and keys in the secrets of the repository, and pass them to the tests as environment variables. GitHub does not give secrets to pull requests from forks.

## 5. Test the published site

A site can work in the pipeline and still be broken for visitors, for example by a wrong setting on the server. Add a job that runs the smoke tests against the real address after each release. Here, `deploy` is the job that publishes your site:

```yaml
  live:
    name: Smoke on the live site
    needs: deploy
    runs-on: ubuntu-latest
    timeout-minutes: 15
    env:
      BASE_URL: https://shop.example.com
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-dotnet@v6
        with:
          dotnet-version: 10.0.x
      - run: dotnet build -c Release
      - run: pwsh Shop.Tests/bin/Release/net10.0/playwright.ps1 install --with-deps chromium
      - run: dotnet run --project Shop.Checks -c Release --no-build -- smoke
```

Give `deploy` the line `needs: test`, so that nothing is published before the tests pass. Smoke tests that run on the real site must not change anything that matters, such as real orders.

## 6. Find what has no test

This step needs `Softly.Automation.Execution` 0.6.0 or later.

A green run says nothing about a page that nobody tested. Let each test note what it did, and compare that with what the site has.

Notes belong in the shared base class, so that no test can forget them. Change `Shop.Tests/SiteTests.cs`, and run `dotnet add Shop.Tests package Softly.Automation.Execution`:

```csharp
using Microsoft.Playwright;
using NUnit.Framework;
using Softly.Automation.Execution;
using Softly.Automation.NUnit;

namespace Shop.Tests;

public abstract class SiteTests : SoftlyTest
{
    protected static string BaseUrl { get; } =
        (Environment.GetEnvironmentVariable("BASE_URL") ?? SampleSite.Start()).TrimEnd('/');

    protected CoverageEvidence Evidence { get; } = new();

    protected async Task OpenAsync(IPage page, string path)
    {
        await page.GotoAsync(BaseUrl + path);
        Evidence.Add("Pages", path);
    }

    [TearDown]
    public void SaveEvidence() => Evidence.Save(TestContext.CurrentContext.Test.FullName);
}
```

NUnit normally uses one object for all tests of a class, and then the notes of one test would count for the next. Give each test its own object with this line in any file of `Shop.Tests`:

```csharp
[assembly: NUnit.Framework.FixtureLifeCycle(NUnit.Framework.LifeCycle.InstancePerTestCase)]
```

In `Shop.Checks/Program.cs`, tell the tests where to save their notes, and check them afterwards. This example takes the pages from the sitemap:

```csharp
var evidence = Path.Combine(folder, "evidence");
CoverageEvidence.Clear(evidence);

var results = await DotNetTestRunner.RunAsync(new(tests, folder)
{
    Retries = 1,
    Timeout = TimeSpan.FromMinutes(20),
    Select = name => suite == "regression" || name.StartsWith("Shop.Tests.Smoke.", StringComparison.Ordinal),
    Environment = new Dictionary<string, string?> { [CoverageEvidence.DirectoryVariable] = evidence },
});

using var http = new HttpClient();
var sitemap = XDocument.Parse(await http.GetStringAsync($"{Environment.GetEnvironmentVariable("BASE_URL")}/sitemap.xml"));
var pages = sitemap.Descendants().Where(element => element.Name.LocalName == "loc").Select(page => new Uri(page.Value).AbsolutePath);
var coverage = CoverageEvidence.ReadPassed(evidence, results).Check("Pages", pages);

var report = new TestReport($"Shop {suite}", [.. results, .. CoverageItem.ToTestResults(coverage)]);
ReportWriter.Write(report, folder);
Console.WriteLine(ReportWriter.ToMarkdown(report));
Console.WriteLine(CoverageItem.ToMarkdown(coverage));
return report.ExitCode;
```

Add `using System.Xml.Linq;` at the top. The run now fails when a page has no passing test, so a new page needs a test before it can be merged. Do the same for the addresses in an OpenAPI file, or for the controls on a page. Only what a passing test did counts: a test that fails or is skipped covers nothing.

## Make the site easy to test

Most unreliable tests come from the site, not from the test. Ask for these in the site itself:

- **A `data-testid` on everything that people use.** It stays the same when the text or the design changes. Check for missing and double ones when the site is built.
- **A sign that the page is ready.** Set `data-ready="true"` on `<html>` when the scripts of the page have finished, and wait for it after opening a page. Otherwise a test can click a button that does nothing yet.
- **Answers that say what went wrong,** with the right status code.
- **No counting of test visits.** Skip analytics and ads when `navigator.webdriver` is `true`.

## Working examples

- [Practice Automation](https://github.com/o0lp/practice-automation/tree/main/automation) tests a site and its API, with coverage of every page, control, and API answer. Its [lessons](https://practice-automation.o0lp.com/learn) teach each step in more languages and build systems.
- [This website](https://github.com/o0lp/automation-framework/tree/main/website/tests) is tested this way too, before and after it is published.
