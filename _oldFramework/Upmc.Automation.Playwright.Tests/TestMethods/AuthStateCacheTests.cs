using AwesomeAssertions;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using System;
using System.IO;
using System.Linq;
using System.Threading;
using Upmc.Automation.Playwright.Auth;
using Upmc.Automation.Playwright.Settings;
using Cookie = Microsoft.Playwright.Cookie;

namespace Upmc.Automation.Playwright.Tests.TestMethods;

[TestClass]
[TestCategory<TestTrait>(TestTrait.PR, TestTrait.Unit, TestTrait.Playwright)]
public sealed class AuthStateCacheTests
{
    private const string StateJson = "{\"cookies\":[{\"name\":\"sid\",\"value\":\"secret\",\"domain\":\"example.com\",\"path\":\"/\",\"expires\":-1,\"httpOnly\":true,\"secure\":true,\"sameSite\":\"Lax\"}],\"origins\":[{\"origin\":\"https://example.com\",\"localStorage\":[{\"name\":\"k\",\"value\":\"v\"}]}]}";

    private static string NewKey() => $"test|{Guid.NewGuid():N}";

    private static AuthState NewState(DateTimeOffset? captured = null) => new(StateJson, null, captured ?? DateTimeOffset.UtcNow);

    [TestMethod]
    public async Task GetOrCreate_ParallelCallersForSameKey_RunFactoryOnce()
    {
        var key = NewKey();
        var calls = 0;

        var results = await Task.WhenAll(Enumerable.Range(0, 10).Select(_ => AuthStateCache.GetOrCreateAsync(key, async () =>
        {
            Interlocked.Increment(ref calls);
            await Task.Delay(50);
            return NewState();
        })));

        calls.Should().Be(1);
        results.Count(r => r.Created).Should().Be(1);
        results.Select(r => r.State).Distinct().Should().HaveCount(1);
    }

    [TestMethod]
    public async Task GetOrCreate_ExpiredState_RunsFactoryAgain()
    {
        var key = NewKey();
        AuthStateCache.Set(key, NewState(DateTimeOffset.UtcNow.AddMinutes(-10)));

        var expired = await AuthStateCache.GetOrCreateAsync(key, () => Task.FromResult(NewState()), TimeSpan.FromMinutes(5));
        var fresh = await AuthStateCache.GetOrCreateAsync(key, () => throw new InvalidOperationException(), TimeSpan.FromMinutes(5));

        expired.Created.Should().BeTrue();
        fresh.Created.Should().BeFalse();
    }

    [TestMethod]
    public async Task GetOrCreate_FailingFactory_CachesNothing()
    {
        var key = NewKey();

        var failing = () => AuthStateCache.GetOrCreateAsync(key, () => throw new InvalidOperationException("login failed"));
        await failing.Should().ThrowAsync<InvalidOperationException>();

        AuthStateCache.TryGet(key, out _).Should().BeFalse();
    }

    [TestMethod]
    public void Invalidate_RemovesEntry()
    {
        var key = NewKey();
        AuthStateCache.Set(key, NewState());

        AuthStateCache.Invalidate(key);

        AuthStateCache.TryGet(key, out _).Should().BeFalse();
    }

    [TestMethod]
    [DoNotParallelize]
    public void Persistence_WritesHashedFileAndReloadsAcrossMemoryLoss()
    {
        var directory = Path.Combine(Path.GetTempPath(), $"auth-{Guid.NewGuid():N}");
        var persist = PlaywrightSettings.AUTH_STATE_PERSIST;
        var previousDirectory = PlaywrightSettings.AUTH_STATE_DIRECTORY;
        try
        {
            PlaywrightSettings.AUTH_STATE_PERSIST = true;
            PlaywrightSettings.AUTH_STATE_DIRECTORY = directory;
            var key = NewKey();
            AuthStateCache.Set(key, NewState());

            var files = Directory.GetFiles(directory);
            files.Should().HaveCount(1);
            Path.GetFileName(files[0]).Should().NotContain("test");

            AuthStateCache.Clear();
            AuthStateCache.TryGet(key, out _).Should().BeFalse();
            AuthStateCache.Set(key, NewState());
            AuthStateCache.TryGet(key, out var reloaded).Should().BeTrue();
            reloaded.StorageStateJson.Should().Be(StateJson);
        } finally
        {
            PlaywrightSettings.AUTH_STATE_PERSIST = persist;
            PlaywrightSettings.AUTH_STATE_DIRECTORY = previousDirectory;
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, true);
            }
        }
    }

    [TestMethod]
    public async Task EnsureAuthenticated_MissRunsLoginAndCaches_HitSkipsLoginAndAppliesState()
    {
        var key = NewKey();
        var context = new Mock<IBrowserContext>();
        context.Setup(x => x.StorageStateAsync(It.IsAny<BrowserContextStorageStateOptions>())).ReturnsAsync(StateJson);
        var sut = new TestablePlaywrightBaseTest();
        sut.SetBrowserContext(context.Object);
        var logins = 0;

        var first = await sut.EnsureAuthenticatedAsync(key, () => { logins++; return Task.CompletedTask; });

        var second = new TestablePlaywrightBaseTest();
        var secondContext = new Mock<IBrowserContext>();
        second.SetBrowserContext(secondContext.Object);
        var skipped = await second.EnsureAuthenticatedAsync(key, () => { logins++; return Task.CompletedTask; });

        first.Should().BeTrue();
        skipped.Should().BeFalse();
        logins.Should().Be(1);
        secondContext.Verify(x => x.AddCookiesAsync(It.Is<IEnumerable<Cookie>>(c => c.Count() == 1 && c.First().Name == "sid")), Times.Once);
        secondContext.Verify(x => x.AddInitScriptAsync(It.Is<string>(s => s.Contains("localStorage")), It.IsAny<string>()), Times.Once);
    }

    [TestMethod]
    public void ContextOptions_AuthStateKeyWithCachedState_PreloadsStorageState()
    {
        var key = NewKey();
        var sut = new TestablePlaywrightBaseTest { AuthKeyForTest = key };

        sut.ContextOptions().StorageState.Should().BeNull();
        AuthStateCache.Set(key, NewState());

        sut.ContextOptions().StorageState.Should().Be(StateJson);
    }

    [TestMethod]
    [DoNotParallelize]
    [DataRow("off", "off")]
    [DataRow("RETAIN-ON-FAILURE", "retain-on-failure")]
    [DataRow("bogus", "on")]
    public void TraceMode_ParsedFromRunsettings(string value, string expected)
    {
        var previous = PlaywrightSettings.TRACE_MODE;
        try
        {
            PlaywrightSettings.TRACE_MODE = "on";
            PlaywrightSettings.SetPlaywrightSettings(new Dictionary<string, object> { ["TRACE_MODE"] = value });
            PlaywrightSettings.TRACE_MODE.Should().Be(expected);
        } finally
        {
            PlaywrightSettings.TRACE_MODE = previous;
        }
    }
}
