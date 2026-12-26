using Microsoft.Playwright;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Softly.Automation.MSTest;
using Softly.Automation.TestCases;
using Softly.Extensions;
using System.Reflection;
using Waitr.Playwright;

namespace Softly.Automation.Playwright.Tests;

[TestClass]
public sealed class BrowserPackageTests : AutomationMSTests
{
    [TestMethod]
    public async Task PlaywrightAndApiUseTheSameTestLifecycle()
    {
        await BrowserApiScenario.RunAsync();
        var locator = DispatchProxy.Create<ILocator, LocatorProxy>();

        await PlaywrightWait.ForAllAsync(locator, WaitForSelectorState.Hidden, TimeSpan.FromSeconds(1));

        ((LocatorProxy)locator).SnapshotCalls.IsEqualTo(1);
    }

    public class LocatorProxy : DispatchProxy
    {
        public int SnapshotCalls { get; private set; }

        protected override object? Invoke(MethodInfo? targetMethod, object?[]? args)
        {
            if (targetMethod?.Name == nameof(ILocator.ElementHandlesAsync))
            {
                SnapshotCalls++;
                return Task.FromResult<IReadOnlyList<IElementHandle>>(Array.Empty<IElementHandle>());
            }

            throw new InvalidOperationException($"Unexpected locator call: {targetMethod?.Name}");
        }
    }
}
