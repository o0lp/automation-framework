using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;

namespace Upmc.Automation.Playwright.Tests.TestMethods;

[TestClass]
public sealed class MicrosoftLoginNavigationTests
{
    [TestMethod]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit)]
    public async Task SignIn_UsesExplicitRedirectWaitWithoutImplicitClickWait()
    {
        const string appUrl = "https://application.test/";
        var currentUrl = "https://login.microsoftonline.com/test";
        var page = new Mock<IPage> { DefaultValue = DefaultValue.Mock };
        page.SetupGet(x => x.Url).Returns(() => currentUrl);
        var signIn = new Mock<ILocator>();
        signIn.Setup(x => x.ClickAsync(It.IsAny<LocatorClickOptions>())).Returns(Task.CompletedTask);
        signIn.Setup(x => x.BoundingBoxAsync(It.IsAny<LocatorBoundingBoxOptions>()))
            .ReturnsAsync(new LocatorBoundingBoxResult { X = 10, Y = 20, Width = 100, Height = 40 });
        page.Setup(x => x.Mouse.ClickAsync(60, 40, It.IsAny<MouseClickOptions>()))
            .Callback(() => currentUrl = appUrl).Returns(Task.CompletedTask);
        var input = new Mock<ILocator> { DefaultValue = DefaultValue.Mock };
        var next = new Mock<ILocator> { DefaultValue = DefaultValue.Mock };
        var test = new TestablePlaywrightBaseTest { Page = page.Object, EnableSharedStorageState = true };
        var context = new Mock<TestContext>();
        context.SetupGet(x => x.TestName).Returns("Microsoft login navigation regression");
        test.SetTestContext(context.Object);
        test.SetBrowserContext(null);
        await test.PlaywrightBaseTestTestInitialize();

        await test.LoginMicrosoftAndNavigate(appUrl, "test-user", "test-password",
            microsoftOnlineLoginUrl: "https://login.microsoftonline.com/",
            usernameField: input.Object, nextButton: next.Object,
            passwordField: input.Object, signInButton: signIn.Object);

signIn.Verify(x => x.ClickAsync(It.Is<LocatorClickOptions>(options => options.Trial == true && options.Timeout > 0)), Times.Once);
page.Verify(x => x.Mouse.ClickAsync(60, 40, It.IsAny<MouseClickOptions>()), Times.Once);
        page.Verify(x => x.WaitForURLAsync(It.IsAny<Func<string, bool>>(), It.Is<PageWaitForURLOptions>(options => options.WaitUntil == WaitUntilState.Commit)), Times.Once);
        page.Verify(x => x.CloseAsync(It.IsAny<PageCloseOptions>()), Times.Never);
    }

    [TestMethod]
    [DataRow(false)]
    [DataRow(true)]
    [TestCategory<TestTrait>(TestTrait.PR, TestTrait.Playwright)]
    public async Task SignIn_NativeClickPreservesExplicitReadinessWithBlockedDestination(bool waitForApplicationUrl)
    {
        const string loginUrl = "https://login.test/";
        const string appUrl = "https://application.test/";
        using var playwright = await Microsoft.Playwright.Playwright.CreateAsync();
        await using var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Channel = "msedge", Headless = true });
        await using var browserContext = await browser.NewContextAsync();
        var releaseScript = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var scriptRequested = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var scriptFinished = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        await browserContext.RouteAsync("**/*", async route =>
        {
            if (route.Request.Url == loginUrl)
            {
                await route.FulfillAsync(new RouteFulfillOptions
                {
                    ContentType = "text/html",
                    Body = "<input id='username'><button id='next' onclick=\"document.querySelector('#displayName').hidden=false\">Next</button>" +
                           "<div id='displayName' hidden>Test user</div><input id='password' type='password'>" +
                           "<button id='signin' onclick=\"window.location.href='https://application.test/'\">Sign in</button>"
                });
            } else if (route.Request.Url == appUrl)
            {
                await route.FulfillAsync(new RouteFulfillOptions
                {
                    ContentType = "text/html",
                    Body = "<h1>Application ready</h1><script src='/blocked.js'></script>"
                });
            } else
            {
                scriptRequested.TrySetResult(true);
                await releaseScript.Task;
                await route.FulfillAsync(new RouteFulfillOptions { ContentType = "application/javascript", Body = "" });
                scriptFinished.TrySetResult(true);
            }
        });
        var page = await browserContext.NewPageAsync();
        var testContext = new Mock<TestContext>();
        testContext.SetupGet(x => x.TestName).Returns(nameof(SignIn_NativeClickPreservesExplicitReadinessWithBlockedDestination));
        testContext.SetupGet(x => x.CurrentTestOutcome).Returns(UnitTestOutcome.Passed);
        var test = new TestablePlaywrightBaseTest { Page = page, EnableSharedStorageState = true };
        test.SetTestContext(testContext.Object);
        test.SetBrowserContext(browserContext);
        await test.PlaywrightBaseTestTestInitialize();
        try
        {
            await page.GotoAsync(loginUrl);
            var login = test.LoginMicrosoftAndNavigate(appUrl, "test-user", "test-password",
                microsoftOnlineLoginUrl: loginUrl,
                usernameField: page.Locator("#username"), nextButton: page.Locator("#next"),
                passwordField: page.Locator("#password"), signInButton: page.Locator("#signin"),
                waitForApplicationUrl: waitForApplicationUrl);
            await scriptRequested.Task.WaitAsync(TimeSpan.FromSeconds(10));
            if (waitForApplicationUrl)
            {
                Assert.IsFalse(login.IsCompleted, "Application readiness must wait for DOM content, not just navigation commit.");
                releaseScript.TrySetResult(true);
            }

            await login.WaitAsync(TimeSpan.FromSeconds(10));
            Assert.IsFalse(page.IsClosed, "Sign in must leave the original page open for the caller's assertions.");
            Assert.AreEqual(appUrl, page.Url);
            if (!waitForApplicationUrl)
            {
                Assert.AreEqual("loading", await page.EvaluateAsync<string>("document.readyState"),
                    "Default sign in completion must not wait for the destination DOM to finish loading.");
            }
            await Assertions.Expect(page.GetByRole(AriaRole.Heading, new() { Name = "Application ready" })).ToBeVisibleAsync();
        } finally
        {
            releaseScript.TrySetResult(true);
            if (scriptRequested.Task.IsCompleted)
            {
                await scriptFinished.Task.WaitAsync(TimeSpan.FromSeconds(10));
            }
            await test.PlaywrightBaseTestCleanup();
        }
    }
}
