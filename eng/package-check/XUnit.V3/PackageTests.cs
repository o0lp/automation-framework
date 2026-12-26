using Fetchly;
using Softly.Automation.XUnit.V3;
using Softly.Extensions;
using Waitr;
using Xunit;

namespace PackageCheck;

public sealed class PackageTests(ITestOutputHelper output) : AutomationXUnitV3Tests(output)
{
    [Fact]
    public async Task ProvidesTheAdapterAndSharedDependencies()
    {
        var request = new ServiceRequest { Route = "items/42" };
        await Wait.UntilAsync(
            () => request.Route == "items/42", TimeSpan.FromSeconds(1), TimeSpan.FromMilliseconds(10), cancellationToken: TestContext.Current.CancellationToken);
        request.Route.IsEqualTo("items/42");
        Logging.PassCount.IsEqualTo(1);
    }
}
