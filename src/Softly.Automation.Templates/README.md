# Softly.Automation.Templates

Creates a QA automation test project for .NET with one command. The project has an API test, and a browser test with Playwright or Selenium and a mobile test with Appium if you want them. The API and browser tests run against a small sample site on your own computer, so you start from passing tests.

## Create a project

```shell
dotnet new install Softly.Automation.Templates
dotnet new softly-tests -n Shop.Tests --runner nunit --browser playwright
cd Shop.Tests
dotnet build
pwsh bin/Debug/net10.0/playwright.ps1 install   # only for Playwright, once per computer
dotnet test
```

| Option | Values |
|---|---|
| `--runner` | `nunit` (default), `mstest`, `xunit` (xUnit v3) |
| `--browser` | `none` (default), `playwright`, `selenium` (with Chrome) |
| `--mobile` | Adds an app test for Android and iOS. It needs [Appium and a device or emulator](https://automation-framework.o0lp.com/docs/mobile-testing.html). |
| `--framework` | `net8.0`, `net9.0`, `net10.0` (default), `net11.0` |

## What you get

- `SiteTests.cs`: the base class of your tests, for shared setup. It inherits `SoftlyTest`, so a test reports every failed check and not only the first.
- `OrderApiTests.cs`: a test that calls an API and checks the response.
- `OrderPage.cs` and `OrderPageTests.cs`: a page object and a browser test that uses it. Only with a browser.
- `AppTests.cs`, `SettingsScreen.cs`, and `SettingsAppTests.cs`: a base class, a screen object, and a test for apps. The test opens the Settings app until you set `MOBILE_APP` to your own. Only with `--mobile`.
- `SampleSite.cs`: the sample site.

To test your own site, set the `BASE_URL` environment variable, change the tests, and delete `SampleSite.cs` and its use in `SiteTests.cs`.

## More

- [Getting started](https://automation-framework.o0lp.com/docs/getting-started.html)
- [Shared setup for a team](https://automation-framework.o0lp.com/docs/extending.html)
- [Browser testing and screenshots of failed tests](https://automation-framework.o0lp.com/docs/browser-testing.html)
- [Mobile testing for Android and iOS](https://automation-framework.o0lp.com/docs/mobile-testing.html)
- [Split, retry, and report a test suite](https://automation-framework.o0lp.com/docs/running-and-reporting.html)
- [Documentation website](https://automation-framework.o0lp.com/)
- [All packages and source code](https://github.com/o0lp/automation-framework)

Free and MIT licensed. If it helps your team, please consider [sponsoring on GitHub](https://github.com/sponsors/o0lp) or [buying me a coffee](https://buymeacoffee.com/greggismonb).
