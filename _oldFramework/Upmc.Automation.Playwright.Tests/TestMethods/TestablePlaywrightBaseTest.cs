using Microsoft.VisualStudio.TestTools.UnitTesting;

// ReSharper disable UnusedMember.Global

namespace Upmc.Automation.Playwright.Tests.TestMethods;

public class TestablePlaywrightBaseTest : PlaywrightBaseTest
{
    public bool EnableSharedStorageState { get; set; }
    public string StorageStateForTest { get; set; }
    public bool? ForcePersistentContext { get; set; }
    public IBrowserContext CustomContextForTest { get; set; }
    protected override bool UseSharedStorageState => EnableSharedStorageState;
    protected override string SharedStorageState => StorageStateForTest;
    public string AuthKeyForTest { get; set; }
    protected override string AuthStateKey => AuthKeyForTest;
    protected override bool UsePersistentContext => ForcePersistentContext ?? base.UsePersistentContext;
    protected override IBrowserContext ContextOverride => CustomContextForTest;
    public bool PersistentContextForTest => UsePersistentContext;

    public void SetTestContext(TestContext ctx) => TestContext = ctx;

    public void SetBrowserContext(IBrowserContext context) => typeof(ContextTest)
        .GetField("<Context>k__BackingField", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
        .SetValue(this, context);

    public new IPage Page
    {
        get => base.Page;
        set => typeof(PageTest).GetField("<Page>k__BackingField",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
            .SetValue(this, value);
    }
}