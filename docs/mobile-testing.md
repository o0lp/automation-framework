# Mobile testing in C# for Android and iOS

There are two kinds of mobile tests, and most teams need both:

| You test | Use | You need |
|---|---|---|
| A website on a small screen | The [browser packages](browser-testing.md), with [an emulated phone](#test-a-website-on-an-emulated-phone) | Nothing else |
| An Android or iOS app, or a website in the real Chrome or Safari of a device | `Softly.Automation.Appium` | An Appium server, and a device, an emulator, or a simulator |

`Softly.Automation.Appium` needs version 0.7.0 or later. It adds [Appium](https://appium.io/)'s client for .NET and [Waitr](https://github.com/o0lp/waitr)'s waits. You use the Appium API directly, and your tests start and close the app.

## Set up a computer

You need [Node.js](https://nodejs.org/) 22.22.2, 24.15, or 26, or a later version of one of these. Install Appium and the driver for each platform that you test:

```shell
npm install -g appium@4
appium driver install uiautomator2   # Android
appium driver install xcuitest       # iPhone and iPad, only on a Mac
```

- **Android** works on Windows, macOS, and Linux. Install [Android Studio](https://developer.android.com/studio), create a virtual device in its Device Manager, and start it. Set `ANDROID_HOME` to the folder of the Android SDK and `JAVA_HOME` to a JDK. `adb devices` must list the device.
- **iOS** needs a Mac with [Xcode](https://developer.apple.com/xcode/) and an iOS simulator. A real iPhone also needs [signing](https://appium.github.io/appium-xcuitest-driver/latest/).

`appium driver doctor uiautomator2` and `appium driver doctor xcuitest` say what is missing. Then start the server, and leave it running while you test:

```shell
appium
```

## Start a new project

The template makes a project with a mobile test that you can run right away. It opens the Settings app, so the device must be set to English:

```shell
dotnet new install Softly.Automation.Templates
dotnet new softly-tests -n Shop.Tests --runner nunit --mobile
dotnet test Shop.Tests
```

These environment variables choose what it tests:

| Variable | Value |
|---|---|
| `MOBILE_PLATFORM` | `android` (default) or `ios` |
| `MOBILE_DEVICE` | The ID of the device. `adb devices` and `xcrun simctl list devices booted` show it. Without it, Appium takes the Android device that is connected, or a simulator of its choice. |
| `MOBILE_APP` | Your app: a path to an `.apk`, `.app`, or `.ipa` file |
| `APPIUM_URL` | The Appium server, if it is not `http://127.0.0.1:4723` |

Without a server or a device, the mobile test fails. It is not skipped, so a run without a device cannot look like a good one. To run only the other tests, use `dotnet test --filter "FullyQualifiedName!~SettingsAppTests"`.

To add mobile tests to a project that you have:

```shell
dotnet add package Softly.Automation.NUnit   # or .MSTest, .XUnit, .XUnit.V3
dotnet add package Softly.Automation.Appium
```

## Write a test

This test puts an order in through the API, and then checks that the app shows it. Failed checks are recorded, so the test reports all of them:

```csharp
using Fetchly;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using Softly.Automation.NUnit;
using Softly.Extensions;
using Waitr.Selenium;

public sealed class OrderScreenTests : SoftlyTest
{
    [Test]
    public async Task ShowsTheOrder()
    {
        var request = new ServiceRequest { Method = HttpMethod.Post, Route = "https://example.test/api/orders" };
        using var response = await request.ExecuteAsync();
        response.HttpStatusCode.IsCreated();

        var options = new AppiumOptions
        {
            PlatformName = "Android",
            AutomationName = "UiAutomator2",
            App = Path.GetFullPath("shop.apk"),
        };
        using var driver = new AndroidDriver(new Uri("http://127.0.0.1:4723"), options, TimeSpan.FromMinutes(10));

        var wait = SeleniumWait.Create(driver, TimeSpan.FromSeconds(30), TimeSpan.FromMilliseconds(250));
        wait.IgnoreExceptionTypes(typeof(NoSuchElementException));
        var status = wait.Until(d => d.FindElement(MobileBy.AccessibilityId("order-status")));

        status.Displayed.IsTrue();
        status.Text.IsEqualTo("Received");
    }
}
```

Replace the example address and app with your own. For iOS, use `IOSDriver` from `OpenQA.Selenium.Appium.iOS`, the platform `iOS`, and the automation name `XCUITest`, and set `udid` to the ID of the simulator with `options.AddAdditionalAppiumOption("udid", "...")`.

The first start takes minutes, because Appium installs a helper app on the device. The last argument of the driver is the time that a request to Appium may take. Keep it long, or the first test of the day fails. On iOS, Appium also builds that app and gives up after one minute, which is too short on a slow Mac. Allow more with `options.AddAdditionalAppiumOption("wdaLaunchTimeout", 600_000)`, in milliseconds. The template does this.

## Find elements on both platforms

Ask the developers for an accessibility ID on everything that people use. It is the same on both platforms, so one test can cover both, and it does not change when the text does.

| Locator | Android | iOS |
|---|---|---|
| `MobileBy.AccessibilityId("save")` | Content description | Accessibility identifier or label |
| `By.Id("com.shop:id/save")` | Resource ID | Not used |
| `MobileBy.AndroidUIAutomator("...")` | A `UiSelector`, which can also scroll | Not used |
| `MobileBy.IosNSPredicate("...")` | Not used | A predicate, such as `label == "Save"` |
| `By.XPath("...")` | Slow, and breaks easily | Slow, and breaks easily |

A content description replaces what a screen reader says. On Android, use it for the name of a control and not for a technical ID. A resource ID is better for those.

Keep the locators of one screen in one class. `SettingsScreen.cs` in the template is an example that works on both platforms.

## Wait for the screen

Never use a fixed delay. An emulator in a pipeline is much slower than your phone. `SeleniumWait` from Waitr works with every Appium driver, because each one is an `IWebDriver`. List the exceptions to ignore, as in the example above.

To wait until something is gone, such as a progress circle:

```csharp
wait.Until(d => d.FindElements(MobileBy.AccessibilityId("loading")).Count == 0);
```

## Swipe and scroll

Appium has a command for each gesture. The names differ by platform:

```csharp
// Android
driver.ExecuteScript("mobile: swipeGesture", new Dictionary<string, object>
{
    ["left"] = 100, ["top"] = 500, ["width"] = 800, ["height"] = 1000, ["direction"] = "up", ["percent"] = 0.75,
});

// iOS
driver.ExecuteScript("mobile: swipe", new Dictionary<string, object> { ["direction"] = "up" });
```

See the commands for [Android](https://appium.github.io/appium-uiautomator2-driver/latest/) and [iOS](https://appium.github.io/appium-xcuitest-driver/latest/).

## Keep a screenshot of failed tests

The package does not own the app, so take the screenshot in your own cleanup. Check `Logging.FailCount` as well: Softly reports its failures after your cleanup, so until then the runner still sees a passing test. With NUnit:

```csharp
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using OpenQA.Selenium.Appium;
using OpenQA.Selenium.Appium.Android;
using Softly.Automation.NUnit;

public abstract class ScreenTests : SoftlyTest
{
    private AppiumDriver? _driver;

    protected AppiumDriver Driver => _driver ?? throw new InvalidOperationException("The app is not open.");

    [SetUp]
    public void OpenApp()
    {
        var options = new AppiumOptions
        {
            PlatformName = "Android",
            AutomationName = "UiAutomator2",
            App = Path.GetFullPath("shop.apk"),
        };
        _driver = new AndroidDriver(new Uri("http://127.0.0.1:4723"), options, TimeSpan.FromMinutes(10));
    }

    [TearDown]
    public void CloseApp()
    {
        try
        {
            var failed = Logging.FailCount > 0 || TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed;
            if (failed && _driver is not null)
            {
                var file = Path.Combine(TestContext.CurrentContext.WorkDirectory, $"{Guid.NewGuid():N}");
                _driver.GetScreenshot().SaveAsFile($"{file}.png");
                File.WriteAllText($"{file}.xml", _driver.PageSource);
                TestContext.AddTestAttachment($"{file}.png", "Screen when the test failed");
                TestContext.AddTestAttachment($"{file}.xml", "Elements on the screen");
            }
        } finally
        {
            _driver?.Dispose();
        }
    }
}
```

The XML file lists every element with its IDs, which is the quickest way to correct a locator. For MSTest, copy the pattern from [browser testing](browser-testing.md#screenshots-of-failed-tests). A screenshot can show personal data, so test with accounts that you made for it.

## Test a website on a real device

Appium also drives the browser of the device. Set `BrowserName` in place of an app:

```csharp
var options = new AppiumOptions
{
    PlatformName = "Android",
    AutomationName = "UiAutomator2",
    BrowserName = "Chrome",
};
using var driver = new AndroidDriver(new Uri("http://127.0.0.1:4723"), options, TimeSpan.FromMinutes(10));
driver.Navigate().GoToUrl("https://practice-automation.o0lp.com/");
```

On iOS, use `IOSDriver` with `iOS`, `XCUITest`, and `Safari`. Safari can need more than the five seconds that Appium gives it to start, so also set `webviewConnectTimeout` to `60_000`. In both browsers, find elements with `By.CssSelector`, as in Selenium.

Chrome needs a ChromeDriver of the same version as the Chrome on the device. Let Appium download it:

```shell
appium --allow-insecure uiautomator2:chromedriver_autodownload
```

An Android emulator reaches a site on your own computer at `http://10.0.2.2`, not at `localhost`. An iOS simulator uses `localhost`.

## Test a website on an emulated phone

A desktop browser can act as a phone: the size of the screen, touch, and the name that it tells the site. This is fast and needs no device, so use it for most checks of a website. It is not a real phone. It does not find problems that only Safari on an iPhone has, or that come from the on-screen keyboard.

With `Softly.Automation.Playwright`:

```csharp
using var playwright = await Playwright.CreateAsync();
await using var browser = await playwright.Chromium.LaunchAsync();
await using var phone = await browser.NewContextAsync(playwright.Devices["Pixel 7"]);
var page = await phone.NewPageAsync();
await page.GotoAsync("https://practice-automation.o0lp.com/");

(await page.EvaluateAsync<bool>("document.documentElement.scrollWidth <= window.innerWidth")).IsTrue();
```

For an iPhone, launch `playwright.Webkit` and choose a device such as `iPhone 15`.

With `Softly.Automation.Selenium`:

```csharp
var options = new ChromeOptions();
options.AddArgument("--headless=new");
options.EnableMobileEmulation("Pixel 7");
using var driver = new ChromeDriver(options);
```

The check in the Playwright example finds a page that is wider than the screen.

## Run it in GitHub Actions

GitHub's Linux machines can run an Android emulator, and its Macs have iPhone simulators. This workflow runs the project from the template on both:

```yaml
name: Mobile

on:
  pull_request:
  workflow_dispatch:

permissions:
  contents: read

jobs:
  android:
    runs-on: ubuntu-latest
    timeout-minutes: 45
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-dotnet@v6
        with:
          dotnet-version: 10.0.x
      - uses: actions/setup-node@v6
        with:
          node-version: 24
      - run: dotnet build Shop.Tests
      - run: npm install -g appium@4 && appium driver install uiautomator2
      - name: Let the emulator use the processor directly
        run: |
          echo 'KERNEL=="kvm", GROUP="kvm", MODE="0666", OPTIONS+="static_node=kvm"' | sudo tee /etc/udev/rules.d/99-kvm4all.rules
          sudo udevadm control --reload-rules
          sudo udevadm trigger --name-match=kvm
      - run: appium > appium.log 2>&1 &
      - run: curl --silent --show-error --fail --output /dev/null --retry 30 --retry-delay 1 --retry-all-errors http://127.0.0.1:4723/status
      - uses: reactivecircus/android-emulator-runner@v2
        with:
          api-level: 35
          target: google_apis
          arch: x86_64
          profile: pixel_7
          script: |
            adb shell settings put global hide_error_dialogs 1
            adb shell am broadcast -a android.intent.action.CLOSE_SYSTEM_DIALOGS
            dotnet test Shop.Tests --no-build

  ios:
    runs-on: macos-latest
    timeout-minutes: 60
    env:
      MOBILE_PLATFORM: ios
    steps:
      - uses: actions/checkout@v7
      - uses: actions/setup-dotnet@v6
        with:
          dotnet-version: 10.0.x
      - uses: actions/setup-node@v6
        with:
          node-version: 24
      - run: dotnet build Shop.Tests
      - run: npm install -g appium@4 && appium driver install xcuitest
      - name: Start a simulator
        run: |
          device=$(xcrun simctl create test-phone "iPhone 17")
          xcrun simctl bootstatus "$device" -b
          echo "MOBILE_DEVICE=$device" >> "$GITHUB_ENV"
      - name: Build Appium's helper app and start Safari once
        run: |
          ios=$(xcrun simctl list devices | awk '/^-- /{version=$3} /\(Booted\)/ && !found++ {print version}')
          appium driver run xcuitest build-wda --sdk "$ios"
          xcrun simctl openurl "$MOBILE_DEVICE" https://practice-automation.o0lp.com/
      - run: appium > appium.log 2>&1 &
      - run: curl --silent --show-error --fail --output /dev/null --retry 30 --retry-delay 1 --retry-all-errors http://127.0.0.1:4723/status
      - run: dotnet test Shop.Tests --no-build
```

The `adb` lines hide and close messages such as "Pixel Launcher isn't responding". A slow emulator shows them on top of your app, and then a test fails now and then without a fault in the app.

The first build of Appium's helper app and the first start of Safari take minutes on a new Mac. The iOS job does both before the tests, so that the first test doesn't wait for them.

Mac machines cost more minutes in a private repository. Run the Android job for every change, and the iOS job once a day, if that matters to you.

This project tests its own template in the same way: see [`mobile.yml`](https://github.com/o0lp/automation-framework/blob/main/.github/workflows/mobile.yml).

## Split, retry, and report

[`Softly.Automation.Execution`](running-and-reporting.md) runs mobile suites too. One device can run one test at a time, so keep `Processes` at 1 for each device. Emulators have more hiccups than browsers: with `Retries = 1`, a test that fails once and then passes is listed as flaky, so you see it and can fix it.
