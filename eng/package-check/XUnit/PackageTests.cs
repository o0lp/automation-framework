using Fetchly;
using Softly.Automation.XUnit;
using Softly.Extensions;
using Waitr;
using Xunit;
using Xunit.Abstractions;

namespace PackageCheck;

public sealed class PackageTests(ITestOutputHelper output) : AutomationXUnitTests(output)
{
    [Fact]
    public async Task ProvidesTheAdapterAndSharedDependencies()
    {
        var request = new ServiceRequest { Route = "items/42" };
        await Wait.UntilAsync(() => request.Route == "items/42", TimeSpan.FromSeconds(1), TimeSpan.FromMilliseconds(10));
        request.Route.IsEqualTo("items/42");
        Logging.PassCount.IsEqualTo(1);
    }
}
